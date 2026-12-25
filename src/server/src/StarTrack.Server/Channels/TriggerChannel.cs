using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// The main story driver.
///
/// The client carries TriggerForm itself and asks whether a design trigger may run. A successful
/// reply fires client-native AVG/panel handlers; quest, battle, energy and reward state that has no
/// local action handler is applied by GameSession.
///
/// This is also the reply the exploration scene cannot finish loading without: AvgPlayerCtrl
/// registers "AvgTrigger" in the always-show panel list when it sends a trigger and only removes
/// it here, which is what pins the Loading overlay on screen.
/// </summary>
public static class TriggerChannel
{
    public const uint RequestTrigger = 256;
    public const uint ReplyTrigger = 512;

    /// <summary>
    /// CTutorialTriggerQuestHnd.OnBtnClick: the 跳过 button names the completion rows it is allowed to
    /// skip instead of playing them. The client awaits no reply, so only the frames those rows owe go
    /// back -- but they have to go back, or the tutorial quest stays pending on the server while the
    /// client has already walked past it (#42).
    /// </summary>
    public const uint SkipTriggers = 257;

    public static RpcChannel Bind(ILogger logger) =>
        new(RpcChannels.C2S_PlayerTrigger, (conn, rpc, ct) => Handle(conn, logger, rpc, ct));

    private static async Task Handle(
        ClientConnection conn, ILogger logger, RpcMessage rpc, CancellationToken ct)
    {
        if (rpc.Cmd() == SkipTriggers)
        {
            // Every row the client lists was built from the client_triggerable half of the table, and
            // the gate still has to approve it: a skip is the same completion the normal request would
            // have sent, only without the tutorial.
            var skipped = rpc.UintArgs(1);
            foreach (var id in skipped)
                logger.LogInformation("skip request {TriggerId} for {Account}", id, conn.Session.Account);
            foreach (var effect in conn.Session.SkipTutorialTriggers(skipped))
                await conn.Send(MessageType.Rpc, new ClientMessage { RpcPack = { SyncChannels.Build(effect, id: 0) } }, ct);
            return;
        }

        if (rpc.Cmd() != RequestTrigger)
        {
            return;
        }

        var triggerId = rpc.Arg(1);
        // Chapter 1's step-4 guide action 10002 names a dead AVG (29041). Approval would make the
        // client's AvgActionParser play it; answer the request as refused and send the map switch
        // ourselves instead, which is what CN19 actually shows.
        var guideFrames = new List<SyncChannels.Reply>();
        if (conn.Session.TryWorldMapGuide((int)triggerId, guideFrames))
        {
            await conn.Send(MessageType.Rpc, new ClientMessage
            {
                RpcPack =
                {
                    SyncChannels.Build(new SyncChannels.Reply(RpcChannels.S2C_PlayerTrigger,
                        ReplyTrigger, IntArgs: [0u, triggerId]), id: 0),
                },
            }, ct);
            foreach (var frame in guideFrames)
                await conn.Send(MessageType.Rpc, new ClientMessage
                {
                    RpcPack = { SyncChannels.Build(frame, id: 0) },
                }, ct);
            return;
        }
        var approved = conn.Session.CanRunTrigger(triggerId);
        logger.LogInformation("{Decision} trigger {TriggerId} for {Account}",
            approved ? "approved" : "rejected", triggerId, conn.Session.Account);

        // HandleTriggerCmd reads intargs[0] as the success flag and intargs[1] as the id, and
        // ClientRpcBase.dispatch throws if the bucket holds fewer than two, so echo both.
        var reply = SyncChannels.Build(
            new SyncChannels.Reply(RpcChannels.S2C_PlayerTrigger, ReplyTrigger,
                IntArgs: [approved ? 1u : 0u, triggerId]),
            id: 0);

        await conn.Send(MessageType.Rpc, new ClientMessage { RpcPack = { reply } }, ct);

        // Approving a trigger runs its design row: the state the client cannot change itself is
        // applied here, and the frames come back in the order the row declares its actions.
        if (!approved) return;
        foreach (var effect in conn.Session.EnterStartingCity().Concat(conn.Session.RunClientTrigger(triggerId)))
        {
            var frame = SyncChannels.Build(effect, id: 0);
            await conn.Send(MessageType.Rpc, new ClientMessage { RpcPack = { frame } }, ct);
        }
    }
}
