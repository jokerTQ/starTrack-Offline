using System.Text.Json;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// PlayerAchievement: the panel is server-authoritative. The client loads the design table locally
/// and polls every five seconds for increments, so the only job here is to decide what the account
/// has earned and to hand the reward over once.
///
/// Unlocks come from the row's own `achv_trigger`; that trigger's condition columns are the same
/// quest/level/trigger state the story gate already evaluates. A type-4 row's check_count is a
/// counter target, not a trigger count -- its trigger only opens the group -- so the row is granted
/// only once the counter this server can measure (guild level, ship rank, cabins, techs) reaches it.
/// A quest completion therefore unlocks every triggered row whose conditions hold *and* whose
/// counter is reached, and nothing is guessed for the rows whose trigger is 0 or whose counter is
/// outside the slice -- those stay locked and are simply not paid.
/// </summary>
public sealed partial class GameSession
{
    // AchievementRpcRequestCmd / AchievementRpcReplyCmd.
    private const uint AchievementInitRequest = 17;
    private const uint AchievementPollRequest = 18;
    private const uint AchievementRewardRequest = 19;
    private const uint AchievementRewardAllRequest = 20;
    private const uint AchievementRoleExchangeRequest = 21;
    private const uint AchievementSharingRequest = 22;

    private const uint AchievementInitReplyCmd = 33;
    private const uint AchievementResultReplyCmd = 34;
    private const uint AchievementEmptyReplyCmd = 35;
    private const uint AchievementRewardReplyCmd = 36;
    private const uint AchievementRewardAllReplyCmd = 37;
    private const uint AchievementRoleExchangeReplyCmd = 38;
    private const uint AchievementSharingReplyCmd = 39;

    // AchievementRpcErrno.
    private const int AchievementSuccess = 0;
    private const int AchievementRewardError = 3;
    private const int AchievementRewardAllError = 4;

    // InitDataFlag: point | achieved | reward | percentage | expiration. The expiration entry is
    // the daily 06:00 boundary (expire type 1); weekly/monthly rows are not settled by this slice.
    private const int AchievementInitFlags = 0x1 | 0x2 | 0x4 | 0x8 | 0x10;

    private sealed record AchievementEvent(int Id, int Time, int PointsBefore, int PointsAfter);

    private readonly Queue<AchievementEvent> _achievementEvents = new();
    // The type-6 training rows are progress bars, not trophies: the client learns their per-row
    // percentage from init and from type-3 poll events only.
    private readonly Queue<(int Id, int Percent)> _achievementPercentageEvents = new();
    private Dictionary<int, int> _achievementPercentages = new();
    private bool _achievementsDirty = true;

    public IReadOnlyList<SyncChannels.Reply> HandleAchievementRequest(uint cmd, ulong rpcId, uint arg)
    {
        lock (_progress)
        {
            var dailyReset = EnsureDailyAchievements(DateTime.UtcNow);
            EnsurePeriodAchievementsLocked(DateTime.UtcNow);
            var notifications = UnlockAchievements();
            RefreshAchievementPercentages();
            return [.. dailyReset, .. cmd switch
            {
                AchievementInitRequest => [AchievementInitReply(rpcId), .. notifications],
                AchievementPollRequest => [AchievementPollReply(rpcId), .. notifications],
                AchievementRewardRequest => [.. ClaimAchievementReward(rpcId, (int)arg), .. notifications],
                // The manual's 一键领取 is two requests from one click: the button's TriggerAction
                // (95189) and this channel's RewardAll. The tutorial is closed here, after the reward
                // reply, so the achievement page is still alive when it lands (see
                // CompleteManualTutorialAfterClaim).
                AchievementRewardAllRequest =>
                    [.. ClaimAllAchievementRewards(rpcId), .. CompleteManualTutorialAfterClaim(), .. notifications],
                AchievementRoleExchangeRequest =>
                    [AchievementReply(AchievementRoleExchangeReplyCmd, AchievementSuccess, "[]"), .. notifications],
                AchievementSharingRequest =>
                    [AchievementReply(AchievementSharingReplyCmd, AchievementSuccess, "{}"), .. notifications],
                _ => notifications,
            }];
        }
    }

    /// <summary>
    /// Called by the owner of quest state after a quest closes. The actual evaluation waits for the
    /// next achievement request so a story batch does not run 410 recursive condition checks.
    /// </summary>
    private void MarkAchievementsDirty() => _achievementsDirty = true;

    /// <summary>
    /// Records one achievement id the regular trigger evaluator does not own -- the training stage's
    /// star rows. The client learns about it from the normal poll reply, so the event queue entry is
    /// part of the grant and not an optimization.
    /// </summary>
    private bool GrantAchievement(int id)
    {
        if (id == 0 || _progress.Achievements.ContainsKey(id)) return false;
        var time = (int)new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
        var before = AchievementPoints();
        _progress.Achievements[id] = time;
        var after = before + (AchievementTables.RowFor(id)?.Point ?? 0);
        _achievementEvents.Enqueue(new(id, time, before, after));
        return true;
    }

    /// <summary>How many of a chapter group's stage stars the account has already earned.</summary>
    private int TrainingStarCount(int group) =>
        EarlyMainlineData.TrainingStarIdsByGroup.TryGetValue(group, out var ids)
            ? ids.Count(_progress.Achievements.ContainsKey)
            : 0;

    /// <summary>
    /// A band used to be exported in slices with its chest thresholds scaled to the stars the slice
    /// shipped (chapter 2's first 15 of 30 stages turned 45/60/90 into 22/30/45). Those rows were
    /// achieved at the scaled totals and stayed achieved after the rest of the band arrived, while
    /// the client kept drawing the design goal. A type-6 row the chapter has not reached is a stale
    /// grant: drop it and its notice. The claim ledger stays so the same reward cannot be paid twice
    /// when the real threshold is reached.
    /// </summary>
    internal void RelockUnearnedTrainingChests()
    {
        foreach (var row in AchievementTables.Rows)
        {
            if (row.Ladder != "training_stars" || row.Trigger != 0) continue;
            if (!_progress.Achievements.ContainsKey(row.Id)) continue;
            if (TrainingStarCount(row.Parent) >= row.CheckCount) continue;
            _progress.Achievements.Remove(row.Id);
            if (row.Notification != 0) _progress.Notifications.Remove(row.Notification);
        }
    }

    /// <summary>
    /// The progress each unearned training-star row shows as its percentage bar: stars earned over
    /// the row's own check_count. Achieved rows are left out -- the client pins them to 100 in
    /// AddAchieved -- and an unearned total is capped at 99 so a row never reads "100%" before the
    /// unlock pass has run.
    /// </summary>
    private IEnumerable<(int Id, int Percent)> TrainingStarPercentages()
    {
        foreach (var row in AchievementTables.Rows)
        {
            if (row.Ladder != "training_stars" || row.CheckCount <= 0) continue;
            if (_progress.Achievements.ContainsKey(row.Id)) continue;
            yield return (row.Id, Math.Clamp(TrainingStarCount(row.Parent) * 100 / row.CheckCount, 0, 99));
        }
    }

    /// <summary>
    /// Diffs the star rows' percentages against what the client already holds. Init seeds the
    /// snapshot; every later request queues one type-3 event per changed row. A row the same batch
    /// just achieved is not in the current set, so the Gained event's 100% is not painted back down
    /// by a stale percentage afterwards.
    /// </summary>
    private void RefreshAchievementPercentages()
    {
        var current = TrainingStarPercentages().ToDictionary(entry => entry.Id, entry => entry.Percent);
        if (_achievementPercentages.Count == 0)
        {
            // No init was sent this session: treat this poll as the baseline instead of
            // reporting every row as newly changed.
            _achievementPercentages = current;
            return;
        }
        foreach (var (id, percent) in current)
            if (!_achievementPercentages.TryGetValue(id, out var sent) || sent != percent)
                _achievementPercentageEvents.Enqueue((id, percent));
        foreach (var id in _achievementPercentages.Keys.Except(current.Keys).ToList())
            _achievementPercentages.Remove(id);
        foreach (var (id, percent) in current) _achievementPercentages[id] = percent;
    }

    private List<SyncChannels.Reply> UnlockAchievements()
    {
        // Trigger rows are only re-evaluated after the story marks them dirty (410 recursive
        // condition checks are too expensive for a five-second poll). The ladder rows are two integer
        // comparisons each and their counters move outside the quest path -- a level-up in a battle
        // never marks anything dirty -- so they are checked on every request.
        var checkTriggers = _achievementsDirty;
        _achievementsDirty = false;

        var time = (int)new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
        var notifications = new List<NotificationEditRow>();
        foreach (var row in AchievementTables.Rows.OrderBy(row => row.Id))
        {
            if (_progress.Achievements.ContainsKey(row.Id)) continue;
            // A row whose counter moves outside the quest path (weekly 世界讨伐/觉醒, a boss
            // stage's 3★) has to be re-read on every request; only the pure trigger rows can
            // wait for the story to mark the ledger dirty.
            var counterRow = row.Ladder.Length > 0 || row.ExploreStar != 0;
            if (row.Trigger != 0 && !counterRow && !checkTriggers) continue;
            if (!AchievementUnlocked(row)) continue;

            var before = AchievementPoints();
            _progress.Achievements[row.Id] = time;
            var after = before + row.Point;
            _achievementEvents.Enqueue(new(row.Id, time, before, after));
            QueueAchievementNotification(row.Notification, notifications);
            // The meta rows count unlocks of the shorter tab. A daily row feeds the weekly
            // 每日成就达人; a weekly row feeds the monthly 每周成就达人.
            if (row.Period == 1) _progress.DailyAchievements.WeekDailyAchievements++;
            else if (row.Period == 2) _progress.DailyAchievements.MonthWeeklyAchievements++;
        }

        // The carnival rows are cheap (84 conditions, no recursion) and their state moves through
        // level-ups, training, orbment actions and battles, so they are checked on every request
        // instead of teaching every action site to mark the trigger flag. Trigger-driven rows keep
        // their queue order ahead of these.
        UnlockCarnivalAchievements();

        // A weekly/monthly row retired by the window must also lose its 「可以领取报酬了」 queue
        // row. Sweeping here (rather than inside the reset) also repairs a co-tenant socket that
        // performed the removal on shared progress.
        notifications.AddRange(DropExpiredPeriodNotifications());

        return notifications.Count == 0
            ? new List<SyncChannels.Reply>()
            : [PushNotification(notifications)];
    }

    /// <summary>
    /// The design table pairs every achievement with an `achv_notification` row (5203001 for 等级达成
    /// - Ⅰ). The client's quick bar pops the 「获得奖杯！」 flash from the notification channel, not
    /// from the achievement poll, so an unlock that skips the notification stays silent (CN03 0:03).
    /// </summary>
    private bool QueueAchievementNotification(int id, List<NotificationEditRow> updates)
    {
        // An id the shipped notification table does not carry would be drawn as a warning row; the
        // client only sees ids it can look up, so an unknown one is dropped rather than queued.
        if (id == 0 || !NotificationTables.HasRow(id) || _progress.Notifications.ContainsKey(id))
            return false;
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        _progress.Notifications[id] = new PlayerProgress.NotificationEntry(id, (int)now);
        updates.Add(new NotificationEditRow(NotificationAdd, id, now));
        return true;
    }

    private bool TriggerConditionsHoldById(int id)
    {
        if (!AchievementTables.Triggers.TryGetValue(id, out var row)) return false;
        return ConditionsHold(row, new HashSet<int>(), AchievementTables.Triggers);
    }

    /// <summary>
    /// The 成就手帐 ladders carry no trigger at all: their tier is a counter the account already
    /// owns. Without this the whole panel reads 0% and 全部领取 never appears, which is where the
    /// manual's claim guide dead-ends (CN03 5:31 shows 达到等级 1% and 成员数 14% right here).
    /// </summary>
    private bool AchievementUnlocked(AchievementTables.Row row)
    {
        // The row's achv_trigger opens the group; it never grants a counter row on its own. A
        // trigger-less row has no gate to pass.
        if (row.Trigger != 0)
        {
            if (!AchievementTables.Triggers.TryGetValue(row.Trigger, out var trigger)) return false;
            if (!ConditionsHold(trigger, new HashSet<int>(), AchievementTables.Triggers)) return false;
        }

        // 世界探索: the leaf is the 3★ row of the boss stage its own description names.
        if (row.ExploreStar != 0) return _progress.Achievements.ContainsKey(row.ExploreStar);
        // The handbook ladders, the periodic counters and the 新人训练 card carry their own
        // measurement in the export.
        if (row.Ladder.Length > 0) return LadderHolds(row);
        if (row.StoryQuest != 0) return IsQuestCompleted(row.StoryQuest);
        if (row.Tutorial.Length > 0) return TutorialUnlocked(row);
        // A trigger-only row (a group row, or a leaf with no counter) unlocks on the gate alone.
        if (row.Trigger == 0) return false;
        // A type-4 row's check_count is a counter target, never a trigger count: 等级达成's own
        // tiers are the trigger-less ladder above, while every 3600 row here is an event/guild/
        // airship counter that merely gates on the same quest or level. A family this server
        // cannot measure (guild contribution, event counters) stays locked instead of being
        // granted off the gate alone.
        return row.Type != 4 || CounterProgress(row) is { } progress && progress >= row.CheckCount;
    }

    /// <summary>
    /// The measurement behind a row the export tagged with a ladder kind. The lifetime ledgers
    /// only grow, so the daily/weekly windows subtract the baseline they captured when they
    /// opened; the event counters are already zeroed by their window.
    /// </summary>
    private bool LadderHolds(AchievementTables.Row row)
    {
        var daily = _progress.DailyAchievements;
        return row.Ladder switch
        {
            "level" => _progress.PlayerLevel >= row.LadderValue,
            // 成员数 counts characters, not copies: a duplicate fed into another card is the same
            // 成员 the roster already had.
            "roles" => _progress.OwnedRoles.Select(_progress.DesignOf).Distinct().Count() >= row.LadderValue,
            // 觉醒级别 counts owned characters at or above the row's star. The role row's own
            // rarity column is what the client's card badge draws, and a 6★ role also satisfies
            // a 5★ tier.
            "rarity" => _progress.OwnedRoles.Select(_progress.DesignOf).Distinct()
                .Count(design => (BattleTiming.FactsOf(design)?.Rarity ?? 0) >= row.LadderRarity) >=
                row.LadderValue,
            // 训练评价特别奖: the type-6 row's check_count is the number of stage stars the
            // chapter needs; ladder_value carries that same number from the export.
            "training_stars" => TrainingStarCount(row.Parent) >= row.LadderValue,
            // 每日成就's 自动扫荡券 tiers: 攻略探索 - Ⅱ counts today's exploration runs,
            // 战斗训练 - Ⅱ today's training runs, and 素材猎人 today's acquired materials.
            "exploration_runs" => DailyStageRuns(exploration: true) >= row.LadderValue,
            "training_runs" => DailyStageRuns(exploration: false) >= row.LadderValue,
            "materials_collected" => DailyMaterialsCollected() >= row.LadderValue,
            "production_runs" => DailyProductionRuns() >= row.LadderValue,
            // 每周成就 - 战斗与探索.
            "weekly_sb" => WeeklySBreaks() >= row.LadderValue,
            "weekly_training_runs" => WeeklyTrainingRuns() >= row.LadderValue,
            "weekly_exploration_runs" => WeeklyExplorationRuns() >= row.LadderValue,
            "weekly_enemies" => WeeklyEnemies() >= row.LadderValue,
            "weekly_level_ups" => WeeklyLevelUps() >= row.LadderValue,
            // 每周成就 - 队伍成员数 / 世界讨伐挑战 / 自我锻炼.
            "weekly_gacha4" => daily.WeekGacha4 >= row.LadderValue,
            "weekly_gacha1" => daily.WeekGacha1 >= row.LadderValue,
            "weekly_mishy_recruits" => daily.WeekMishyRecruits >= row.LadderValue,
            "weekly_challenge_battles" => daily.WeekChallengeBattles >= row.LadderValue,
            "weekly_challenge_damage" => daily.WeekChallengeDamage >= row.LadderValue,
            "weekly_awakenings" => daily.WeekAwakenings >= row.LadderValue,
            "weekly_daily_quests" => daily.WeekDailyQuests >= row.LadderValue,
            "weekly_daily_achievements" => daily.WeekDailyAchievements >= row.LadderValue,
            // 每月成就 - 育成强化 / 日积月累.
            "monthly_awakenings" => daily.MonthAwakenings >= row.LadderValue,
            "monthly_awaken_failures" => daily.MonthAwakenFailures >= row.LadderValue,
            "monthly_awaken_rarity2" => daily.MonthAwakenRarity2 >= row.LadderValue,
            "monthly_awaken_rarity3" => daily.MonthAwakenRarity3 >= row.LadderValue,
            "monthly_awaken_rarity4" => daily.MonthAwakenRarity4 >= row.LadderValue,
            "monthly_awaken_rarity5" => daily.MonthAwakenRarity5 >= row.LadderValue,
            "monthly_mishy" => daily.MonthMishy >= row.LadderValue,
            "monthly_stones" => daily.MonthStoneProductions >= row.LadderValue,
            "monthly_weekly_achievements" => daily.MonthWeeklyAchievements >= row.LadderValue,
            // 武斗大会: lifetime settled battles, and the 每日挑战 tier measured on today's 06:00 ledger.
            "arena_battles" => _progress.CarnivalCounters.GetValueOrDefault(
                (int)CarnivalTables.Counter.ArenaBattles) >= row.LadderValue,
            "arena_battles_daily" => ArenaBattlesToday() >= row.LadderValue,
            // 活动成就 - 战斗训练 (3471-3477): lifetime cleared training stages, 完成N次战斗训练.
            // The same ledger 每日成就's 战斗训练 rows read through a daily baseline.
            "training_runs_lifetime" => LifetimeStageRuns(exploration: false) >= row.LadderValue,
            // 活动成就 - 育成强化 (411-415): role training sessions and successful awakenings are
            // lifetime counters on the achievement blob; the other three are the carnival's own
            // lifetime counters (熟练度训练 / 强化结晶回路 / 强化核心回路).
            "role_trainings" => daily.LifetimeRoleTrainings >= row.LadderValue,
            "awakenings_lifetime" => daily.LifetimeAwakenings >= row.LadderValue,
            "equipment_trainings" => _progress.CarnivalCounters.GetValueOrDefault(
                (int)CarnivalTables.Counter.EquipmentTraining) >= row.LadderValue,
            "quartz_promotions" => _progress.CarnivalCounters.GetValueOrDefault(
                (int)CarnivalTables.Counter.QuartzPromotion) >= row.LadderValue,
            "master_quartz_promotions" => _progress.CarnivalCounters.GetValueOrDefault(
                (int)CarnivalTables.Counter.MasterQuartzPromotion) >= row.LadderValue,
            // 活动成就 - 探索 (421/422): 探索获得一星N次 / 探索获得三星N次, counted on the exploration
            // stages' own star rows the battle result writes (GrantStageStars).
            "explore_stars_1" => EarlyMainlineData.ExplorationOneStarIds
                .Count(_progress.Achievements.ContainsKey) >= row.LadderValue,
            "explore_stars_3" => EarlyMainlineData.ExplorationThreeStarIds
                .Count(_progress.Achievements.ContainsKey) >= row.LadderValue,
            // 活动成就 - 飞空艇 (425/433/434).
            "expeditions_completed" => daily.LifetimeExpeditions >= row.LadderValue,
            "cabin_upgrades" => _progress.CarnivalCounters.GetValueOrDefault(
                (int)CarnivalTables.Counter.CabinUpgrade) >= row.LadderValue,
            "airship_techs" => daily.AirshipTechsInstalled.Count >= row.LadderValue,
            // 活动成就 - 世界讨伐 (454): best single fight, lifetime attempts, lifetime damage.
            "challenge_best_damage" => daily.LifetimeChallengeBestDamage >= row.LadderValue,
            "challenge_battles_lifetime" => daily.LifetimeChallengeBattles >= row.LadderValue,
            "challenge_total_damage_lifetime" => daily.LifetimeChallengeTotalDamage >= row.LadderValue,
            // 活动成就 - 公会 (463): derived from the guild's build ladder, see GuildLifetimeXp.
            "guild_contribution_xp" => GuildLifetimeXp(techOnly: false) >= row.LadderValue,
            "guild_tech_xp" => GuildLifetimeXp(techOnly: true) >= row.LadderValue,
            _ => false,
        };
    }

    /// <summary>
    /// The guild xp the account has paid in, summed over its build groups: every rung below a
    /// group's level cost that rung's needXp and its Xp is what sits in the current rung. This
    /// single-member guild's whole ladder came from the account's own donations, so the state is
    /// the ledger. <paramref name="techOnly"/> leaves out group 1 (the guild itself) for 4026-4030
    /// 公会技术开发's rows. A disbanded guild has no builds and reads zero.
    /// </summary>
    private long GuildLifetimeXp(bool techOnly)
    {
        long total = 0;
        foreach (var (group, build) in _progress.Guild.Builds)
            if (!techOnly || group != 1)
                total += GuildTables.LifetimeXp(group, build.Level, build.Xp);
        return total;
    }

    /// <summary>Today's settled arena battles by the same 06:00 boundary ArenaTables.DayKey uses.</summary>
    private int ArenaBattlesToday() =>
        _progress.Arena.Day == ArenaTables.DayKey(DateTime.UtcNow) ? _progress.Arena.BattlesToday : 0;

    /// <summary>
    /// The counter a type-4 row's check_count is measured against, keyed by its parent group:
    /// 舰桥级别 is the airship's rank ladder, 船舱设置 the mounted cabins, 公会发展 the guild level
    /// and 技术开发 the tech projects that reached level 2. Null is "not modelled", which leaves
    /// the tier locked rather than guessed from the trigger row alone.
    /// </summary>
    private int? CounterProgress(AchievementTables.Row row) => row.Parent switch
    {
        431 => _progress.Airship.ShipRank,
        432 => _progress.Airship.ShipCabins.Count,
        461 => _progress.Guild.HasGuild ? _progress.Guild.Level : 0,
        462 => _progress.Guild.Builds.Count(build => build.Key != 1 && build.Value.Level >= 2),
        915 => _progress.Challenge.TotalDamage,
        _ => null,
    };

    /// <summary>
    /// The 新人训练 card's conditions. They are the type-5 rows' own goal text, mapped by the export
    /// to the state the server already owns; a row whose goal needs a system the slice does not run
    /// is not exported at all (see TUTORIALS in work/export_achievement.py).
    /// </summary>
    private bool TutorialUnlocked(AchievementTables.Row row) => row.Tutorial switch
    {
        "team_count" => TeamCharacterCount() >= row.TutorialValue,
        "team_power" => PartyPower() >= row.TutorialValue,
        "quest" => _progress.Quests.TryGetValue(row.TutorialArg, out var quest) &&
                   quest.Status == QuestCompleted,
        "training" => _progress.TrainingReward.ContainsKey(row.TutorialArg),
        "counter" => _progress.CarnivalCounters.GetValueOrDefault(row.TutorialArg) >= row.TutorialValue,
        "gacha_roles" => _progress.GachaEver.Count >= row.TutorialValue,
        _ => false,
    };

    /// <summary>
    /// The 成员数 ladder counts distinct collected design rows, the documented decision for this
    /// achievement; it is deliberately not the one-card-per-family rule the fielded team uses. A
    /// 非正规 row (the Mishy cards) cannot join a team, so it is not a member here either.
    /// </summary>
    private IEnumerable<int> TeamDesigns() =>
        _progress.OwnedRoles.Select(_progress.DesignOf).Distinct()
            .Where(design => !BattleTiming.NonRegular(design));

    private int TeamCharacterCount() => TeamDesigns().Count();

    /// <summary>
    /// The team panel's 总战力: RoleData.GetRoleScore over the first four collected designs. The
    /// score is the same integer formula RoleAttributes.Score mirrors; the composition includes
    /// the saved orbment and equipment, so it rises with the builds the player actually makes.
    /// </summary>
    private int PartyPower()
    {
        var total = 0;
        foreach (var design in TeamDesigns().Order().Take(4))
        {
            var pid = _progress.PidOf(design);
            var stats = RoleStats.Compose(_progress, pid, _progress.RoleLevel(pid));
            total += RoleAttributes.Score(stats.AttributeOf);
        }
        return total;
    }

    private int AchievementPoints() =>
        _progress.Achievements.Keys.Sum(id => AchievementTables.RowFor(id)?.Point ?? 0);

    private SyncChannels.Reply AchievementInitReply(ulong rpcId)
    {
        var achieved = _progress.Achievements
            .OrderBy(pair => pair.Key)
            .Select(pair => new { id = pair.Key, time = pair.Value })
            .ToArray();
        var reward = UnclaimedAchievementRewards()
            .Concat(UnclaimedCarnivalAchievements())
            .Distinct()
            .OrderBy(id => id)
            .ToArray();
        // The training stars are the only progress bars this server owns. The init payload is the
        // one place the client learns their percentages without a poll first.
        var percentage = TrainingStarPercentages()
            .Select(entry => new { id = entry.Id, per = entry.Percent })
            .ToArray();

        // The init payload replaces the whole client model, so anything still queued from this
        // session is already represented in it.
        _achievementEvents.Clear();
        _achievementExpiryEvents.Clear();
        _achievementPercentageEvents.Clear();
        _achievementPercentages = percentage.ToDictionary(entry => entry.id, entry => entry.per);
        var now = DateTime.UtcNow;
        var expiration = new List<object>();
        // The client draws one countdown per 限时成就 tab from the list entry matching the tab's
        // own AchvExpire (1 每日 / 2 每周 / 3 每月). 活动 shares slots 1..3 but is event-scoped
        // and retired by its own system, not by these clocks.
        var nextDaily = EarlyMainlineData.NextDailyCycleUnix(now);
        if (nextDaily > 0)
            expiration.Add(new { type = 1, time = (int)nextDaily, is_cyclic = 1 });
        var nextWeekly = EarlyMainlineData.NextWeeklyCycleUnix(now);
        if (nextWeekly > 0)
            expiration.Add(new { type = 2, time = (int)nextWeekly, is_cyclic = 1 });
        var nextMonthly = EarlyMainlineData.NextMonthlyCycleUnix(now);
        if (nextMonthly > 0)
            expiration.Add(new { type = 3, time = (int)nextMonthly, is_cyclic = 1 });
        var json = JsonSerializer.Serialize(new
        {
            flag = AchievementInitFlags,
            point = AchievementPoints(),
            achieved,
            reward,
            percentage,
            expiration,
        });
        return AchievementReply(AchievementInitReplyCmd, AchievementSuccess, json);
    }

    private SyncChannels.Reply AchievementPollReply(ulong rpcId)
    {
        var results = new List<object>();
        // Expired/ExpirationChanged come first so a row that expired and re-unlocked on the same
        // poll is cleared before the new Gained result paints it back.
        while (_achievementExpiryEvents.TryDequeue(out var expiry))
            results.Add(new
            {
                type = expiry.Type,
                data = new { id = expiry.Id, v1 = expiry.V1, v2 = expiry.V2 },
            });
        // Percentage changes ride their own result type; AddAchieved already pins an unlocked row
        // to 100, so an unearned row left at the old value is the one the bar is about.
        while (_achievementPercentageEvents.TryDequeue(out var changed))
            results.Add(new { type = 3, data = new { id = changed.Id, v1 = changed.Percent } });
        while (_achievementEvents.TryDequeue(out var unlocked))
        {
            results.Add(new { type = 1, data = new { id = unlocked.Id, v1 = unlocked.Time } });
            if (unlocked.PointsAfter != unlocked.PointsBefore)
                results.Add(new
                {
                    type = 2,
                    data = new { id = 0, v1 = unlocked.PointsBefore, v2 = unlocked.PointsAfter },
                });
        }
        if (results.Count == 0)
            return AchievementReply(AchievementEmptyReplyCmd, AchievementSuccess, "");
        return AchievementReply(AchievementResultReplyCmd, AchievementSuccess, JsonSerializer.Serialize(results));
    }

    private IReadOnlyList<SyncChannels.Reply> ClaimAchievementReward(ulong rpcId, int id)
    {
        if (!_progress.Achievements.ContainsKey(id) ||
            AchievementTables.RowFor(id) is not { } row ||
            row.RewardType == 0 || _progress.AchievementClaims.ContainsKey(id) ||
            !TryGrantAchievementReward(row, out var replies))
        {
            return [AchievementReply(AchievementRewardReplyCmd, AchievementRewardError, "")];
        }

        _progress.AchievementClaims[id] = (int)new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
        List<SyncChannels.Reply> result =
        [
            AchievementReply(AchievementRewardReplyCmd, AchievementSuccess, JsonSerializer.Serialize(id)),
            .. replies,
        ];
        AddClaimedNotificationRemovals(result);
        return result;
    }

    private IReadOnlyList<SyncChannels.Reply> ClaimAllAchievementRewards(ulong rpcId)
    {
        var replies = new List<SyncChannels.Reply>();
        var claimed = new List<int>();
        var failed = false;
        foreach (var id in UnclaimedAchievementRewards())
        {
            if (AchievementTables.RowFor(id) is not { } row)
            {
                failed = true;
                continue;
            }
            if (!TryGrantAchievementReward(row, out var granted))
            {
                failed = true;
                continue;
            }
            _progress.AchievementClaims[id] = (int)new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
            claimed.Add(id);
            replies.AddRange(granted);
        }

        var json = JsonSerializer.Serialize(new { all_success = failed ? 0 : 1, list = claimed });
        List<SyncChannels.Reply> result =
        [
            AchievementReply(AchievementRewardAllReplyCmd,
                failed ? AchievementRewardAllError : AchievementSuccess, json),
            .. replies,
        ];
        AddClaimedNotificationRemovals(result);
        return result;
    }

    /// <summary>
    /// The manual's 一键领取 also closes the manual's own tutorial (9018), which is what hands the
    /// journal over to the naming beat. The row that carries it (95189) is skipped in the trigger
    /// path on purpose: one click sends both requests and their arrival order is not fixed, so a
    /// close from the trigger side could light the 交流 hand before the reward report painted. The
    /// official build shows the report first and the hand after (CN03 5:33-5:35).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> CompleteManualTutorialAfterClaim()
    {
        var replies = new List<SyncChannels.Reply>();
        if (!_progress.Quests.TryGetValue(ManualGuideQuest, out var manual) ||
            manual.Status != QuestPending) return replies;
        CompleteQuest(ManualGuideQuest, replies);
        // 9009 (naming) hangs off this close; StartMapTutorial is where that chain is walked.
        replies.AddRange(StartMapTutorial());
        return replies;
    }

    /// <summary>
    /// What the handbook's 一键领取 may pay. The 2020 carnival group is not in the exported table at
    /// all (its rewards are day-gated gift boxes the handbook never lists), and today's carnival rows
    /// live in their own table, so `RowFor` returning null is what keeps both out.
    /// </summary>
    private int[] UnclaimedAchievementRewards() => _progress.Achievements.Keys
        .Where(id => AchievementTables.RowFor(id) is { RewardType: > 0 } &&
                     !_progress.AchievementClaims.ContainsKey(id))
        .OrderBy(id => id)
        .ToArray();

    /// <summary>
    /// The queue row an achievement carries says 「可以领取报酬了」, so it must not outlive the claim.
    /// These rows draw a shortcut button and no × (PanelNotifier.cs:483-508), so no client gesture
    /// ever removes them; the queue is this server's to keep honest. The sweep walks the whole
    /// claim ledger rather than one id, which is also what clears the entries older saves still
    /// carry from before this rule existed.
    /// </summary>
    private List<NotificationEditRow> DropClaimedAchievementNotifications()
    {
        var updates = new List<NotificationEditRow>();
        foreach (var id in _progress.AchievementClaims.Keys)
        {
            if (AchievementTables.RowFor(id) is not { Notification: > 0 } row) continue;
            if (_progress.Notifications.Remove(row.Notification))
                updates.Add(new NotificationEditRow(NotificationRemove, row.Notification, 0));
        }
        return updates;
    }

    /// <summary>
    /// The removal rides on the claim's own reply batch, so the panel drops the row in the same
    /// interaction that pays the reward. The push still uses the zero id: the batch already echoes
    /// the claim's op on the achievement channel (see PushNotification).
    /// </summary>
    private void AddClaimedNotificationRemovals(List<SyncChannels.Reply> replies)
    {
        var updates = DropClaimedAchievementNotifications();
        if (updates.Count > 0) replies.Add(PushNotification(updates));
    }

    /// <summary>
    /// The same entry switch the story rewards use, narrowed to the reward columns this table owns.
    /// An unexpressible type refuses the claim instead of marking it settled and dropping the reward.
    /// </summary>
    private bool TryGrantAchievementReward(AchievementTables.Row row, out List<SyncChannels.Reply> replies) =>
        TryGrantReward(row.RewardType, row.RewardId, row.RewardAmount, out replies);

    /// <summary>
    /// The achievement reward vocabulary, shared with the carnival rows (whose rewards live in their
    /// own table but mean the same thing). A type this switch cannot express returns false, so the
    /// caller can refuse the claim rather than record it as paid.
    /// </summary>
    private bool TryGrantReward(int type, int id, int amount, out List<SyncChannels.Reply> replies)
    {
        replies = [];
        switch (type)
        {
            case 1:
                // reward_id 1 is Cash (游击士币/BC). The official client's
                // AchievementUtil.ShowAchievementReward suppresses its received popup for exactly
                // this pair, so a silent claim is expected as long as Cash is credited here.
                AddCurrency(id, amount);
                replies.Add(CurrencyReply(id));
                return true;
            case 2:
                AddItem(id, amount);
                replies.Add(BackpackReply());
                return true;
            case 3:
                GrantRole(id, amount, replies);
                return true;
            case 5 when id == 1:
                var leveled = GrantPlayerXp(amount);
                replies.Add(LevelReply());
                if (leveled) replies.Add(ActionEnergyUpdate());
                return true;
            case 6 when id == 1:
                ApplyEnergy(amount, replies);
                return true;
            default:
                return false;
        }
    }

    private SyncChannels.Reply AchievementReply(uint cmd, int errno, string json) => new(
        RpcChannels.S2C_PlayerAchievement, cmd,
        IntArgs: [(uint)errno], Json: [json], EchoId: true);
}
