using System.Text.Json;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The daily half of PlayerQuest: the 06:00 cycle, the marker tap that hands a commission over,
/// and the world-event echo the client expects from exploration command 128.
/// </summary>
public sealed partial class GameSession
{
    public const uint QuestReset = 517;
    public const uint WorldEventCheckReply = 7;

    /// <summary>【探索】格兰赛尔地下水路 and the persisted "finished for real" ledger bit.</summary>
    private const int WaterwayQuest = 10504;
    private const int WaterwayQuestMarker = -WaterwayQuest;

    /// <summary>【探索】翡翠之塔, the JP-only twentieth area quest added with the tower hot update.</summary>
    private const int EmeraldTowerQuest = 10520;
    /// <summary>Runs once per save, on its first login after the tower update.</summary>
    private const int EmeraldTowerMigrated = -3_001_0520;

    /// <summary>Training milestones the old gate filler marked complete without a stage clear.</summary>
    private static readonly (int Quest, int Stage)[] SeededTrainingGates = [(41125, 1125), (41137, 1137)];

    /// <summary>
    /// The cycle this socket has already told its client about. Shared progress is reset by whichever
    /// socket crosses 06:00 first; a co-tenant socket sees the new saved key and must clear the copy
    /// its own client still holds.
    /// </summary>
    private string? _dailyCycleSeen;

    /// <summary>Run once in the login handshake, before the initial quest sync is assembled.</summary>
    public void EnsureDailyQuestsOnLogin()
    {
        lock (_progress)
        {
            EnsureDailyQuestsLocked(DateTime.UtcNow);
            EnsureDailyAchievements(DateTime.UtcNow);
            EnsurePeriodAchievementsLocked(DateTime.UtcNow);
            SeedGateFillers();
            RepairVisitedLedger(_progress);
            _dailyCycleSeen = _progress.DailyQuestCycle;
            _dailyAchievementCycleSeen = _progress.DailyAchievements.Cycle.Length > 0
                ? _progress.DailyAchievements.Cycle
                : EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        }
    }

    /// <summary>
    /// Marks chapter 1's out-of-slice accept prerequisites completed. The client draws 接受 from its
    /// local QuestUtil, so a training/exploration/tutorial quest this slice does not export would
    /// otherwise leave every later chapter-1 quest looking 不可承接 before the player can even ask.
    /// </summary>
    internal void SeedGateFillers()
    {
        RepairSeededWaterwayQuest();
        MigrateEmeraldTowerQuest();
        RepairSeededTrainingGateFillers();
        // Seeding is only meaningful once the account has entered chapter 1; a prologue save must
        // not read the training/exploration milestones as cleared before its story reaches them.
        if (!_progress.Quests.ContainsKey(ChapterOneStartQuest)) return;
        foreach (var id in EarlyMainlineData.GateFillers)
        {
            if (_progress.Quests.ContainsKey(id)) continue;
            var steps = EarlyMainlineData.Quests.TryGetValue(id, out var row)
                ? row.Number("step_count")
                : 1;
            _progress.Quests[id] = new PlayerProgress.QuestProgress(id)
            {
                Status = 4,
                CompletedStep = Math.Max(1, steps),
            };
        }
    }

    /// <summary>
    /// Builds before the daily export had 10504 playable seeded it completed as a chapter-1 gate
    /// filler. No account could accept it in that state, so a completed row without this build's
    /// completion marker is that synthetic record; drop it and let the journal offer the waterway
    /// side quest for real. A genuine completion is marked in CompleteQuest.
    /// </summary>
    private void RepairSeededWaterwayQuest()
    {
        if (!_progress.Quests.TryGetValue(WaterwayQuest, out var waterway) ||
            waterway.Status != 4 || _progress.SettledTriggers.Contains(WaterwayQuestMarker))
            return;
        _progress.Quests.Remove(WaterwayQuest);
    }

    /// <summary>
    /// 【探索】翡翠之塔 (10520) is the JP-only twentieth exploration-area quest; the CN tables never
    /// carried it. A save already past its gate (level 43 and the relay quest 608 completed)
    /// predates the content and would read it as a fresh side quest beneath its progress, so the
    /// area is marked completed instead. The one-shot ledger entry is what keeps a *later* account
    /// able to play it: the migration only fires on a save's first login after this build, when
    /// the account was still below the gate.
    /// </summary>
    private void MigrateEmeraldTowerQuest()
    {
        if (!_progress.SettledTriggers.Add(EmeraldTowerMigrated)) return;
        if (_progress.Quests.ContainsKey(EmeraldTowerQuest)) return;
        if (!EarlyMainlineData.Quests.TryGetValue(EmeraldTowerQuest, out var row)) return;
        if (!QuestGateHolds(EmeraldTowerQuest)) return;
        _progress.Quests[EmeraldTowerQuest] = new PlayerProgress.QuestProgress(EmeraldTowerQuest)
        {
            Status = 4,
            CompletedStep = Math.Max(1, row.Number("step_count")),
        };
        // The area-recollect marker records the 502 announcement as delivered so it never replays.
        _progress.SettledTriggers.Add(AreaRecollectMarkerBase - EmeraldTowerQuest);
    }

    /// <summary>
    /// Older builds seeded the chapter-1 training milestones 41125/41137 completed so story accept
    /// gates stayed open while the training boards were absent. That also made the client draw the
    /// 克鲁兹 row and unlock 全训练(30) before the fights were done. A row without its own stage clear
    /// is that synthetic record; drop it and leave the real training gate to the stage.
    /// </summary>
    private void RepairSeededTrainingGateFillers()
    {
        foreach (var (quest, stage) in SeededTrainingGates)
            if (_progress.Quests.TryGetValue(quest, out var row) && row.Status == 4 &&
                !_progress.TrainingReward.ContainsKey(stage))
                _progress.Quests.Remove(quest);
    }

    /// <summary>
    /// Frames that retire yesterday's daily records on a live client. Called before every routed
    /// request so a crossover is seen on the next poll, not only at the next reconnect.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> DailyResetPushes()
    {
        lock (_progress)
        {
            var key = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
            var replies = new List<SyncChannels.Reply>();
            replies.AddRange(DailyAchievementResetPushes());
            replies.AddRange(PeriodAchievementResetPushes());
            if (_progress.DailyQuestCycle != key)
                replies.AddRange(EnsureDailyQuestsLocked(DateTime.UtcNow));

            if (_dailyCycleSeen is null)
            {
                _dailyCycleSeen = key;
                return replies;
            }
            if (_dailyCycleSeen == key) return replies;

            // A co-tenant socket may have performed the removal. Its saved key is already current,
            // so this session has no ids of its own to name; clear every daily the client could
            // still hold. Reset on an id the client does not know is a no-op.
            if (replies.Count == 0)
                foreach (var id in EarlyMainlineData.DailyQuestIds.OrderBy(id => id))
                    if (!_progress.Quests.ContainsKey(id))
                        replies.Add(QuestResetReply(id));
            _dailyCycleSeen = key;
            return replies;
        }
    }

    private IReadOnlyList<SyncChannels.Reply> EnsureDailyQuestsLocked(DateTime utcNow)
    {
        var key = EarlyMainlineData.DailyCycleKey(utcNow);
        if (_progress.DailyQuestCycle == key) return [];
        _progress.DailyQuestCycle = key;
        var removed = _progress.Quests.Keys
            .Where(EarlyMainlineData.IsDailyQuest).OrderBy(id => id).ToList();
        foreach (var id in removed) _progress.Quests.Remove(id);
        return removed.Select(QuestResetReply).ToList();
    }

    /// <summary>
    /// The quest panel and district markers rebuild on events 17/18/20/32/34, not on 21; a reset
    /// sent as 517 leaves the daily list stale until a scene re-entry. Abort (516) removes the same
    /// record and rechecks condition 4144, but dispatches event 20, which triggers the full rebuild.
    /// </summary>
    private static SyncChannels.Reply QuestResetReply(int id) =>
        new(RpcChannels.S2C_PlayerQuest, QuestAbort, IntArgs: [(uint)id]);

    /// <summary>Whether the marker belongs to a daily, so the story fallback must not claim it.</summary>
    private static bool IsDailyMarker(int kind, int eventId)
    {
        var source = kind == 0 ? EarlyMainlineData.DistrictEvents : EarlyMainlineData.WorldEvents;
        return source.TryGetValue(eventId, out var marker)
               && EarlyMainlineData.IsDailyQuest(marker.Number("quest_id"));
    }

    /// <summary>
    /// A district (kind 0) or world (kind 1) marker tap. Startable dailies are taken through the
    /// same gate as the board's 接受; a pending daily at the marker's step runs the hand-in row.
    /// </summary>
    private bool HandleDailyMarker(int kind, int eventId, List<SyncChannels.Reply> effect)
    {
        var source = kind == 0 ? EarlyMainlineData.DistrictEvents : EarlyMainlineData.WorldEvents;
        if (!source.TryGetValue(eventId, out var marker)) return false;
        var questId = marker.Number("quest_id");
        if (!EarlyMainlineData.IsDailyQuest(questId)) return false;
        var enabled = marker.Number("step_npc_enabled");
        var closed = marker.Number("step_npc_closed");

        if (!_progress.Quests.TryGetValue(questId, out var quest))
            return enabled == 0 && closed != 0 && TryAcceptQuest(questId, effect);
        if (quest.Status != QuestPending) return false;

        var step = quest.PendingStep > 0 ? quest.PendingStep : quest.CompletedStep;
        if (enabled == 0 || step < enabled || (closed != 0 && step >= closed)) return false;
        if (EarlyMainlineData.DailyStepFor(questId, step) is not { } daily)
            return false;
        if (!DailyStepAffordable(daily))
        {
            // A commission's cost is not met. The design pairs the hand-in row with a condition-only
            // row (item/currency "less than") that plays the refusal AVG, e.g. 「好的，请交给我们吧。
            // （委托的物品还没有凑齐，下次再来吧。）」. That row names no quest, so it only reaches
            // the client when the marker answers with it; returning false here was the dead tap.
            if (daily.Hint == 0 || !CanRunTrigger((uint)daily.Hint)) return false;
            effect.Add(TriggerPush((uint)daily.Hint));
            effect.AddRange(RunTrigger((uint)daily.Hint));
            return true;
        }
        // The cost is met: play the greeting the design pairs with the hand-in (250xx). Its AVG
        // finishes on the advance row (254xx), which is the thing that consumes the cost and
        // advances the step -- so the scene plays before the settlement, exactly as the official
        // hand-in does. Running the advance here as well would consume twice.
        if (daily.Greeting != 0 && CanRunTrigger((uint)daily.Greeting))
        {
            // The advance row checks the commission's step as completed (ctype 3), and the client
            // refuses to send it while the step is still live -- CheckCompletedStep wants pending 0,
            // so the AVG's loading never cleared after the greeting. Settle the step as the greeting
            // opens; the advance row then replays the frame and moves to the next step, the same
            // contract SETTLE_STARTED uses for story rows.
            if (_progress.Quests.TryGetValue(questId, out var live) &&
                live.Status == QuestPending && live.PendingStep == step)
            {
                _earlySettledQuestSteps.Add((questId, step));
                CompleteQuestStep(questId, step, effect);
            }
            effect.Add(TriggerPush((uint)daily.Greeting));
            effect.AddRange(RunTrigger((uint)daily.Greeting));
            return true;
        }
        if (daily.Trigger == 0) return false;
        if (!CanRunTrigger((uint)daily.Trigger))
        {
            // The cost is met but the advance row's own step gate is closed. The same refusal scene
            // is the only meaningful answer; without it the marker tap would be silent again.
            if (daily.Hint == 0 || !CanRunTrigger((uint)daily.Hint)) return false;
            effect.Add(TriggerPush((uint)daily.Hint));
            effect.AddRange(RunTrigger((uint)daily.Hint));
            return true;
        }

        effect.Add(TriggerPush((uint)daily.Trigger));
        effect.AddRange(RunTrigger((uint)daily.Trigger));
        return true;
    }

    private bool DailyStepAffordable(EarlyMainlineData.DailyStep daily)
    {
        foreach (var (type, amount) in daily.CostCurrencies)
            if (HeldCurrency(_progress, type) is not { } balance || balance < amount) return false;
        foreach (var (id, amount) in daily.CostItems)
            if (_progress.Items.GetValueOrDefault(id) < amount) return false;
        return true;
    }

    /// <summary>Exploration command 128: the world-map marker tap, answered on the client's cmd 7.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleWorldEvent(int eventId)
    {
        lock (_progress)
        {
            var effect = new List<SyncChannels.Reply>();
            var ok = HandleDailyMarker(1, eventId, effect);
            if (!ok) ok = WorldEventHolds(eventId, effect);
            SealWorldMapSync(effect);
            return
            [
                new(RpcChannels.S2C_PlayerExploration, WorldEventCheckReply,
                    IntArgs: [ok ? 1u : 0u], EchoId: true),
                .. effect,
            ];
        }
    }
}
