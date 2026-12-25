using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Server.Channels;
using static StarTrack.Server.Game.EarlyMainlineData;

namespace StarTrack.Server.Game;

public sealed partial class GameSession
{
    /// <summary>The chapter-1 journal entry whose accept opens the chapter's gate-filler set.</summary>
    private const int ChapterOneStartQuest = 201;

    private readonly Guid _trainingOwner = Guid.NewGuid();
    public int CurrentTrainingId { get; private set; }

    /// <summary>The stage whose fight actually reached StartBattle. An early EndReward before the
    /// loading panel must not release the next attempt's owner.</summary>
    internal int TrainingBattleStartedId { get; private set; }

    internal void MarkTrainingBattleStarted() => TrainingBattleStartedId = CurrentTrainingId;

    /// <summary>The battle row the player just ran, held between ShowLoading and EndReward.</summary>
    private BattleHandoff? _pendingBattle;

    /// <summary>
    /// The training quest whose first clear was just paid. It is closed on 107, after the result
    /// panel is gone: sending QuestComplete from the winning beat made the client draw the training
    /// completion/reward popup over an attack that was still playing.
    /// </summary>
    private int _pendingTrainingQuest;

    /// <summary>
    /// The fight a StartBattle request is answering. A battle row records its own hand-off when it
    /// runs, which is what lets the exam's boards -- AVG-only rows point at them, so no quest column
    /// pairs them -- start at all. The pairing scan stays as a fallback for a StartBattle that
    /// arrives without its trigger having run (the prologue's row is the one row that both opens a
    /// quest and starts a fight), and a board with no cast is refused either way: mob_group has no
    /// member column, so who stands on it is server-authored content (#13).
    /// </summary>
    public BattleHandoff? PendingBattleHandoff()
    {
        lock (_progress)
        {
            if (_pendingBattle is not null) return _pendingBattle;
            var candidates = EarlyMainlineData.Triggers.Values
                .Where(row => row.Flag("a_battle_enable") && row.Flag("a_quest_enabled") &&
                              row.Number("a_quest_atype") == 2 &&
                              IsQuestPendingAt(row.Number("a_quest_id"), 1) &&
                              (OpeningBattleCast.HasCast(row.Number("a_battle_mob_group"), row.Number("a_battle_scene")) ||
                               BattleRosters.HasForScene(row.Number("a_battle_mob_group"), row.Number("a_battle_scene"))))
                .Select(row => new BattleHandoff(row.Number("id"), row.Number("a_battle_mob_group"),
                    row.Number("a_battle_scene"), row.Number("a_quest_id")))
                .Distinct().ToList();
            // Two different pairings would disagree about the board, and no column says which wins.
            return candidates.Count == 1 ? candidates[0] : null;
        }
    }

    /// <summary>102 abandoned the live story board; the next StartBattle must not settle it.</summary>
    public void AbandonPendingBattle()
    {
        lock (_progress)
        {
            _pendingBattle = null;
            _progress.BattleResume = null;
        }
        _battleResumePending = false;
    }

    /// <summary>
    /// A lost story board hands the map back with the quest standing where the fight found it, and
    /// that is not always a playable place. A chained fight -- 665 runs three boards back to back --
    /// stands on completed_step = N-1 / pending 0 while the board plays: the step it belongs to is
    /// opened by the win's twin, after the fight has been won. Losing there leaves no live step at
    /// all, and the retry marker is a CheckPendingStep(N) row, so the client refuses the map tap
    /// before it ever sends a packet -- 665's third board looked like a dead story point.
    ///
    /// Opening the step is the first thing a win does, so a loss does the same and stops there: the
    /// marker replays the scene the defeat cut short, and its chain ends in the board again. A
    /// defeat on a board whose step was already open is a no-op, which is what keeps one-fight steps
    /// (663's 60663) on the step they were standing on.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> EndLostStoryBattle(int triggerId, bool replayScene = true)
    {
        lock (_progress)
        {
            if (_pendingBattle?.TriggerId == triggerId) _pendingBattle = null;
            var replies = new List<SyncChannels.Reply>();
            if (ChooseAftermath(triggerId) is { DefeatReplay: not 0 } retry)
            {
                // The board stands between two AVG beats with no marker behind it (857's sewer
                // fight), so the map has nothing to retry from. Rewind the quest to the step that
                // owns the scene before the board and resync it -- the client takes the server's
                // state wholesale (PlayerQuest.HandleSyncCmd) -- then play that scene again: its
                // finish settles the step and chains straight back into the same board. A retreat
                // rewinds without replaying, so the marker is there if the player walks back.
                if (Triggers.TryGetValue(retry.DefeatReplay, out var replay) &&
                    replay.Flag("c_quest_enabled") && replay.Number("c_quest_ctype") == 3 &&
                    _progress.Quests.TryGetValue(replay.Number("c_quest_id"), out var quest) &&
                    quest.Status == QuestPending)
                {
                    // The state the replayed scene runs under: its own ctype-3 settle completes
                    // the step as the row starts, so pending 0 / completed = that step is what the
                    // scene's finish row will check.
                    var step = replay.Number("c_quest_step");
                    quest.CompletedStep = step;
                    quest.PendingStep = 0;
                    replies.Add(new(RpcChannels.S2C_PlayerQuest, QuestSyncChannel, Json: ["1"]));
                    replies.Add(new(RpcChannels.S2C_PlayerQuest, QuestSyncChannel,
                        Json: [QuestSyncData()]));
                    if (replayScene)
                    {
                        replies.Add(TriggerPush((uint)retry.DefeatReplay));
                        replies.AddRange(RunTrigger((uint)retry.DefeatReplay));
                    }
                }
                SealWorldMapSync(replies);
                return replies;
            }
            if (ChooseAftermath(triggerId) is { FollowUp: not 0 } aftermath)
                OpenStepBehindFollowUp(aftermath.FollowUp, replies);
            SealWorldMapSync(replies);
            return replies;
        }
    }

    /// <summary>
    /// A 214 resume recreates the hand-off the old socket lost. Without it the client could finish
    /// the fight but 107 would have no trigger to settle, so the win would pay the enemy drops and
    /// stop there.
    /// </summary>
    internal void RestorePendingBattle(BattleHandoff handoff)
    {
        lock (_progress)
        {
            _pendingBattle = handoff;
        }
    }

    /// <summary>
    /// Records the board a battle row hands the client and asks it to load: ShowLoading makes the
    /// client send StartBattle immediately, so the hand-off has to exist before that request lands.
    /// </summary>
    private void ApplyBattle(JsonElement row, List<SyncChannels.Reply> replies)
    {
        _pendingBattle = new BattleHandoff(row.Number("id"), row.Number("a_battle_mob_group"),
            row.Number("a_battle_scene"),
            row.Flag("a_quest_enabled") && row.Number("a_quest_atype") == 2
                ? row.Number("a_quest_id") : 0);
        replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
    }

    /// <summary>
    /// Hands the scene back after a scripted win. The aftermath AVG is pushed because no playback
    /// reported the previous one ended; the settle rows are the actions that AVG chain would have
    /// reached next, and the client has no request for them (an AVG with finish 0, or an
    /// action-only companion row).
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> SettleStoryBattle(int triggerId)
    {
        lock (_progress)
        {
            if (_pendingBattle?.TriggerId == triggerId) _pendingBattle = null;
            var replies = new List<SyncChannels.Reply>();
            // A win means the board is empty, and that is the only kill event this server has: the
            // mobs it names come from the same cast the battle was staffed from.
            var board = BoardMobs(triggerId);
            CreditKills(board, replies);
            RecordBattleWin(replies, board.Count);
            // The exp the result panel just played has to land on the account's own characters: the
            // cut-in reads the live RoleData for the difference, and the card it shows is the one the
            // next login sync sends.
            if (CastFor(triggerId) is { } cast) CreditStoryXp(cast, replies);
            // The opening fight's button tutorials end with it: a skipped button, or the S BREAK's
            // atype-5 row (no client sender), closes here rather than staying pending after the scene.
            replies.AddRange(CloseBattleTutorials());
            // A fight staged inside the city comes back as the 3D district, not the world map.
            // Exploration cmd 6 (SwitchMap) is the world-map subscene; cmd 5 (SwitchCity) is the
            // one that runs SceneExploration.ChangeToCity -> ChangeToDistrict. Which boards those
            // are is in story-mainline.json (`battle_aftermath[].return_city`), so no trigger ids
            // live here.
            var aftermath = ChooseAftermath(triggerId);
            if (aftermath?.ReturnCity == true)
                replies.Add(new(RpcChannels.S2C_PlayerExploration, SwitchCity,
                    IntArgs: [(uint)_progress.CityId, (uint)_progress.MapId]));
            if (aftermath is not { } settleAftermath)
            {
                PushStepAvgScenes(replies);
                SealWorldMapSync(replies);
                return replies;
            }
            if (settleAftermath.FollowUp != 0)
            {
                // Two fights of one step chain in a row: the twin that closed the previous step also
                // played the scene this board ended, so the step the follow-up reports was never
                // opened. See OpenStepBehindFollowUp.
                if (!FollowUpWaitsForClientReport(settleAftermath.FollowUp))
                    OpenStepBehindFollowUp(settleAftermath.FollowUp, replies);
                replies.Add(TriggerPush((uint)settleAftermath.FollowUp));
                replies.AddRange(RunTrigger((uint)settleAftermath.FollowUp));
            }
            ApplyRows(settleAftermath.Settle.SelectMany(EffectRows).ToList(), replies);
            // A board whose aftermath is the district story itself: the marker's AVG would otherwise
            // wait for a tap the video does not make. Reuse the marker's trigger/settle contract.
            if (settleAftermath.StoryEvent != 0 &&
                DistrictStoryFor(settleAftermath.StoryEvent) is { } story)
            {
                replies.Add(TriggerPush((uint)story.Trigger));
                replies.AddRange(RunTrigger((uint)story.Trigger));
                ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), replies);
            }
            // A board that also finished a hunt daily hands over to the story's own scene first; two
            // scenes in one batch would fight for the screen, so the hunt's scene stands down.
            if (replies.Any(OpensAvg)) _pendingStepAvgScenes.Clear();
            else PushStepAvgScenes(replies);
            SealWorldMapSync(replies);
            return replies;
        }
    }

    /// <summary>
    /// Picks the aftermath for a board. Most boards have one entry; 60555 is reused by quest 554
    /// step 4 and quest 560 step 6, so the entry whose follow-up row names the quest that is live
    /// at that step wins. A board with no live match keeps the first entry, which is what every
    /// single-entry board does.
    /// </summary>
    private EarlyMainlineData.AftermathEntry? ChooseAftermath(int triggerId)
    {
        var entries = EarlyMainlineData.AftermathEntriesFor(triggerId);
        if (entries.Count <= 1) return entries.Count == 0 ? null : entries[0];
        foreach (var entry in entries)
            if (entry.FollowUp != 0 &&
                EarlyMainlineData.Triggers.TryGetValue(entry.FollowUp, out var row) &&
                row.Flag("c_quest_enabled") &&
                QuestIsLiveAt(row.Number("c_quest_id"), row.Number("c_quest_step")))
                return entry;
        return entries[0];
    }

    private bool QuestIsLiveAt(int questId, int step) =>
        _progress.Quests.TryGetValue(questId, out var quest) && quest.Status == QuestPending &&
        (quest.PendingStep == step || (quest.PendingStep == 0 && quest.CompletedStep == step));

    /// <summary>
    /// The mobs a win clears: the enemy half of the cast that board was staffed from. mob_group has
    /// no member column, so the roster is server-authored content and these ids are the only kill
    /// evidence this server has (§5 批次 1, issue #13).
    /// </summary>
    /// <summary>
    /// 257 (the tutorial skip button) names the completion rows the client is watching. A row that no
    /// longer holds -- typically because the quest was already closed before the button was pressed --
    /// used to be dropped silently, so the client kept the quest in CTutorialTriggerQuestHnd's watcher
    /// and re-showed the full-screen skip panel. This reconciles every named quest: runnable rows run,
    /// and closed/pending tutorial quests get an explicit Complete so OnPlayerQuestComplete can clear
    /// the watcher on the first click.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> SkipTutorialTriggers(IReadOnlyList<uint> triggerIds)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            var quests = new HashSet<int>();
            foreach (var triggerId in triggerIds.Distinct())
            {
                if (CanRunTrigger(triggerId))
                {
                    replies.AddRange(EnterStartingCity());
                    replies.AddRange(RunTrigger(triggerId));
                    continue;
                }
                if (Triggers.TryGetValue((int)triggerId, out var row) &&
                    row.Number("a_quest_id") is var questId && questId != 0)
                    quests.Add(questId);
            }

            foreach (var questId in quests)
            {
                if (!_progress.Quests.TryGetValue(questId, out var quest)) continue;
                if (quest.Status == QuestCompleted)
                {
                    replies.Add(QuestReply(QuestComplete, questId));
                    continue;
                }
                if (quest.Status != QuestPending) continue;
                if (quest.PendingStep != 0) CompleteQuestStep(questId, quest.PendingStep, replies);
                CompleteQuest(questId, replies);
            }
            return replies;
        }
    }

    private IReadOnlyList<int> BoardMobs(int triggerId) =>
        CastFor(triggerId) is { } cast ? cast.Enemies.Select(member => member.RoleId).ToList() : [];

    /// <summary>
    /// The board a battle row was staffed from, named by the group and scene its row carries. A board
    /// whose roster is the account's own party is built from the live roster; the static table supplies
    /// the rest. Null is a refusal, not a miss: the caller leaves the row unrun rather than hand the
    /// client a fight it cannot finish. Public because the battle channel has to load the same board
    /// this reads, and the trigger gate reads it before the hand-off is recorded.
    /// </summary>
    public OpeningBattleCast.Cast? CastFor(int triggerId) =>
        Triggers.TryGetValue(triggerId, out var row) ? CastFor(triggerId, row) : null;

    private OpeningBattleCast.Cast? CastFor(int triggerId, JsonElement row)
    {
        var group = row.Number("a_battle_mob_group");
        var scene = row.Number("a_battle_scene");
        // The overlay can edit the enemy side of a hand-authored tutorial board too: the player
        // side, opening statuses and reward/script stay in the library's static board, while who stands
        // opposite the lesson is the operator's. A board with no static cast is staffed fully from
        // the overlay (party + enemies).
        var staticBoard = OpeningBattleCast.For(group, scene);
        var authored = BattleRosters.For($"story:{triggerId}");
        OpeningBattleCast.Cast? cast;
        if (authored is { Enemies.Length: > 0 })
            cast = staticBoard is not null
                ? OpeningBattleCast.WithEnemies(staticBoard, authored.Enemies)
                : RosterCast(group, scene, authored);
        else
            cast = staticBoard;
        // A scripted board may pin the party's tiles; otherwise RosterCast already applied the
        // account's board-1 布阵 row.
        if (cast is not null && authored?.Party is { Count: > 0 } party)
            cast = OpeningBattleCast.WithPartyPlacement(cast, party);
        // Every defeated enemy pays its role's sepith pool. The client draws the result row from
        // this same JSON, so the values have to be decided with the board, not invented at the win.
        return cast is null ? null : cast with { Reward = RewardWithSepith(cast) };
    }

    /// <summary>
    /// The story board's sepith is paid on the winning beat, before S2CEndBattle hands the result
    /// panel its reward row. ResultData draws each row as Balance - gained, so the ledger has to
    /// already hold the drop; settling on cmd 107 (after the panel) would print a negative.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> PayStoryBattleBeforeResult()
    {
        lock (_progress)
        {
            var pools = StorySepith(OpeningBattle.Cast);
            // The master quartz kill passives add to the enemy drops, so they join the same pools
            // the result panel prints and the wallet receives.
            foreach (var (id, amount) in OpeningBattle.SepithBonus)
                pools[id] = pools.GetValueOrDefault(id) + amount;
            if (pools.Count == 0) return [];
            var replies = new List<SyncChannels.Reply>();
            foreach (var (id, amount) in pools)
            {
                AddCurrency(id, amount);
                replies.Add(CurrencyReply(id));
            }
            return replies;
        }
    }

    /// <summary>
    /// The sepith a story board's win pays: each enemy's gift_group pool, summed by id.
    /// </summary>
    internal static SortedDictionary<int, int> StorySepith(OpeningBattleCast.Cast cast)
    {
        var pools = new SortedDictionary<int, int>();
        foreach (var enemy in cast.Enemies)
            foreach (var (id, amount) in BattleTiming.SepithOf(enemy.RoleId))
                pools[id] = pools.GetValueOrDefault(id) + amount;
        return pools;
    }

    /// <summary>
    /// The cast's reward JSON with the enemy pools merged into its `sepiths` map. That map carries
    /// every currency type the result panel draws (Cash/Mira and the seven sepiths), so a board
    /// that already pays one of them (the authored opening's 80/1000) keeps it and gains the rest.
    /// </summary>
    private static string RewardWithSepith(OpeningBattleCast.Cast cast)
    {
        var pools = StorySepith(cast);
        if (pools.Count == 0 || string.IsNullOrEmpty(cast.Reward)) return cast.Reward;
        var reward = JsonNode.Parse(cast.Reward)!.AsObject();
        var sepiths = reward["sepiths"] as JsonObject ?? new JsonObject();
        foreach (var (id, amount) in pools)
        {
            var key = id.ToString(CultureInfo.InvariantCulture);
            sepiths[key] = (sepiths[key]?.GetValue<int>() ?? 0) + amount;
        }
        reward["sepiths"] = sepiths;
        return reward.ToJsonString();
    }

    /// <summary>
    /// A story board staffed from the operator's roster. The party is the account's own, as on every
    /// story board; the enemy side, its levels and its tiles come from the overlay. A party that may
    /// lose is still handed the fight: the script has a defeat branch, and refusing here leaves the
    /// AVG-finish trigger with nothing to do -- the client's step stays pending and the story stops.
    /// </summary>
    private OpeningBattleCast.Cast? RosterCast(int mobGroupId, int sceneId,
        BattleRosters.Roster roster)
    {
        var party = TrainingParty();
        if (party.Count == 0) return null;
        var levels = TrainingPartyLevels();
        // A story board is the account's own party, exactly like a training board: the authored
        // enemy side comes from the board, while the player side's skills come from the account
        // (owned crafts/S, plus any kit the board itself authors). No story-specific art list is
        // pinned here -- the opening/exam casts are the only authored player sides.
        var cast = BoardLibrary.BuildCast(roster with { MobGroup = mobGroupId, Scene = sceneId },
            party, levels, StoryBattleReward(party, levels), designOf: _progress.DesignOf);
        cast = OpeningBattleCast.WithDeploymentAndParty(
            cast, _progress.DeploymentOf(_progress.TeamSelect), roster.Party);
        return WithOwnedSkills(cast);
    }

    /// <summary>
    /// The rehearsal's story branch: the same two shapes <see cref="CastFor(int)"/> fields, with the
    /// page's unsaved column. A static tutorial board keeps its authored player side and swaps only
    /// the enemies; a dynamic board is built from the submitted roster exactly as an overlay would be.
    /// </summary>
    private OpeningBattleCast.Cast? PreviewStoryCast(int triggerId, BattleRosters.Roster roster)
    {
        var row = Triggers[triggerId];
        var group = row.Number("a_battle_mob_group");
        var scene = row.Number("a_battle_scene");
        if (OpeningBattleCast.For(group, scene) is { } staticBoard)
        {
            var cast = OpeningBattleCast.WithEnemies(staticBoard, roster.Enemies);
            if (roster.Party is { Count: > 0 } fixedParty)
                cast = OpeningBattleCast.WithPartyPlacement(cast, fixedParty);
            return WithOwnedSkills(cast);
        }
        return RosterCast(group, scene, roster);
    }

    /// <summary>
    /// The result panel's row for a story battle: CN07 shows the named party leaving the 104 fight at
    /// EXP+20, so every order carries the same 20 and the level its own curve walks to. The panel
    /// animates from this row while <see cref="CreditStoryXp"/> walks the same curve, so the two agree.
    /// </summary>
    private string StoryBattleReward(IReadOnlyList<int> party, IReadOnlyDictionary<int, int> levels)
    {
        const int gained = 20;
        var exps = party.Select((pid, order) =>
        {
            var (level, _) = BattleTiming.CurveOfRole(_progress.DesignOf(pid))
                .AddXp(levels[pid], _progress.RoleXp(pid), gained);
            return (order, row: new { old_lv = levels[pid], new_lv = level, exp = gained });
        }).ToDictionary(entry => entry.order.ToString(), entry => new[]
        {
            entry.row,
            new { old_lv = 0, new_lv = 0, exp = 0 },
        });
        return JsonSerializer.Serialize(new
        {
            items = new Dictionary<int, int>(), sepiths = new Dictionary<int, int>(), exps, death = 0,
        });
    }

    /// <summary>The ack row a stage's opening AVG lives in: the one row that plays it and closes the stage's quest.</summary>
    private static int TrainingOpeningTrigger(JsonElement stage)
    {
        var quest = stage.Number("quest");
        var rows = EarlyMainlineData.Triggers.Values
            .Where(row => row.Flag("a_avg_enabled") && row.Flag("a_quest_enabled") &&
                          row.Number("a_quest_atype") == 1 && row.Number("a_quest_id") == quest)
            .Select(row => row.Number("id")).ToList();
        return rows.Count == 1 ? rows[0] : 0;
    }

    /// <summary>One battle hand-off read out of a trigger row.</summary>
    public sealed record BattleHandoff(int TriggerId, int MobGroupId, int SceneId, int QuestId);

    public SyncChannels.Reply TrainingSyncReply()
    {
        lock (_progress)
        {
            // The panel draws 「今日次数限制」 from this map, so a sync is also a place a live client
            // sees yesterday's runs retire.
            EnsureTrainingDayCycle();
            // Accounts that cleared a stage before the stage-star achievements existed still have
            // TrainingReward[id] = 1 but no stars. A sync is the first place the panel asks, so give
            // those old clears their 1★ (the death count from that fight was never stored). Activity
            // stages keep their star rows in ActivityTables rather than the training export.
            foreach (var stageId in _progress.TrainingReward.Keys)
            {
                var ids = EarlyMainlineData.StageAchievements(stageId);
                if (ids.Length > 0) GrantAchievement(ids[0]);
                else if (ActivityTables.ById.TryGetValue(stageId, out var stage) && stage.stage_achv.Count > 0)
                    GrantAchievement(stage.stage_achv[0]);
            }
            return new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.SyncReply,
                // intArgs[1] is the client's whole notion of "now"; it must be local wall-clock
                // seconds or every window it rebuilds from it lands eight hours off (ServerClock).
                IntArgs: [0, (uint)ServerClock.WireEpoch],
                Json: [JsonSerializer.Serialize(new
                {
                    hidden = new Dictionary<int, int>(), reward = _progress.TrainingReward,
                    reset = new Dictionary<int, int>(), entrance = _progress.TrainingEntranceDay,
                    purchase = new Dictionary<int, int>(),
                })], EchoId: true);
        }
    }

    /// <summary>
    /// Rolls the 每日次数 ledger over at the local 06:00 boundary the daily quests share. Called by
    /// every reader of an entrance count -- the panel sync, the execute/replay paths and the sweeps.
    /// The lifetime ledger (<see cref="PlayerProgress.TrainingEntrance"/>) is deliberately never
    /// cleared: the 每日/每周 achievements subtract their baselines from it.
    /// </summary>
    private void EnsureTrainingDayCycle()
    {
        var key = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        if (_progress.TrainingEntranceCycle == key) return;
        _progress.TrainingEntranceCycle = key;
        _progress.TrainingEntranceDay.Clear();
    }

    /// <summary>
    /// Bumps one stage's lifetime and today's entrance counters together and returns today's total,
    /// which is the number the client stores as EntranceData and subtracts from daily_times.
    /// </summary>
    private int AddTrainingEntrance(int stageId, int count)
    {
        EnsureTrainingDayCycle();
        _progress.TrainingEntrance[stageId] =
            _progress.TrainingEntrance.GetValueOrDefault(stageId) + count;
        var today = _progress.TrainingEntranceDay.GetValueOrDefault(stageId) + count;
        _progress.TrainingEntranceDay[stageId] = today;
        return today;
    }

    /// <summary>
    /// The roll the winning beat paid, kept until the result panel's payload is built so the panel
    /// prints exactly what the account received. The prep page's 报酬 list is the stage's
    /// rush_gift, and a sweep is the same battle played automatically: both roll it per clear.
    /// </summary>
    private (int Stage, Dictionary<int, int> Currencies, Dictionary<int, int> Items,
        Dictionary<int, int> Roles)? _battleGiftRoll;

    public IReadOnlyList<SyncChannels.Reply> ExecuteTraining(int id)
    {
        lock (_progress)
        {
            // Judged before anything is spent: a stage whose opening row the export does not name
            // cannot be paid for, and AP is gone the moment this method decides otherwise. A battle
            // stage is judged the same way -- with no board this server can finish it would spend the
            // AP and then leave the client waiting on a loading panel (#13).
            var isExploration = ExplorationStages.TryGetValue(id, out var stage);
            if (!isExploration && !Training.TryGetValue(id, out stage))
            {
                // A chapter's 全部挑战的通关报酬 is a type-2 activity row: no battle, no quest, one
                // giftbox. It is served here because both battle exports are stage-only.
                if (ActivityTables.ChestById.TryGetValue(id, out var chest)) return ExecuteActivityChest(chest);
                return ActivityTables.ById.TryGetValue(id, out var activity)
                    ? ExecuteActivity(activity)
                    : [TrainingRefusal()];
            }
            var isAvgStage = !isExploration && stage.Number("type") == 0;
            var isRewardStage = stage.Number("type") == 2;
            var openingRow = isAvgStage ? TrainingOpeningTrigger(stage) : 0;
            var cleared = isExploration
                ? _progress.TrainingReward.ContainsKey(id)
                : IsQuestCompleted(stage.Number("quest"));
            if (_progress.TrainingOwner is not null || !TrainingQualified(stage) ||
                ActionPool().Ap < stage.Number("ap") ||
                // A cleared type-0 episode is replayable: the client keeps the row clickable
                // (QuestUtil reports a completed quest as Startable), and the official panel
                // replays the scene from a cleared row. Only a missing opening row refuses.
                (isAvgStage && openingRow == 0) ||
                // A battle stage still needs a board this server can staff: no cast means
                // StartBattle would answer 9997 after the AP was spent. Whether the party can win
                // is not the server's call -- the script has a defeat branch (EndBattle false), and
                // the panel's 挑战 is the player's choice. The old clearability gate refused 战斗10
                // (1012) with a bare 操作失败 for a party the prediction could not clear, before
                // the fight ever ran (bug14).
                (!isAvgStage && !isRewardStage && TrainingCast(id, reward: "") is null) ||
                (isRewardStage && cleared) ||
                (TrainingBattle.Started && !TrainingBattle.Finished)) return [TrainingRefusal()];

            var quest = stage.Number("quest");
            var replies = new List<SyncChannels.Reply>();
            if (!PayActionAp(stage.Number("ap"))) return [TrainingRefusal()];
            var entrance = AddTrainingEntrance(id, 1);
            _progress.TrainingReward.TryGetValue(id, out var reward);
            replies.Add(new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.ExecuteReply,
                // A reward stage (the treasure chest) is already cleared by this same request. The
                // client needs that flag in the Execute frame itself: its type-2 callback asks
                // TrainingEventUtil.IsStageCleared immediately, before the later Sync frame lands.
                IntArgs: [0, (uint)id, (uint)entrance, isRewardStage ? 1u : (uint)reward], EchoId: true));
            if (isExploration)
            {
                if (isRewardStage)
                {
                    replies.AddRange(CompleteExplorationRewardStage(id, stage));
                    return replies;
                }
                // 剧情戰役 (book 1 chapter 50) is quest-backed: the client draws 可挑战 from the quest
                // being Startable and only calls the stage 已通关 once the quest is Completed, so the
                // accept has to ride in front of the loading frame. A replay finds the quest already
                // Completed (StartQuest only re-accepts a Startable row) and changes nothing.
                if (quest != 0) StartQuest(quest, replies);
                CurrentTrainingId = id;
                _progress.TrainingOwner = _trainingOwner;
                replies.Add(new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
                    Json: [JsonSerializer.Serialize(ActionEnergyFrame())]));
                replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
                return replies;
            }
            StartQuest(quest, replies);
            if (isRewardStage)
            {
                // TrainingEventStageType.Reward (PanelQuickBattle.cs:478-500): the stage has no
                // battle and no AVG. Its only job is the quest it closes -- 1071 closes 41071, the
                // hard band's 全部挑战通关报酬, and the client reads that Completed status before
                // it lets the 梦魇 difficulty item be pressed. Paying the quest's own reward trigger
                // here is the same CompleteQuest the type-0 AVG stages reach through their rows.
                CompleteQuest(quest, replies);
                return replies;
            }
            if (stage.Number("type") == 0)
            {
                // Quest-backed AVG entries do not play anything in PanelQuickBattle.Executed. The row
                // that plays the intro AVG is the one that also closes the stage's own quest -- 30005
                // for stage 1001, whose trigger column (30003) carries no action at all.
                // The first-clear record lands before the row runs: that record is what the row's
                // own quest action authorizes itself against.
                replies.Add(TriggerPush((uint)openingRow));
                if (cleared)
                {
                    // Replay of a cleared episode: the quest and its reward were settled on the
                    // first clear, so only the AVG runs again. There is no pending quest to close
                    // and no second payout; the client's reward popup skips cleared stages because
                    // GetUnclearedStageIDs no longer lists this one.
                    _progress.TrainingReward[id] = 1;
                    replies.Add(TrainingSyncReply());
                    return replies;
                }
                _progress.TrainingReward[id] = 1;
                ApplyRows(EffectRows(openingRow), replies);
                // 有效属性's AVG is the first segment of the stage chain: entering it finishes the
                // list's first hand (9068) and the next one (9069) takes over for 战斗（1）. The pass
                // below is the same one every story completion runs; the entries it may touch are
                // already settled by this point.
                replies.AddRange(CompleteTutorialsOn("training"));
                replies.AddRange(StartMapTutorial());
                replies.Add(TrainingSyncReply());
            }
            else
            {
                CurrentTrainingId = id;
                _progress.TrainingOwner = _trainingOwner;
                replies.Add(new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
                    Json: [JsonSerializer.Serialize(ActionEnergyFrame())]));
                // 战斗 - 属性相克 opens as the book's first page once the battle scene is up: the
                // client cannot be told to open it on the info page (opening that page sends no
                // request), and any push made while a panel is up is queued and spent unseen. The
                // 挑战 press is the last frame the client reads before the scene switch, so the
                // page lands at the head of the fight's own book (1/5, ahead of 39-42).
                replies.AddRange(QuickBattleTutorialPush());
                replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
                // The training list's own guide ends on this press (90681 lights the stage row and
                // the panel's 挑战 hand until the fight starts). 9069 is `battle`, not `training`:
                // it is armed by the AVG's own batch, and the AVG's training pass would close it in
                // the same frame it was opened -- the hand would never be drawn.
                replies.AddRange(CompleteTutorialsOn("training"));
                replies.AddRange(CompleteTutorialsOn("battle"));
            }
            return replies;
        }
    }

    /// <summary>
    /// The sweep button (TrainingEventRushDefine/RushButtonOnClickAction): one execution costs the
    /// stage's AP and one item 98, multiplies both by the requested count, and hands out the stage's
    /// rush_gift once per execution. The client only checks its local bag before sending, so every
    /// price and the cleared gate are enforced here.
    ///
    /// The rush gift is the repeatable sepith source: 1141002-1141020 each carry 24-30 of one of
    /// sepiths 32-38, plus Mira and materials. Rewards are summed and pushed as one GiftBoxResultInfo
    /// because PanelQuickBattle's report reads that aggregate, not one entry per run.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> RushTraining(int id, int count) =>
        RushTraining(id, count, Random.Shared);

    internal IReadOnlyList<SyncChannels.Reply> RushTraining(int id, int count, Random rng)
    {
        lock (_progress)
        {
            // 大乱斗 / 连续接战 share the quick-battle sweep button but keep their gifts as a
            // literal list rather than a giftbox id. A sweep is one battle won automatically, so
            // it rolls the same list and pays the same exp and AP price as the fight.
            if (ActivityTables.ById.TryGetValue(id, out var activity))
                return RushActivity(activity, count, rng);
            var isExploration = ExplorationStages.TryGetValue(id, out var stage);
            if (!isExploration && !Training.TryGetValue(id, out stage)) return [RushRefusal()];
            var gift = stage.Number("rush_gift");
            var cleared = isExploration
                ? _progress.TrainingReward.ContainsKey(id)
                : IsQuestCompleted(stage.Number("quest"));
            // A treasure row costs no AP; sweeping it would mint its gift on every press.
            if (isExploration && stage.Number("type") == 2) return [RushRefusal()];
            // Rows with a positive daily_times need the daily reset bookkeeping the slice does not
            // model yet. Every exported stage is -1 (unlimited), so refusing the rest costs nothing.
            if (count < 1 || count > 10 || stage.Flag("close_rush") || gift == 0 || !HasGift(gift) ||
                stage.Number("daily_times") != -1 || !cleared ||
                _progress.TrainingOwner is not null ||
                (TrainingBattle.Started && !TrainingBattle.Finished))
                return [RushRefusal()];

            var ap = stage.Number("ap") * count;
            var tickets = count;
            var consum = stage.Number("consum_item");
            // The bag is checked before the pool: paying AP and then refusing over a ticket would
            // cost the player the run.
            if (_progress.Items.GetValueOrDefault(98) < tickets ||
                (consum != 0 && _progress.Items.GetValueOrDefault(consum) < count) ||
                !PayActionAp(ap))
                return [RushRefusal()];

            AddItem(98, -tickets);
            if (consum != 0) AddItem(consum, -count);

            // A sweep is the battle it stands in for: the board's enemy column is credited to the
            // kill ledger once per execution, so daily 「击杀」 commissions advance too. Without
            // this only a manual win fed CreditKills (bug21).
            var sweepCast = isExploration
                ? ExplorationCast(id, "", gate: false)
                : TrainingCast(id, reward: "", gate: false);
            var replies = new List<SyncChannels.Reply>();

            var (currencies, items, roles) = RollRushGift($"stage:{id}", gift, count, rng);
            var roleReplies = new List<SyncChannels.Reply>();
            foreach (var (target, amount) in currencies) AddCurrency(target, amount);
            foreach (var (target, amount) in items) AddItem(target, amount);
            foreach (var (target, amount) in roles) GrantRole(target, amount, roleReplies);

            var exp = stage.Number("reward_exp") * count;
            GrantPlayerXp(exp);
            var entrance = AddTrainingEntrance(id, count);

            replies.Add(new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.RushReply,
                IntArgs: [0, (uint)id, (uint)exp, (uint)entrance, 0],
                Json: [JsonSerializer.Serialize(new { currency = currencies, item = items, role = roles })],
                EchoId: true));
            replies.Add(new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
                Json: [JsonSerializer.Serialize(ActionEnergyFrame())]));
            CreditSweepKills(sweepCast, count, replies);
            replies.AddRange(roleReplies);
            replies.AddRange(ResourceReplies());
            replies.Add(TrainingSyncReply());
            PushStepAvgScenes(replies);
            return replies;
        }
    }

    /// <summary>
    /// One rush-gift pay-out: every entry is rolled per execution, so a battle clear and a sweep
    /// draw from the same distribution. Currency always lands; the item entries use
    /// <see cref="DropRates"/> (stage override ?? item override ?? embedded default). A type-4
    /// entry names an itemdrop pool rather than an item (<see cref="GiftDropTables"/>): one of the
    /// box's pools is picked and drawn once per execution.
    /// </summary>
    internal (Dictionary<int, int> Currencies, Dictionary<int, int> Items, Dictionary<int, int> Roles)
        RollRushGift(string key, int giftId, int count, Random rng) =>
        RollGift(key, Gifts(giftId).EnumerateArray()
            .Select(entry => (entry.Number("type"), entry.Number("id"), entry.Number("amount")))
            .ToList(), count, rng);

    /// <summary>The shared gift payout behind both a giftbox rush gift and an activity literal list.</summary>
    private static (Dictionary<int, int> Currencies, Dictionary<int, int> Items, Dictionary<int, int> Roles)
        RollGift(string key, IReadOnlyList<(int Type, int Id, int Amount)> entries, int count, Random rng)
    {
        var currencies = new Dictionary<int, int>();
        var items = new Dictionary<int, int>();
        var roles = new Dictionary<int, int>();
        var pools = new List<(int PoolId, int Times)>();
        foreach (var (type, id, unit) in entries)
        {
            if (unit <= 0 || id <= 0) continue;
            if (type == 4)
            {
                pools.Add((id, unit));
                continue;
            }
            if (type is not (1 or 2 or 3)) continue;
            var chance = DropRates.Chance(key, type, id);
            var amount = 0;
            for (var run = 0; run < count; run++)
                if (chance >= 100 || rng.Next(100) < chance) amount += unit;
            if (amount <= 0) continue;
            var targetMap = type == 1 ? currencies : type == 3 ? roles : items;
            targetMap[id] = targetMap.GetValueOrDefault(id) + amount;
        }
        if (pools.Count > 0)
        {
            for (var run = 0; run < count; run++)
                foreach (var rolled in GiftDropTables.RollBox(pools, rng))
                {
                    var targetMap = rolled.Type switch
                    {
                        1 => currencies,
                        2 => items,
                        3 => roles,
                        _ => null,
                    };
                    if (targetMap is null || rolled.Id <= 0 || rolled.Amount <= 0) continue;
                    targetMap[rolled.Id] = targetMap.GetValueOrDefault(rolled.Id) + rolled.Amount;
                }
        }
        return (currencies, items, roles);
    }

    /// <summary>
    /// One activity stage's sweep: same price (AP + one 自动扫荡券 per execution) and same rush
    /// gift the prep page prints, rolled per execution like the battle it stands in for.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> RushActivity(
        ActivityTables.Stage stage, int count, Random rng)
    {
        if (count < 1 || count > 10 || stage.rush_gift.Count == 0 ||
            !_progress.TrainingReward.ContainsKey(stage.id) ||
            _progress.TrainingOwner is not null ||
            (TrainingBattle.Started && !TrainingBattle.Finished))
            return [RushRefusal()];
        var ap = stage.ap * count;
        if (_progress.Items.GetValueOrDefault(98) < count || !PayActionAp(ap))
            return [RushRefusal()];

        AddItem(98, -count);
        // The same battle-award contract as training/exploration: the activity's generated board
        // still has an enemy column, so its sweep feeds the daily kill ledger.
        var replies = new List<SyncChannels.Reply>();

        var (currencies, items, roles) = RollGiftEntries($"activity:{stage.id}", stage.rush_gift, count, rng);
        var roleReplies = new List<SyncChannels.Reply>();
        foreach (var (target, amount) in currencies) AddCurrency(target, amount);
        foreach (var (target, amount) in items) AddItem(target, amount);
        foreach (var (target, amount) in roles) GrantRole(target, amount, roleReplies);

        var exp = stage.reward_exp * count;
        GrantPlayerXp(exp);
        var entrance = AddTrainingEntrance(stage.id, count);

        replies.Add(new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.RushReply,
            IntArgs: [0, (uint)stage.id, (uint)exp, (uint)entrance, 0],
            Json: [JsonSerializer.Serialize(new { currency = currencies, item = items, role = roles })],
            EchoId: true));
        replies.Add(new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
            Json: [JsonSerializer.Serialize(ActionEnergyFrame())]));
        CreditSweepKills(ActivityCast(stage.id, "", gate: false), count, replies);
        replies.AddRange(roleReplies);
        replies.AddRange(ResourceReplies());
        replies.Add(TrainingSyncReply());
        PushStepAvgScenes(replies);
        return replies;
    }

    /// <summary>
    /// A sweep is one automatically-won battle. Feed its enemy column to the same kill ledger and
    /// battle-win counters a manual clear uses, once per execution; CreditKills is idempotent once
    /// the daily step settles, so a sweep count above the target simply leaves it complete.
    /// </summary>
    private void CreditSweepKills(OpeningBattleCast.Cast? cast, int count,
        List<SyncChannels.Reply> replies)
    {
        if (cast is null) return;
        var mobIds = cast.Enemies.Select(member => member.RoleId).ToList();
        for (var run = 0; run < count; run++)
        {
            CreditKills(mobIds, replies);
            RecordBattleWin(replies, mobIds.Count);
        }
    }

    /// <summary>
    /// The same roll for an activity stage's rush gift, which the export carries as a literal list
    /// instead of a giftbox id.
    /// </summary>
    private static (Dictionary<int, int> Currencies, Dictionary<int, int> Items, Dictionary<int, int> Roles)
        RollGiftEntries(string key, IReadOnlyList<ActivityTables.GiftEntry> entries, int count, Random rng) =>
        RollGift(key, entries.Select(entry => (entry.type, entry.id, entry.amount)).ToList(), count, rng);

    private bool TrainingQualified(JsonElement stage)
    {
        if (stage.Number("quest") == 0) return ExplorationQualified(stage);
        // A stage exported without its quest row can never be judged; refuse it instead of throwing
        // out of the request handler (the row would have no browse/qualify gate to stand on).
        if (!Quests.TryGetValue(stage.Number("quest"), out var quest)) return false;
        return ConditionsOfTriggerHold(quest.Number("trigger_on_browse")) &&
               ConditionsOfTriggerHold(quest.Number("trigger_on_qualify"));
    }

    /// <summary>The gate of a row the client never asks for, such as a stage's browse or qualify check.</summary>
    private bool ConditionsOfTriggerHold(int triggerId) =>
        triggerId == 0 || Triggers.TryGetValue(triggerId, out var row) && ConditionsHold(row);

    /// <summary>
    /// Walks the configured map-button tutorial chain and opens every step the account has reached.
    /// The chain lives in story-mainline.json (`map_tutorials`): quest, start row, completion row,
    /// predecessor (or the story step the beat annotates) and the step to settle on start. Nothing
    /// about 9003/9004/9073 or 95031/95041/95731 is hardcoded here, so a package update or a
    /// disabled step is a data edit.
    ///
    /// A save that predates the arming fix is repaired here too: a pending quest whose armed step is
    /// still live gets its step settled, which is what lets the client's own TriggerAction send the
    /// completion row on the next click. Called on login, whenever a story quest closes, and when a
    /// story quest reaches a step.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> StartMapTutorial()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            // A save that was recorded on one of the exam's cut beats is moved to the next beat the
            // video actually plays. CN02 films one board, so steps 2/3 (the 20004/60099 and
            // 20005/60100 tutorial fights) and step 5 (AVG 29010's treasure chest) have no scene;
            // leaving the save there would point the marker at the same dead content again.
            RepairCutExamSteps(replies);
            RepairAirshipTutorial(replies);
            RepairLivGuide(replies);
            CloseStaleCoreCircuitGuide(replies);
            RepairBypassedExploreTutorial(replies);
            RepairStaleFirstCityGuides(replies);
            RepairOutOfOrderFormationTutorial(replies);
            RepairCompletedProficiencyGuide(replies);
            RepairStepStoryEntries(replies);
            RepairTakenLastSteps(replies);
            RepairStalledStepChain(replies);
            RepairPoliceTrainingLastStep(replies);
            SettleFirstCityBubbleAtReportStep(replies);
            // The client does not restore the orbment sub-panel across sessions. A save left on
            // step 2/3 of 9012 would resume with its hand pointing at the quartz list, while the
            // fresh sub-panel is still on the slot list and cannot open that list. Restart the
            // equip lesson at the slot-selection step; the hand chain then runs from the top.
            if (_progress.Quests.TryGetValue(OrbmentGuideQuest, out var orbmentLesson) &&
                orbmentLesson.Status == QuestPending && orbmentLesson.CompletedStep is 2 or 3)
            {
                orbmentLesson.CompletedStep = 1;
                orbmentLesson.PendingStep = 0;
                orbmentLesson.KilledMobs.Clear();
            }
            // The 9020 upgrade sub-panel has the same restore problem: a fresh panel is still on
            // the quartz list while step 3 would point its hand at the 强化 button. Restart at the
            // quartz-selection step so the player picks a quartz before the upgrade page opens.
            if (_progress.Quests.TryGetValue(QuartzUpgradeGuideQuest, out var upgradeLesson) &&
                upgradeLesson.Status == QuestPending && upgradeLesson.CompletedStep is 2 or 3)
            {
                upgradeLesson.CompletedStep = 1;
                upgradeLesson.PendingStep = 0;
                upgradeLesson.KilledMobs.Clear();
            }
            // A save caught on an orbment lesson's arming step (the old build or a partial repair)
            // is moved forward here; the gate that hides the 导力器 button reads the completed step.
            // 9012 is restarted here when the switch lesson already closed: 98505 aborted the city
            // copy on the 导力器 click, and a login in between must still bring the equip lesson back.
            if (IsQuestCompleted(CharacterSwitchGuideQuest) &&
                !_progress.Quests.ContainsKey(OrbmentGuideQuest))
                replies.AddRange(RunTrigger(OrbmentGuideStart));
            ArmOrbmentLesson(replies);
            // The chain after the orbment upgrade: 9020 closes -> 9017 (Mira recruit), 9017 closes
            // -> 9051 (equipment/weapon selection), 9051 closes -> 9014 (proficiency). A save that
            // logged in between those closures is moved forward here; 1009014 is 9014's copper.
            if (IsQuestCompleted(QuartzUpgradeGuideQuest) &&
                !_progress.Quests.ContainsKey(RecruitGuideQuest))
                replies.AddRange(RunTrigger(RecruitGuideStart));
            if (IsQuestCompleted(RecruitGuideQuest) &&
                !(_progress.Quests.TryGetValue(RecruitResultQuest, out var resultGuide) &&
                  resultGuide.Status == QuestPending) &&
                !_progress.Quests.ContainsKey(EquipmentTutorialQuest))
                replies.AddRange(RunTrigger(EquipmentTutorialStart));
            if (IsQuestCompleted(EquipmentTutorialQuest) &&
                !_progress.Quests.ContainsKey(EquipmentGuideQuest))
            {
                replies.AddRange(RunTrigger(EquipmentGuideStart));
                if (EarlyMainlineData.Triggers.ContainsKey(EquipmentGuideMatGift) &&
                    _progress.SettledTriggers.Add(EquipmentGuideMatGift))
                    replies.AddRange(RunTrigger(EquipmentGuideMatGift));
            }
            // 9014 closes -> 9080, the event guide: the quickbar's 活动事件 hand and bubble
            // (90801) plus the 连续接战 hand inside the event grid. 95809 is that button's own
            // TriggerAction and closes the quest.
            if (IsQuestCompleted(EquipmentGuideQuest) &&
                !_progress.Quests.ContainsKey(ContinuousBattleGuideQuest))
                replies.AddRange(RunTrigger(ContinuousBattleGuideStart));
            // A tutorial step left pending by an older build cannot be reported by the client's
            // completion row (95179/95149 check the step as completed), so settle it on login.
            foreach (var lesson in ArmedGuideQuests)
                if (_progress.Quests.TryGetValue(lesson, out var pendingLesson) &&
                    pendingLesson.Status == QuestPending && pendingLesson.PendingStep > 1)
                    CompleteQuestStep(lesson, pendingLesson.PendingStep, replies);
            foreach (var step in EarlyMainlineData.MapTutorials)
            {
                if (!step.Enabled) continue;
                if (_progress.Quests.TryGetValue(step.Quest, out var quest))
                {
                    if (quest.Status == QuestCompleted) continue;
                    if (step.Quest == 9003) CompleteStaleFirstCityBubble(replies);
                    // A beat whose story quest already closed cannot stay pending: 9003 annotates
                    // quest 102's report step, so the report itself is what closes it.
                    if (step.CompleteWhen != 0 && IsQuestCompleted(step.CompleteWhen))
                    {
                        CloseMapTutorial(step, quest, replies);
                        continue;
                    }
                    ArmMapTutorialStep(step, quest, replies);
                    continue;
                }
                if (!MapTutorialOpens(step)) continue;
                replies.AddRange(RunTrigger((uint)step.Start));
                if (step.Quest == 9003) CompleteStaleFirstCityBubble(replies);
                if (!_progress.Quests.TryGetValue(step.Quest, out quest) ||
                    quest.Status != QuestPending) continue;
                // A save that is already past the beat's window must not keep it pending: the
                // client's ESCNOWORKID gate (RemoteClickableButtonManager) refuses Esc/Back for
                // every listed quest still Pending, and the bubble's own row is unreachable.
                if (step.CompleteWhen != 0 && IsQuestCompleted(step.CompleteWhen))
                {
                    CloseMapTutorial(step, quest, replies);
                    continue;
                }
                ArmMapTutorialStep(step, quest, replies);
            }
            // The naming beat opens the moment the manual's own tutorial closes -- that close is the
            // 一键领取 click (95189), not the journal opening: starting 9009 any earlier puts its click
            // whitelist (90091) over the achievement tab the player still has to claim from.
            replies.AddRange(StartNamingTutorial());
            return replies;
        }
    }

    /// <summary>
    /// CN03 5:33--5:47: after the claim, Michel says 「决定行动代号吧」 and the journal walks 交流 →
    /// 身份证明 → 玩家名. Each step is a click the journal prefab reports (95092 / 95093 / 95094), and
    /// every one of those rows -- like the overlays _90091_2/3/4 it lights -- is gated on the step
    /// before it being *completed*: TriggerTogglable and TriggerAction both go through
    /// TriggerUtil.IsTriggerable -> CheckCompletedStep, which wants pending==0. Nothing the client
    /// sends in between can report a naming step, so a step whose click has happened is settled as
    /// it is entered, as the map tutorials' arm step does. Step 1 is the 交流 click itself and is
    /// settled on the row that starts the quest, so the tab is clickable from the first frame.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartNamingTutorial()
    {
        var replies = new List<SyncChannels.Reply>();
        var beat = EarlyMainlineData.NamingTutorialStep;
        if (beat is null || !beat.Enabled) return replies;
        if (beat.After > 0 && !IsQuestCompleted(beat.After)) return replies;
        if (!_progress.Quests.ContainsKey(beat.Quest))
            replies.AddRange(RunTrigger((uint)beat.Start));
        // A save recorded mid-beat is repaired on the same pass: no naming step has an objective the
        // account can report, so the live step is always one whose click already happened.
        SettleNamingStep(beat.Quest, replies);
        return replies;
    }

    /// <summary>
    /// Settles the naming step the account is standing on. The journal advances one step per click
    /// (95092 lands on 2, 95093 on 3, 95094 on 4) and the next click is only triggerable once the
    /// landing step reads completed -- so the advance that starts the step settles it in the same
    /// batch, and the overlay for the next target lights while the player is still on the page.
    /// </summary>
    internal void SettleNamingStep(int id, List<SyncChannels.Reply> replies)
    {
        var beat = EarlyMainlineData.NamingTutorialStep;
        if (beat is null || beat.Quest != id) return;
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending) return;
        if (quest.PendingStep == 0) return;
        CompleteQuestStep(id, quest.PendingStep, replies);
    }

    /// <summary>
    /// Every lesson in the orbment chain starts on an arming step: the client's gates (90121,
    /// 90191, 90761, 90201) are CheckCompletedStep, so they turn true only once step 1 reads
    /// completed. 90191 is what toggles Button_Orbment itself, so a save left on step 1 renders
    /// the 所持物 ring with 道具 alone. None of these steps has a click of its own; they are armed
    /// as the quest starts.
    ///
    /// 9012 is the exception: its city copy exists from the fifth clear to draw the 200001810
    /// bubble, but its panel hand (_ObjMS1) and 200003898 bubble must stay dark until 9019's
    /// arts-list lesson and 9076's character switch have closed -- otherwise both lessons fold
    /// their 下一步 hands over the same panel. 98505 aborts the city copy on the 导力器 click and
    /// 95121 restarts it after 9076; only that second copy is armed here.
    /// </summary>
    private void ArmOrbmentLesson(List<SyncChannels.Reply> replies)
    {
        foreach (var id in ArmedGuideQuests)
        {
            if (id == OrbmentGuideQuest && !IsQuestCompleted(CharacterSwitchGuideQuest)) continue;
            if (_progress.Quests.TryGetValue(id, out var quest) &&
                quest.Status == QuestPending && quest.PendingStep == 1)
                CompleteQuestStep(id, 1, replies);
        }
    }

    private static readonly int[] OrbmentLessonQuests =
        [OrbmentGuideQuest, ArtsGuideQuest, CharacterSwitchGuideQuest, QuartzUpgradeGuideQuest,
         RecruitGuideQuest, EquipmentTutorialQuest, EquipmentGuideQuest];

    /// <summary>Every lesson whose first step is an arming step, including the event guide.</summary>
    private static readonly int[] ArmedGuideQuests =
        [..OrbmentLessonQuests, ContinuousBattleGuideQuest, ShopTutorialQuest];

    private static bool IsOrbmentLesson(int questId) => OrbmentLessonQuests.Contains(questId);

    private static bool IsArmedGuide(int questId) => ArmedGuideQuests.Contains(questId);

    /// <summary>
    /// Whether a beat may open yet. A step chained on a predecessor waits for that quest to close;
    /// a story-gated step (9003) waits for quest 102 to sit on its report step, which is where the
    /// video shows Michel telling the player to go back to the guild.
    /// </summary>
    private bool MapTutorialOpens(EarlyMainlineData.MapTutorial step)
    {
        if (step.WhenQuest == 0) return step.After == 0 || IsQuestCompleted(step.After);
        return _progress.Quests.TryGetValue(step.WhenQuest, out var quest) &&
               quest.Status == QuestPending &&
               (quest.PendingStep == step.WhenStep ||
                quest.PendingStep == 0 && quest.CompletedStep >= step.WhenStep);
    }

    /// <summary>
    /// Opens the map tutorials that hang off a story *step* instead of a predecessor's closure.
    /// Kept apart from StartMapTutorial because that one also runs the exam-step repairs, which must
    /// not fire in the middle of the exam's own step chain (a step-3 row would be rewritten to 4).
    /// </summary>
    private void StartStoryGatedMapTutorials(List<SyncChannels.Reply> replies)
    {
        SettleFirstCityBubbleAtReportStep(replies);
        RepairLivGuide(replies);
        CloseStaleCoreCircuitGuide(replies);
        foreach (var step in EarlyMainlineData.MapTutorials)
        {
            if (!step.Enabled || step.WhenQuest == 0) continue;
            if (_progress.Quests.ContainsKey(step.Quest) || !MapTutorialOpens(step)) continue;
            replies.AddRange(RunTrigger((uint)step.Start));
            if (step.Quest == 9003) CompleteStaleFirstCityBubble(replies);
            if (!_progress.Quests.TryGetValue(step.Quest, out var quest) ||
                quest.Status != QuestPending) continue;
            ArmMapTutorialStep(step, quest, replies);
        }
    }

    /// <summary>
    /// The first-city bubble (`_Dialog90020`, gated by 90020 = quest 9001 Completed) is hidden by
    /// 90030 = quest 9002 Completed. 9002 is the first-city map's tutorial battle quest: it opens
    /// with the Explore click to light the map hand (90029) and closes when the exam is accepted.
    /// This pass covers the saves that skipped that window -- an account that reached the report
    /// without ever touching the map -- by settling a pending copy and, when the row is absent
    /// entirely, announcing start+complete so 90030 can read it. Without this the old 「去探索」
    /// bubble keeps rendering and stacks with the report bubble after returning from the map.
    /// Idempotent: a save whose 9002 is already closed is left alone.
    /// </summary>
    private void CompleteStaleFirstCityBubble(List<SyncChannels.Reply> replies)
    {
        const int tutorialBattleQuest = 9002;
        if (_progress.Quests.TryGetValue(tutorialBattleQuest, out var existing))
        {
            if (existing.Status == QuestPending)
            {
                if (existing.PendingStep != 0)
                    CompleteQuestStep(tutorialBattleQuest, existing.PendingStep, replies);
                CompleteQuest(tutorialBattleQuest, replies);
                return;
            }
            // Saves settled by the earlier build carry the row but the client may never have seen
            // its start, in which case 90030 still reads false. Re-announce start+complete.
            if (existing.Status == QuestCompleted && existing.CompletedStep == 0)
            {
                replies.Add(QuestReply(QuestStart, tutorialBattleQuest));
                replies.Add(QuestReply(QuestComplete, tutorialBattleQuest));
            }
            return;
        }
        // Start+complete, not a bare completion: the client's 90030 is CheckStatus on its own
        // quest list, and a completion for a quest it never started is not tracked.
        StartQuest(tutorialBattleQuest, replies);
        if (_progress.Quests.TryGetValue(tutorialBattleQuest, out var started) &&
            started.PendingStep != 0)
            CompleteQuestStep(tutorialBattleQuest, started.PendingStep, replies);
        CompleteQuest(tutorialBattleQuest, replies);
    }

    /// <summary>
    /// The exam AVG ends at quest 102 step 7 (the report step). The old 9001 bubble is settled
    /// there rather than only when 9003 starts: the player can press 返回 right after the AVG and
    /// see「试验地点是地下空间」stack on top of Michel's report bubble. Saves that already closed
    /// 102 are past that step, so Completed counts as well. Idempotent.
    /// </summary>
    private void SettleFirstCityBubbleAtReportStep(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(102, out var report)) return;
        var reachedReport = report.Status == QuestCompleted ||
                            report.Status == QuestPending && report.PendingStep == 7;
        if (reachedReport) CompleteStaleFirstCityBubble(replies);
    }

    /// <summary>
    /// Saves from the earlier chains still hold 9004 Pending. 9004 is the 支援/招募 hint -- its 90049
    /// gate drives the quick bar bubble 「运用游击士币去申请支持吧！」 (text 200005459) and the home
    /// 协会 inner ring -- and it belongs to the 招募 unlock *after* the naming beat. A pending copy
    /// is stale in one case: an earlier build started 9004 together with the manual, before the
    /// player had named themselves. Once 9009 is closed the guide is the one the video shows right
    /// after the name is confirmed, and it stays until its own completion row (95049) closes it.
    /// Settles its live step and closes it. Idempotent.
    /// </summary>
    private void RepairStaleFirstCityGuides(List<SyncChannels.Reply> replies)
    {
        // The legitimate window is the one right after naming, and it is also the state the video
        // records; the earlier build's copy predates 9009 and is the only one to close.
        if (IsQuestCompleted(9009)) return;
        if (!_progress.Quests.TryGetValue(9004, out var guide) || guide.Status != QuestPending) return;
        if (guide.PendingStep != 0) CompleteQuestStep(9004, guide.PendingStep, replies);
        CompleteQuest(9004, replies);
    }

    /// <summary>
    /// The formation tutorial (9010) waits for the 支援/招募 hint (9004), which waits for the naming
    /// beat (9009), which waits for the manual (9018). Two earlier chains got that order wrong: the
    /// first started 9010 straight off quest 102, the second off 9018's close, and a third straight
    /// off the naming beat. Either way a save can carry 9010 pending while its predecessor is
    /// unfinished -- and while it is pending its click whitelist (90101) is the only entry in
    /// GlobalTutorialCtrl.Clickable, which swallows the journal's tabs and puts 略过教学 on screen.
    /// Closing it lets the chain run in the same pass. Idempotent.
    /// </summary>
    private void RepairOutOfOrderFormationTutorial(List<SyncChannels.Reply> replies)
    {
        if (!IsQuestCompleted(102)) return;
        // 9004 closing is the only way 9010 may legitimately exist, so its completion is the gate.
        if (IsQuestCompleted(9004)) return;
        if (!_progress.Quests.TryGetValue(9010, out var formation) ||
            formation.Status != QuestPending) return;
        if (formation.PendingStep != 0) CompleteQuestStep(9010, formation.PendingStep, replies);
        CompleteQuest(9010, replies);
    }

    /// <summary>
    /// The earlier chain started the proficiency lesson (9014) straight off the recruit result,
    /// before the equipment lesson (9051) that is supposed to precede it. Those saves hold 9014
    /// completed while 9051 is completed too, so the equipment closure cannot start it again and
    /// the 熟练度 hand never appears. The marker makes the replay one-shot, and a save processed by
    /// the corrected chain already owns 9080 and is left alone.
    /// </summary>
    private void RepairCompletedProficiencyGuide(List<SyncChannels.Reply> replies)
    {
        if (!IsQuestCompleted(EquipmentTutorialQuest)) return;
        if (!_progress.Quests.TryGetValue(EquipmentGuideQuest, out var guide) ||
            guide.Status != QuestCompleted) return;
        if (_progress.Quests.ContainsKey(ContinuousBattleGuideQuest)) return;
        if (!_progress.SettledTriggers.Add(EquipmentGuideReplayMarker)) return;
        _progress.Quests.Remove(EquipmentGuideQuest);
        replies.AddRange(RunTrigger(EquipmentGuideStart));
    }

    /// <summary>
    /// Starts the hand-outs whose predecessor step the save has already reached. The one entry is
    /// 空港's token quest 26001 at 105 step 5: a save parked on that step before the hand-out existed
    /// would otherwise keep drawing only the bare main-quest marker, with no 前往空港 in 选择地点
    /// (CN10 0:08). The completion path is covered too, so an archive that closed 105 under the old
    /// rule still gets the airport.
    /// </summary>
    private void RepairStepStoryEntries(List<SyncChannels.Reply> replies)
    {
        foreach (var entry in EarlyMainlineData.StepStoryEntries)
        {
            if (!_progress.Quests.TryGetValue(entry.After, out var quest)) continue;
            var reached = quest.CompletedStep >= entry.AfterStep ||
                          (quest.Status == QuestPending && quest.PendingStep >= entry.AfterStep);
            // A search marker the save moved past stays on the map under the old rule (205's 空港
            // marker after 20056), so it is closed instead of reissued. 空港's permanent token
            // 26001 is not a search marker and keeps being handed out below.
            var past = quest.CompletedStep > entry.AfterStep ||
                       (quest.Status == QuestPending && quest.PendingStep > entry.AfterStep);
            if (past && EarlyMainlineData.IsSearchMarkerQuest(entry.Quest))
            {
                CloseStepHandOut(entry.Quest, replies);
                continue;
            }
            if (reached) StartQuest(entry.Quest, replies);
        }
    }

    /// <summary>
    /// A save caught on a quest's last step whose window has since grown past it. 605 was shipped to
    /// the save file under the base two-step window while the CN client runs seven, so the final
    /// AVG's finish row started step 7, <see cref="SettleStartedStep"/> refused it (7 != 2) and the
    /// journal has no way left to report: the marker is gated on step 6, the panel's 回報 needs every
    /// step complete. Now that the export adopts the CN window, the step is settled on the same rule
    /// the start path uses -- a step opened by its own atype-3 row that no trigger ever checks has
    /// nothing left to wait for. Requiring that opener keeps type-32 hold markers (26001) and the
    /// daily hunts, whose last steps are completed by the client or the kill ledger, untouched.
    /// </summary>
    private void RepairTakenLastSteps(List<SyncChannels.Reply> replies)
    {
        foreach (var quest in _progress.Quests.Values.Where(q => q.Status == QuestPending).ToArray())
        {
            var steps = QuestSteps(quest.Id);
            if (steps == 0 || quest.PendingStep != steps || quest.CompletedStep >= steps) continue;
            var step = quest.PendingStep;
            var opened = Triggers.Values.Any(row => row.Flag("a_quest_enabled") &&
                row.Number("a_quest_atype") == 3 && row.Number("a_quest_id") == quest.Id &&
                row.Number("a_quest_step") == step);
            if (!opened) continue;
            var checkedLater = Triggers.Values.Any(row => row.Flag("c_quest_enabled") &&
                row.Number("c_quest_ctype") == 3 && row.Number("c_quest_id") == quest.Id &&
                row.Number("c_quest_step") == step);
            if (checkedLater) continue;
            CompleteQuestStep(quest.Id, step, replies);
        }
    }

    /// <summary>
    /// A save caught between the two scenes of one step chain. Step S's scene ran straight into a
    /// board; the win should have handed the client the twin that opens step S+1's scene, but that
    /// twin is gated on S+1 being opened first, and after a fight nothing opens it. The server
    /// pushed the scene anyway, the client played it and then refused the finish row of the last
    /// one -- 665 sat on 3/6 with `Trigger ID 166541 is not triggerable` in the log.
    ///
    /// The shape is narrow on purpose: the step's own scene has to end in a board, and that board's
    /// aftermath has to hand over the *next* step's twin. A quest resting on a completed step with
    /// nothing pending for any other reason (156 waits for its six shops that way) is not touched --
    /// reopening its step would skip whatever it is waiting for.
    ///
    /// Reopening restores the marker standing on S+1: the tap replays the scene the fight cut short,
    /// and the chain carries on with <see cref="OpenStepBehindFollowUp"/> closing the next gap.
    /// </summary>
    private void RepairStalledStepChain(List<SyncChannels.Reply> replies)
    {
        foreach (var quest in _progress.Quests.Values.Where(q => q.Status == QuestPending).ToArray())
        {
            if (quest.PendingStep != 0) continue;
            var step = quest.CompletedStep;
            if (step < 1 || step >= QuestSteps(quest.Id)) continue;
            if (BoardAfterStepScene(quest.Id, step) == 0) continue;
            if (AdvanceRowInto(quest.Id, step + 1) is not { } advance) continue;
            if (!HasMarkerStoryAt(quest.Id, step + 1)) continue;
            ApplyRow(advance, replies);
        }
    }

    /// <summary>
    /// True when the aftermath AVG's own finish row reports the step the quest has just completed
    /// (completed_step = S, nothing pending). The client sends that row itself when the scene
    /// closes; opening step S+1 first would make its local CheckCompletedStep(S) fail against the
    /// live step and leave the AvgTrigger loading up forever. 758's 60756 win -> AVG 12634 ->
    /// 175833 has that shape: the server used to open step 3 here, then refused the client's own
    /// 175833 and the screen hung on loading.
    /// </summary>
    private bool FollowUpWaitsForClientReport(int followUp)
    {
        if (!Triggers.TryGetValue(followUp, out var row)) return false;
        if (FinishCheckOf(row) is not { } finish) return false;
        return _progress.Quests.TryGetValue(finish.Id, out var quest) &&
               quest.Status == QuestPending && quest.PendingStep == 0 &&
               quest.CompletedStep == finish.Step;
    }

    /// <summary>
    /// 758 的金战结束后，旧逻辑先把任务推进到第 3 步再播放 4/4，客户端随后的 175833 上报被本地
    /// CheckCompletedStep(758,2) 拒绝，卡在 loading。卡住时的存档停在 completed_step=3 / pending=0，
    /// 而第 4 步没有地图标记（最后一步靠任务面板报告），所以这里补开 175835 让面板回到 4/4。
    /// </summary>
    private void RepairPoliceTrainingLastStep(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(PoliceTrainingQuest, out var quest)) return;
        if (quest.Status != QuestPending || quest.PendingStep != 0 || quest.CompletedStep != 3) return;
        if (AdvanceRowInto(PoliceTrainingQuest, 4) is not { } advance) return;
        ApplyRow(advance, replies);
    }

    /// <summary>
    /// The board a step's own scene runs into, when that board's aftermath hands over the next
    /// step's twin. 0 for a step whose scene ends elsewhere -- the chain is not interrupted there.
    /// </summary>
    private int BoardAfterStepScene(int questId, int step)
    {
        foreach (var row in Triggers.Values)
        {
            if (!row.Flag("c_quest_enabled") || row.Number("c_quest_ctype") != 3 ||
                row.Number("c_quest_id") != questId || row.Number("c_quest_step") != step ||
                !row.Flag("a_avg_enabled")) continue;
            if (!AvgScripts.TryGetValue(row.Number("a_avg_id"), out var script)) continue;
            var boardId = script.Number("trigger_on_finish");
            if (!Triggers.TryGetValue(boardId, out var board) || !board.Flag("a_battle_enable")) continue;
            foreach (var entry in EarlyMainlineData.AftermathEntriesFor(boardId))
            {
                if (entry.FollowUp == 0) continue;
                if (!Triggers.TryGetValue(entry.FollowUp, out var follow) ||
                    !follow.Flag("c_quest_enabled") || follow.Number("c_quest_ctype") != 3 ||
                    follow.Number("c_quest_id") != questId ||
                    follow.Number("c_quest_step") != step + 1) continue;
                return boardId;
            }
        }
        return 0;
    }

    /// <summary>A marker whose own scene stands on this quest's step -- the tap the repair relies on.</summary>
    private static bool HasMarkerStoryAt(int questId, int step) =>
        EarlyMainlineData.DistrictStoryEntries.Any(entry =>
            entry.Value.Step == step && MarkerQuestOf(entry.Key) == questId) ||
        EarlyMainlineData.WorldStoryEntries.Any(entry =>
            entry.Value.Step == step && MarkerQuestOf(entry.Key) == questId);

    private static int MarkerQuestOf(int eventId)
    {
        if (EarlyMainlineData.DistrictEvents.TryGetValue(eventId, out var marker) ||
            EarlyMainlineData.WorldEvents.TryGetValue(eventId, out marker))
            return marker.Number("quest_id");
        return 0;
    }

    /// <summary>
    /// Closes one map tutorial: the live step first (so the client's own step report is satisfied),
    /// then the quest itself, which is what clears its bubble and 「下一步」 indicators.
    /// </summary>
    private void CloseMapTutorial(
        EarlyMainlineData.MapTutorial step, PlayerProgress.QuestProgress quest,
        List<SyncChannels.Reply> replies)
    {
        if (quest.PendingStep != 0) CompleteQuestStep(step.Quest, quest.PendingStep, replies);
        CompleteQuest(step.Quest, replies);
    }

    /// <summary>
    /// Old saves were given 9016 Completed as a chapter-1 gate filler, so the airship tutorial
    /// chain could never start. Once 201 is complete, reset that seeded copy (none of its panel
    /// pages were ever shown) and start the real 95161 tutorial. A genuinely pending tutorial is
    /// left alone.
    /// </summary>
    private void RepairAirshipTutorial(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(201, out var main) ||
            main.Status != QuestCompleted) return;
        var seen = _progress.SeenTutorials;
        if (_progress.Quests.TryGetValue(9016, out var tutorial))
        {
            if (tutorial.Status == QuestPending)
            {
                if (tutorial.PendingStep > 0)
                    CompleteQuestStep(9016, tutorial.PendingStep, replies);
                ArmAirshipRoomTutorials(replies);
                return;
            }
            if (tutorial.Status == QuestCompleted &&
                (seen.Contains(19) || seen.Contains(20) || seen.Contains(48)))
            {
                ArmAirshipRoomTutorials(replies);
                return;
            }
            _progress.Quests.Remove(9016);
        }
        replies.AddRange(RunTrigger(95161));
        if (_progress.Quests.TryGetValue(9016, out var started) &&
            started.Status == QuestPending && started.PendingStep == 1)
            CompleteQuestStep(9016, 1, replies);
        ArmAirshipRoomTutorials(replies);
    }

    /// <summary>
    /// The three room hints that follow the cabin book. Their start rows are server-only and their
    /// client display gates (90251/90261/90271) read CheckCompletedStep on quests 9025/9026/9027, so
    /// each quest is started and its only step settled here; the client then shows the room text and
    /// its own 95259/95269/95279 click closes the quest. 9025 is the post-252 upgrade guide: CN20
    /// 15:22 starts it before the ship reaches rank 2, so it must not wait for that rank. The later
    /// room hints keep the cabin table's <c>buy_shiprank_cap</c> floors (远征准备室 4, 资材加工室 9).
    /// </summary>
    private void ArmAirshipRoomTutorials(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(9016, out var tutorial) ||
            tutorial.Status != QuestCompleted) return;
        foreach (var (rank, trigger, quest) in AirshipRoomTutorials)
        {
            // 9025 is the guide that explains the upgrade itself, so its gate is the 252 report,
            // not a rank the player could only reach after following that guide.
            if (quest == 9025)
            {
                if (!IsQuestCompleted(252)) continue;
            }
            else if (CurrentShip.Rank < rank)
            {
                continue;
            }
            if (_progress.Quests.TryGetValue(quest, out var existing))
            {
                if (existing.Status == QuestPending && existing.PendingStep == 1)
                    CompleteQuestStep(quest, 1, replies);
                continue;
            }
            if (!Triggers.ContainsKey(trigger)) continue;
            replies.AddRange(RunTrigger((uint)trigger));
            if (_progress.Quests.TryGetValue(quest, out var started) &&
                started.Status == QuestPending && started.PendingStep == 1)
                CompleteQuestStep(quest, 1, replies);
        }
    }

    private static readonly (int Rank, int Trigger, int Quest)[] AirshipRoomTutorials =
    [
        (0, 95251, 9025),
        (4, 95261, 9026),
        (9, 95271, 9027),
    ];

    /// <summary>
    /// 9015 has two guide phases and both client gates are CheckCompletedStep, not
    /// CheckPendingStep: 90151 reads completed step 1 with no live step (city hand, 200002621,
    /// and world_info's 200004421), 90152 reads completed step 2 (200004422). The quest must
    /// therefore be armed -- started and its step settled -- or the bubble and both hands stay
    /// dark while the quest merely exists. 95151 starts it; 95152 completes step 1 and opens
    /// (then settles) step 2. Old saves left on a live step are normalised here; a phase-2 copy
    /// on the Crossbell side, and a phase-1 copy on the Liberl side, move to the half that owns
    /// the current map. 52105 closes it after the landing.
    /// </summary>
    private void RepairLivGuide(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(201, out var main) ||
            main.Status != QuestPending || main.PendingStep != 4) return;
        if (!_progress.Quests.TryGetValue(9015, out var guide) ||
            guide.Status != QuestPending)
        {
            if (guide is not null) _progress.Quests.Remove(9015);
            OpenLivGuide(replies);
            if (_progress.MapId == 100) replies.AddRange(RunTrigger(95152));
            return;
        }
        // A live step never satisfies CheckCompletedStep. Settle it: step 1 is the departure
        // bubble's arming step, step 2 the landing bubble's.
        if (guide.PendingStep > 0) CompleteQuestStep(9015, guide.PendingStep, replies);
        if (_progress.MapId == 100)
        {
            if (guide.CompletedStep < 2) replies.AddRange(RunTrigger(95152));
        }
        else if (guide.CompletedStep >= 2)
        {
            _progress.Quests.Remove(9015);
            OpenLivGuide(replies);
        }
    }

    /// <summary>
    /// 9023 (核心回路装备) opens after 105 and stays armed until the player clicks the orbment equip
    /// action (95239). If the save moves on to chapter 201's Grancel trip, the city map starts
    /// showing Liv's 9015 travel bubble while 9023 is still armed, and the two bubbles stack on the
    /// left side of the screen (also keeping the Back key blocked because 9023 is in ESCNOWORKID).
    /// Once 201 is on step 4 or already complete, close the older core-circuit hint so only the
    /// current main-story guide remains. Idempotent; normal accounts that finish 9023 earlier are
    /// untouched.
    /// </summary>
    private void CloseStaleCoreCircuitGuide(List<SyncChannels.Reply> replies)
    {
        const int coreCircuitGuide = 9023;
        if (!_progress.Quests.TryGetValue(201, out var main)) return;
        var cityGuideWindow = main.Status == QuestCompleted ||
                              main.Status == QuestPending &&
                              (main.PendingStep >= 4 || main.CompletedStep >= 4);
        if (!cityGuideWindow) return;
        if (!_progress.Quests.TryGetValue(coreCircuitGuide, out var guide) ||
            guide.Status != QuestPending) return;
        if (guide.PendingStep != 0) CompleteQuestStep(coreCircuitGuide, guide.PendingStep, replies);
        CompleteQuest(coreCircuitGuide, replies);
    }

    /// <summary>Starts 9015 and settles step 1, the state 90151 reads (completed, not pending).</summary>
    private void OpenLivGuide(List<SyncChannels.Reply> replies)
    {
        replies.AddRange(RunTrigger(95151));
        if (_progress.Quests.TryGetValue(9015, out var started) &&
            started.Status == QuestPending && started.PendingStep == 1)
            CompleteQuestStep(9015, 1, replies);
    }

    /// <summary>
    /// Re-announces the live 9015 phase as a quest-complete-step frame. TriggerTogglable only
    /// rechecks on PlayerTrigger condition-change events; a quest that arrives through a sync (or
    /// a state repair done before the client built the map panel) would otherwise carry the right
    /// completed step but never light _Dialog90151/_Dialog90152. CompleteStep is the frame that
    /// matches those CheckCompletedStep gates and dispatches the condition change; StartStep would
    /// reopen the step and turn the gates back off. Idempotent: the same completed step is set
    /// again.
    /// </summary>
    private string _livGuideRefreshKey = "";

    internal IReadOnlyList<SyncChannels.Reply> LivGuideRefresh(bool force = false)
    {
        lock (_progress)
        {
            if (!_progress.Quests.TryGetValue(201, out var main) ||
                main.Status != QuestPending || main.PendingStep != 4) return [];
            var replies = new List<SyncChannels.Reply>();
            RepairLivGuide(replies);
            if (!_progress.Quests.TryGetValue(9015, out var guide) ||
                guide.Status != QuestPending) return replies;
            var step = guide.CompletedStep;
            if (step <= 0) return replies;
            var key = $"{step}:{_progress.CityId}:{_progress.MapId}";
            if (!force && _livGuideRefreshKey == key) return replies;
            _livGuideRefreshKey = key;
            // A client that logged in before the state was repaired has no 9015 quest at all, and
            // HandleCompleteStepCmd drops the frame while HasQuest is false. Start first (it is
            // idempotent: an existing copy is reset to pending step 1), then announce the
            // completed phase. Both frames dispatch the condition change 90151/90152 read.
            replies.Add(QuestReply(QuestStart, 9015));
            replies.Add(QuestReply(QuestCompleteStep, 9015, step));
            return replies;
        }
    }

    /// <summary>
    /// One step frame for every story quest whose live position the client cannot infer from a
    /// restore: used by the test-only /debug/questsync endpoint so a snapshot applied while online
    /// moves the journal/markers without a relogin. Only mainline 201 needs it today; the tutorial
    /// guides are carried by <see cref="LivGuideRefresh"/>.
    /// </summary>
    internal void AppendLiveStepPushes(List<SyncChannels.Reply> replies)
    {
        lock (_progress)
        {
            if (!_progress.Quests.TryGetValue(201, out var main) || main.Status != QuestPending)
                return;
            if (main.PendingStep > 0)
                replies.Add(QuestReply(QuestStartStep, 201, main.PendingStep));
            else if (main.CompletedStep > 0)
                replies.Add(QuestReply(QuestCompleteStep, 201, main.CompletedStep));
        }
    }

    /// <summary>Closes the 9015 departure bubble when the party actually lands in Grancel.</summary>
    internal void CloseLivGuide(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(9015, out var quest) ||
            quest.Status != QuestPending) return;
        if (EarlyMainlineData.MapTutorials.FirstOrDefault(step => step.Quest == 9015) is { } liv)
            CloseMapTutorial(liv, quest, replies);
    }

    /// <summary>
    /// Saves recorded before the cut exam beats were removed can stand on step 2/3 (the discarded
    /// tutorial boards 60099/60100) or step 5 (the discarded treasure-chest AVG 29010). The video
    /// plays one board and then 10124/10125, so those saves are moved to step 4/6 instead of being
    /// left in front of a marker whose scene is no longer linked. Idempotent: a save already on a
    /// real beat is untouched.
    /// </summary>
    private void RepairCutExamSteps(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(102, out var quest) || quest.Status != QuestPending) return;
        var pending = quest.PendingStep;
        if (pending is 2 or 3 || pending == 0 && quest.CompletedStep is 1 or 2 or 3)
        {
            if (pending > 0) CompleteQuestStep(102, pending, replies);
            StartQuestStep(102, 4, replies);
        }
        else if (pending == 5 || pending == 0 && quest.CompletedStep == 4)
        {
            if (pending > 0) CompleteQuestStep(102, 5, replies);
            StartQuestStep(102, 6, replies);
        }
    }

    /// <summary>
    /// Saves recorded while 9072 was the second first-city step still hold it pending, and 9073 now
    /// hangs off 9001, so nothing would ever close it. The client keeps 9072 in
    /// CTutorialTriggerQuestHnd's skip watcher (9072 is in TutorialSkipQuestIds' NEEDSKIPQID), and
    /// 90721 keeps the Explore whitelist live -- which is what left 略过教学 on screen and the
    /// main-quest button unclickable. The player already made the Explore click that opened it, so
    /// it is closed here.
    ///
    /// 9072 is now the step after the 编成 guide (9010), so a legitimate pending copy always has 9010
    /// completed; the repair only touches the premature copies. A save that landed in the old chain
    /// alongside a pending 9010 is repaired by <see cref="RepairOutOfOrderFormationTutorial"/> first,
    /// and the copy it leaves behind is still closable by its own 95729 Explore click. Idempotent.
    /// </summary>
    private void RepairBypassedExploreTutorial(List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(9072, out var quest) || quest.Status != QuestPending) return;
        if (!IsQuestCompleted(9001)) return;
        if (IsQuestCompleted(FormationGuideQuest)) return;
        if (quest.PendingStep != 0) CompleteQuestStep(9072, quest.PendingStep, replies);
        CompleteQuest(9072, replies);
    }

    /// <summary>
    /// Some map tutorials are completed by a UI panel that has no server request of its own. The
    /// journal is the one with a signal: PanelJournal sends PlayerReferee cmd 272 when it opens, and
    /// the config names `complete_on: journal` for the step whose tag_item row that panel carries.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> CompleteJournalTutorial()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            foreach (var step in EarlyMainlineData.MapTutorials)
            {
                if (!step.Enabled || step.CompleteOn != "journal") continue;
                if (!_progress.Quests.TryGetValue(step.Quest, out var quest) ||
                    quest.Status != QuestPending) continue;
                replies.AddRange(RunTrigger((uint)step.Complete));
            }
            // Closing the manual (9018) opens the formation tutorial (9010); walk the chain.
            replies.AddRange(StartMapTutorial());
            // The manual's tutorial is closed by the 一键领取 click (see
            // CompleteManualTutorialAfterClaim). When there is nothing left to claim the button is not
            // drawn at all, so opening the journal is the only gesture left -- close it here instead of
            // leaving the guide pointing at a button that does not exist.
            if (_progress.Quests.TryGetValue(ManualGuideQuest, out var manual) &&
                manual.Status == QuestPending && UnclaimedAchievementRewards().Length == 0)
            {
                CompleteQuest(ManualGuideQuest, replies);
                replies.AddRange(StartMapTutorial());
            }
            return replies;
        }
    }

    /// <summary>
    /// Closes the hint whose own goal is a draw (`complete_on: gacha`, currently the 支援/招募 hint
    /// 9004). No prefab in the shipped bundles reports 95049 from the recruit flow -- the row is wired
    /// only to panel_battle's target-cancel button -- so the official server must settle the hint on
    /// the roll it answered. The client cannot be left to send it either: while 9004 is pending its
    /// 90041 gate holds GlobalTutorialCtrl.Clickable on the draw buttons.
    ///
    /// The guide chained on the hint (9010) is deliberately *not* started here. While 9010 is pending
    /// its 90101 check is the only entry in GlobalTutorialCtrl.Clickable, and the result screen opens
    /// panel_charinfo for the new role: that prefab carries no TriggerTutorialCheck at all (only
    /// TriggerTogglable hands), so its 确认 (`_CharPortrait/Button_Exit`) would be swallowed and the
    /// page would have no way out -- PanelCharInfo.InitCommExitBtn also skips pushing the BACK event
    /// while panel_gacha still stands on its Gacha step. Starting 9010 only on the draw buttons being
    /// whitelisted is therefore not enough; it starts when the result screen itself closes
    /// (<see cref="StartGuideAfterGachaPanel"/>), and the 编成 panel report or the next login pass
    /// cover a save whose result screen was closed without that signal. Idempotent: a save that
    /// already opened 9010 only gets the hint closed.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> CompleteGachaTutorial()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            foreach (var step in EarlyMainlineData.MapTutorials)
            {
                if (!step.Enabled || step.CompleteOn != "gacha") continue;
                if (!_progress.Quests.TryGetValue(step.Quest, out var quest) ||
                    quest.Status != QuestPending) continue;
                CloseMapTutorial(step, quest, replies);
            }
            return replies;
        }
    }

    /// <summary>
    /// Opens the recruit result guide on the roll that produced a new role. 9005 keeps the gacha
    /// 返回 hand (90051) live for the result screen and the book page; 90051 is in no
    /// TriggerTutorialCheck list, so the 确认 stays clickable. The 确认 hand the official video
    /// shows is not in this package (缺数据), so no second carrier is opened.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartRecruitGuide()
    {
        var replies = new List<SyncChannels.Reply>();
        var beat = EarlyMainlineData.RecruitGuideBeat;
        if (beat is null || !beat.Enabled) return replies;
        replies.AddRange(StartOneRecruitQuest(beat.BackQuest, beat.BackStart, beat.BackStep));
        return replies;
    }

    /// <summary>
    /// The equipment lesson after the Mira recruit. It is not started with the recruit result: the
    /// gacha hall still owns the screen, and the result page's 返回 hand is 9005. This runs when the
    /// hall closes (or on the next login), and its 90511/90512/90513 hands guide 装备 tab ->
    /// 武器选择 -> 装备; 9014's proficiency lesson follows its completion.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> StartEquipmentTutorial()
    {
        if (!IsQuestCompleted(RecruitGuideQuest) ||
            _progress.Quests.ContainsKey(EquipmentTutorialQuest) ||
            _progress.Quests.TryGetValue(RecruitResultQuest, out var result) &&
            result.Status == QuestPending)
            return [];
        return RunTrigger(EquipmentTutorialStart);
    }

    private IReadOnlyList<SyncChannels.Reply> StartOneRecruitQuest(int questId, int start, int step)
    {
        var replies = new List<SyncChannels.Reply>();
        if (_progress.Quests.ContainsKey(questId)) return replies;
        replies.AddRange(RunTrigger((uint)start));
        if (step > 0 && _progress.Quests.TryGetValue(questId, out var quest) &&
            quest.Status == QuestPending && quest.PendingStep == step)
            CompleteQuestStep(questId, step, replies);
        return replies;
    }

    /// <summary>
    /// Ends the recruit result guide once the recruit hall closes (PanelGacha.OnPanelDisable sends
    /// PlayerLoginBonus Sync cmd 1). A save that still carries it on login is stale -- the gacha
    /// panel is not restored across a session -- so <see cref="OpenStoryFrontier"/> closes it there
    /// as well.
    /// </summary>
    private void CloseRecruitGuide(List<SyncChannels.Reply> replies)
    {
        var beat = EarlyMainlineData.RecruitGuideBeat;
        if (beat is null || !beat.Enabled) return;
        CloseRecruitQuest(beat.BackQuest, replies);
    }

    private void CloseRecruitQuest(int questId, List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(questId, out var quest) ||
            quest.Status != QuestPending) return;
        if (quest.PendingStep != 0) CompleteQuestStep(questId, quest.PendingStep, replies);
        CompleteQuest(questId, replies);
    }

    /// <summary>
    /// 游击士战斗训练's own page: 战斗 - 属性相克 (tutorial 56). It is a type-2 row with no panel name,
    /// so the client can never queue it by itself -- the panel's first sync pushes it, and the account
    /// sees it once. The video opens the prep screen on this 1/1 page (CN03), which is also the first
    /// thing the 有效属性 stage teaches.
    /// </summary>
    private const uint TrainingPanelTutorial = 56;

    /// <summary>The training-list hand's tutorial quest (95681/95689).</summary>
    private const int TrainingGuideQuest = 9068;

    /// <summary>
    /// The 大乱斗 preview book (tutorial 103, pages 4125/4126: 「即將開放 - 大亂鬥」/「完成主線任務-
    /// 調查詐騙案件（1）將開放大亂鬥功能」). It is a type-2 page with no panel name, so the server
    /// has to hand it over; the official recording shows it over the training panel right after
    /// the 连续接战 entry is opened (CN04 7:58).
    /// </summary>
    private const uint RumblePreviewTutorial = 103;

    /// <summary>
    /// The orbment guide opened by the fifth prologue clear (CN04 5:25-6:42). 9012 is the entry and
    /// quartz-equip chain: while it is pending the city draws Michel's 200001810 bubble and the
    /// 所持物/导力器 hands, and the panel's four steps are 95122/95123/95124/95129. 9019 is the
    /// arts-list tip (90199, 200003899) and completes when the list closes (95199). 9076 teaches the
    /// character switch and 9020 the quartz upgrade; both start once the lesson before them closes.
    /// </summary>
    private const int OrbmentGuideQuest = 9012;
    private const int ArtsGuideQuest = 9019;
    private const int CharacterSwitchGuideQuest = 9076;
    private const int QuartzUpgradeGuideQuest = 9020;
    /// <summary>758 公都警察的联合训练：金战以 175833 进第 3 步，第 4 步靠任务面板报告。</summary>
    private const int PoliceTrainingQuest = 758;
    private const int OrbmentGuideStart = 95121;
    private const int ArtsGuideStart = 95191;
    private const int CharacterSwitchGuideStart = 95761;
    private const int QuartzUpgradeGuideStart = 95201;

    /// <summary>The 说明书 the orbment panel reports when it opens (panel_orbment, page 1/2).</summary>
    private const uint OrbmentPanelTutorial = 22;
    private const int OrbmentPanelTutorialFollowUp = 23;

    /// <summary>
    /// The new-account starter packs. Giftbox 2095121 holds the seven basic quartz (防御1/HP1/
    /// STR1/回避1/妨害1/命中1/精神1) plus 75 of each sepith; giftbox 2095511 holds 佐格伦/黑刃 and
    /// 黑色外衣/皮革夹克, the two weapons and two armors the 7:11 weapon selection offers. No
    /// prologue enemy drops them, and neither server-only row was ever fired.
    /// </summary>
    private const int StarterQuartzGift = 2095121;
    private const int StarterEquipmentGift = 2095511;

    /// <summary>
    /// The 9020 upgrade lesson's material grant: giftbox 1009020 = 耀晶片粉末I x3 (item 501).
    /// UIQuartzUpgrade's cost row 172xxx consumes exactly that item, so without this row the
    /// lesson opens on 0/1 and cannot finish. The client's own tip (text 4730) names the other
    /// routes -- selling normal quartz or the town exchange -- but neither is a tutorial grant.
    /// </summary>
    private const int QuartzUpgradeMatGift = 1009020;

    /// <summary>
    /// The lessons after the orbment upgrade: 9017 is the Mira recruit (95171 start, 95172 book
    /// click, 95179 draw) and 9014 the weapon-workshop proficiency lesson (95141 start + copper,
    /// 95142 tab, 95149 train). Both use the same "arm step 1, settle the started step" contract.
    /// </summary>
    private const int RecruitGuideQuest = 9017;
    private const int RecruitGuideStart = 95171;
    private const int RecruitResultQuest = 9005;
    private const int EquipmentTutorialQuest = 9051;
    private const int EquipmentTutorialStart = 95511;
    private const int EquipmentGuideQuest = 9014;
    private const int EquipmentGuideStart = 95141;
    private const int EquipmentGuideMatGift = 1009014;

    /// <summary>
    /// The event guide after the proficiency lesson. 9080 draws the 活动事件 hand and the
    /// 200005526 bubble ("活动-连续接战已开放"); the same quest lights the 连续接战 entry inside the
    /// event grid, and that button's own TriggerAction (95809) closes it. Its gates are
    /// CheckCompletedStep (90801), so step 1 is armed at start like the other guided lessons.
    /// </summary>
    private const int ContinuousBattleGuideQuest = 9080;
    private const int ContinuousBattleGuideStart = 95801;

    /// <summary>Marks the one-time replay of a proficiency lesson an older chain closed out of order.</summary>
    private const int EquipmentGuideReplayMarker = 951410;

    /// <summary>
    /// 导力商店《原点》's NPC sends trigger 721, whose only action is opening panel_orbment. The
    /// panel's store menu carries the 回路合成 lesson 9048 (gate 90481, completion 95489), so the
    /// server starts it on the same approved row and arms step 1; otherwise the panel opens with
    /// no welcome/hand.
    /// </summary>
    private const int OrbmentShopTrigger = 721;
    /// <summary>One-time legacy-city migration marker; afterwards the saved pair is authoritative.</summary>
    private const int CityMigrationDone = 1050002;
    private const int ShopTutorialQuest = 9048;
    private const int ShopTutorialStart = 95481;

    /// <summary>
    /// The training fight's book: 战斗 - 行动顺序 and its three 行动顺序奖励 pages (tutorial 39-42,
    /// CN02 11:16-11:21). Also type-2 rows, so they ride 528 from the first turn of the account's
    /// first training battle; <see cref="PlayerProgress.SeenTutorials"/> keeps them to one showing.
    /// </summary>
    private static readonly uint[] TrainingTutorialPages = [39, 40, 41, 42];

    /// <summary>
    /// Settles the training-list guide's first step when the panel syncs. 9068 is started with the
    /// challenge chain but deliberately left unarmed: its menubtn bubble (_Dialog90681, "接着要教您使用
    /// 自动战斗") is gated on completed_step 1, and arming it at start would hang that bubble over the
    /// city. The panel's own sync is the first moment the hand may show.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> ArmTrainingGuide()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            if (_progress.Quests.TryGetValue(TrainingGuideQuest, out var quest) &&
                quest.Status == QuestPending && quest.PendingStep == 1)
                CompleteQuestStep(TrainingGuideQuest, 1, replies);
            return replies;
        }
    }

    /// <summary>
    /// 战斗 - 属性相克 (tutorial 56), the 战斗（1） beat's book page. A type-2 row, so the client can
    /// never queue it: the server pushes it once.
    ///
    /// It waits for 9069, the hand that only exists after 有效属性's AVG. The video opens the book on
    /// 战斗（1）'s info page, not on the list: without the gate the page would ride the login sync
    /// (SyncUtil sends the same 1 the panel does) and be spent over the city, which is what the
    /// account saw before. With it, the page lands on the panel the player opens after the AVG.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> QuickBattleTutorialPush()
    {
        lock (_progress)
        {
            if (!_progress.SeenTutorials.Add((int)TrainingPanelTutorial)) return [];
            return [new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [TrainingPanelTutorial])];
        }
    }

    /// <summary>
    /// The 大乱斗 teaser, once, on the frame 9080 closes. The 连续接战 button opens panel_quickbattle
    /// from the same click, so the page lands over the page the player just entered -- exactly the
    /// 书页 1/1 the official recording shows.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> PushRumblePreviewTutorial()
    {
        if (!_progress.SeenTutorials.Add((int)RumblePreviewTutorial)) return [];
        return [new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [RumblePreviewTutorial])];
    }

    /// <summary>
    /// Closes every configured step whose own goal the server can see: `complete_on: quickbattle` is
    /// the training panel opening, `complete_on: training` is the press that starts a training fight
    /// (the AVG stage included), `complete_on: battle` is the press that starts an actual fight only.
    /// The closure runs the step's own completion row, so whatever the export chains behind it opens
    /// in the same batch.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> CompleteTutorialsOn(string reason)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            foreach (var step in EarlyMainlineData.MapTutorials)
            {
                if (!step.Enabled || step.CompleteOn != reason) continue;
                if (!_progress.Quests.TryGetValue(step.Quest, out var quest) ||
                    quest.Status != QuestPending) continue;
                // Shop tutorials are state-only: opening the requested panel is the completion
                // gesture, so settle the live step and close the quest rather than requiring the
                // client to send the non-triggerable completion row.
                if (reason == "shop") CloseMapTutorial(step, quest, replies);
                else replies.AddRange(RunTrigger((uint)step.Complete));
            }
            return replies;
        }
    }

    /// <summary>One 528 per page of the training fight's book, the first time a training fight starts.</summary>
    public IReadOnlyList<SyncChannels.Reply> TrainingTutorialPush()
    {
        lock (_progress)
        {
            if (!_progress.SeenTutorials.Add((int)TrainingTutorialPages[0])) return [];
            foreach (var page in TrainingTutorialPages.Skip(1)) _progress.SeenTutorials.Add((int)page);
            return [.. TrainingTutorialPages.Select(page =>
                new SyncChannels.Reply(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [page]))];
        }
    }

    /// <summary>
    /// The panel-open report PlayerGeneral 272 carries (`PlayerGeneral.OnTutorialByPanelName`). The
    /// client queues the page it reports and then tells the server; the book's own page count is that
    /// queue, so a 说明书 with more than one page only reaches 1/3..3/3 if the server pushes the rest
    /// here -- the panel-name hook can only ever find the entry row (the one with `type` 1 and the
    /// panel in `arg3`). The chain comes from story-mainline.json's `panel_tutorials`, which
    /// work/export_early_mainline.py reads off the tutorial table.
    ///
    /// Every panel report is also a safe place for the formation guide (9010) to start once the
    /// 支援 hint is settled: its hand, its 角色 pointer and the grid the drag accepts are all gated
    /// on 90101, and every clickable target on that page carries its own TriggerTutorialCheck. It
    /// also repairs a save whose result screen closed without
    /// <see cref="StartGuideAfterGachaPanel"/> running. Empty for a page no book is configured for.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> ReportPanelTutorial(uint tutorialId)
    {
        lock (_progress)
        {
            // 0 is not a page: a malformed/empty report must not enter the read set.
            if (tutorialId == 0) return [];
            var book = EarlyMainlineData.PanelTutorialFor(tutorialId);
            var replies = new List<SyncChannels.Reply>();
            // The client already queued the page it reported. Pushing that one back would make the
            // book one page longer than the table says, so only the follow-ups go out.
            var firstVisit = _progress.SeenTutorials.Add((int)tutorialId);
            if (book is not null)
            {
                if (firstVisit)
                {
                    foreach (var page in book.Pages.Skip(1))
                    {
                        _progress.SeenTutorials.Add(page);
                        replies.Add(new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [(uint)page]));
                    }
                }
                StartOpenMapTutorials(replies);
            }
            // The client's `Tutorial` dictionary is written by the general sync and by nothing else:
            // the 272 it sends does not mark the page read on its side. A single-page panel tutorial
            // has no book to configure (角色训练 24, 鉴定 49, ...), but it still has to be recorded --
            // otherwise OnTutorialByPanelName queues it again on the next panel open, after every
            // relogin, and again for every character the 角色训练 page switches to (bug21).
            if (firstVisit)
                replies.Add(new(RpcChannels.S2C_PlayerGeneral, GeneralSyncReply, Json: [GeneralSyncData()]));
            return replies;
        }
    }

    /// <summary>
    /// The recruit result screen's close is the first moment the formation guide (9010) may go
    /// live. The client's only signal for it is PanelGacha.OnPanelDisable, which sends
    /// PlayerLoginBonus Sync (cmd 1) -- by then panel_charinfo, the page the result screen opens for
    /// the new role, has already been dismissed (its 确认 is UIGachaNewRole.PlayEnd), and the map's
    /// 角色 button (`Toggle_Party`) carries 90101, so the guide can open without stranding a click.
    /// See <see cref="CompleteGachaTutorial"/> for why the roll itself must not open it.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> StartGuideAfterGachaPanel()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            StartOpenMapTutorials(replies);
            // 9005 is closed by the pass above; the hall is gone, so the equipment lesson can take
            // the city screen (90511 hands 所持物 -> 装备).
            replies.AddRange(StartEquipmentTutorial());
            return replies;
        }
    }

    /// <summary>
    /// Starts the rows a gacha hint hands off to -- each step chained directly on a hint that just
    /// closed. Runs when the result screen closes and from the 编成 panel report; the roll itself only
    /// settles the hint, because a live 9010 would lock panel_charinfo (see
    /// <see cref="CompleteGachaTutorial"/>). Nothing else is touched: a panel report is not a login,
    /// and a row that merely happens to be open (9018 after 102 closes, say) belongs to
    /// StartMapTutorial's own pass; running it here would start it off a panel the player only
    /// opened. StartMapTutorial's exam repairs are left out for the same reason -- the 编成 panel
    /// opens from the battle-prep page too, so the report can arrive while the exam stands on one of
    /// its cut steps.
    /// </summary>
    private void StartOpenMapTutorials(List<SyncChannels.Reply> replies)
    {
        // The recruit hall is gone by every caller of this pass (panel close sync, 编成 report), so
        // its result guide (9013) ends here before the formation guide (9010) takes the screen.
        CloseRecruitGuide(replies);
        var deferrers = EarlyMainlineData.MapTutorials
            .Where(step => step.Enabled && step.CompleteOn == "gacha")
            .Select(step => step.Quest)
            .ToHashSet();
        foreach (var step in EarlyMainlineData.MapTutorials)
        {
            if (!step.Enabled || step.WhenQuest != 0 || !deferrers.Contains(step.After)) continue;
            if (_progress.Quests.ContainsKey(step.Quest) || !MapTutorialOpens(step)) continue;
            replies.AddRange(RunTrigger((uint)step.Start));
            if (!_progress.Quests.TryGetValue(step.Quest, out var quest) ||
                quest.Status != QuestPending) continue;
            ArmMapTutorialStep(step, quest, replies);
        }
    }

    /// <summary>The step the client's completion trigger is gated on, settled as the tutorial starts.</summary>
    private void ArmMapTutorialStep(
        EarlyMainlineData.MapTutorial step, PlayerProgress.QuestProgress quest,
        List<SyncChannels.Reply> replies)
    {
        if (step.ArmStep > 0 && quest.PendingStep == step.ArmStep)
            CompleteQuestStep(step.Quest, step.ArmStep, replies);
    }

    /// <summary>
    /// The two gestures the quest panel makes on its own: 接受 (257) and 回報 (258). Both are answered
    /// from the export -- the accept runs the row that opens the quest, the report closes whatever the
    /// account has already settled -- so no story node needs a quest id in C# to be entered.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleEarlyQuestRequest(uint cmd, int id)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            // A crossover is retired before the 接受/回報 is judged, so a 06:01 report closes the
            // new day's copy rather than yesterday's.
            replies.AddRange(DailyResetPushes());
            if (cmd == 257 && TryAcceptQuest(id, replies))
            {
                // Some journal quests open with a scene, not a marker tap: quest 107's 接受 is
                // followed immediately by AVG 10127 (CN13 12:42-14:27). The export names the
                // guide's step-1 marker and its beat, so the accept pushes the same row a tap on
                // that marker would have pushed.
                PlayQuestStartStory(id, replies);
                SealWorldMapSync(replies);
                return replies;
            }
            // A daily can be pending on the server while the panel still holds the previous
            // Startable copy (the map marker accepted it in the same scene). Re-answer the panel
            // with its live start/step state instead of the generic error: the old message left
            // the accept click looking dead and never repainted the list.
            if (cmd == 257 && EarlyMainlineData.IsDailyQuest(id) &&
                _progress.Quests.TryGetValue(id, out var liveDaily) &&
                liveDaily.Status == QuestPending)
            {
                replies.Add(QuestReply(QuestStart, id));
                if (liveDaily.PendingStep > 0)
                    replies.Add(QuestReply(QuestStartStep, id, liveDaily.PendingStep));
                return replies;
            }
            if (cmd == 258 && _progress.Quests.TryGetValue(id, out var taken) &&
                taken.Status == QuestPending && LastStepIsSettled(id, taken) && StoryAuthorized(id))
            {
                // The last step has no check trigger, so the panel's report is the only signal that
                // it finished. A quest at any earlier step, or a training stage without its win, is
                // refused rather than closed.
                CompleteQuest(id, replies);
                // 102's report is the exam-end beat that opens the manual (9018); the guide chain
                // then walks 9010 after it. The trigger-action path already does the same walk.
                replies.AddRange(StartMapTutorial());
                SealWorldMapSync(replies);
                return replies;
            }
            return [new(RpcChannels.S2C_PlayerQuest, 65535, IntArgs: [cmd == 257 ? 16u : 17u])];
        }
    }

    /// <summary>
    /// Handing a quest out, whichever gesture asked for it. Returns false without touching `replies`
    /// when the account cannot take it or the export cannot name the row that opens it.
    /// </summary>
    private bool TryAcceptQuest(int id, List<SyncChannels.Reply> replies)
    {
        // A Startable row only says the panel can draw 接受; it is not the quest in hand.
        if (_progress.Quests.TryGetValue(id, out var held) && held.Status != QuestStartable) return false;
        // The level is the one gate the client judges for itself and the server would otherwise skip:
        // a quest the account holds no record for is refused by QuestUtil.GetStatus on its qualify
        // row, and holding one makes the client take the record's word instead. Repeat it here so
        // neither an offer nor a direct request opens a quest below its window.
        if (!QuestLevelHolds(id)) return false;
        var accept = QuestAcceptRow(id);
        // Two different gestures, two different gates. The journal's 接受 is drawn only when the
        // quest's own browse and qualify rows pass, so the server repeats both. A quest with no
        // accept row at all is taken from the marker standing there instead, and the marker's own
        // visibility is the client's step window (SubSceneDistrict.CheckDistrictQuest) -- for those
        // the browse row alone is the door, because the qualify row there is only the panel's display
        // rule and its level half is answered above.
        //
        // Two kinds of quest are the exception, and both answer the whole gate: a chain quest, which
        // the package hands out from the journal or the step-0 marker even though it has no accept
        // row (806 waits for the side quest 858, which neither its predecessor nor its marker proves),
        // and a daily, whose browse row is only the journal's "you can see it" half.
        if (accept is null)
        {
            if (EarlyMainlineData.ChainEntryFor(id) is not null || EarlyMainlineData.IsDailyQuest(id)
                    ? !QuestGateHolds(id)
                    : !QuestBrowseHolds(id))
                return false;
        }
        else if (!QuestGateHolds(id)) return false;
        if (accept is not null)
        {
            // A row that also opens a fight is entered through the battle handoff; letting the panel
            // run it would answer one request with two different battles.
            var trigger = (uint)accept.Value.Number("id");
            if (accept.Value.Flag("a_battle_enable") || !CanRunTrigger(trigger)) return false;
            replies.AddRange(RunTrigger(trigger));
            if (EarlyMainlineData.AcceptSettlesFirstStep.Contains(id))
                CompleteQuestStep(id, 1, replies);
            PushChapterBanner(id, replies);
            AnnounceLiveStep(id, replies);
            return true;
        }
        // 103 is the node the export cannot name: no row opens it, so the most the server can check is
        // the quest's own gate. Training quests are never handed out here -- those are entered by
        // paying their AP in the stage list.
        if (Quests[id].Number("type") == TrainingQuestType) return false;
        StartQuest(id, replies);
        // The journal draws 0/N for an accepted quest until step 1 settles; these two quests' first
        // step is the accept itself, so the same batch answers 530 step 1 (455 -> 1/8, 403 -> 1/7).
        if (EarlyMainlineData.AcceptSettlesFirstStep.Contains(id))
            CompleteQuestStep(id, 1, replies);
        // Entering chapter 1 is what makes its out-of-slice accept gates relevant; seed them in
        // the same batch so a side quest accepted later in this session sees the client's state.
        SeedGateFillers();
        PushChapterBanner(id, replies);
        AnnounceLiveStep(id, replies);
        return true;
    }

    /// <summary>
    /// The journal draws its step lines and the 进度 count off the step frames it received, so an
    /// accept has to announce step 1 even though StartQuest already sets PendingStep itself.
    /// Quest 303's card otherwise stays at 0/3 with its 选择地点 hint pointing at 蔡斯.
    /// </summary>
    private void AnnounceLiveStep(int id, List<SyncChannels.Reply> replies)
    {
        if (_progress.Quests.TryGetValue(id, out var quest) && quest.Status == QuestPending &&
            quest.PendingStep > 0)
            replies.Add(QuestReply(QuestStartStep, id, quest.PendingStep));
    }

    /// <summary>
    /// The chapter-start RewardNotifier is a non-client-triggerable carousel row: the client has no
    /// request path for it, so the accept has to push it. Pushing it before PlayQuestStartStory also
    /// keeps the orange banner ahead of AVG 10021, the order the CN17/CN19 footage shows.
    /// </summary>
    private void PushChapterBanner(int questId, List<SyncChannels.Reply> replies)
    {
        if (EarlyMainlineData.ChapterBannerFor(questId) is not { } banner) return;
        replies.AddRange(RunTrigger((uint)banner.Start));
    }

    /// <summary>
    /// A journal accept can be the door to a scene as well as a quest. Quest 107's first step is
    /// Michel handing out the patrol (AVG 10127); the video plays it straight off 接受, with no
    /// marker tap in between (CN13 12:42-14:27). The exported entry names the guide's step-1 marker
    /// and the row a tap there would push, and that row's own ctype3 gate settles step 1 before the
    /// scene, so the AVG's finish row (110727) passes when the client sends it back.
    /// </summary>
    private void PlayQuestStartStory(int id, List<SyncChannels.Reply> replies)
    {
        if (EarlyMainlineData.QuestStartStoryFor(id) is not { } story) return;
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending) return;
        var step = quest.PendingStep > 0 ? quest.PendingStep : quest.CompletedStep;
        if (step != 1 || !CanRunTrigger((uint)story.Trigger)) return;
        replies.Add(TriggerPush((uint)story.Trigger));
        replies.AddRange(RunTrigger((uint)story.Trigger));
        ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), replies);
    }

    /// <summary>
    /// The district NPC click (exploration 32). PanelShowNpcInfo sends only the row id it picked and
    /// the client's whole reaction to the answer is releasing its own click lock, so the story half of
    /// the gesture has to be decided here: a marker whose quest the account has not taken yet is the
    /// same accept the journal's 接受 button asks for, and the tap that takes the quest is also the
    /// tap that travels. The marker names the place it stands at, avg_replay names the same place on
    /// the chapter beat that plays there, and the export pairs the two (DISTRICT_STORY); that row is
    /// pushed after the accept so the client starts the scene it just asked to go to.
    ///
    /// The step windows are the client's own visibility rule (SubSceneDistrict.CheckDistrictQuest),
    /// repeated so a click on a marker the account has outgrown is answered rather than hung. An
    /// in-window click settles for the ack: the beats from there on are entered inside the scene, and
    /// the client asks for them itself.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleDistrictEvent(int eventId)
    {
        lock (_progress)
        {
            var effect = new List<SyncChannels.Reply>();
            // A daily commission stands on the same marker table as a story NPC. A daily marker is
            // judged only by the daily handler: falling through to the story half would answer
            // success for a hand-in the item/currency gate just refused.
            var ok = IsDailyMarker(0, eventId)
                ? HandleDailyMarker(0, eventId, effect)
                : DistrictEventHolds(eventId, effect);
            SealWorldMapSync(effect);
            return [new(RpcChannels.S2C_PlayerExploration, DistrictEventCheckReply,
                IntArgs: [ok ? 1u : 0u], EchoId: true), .. effect];
        }
    }

    private bool DistrictEventHolds(int eventId, List<SyncChannels.Reply> effect)
    {
        if (!DistrictEvents.TryGetValue(eventId, out var marker) ||
            !Quests.TryGetValue(marker.Number("quest_id"), out _)) return false;
        var quest = marker.Number("quest_id");
        var (enabled, closed) = (marker.Number("step_npc_enabled"), marker.Number("step_npc_closed"));
        // An offered quest is in the dictionary but not in hand, so its step-0 marker answers with
        // the accept rather than falling through to the step window the account has not reached.
        if (!_progress.Quests.TryGetValue(quest, out var taken) || taken.Status == QuestStartable)
        {
            if (enabled != 0 || closed == 0 || !TryAcceptQuest(quest, effect)) return false;
            // The accept is only half the tap: the marker also names where it stands, and the
            // chapter beat at that place is the scene the player asked to travel to. A quest whose
            // first beat is a scene (107, 201) plays it straight off the accept, exactly as the
            // journal's 接受 does.
            PlayQuestStartStory(quest, effect);
            EnterStory(eventId, 0, effect);
            return true;
        }
        if (taken.Status == QuestCompleted)
        {
            if (enabled != 0 || closed != 0) return false;
            // The marker survives the quest (the 导力商店《原点》 row is 0/0), so its tap is a
            // permanent action rather than a story beat: push the row that opens its panel.
            TryMarkerAction(eventId, effect);
            return true;
        }
        var step = taken.PendingStep > 0 ? taken.PendingStep : taken.CompletedStep;
        if (enabled == 0 || step < enabled || (closed != 0 && step >= closed)) return false;
        // A marker can dispatch another quest's scene instead of playing its own. 空港's token row
        // 6001 (前往空港) is visible through the hold quest 26001; the scene it opens belongs to the
        // quest currently standing at the airport (105 step 5, 154 step 1/3, ...). The token itself
        // stays permanent by design, so an idle airport simply has nothing to play.
        if (TryMarkerAction(eventId, effect)) return true;
        if (DistrictStoryFor(eventId, step) is null && TryLocationStory(eventId, effect)) return true;
        // The scene the marker opens is the one the client would have entered by walking there, and
        // nothing else will ask for it: the tap is the only signal the server gets.
        EnterStory(eventId, step, effect);
        return true;
    }

    /// <summary>
    /// The world-map city tap (exploration 128). A story marker stands on the city while its quest
    /// is on the marker's step window; the beat behind it is declared as `world_story`, the same
    /// contract the district NPC uses. An action-time-2 row also enters the city on the client
    /// itself, so the server only has to persist where the player landed.
    /// </summary>
    private bool WorldEventHolds(int eventId, List<SyncChannels.Reply> effect)
    {
        if (!EarlyMainlineData.WorldEvents.TryGetValue(eventId, out var marker)) return false;
        var questId = marker.Number("quest_id");
        if (!Quests.TryGetValue(questId, out _) || EarlyMainlineData.IsDailyQuest(questId)) return false;
        // An offered quest stands on the world map through its step-0 row; tapping it takes the
        // quest, and the beat behind it is judged on the copy the accept just put in hand.
        if (_progress.Quests.TryGetValue(questId, out var offered) && offered.Status == QuestStartable &&
            !TryAcceptQuest(questId, effect)) return false;
        if (!_progress.Quests.TryGetValue(questId, out var quest) || quest.Status != QuestPending)
            return false;
        var step = quest.PendingStep > 0 ? quest.PendingStep : quest.CompletedStep;
        var enabled = marker.Number("step_npc_enabled");
        var closed = marker.Number("step_npc_closed");
        if (enabled == 0 || step < enabled || (closed != 0 && step >= closed)) return false;
        if (EarlyMainlineData.WorldStoryFor(eventId, step) is not { } story || story.Step != step)
            return false;
        var trigger = PickStoryTrigger(story);
        var settledFirst = false;
        if (trigger == 0 && story.Settle.Length > 0 &&
            Triggers.TryGetValue(story.Trigger, out var scene) &&
            scene.Flag("client_triggerable") && scene.Flag("a_avg_enabled") &&
            scene.Flag("c_quest_enabled") && scene.Number("c_quest_ctype") == 2 &&
            scene.Number("c_quest_id") == questId && scene.Number("c_quest_step") == step + 1)
        {
            // 455 step 5: the marker's scene row 50109 is a CheckPendingStep(455,6), one step ahead
            // of the marker window, because 12317 belongs to the step this tap opens. Apply the
            // declared advance (145531: step 5 -> 6) first, then the same row becomes pickable.
            ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), effect);
            settledFirst = true;
            trigger = PickStoryTrigger(story);
        }
        if (trigger == 0) return false;

        effect.Add(TriggerPush((uint)trigger));
        effect.AddRange(RunTrigger((uint)trigger));
        // An Options scene has not picked a branch yet: 553's step-3 ingredient menu is AVG 12415's
        // EndingOptions, and its settle belongs to the branch finish rows (155331/2/3 -> 155337).
        // Applying it here advanced the quest while the menu was still on screen, which redrew the
        // world map under the scene and left the step-4 marker with no record quest to dispatch on.
        var menuPending = Triggers.TryGetValue(trigger, out var menuRow) &&
                          menuRow.Flag("a_avg_enabled") &&
                          AvgScripts.TryGetValue(menuRow.Number("a_avg_id"), out var script) &&
                          script.Text("ending") == "Options";
        if (!settledFirst && !menuPending)
            ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), effect);
        // The client changes the scene itself for action_time 2; persisting the pair keeps the save
        // (and the next login) in the city the story just entered.
        if (marker.Number("action_time") == 2)
        {
            var city = marker.Number("story_point");
            var map = EarlyMainlineData.MapForCity(city);
            UpdateLocation(city, map > 0 ? map : _progress.MapId);
            AddExplorationSync(effect);
            // A landing event with a world_story closes 9015 here; 52105 now lives on the district
            // side, so its close rides EnterStory and only happens on the in-city guide tap.
            if (questId == 201 && city == 201) CloseLivGuide(effect);
        }
        return true;
    }

    /// <summary>
    /// A location entry without a story of its own forwards the tap to the active sibling marker at
    /// the same city object. 空港's 6001 (前往空港) has no AVG/reward; the airport scenes belong to
    /// the quest markers sharing NPC 1119: 105 step 5 (51506), 154 step 1 (115402) and step 3
    /// (115404), and later slices' quests. CN10 0:09:40-0:11:52 shows 154 using this path: the
    /// 选择地点 entry 前往空港 plays AVG 12025 exactly like 卡普亚快递的谢礼 would. The token stays
    /// pending after all scenes are done; clicking it then is a no-op, not a removed marker.
    /// </summary>
    private bool TryLocationStory(int eventId, List<SyncChannels.Reply> effect)
    {
        if (!DistrictEvents.TryGetValue(eventId, out var token)) return false;
        var npc = token.Number("npc_id");
        var city = token.Number("city_id");
        var siblings = DistrictEvents
            .Where(pair => pair.Key != eventId &&
                           pair.Value.Number("npc_id") == npc &&
                           pair.Value.Number("city_id") == city)
            .OrderBy(pair => pair.Value.Number("order"))
            .ThenBy(pair => pair.Key);
        foreach (var (siblingId, marker) in siblings)
        {
            var questId = marker.Number("quest_id");
            if (!_progress.Quests.TryGetValue(questId, out var quest) ||
                quest.Status != QuestPending) continue;
            var step = quest.PendingStep > 0 ? quest.PendingStep : quest.CompletedStep;
            var enabled = marker.Number("step_npc_enabled");
            var closed = marker.Number("step_npc_closed");
            if (enabled == 0 || step < enabled || (closed != 0 && step >= closed)) continue;
            if (DistrictStoryFor(siblingId, step) is not { } story || story.Step != step) continue;
            var trigger = PickStoryTrigger(story);
            if (trigger == 0) continue;
            effect.Add(TriggerPush((uint)trigger));
            effect.AddRange(RunTrigger((uint)trigger));
            ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), effect);
            return true;
        }
        return false;
    }

    /// <summary>
    /// The declared tap action for a marker. An unconditional entry (the orbment shops) always
    /// matches; a conditional entry matches only while its quest is live on the named step, so the
    /// 空港 token marker plays 105's airport beat and nothing once that step has moved on.
    /// </summary>
    private bool TryMarkerAction(int eventId, List<SyncChannels.Reply> effect)
    {
        foreach (var action in EarlyMainlineData.DistrictActionsFor(eventId))
        {
            if (action.Quest != 0)
            {
                if (!_progress.Quests.TryGetValue(action.Quest, out var quest) ||
                    quest.Status != QuestPending) continue;
                var step = quest.PendingStep > 0 ? quest.PendingStep : quest.CompletedStep;
                if (step != action.Step) continue;
            }
            // 10002's AVG 29041 is a dead row; the location itself just opens the map.
            if (action.Trigger == 10002 && TryWorldMapGuide(10002, effect)) return true;
            if (!CanRunTrigger((uint)action.Trigger)) continue;
            var row = Triggers[action.Trigger];
            effect.Add(TriggerPush((uint)action.Trigger));
            effect.AddRange(RunTrigger((uint)action.Trigger));
            // The special-store guide is closed by actually opening special market 1, not by the
            // weapon/general shop entries on nearby markers.
            if (row.Flag("a_open_market_enabled"))
                effect.AddRange(CompleteTutorialsOn("shop"));
            return true;
        }
        return false;
    }

    /// <summary>
    /// The first candidate row of a marker beat this account can run, 0 when none. A beat normally
    /// has one row; 304's step beats carry a 缇欧 and a 提妲 variant.
    /// </summary>
    private int PickStoryTrigger(EarlyMainlineData.DistrictStoryEntry story)
    {
        foreach (var candidate in story.Candidates)
            if (CanRunTrigger((uint)candidate)) return candidate;
        return 0;
    }

    /// <summary>
    /// Pushes the AVG that plays at a marker's place and then the rows that AVG chain reaches but the
    /// client cannot ask for: an AVG with finish 0 hands control back to the scene, and the companion
    /// row that settles the step is reached by the AVG engine, not by a request.
    ///
    /// The order is the frame first and the row's own effects second, and it is safe in that order
    /// because a pushed trigger is not re-checked by the client: PlayerTrigger.HandleTriggerCmd
    /// (Game.Player.Trigger:66-91) only dispatches "trigger id fired", and the listeners read the
    /// row's actions straight off RTDesignUtil.TriggerForm. The check belongs to the other direction
    /// -- TriggerUtil.IsTriggerable guards what the client itself sends, such as the row an AVG
    /// reports when it ends -- and by then this batch has already landed.
    /// </summary>
    private void EnterStory(int eventId, int step, List<SyncChannels.Reply> effect)
    {
        if (DistrictStoryFor(eventId, step) is not { } story || story.Step != step) return;
        // 304's beats come in 缇欧/提妲 pairs: the 缇欧 row is gated on quest 25227 completed, the
        // 提妲 row is the fallback. Pick the first candidate this account can actually run.
        var trigger = PickStoryTrigger(story);
        if (trigger == 0) return;
        effect.Add(TriggerPush((uint)trigger));
        effect.AddRange(RunTrigger((uint)trigger));
        // An Options script has not picked a branch yet. Pre-applying its settle row would advance
        // the quest past the step the branch finish trigger is conditioned on: quest 251's 12121
        // offers 12123/12122, 12123 reports 125127, and eagerly running 125127 left the client's
        // later request gated on a step that was already gone (loading never cleared).
        if (Triggers.TryGetValue(trigger, out var storyRow) &&
            storyRow.Flag("a_avg_enabled") &&
            AvgScripts.TryGetValue(storyRow.Number("a_avg_id"), out var script) &&
            script.Text("ending") == "Options")
            return;
        ApplyRows(story.Settle.SelectMany(EffectRows).ToList(), effect);
        // 52105 is the Grancel district marker: entering the city from the world map must not play
        // AVG 10025 by itself; this tap is the video's mainline 下一步 and is also the safe end of
        // the 9015 landing guide. The world-event 52105 has no world_story counterpart now.
        if (eventId == 52105) CloseLivGuide(effect);
    }

    /// <summary>
    /// Opens every quest whose predecessor has already closed.
    ///
    /// A quest the package never hands out has no accept row to run, so nothing would ever start it:
    /// chapter 6 hands its own quests out with atype-3 rows, which advance a quest the account already
    /// holds. The row the journal browses such a quest with names the one before it, and the export
    /// carries that pair as `story_entry`; the closing quest opens the next one, and a save that is
    /// already past the first of them catches up here on login.
    ///
    /// The mainline chain (701-712, 801-824, 901-932) is *offered*, not started: the design ships a
    /// step-0 marker for every one of them and the client draws 接受 for a Startable quest, so the
    /// account takes the quest itself. Only the step hand-outs (search points, hold quests) are still
    /// started outright -- those are markers a step opens, not quests the player accepts.
    /// </summary>
    private void OpenStoryFrontier(List<SyncChannels.Reply> replies)
    {
        WithdrawUnqualifiedOffers();
        // A fixed point, because one closing quest can be the predecessor of several: 701 opens both
        // 702 and four side quests, and each of those is somebody else's predecessor again.
        for (var opened = true; opened;)
        {
            opened = false;
            foreach (var entry in StoryEntries)
            {
                if (_progress.Quests.ContainsKey(entry.Quest) || !IsQuestCompleted(entry.After)) continue;
                if (entry.AfterStep == 0)
                {
                    // An offer is a record the client takes at face value, so it is only written once
                    // the quest answers its whole gate -- browse row, qualify row and the sibling
                    // side quest those rows name (806 waits for 858, not only for 805).
                    if (!ChainOfferHolds(entry.Quest)) continue;
                    OfferChainQuest(entry.Quest);
                }
                else StartQuest(entry.Quest, replies);
                opened = true;
            }
        }
        // The CN-locked mainline tail (609-612) is offered, not started: its journal 接受 button is
        // the flow the official build shows, and the client draws it from the synced Startable
        // status. The entry rides the login sync that follows this call.
        foreach (var offer in EarlyMainlineData.StoryOffers)
        {
            if (_progress.Quests.ContainsKey(offer.Quest) || !IsQuestCompleted(offer.After)) continue;
            if (!QuestLevelHolds(offer.Quest)) continue;
            _progress.Quests[offer.Quest] = new PlayerProgress.QuestProgress(offer.Quest)
            {
                Status = QuestStartable,
            };
        }
    }

    /// <summary>Writes the chain quest as Startable (2) so the journal draws 接受 for it.</summary>
    private void OfferChainQuest(int questId) =>
        _progress.Quests[questId] = new PlayerProgress.QuestProgress(questId)
        {
            Status = QuestStartable,
        };

    /// <summary>
    /// Everything a chain quest has to answer before the server may offer it. <see cref="QuestGateHolds"/>
    /// already carries the level window; the level check stays in front because it is the half the
    /// client judges for itself, and naming both keeps the offer rule readable.
    /// </summary>
    private bool ChainOfferHolds(int questId) =>
        QuestLevelHolds(questId) && QuestGateHolds(questId);

    /// <summary>
    /// A one-payment marker in the settled-trigger set: the account has been moved off the old
    /// "the server starts the chain quest for you" rule, so an accepted-but-unplayed quest is never
    /// mistaken for an auto-started one again.
    /// </summary>
    private const int ChainOfferMigration = -900000001;

    /// <summary>
    /// Takes back the chain quests the old rule started on the player's behalf. Only a quest with no
    /// progress at all is reverted: a single completed step, a live step past the first, or a kill
    /// ledger means the account already played it and it stays in hand.
    /// </summary>
    private void MigrateAutoStartedChainQuests()
    {
        if (!_progress.SettledTriggers.Add(ChainOfferMigration)) return;
        foreach (var entry in EarlyMainlineData.ChainStoryEntries)
        {
            if (!_progress.Quests.TryGetValue(entry.Quest, out var quest)) continue;
            if (quest.Status != QuestPending || quest.CompletedStep != 0 || quest.PendingStep > 1 ||
                quest.KilledMobs.Count > 0) continue;
            _progress.Quests.Remove(entry.Quest);
        }
    }

    private const uint QuestSyncChannel = 512;

    /// <summary>
    /// Offers the next mainline quest when its predecessor's report closes. The quest stays
    /// Startable (2) so the journal draws 接受, and it is only written once its whole gate holds
    /// (<see cref="ChainOfferHolds"/>); <see cref="TryAcceptQuest"/> answers the same gate again.
    /// The client only refreshes a journal it already holds from a sync push, so the whole quest
    /// dictionary is re-sent.
    /// </summary>
    private void OfferStoryQuests(int afterQuestId, List<SyncChannels.Reply> replies)
    {
        var offered = false;
        foreach (var offer in EarlyMainlineData.StoryOffersAfter(afterQuestId))
        {
            if (_progress.Quests.ContainsKey(offer.Quest) || !QuestLevelHolds(offer.Quest)) continue;
            _progress.Quests[offer.Quest] = new PlayerProgress.QuestProgress(offer.Quest)
            {
                Status = QuestStartable,
            };
            offered = true;
        }
        // The chain quests the closing quest opens are offered the same way: the player takes them
        // from the journal's 接受 or from the step-0 marker, exactly as the official build does.
        // A chain quest's qualify row can name a quest that is not its predecessor (806 waits for
        // 858), so every closing quest re-judges the whole chain rather than the pairs that name it:
        // closing 858 is what has to hand 806 out, and 806's predecessor is 805.
        foreach (var entry in EarlyMainlineData.ChainStoryEntries)
        {
            if (_progress.Quests.ContainsKey(entry.Quest)) continue;
            if (!IsQuestCompleted(entry.After)) continue;
            if (!ChainOfferHolds(entry.Quest)) continue;
            OfferChainQuest(entry.Quest);
            offered = true;
        }
        if (!offered) return;
        replies.Add(new(RpcChannels.S2C_PlayerQuest, QuestSyncChannel, Json: ["1"]));
        replies.Add(new(RpcChannels.S2C_PlayerQuest, QuestSyncChannel, Json: [QuestSyncData()]));
    }

    /// <summary>The same catch-up for the login path, which learns the result from its own sync.</summary>
    public void OpenStoryFrontier()
    {
        lock (_progress)
        {
            // Old saves from before the giftbox type-4 resolution can still carry pool ids as
            // blank-named bag stacks (chapter 6-8 training clears paid 79/80/100001...).
            GiftDropTables.RemoveLegacyPoolItems(_progress);
            MigrateAutoStartedChainQuests();
            OpenStoryFrontier(new List<SyncChannels.Reply>());
            // The recruit result guide only lives inside the gacha hall, and that panel is not
            // restored on login: a pending copy here is stale and would keep a hand over a button
            // that is no longer on screen.
            CloseRecruitGuide(new List<SyncChannels.Reply>());
            // The new-account starter packs. 2095121 opens the quartz giftbox (seven loose cells
            // the orbment panel lists) and 2095511 the starter weapons/armors; the settled set
            // makes each one payment per account, and the login's backpack sync carries them.
            // A save that already cleared 训练 5 predates the grants, so it is treated as a new
            // account for these rows.
            var needsStarterPacks =
                (_progress.Quests.Count == 0 && _progress.TrainingReward.Count == 0) ||
                _progress.TrainingReward.ContainsKey(1006);
            if (needsStarterPacks)
            {
                if (EarlyMainlineData.Triggers.ContainsKey(StarterQuartzGift) &&
                    _progress.SettledTriggers.Add(StarterQuartzGift))
                    RunTrigger(StarterQuartzGift);
                if (EarlyMainlineData.Triggers.ContainsKey(StarterEquipmentGift) &&
                    _progress.SettledTriggers.Add(StarterEquipmentGift))
                    RunTrigger(StarterEquipmentGift);
            }
            // The upgrade lesson's powder. A save that already opened 9020 before this row was
            // exported holds no powder; pay it once on login so the 强化 page can finish.
            if (_progress.Quests.ContainsKey(QuartzUpgradeGuideQuest) &&
                EarlyMainlineData.Triggers.ContainsKey(QuartzUpgradeMatGift) &&
                _progress.SettledTriggers.Add(QuartzUpgradeMatGift))
                RunTrigger(QuartzUpgradeMatGift);
            // The build that pushed the workshop book at the fifth clear never opened the guide
            // itself. A save with that exact fingerprint -- 1006 cleared, 9012/9019 absent, page 22
            // marked read -- is repaired on login: the initial quest sync carries the two starts,
            // and the general sync that follows drops 22/23 so the panel report can show the book.
            if (_progress.TrainingReward.ContainsKey(1006) &&
                !_progress.Quests.ContainsKey(OrbmentGuideQuest) &&
                !_progress.Quests.ContainsKey(ArtsGuideQuest) &&
                _progress.SeenTutorials.Contains((int)OrbmentPanelTutorial))
            {
                _progress.SeenTutorials.Remove((int)OrbmentPanelTutorial);
                _progress.SeenTutorials.Remove(OrbmentPanelTutorialFollowUp);
                RunTrigger(OrbmentGuideStart);
                RunTrigger(ArtsGuideStart);
            }
            // City/map are persisted with the save and are the source of truth. This one-time
            // migration only fixes fingerprints left by the pre-persistence builder (default
            // Crossbell while the story was in Bose, or the old completed-105-in-Bose bug); after
            // the marker is set, no login ever infers a city from quest state again.
            if (_progress.SettledTriggers.Add(CityMigrationDone))
            {
                _progress.Quests.TryGetValue(104, out var bose104);
                _progress.Quests.TryGetValue(105, out var fraud105);
                var city = _progress.CityId;
                var map = _progress.MapId;
                var inBoseNow = city == (int)BoseCityId && map == (int)BoseMapId;
                var inCrossbellNow = city == (int)StartingCityId && map == (int)StartingMapId;
                var fraudCompleted = fraud105 is { Status: QuestCompleted };
                var fraudPastReturn = fraud105 is { Status: QuestPending } &&
                                      (fraud105.PendingStep >= 5 || fraud105.CompletedStep >= 5);
                var fraudBeforeReturn = fraud105 is { Status: QuestPending } &&
                                        fraud105.PendingStep is >= 1 and <= 4;
                var quest104InBose = bose104 is not null &&
                                     (bose104.Status == QuestCompleted ||
                                      bose104.Status == QuestPending &&
                                      (bose104.PendingStep >= 3 || bose104.CompletedStep >= 3));
                if ((fraudCompleted || fraudPastReturn) && inBoseNow)
                {
                    _progress.CityId = (int)StartingCityId;
                    _progress.MapId = (int)StartingMapId;
                }
                else if ((fraudBeforeReturn || quest104InBose && fraud105 is null) && inCrossbellNow)
                {
                    _progress.CityId = (int)BoseCityId;
                    _progress.MapId = (int)BoseMapId;
                }
            }
            // A first clear whose 107 never arrived still owns the stage flag; its quest is the
            // only thing left open. Close it on login so the journal does not show a cleared
            // training stage as pending forever. No reward runs -- the gift was paid at victory.
            foreach (var stage in Training.Values)
            {
                var quest = stage.Number("quest");
                if (!_progress.TrainingReward.ContainsKey(stage.Number("id")) ||
                    !_progress.Quests.TryGetValue(quest, out var pending) ||
                    pending.Status != QuestPending) continue;
                CompleteQuest(quest, new List<SyncChannels.Reply>(),
                    pushReward: false, payReward: false);
            }
            // A companion action that completes a step is how a report scene with no ctype3 finish
            // reaches the client (the mansion's 115128 -> 96001). A save written before that link
            // existed is still pending on the step, and the client's ex_quest_guide has no row for a
            // side quest's last step -- clicking the journal item throws KeyNotFoundException. Complete
            // the step here; the initial quest sync then hands the client AllStepsCompleted, which
            // routes the click to the report paper instead of the guide lookup.
            foreach (var (_, target) in EarlyMainlineData.TriggerLinks)
            {
                if (!EarlyMainlineData.Triggers.TryGetValue(target, out var row) ||
                    !row.Flag("c_quest_enabled") || row.Number("c_quest_ctype") != 3) continue;
                var questId = row.Number("c_quest_id");
                var step = row.Number("c_quest_step");
                if (!_progress.Quests.TryGetValue(questId, out var stuck) || stuck.Status != QuestPending ||
                    stuck.PendingStep != step || stuck.CompletedStep != step - 1) continue;
                CompleteQuestStep(questId, step, new List<SyncChannels.Reply>());
            }
            // A save left on a data-declared "settle on start" step (quest 156's shop phase) has the
            // same problem: the next phase's rows check the step as completed and the client refuses
            // them while it is pending. Complete it before the initial quest sync.
            foreach (var entry in EarlyMainlineData.SettleStartedEntries)
            {
                if (!_progress.Quests.TryGetValue(entry.Quest, out var stuck) ||
                    stuck.Status != QuestPending || stuck.PendingStep != entry.Step) continue;
                CompleteQuestStep(entry.Quest, entry.Step, new List<SyncChannels.Reply>());
            }
            // A save written before a waiting state existed rests on the dead step the old chain
            // started (451: completed 2 / pending 3, the journal's 2/4; 402: completed 2 / pending 3
            // after the hospital AVG). Move it to the same completed_step / pending 0 shape a fresh
            // run now reaches, or the next CheckCompletedStep gate stays closed.
            foreach (var entry in EarlyMainlineData.WaitingStateEntries)
            {
                // Only the save sitting on the exact live step this waiting row replaces is
                // repaired. A later waiting state in the same quest (402 now has 2 and 5) must not
                // jump an earlier save over the scenes in between.
                if (!_progress.Quests.TryGetValue(entry.Quest, out var resting) ||
                    resting.Status != QuestPending ||
                    resting.PendingStep != entry.CompletedStep ||
                    resting.CompletedStep != entry.CompletedStep - 1) continue;
                resting.CompletedStep = entry.CompletedStep;
                resting.PendingStep = 0;
                resting.KilledMobs.Clear();
            }
            // 553's ingredient choice. The old world_story entry settled 155337 as the step-3 marker
            // opened, so a save from that build sits on step 4 with none of the three record quests
            // 25322/25323/25324 the step-4 marker dispatches on. Rewind to step 3 so the world-map
            // marker reopens AVG 12415 and the player can pick a material; the chosen branch then
            // advances normally. A save that actually picked one holds its record quest and is left
            // alone, as is anything already past step 4.
            if (_progress.Quests.TryGetValue(553, out var iceCream) &&
                iceCream.Status == QuestPending && iceCream.PendingStep == 0 &&
                iceCream.CompletedStep == 4 &&
                !new[] { 25322, 25323, 25324 }.Any(_progress.Quests.ContainsKey))
            {
                iceCream.CompletedStep = 2;
                iceCream.PendingStep = 3;
                iceCream.KilledMobs.Clear();
            }
            // Older saves completed 156 before the patch but never received the three function
            // notices. Populate the account queue before the initial notification sync.
            RestoreCompletedQuestNotifications();
            // Same for the prologue's carousel banner and the 说明 page unlock (quest 107).
            RestoreCompletedQuestUnlocks();
            // An older carnival export's 1000+N arithmetic could unlock 序章 战斗（15） off
            // 战斗（12）'s clear; reset those claimable rows before the initial achievement sync.
            RepairCarnivalTrainingAchievements();
            // Exploration chest flags written without their clear gift get the box once.
            RepairExplorationChestGifts();
            // An account already past the prologue on login gets the map badge from the initial
            // quest sync. The reply frames are not needed here; the state is.
            StartMapTutorial();
            // A save written after the last shop but before the AVG was pushed owes 22115. Queue it
            // here; the first sync request carries it after the initial quest state. This is last
            // on purpose: RunTrigger drains the queue, and StartMapTutorial above runs rows.
            QueueReadyAfterOnLogin();
        }
    }

    /// <summary>The one exported row that opens this quest, or null when the export names none or several.</summary>
    private static JsonElement? QuestAcceptRow(int questId)
    {
        var rows = Triggers.Values
            .Where(row => row.Flag("a_quest_enabled") && row.Number("a_quest_atype") == 2 &&
                          row.Number("a_quest_id") == questId)
            .ToList();
        // Two rows would put a different price on the same accept and no column says which one wins.
        return rows.Count == 1 ? rows[0] : null;
    }

    /// <summary>
    /// The panel only draws the 接受 button when the quest's own browse and qualify rows pass against
    /// the client's local state, so the server repeats that gate before paying for the accept.
    /// </summary>
    private bool QuestGateHolds(int id) =>
        Quests.TryGetValue(id, out var quest) &&
        ConditionsOfTriggerHold(quest.Number("trigger_on_browse")) &&
        ConditionsOfTriggerHold(quest.Number("trigger_on_qualify"));

    /// <summary>The half of that gate a marker tap answers to: the story row that says "you are here".</summary>
    private bool QuestBrowseHolds(int id) =>
        Quests.TryGetValue(id, out var quest) &&
        ConditionsOfTriggerHold(quest.Number("trigger_on_browse"));

    /// <summary>
    /// The level window the quest's own rows carry, and nothing else. A quest the account holds no
    /// record for is judged by the client on its qualify row (QuestUtil.GetStatus), so writing a
    /// record -- an offer -- would skip that judgement entirely; this is the server's copy of it.
    /// This is only the level half; a chain offer answers the rest of both rows through
    /// <see cref="ChainOfferHolds"/>.
    /// </summary>
    private bool QuestLevelHolds(int id) =>
        Quests.TryGetValue(id, out var quest) &&
        LevelWindowOfTriggerHolds(quest.Number("trigger_on_browse")) &&
        LevelWindowOfTriggerHolds(quest.Number("trigger_on_qualify"));

    private bool LevelWindowOfTriggerHolds(int triggerId) =>
        triggerId == 0 ||
        Triggers.TryGetValue(triggerId, out var row) && LevelWindowHolds(_progress, row);

    /// <summary>
    /// Takes back an offer the account no longer answers: the level window, or any other half of the
    /// quest's gate. The level only ever rises, so most of these are saves offered the quest under the
    /// old rule that judged the predecessor alone; without this the journal would keep drawing 接受
    /// for a quest the client itself would call 不可承接.
    /// </summary>
    private void WithdrawUnqualifiedOffers()
    {
        foreach (var entry in EarlyMainlineData.ChainStoryEntries)
            if (_progress.Quests.TryGetValue(entry.Quest, out var quest) &&
                quest.Status == QuestStartable && !ChainOfferHolds(entry.Quest))
                _progress.Quests.Remove(entry.Quest);
        foreach (var offer in EarlyMainlineData.StoryOffers)
            if (_progress.Quests.TryGetValue(offer.Quest, out var quest) &&
                quest.Status == QuestStartable && !QuestLevelHolds(offer.Quest))
                _progress.Quests.Remove(offer.Quest);
    }

    private void AddCurrency(int id, int amount)
    {
        if (id == 1) _progress.Cash += amount;
        else if (id == 16) _progress.Mira += amount;
        else
        {
            _progress.ExtraCurrencies.TryGetValue(id, out var current);
            _progress.ExtraCurrencies[id] = current + amount;
        }
    }

    private IReadOnlyList<SyncChannels.Reply> ResourceReplies()
    {
        var replies = new List<SyncChannels.Reply>
        {
            LevelReply(),
            new(RpcChannels.S2C_PlayerCurrency, CurrencyUpdate, Json: [JsonSerializer.Serialize(Currency(1, Cash))]),
            new(RpcChannels.S2C_PlayerCurrency, CurrencyUpdate, Json: [JsonSerializer.Serialize(Currency(16, Mira))]),
        };
        foreach (var (type, amount) in _progress.ExtraCurrencies.OrderBy(p => p.Key))
            replies.Add(new(RpcChannels.S2C_PlayerCurrency, CurrencyUpdate, Json: [JsonSerializer.Serialize(Currency(type, amount))]));
        replies.Add(new(RpcChannels.S2C_PlayerBackpack, 145, IntArgs: [0],
            Json: [BackpackChangeData(), BackpackInfoData()], EchoId: true));
        // The 145 above does not register a stone with PlayerStarStone, so a grant owes the explicit
        // push in the same batch that carries the slot holding it.
        replies.AddRange(StarStonePushes());
        return replies;
    }

    public string TrainingBattleReward() => TrainingBattleReward(CurrentTrainingId);

    /// <summary>The same payload for an explicit stage, so a test can pin the post-battle death count.</summary>
    internal string TrainingBattleReward(int stageId)
    {
        lock (_progress)
        {
            if (!TryStageRow(stageId, out var stage))
            {
                if (ActivityTables.Has(stageId)) return ActivityBattleReward(stageId);
                throw new KeyNotFoundException($"stage {stageId} is not a training or exploration row");
            }
            var items = new Dictionary<int, int>();
            var currencies = new Dictionary<int, int>();
            // The prep page's 报酬 list is the stage's rush gift (R_DesignTrainingEventRow
            // .RewardReportItemList = reward_exp + RushGift). A battle win pays that same list,
            // so the panel must print the roll the winning beat just made. The pre-battle call
            // (StartBattle passes the cast its reward) has no roll yet and prints every entry
            // once, which is the expectation the detail page draws.
            if (_battleGiftRoll is { } roll && roll.Stage == stageId)
            {
                foreach (var (id, amount) in roll.Currencies) currencies[id] = amount;
                foreach (var (id, amount) in roll.Items) items[id] = amount;
            }
            else if (stage.Number("rush_gift") is var rushGift && rushGift != 0 && HasGift(rushGift))
            {
                // The client's prep list uses GetGiftBoxReward(withoutAccumulate: true), which
                // skips type-4 drop pools: only fixed currency/item entries belong in this
                // expectation payload. The actual pool roll replaces it once the battle clears.
                foreach (var entry in Gifts(rushGift).EnumerateArray())
                {
                    var type = entry.Number("type");
                    if (type is not (1 or 2)) continue;
                    var target = type == 1 ? currencies : items;
                    var id = entry.Number("id");
                    target[id] = target.GetValueOrDefault(id) + entry.Number("amount");
                }
            }
            // The clear gift is first-clear only and the pay path (PayTrainingRewardBeforeResult) is
            // keyed on TrainingReward[id]. Gating the panel on the quest status instead let a save
            // whose stage flag was set while its quest stayed open keep advertising 雪拉扎德的介绍信
            // on every replay the server never paid -- and the paid count stopped moving.
            if (_progress.TrainingReward.GetValueOrDefault(stageId) != 1 &&
                stage.Number("clear_gift") is var clearGift && clearGift != 0 && HasGift(clearGift))
                foreach (var gift in Gifts(clearGift).EnumerateArray())
                {
                    var type = gift.Number("type");
                    if (type is not (1 or 2)) continue;
                    var target = type == 1 ? currencies : items;
                    var id = gift.Number("id");
                    target[id] = target.GetValueOrDefault(id) + gift.Number("amount");
                }
            // ResultData.CreateUnitResult reads exp[0] (role) and exp[1] (master quartz) for every
            // order it is handed; a one-element pair overruns on the quartz read and GameWinState
            // never leaves the board. Training pays 分队经验值 only, so each participant's pair is
            // zero -- the panel still draws one row per order, which is what it needs to close.
            var party = TrainingParty();
            var levels = TrainingPartyLevels();
            var exps = party.Select((roleId, order) => new { order, lv = levels[roleId] })
                .ToDictionary(entry => entry.order, entry => new[]
                {
                    new { old_lv = entry.lv, new_lv = entry.lv, exp = 0 },
                    new { old_lv = 0, new_lv = 0, exp = 0 },
                });
            return JsonSerializer.Serialize(new
            {
                items, sepiths = currencies, exps,
                // ResultData.Rate is this number: the client draws one star off per fallen member.
                death = TrainingBattle.FallenPartyCount(),
            });
        }
    }

    /// <summary>
    /// The clear reward, paid on the winning beat rather than on cmd 107. The result panel is drawn
    /// before 107 and prints `Balance - gained` for each sepith: unless the balance already holds the
    /// reward, every row it draws is negative (the 水 -30 the account saw). XP, the stage's own
    /// reward rows and the quest's reward trigger all move together here, so 107 has nothing left to
    /// pay -- it only records the win and closes the panel.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> PayTrainingRewardBeforeResult()
    {
        lock (_progress)
        {
            if (CurrentTrainingId == 0 || _progress.TrainingOwner != _trainingOwner) return [];
            if (!TryStageRow(CurrentTrainingId, out var stage))
                return ActivityTables.Has(CurrentTrainingId)
                    ? PayActivityRewardBeforeResult(CurrentTrainingId)
                    : [];
            var id = CurrentTrainingId;
            // Both books carry the same three rating rows: clearing always pays 1★, one fallen
            // keeps 2★, nobody fallen earns 3★. The exploration rows hold them in their own
            // stage_achv column (305001/315001/325001 for 东柏斯街道第一层), so they settle
            // through the same ledger as the training stages.
            MarkTrainingStars(id);
            var replies = new List<SyncChannels.Reply>();
            // The battle win pays the prep page's list: the stage's rush gift, rolled once. A
            // sweep is the same fight won automatically, so it rolls the same entries with the
            // same chances. The old reward_* columns were not what the panel names -- a 1002
            // clear paid 540 Mira there while the page says 498, and the unid gear never came.
            var giftId = stage.Number("rush_gift");
            if (giftId != 0 && HasGift(giftId))
            {
                var (giftCurrencies, giftItems, giftRoles) = RollRushGift($"stage:{id}", giftId, 1, Random.Shared);
                _battleGiftRoll = (id, giftCurrencies, giftItems, giftRoles);
                foreach (var (target, amount) in giftCurrencies) AddCurrency(target, amount);
                foreach (var (target, amount) in giftItems) AddItem(target, amount);
                foreach (var (target, amount) in giftRoles) GrantRole(target, amount, replies);
            }
            else _battleGiftRoll = (id, new(), new(), new());
            // The board was started with a pre-battle reward payload whose death count was still 0.
            // Recompute it now that the roll and every fall are known, or the panel draws the
            // expectation list and always 3 stars.
            TrainingBattle.SetReward(TrainingBattleReward());
            var leveled = GrantPlayerXp(stage.Number("reward_exp"));
            if (_progress.TrainingReward.GetValueOrDefault(id) != 1)
            {
                // The stage flag is the pay gate, not the quest's status. A save whose training
                // quest was already closed (or was closed by an earlier build without the stage
                // flag) still advertises the first-clear gift on the result panel -- the payload
                // above reads this same flag -- so the gift has to be paid here directly, or the
                // panel names 雪拉扎德的介绍信 and the held count never moves.
                var clearGift = stage.Number("clear_gift");
                if (clearGift != 0 && HasGift(clearGift))
                    foreach (var entry in Gifts(clearGift).EnumerateArray())
                    {
                        var items = false;
                        ApplyGiftEntry(entry.Number("type"), entry.Number("id"),
                            entry.Number("amount"), replies, ref items);
                    }
                // pushReward/payReward false: the gift above is the pay path; the quest's own
                // trigger_on_reward names the same box, so letting CompleteQuest apply it again
                // would pay the first clear twice. The close itself waits for 107: its QuestComplete
                // frame is what draws the training completion popup, and that must not land while
                // the killing attack is still playing.
                _pendingTrainingQuest = stage.Number("quest");
                _progress.TrainingReward[id] = 1;
            }
            replies.AddRange(ResourceReplies());
            if (leveled) replies.Add(ActionEnergyUpdate());
            return replies;
        }
    }

    /// <summary>
    /// The three rating stars every battle stage shares, in panel order. Clearing always earns 1★;
    /// at most one fallen member keeps 2★; nobody fallen earns 3★. "Fallen" is the script's sticky
    /// flag, so a character revived later in the fight still costs the star, as the live record describes.
    /// </summary>
    private void GrantStageStars(IReadOnlyList<int> ids, int fallen)
    {
        if (ids.Count < 3) return;
        GrantAchievement(ids[0]);
        if (fallen <= 1) GrantAchievement(ids[1]);
        if (fallen == 0) GrantAchievement(ids[2]);
    }

    /// <summary>
    /// The stage's three star achievements. The chapter's type-6 reward rows then see the new total
    /// through <see cref="TrainingStarCount"/>.
    /// </summary>
    internal void MarkTrainingStars(int stageId) =>
        GrantStageStars(EarlyMainlineData.StageAchievements(stageId), TrainingBattle.FallenPartyCount());

    public IReadOnlyList<SyncChannels.Reply> FinishTrainingBattle()
    {
        lock (_progress)
        {
            if (CurrentTrainingId == 0 || _progress.TrainingOwner != _trainingOwner)
                return [new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward)];
            if (!TrainingBattle.TryFinish())
            {
                // A wipe still closes the result panel through 107. The script has Finished=true
                // but TryFinish only accepts a victory, so the old early return left the training
                // owner and CurrentTrainingId set -- the next 挑战 then answered 操作失败.
                if (TrainingBattle.Finished && TrainingBattleStartedId == CurrentTrainingId)
                {
                    CurrentTrainingId = 0;
                    TrainingBattleStartedId = 0;
                    _progress.TrainingOwner = null;
                    ResetActivityWaves();
                }
                return [new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward)];
            }
            var id = CurrentTrainingId;
            // 连续接战's wave chain: a win on an intermediate wave does not close the stage. The
            // falls are banked so the final result still rates the whole chain, the cursor moves
            // on, and the client gets 209 then the same ShowLoading that opened the run: 209 runs
            // HandleEndReward (OnBattleFinish keeps the battle subscene because HasNextBattle() is
            // true) and 229 triggers 117, whose StartBattle casts the next wave. Paying, the quest
            // and the battle record all wait for the last wave's 107.
            if (ActivityTables.ById.TryGetValue(id, out var activityStage) &&
                ActivityHasNextWave(activityStage))
            {
                _activityFallen += TrainingBattle.FallenPartyCount();
                _activityWaveIndex++;
                _pendingTrainingQuest = 0;
                _battleGiftRoll = null;
                return
                [
                    new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward),
                    new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]),
                ];
            }
            var replies = new List<SyncChannels.Reply>();
            // The first clear's quest closes here, after the result panel has been dismissed. Its
            // reward box was already paid by PayTrainingRewardBeforeResult.
            if (_pendingTrainingQuest != 0)
            {
                var quest = _pendingTrainingQuest;
                _pendingTrainingQuest = 0;
                CompleteQuest(quest, replies, pushReward: false, payReward: false);
            }
            // CN04 5:25-5:28: the fifth prologue clear opens the orbment lesson on the *city*, not
            // the workshop book. 9012 pending draws Michel's 200001810 bubble and the 所持物 →
            // 导力器 hands; 9019 pending puts the 下一步 on the training panel's 返回 and on the
            // 导力器 button, and its tip (200003899) waits inside the panel. The book (tutorials
            // 22/23) belongs to panel_orbment itself: its 272 report pushes it when the player
            // actually opens the panel, so nothing pops over the city. A save from the build that
            // pushed the pages here still has them marked read, so the first clear after this
            // change drops those marks and lets the panel report show the book again.
            if (id == 1006)
            {
                if (!_progress.Quests.ContainsKey(OrbmentGuideQuest))
                {
                    // The client's Tutorial dictionary is what stops OnTutorialByPanelName from
                    // queueing page 22 again; dropping the marks without telling it would leave the
                    // panel report unsent and 9012 step 1 live forever. The general sync is the only
                    // frame that rewrites that dictionary.
                    var dropped = _progress.SeenTutorials.Remove((int)OrbmentPanelTutorial);
                    dropped |= _progress.SeenTutorials.Remove(OrbmentPanelTutorialFollowUp);
                    if (dropped)
                        replies.Add(new(RpcChannels.S2C_PlayerGeneral, GeneralSyncReply,
                            Json: [GeneralSyncData()]));
                }
                replies.AddRange(RunTrigger(OrbmentGuideStart));
                replies.AddRange(RunTrigger(ArtsGuideStart));
            }
            // A training run is a battle the account fought and finished, so it counts in 战绩 exactly
            // the way a story win does; which of the fifteen columns it should have landed in is the
            // part the package never says (GameSession.MonsterBook.cs). The reward itself already
            // left with the winning beat (PayTrainingRewardBeforeResult).
            var cast = TrainingCast(id, reward: "");
            // A quick-battle win is a kill event too: the exploration area-unlock quest and a
            // pending daily hunt both read the same ledger a story win fills. 连续接战's wave
            // chain fought every wave, so the ledger and the battle record count the whole stage
            // rather than only the final wave this cast holds.
            var waveRoles = ActivityStageRoles(id);
            if (cast is not null)
                CreditKills(waveRoles.Count > 0 ? waveRoles : cast.Enemies.Select(enemy => enemy.RoleId).ToList(),
                    replies);
            RecordBattleWin(replies, waveRoles.Count > 0 ? waveRoles.Count : cast?.Enemies.Count() ?? 0);
            replies.Add(TrainingSyncReply());
            // The 战斗 - 自动战斗 book page (tutorial 31) is deliberately not pushed: the official
            // recording never shows it, and the auto-battle teaching the fight does carry is the
            // in-battle hand (9070) plus the four 行动顺序 pages.
            replies.Add(new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.BattleEnd,
                IntArgs: [0], EchoId: true));
            // Apply quest/reward state before the native battle-end callback returns to the panel.
            replies.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndReward));
            CurrentTrainingId = 0;
            TrainingBattleStartedId = 0;
            _progress.TrainingOwner = null;
            _battleGiftRoll = null;
            ResetActivityWaves();
            // A hunt daily's completion scene rides behind the result panel, not in front of it.
            PushStepAvgScenes(replies);
            SealWorldMapSync(replies);
            return replies;
        }
    }

    public void AbandonTrainingBattle()
    {
        lock (_progress)
        {
            if (_progress.TrainingOwner == _trainingOwner) _progress.TrainingOwner = null;
            CurrentTrainingId = 0;
            TrainingBattleStartedId = 0;
            _pendingTrainingQuest = 0;
            _battleGiftRoll = null;
            ResetActivityWaves();
            _progress.BattleResume = null;
        }
        _battleResumePending = false;
    }

    /// <summary>
    /// A new login takes the account's socket over. Unlike Abandon, this clears an owner even when
    /// the GUID belongs to an older connection that never reached Dispose -- otherwise the stale
    /// GUID refuses every later training with 操作失败.
    /// </summary>
    internal void TakeOverTrainingOwner()
    {
        lock (_progress)
        {
            _progress.TrainingOwner = null;
            CurrentTrainingId = 0;
            _pendingTrainingQuest = 0;
            TrainingBattleStartedId = 0;
            _battleGiftRoll = null;
            ResetActivityWaves();
        }
    }

    private static SyncChannels.Reply QuestReply(uint cmd, int id, int? step = null) =>
        new(RpcChannels.S2C_PlayerQuest, cmd, IntArgs: step is null ? [(uint)id] : [(uint)id, (uint)step.Value]);

    private static SyncChannels.Reply TriggerPush(uint id) =>
        new(RpcChannels.S2C_PlayerTrigger, TriggerChannel.ReplyTrigger, IntArgs: [1, id]);

    private static SyncChannels.Reply TrainingRefusal() =>
        new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.ExecuteReply,
            IntArgs: [18], EchoId: true);

    private static SyncChannels.Reply RushRefusal() =>
        new(RpcChannels.S2C_PlayerTrainingEvent, TrainingEventChannel.RushReply,
            IntArgs: [20], EchoId: true);
}
