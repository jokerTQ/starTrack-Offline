using StarTrack.Proto;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

public static class TrainingEventChannel
{
    public const uint Sync = 1, Execute = 2, Rush = 4;
    public const uint SyncReply = 17, ExecuteReply = 18, RushReply = 20, BattleEnd = 21;

    public static RpcChannel Bind() => new(RpcChannels.C2S_PlayerTrainingEvent, Handle);

    private static async Task Handle(ClientConnection conn, RpcMessage rpc, CancellationToken ct)
    {
        var replies = rpc.Cmd() switch
        {
            // The panel's own sync is the first moment its book may open: the 自动战斗 page (tutorial
            // 31) is a type-2 row, so the server has to push it. Once per account.
            // The panel's own sync is also the first moment the list's hand may show: 9068 is started
            // with the challenge chain but only armed here, so its bubble never hangs over the city.
            // The panel's book page (56 属性相克) is NOT pushed here: this sync also fires at login
            // and behind an open panel, where a 528 is queued and then spent unseen. It goes out on
            // the 挑战 press instead, so it lands as the fight's first page.
            Sync => [.. new[] { conn.Session.TrainingSyncReply() }, .. conn.Session.ArmTrainingGuide()],
            Execute => conn.Session.ExecuteTraining((int)rpc.Arg(1)),
            3 => [new SyncChannels.Reply(RpcChannels.S2C_PlayerTrainingEvent, 19, IntArgs: [19], EchoId: true)],
            // SendRushReq packs [training id, execute count] into one uint32 array bucket.
            Rush => conn.Session.RushTraining((int)rpc.Arg(1),
                rpc.Uint32.Count > 1 && rpc.Uint32[1].Count > 1 ? (int)rpc.Uint32[1][1] : 0),
            _ => [],
        };
        var id = rpc.Uint64.Count > 0 && rpc.Uint64[0].Count > 0 ? rpc.Uint64[0][0] : 0UL;
        // Execute answers on this channel and then pushes battle/quest/energy frames, which must not
        // carry this request's op id (SyncChannels.ForRequest).
        foreach (var reply in replies)
            await conn.Send(MessageType.Rpc, new ClientMessage
            {
                RpcPack = { SyncChannels.Build(SyncChannels.ForRequest(reply, RpcChannels.C2S_PlayerTrainingEvent), id) },
            }, ct);
    }
}
