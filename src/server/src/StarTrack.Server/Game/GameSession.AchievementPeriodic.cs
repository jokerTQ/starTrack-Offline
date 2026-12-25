using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 每周/每月成就's windows. 每日成就 already retires on the daily 06:00 key; the other two
/// limited-time tabs need the same clock or a completed row would stay completed forever and the
/// client's countdown would have nothing to count down to.
///
/// The boundaries are the same 06:00 the daily quests and the training panels use: weekly is the
/// local Monday 06:00 and monthly the first-of-month 06:00 (see EarlyMainlineData). The rows the
/// window retires are the design table's own top-level tab (`period` 2/3), never a guessed id range.
///
/// The measurements behind the rows are a mix of two shapes. The lifetime ledgers that only grow
/// (S-Breaks, stage runs, enemies, role level-ups) are read as "now minus the window's opening
/// baseline", exactly like the daily ladders. The counters that are events rather than totals
/// (世界讨伐 participation/damage, awakenings, gacha draws, stone productions, daily-quest clears)
/// are incremented at their action sites and zeroed when the window opens.
/// </summary>
public sealed partial class GameSession
{
    private string? _weeklyAchievementCycleSeen;
    private string? _monthlyAchievementCycleSeen;

    /// <summary>
    /// Opens the weekly/monthly window when the saved key is stale, retiring that period's rows
    /// first. The Expired/ExpirationChanged results are drained by the next achievement poll.
    /// </summary>
    private (bool Week, bool Month) EnsurePeriodAchievementsLocked(DateTime utcNow)
    {
        var daily = _progress.DailyAchievements;
        var weekCrossed = false;
        var monthCrossed = false;

        var week = EarlyMainlineData.WeeklyCycleKey(utcNow);
        if (week != "static" && daily.WeekCycle != week)
        {
            var firstWindow = daily.WeekCycle.Length == 0;
            if (!firstWindow)
            {
                weekCrossed = true;
                ExpireAchievementPeriod(2);
                var next = EarlyMainlineData.NextWeeklyCycleUnix(utcNow);
                if (next > 0) _achievementExpiryEvents.Enqueue((5, 2, (int)next, 1));
            }
            daily.WeekCycle = week;
            // Historical activity is not this week's. The first window seeds from what the
            // account already holds, so a save that predates the counter does not open at 50/50.
            daily.WeekSBreakBaseline = _progress.CombatSBreaks;
            daily.WeekTrainingBaseline = LifetimeStageRuns(exploration: false);
            daily.WeekExplorationBaseline = LifetimeStageRuns(exploration: true);
            daily.WeekEnemyBaseline =
                _progress.CarnivalCounters.GetValueOrDefault((int)CarnivalTables.Counter.EnemiesDefeated);
            daily.WeekLevelUpBaseline =
                _progress.CarnivalCounters.GetValueOrDefault((int)CarnivalTables.Counter.RoleLevelUp);
            daily.WeekChallengeBattles = 0;
            daily.WeekChallengeDamage = 0;
            daily.WeekAwakenings = 0;
            daily.WeekGacha4 = 0;
            daily.WeekGacha1 = 0;
            daily.WeekMishyRecruits = 0;
            daily.WeekDailyQuests = 0;
            daily.WeekDailyAchievements = 0;
        }

        var month = EarlyMainlineData.MonthlyCycleKey(utcNow);
        if (month != "static" && daily.MonthCycle != month)
        {
            var firstWindow = daily.MonthCycle.Length == 0;
            if (!firstWindow)
            {
                monthCrossed = true;
                ExpireAchievementPeriod(3);
                var next = EarlyMainlineData.NextMonthlyCycleUnix(utcNow);
                if (next > 0) _achievementExpiryEvents.Enqueue((5, 3, (int)next, 1));
            }
            daily.MonthCycle = month;
            daily.MonthAwakenings = 0;
            daily.MonthAwakenFailures = 0;
            daily.MonthAwakenRarity2 = 0;
            daily.MonthAwakenRarity3 = 0;
            daily.MonthAwakenRarity4 = 0;
            daily.MonthAwakenRarity5 = 0;
            daily.MonthMishy = 0;
            daily.MonthStoneProductions = 0;
            daily.MonthWeeklyAchievements = 0;
        }

        return (weekCrossed, monthCrossed);
    }

    /// <summary>
    /// Retires one limited-time tab's rows: achieved state, claim ledger and the achievement points
    /// they carried. The notification rows are swept by <see cref="DropExpiredPeriodNotifications"/>
    /// on the next unlock pass, which is also what repairs a co-tenant socket.
    /// </summary>
    private void ExpireAchievementPeriod(int period)
    {
        var pointsBefore = AchievementPoints();
        foreach (var row in AchievementTables.Rows.Where(row => row.Period == period))
        {
            _progress.Achievements.Remove(row.Id);
            _progress.AchievementClaims.Remove(row.Id);
            // The client's RemoveAchieved is idempotent, so naming a row it never held is a no-op.
            _achievementExpiryEvents.Enqueue((4, row.Id, 0, 0));
        }
        var pointsAfter = AchievementPoints();
        if (pointsAfter != pointsBefore)
            _achievementExpiryEvents.Enqueue((2, 0, pointsBefore, pointsAfter));
        _achievementsDirty = true;
    }

    /// <summary>The queue rows a retired period's rows left behind; see ClaimAchievementReward.</summary>
    private List<NotificationEditRow> DropExpiredPeriodNotifications()
    {
        var updates = new List<NotificationEditRow>();
        foreach (var row in AchievementTables.Rows)
        {
            if (row.Period is not (2 or 3) || row.Notification == 0) continue;
            if (_progress.Achievements.ContainsKey(row.Id)) continue;
            if (_progress.Notifications.Remove(row.Notification))
                updates.Add(new NotificationEditRow(NotificationRemove, row.Notification, 0));
        }
        return updates;
    }

    /// <summary>
    /// Live crossover for a connected client. The reset itself is in the shared progress, so a
    /// co-tenant socket may already have performed it; that socket's client still holds the old
    /// rows, which is why the Expired results are queued from the per-session key.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> PeriodAchievementResetPushes()
    {
        lock (_progress)
        {
            var now = DateTime.UtcNow;
            var (weekCrossed, monthCrossed) = EnsurePeriodAchievementsLocked(now);
            var week = EarlyMainlineData.WeeklyCycleKey(now);
            var month = EarlyMainlineData.MonthlyCycleKey(now);

            if (_weeklyAchievementCycleSeen is null)
            {
                _weeklyAchievementCycleSeen = week;
                _monthlyAchievementCycleSeen = month;
            }
            else
            {
                if (_weeklyAchievementCycleSeen != week)
                {
                    // A co-tenant socket already removed the rows; this client still has them.
                    if (!weekCrossed) QueuePeriodExpiries(2);
                    var next = EarlyMainlineData.NextWeeklyCycleUnix(now);
                    if (next > 0) _achievementExpiryEvents.Enqueue((5, 2, (int)next, 1));
                    _weeklyAchievementCycleSeen = week;
                }
                if (_monthlyAchievementCycleSeen != month)
                {
                    if (!monthCrossed) QueuePeriodExpiries(3);
                    var next = EarlyMainlineData.NextMonthlyCycleUnix(now);
                    if (next > 0) _achievementExpiryEvents.Enqueue((5, 3, (int)next, 1));
                    _monthlyAchievementCycleSeen = month;
                }
            }

            var updates = DropExpiredPeriodNotifications();
            return updates.Count > 0 ? [PushNotification(updates)] : [];
        }
    }

    private void QueuePeriodExpiries(int period)
    {
        foreach (var row in AchievementTables.Rows.Where(row => row.Period == period))
            _achievementExpiryEvents.Enqueue((4, row.Id, 0, 0));
    }

    // The weekly/monthly measurements the unlock pass reads. The lifetime totals subtract the
    // baseline the window captured; the event counters are already window-scoped.

    private int WeeklySBreaks() => Math.Max(0, _progress.CombatSBreaks -
        _progress.DailyAchievements.WeekSBreakBaseline);

    private int WeeklyTrainingRuns() => Math.Max(0, LifetimeStageRuns(exploration: false) -
        _progress.DailyAchievements.WeekTrainingBaseline);

    private int WeeklyExplorationRuns() => Math.Max(0, LifetimeStageRuns(exploration: true) -
        _progress.DailyAchievements.WeekExplorationBaseline);

    private int WeeklyEnemies() => Math.Max(0,
        _progress.CarnivalCounters.GetValueOrDefault((int)CarnivalTables.Counter.EnemiesDefeated) -
        _progress.DailyAchievements.WeekEnemyBaseline);

    private int WeeklyLevelUps() => Math.Max(0,
        _progress.CarnivalCounters.GetValueOrDefault((int)CarnivalTables.Counter.RoleLevelUp) -
        _progress.DailyAchievements.WeekLevelUpBaseline);

    /// <summary>
    /// One 世界讨伐 attempt spent. 参加 counts the attempt, not the win: the weekly tiers read
    /// <see cref="PlayerProgress.DailyAchievementProgress.WeekChallengeBattles"/> and 活动成就 3496-3498 read the
    /// lifetime count.
    /// </summary>
    internal void CreditChallengeBattle()
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        daily.WeekChallengeBattles++;
        daily.LifetimeChallengeBattles = (int)Math.Min(int.MaxValue, (long)daily.LifetimeChallengeBattles + 1);
    }

    /// <summary>
    /// One 武斗大会 battle settled (win, loss or retreat). 参加 counts the battle, not the win: the
    /// lifetime ladder (3481-3487) and the 新人嘉年华 rows 1009751-1009753 read CarnivalCounters[8],
    /// while the 每日挑战 row 9137 reads <see cref="ArenaProgress.BattlesToday"/> on the 06:00 day key.
    /// </summary>
    internal void CreditArenaBattle()
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.ArenaBattles);
    }

    /// <summary>
    /// Damage dealt in a settled 世界讨伐 fight: the weekly damage tiers read
    /// <see cref="PlayerProgress.DailyAchievementProgress.WeekChallengeDamage"/>, while 活动成就 3491-3495 read the
    /// best single fight and 3499-3500 the lifetime sum.
    /// </summary>
    internal void CreditChallengeDamage(int damage)
    {
        if (damage <= 0) return;
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        daily.WeekChallengeDamage = (int)Math.Min(int.MaxValue, (long)daily.WeekChallengeDamage + damage);
        daily.LifetimeChallengeTotalDamage = (int)Math.Min(int.MaxValue,
            (long)daily.LifetimeChallengeTotalDamage + damage);
        daily.LifetimeChallengeBestDamage = Math.Max(daily.LifetimeChallengeBestDamage, damage);
    }

    /// <summary>
    /// One 角色觉醒 click. Success moves the weekly/monthly counters and the monthly per-rarity
    /// tiers; the ★N rows only count the normal ladder's N -> N+1 step, which is the text they
    /// print. Failure is its own monthly row and still consumes the materials.
    /// </summary>
    internal void CreditAwakening(bool success, int baseRarity, int targetRarity)
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        if (!success)
        {
            daily.MonthAwakenFailures++;
            return;
        }
        daily.WeekAwakenings++;
        daily.MonthAwakenings++;
        daily.LifetimeAwakenings = (int)Math.Min(int.MaxValue, (long)daily.LifetimeAwakenings + 1);
        if (targetRarity != baseRarity + 1) return;
        switch (baseRarity)
        {
            case 2: daily.MonthAwakenRarity2++; break;
            case 3: daily.MonthAwakenRarity3++; break;
            case 4: daily.MonthAwakenRarity4++; break;
            case 5: daily.MonthAwakenRarity5++; break;
        }
    }

    /// <summary>One role drawn from any gacha, counted by rarity.</summary>
    internal void CreditGachaPull(int roleId)
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        var rarity = BattleTiming.FactsOf(roleId)?.Rarity ?? 0;
        if (rarity == 4) daily.WeekGacha4++;
        if (rarity == 1) daily.WeekGacha1++;
    }

    /// <summary>
    /// 指名召集: 介绍信 exchanged for the corresponding 咪西 at the character exchange shop. The
    /// row counts the 咪西 obtained, and one order can land several copies (UICharExChangeCount
    /// picks the quantity). This is deliberately not the gacha path.
    /// </summary>
    internal void CreditMishyRecruit(int count)
    {
        if (count <= 0) return;
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        daily.WeekMishyRecruits = (int)Math.Min(int.MaxValue, (long)daily.WeekMishyRecruits + count);
    }

    /// <summary>One 咪西 obtained from any source, for the monthly 获得100只咪西 row.</summary>
    internal void CreditMishy(int amount)
    {
        if (amount <= 0) return;
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        var daily = _progress.DailyAchievements;
        daily.MonthMishy = (int)Math.Min(int.MaxValue, (long)daily.MonthMishy + amount);
    }

    /// <summary>One 晶矿加工室 batch whose output is an attribute stone.</summary>
    internal void CreditStoneProduction()
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        _progress.DailyAchievements.MonthStoneProductions++;
    }

    /// <summary>One daily quest closed, for the weekly 完成15个每日任务 row.</summary>
    internal void CreditDailyQuestCompleted()
    {
        EnsurePeriodAchievementsLocked(DateTime.UtcNow);
        _progress.DailyAchievements.WeekDailyQuests++;
    }
}
