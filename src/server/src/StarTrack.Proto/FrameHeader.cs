namespace StarTrack.Proto;

public enum MessageType : byte
{
    Login = 121,
    Queue = 122,
    Rpc = 131,
}

public static class ProtocolKeys
{
    /// <summary>Client-to-server keystream (NetCore.KeyC2S).</summary>
    public static readonly byte[] ClientToServer = [222, 49, 181, 25, 122, 248, 4, 44];

    /// <summary>Server-to-client keystream (NetCore.KeyS2C).</summary>
    public static readonly byte[] ServerToClient = [90, 184, 98, 252, 21, 9, 125, 62];
}

/// <summary>
/// 6-byte frame header: checksum | type | size (big-endian). The checksum is not a
/// security control - it is recomputed from type+size only.
/// </summary>
public static class FrameHeader
{
    public const int Length = 6;

    private const int CheckSumKey = 92;
    private const int CheckSumMod = 30;
    private const int MsgTypeMul = 3;

    public static byte CalcChecksum(byte messageType, uint messageSize)
    {
        return (byte)((int)(((uint)(messageType * MsgTypeMul) + messageSize) % CheckSumMod) ^ CheckSumKey);
    }

    public static byte[] Encode(byte messageType, uint messageSize)
    {
        var buf = new byte[Length];
        Write(messageType, messageSize, buf);
        return buf;
    }

    public static void Write(byte messageType, uint messageSize, byte[] buffer)
    {
        buffer[0] = CalcChecksum(messageType, messageSize);
        buffer[1] = messageType;
        buffer[2] = (byte)(messageSize >> 24);
        buffer[3] = (byte)(messageSize >> 16);
        buffer[4] = (byte)(messageSize >> 8);
        buffer[5] = (byte)messageSize;
    }

    public static bool TryDecode(ReadOnlySpan<byte> buffer, out byte messageType, out uint messageSize)
    {
        messageType = 0;
        messageSize = 0;
        if (buffer.Length < Length) return false;

        var stored = buffer[0];
        var type = buffer[1];
        var size = ((uint)buffer[2] << 24) | ((uint)buffer[3] << 16) | ((uint)buffer[4] << 8) | buffer[5];

        if (CalcChecksum(type, size) != stored) return false;

        messageType = type;
        messageSize = size;
        return true;
    }
}
