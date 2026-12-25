using StarTrack.Proto;

namespace StarTrack.Server.Channels;

/// <summary>
/// Builds the four-argument reply the generated TitanStack Player*ClientCmd classes pop:
/// reply command, op id, errno, json payload.
/// </summary>
public static class PlayerRpc
{
    /// <param name="id">
    /// Must be the request's op id echoed back verbatim. Each Player* subsystem ends its
    /// OnClientCmdReceived with GetManagedAsyncOp(id).Done(...), and SceneSync blocks on that op,
    /// so an echoed-but-wrong id leaves the sync scene spinning forever.
    /// </param>
    /// <param name="errno">
    /// Zero is Success for every subsystem's errno enum; anything else routes the reply into the
    /// error branch instead of the data handler.
    /// </param>
    public static RpcMessage Reply(int channel, uint cmd, ulong id, uint errno, string json)
    {
        var rpc = new RpcMessage { Index = channel };
        rpc.PushUint32(cmd);
        rpc.PushUint64(id);
        rpc.PushUint32(errno);
        rpc.PushJson(json);
        return rpc;
    }

    public static RpcMessage Ok(int channel, uint cmd, ulong id, string json = "") =>
        Reply(channel, cmd, id, 0, json);
}
