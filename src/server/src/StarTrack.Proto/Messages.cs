namespace StarTrack.Proto;

public sealed class LoginMessage
{
    public string Username { get; set; } = string.Empty;
    public byte[] Password { get; set; } = [];
    public string JsonData { get; set; } = string.Empty;
}

public sealed class LoginReplyMessage
{
    public bool Success { get; set; }
    public uint Errno { get; set; }
}

public sealed class QueueReplyMessage
{
    public uint Status { get; set; }
    public uint Index { get; set; }
    public uint WaitTime { get; set; }
}

/// <summary>
/// The rpc.Rpc envelope. Each outer list entry is one bucket message; the client
/// addresses arguments positionally, e.g. pop_uint32(r, 2) reads uint32[2].args[0].
/// </summary>
public sealed class RpcMessage
{
    public int Index { get; set; }
    public byte[]? Uid { get; set; }
    public List<List<uint>> Uint32 { get; } = [];
    public List<List<ulong>> Uint64 { get; } = [];
    public List<List<int>> Sint32 { get; } = [];
    public List<List<long>> Sint64 { get; } = [];
    public List<List<double>> Double { get; } = [];
    public List<List<byte[]>> String { get; } = [];
}

public enum QueueReplyStatus
{
    Waiting = 11,
    Ready = 12,
    ErrorClientChanged = 91,
    ErrorInvalidStatus = 92,
}

/// <summary>The titan.Client outer envelope.</summary>
public sealed class ClientMessage
{
    public uint Cmd { get; set; }
    public LoginMessage? Login { get; set; }
    public LoginReplyMessage? LoginReply { get; set; }
    public QueueReplyMessage? QueueReply { get; set; }
    public List<RpcMessage> RpcPack { get; } = [];
}
