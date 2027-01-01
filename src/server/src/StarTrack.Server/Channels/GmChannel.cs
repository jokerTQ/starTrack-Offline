using Microsoft.Extensions.Logging;
using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// The dev console's inbound side. <c>ServerRpc.PlayerGmServerCmd</c> pushes the command as one
/// string bucket and its arguments as a second, so joining every bucket rebuilds what was typed.
/// The console UI is the usual way in, but the battle scene also binds the V key to "battle end",
/// which is the only command reachable without a working click gate.
/// </summary>
public static class GmChannel
{
    public static RpcChannel Bind(ILogger logger) =>
        new(RpcChannels.C2S_PlayerGm, (conn, rpc, ct) => Handle(conn, logger, rpc, ct));

    public static async Task Handle(ClientConnection conn, ILogger logger, RpcMessage rpc, CancellationToken ct)
    {
        var text = string.Join(' ', rpc.String.SelectMany(b => b.Select(System.Text.Encoding.UTF8.GetString)));
        logger.LogInformation("gm command {Command}", text);
        if (text == "battle exit" || text.StartsWith("battle exit ", StringComparison.Ordinal))
        {
            // Test escape hatch: abandon the live fight, clear its resume record, and answer the
            // console/page so it can restart to a clean scene.
            conn.Session.ForceExitBattle();
            logger.LogInformation("gm battle exit: abandoned active battle for {Account}", conn.Session.Account);
            var reply = new SyncChannels.Reply(RpcChannels.S2C_PlayerGm, 1u,
                StringBuckets: [["battle"], ["exit"], ["已强制退出战斗"]]);
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { SyncChannels.Build(reply, id: 0) } }, ct);
            return;
        }
        if (text.StartsWith("battle end", StringComparison.Ordinal))
        {
            foreach (var frame in conn.Session.ForceEndBattle())
            {
                await conn.Send(MessageType.Rpc,
                    new ClientMessage { RpcPack = { SyncChannels.Build(frame, id: 0) } }, ct);
            }
            return;
        }
        // `save put/load/list/del` — the GM console's 「存档」tab. These read/write save_snapshot, so
        // they are async and run straight from here: this batch already holds the account gate, and
        // the store's gate-taking variants would deadlock against it.
        if (text == "save" || text.StartsWith("save ", StringComparison.Ordinal))
        {
            var saveCmd = rpc.JsonArgs(0).FirstOrDefault() ?? "";
            var saveArgs = rpc.JsonArgs(1).ToList();
            try
            {
                foreach (var frame in await conn.Session.HandleGmSaveRequestAsync(saveCmd, saveArgs, ct))
                {
                    await conn.Send(MessageType.Rpc,
                        new ClientMessage { RpcPack = { SyncChannels.Build(frame, id: 0) } }, ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "gm save command {Command} failed", text);
                await conn.Send(MessageType.Rpc, new ClientMessage
                {
                    RpcPack =
                    {
                        SyncChannels.Build(new SyncChannels.Reply(RpcChannels.S2C_PlayerGm, 0u,
                            StringBuckets: [[saveCmd], saveArgs.ToArray(), [ex.Message]]), id: 0),
                    },
                }, ct);
            }
            return;
        }
        // `dgn enter/list/next/interact` are acknowledged so DungeonGlobalComponent runs the client-side
        // entry; the actual dungeon request still goes through C2S_PlayerDungeon and its gates.
        IReadOnlyList<SyncChannels.Reply> replies;
        try
        {
            replies = conn.Session.HandleGmRequest(rpc);
        }
        catch (Exception ex)
        {
            // A dev command must not drop the socket: answer the console with a failure it can show.
            logger.LogError(ex, "gm command {Command} failed", text);
            var cmd = rpc.JsonArgs(0).FirstOrDefault() ?? "";
            var args = rpc.JsonArgs(1).ToList();
            await conn.Send(MessageType.Rpc, new ClientMessage
            {
                RpcPack =
                {
                    SyncChannels.Build(new SyncChannels.Reply(RpcChannels.S2C_PlayerGm, 0u,
                        StringBuckets: [[cmd], args.ToArray(), [ex.Message]]), id: 0),
                },
            }, ct);
            return;
        }
        foreach (var frame in replies)
        {
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { SyncChannels.Build(frame, id: 0) } }, ct);
        }
    }
}
