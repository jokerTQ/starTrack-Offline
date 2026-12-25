using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 每日成就's 06:00 boundary. The client only draws the countdown from the init frame's
/// `expiration` list and clears a row from the `Expired` result; the server has to retire the
/// previous day's rows and replace the three daily counters (探索/战斗训练/素材), otherwise every
/// day would either stay completed or re-unlock from a lifetime counter.
///
/// Which rows are daily is the design table's own top-level tab (`period` 1, exported from the
/// 91/92/93/94 tab rows), not a guessed id range: 活动 also uses expire=1 but is event-scoped, so
/// it must not be swept by the daily clock. The weekly/monthly tabs are left for the same reason
/// their counters are absent from this slice.
/// </summary>
public sealed partial class GameSession
{
    private readonly Queue<(int Type, int Id, int V1, int V2)> _achievementExpiryEvents = new();
    private string? _dailyAchievementCycleSeen;

    /// <summary>How many of today's runs the daily ladders count, from the lifetime entrance ledger.</summary>
    private int DailyStageRuns(bool exploration)
    {
        var baseline = exploration
            ? _progress.DailyAchievements.ExplorationBaseline
            : _progress.DailyAchievements.TrainingBaseline;
        return Math.Max(0, LifetimeStageRuns(exploration) - baseline);
    }

    private int LifetimeStageRuns(bool exploration) => _progress.TrainingEntrance
        .Where(pair => exploration
            ? EarlyMainlineData.ExplorationStages.ContainsKey(pair.Key)
            : EarlyMainlineData.Training.ContainsKey(pair.Key))
        .Sum(pair => pair.Value);

    /// <summary>Materials acquired since the cycle opened, not the current stack.</summary>
    private int DailyMaterialsCollected() =>
        Math.Max(0, _progress.DailyAchievements.MaterialsCollected -
                    _progress.DailyAchievements.MaterialsBaseline);

    private int DailyProductionRuns() =>
        Math.Max(0, _progress.DailyAchievements.ProductionCount -
                    _progress.DailyAchievements.ProductionBaseline);

    /// <summary>Existing bag stock, used only to seed a save that predates the counter.</summary>
    private int LifetimeMaterialStack() => _progress.Items
        .Where(pair => AchievementTables.MaterialItems.Contains(pair.Key))
        .Sum(pair => pair.Value);

    /// <summary>
    /// Opens today's window if the saved one is stale, retiring every daily achievement and claim
    /// first. Returns the notifier removals; the poll path drains the Expired/ExpirationChanged
    /// results the next time the client asks.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> EnsureDailyAchievements(DateTime utcNow)
    {
        lock (_progress)
        {
            return EnsureDailyAchievementsLocked(utcNow, out _);
        }
    }

    private IReadOnlyList<SyncChannels.Reply> EnsureDailyAchievementsLocked(DateTime utcNow, out bool crossed)
    {
        crossed = false;
        var key = EarlyMainlineData.DailyCycleKey(utcNow);
        if (key == "static" || _progress.DailyAchievements.Cycle == key) return [];

        var firstWindow = _progress.DailyAchievements.Cycle.Length == 0;
        var replies = new List<SyncChannels.Reply>();
        var updates = new List<NotificationEditRow>();

        if (!firstWindow)
        {
            crossed = true;
            var pointsBefore = AchievementPoints();
            foreach (var row in AchievementTables.Rows.Where(row => row.Period == 1))
            {
                if (!_progress.Achievements.Remove(row.Id)) continue;
                _progress.AchievementClaims.Remove(row.Id);
                if (row.Notification > 0 && _progress.Notifications.Remove(row.Notification))
                    updates.Add(new NotificationEditRow(NotificationRemove, row.Notification, 0));
                _achievementExpiryEvents.Enqueue((4, row.Id, 0, 0));
            }
            var pointsAfter = AchievementPoints();
            if (pointsAfter != pointsBefore)
                _achievementExpiryEvents.Enqueue((2, 0, pointsBefore, pointsAfter));
        }

        var daily = _progress.DailyAchievements;
        daily.Cycle = key;
        // Stage runs start from what the lifetime ledger already held, so historical runs are not
        // re-counted as "today". The material counter needs the opposite first reading: a save
        // that predates the counter has only its current stack, and the 201 reward's materials
        // were meant to count for the day the save is first opened. From the next 06:00 on both
        // baselines are the previous window's snapshot.
        daily.ExplorationBaseline = LifetimeStageRuns(exploration: true);
        daily.TrainingBaseline = LifetimeStageRuns(exploration: false);
        daily.MaterialsCollected = Math.Max(daily.MaterialsCollected, LifetimeMaterialStack());
        daily.MaterialsBaseline = firstWindow ? 0 : daily.MaterialsCollected;
        daily.ProductionBaseline = daily.ProductionCount;

        // A fresh init carries the deadline already; only a live crossover needs the result frame.
        var next = EarlyMainlineData.NextDailyCycleUnix(utcNow);
        if (!firstWindow && next > 0)
            _achievementExpiryEvents.Enqueue((5, 1, (int)next, 1));
        if (updates.Count > 0) replies.Add(PushNotification(updates));
        return replies;
    }

    /// <summary>
    /// Live crossover: whichever socket crosses 06:00 first retires the rows, and a co-tenant
    /// socket has to clear the copy its own client still holds. The saved key is already current
    /// there, so the same Expired/ExpirationChanged results are queued without removing anything.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> DailyAchievementResetPushes()
    {
        lock (_progress)
        {
            var replies = EnsureDailyAchievementsLocked(DateTime.UtcNow, out var crossed);
            var key = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
            if (_dailyAchievementCycleSeen is null)
            {
                _dailyAchievementCycleSeen = key;
                return replies;
            }
            if (_dailyAchievementCycleSeen == key) return replies;
            // A co-tenant socket may already have performed the removal. Its saved key is current,
            // so this session has no rows of its own to name; the expirations are still the same.
            if (!crossed)
            {
                var next = EarlyMainlineData.NextDailyCycleUnix(DateTime.UtcNow);
                if (next > 0) _achievementExpiryEvents.Enqueue((5, 1, (int)next, 1));
            }
            _dailyAchievementCycleSeen = key;
            return replies;
        }
    }
}
