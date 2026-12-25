using System.Buffers.Binary;
using System.Text;

namespace StarTrack.Proto;

/// <summary>Minimal protobuf-wire writer; only the forms this protocol actually uses.</summary>
public sealed class WireWriter
{
    private readonly MemoryStream _ms = new();

    public byte[] ToArray() => _ms.ToArray();

    private void Tag(int field, int wireType) => WriteVarint((ulong)((field << 3) | wireType));

    public void WriteVarint(ulong value)
    {
        while (value >= 0x80)
        {
            _ms.WriteByte((byte)(value | 0x80));
            value >>= 7;
        }
        _ms.WriteByte((byte)value);
    }

    public void VarintField(int field, ulong value)
    {
        if (value == 0) return;
        VarintFieldAlways(field, value);
    }

    /// <summary>
    /// Emits the field even for the default value. The recovered marshaller writes some
    /// fields unconditionally (QueueReply.status, every repeated element), and the client
    /// counts repeated elements positionally, so dropping a zero would shift its arguments.
    /// </summary>
    public void VarintFieldAlways(int field, ulong value)
    {
        Tag(field, WireTypes.Varint);
        WriteVarint(value);
    }

    public void BoolField(int field, bool value)
    {
        Tag(field, WireTypes.Varint);
        WriteVarint(value ? 1UL : 0UL);
    }

    public void ZigZagField(int field, long value)
    {
        Tag(field, WireTypes.Varint);
        WriteVarint(EncodeZigZag(value));
    }

    public void DoubleField(int field, double value)
    {
        Tag(field, WireTypes.Fixed64);
        Span<byte> buf = stackalloc byte[8];
        BinaryPrimitives.WriteDoubleLittleEndian(buf, value);
        _ms.Write(buf);
    }

    public void BytesField(int field, byte[] value)
    {
        Tag(field, WireTypes.LengthDelimited);
        WriteVarint((ulong)value.Length);
        _ms.Write(value);
    }

    public void StringField(int field, string value)
    {
        if (value.Length == 0) return;
        BytesField(field, Encoding.UTF8.GetBytes(value));
    }

    public void EmptyMessageField(int field)
    {
        Tag(field, WireTypes.LengthDelimited);
        WriteVarint(0);
    }

    public void MessageField(int field, Action<WireWriter> body)
    {
        var inner = new WireWriter();
        body(inner);
        var bytes = inner.ToArray();
        Tag(field, WireTypes.LengthDelimited);
        WriteVarint((ulong)bytes.Length);
        _ms.Write(bytes);
    }

    /// <summary>Repeated scalar buckets are written one field header per element, never packed.</summary>
    public void UnpackedUint32(int field, IReadOnlyList<uint> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.VarintFieldAlways(1, v);
        });
    }

    public void UnpackedUint64(int field, IReadOnlyList<ulong> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.VarintFieldAlways(1, v);
        });
    }

    public void UnpackedSint32(int field, IReadOnlyList<int> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.ZigZagField(1, v);
        });
    }

    public void UnpackedSint64(int field, IReadOnlyList<long> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.ZigZagField(1, v);
        });
    }

    public void UnpackedDouble(int field, IReadOnlyList<double> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.DoubleField(1, v);
        });
    }

    public void UnpackedBytes(int field, IReadOnlyList<byte[]> values)
    {
        MessageField(field, w =>
        {
            foreach (var v in values) w.BytesField(1, v);
        });
    }

    public void UnpackedString(int field, IReadOnlyList<string> values)
    {
        UnpackedBytes(field, [.. values.Select(v => Encoding.UTF8.GetBytes(v))]);
    }

    internal static ulong EncodeZigZag(long value) => (ulong)((value << 1) ^ (value >> 63));
}

/// <summary>Reader over one encoded message.</summary>
public ref struct WireReader
{
    private readonly ReadOnlySpan<byte> _buffer;
    private int _pos;

    public WireReader(ReadOnlySpan<byte> buffer)
    {
        _buffer = buffer;
        _pos = 0;
    }

    public readonly bool End => _pos >= _buffer.Length;


    public bool ReadFieldHeader(out int field, out int wireType)
    {
        field = 0;
        wireType = 0;
        if (End) return false;
        var tag = ReadRawVarint();
        field = (int)(tag >> 3);
        wireType = (int)(tag & 7);
        return true;
    }

    public ulong ReadVarint(int wireType)
    {
        if (wireType == WireTypes.Fixed64) return ReadFixed64();
        if (wireType == WireTypes.Fixed32) return ReadFixed32();
        return ReadRawVarint();
    }

    public int ReadZigZag32(int wireType)
    {
        var raw = (uint)ReadVarint(wireType);
        return unchecked((int)((raw >> 1) ^ (uint)(0 - (int)(raw & 1))));
    }

    public ulong ReadZigZag64(int wireType)
    {
        var raw = ReadVarint(wireType);
        return (raw >> 1) ^ (ulong)(0L - (long)(raw & 1));
    }

    public double ReadDouble(int wireType)
    {
        if (wireType != WireTypes.Fixed64) throw new InvalidDataException($"expected fixed64, got {wireType}");
        return BitConverter.Int64BitsToDouble(unchecked((long)ReadFixed64()));
    }

    public byte[] ReadBytes(int wireType)
    {
        if (wireType != WireTypes.LengthDelimited) throw new InvalidDataException($"expected bytes, got {wireType}");
        var len = (int)ReadRawVarint();
        var slice = _buffer.Slice(_pos, len).ToArray();
        _pos += len;
        return slice;
    }

    public string ReadString(int wireType) => Encoding.UTF8.GetString(ReadBytes(wireType));

    public WireReader ReadSub()
    {
        var len = (int)ReadRawVarint();
        var sub = new WireReader(_buffer.Slice(_pos, len));
        _pos += len;
        return sub;
    }

    public void Skip(int wireType)
    {
        switch (wireType)
        {
            case WireTypes.Varint: _ = ReadRawVarint(); break;
            case WireTypes.Fixed32: _pos += 4; break;
            case WireTypes.Fixed64: _pos += 8; break;
            case WireTypes.LengthDelimited:
                var length = (int)ReadRawVarint();
                _pos += length;
                break;
            default: throw new InvalidDataException($"unhandled wire type {wireType}");
        }
    }

    private ulong ReadRawVarint()
    {
        ulong value = 0;
        var shift = 0;
        while (true)
        {
            var b = _buffer[_pos++];
            value |= (ulong)(b & 0x7F) << shift;
            if (b < 0x80) return value;
            shift += 7;
            if (shift > 63) throw new InvalidDataException("varint overflow");
        }
    }

    private ulong ReadFixed64()
    {
        var v = BinaryPrimitives.ReadUInt64LittleEndian(_buffer.Slice(_pos, 8));
        _pos += 8;
        return v;
    }

    private ulong ReadFixed32()
    {
        var v = BinaryPrimitives.ReadUInt32LittleEndian(_buffer.Slice(_pos, 4));
        _pos += 4;
        return v;
    }
}
