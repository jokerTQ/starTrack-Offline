using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 新人嘉年华: the first-open clock, the seven-day request board and the per-request claim ledger.
///
/// The protocol is three requests and three replies, all on one channel:
///
///   Start   3 -> 19  first open only; stamps start_time and answers the same JSON as Sync
///   Sync    1 -> 17  every later open; start_time, remain_time and the received table
///   Receive 2 -> 18  one row id in uint32[1]; intargs back are [errno, row id, 1]
///
/// The client's panel sends Start only while its own StartTime is 0
/// (PanelBeginnerCarnival.cs:112-119), so the server is the one that decides when the seven days
/// began. `remain_time` is only ever drawn as a countdown (PanelBeginnerCarnival.cs:239-253); the
/// package has no duration column, so the seven-day length is the table's own last day and the quick
/// bar's `_CARNIVAL_DAY_COUNT = 7`. The days themselves are not time-gated: `IsDayOpened` reads the
/// table's FinalDay, which is always 7, so the clock is presentation, not a gate on a claim.
///
/// A type-1 row is the achievement's own reward. The client's success handler calls
/// `RewardUtil.ShowAchievementRewardContent(achievement)` for it and `ShowGiftBoxRewardContent(reward)`
/// for a type-2 row (PanelBeginnerCarnival.cs:286-299), so the server pays the matching table entries
/// and records the row id; the reward is paid once even if the achievement's own claim path already
/// touched it, because `IsRequestRewardReceived` treats a claimed achievement as received too
/// (BeginnerCarnivalUtil.cs:36-58).
///
/// A type-2 row waits for every type-1 row of its day, exactly the loop
/// `BeginnerCarnivalUtil.IsDayClearRewardReceivable` runs. The reward is the gift box the row names
/// (28601-28607), read from the same export as the rest of the table.
/// </summary>
public sealed partial class GameSession
{
    private const uint CarnivalSyncRequest = 1;
    private const uint CarnivalReceiveRequest = 2;
    private const uint CarnivalStartRequest = 3;

    private const uint CarnivalSyncReply = 17;
    private const uint CarnivalReceiveReply = 18;
    private const uint CarnivalStartReply = 19;

    private const int CarnivalSuccess = 0;
    private const int CarnivalReceiveError = 18;

    /// <summary>
    /// The table's last day is 7 and the quick bar's `_CARNIVAL_DAY_COUNT` is 7; the package carries no
    /// duration row. `remain_time` is display-only, so this is the only place the number is stated.
    /// </summary>
    private const int CarnivalDurationSeconds = 7 * 24 * 60 * 60;

    public IReadOnlyList<SyncChannels.Reply> HandleBeginnerCarnivalRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            // A claim can arrive after the condition became true but before the five-second
            // achievement poll; evaluate first so both paths read the same answer.
            UnlockCarnivalAchievements();
            return rpc.Cmd() switch
            {
                CarnivalSyncRequest => [CarnivalReply(CarnivalSyncReply, CarnivalSyncJson())],
                CarnivalStartRequest => [CarnivalReply(CarnivalStartReply, StartCarnival())],
                CarnivalReceiveRequest => ReceiveCarnival((int)rpc.Arg(1)),
                _ => [],
            };
        }
    }

    private string StartCarnival()
    {
        // Start is only sent while the client's own copy reads 0. A second one (a stale panel, a
        // reconnect that raced the reply) must not restart the seven days.
        if (_progress.CarnivalStartTime == 0) _progress.CarnivalStartTime = Now();
        return CarnivalSyncJson();
    }

    private string CarnivalSyncJson()
    {
        var remain = _progress.CarnivalStartTime == 0
            ? 0
            : Math.Max(0, _progress.CarnivalStartTime + CarnivalDurationSeconds - Now());
        return JsonSerializer.Serialize(new
        {
            start_time = _progress.CarnivalStartTime,
            remain_time = remain,
            received_table = _progress.CarnivalReceived
                .OrderBy(pair => pair.Key)
                .ToDictionary(pair => pair.Key, pair => pair.Value),
        });
    }

    private IReadOnlyList<SyncChannels.Reply> ReceiveCarnival(int bcId)
    {
        if (!CarnivalTables.RowById.TryGetValue(bcId, out var row))
            return [CarnivalReceiveRefusal(bcId)];
        if (_progress.CarnivalReceived.ContainsKey(bcId))
            return [CarnivalReceiveRefusal(bcId)];
        return row.IsRequest ? ReceiveCarnivalRequest(row) : ReceiveCarnivalDay(row);
    }

    private IReadOnlyList<SyncChannels.Reply> ReceiveCarnivalRequest(CarnivalTables.Row row)
    {
        if (!CarnivalTables.AchievementById.TryGetValue(row.achievement, out var achievement) ||
            !_progress.Achievements.ContainsKey(achievement.id))
            return [CarnivalReceiveRefusal(row.id)];

        var replies = new List<SyncChannels.Reply>();
        if (achievement.RewardType != 0 &&
            !_progress.AchievementClaims.ContainsKey(achievement.id))
        {
            // The achievement's reward is what the panel's report draws. If this export ever names a
            // reward the server cannot express, the claim stays unrecorded and the row unclaimed.
            if (!TryGrantReward(achievement.RewardType, achievement.RewardId, achievement.RewardAmount,
                    out var paid))
                return [CarnivalReceiveRefusal(row.id)];
            _progress.AchievementClaims[achievement.id] = Now();
            replies.AddRange(paid);
        }

        _progress.CarnivalReceived[row.id] = 1;
        replies.Add(CarnivalReceiveSuccess(row.id));
        return replies;
    }

    private IReadOnlyList<SyncChannels.Reply> ReceiveCarnivalDay(CarnivalTables.Row row)
    {
        if (!CarnivalTables.GiftBoxes.TryGetValue(row.reward, out var entries))
            return [CarnivalReceiveRefusal(row.id)];

        // The client's own day gate walks every request of the day; the server repeats it so a client
        // that skipped the greyed-out button cannot collect the box early.
        foreach (var request in CarnivalTables.RequestsOfDay(row.day))
            if (!CarnivalTables.AchievementById.TryGetValue(request.achievement, out var achievement) ||
                !_progress.Achievements.ContainsKey(achievement.id))
                return [CarnivalReceiveRefusal(row.id)];

        var replies = new List<SyncChannels.Reply>();
        ApplyCarnivalGift(entries, replies);
        _progress.CarnivalReceived[row.id] = 1;
        replies.Add(CarnivalReceiveSuccess(row.id));
        return replies;
    }

    private void ApplyCarnivalGift(IReadOnlyList<CarnivalTables.GiftEntry> entries,
        List<SyncChannels.Reply> replies)
    {
        var items = false;
        foreach (var entry in entries)
            ApplyGiftEntry(entry.type, entry.id, entry.amount, replies, ref items);
        if (items) replies.Add(BackpackReply());
    }

    /// <summary>
    /// The achievements the carnival requests point at, unlocked from the conditions the export
    /// names. They are type-8 rows with no trigger, so the trigger loop above cannot see them; their
    /// reward is paid through the carnival Receive path, which is why they are not in
    /// <see cref="AchievementTables"/> and cannot be claimed from the achievement panel.
    /// </summary>
    private void UnlockCarnivalAchievements()
    {
        var time = Now();
        foreach (var achievement in CarnivalTables.Achievements)
        {
            if (_progress.Achievements.ContainsKey(achievement.id)) continue;
            if (!CarnivalTables.Achieved(achievement, _progress)) continue;
            _progress.Achievements[achievement.id] = time;
            // reward_point is 0 on every type-8 row, so the point event this pair would describe is
            // not emitted; the id event is what makes the panel's achievement model change.
            _achievementEvents.Enqueue(new(achievement.id, time, AchievementPoints(), AchievementPoints()));
        }
    }

    /// <summary>
    /// The achieved carnival rows whose reward has not been paid. The request tile's received mark
    /// (`BeginnerCarnivalUtil.IsRequestRewardReceived`) reads the received table, and otherwise falls
    /// back to "achievement no longer unrewarded"; init's reward list is the only place the client
    /// learns that flag for rows earned before login. Without them a request cleared last session
    /// paints 已领奖 and raises no red dot even though the server has paid nothing.
    /// </summary>
    private int[] UnclaimedCarnivalAchievements() => _progress.Achievements.Keys
        .Where(id => CarnivalTables.AchievementById.ContainsKey(id) &&
                     !_progress.AchievementClaims.ContainsKey(id) &&
                     !CarnivalTables.Rows.Any(row =>
                         row.achievement == id && _progress.CarnivalReceived.ContainsKey(row.id)))
        .OrderBy(id => id)
        .ToArray();

    /// <summary>
    /// The prologue battle numbers are not stage ids (1007/1013/1024 are non-battle rows), so an
    /// older export's 1000+N arithmetic could unlock 战斗（15） off 战斗（12）'s clear. A save that
    /// already holds such a row cannot un-receive the reward, but the claimable state is reset so the
    /// row is locked until the stage it actually names is cleared. Correct rows are untouched.
    /// </summary>
    internal void RepairCarnivalTrainingAchievements()
    {
        foreach (var achievement in CarnivalTables.Achievements)
        {
            if (achievement.condition.kind != "training_cleared") continue;
            if (!_progress.Achievements.ContainsKey(achievement.id)) continue;
            if (CarnivalTables.Achieved(achievement, _progress)) continue;
            _progress.Achievements.Remove(achievement.id);
            _progress.AchievementClaims.Remove(achievement.id);
            foreach (var row in CarnivalTables.Rows.Where(row => row.achievement == achievement.id))
                _progress.CarnivalReceived.Remove(row.id);
        }
    }

    private SyncChannels.Reply CarnivalReply(uint cmd, string json) =>
        new(RpcChannels.S2C_PlayerBeginnerCarnival, cmd, IntArgs: [0], Json: [json], EchoId: true);

    private static SyncChannels.Reply CarnivalReceiveSuccess(int id) =>
        new(RpcChannels.S2C_PlayerBeginnerCarnival, CarnivalReceiveReply,
            IntArgs: [CarnivalSuccess, (uint)id, 1], EchoId: true);

    private static SyncChannels.Reply CarnivalReceiveRefusal(int id) =>
        new(RpcChannels.S2C_PlayerBeginnerCarnival, CarnivalReceiveReply,
            IntArgs: [CarnivalReceiveError, (uint)id, 0], EchoId: true);
}
