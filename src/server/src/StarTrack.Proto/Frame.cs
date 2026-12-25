namespace StarTrack.Proto;

/// <summary>
/// Outbound frame stream: header + body, then the whole byte run through one
/// connection-lifetime RC4 keystream, exactly as NetCore.thread_sending does.
/// </summary>
public sealed class FrameEncoder
{
    private readonly Rc4 _rc4;

    public FrameEncoder(Rc4 rc4) => _rc4 = rc4;

    public FrameEncoder(byte[] key) : this(new Rc4(key)) { }

    public byte[] Encode(MessageType type, ClientMessage message)
    {
        var body = TitanCodec.Encode(message);
        var frame = new byte[FrameHeader.Length + body.Length];
        FrameHeader.Write((byte)type, (uint)body.Length, frame);
        body.CopyTo(frame.AsSpan(FrameHeader.Length));
        _rc4.Crypt(frame);
        return frame;
    }

    public byte[] Encode(MessageType type, RpcMessage rpc) =>
        Encode(type, new ClientMessage { RpcPack = { rpc } });
}

/// <summary>
/// Inbound frame stream. Feed raw socket bytes in any chunking; RC4 runs over the
/// concatenated byte stream, so the cipher state and the header/body state machine must
/// stay together in one object per connection.
/// </summary>
public sealed class FrameDecoder
{
    /// <summary>NetCore.MsgBufferMax - the client refuses anything above this.</summary>
    public const uint MaxBodyBytes = int.MaxValue;

    private readonly Rc4 _rc4;
    private readonly List<byte> _buffer = [];
    private int _offset;
    private byte _type;
    private uint _size;
    private bool _headerRead;

    public FrameDecoder(Rc4 rc4) => _rc4 = rc4;

    public FrameDecoder(byte[] key) : this(new Rc4(key)) { }

    public void Feed(ReadOnlySpan<byte> data)
    {
        var bytes = data.ToArray();
        _rc4.Crypt(bytes);
        _buffer.AddRange(bytes);
    }

    public bool TryNext(out MessageType type, out ClientMessage message)
    {
        type = default;
        message = null!;

        if (!_headerRead)
        {
            if (Available < FrameHeader.Length) return false;
            if (!FrameHeader.TryDecode(_buffer.GetRange(_offset, FrameHeader.Length).ToArray(), out var rawType, out var size))
            {
                throw new InvalidFrameException($"header checksum mismatch at offset {_offset}");
            }
            _offset += FrameHeader.Length;
            _type = rawType;
            _size = size;
            _headerRead = true;
        }

        if (_size > MaxBodyBytes)
        {
            throw new InvalidFrameException($"frame body of {_size} bytes exceeds limit({MaxBodyBytes})");
        }
        if (Available < _size) return false;

        var body = _buffer.GetRange(_offset, (int)_size).ToArray();
        _offset += (int)_size;
        _headerRead = false;
        Compact();

        type = (MessageType)_type;
        message = TitanCodec.Decode(body);
        return true;
    }

    /// <summary>Drain every complete frame currently buffered.</summary>
    public IEnumerable<(MessageType Type, ClientMessage Message)> ReadAll()
    {
        while (TryNext(out var type, out var message))
        {
            yield return (type, message);
        }
    }

    private int Available => _buffer.Count - _offset;

    private void Compact()
    {
        if (_offset < 64) return;
        _buffer.RemoveRange(0, _offset);
        _offset = 0;
    }
}

public sealed class InvalidFrameException(string message) : Exception(message);
