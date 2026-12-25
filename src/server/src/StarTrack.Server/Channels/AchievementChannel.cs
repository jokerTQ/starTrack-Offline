using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// PlayerAchievement, the first subsystem SceneSync waits on.
///
/// The client sends InitData and, once the init data is accepted, keeps polling for newly
/// unlocked achievements every five seconds. Only an Empty poll reply clears the poll flag, so
/// that is what lets the sync loop move on. The account state behind the replies lives in
/// <see cref="Game.GameSession.HandleAchievementRequest"/>; this channel only unpacks the op id
/// and int argument and ships each frame.
/// </summary>
public static class AchievementChannel
{
    public const uint RequestInitData = 17;
    public const uint RequestPoll = 18;
    public const uint RequestRoleExchangeData = 21;

    public const uint ReplyInitData = 33;
    public const uint ReplyEmpty = 35;
    public const uint ReplyRoleExchangeData = 38;

    public static RpcChannel Bind() => new(RpcChannels.C2S_PlayerAchievement, Handle);

    private static async Task Handle(ClientConnection conn, RpcMessage rpc, CancellationToken ct)
    {
        var cmd = rpc.PopUint32(0);
        var id = rpc.PopUint64(0);
        // The request carries a third bucket only for Reward, where it is the achievement id.
        var arg = rpc.Uint32.Count > 1 && rpc.Uint32[1].Count > 0 ? rpc.Uint32[1][0] : 0;

        // The unlock flash rides in the same batch but on the notification channel, so it must not
        // echo this request's op id -- see SyncChannels.ForRequest.
        foreach (var reply in conn.Session.HandleAchievementRequest(cmd, id, arg))
            await conn.Send(MessageType.Rpc, new ClientMessage
            {
                RpcPack = { SyncChannels.Build(SyncChannels.ForRequest(reply, RpcChannels.C2S_PlayerAchievement), id) },
            }, ct);
    }
}
