using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// The TitanStack session keep-alive channel. After login the client sends
/// PlayerSessionServerCmd(cmd, id) with cmd = HeartbeatRequest and waits for
/// PlayerSessionClientCmd(cmd = HeartbeatReply, id) echoing the same op id, or it counts the
/// loss and eventually drops the connection.
/// </summary>
public static class SessionChannel
{
    public const uint NotifySessionEstablished = 1;
    public const uint NotifySessionClosed = 2;
    public const uint HeartbeatRequest = 16;
    public const uint HeartbeatReply = 17;

    public static RpcChannel Bind() => new(RpcChannels.C2S_PlayerSession, Handle);

    /// <summary>
    /// The push that lets the client leave the login scene. It carries no payload the client
    /// reads, but the empty bucket #1 and string bucket #0 must still exist because
    /// PlayerSessionClientCmdRT pops them positionally.
    /// </summary>
    public static RpcMessage NotifyEstablished()
    {
        var rpc = new RpcMessage { Index = RpcChannels.S2C_PlayerSession };
        rpc.PushUint32(NotifySessionEstablished);
        rpc.PushUint64(0);
        rpc.PushUint32Array([]);
        rpc.PushJsonArray([]);
        return rpc;
    }

    private static async Task Handle(ClientConnection conn, RpcMessage rpc, CancellationToken ct)
    {
        var cmd = rpc.PopUint32(0);
        var id = rpc.PopUint64(0);

        if (cmd != HeartbeatRequest)
        {
            return;
        }

        var reply = new RpcMessage { Index = RpcChannels.S2C_PlayerSession };
        reply.PushUint32(HeartbeatReply);
        reply.PushUint64(id);
        reply.PushUint32Array([]);
        reply.PushJsonArray([]);

        await conn.Send(MessageType.Rpc, new ClientMessage { RpcPack = { reply } }, ct);
    }
}
