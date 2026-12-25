using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The free-AP panel: two fixed daily windows (12:00-14:00 and 18:00-20:00 in the shipped table),
/// each claim worth 50 AP.
///
/// The client decides whether the button is live by rebuilding today's window from the design row
/// and comparing it against the clock we hand it in TrainingEvent.Sync; it never adds AP itself.
/// The server therefore has to gate the claim on the same window, remember the claim timestamp in
/// the sync payload, and hand the AP over through the ordinary Energy update. `received_time` is
/// what the panel reads to grey out a window already used today.
///
/// Both the clock and `received_time` are ServerClock's local-wall-clock frame, because the client
/// compares the stored timestamp against a window built out of that same clock
/// (LimitedRewardUtil.cs:28-36 -> EpochTime.ToDateTime). A claim stamped in true UTC would look
/// like it happened outside the window and the button would come back for a second payout.
/// </summary>
public sealed partial class GameSession
{
    private const uint LimitedRewardSyncReply = 17;
    private const uint LimitedRewardReceiveReply = 18;

    private const int LimitedRewardSuccess = 0;
    private const int LimitedRewardReceiveError = 18;
    private const int LimitedRewardCooldown = 255;

    public IReadOnlyList<SyncChannels.Reply> HandleLimitedRewardRequest(RpcMessage rpc) =>
        HandleLimitedRewardRequest(rpc, ServerClock.Now);

    internal IReadOnlyList<SyncChannels.Reply> HandleLimitedRewardRequest(RpcMessage rpc, DateTime now)
    {
        lock (_progress)
        {
            return rpc.Cmd() switch
            {
                1 => [SyncLimitedReward()],
                2 => ReceiveLimitedReward((int)rpc.Arg(1), now),
                _ => [],
            };
        }
    }

    private SyncChannels.Reply SyncLimitedReward() => new(
        RpcChannels.S2C_PlayerLimitedReward, LimitedRewardSyncReply,
        IntArgs: [(uint)LimitedRewardSuccess],
        Json: [JsonSerializer.Serialize(new { received_time = _progress.FreeApReceived })],
        EchoId: true);

    private IReadOnlyList<SyncChannels.Reply> ReceiveLimitedReward(int rewardId, DateTime now)
    {
        // Unknown ids are refused rather than created: the panel only offers FreeApIDs {1, 2}.
        if (LimitedRewardTables.RowFor(rewardId) is not { } row)
            return [RefuseLimitedReward(LimitedRewardReceiveReply, LimitedRewardReceiveError)];

        if (!LimitedRewardTables.IsOpen(row, now))
            return [RefuseLimitedReward(LimitedRewardReceiveReply, LimitedRewardCooldown)];

        // One claim per row per day, read in the same frame the client stamps claims with. Claims
        // saved before the frame moved read eight hours early, which is still enough to block a
        // second payout of the same row on the same day.
        if (_progress.FreeApReceived.TryGetValue(rewardId, out var previous))
        {
            if (ServerClock.Of(previous).Date == now.Date)
                return [RefuseLimitedReward(LimitedRewardReceiveReply, LimitedRewardCooldown)];
        }

        var epoch = ServerClock.EpochOf(now);
        _progress.FreeApReceived[rewardId] = epoch;

        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerLimitedReward, LimitedRewardReceiveReply,
                IntArgs: [LimitedRewardSuccess, (uint)rewardId, (uint)epoch], EchoId: true),
        };
        ApplyEnergy(row.energy, replies);
        return replies;
    }

    private static SyncChannels.Reply RefuseLimitedReward(uint cmd, int errno) => new(
        RpcChannels.S2C_PlayerLimitedReward, cmd, IntArgs: [(uint)errno], EchoId: true);
}
