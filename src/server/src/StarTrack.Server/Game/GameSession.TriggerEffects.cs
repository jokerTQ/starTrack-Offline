using System.Text.Json;
using StarTrack.Server.Channels;
using static StarTrack.Server.Game.EarlyMainlineData;

namespace StarTrack.Server.Game;

/// <summary>
/// Turns one design trigger row into state changes and the pushes that mirror them.
///
/// The client owns the presentation half of a trigger (AVG, panels, carousel, market and shop
/// openings) and only asks the server whether a row may run. Everything that lives in server state
/// -- quests, steps, AP, currencies, items, roles, experience -- is applied here from the row's own
/// `a_*` fields, in the order <see cref="ActionGroups"/> lists them, so the shipped story plays
/// without a single trigger id written in C#.
///
/// Two things deliberately stay outside the row:
///
/// * The gate also judges whether the action is still outstanding. A client that lost track of its
///   local state can re-request the same row, and paying a quest reward twice is not a story beat.
/// * Action groups the capability table does not mark expressible reject the row instead of being
///   skipped. Silently dropping `a_level_lv` would leave the client holding a level the account
///   never got.
/// </summary>
public sealed partial class GameSession
{
    // QuestStatus: Startable=2, Pending=3, Completed=4. A Startable row is what the client shows
    // 接受 from; it is not an owned quest, so every accept path has to let it be replaced.
    private const int QuestStartable = 2;
    private const int QuestPending = 3;
    private const int QuestCompleted = 4;
    private const int TrainingQuestType = 33;

    /// <summary>The fraud investigation's report: its reward and two client-side follow-ups.</summary>
    private const int FraudQuest = 105;
    /// <summary>「即将开放 - 武斗大会」 (design tutorial 102, title 4123 / content 4124).</summary>
    private const uint TournamentOpenTutorial = 102;
    /// <summary>
    /// Trigger 502 is the client-owned sysmsg row 2831: 回想探索加入训练书中！ A completed
    /// exploration-area unlock quest (10501-10519) is what adds that area's chapter to the 训练书;
    /// the server has no other signal for it, so completion pushes this row.
    /// </summary>
    private const uint AreaRecollectSysMsg = 502;
    private const int AreaUnlockQuestFirst = 10501;
    // 10520 is JP 1.9.6's twentieth area (【探索】翡翠之塔), imported by
    // work/port_jp_emerald_tower.py; the family behaves the same for it.
    private const int AreaUnlockQuestLast = 10520;
    // The one-time marker is separate from the quest's own completion marker (-10504).
    private const int AreaRecollectMarkerBase = -2_000_000;

    /// <summary>
    /// Steps an AVG start row settled before playback (SettleStartedStep). The AVG's own finish row
    /// reports the same ctype-3 step after the scene closes, so that report replays the step frame
    /// the client suppressed behind the AVG -- that is what re-opens the 剧情 panel on completion.
    /// </summary>
    private readonly HashSet<(int Quest, int Step)> _earlySettledQuestSteps = [];

    /// <summary>
    /// 编成's beginner guide. The hand is fixed to the crew list's head card and the drag only settles
    /// the step through EditTeamRule, so while this quest is pending the roster and the team order are
    /// staged for that one drag (issue #42).
    /// </summary>
    private const int FormationGuideQuest = 9010;

    /// <summary>
    /// The manual's own tutorial (「手册功能已开启」). Its completion row is what Button_CollectAll
    /// carries, so one click on 一键领取 sends both that trigger and the achievement channel's
    /// RewardAll. The completion is therefore deferred to the achievement reply: closing it from the
    /// trigger tore the achievement page down before its own reply was handled, which left the page's
    /// loading key registered (a spinner that never clears) and the reward report unopened.
    /// </summary>
    private const int ManualGuideQuest = 9018;

    /// <summary>The row Button_CollectAll carries; its quest action is deferred, not dropped.</summary>
    private const int ManualClaimTrigger = 95189;

    private const string PlayerLevelUid = "d1e613d6-ae76-4002-8429-f3c188a936a8";

    /// <summary>The bracer-rank track: a second unique Level frame, keyed by a fixed uid like the account's.</summary>
    private const string BracerLevelUid = "7a7bad35-be9d-4980-b98b-77779d83cd94";

    /// <summary>
    /// Client-only scenes that became due during this session, flushed with the next sync batch or
    /// the trigger batch that opened their gate. Login repair uses the same queue so the client can
    /// process its initial quest state before it receives the trigger.
    /// </summary>
    private readonly List<int> _readyAfterPushes = [];

    /// <summary>The requested row plus the non-client-triggerable action rows exported as its links.</summary>
    private static IReadOnlyList<JsonElement> EffectRows(int triggerId)
    {
        var rows = new List<JsonElement>();
        var seen = new HashSet<int> { triggerId };
        var queue = new Queue<int>([triggerId]);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            if (!Triggers.TryGetValue(id, out var row)) continue;
            rows.Add(row);
            foreach (var target in LinkedTriggers(id))
                if (seen.Add(target)) queue.Enqueue(target);
        }
        return rows;
    }

    public bool CanRunTrigger(uint triggerId)
    {
        lock (_progress)
        {
            var rows = OutstandingEffectRows((int)triggerId);
            return rows.Count > 0 && rows[0].Flag("client_triggerable")
                   && rows.All(row => RowIsExpressible(row) && ConditionsHold(row) &&
                                      ActionsAreOutstanding(row) && BattleIsStartable(row));
        }
    }

    /// <summary>
    /// The requested row plus its links, minus a link this account has already settled. A link has no
    /// quest action to tell a replay from a first run (see <see cref="PlayerProgress.SettledTriggers"/>),
    /// so it is dropped here instead of from the row's own action groups.
    /// </summary>
    private IReadOnlyList<JsonElement> OutstandingEffectRows(int triggerId)
    {
        var rows = EffectRows(triggerId);
        // A hint link can hand over to a more specific sibling while that sibling's own gate holds
        // (451's 145132 -> 145133/AVG 29048 once the flight has landed, replacing 145134/AVG 29047).
        // An optional link whose gate is closed is dropped so the fallback still approves, and the
        // fallback is dropped from the batch while the taking-over row applies.
        var replaced = rows
            .Where(row => row.Number("id") != triggerId &&
                          EarlyMainlineData.LinkRuleFor(triggerId, row.Number("id")) is { Replaces: > 0 } &&
                          ConditionsHold(row))
            .Select(row => EarlyMainlineData.LinkRuleFor(triggerId, row.Number("id"))!.Replaces)
            .ToHashSet();
        return rows.Where(row =>
        {
            var id = row.Number("id");
            if (id == triggerId) return true;
            var rule = EarlyMainlineData.LinkRuleFor(triggerId, id);
            if (rule is { Optional: true } && !ConditionsHold(row)) return false;
            if (replaced.Contains(id)) return false;
            return !_progress.SettledTriggers.Contains(id) ||
                   EarlyMainlineData.IsRepeatableLink(triggerId, id);
        }).ToList();
    }

    /// <summary>Applies an approved row and returns the frames the client must receive.</summary>
    public IReadOnlyList<SyncChannels.Reply> RunTrigger(uint triggerId)
    {
        lock (_progress)
        {
            var replies = RunTrigger(triggerId, 0).ToList();
            SealWorldMapSync(replies);
            return replies;
        }
    }

    /// <summary>
    /// Frames for a row the client asked to run, sent after TriggerChannel's approval ack. It runs
    /// the same batch as a server beat, marker refresh included: dropping that refresh left the
    /// client's incremental marker hook (CompletedStep - 1) with nothing to correct it, and did not
    /// keep the common 返回 off AVGs.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> RunClientTrigger(uint triggerId) => RunTrigger(triggerId);

    private IReadOnlyList<SyncChannels.Reply> RunTrigger(uint triggerId, int chainDepth)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            var applied = new HashSet<int>();
            var rows = OutstandingEffectRows((int)triggerId);
            // A companion row that plays an AVG has no action the server can perform on its own:
            // the scene runs on the client, so the linked row is pushed exactly like a marker beat.
            // 115679 -> 115663 is the all-shops-done hand-off; its c_trigger gate is checked here.
            foreach (var link in rows)
                if (link.Number("id") != triggerId && link.Flag("a_avg_enabled") &&
                    ConditionsHold(link) && ActionsAreOutstanding(link))
                    replies.Add(TriggerPush((uint)link.Number("id")));
            ApplyRows(rows, replies, applied);
            foreach (var link in applied)
                if (link != triggerId && !EarlyMainlineData.IsRepeatableLink((int)triggerId, link))
                    _progress.SettledTriggers.Add(link);
            // A row the client never sends, chained to the one it did send. Quest 304's 缇欧 branch
            // ends on 130430 (hand out marker quest 25227); 130431 completes the marker and 130432
            // advances the quest. Without the chain the map marker stays on step 3 and re-plays the
            // same choice scene.
            if (chainDepth < 4)
                foreach (var follow in EarlyMainlineData.FollowUpsFor((int)triggerId))
                    if (CanRunTrigger((uint)follow))
                    {
                        // A follow-up row is one the client never sent, so whatever it plays on the
                        // client has to be pushed like a marker beat. Quest 307's 13/14 -> 14/14 cut
                        // ends AVG 10121 on 130744 and the police-school scene rides the AVG-only
                        // row 130745: running it server-side alone leaves the AvgTrigger loading up.
                        if (Triggers.TryGetValue(follow, out var followRow) && PlaysOnClient(followRow))
                            replies.Add(TriggerPush((uint)follow));
                        replies.AddRange(RunTrigger((uint)follow, chainDepth + 1));
                    }
            QueueReadyAfter((int)triggerId);
            replies.AddRange(TakeReadyAfterPushes());
            // A finished beat at the same location entry hands straight over to the next one. CN19
            // plays AVG 10023 and 10024 back to back at the 空港 marker: the client sends 120129
            // when 10023 ends, and without this push the player had to tap the same NPC again.
            if (chainDepth < 4 && EarlyMainlineData.StoryChainFor((int)triggerId) is { } chain &&
                EarlyMainlineData.DistrictStoryFor(chain.Event, chain.Step) is { } story &&
                story.Step == chain.Step && PickStoryTrigger(story) is var next && next != 0)
            {
                // A chained AVG plays from the client's own copy, so the row has to be pushed. A
                // battle row runs wholly on the server (BattleActionParser is an empty stub; the
                // board rides S2C_PlayerBattle), so pushing it would only hand the client an id it
                // has no copy of -- ApplyBattle below is its whole hand-off.
                if (Triggers.TryGetValue(next, out var nextRow) && PlaysOnClient(nextRow))
                    replies.Add(TriggerPush((uint)next));
                replies.AddRange(RunTrigger((uint)next, chainDepth + 1));
            }
            return replies;
        }
    }

    /// <summary>
    /// Whether any enabled action group of this row is played out of the client's own copy. Those
    /// groups only run after the client receives the reply, which is why a server-fired row has to
    /// be pushed; a carousel on a row the client cannot trigger is excluded because
    /// <see cref="ApplyRow"/> already pushes that one.
    /// </summary>
    private static bool PlaysOnClient(JsonElement row) =>
        ActionGroups.Any(group => group.Support == GroupSupport.ClientOwned &&
                                  group.Field != "a_carousel_enabled" && row.Flag(group.Field)) ||
        row.Flag("a_carousel_enabled") && row.Flag("client_triggerable");

    private void QueueReadyAfter(int triggerId)
    {
        foreach (var entry in EarlyMainlineData.ReadyAfterFor(triggerId))
            QueueReadyAfter(entry);
    }

    private void QueueReadyAfter(EarlyMainlineData.ReadyAfterEntry entry)
    {
        if (!_progress.Quests.TryGetValue(entry.Quest, out var quest) ||
            quest.Status != QuestPending || !CanRunTrigger((uint)entry.Trigger))
            return;
        // A live-step entry is owed while the step is still pending: the scene is its objective.
        // A settled entry names the step the client already completed, so a later step never
        // replays it. The follow-up batch settles 307 step 11 as it hands 130745 over, which keeps
        // this queue empty in the normal flow.
        var owed = entry.LiveStep
            ? quest.PendingStep == entry.Step
            : quest.PendingStep == 0 && quest.CompletedStep == entry.Step;
        if (!owed) return;
        if (!_readyAfterPushes.Contains(entry.Trigger))
            _readyAfterPushes.Add(entry.Trigger);
    }

    internal IReadOnlyList<SyncChannels.Reply> TakeReadyAfterPushes()
    {
        lock (_progress)
        {
            if (_readyAfterPushes.Count == 0) return [];
            var replies = _readyAfterPushes.Distinct()
                .Select(trigger => TriggerPush((uint)trigger)).ToArray();
            _readyAfterPushes.Clear();
            return replies;
        }
    }

    private void QueueReadyAfterOnLogin()
    {
        // A live-step entry is a scene the step cannot advance without. Settle the step the way
        // the opening row would first -- the client's own finish row (130746 after 10122) is
        // guarded by CheckCompletedStep and would never be sent against a still-pending step. The
        // run happens before anything is queued because RunTrigger drains the ready-after queue;
        // this all precedes the initial quest sync, so the settled step travels with it.
        var live = new List<EarlyMainlineData.ReadyAfterEntry>();
        foreach (var entry in EarlyMainlineData.ReadyAfter)
        {
            if (!entry.LiveStep) continue;
            if (!_progress.Quests.TryGetValue(entry.Quest, out var quest) ||
                quest.Status != QuestPending || quest.PendingStep != entry.Step ||
                !CanRunTrigger((uint)entry.Trigger)) continue;
            RunTrigger((uint)entry.Trigger);
            live.Add(entry);
        }
        foreach (var entry in EarlyMainlineData.ReadyAfter)
            if (!entry.LiveStep)
                QueueReadyAfter(entry);
        foreach (var entry in live)
            if (!_readyAfterPushes.Contains(entry.Trigger))
                _readyAfterPushes.Add(entry.Trigger);
    }

    /// <summary>
    /// Set while the batch being applied opens the 编成 guide. 95101 starts 9010 in the same batch as
    /// quest 102's reward, one row after the giftbox that hands over the 咪西, so the grant has to
    /// know the guide is coming before the linked row is reached (#42).
    /// </summary>
    private bool _formationGuideStarting;

    /// <summary>Applies the rows of one trigger, skipping whatever this account has already settled.</summary>
    private void ApplyRows(IReadOnlyList<JsonElement> rows, List<SyncChannels.Reply> replies,
        HashSet<int>? applied = null)
    {
        // A client request is rejected outright when it cannot be expressed; a server-fired row has
        // nobody to refuse, so the same verdict here becomes a skip. That is why the shipped set is
        // checked row by row by TriggerRowTests rather than left to the next story beat to stall.
        var outer = _formationGuideStarting;
        _formationGuideStarting = outer || rows.Any(OpensFormationGuide);
        try
        {
            foreach (var row in rows)
                if (RowIsExpressible(row) && ConditionsHold(row) && ActionsAreOutstanding(row) &&
                    BattleIsStartable(row))
                {
                    ApplyRow(row, replies);
                    applied?.Add(row.Number("id"));
                }
        }
        finally
        {
            _formationGuideStarting = outer;
        }
    }

    private static bool OpensFormationGuide(JsonElement row) =>
        row.Flag("a_quest_enabled") && row.Number("a_quest_atype") == 2 &&
        row.Number("a_quest_id") == FormationGuideQuest;

    private bool FormationGuidePending =>
        _progress.Quests.TryGetValue(FormationGuideQuest, out var quest) &&
        quest.Status == QuestPending;

    /// <summary>
    /// Whether a card stays off the client's roster. A 非正规 row is still owned -- the reward was
    /// paid -- but the 编成 crew list sorts by level, so the fixed-LV30 咪西 would be its head card
    /// and the guide hand would rest on a card EditTeamRule refuses. A later card of a character
    /// family is refused the same way: HasSameGroupInTeam answers it with HasSameGroup, so the hand
    /// must not land on it either. Held only while that guide is live; the completion push hands it
    /// over (#42, #85).
    /// </summary>
    internal bool RosterHeld(int pid) =>
        (FormationGuidePending || _formationGuideStarting) && GuideHeld(pid);

    /// <summary>The two kinds of card the 编成 hand cannot drop: 非正规 rows and later family cards.</summary>
    private bool GuideHeld(int pid) =>
        BattleTiming.NonRegular(_progress.DesignOf(pid)) || IsRoleCopy(pid);

    /// <summary>
    /// Whether an instance is not the first card of its character family. The client's team rule
    /// compares RoleGroup, so a different costume or star rung is a duplicate for this purpose too.
    /// </summary>
    private bool IsRoleCopy(int pid)
    {
        var family = _progress.RoleFamily(pid);
        return _progress.OwnedRoles.Where(other => _progress.RoleFamily(other) == family).Min() != pid;
    }

    /// <summary>
    /// Instances whose client-side half is withheld. A card granted while the guide is live never got
    /// its 561, and one that reached the client before the guide opened is taken back by
    /// <see cref="WithdrawHeldRoles"/>; either way the account owns it and the reward stays paid.
    /// </summary>
    private readonly HashSet<int> _heldRolePids = [];

    internal void ApplyRow(JsonElement row, List<SyncChannels.Reply> replies)
    {
        // A ctype=3 condition is the client's only server-visible report that it finished the step
        // locally, so the completion lands before any action the same row carries. An AVG whose
        // start row settles the step early (SettleStartedStep) leaves the client's own finish
        // report with nothing to announce: replay that step frame here so the district's
        // OnQuestStepStatusChange sees AllStepsCompleted *after* the scene has closed. That event
        // is what opens the 剧情 panel on the 7/7 report step (and the side-quest list with it).
        if (row.Flag("c_quest_enabled") && row.Number("c_quest_ctype") == 3)
        {
            var id = row.Number("c_quest_id");
            var step = row.Number("c_quest_step");
            if (_earlySettledQuestSteps.Remove((id, step)))
                replies.Add(QuestReply(QuestCompleteStep, id, step));
            // A search marker's c_quest names the parent step that puts it on the map, not the step
            // the scene completes: 130329 is gated on 303 step 2, while its finish row 130338 checks
            // 25224 step 1. Settling the gate there would push 303 past the step the player is still
            // playing (three of the four 蔡斯 points share it), and the client's finish row would
            // still be refused because 25224 was never settled. A scene row with no quest action of
            // its own therefore settles the step its finish row checks; a row that advances a quest
            // settles the step it names, as before.
            var sceneCheck = row.Flag("a_quest_enabled") ? null : FinishCheckOf(row);
            if (sceneCheck is { } check && (check.Id != id || check.Step != step))
            {
                if (_progress.Quests.TryGetValue(check.Id, out var handed) &&
                    handed.Status == QuestPending && handed.PendingStep == check.Step)
                {
                    _earlySettledQuestSteps.Add(check);
                    CompleteQuestStep(check.Id, check.Step, replies);
                }
            }
            else
            {
                CompleteQuestStep(id, step, replies);
            }
        }

        foreach (var group in ActionGroups)
            if (group.Apply is not null && row.Flag(group.Field)) group.Apply(this, row, replies);
        // A step declared in `settle_started` may be opened by an AVG row rather than by a quest
        // action of its own. Settle it when that row runs so the client's finish trigger, which
        // checks the step as completed, can be sent.
        if (EarlyMainlineData.SettleStartedFor(row.Number("id")) is { } declared &&
            _progress.Quests.TryGetValue(declared.Quest, out var declaredQuest) &&
            declaredQuest.Status == QuestPending && declaredQuest.PendingStep == declared.Step)
            CompleteQuestStep(declared.Quest, declared.Step, replies);
        // A quest that rests between story phases is settled through the dead step rather than
        // left pending on it. 451 has to read completed_step 3 / pending_step 0 after AVG 10317:
        // the client draws the journal's 3/4 from CompletedStep, and 402's qualify row 140293
        // checks CheckCompletedStep(451,3), which refuses a live pending step.
        if (EarlyMainlineData.WaitingStateFor(row.Number("id")) is { } waiting &&
            _progress.Quests.TryGetValue(waiting.Quest, out var resting) &&
            resting.Status == QuestPending && resting.CompletedStep < waiting.CompletedStep &&
            resting.PendingStep <= waiting.CompletedStep)
        {
            resting.CompletedStep = waiting.CompletedStep;
            resting.PendingStep = 0;
            resting.KilledMobs.Clear();
            replies.Add(QuestReply(QuestCompleteStep, resting.Id, waiting.CompletedStep));
            MarkWorldMapDirty(resting.Id, replies);
        }
        // A carousel the client owns fires on the trigger event it receives. A reward/action row
        // the server runs on the client's behalf (client_triggerable=false) has no such event, so
        // its banner (chapter start/end, role join, ...) would be lost. Push the same row back once.
        if (!row.Flag("client_triggerable") && row.Flag("a_carousel_enabled"))
            replies.Add(TriggerPush((uint)row.Number("id")));
        // 导力商店《原点》's panel action is the moment its 回路合成 lesson starts.
        if (row.Number("id") == OrbmentShopTrigger)
            replies.AddRange(RunTrigger(ShopTutorialStart));
        // Story city moves are declared in story-mainline.json (`city_transitions`), keyed by the
        // row whose playback completes them. Keeping the pair out of C# makes a new switch data,
        // and every switch goes through the one helper that persists + syncs + changes the scene.
        if (EarlyMainlineData.CityTransitionFor(row.Number("id")) is { } transition)
            MoveCity(transition.City, transition.Map, replies);
        // A story that crosses a border unlocks the destination before the client draws the world
        // map; the visited ledger is the only thing SubSceneWorld.InitWorldMapCity reads.
        if (EarlyMainlineData.CityUnlockFor(row.Number("id")) is { } unlock)
        {
            _progress.VisitedCities.Add(unlock.City);
            _progress.VisitedMaps.Add(unlock.Map);
            AddExplorationSync(replies);
        }
        // The map row that leaves the 3D scene for the world map. Chapter 1's step-4 guide action
        // (10002) is the row CN19 taps after AVG 10024; the generic action is gated on quest 201
        // step 4 so another quest's guide tap cannot pull the party out of its city.
        if (EarlyMainlineData.MapEntryFor(row.Number("id")) is { } entry && MapEntryHolds(entry))
            replies.Add(new(RpcChannels.S2C_PlayerExploration, SwitchMap,
                IntArgs: [(uint)entry.Map]));
    }

    /// <summary>
    /// Set when the batch changed a quest that owns a world-map marker. The client rebuilds its city
    /// icons only from InitWorldMapCity, which an exploration sync runs; the quest events it listens
    /// to cannot stand in for that rebuild: accept raises none, and the step/complete hooks patch
    /// icons from the old CompletedStep and ignore the marker window. The flag is consumed by
    /// <see cref="SealWorldMapSync"/> at the end of the batch.
    /// </summary>
    private bool _worldMapDirty;

    /// <summary>
    /// Records that this quest frame moves a world-map marker. Only quests that own a world_event
    /// row can move one; every other quest leaves the city icons as they were, and an unnecessary
    /// rebuild would also close panel_delegation's hand.
    /// </summary>
    private void MarkWorldMapDirty(int questId, List<SyncChannels.Reply> replies)
    {
        if (!EarlyMainlineData.HasWorldMarkers(questId)) return;
        _worldMapDirty = true;
        AddExplorationSync(replies);
    }

    /// <summary>
    /// Ends a reply batch: the world-map rebuild is placed where the client can still see the map. A
    /// nested call may already have appended it, but the step frames a caller adds afterwards would run
    /// the client's own icon hook and undo it, so the frame is re-positioned here.
    /// </summary>
    internal void SealWorldMapSync(List<SyncChannels.Reply> replies)
    {
        if (!_worldMapDirty && !replies.Any(IsWorldMapSync)) return;
        _worldMapDirty = false;
        AddExplorationSync(replies);
    }

    internal static bool IsWorldMapSync(SyncChannels.Reply reply) =>
        reply.Channel == RpcChannels.S2C_PlayerExploration && reply.Cmd == ExplorationSyncReplyCmd;

    /// <summary>
    /// One world-map refresh per batch. A quest action that starts a step and the same row's city
    /// unlock can both ask for one; the later call replaces the earlier frame so the client rebuilds
    /// once, from the payload that already carries the new visited ledger. It goes after the quest
    /// frames but before a scene switch: SwitchCity/SwitchMap read the city list this sync carries
    /// while changing the scene.
    /// </summary>
    private void AddExplorationSync(List<SyncChannels.Reply> replies)
    {
        replies.RemoveAll(IsWorldMapSync);
        replies.Insert(SyncInsertIndex(replies), ExplorationSyncReply());
    }

    /// <summary>
    /// The rebuild runs SubSceneWorld.InitWorldMapCity, which re-arms panel_world_info's return event
    /// and has no AVG guard, so a refresh that lands after the AVG opens raises the common 返回 button
    /// over the AVG's own 略过/自动播放. Ahead of the AVG the same frame is what the map already shows,
    /// and the client rebuilds again on its own when the AVG ends (SceneExploration event 112), so the
    /// step frames that follow the AVG are still reflected.
    /// </summary>
    private static int SyncInsertIndex(List<SyncChannels.Reply> replies)
    {
        var index = replies.Count;
        while (index > 0 && IsSceneSwitch(replies[index - 1])) index--;
        for (var i = 0; i < index; i++)
            if (OpensAvg(replies[i])) return i;
        return index;
    }

    private static bool IsSceneSwitch(SyncChannels.Reply reply) =>
        reply.Channel == RpcChannels.S2C_PlayerExploration && reply.Cmd is SwitchCity or SwitchMap;

    /// <summary>
    /// The frame that makes the client start a scene: an approved trigger whose row plays an AVG.
    /// Everything the client draws over the exploration map hangs behind this point in the batch.
    /// </summary>
    private static bool OpensAvg(SyncChannels.Reply reply) =>
        reply.Channel == RpcChannels.S2C_PlayerTrigger &&
        reply.Cmd == TriggerChannel.ReplyTrigger &&
        reply.IntArgs is [1u, var trigger] && PlaysAvg(trigger);

    /// <summary>
    /// True when the row's client half is a scene. Asked about the row directly -- the shape the client
    /// reaches for itself, where the approval ack is the frame that opens the scene -- this is the same
    /// test <see cref="OpensAvg"/> makes for a frame inside a batch.
    /// </summary>
    internal static bool PlaysAvg(uint triggerId) =>
        Triggers.TryGetValue((int)triggerId, out var row) && row.Flag("a_avg_enabled");

    private bool MapEntryHolds(EarlyMainlineData.MapEntry entry)
    {
        if (entry.Quest == 0) return true;
        return _progress.Quests.TryGetValue(entry.Quest, out var quest) &&
               quest.Status == QuestPending &&
               (quest.PendingStep == entry.Step ||
                   quest.PendingStep == 0 && quest.CompletedStep == entry.Step);
    }

    /// <summary>
    /// The step-4 guide row 10002 is a dead client trigger: approval plays AVG 29041, which the
    /// official recording never shows. Serve the map entry directly and let TriggerChannel answer
    /// the client request as a refusal, so the client's own AvgActionParser never fires.
    /// </summary>
    public bool TryWorldMapGuide(int triggerId, List<SyncChannels.Reply> replies)
    {
        lock (_progress)
        {
            if (EarlyMainlineData.MapEntryFor(triggerId) is not { } entry || !MapEntryHolds(entry))
                return false;
            replies.Add(new(RpcChannels.S2C_PlayerExploration, SwitchMap,
                IntArgs: [(uint)entry.Map]));
            return true;
        }
    }

    private bool ConditionsHold(JsonElement row) =>
        ConditionsHold(row, new HashSet<int>(), Triggers);

    private bool ConditionsHold(JsonElement row, HashSet<int> visiting,
        IReadOnlyDictionary<int, JsonElement> triggers) =>
        QuestHolds(row) && QuestMobHolds(row) &&
        LevelWindowHolds(_progress, row) && CurrencyHolds(_progress, row) &&
        ItemHolds(_progress, row) && TriggerConditionsHold(row, visiting, triggers);

    /// <summary>
    /// CheckTriggerCondition is a recursive gate, not a run journal: it asks whether the named rows'
    /// own condition lists hold (TriggerUtil.CheckAllConditions), with a row that has no conditions
    /// counting as true and a row the export does not have counting as false. A cycle is refused
    /// rather than recursed into.
    /// </summary>
    private bool TriggerConditionsHold(JsonElement row, HashSet<int> visiting,
        IReadOnlyDictionary<int, JsonElement> triggers)
    {
        if (!row.Flag("c_trigger_enabled")) return true;
        var ids = new[] { row.Number("c_trigger1_id"), row.Number("c_trigger2_id"), row.Number("c_trigger3_id") }
            .Where(id => id != 0).ToList();
        return row.Number("c_trigger_ctype") switch
        {
            1 => ids.All(id => TriggerConditionsHold(id, visiting, triggers)),
            2 => !ids.Any(id => TriggerConditionsHold(id, visiting, triggers)),
            3 => ids.Any(id => TriggerConditionsHold(id, visiting, triggers)),
            4 => !ids.All(id => TriggerConditionsHold(id, visiting, triggers)),
            _ => false,
        };
    }

    private bool TriggerConditionsHold(int id, HashSet<int> visiting,
        IReadOnlyDictionary<int, JsonElement> triggers)
    {
        if (!triggers.TryGetValue(id, out var row) || !visiting.Add(id)) return false;
        var holds = ConditionsHold(row, visiting, triggers);
        visiting.Remove(id);
        return holds;
    }

    private bool QuestHolds(JsonElement row)
    {
        if (!row.Flag("c_quest_enabled")) return true;
        var id = row.Number("c_quest_id");
        return row.Number("c_quest_ctype") switch
        {
            // status 2 is "offered": the player has not taken the quest yet.
            1 => row.Number("c_quest_status") switch
            {
                // Unstartable is derived from the quest's qualify row on the client. This server does
                // not model qualify state, so it reads false: a gate stays closed rather than opening
                // on a guess. The only shipped row that asks for it (90783) has no action.
                1 => false,
                2 => !_progress.Quests.ContainsKey(id),
                3 => _progress.Quests.TryGetValue(id, out var quest) && quest.Status == QuestPending,
                4 => IsQuestCompleted(id),
                _ => false,
            },
            // ctype 2 is CheckPendingStep: the live step has to be exactly this one.
            2 => IsQuestPendingAt(id, row.Number("c_quest_step")),
            // ctype 3 means the client completed this step itself. Match only the live or the
            // just-finished step; a later step must never be reached by guessing its trigger.
            3 => IsQuestStepTriggerReady(id, row.Number("c_quest_step")),
            // ctype 4 is CheckEverCompletedStep: a completed quest passes for any step, and a pending
            // one passes once that step lies at or behind the completed one.
            4 => IsQuestEverCompletedStep(id, row.Number("c_quest_step")),
            _ => false,
        };
    }

    private bool IsQuestEverCompletedStep(int id, int step) =>
        _progress.Quests.TryGetValue(id, out var quest) &&
        (quest.Status == QuestCompleted || quest.Status == QuestPending && step <= quest.CompletedStep);

    /// <summary>
    /// CheckQuestMobCondition asks the quest's own PendingStepData for the count, and that map only
    /// ever arrives through the server's UpdateStep push, so the ledger on the live pending step is
    /// the whole answer. A quest with no pending step reads QuestNullPendingStepData, whose count is
    /// always 0, and a mob slot of 0 never becomes a condition at all (CheckQuestConditionParser
    /// .cs:30-40).
    /// </summary>
    internal bool QuestMobHolds(JsonElement row)
    {
        if (!row.Flag("c_quest_mob_enabled")) return true;
        if (!_progress.Quests.TryGetValue(row.Number("c_quest_mob_quest_id"), out var quest) ||
            quest.PendingStep == 0)
            return false;
        return MobSlots(row).All(slot => quest.KilledMobs.GetValueOrDefault(slot.MobId) >= slot.Count);
    }

    private static IEnumerable<(int MobId, int Count)> MobSlots(JsonElement row) =>
        new[] { (row.Number("c_quest_mob1_id"), row.Number("c_quest_mob1_count")),
                (row.Number("c_quest_mob2_id"), row.Number("c_quest_mob2_count")),
                (row.Number("c_quest_mob3_id"), row.Number("c_quest_mob3_count")) }
            .Where(slot => slot.Item1 > 0);

    /// <summary>
    /// Scenes a settled hunt step owes the client, held until the settlement batch reaches its tail
    /// (see <see cref="PushStepAvgScenes"/>).
    /// </summary>
    private readonly List<uint> _pendingStepAvgScenes = [];

    /// <summary>
    /// Credits a cleared board to every pending step whose check row names one of its mobs. A mob is
    /// counted once per battle, in the same way the client's journal line reads one number per mob id:
    /// two of the same role on the board is one kill for the ledger.
    /// </summary>
    private void CreditKills(IReadOnlyList<int> mobIds, List<SyncChannels.Reply> replies)
    {
        // A win that lands after 06:00 must not feed yesterday's daily. The reset frames ride the
        // same batch as the battle settlement.
        replies.AddRange(DailyResetPushes());
        foreach (var quest in _progress.Quests.Values
                     .Where(q => q.Status == QuestPending && q.PendingStep > 0)
                     .OrderBy(q => q.Id))
        {
            if (StepCheckRow(quest) is not { } check || !check.Flag("c_quest_mob_enabled")) continue;
            CreditStepKills(quest, check, mobIds, replies);
        }
    }

    /// <summary>
    /// The step settles off its own ledger: the design table has no row that completes these quests --
    /// no gated row carries a quest action and no row names one in its condition slots -- so the ledger
    /// reaching its target is the only event that can settle the step.
    ///
    /// Settling the last step is not the same as closing the quest. The journal draws its 达成 button
    /// on a Pending quest whose steps are all complete, and that report (258) is what pays the row's
    /// trigger_on_reward. Auto-closing here made the 柏斯东街 side quest vanish from the panel the
    /// moment its board ended -- before the player could see 1/1 达成 or report it, and before
    /// 105's gate (10501 completed) could ever read the report's status change.
    /// </summary>
    private void CreditStepKills(PlayerProgress.QuestProgress quest, JsonElement check,
        IReadOnlyList<int> mobIds, List<SyncChannels.Reply> replies)
    {
        var wanted = MobSlots(check).Select(slot => slot.MobId).ToHashSet();
        if (!mobIds.Any(wanted.Contains)) return;
        foreach (var mobId in mobIds.Where(wanted.Contains).Distinct())
            quest.KilledMobs[mobId] = quest.KilledMobs.GetValueOrDefault(mobId) + 1;
        replies.Add(new SyncChannels.Reply(RpcChannels.S2C_PlayerQuest, QuestUpdateStep,
            IntArgs: [(uint)quest.Id], Json: [JsonSerializer.Serialize(PendingStepData(quest))]));
        if (!QuestMobHolds(check)) return;
        CompleteQuestStep(quest.Id, quest.PendingStep, replies);
        // The row that completes a 讨伐 daily carries the "cleared the hunt" scene as its own client
        // half: 17001 -> AVG 25901, 17002 -> 25902, ... one per area (20018/20019 reuse 25917). The
        // scene runs on the client from this push alone, but the push has to land after the frame
        // that closes the result panel, so the id waits for the tail of the settlement batch.
        if (check.Flag("a_avg_enabled") && check.Number("a_avg_id") != 0)
            _pendingStepAvgScenes.Add((uint)check.Number("id"));
    }

    /// <summary>
    /// The hunt scenes a settled step owes the client. A battle settlement calls this at its tail --
    /// after the result panel's frame -- because a scene opened while the battle scene still owns the
    /// screen is dropped; every path that credits kills drains it, so a queue can never leak into a
    /// later batch.
    /// </summary>
    internal void PushStepAvgScenes(List<SyncChannels.Reply> replies)
    {
        foreach (var trigger in _pendingStepAvgScenes)
            replies.Add(TriggerPush(trigger));
        _pendingStepAvgScenes.Clear();
    }

    /// <summary>
    /// The kill event on its own, for a caller that is not a battle settlement. No board this server can
    /// staff carries the mob the exported slice asks for (issue #13), so this is also the seam the
    /// ledger tests stand in for a win at.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> CreditKills(IReadOnlyList<int> mobIds)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            CreditKills(mobIds, replies);
            PushStepAvgScenes(replies);
            return replies;
        }
    }

    /// <summary>The same event aimed at one step and one gate row, for a threshold the slice does not ship.</summary>
    internal IReadOnlyList<SyncChannels.Reply> CreditStepKills(int questId, JsonElement check,
        IReadOnlyList<int> mobIds)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            if (_progress.Quests.TryGetValue(questId, out var quest) &&
                quest.Status == QuestPending && quest.PendingStep > 0)
                CreditStepKills(quest, check, mobIds, replies);
            return replies;
        }
    }

    /// <summary>
    /// The row that judges this quest's live step: quest.step_triggers_on_check[step-1], which the
    /// client reads through R_DesignQuestRow.GetStepTriggerOnCheck for the same display.
    /// </summary>
    private JsonElement? StepCheckRow(PlayerProgress.QuestProgress quest)
    {
        if (!Quests.TryGetValue(quest.Id, out var row) ||
            !row.TryGetProperty("step_triggers_on_check", out var steps) ||
            quest.PendingStep is < 1 or > 20 || quest.PendingStep > steps.GetArrayLength())
            return null;
        var id = steps[quest.PendingStep - 1].GetInt32();
        return id != 0 && Triggers.TryGetValue(id, out var check) ? check : null;
    }

    /// <summary>
    /// The account level window. CheckLevelLvConditionParser installs one condition per slot and only
    /// when that slot's type is non-zero, and all 847 shipped rows name LevelType Player -- the other
    /// three types are not unique levels the account owns, so a row asking for one fails closed here
    /// exactly as it does client-side when HasUniqueLevel is false.
    /// </summary>
    internal static bool LevelWindowHolds(PlayerProgress progress, JsonElement row) =>
        !row.Flag("c_level_lv_enabled") ||
        LevelSlotHolds(progress, row, "c_level_lv1") && LevelSlotHolds(progress, row, "c_level_lv2");

    private static bool LevelSlotHolds(PlayerProgress progress, JsonElement row, string slot)
    {
        if (row.Number($"{slot}_type") == 0) return true;
        return row.Number($"{slot}_type") == PlayerLevelType &&
               CompareHolds(row.Number($"{slot}_cmp"), progress.PlayerLevel, row.Number($"{slot}_val"));
    }

    /// <summary>
    /// CheckCurrencyCondition compares PlayerCurrency.Balance(Type) against the row's value. Every
    /// currency a shipped row names is one this account holds: 1 is Cash, 16 Mira, 32..38 the seven
    /// sepithia. A type outside that set has no balance to read, so the row is refused rather than
    /// played against an assumed zero.
    /// </summary>
    internal static bool CurrencyHolds(PlayerProgress progress, JsonElement row)
    {
        if (!row.Flag("c_curr_enabled")) return true;
        return HeldCurrency(progress, row.Number("c_curr_type")) is { } balance &&
               CompareHolds(row.Number("c_curr_cmp"), balance, row.Number("c_curr_val"));
    }

    /// <summary>The account's balance of a currency type, or null when this model does not carry it.</summary>
    internal static int? HeldCurrency(PlayerProgress progress, int type) => type switch
    {
        1 => progress.Cash,
        16 => progress.Mira,
        _ => progress.ExtraCurrencies.TryGetValue(type, out var amount) ? amount : null,
    };

    /// <summary>
    /// CheckItemCondition's bag-0 form, the only form the live daily commissions use. A bag number
    /// other than 0 is refused: the account stores one count per item id and has no bag dimension,
    /// so answering it would be a guess. Slots with no item id are not conditions at all, exactly
    /// as CheckItemConditionParser skips them.
    /// </summary>
    internal static bool ItemHolds(PlayerProgress progress, JsonElement row)
    {
        if (!row.Flag("c_item_enabled")) return true;
        for (var slot = 1; slot <= 3; slot++)
        {
            var id = row.Number($"c_item{slot}_id");
            if (id == 0) continue;
            if (row.Number($"c_item{slot}_backpack") != 0) return false;
            if (!CompareHolds(row.Number($"c_item{slot}_cmp"),
                    progress.Items.GetValueOrDefault(id), row.Number($"c_item{slot}_val")))
                return false;
        }
        return true;
    }

    /// <summary>BaseTriggerInfoParser's four comparison functions, indexed the way the table names them.</summary>
    private static bool CompareHolds(int cmp, int actual, int expected) => cmp switch
    {
        1 => actual >= expected,
        2 => actual < expected,
        3 => actual == expected,
        4 => actual != expected,
        _ => false,
    };

    private const int PlayerLevelType = 1;

    /// <summary>The server-owned part of the row is still to do for this account.</summary>
    private bool ActionsAreOutstanding(JsonElement row)
    {
        if (!row.Flag("a_quest_enabled")) return true;
        var id = row.Number("a_quest_id");
        _progress.Quests.TryGetValue(id, out var quest);
        return row.Number("a_quest_atype") switch
        {
            // An already-completed quest stays approved so a re-request is answered with nothing
            // rather than a rejection the story panels cannot recover from. atype 5
            // (CompleteSkipBattleQuest) closes the same quest and differs only in its name: the
            // client draws the S BREAK beat's closure from the win instead of the button.
            1 or 5 => quest?.Status == QuestCompleted ||
                 (quest?.Status == QuestPending && LastStepIsSettled(id, quest) && StoryAuthorized(id)),
            // Starting a quest must not happen twice. A start row that also plays a scene (the shop
            // hold quests 25101-25106 are auto-started, then their marker rows carry the AVG) stays
            // approved while the quest is pending: StartQuest is idempotent, and the scene is the
            // only way to advance the hold quest.
            2 => quest is null ||
                 (row.Flag("a_avg_enabled") && quest.Status == QuestPending),
            // Advancing settles the step the target replaces, so that one must be the live step.
            3 => quest?.Status == QuestPending && IsQuestStepTriggerReady(id, row.Number("a_quest_step") - 1),
            // Aborting is only meaningful while the quest is live; the entry lesson uses it to
            // clear the city copy when the player is already inside the orbment panel.
            4 => quest?.Status == QuestPending,
            _ => false,
        };
    }

    /// <summary>
    /// A fight the battle layer could actually take. ShowLoading makes the client send StartBattle
    /// immediately, and that request is only answered for a board this server has a cast for. Which
    /// quest the win settles is recorded by <see cref="ApplyBattle"/> when the row runs; mob_group has
    /// no member column, so a board outside the cast table -- the training five, and any future story
    /// fight -- is refused here rather than left to strand the client on a loading panel (#13). A board
    /// staffed from the live roster is refused on the second half of the same test: the cast exists,
    /// but the side this account fields cannot empty it, and the engine has no way to lose.
    /// </summary>
    private bool BattleIsStartable(JsonElement row) =>
        !row.Flag("a_battle_enable") || CastFor(row.Number("id"), row) is not null;

    private bool LastStepIsSettled(int id, PlayerProgress.QuestProgress quest)
    {
        var steps = QuestSteps(id);
        return quest.PendingStep == steps || quest.PendingStep == 0 && quest.CompletedStep >= steps;
    }

    /// <summary>
    /// A training quest is finished by the stage that owns it, never by the request alone: its ack
    /// row carries no conditions, so the win is only visible in the account's first-clear record.
    /// </summary>
    private bool StoryAuthorized(int questId)
    {
        if (!Quests.TryGetValue(questId, out var quest)) return false;
        if (quest.Number("type") != TrainingQuestType) return true;
        // The stage that owns the quest may sit in either book: 训练 (book 0) or 剧情戰役, which is
        // exported with the exploration rows because it shares their execution path.
        return Training.Values.Concat(ExplorationStages.Values)
            .Any(stage => stage.Number("quest") == questId &&
                          _progress.TrainingReward.ContainsKey(stage.Number("id")));
    }

    private static bool GiftIsModelled(int id) =>
        HasGift(id) && Gifts(id).EnumerateArray().All(entry => entry.Number("type") is 1 or 2 or 3);

    private void ApplyRoles(JsonElement row, List<SyncChannels.Reply> replies)
    {
        var ids = row.Numbers("a_role_id");
        var amounts = row.Numbers("a_role_amount");
        for (var slot = 0; slot < ids.Length && slot < amounts.Length; slot++)
            GrantRole(ids[slot], amounts[slot], replies, announceJoin: true);
    }

    // RoleCreateType.cs: 1 Normal, 2 GiftBox. A non-Normal 561 makes GlobalCarouselHandler draw
    // its notifier 6 card: the blue CharAcquired banner ("新角色加入" / 获得「{0}」), which is what a
    // giftbox role such as 7901 wants. A role with a specific role-join carousel row keeps Normal
    // and is announced by that row instead.
    private const int RoleCreateNormal = 1;
    private const int RoleCreateGiftBox = 2;

    /// <summary>
    /// Grants one or more copies and returns the first instance pid (0 when there was nothing to
    /// grant). A design the bag already holds takes a synthetic pid, so a caller that has to name
    /// the new instance -- the gacha result page's uid list -- must use this return, not the design id.
    /// </summary>
    private int GrantRole(int id, int amount, List<SyncChannels.Reply> replies,
        bool announceJoin = false, int createType = RoleCreateNormal)
    {
        if (id == 0 || amount <= 0) return 0;
        // 每月成就 9320 「获得100只咪西」 counts every acquisition, duplicates included -- the row
        // says 获得, not 图鉴, and a duplicate fed into another card still arrived.
        if (BattleTiming.NonRegular(id)) CreditMishy(amount);
        // A role row can be paid twice: the bag holds instances, not designs, and the 合成/喂号
        // flow spends them. Only a design the account did not have yet owes the story join banner.
        var firstDesign = !_progress.OwnsRole(id);
        var joinTrigger = EarlyMainlineData.RoleJoinTriggerFor(id);
        var revealType = firstDesign && joinTrigger is null ? createType : RoleCreateNormal;
        var firstPid = 0;
        for (var copy = 0; copy < amount; copy++)
        {
            var pid = _progress.AddRole(id);
            if (firstPid == 0) firstPid = pid;
            // A granted character arrives with the build its design row suggests, and the pushes have
            // to come in this order: the cells have to be in bag 8 before the orbment that names them
            // by sid is deserialized, and the role carries the same state for the read-only card.
            OrbmentState.Create(_progress, pid);
            EquipmentState.EnsureRole(_progress, pid);
            if (RosterHeld(pid))
            {
                _heldRolePids.Add(pid);
                continue;
            }
            AddRoleArrival(pid, replies, revealType);
        }
        if (!announceJoin || !firstDesign) return firstPid;
        // The join banner is drawn over the roster, so a role that can enter a team moves the team
        // order in the same batch. A story join also changes the account's own team from this point
        // on -- without the 514 the client keeps the pre-join rows until the next login.
        if (!BattleTiming.NonRegular(id) && !FormationGuidePending)
        {
            AddTeamMember(_progress.PidOf(id));
            if (_cityEntered) replies.Add(TeamOrderReply());
            else _teamOrderPending = true;
        }
        if (joinTrigger is not { } trigger) return firstPid;
        // The video shows the banner on the city frame, not on the 561. Before the first city switch
        // it waits for EnterStartingCity; a later story join already has a city to show it in.
        if (_cityEntered) replies.Add(TriggerPush((uint)trigger));
        else _roleJoinPending.Add(trigger);
        return firstPid;
    }

    /// <summary>
    /// The frames a character's arrival owes the client. The reveal that ends the 编成 guide sends them
    /// too: the card, its Level frame, the bag cells its orbment was created with, and the orbment
    /// record that names those cells.
    /// </summary>
    private void AddRoleArrival(int pid, List<SyncChannels.Reply> replies, int createType)
    {
        var (orbment, quartz) = OrbmentState.CardArrays(_progress, pid);
        var (equipment, equipmentLevels) = EquipmentState.InnateArrays(_progress, pid);
        replies.Add(new(RpcChannels.S2C_PlayerRole, 561, IntArgs: [(uint)createType],
            Json: [StarterData.RoleUpdateFor(
                pid, orbment, quartz, equipment, equipmentLevels,
                EquipmentState.WornItemsJson(_progress, pid), _progress.RoleLevel(pid),
                designOf: _progress.DesignOf, behavior: RoleBehaviorFor(pid),
                kizuna: RoleStats.KizunaCardOf(_progress, pid))]));
        // The Level frame arrives with the character: HandleUpdateCmd drops an update for a uid the
        // client has no frame for, so a granted role that never got its 514 could never be shown
        // trained again in this session.
        replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelCreate,
            Json: [JsonSerializer.Serialize(RoleLevelFrame(pid))]));
        // OrbmentState.Create puts a layout's default quartz into bag 8, and RoleData's arrays name
        // those cells by sid, so the bag push has to precede the orbment record.
        replies.Add(BackpackReply());
        if (OrbmentCreateFor(pid) is { } create) replies.Add(create);
    }

    /// <summary>
    /// Every 非正规 card the guide held back, handed over now. Their rewards were paid when the rows
    /// ran; only the client-facing half waited for the drag (issue #42).
    /// </summary>
    private void RevealHeldRoles(List<SyncChannels.Reply> replies)
    {
        foreach (var pid in _progress.OwnedRoles
                     .Where(GuideHeld).OrderBy(pid => pid))
            AddRoleArrival(pid, replies, RoleCreateNormal);
        _heldRolePids.Clear();
    }

    /// <summary>
    /// Takes the 非正规 cards off the client roster the moment the 编成 guide opens. A card that
    /// reached the client before the guide -- the recruit's own 咪西, the guild report's giftbox --
    /// would otherwise be the crew list's head card at its fixed LV30, and the hand would rest on a
    /// card EditTeamRule refuses (#42, #85). The 562/515 pair is what 解雇 sends for a card that is
    /// leaving; the account keeps the instance, so the completion push can hand it back.
    /// </summary>
    private void WithdrawHeldRoles(List<SyncChannels.Reply> replies)
    {
        foreach (var pid in _progress.OwnedRoles
                     .Where(GuideHeld).OrderBy(pid => pid))
        {
            // A card granted while the guide was starting never reached the client, so it owes no
            // removal frame -- only the reveal that ends the guide.
            if (!_heldRolePids.Add(pid)) continue;
            replies.Add(new(RpcChannels.S2C_PlayerRole, RoleRemove, Json: [$"[{pid}]"]));
            replies.Add(new(RpcChannels.S2C_PlayerLevel, LevelRemove, Json: [pid.ToString()]));
        }
    }

    /// <summary>The active team's row EditTeam 514 reads; see <see cref="TeamRoster"/> for what it names.</summary>
    private SyncChannels.Reply TeamOrderReply() =>
        new(RpcChannels.S2C_PlayerRole, RoleEditTeam, IntArgs: [(uint)_progress.TeamSelect],
            Json: [JsonSerializer.Serialize(TeamRowsFor(_progress.TeamSelect))]);

    private void ApplyCurrency(int type, int amount, List<SyncChannels.Reply> replies)
    {
        AddCurrency(type, amount);
        replies.Add(CurrencyReply(type));
    }

    private void ApplyEnergy(int delta, List<SyncChannels.Reply> replies)
    {
        // Energy.SetEnergy clamps to the row's cap_max, not to the display cap, because every shipped
        // energy row is exceedable. A +50 claim taken at 40/40 therefore lands on 90 instead of
        // silently vanishing against the display cap.
        var action = EnergyTables.ActionRow;
        _progress.ActionAp = Math.Clamp(BankActionPool() + delta, 0, action.ClampMax);
        replies.Add(new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
            Json: [JsonSerializer.Serialize(ActionEnergyFrame())]));
    }

    private void ApplyItems(JsonElement row, List<SyncChannels.Reply> replies)
    {
        var granted = false;
        for (var slot = 1; slot <= 5; slot++)
        {
            var (id, amount) = (row.Number($"a_item{slot}_id"), row.Number($"a_item{slot}_val"));
            if (id == 0 || amount == 0) continue;
            AddItem(id, amount);
            granted = true;
        }
        if (granted) replies.Add(BackpackReply());
    }

    private void ApplyExperience(JsonElement row, List<SyncChannels.Reply> replies)
    {
        var types = row.Numbers("a_level_xp_types");
        var values = row.Numbers("a_level_xp_vals");
        var granted = false;
        var leveled = false;
        for (var slot = 0; slot < types.Length && slot < values.Length; slot++)
        {
            if (types[slot] != 1 || values[slot] == 0) continue;
            leveled |= GrantPlayerXp(values[slot]);
            granted = true;
        }
        if (granted) replies.Add(LevelReply());
        if (leveled) replies.Add(ActionEnergyUpdate());
    }

    /// <summary>Giftbox entry types: 1 currency, 2 item, 3 role.</summary>
    private void ApplyGiftbox(int id, List<SyncChannels.Reply> replies)
    {
        if (HasGift(id)) ApplyGiftEntries(Gifts(id).EnumerateArray(), replies);
    }

    /// <summary>
    /// A completed quest's data-declared follow-up: its box is paid once per account, the pages it
    /// opens are queued as 528 the first time, and the next guide quest starts with the step the
    /// client's own overlay gates read as completed. The login repair calls this with announce:false:
    /// the state is restored, but a popup is not replayed on every session.
    /// </summary>
    private void ApplyQuestFollowUp(int questId, List<SyncChannels.Reply> replies, bool announce)
    {
        if (EarlyMainlineData.FollowUpForQuest(questId) is not { } followUp) return;
        foreach (var box in followUp.Giftboxes)
        {
            // Gift ids are positive, so the negated id is a collision-free one-payment marker in
            // the same persisted set the one-shot trigger rows use.
            if (!_progress.SettledTriggers.Add(-box)) continue;
            ApplyGiftbox(box, replies);
        }
        foreach (var page in followUp.Tutorials)
        {
            if (!_progress.SeenTutorials.Add(page)) continue;
            if (announce)
                replies.Add(new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [(uint)page]));
        }
        foreach (var started in followUp.Starts)
        {
            if (!_progress.Quests.ContainsKey(started)) StartQuest(started, replies);
            if (!_progress.Quests.TryGetValue(started, out var guide)) continue;
            foreach (var step in followUp.SettleSteps)
            {
                if (guide.Status != QuestPending || guide.PendingStep != step) continue;
                CompleteQuestStep(started, step, replies);
            }
        }
    }

    /// <summary>
    /// The carousel row a master-quartz item's acquisition banner lives in, or 0. Detection is the
    /// item's own design class (quartz type 1), never a story trigger: any core circuit handed out
    /// by a quest, mail, shop or event gets a banner, even one this slice's story has never reached.
    /// The named notifier is used where the prefab has one; everything else falls back to the
    /// generic notifier 26 「获得新核心回路」.
    /// </summary>
    private static int MasterQuartzBanner(int itemId)
    {
        if (OrbmentTables.QuartzForItem(itemId) is not { type: OrbmentTables.QuartzTypeMaster })
            return 0;
        return itemId == 91500 ? 1000061 : 1000066; // 力量/フォース is notifier 21
    }

    /// <summary>
    /// The shared payout for a giftbox, whatever table carried it: trigger rows and the login bonus
    /// mails both hand their entries to this one switch, so a currency/item/role lands the same way.
    /// </summary>
    private void ApplyGiftEntries(IEnumerable<JsonElement> entries, List<SyncChannels.Reply> replies)
    {
        var items = false;
        foreach (var entry in entries)
            ApplyGiftEntry(entry.Number("type"), entry.Number("id"), entry.Number("amount"),
                replies, ref items);
        if (items) replies.Add(BackpackReply());
    }

    /// <summary>
    /// One giftbox entry: 1 currency, 2 item, 3 role. The item flag rides across entries because a
    /// box with several item rows is still one 145 push at the end.
    /// </summary>
    private void ApplyGiftEntry(int type, int target, int amount,
        List<SyncChannels.Reply> replies, ref bool items)
    {
        switch (type)
        {
            case 1:
                AddCurrency(target, amount);
                replies.Add(CurrencyReply(target));
                break;
            case 2:
                AddItem(target, amount);
                items = true;
                break;
            case 3:
                GrantRole(target, amount, replies, announceJoin: true, createType: RoleCreateGiftBox);
                break;
        }
    }

    private void ApplyQuestAction(JsonElement row, List<SyncChannels.Reply> replies)
    {
        // One click on 一键领取 sends this row and the achievement channel's RewardAll. Closing the
        // manual's tutorial here would light the 交流 hand (9009) before that reply is handled, and the
        // two requests do not arrive in a fixed order; the official build shows the reward report
        // first and the hand after (CN03 5:33-5:35), so the close rides the achievement reply
        // instead (CompleteManualTutorialAfterClaim).
        if (row.Number("id") == ManualClaimTrigger) return;

        var id = row.Number("a_quest_id");
        var step = row.Number("a_quest_step");
        switch (row.Number("a_quest_atype"))
        {
            // 5 is CompleteSkipBattleQuest: the same closure under the name a fight uses.
            case 1 or 5:
                CompleteQuest(id, replies);
                // 95169 closes the cabin book; the room hints (9025/9026/9027) open next, gated by
                // the ship rank each room's shelf row asks for.
                if (id == 9016) ArmAirshipRoomTutorials(replies);
                // The orbment lesson is one chain: closing the arts-list tip moves the guide to the
                // character switch (9076), the switch restarts the equip lesson 98505 aborted at
                // the 导力器 click, and finishing the equip opens the upgrade lesson (9020).
                if (id == ArtsGuideQuest) replies.AddRange(RunTrigger(CharacterSwitchGuideStart));
                if (id == CharacterSwitchGuideQuest)
                {
                    replies.AddRange(RunTrigger(OrbmentGuideStart));
                    ArmOrbmentLesson(replies);
                }
                if (id == OrbmentGuideQuest) replies.AddRange(RunTrigger(QuartzUpgradeGuideStart));
                // 9020 closes -> 9017 Mira recruit; the draw opens 9005's result 返回 hand. The
                // equipment lesson waits for the gacha hall to close (StartGuideAfterGachaPanel).
                if (id == QuartzUpgradeGuideQuest) replies.AddRange(RunTrigger(RecruitGuideStart));
                if (id == RecruitGuideQuest) replies.AddRange(StartRecruitGuide());
                // 9051 closes -> 9014 proficiency, with its copper grant.
                if (id == EquipmentTutorialQuest)
                {
                    replies.AddRange(RunTrigger(EquipmentGuideStart));
                    if (Triggers.ContainsKey(EquipmentGuideMatGift) &&
                        _progress.SettledTriggers.Add(EquipmentGuideMatGift))
                        replies.AddRange(RunTrigger(EquipmentGuideMatGift));
                }
                // 9014 closes -> 9080, the 活动事件/连续接战 guide; 95809 is the event-grid button's
                // own completion row, so the quest only needs to be started and armed here.
                if (id == EquipmentGuideQuest) replies.AddRange(RunTrigger(ContinuousBattleGuideStart));
                // The 连续接战 click opens panel_quickbattle, and the 大乱斗 teaser rides on top of it.
                if (id == ContinuousBattleGuideQuest) replies.AddRange(PushRumblePreviewTutorial());
                // The city-button chain is in story-mainline.json (`map_tutorials`). This one call
                // opens the next step when its predecessor closes (101 -> 9072 -> 9073), and arms
                // the step the client's own completion trigger is gated on.
                replies.AddRange(StartMapTutorial());
                break;
            case 2:
                StartQuest(id, replies);
                // Every orbment lesson starts on an arming step whose "completed" gate is what the
                // client reads to show the next hand (90191 even toggles Button_Orbment). There is
                // no click of its own, so the step is armed as the quest starts.
                if (IsArmedGuide(id)) ArmOrbmentLesson(replies);
                // 9020's 强化 page consumes 耀晶片粉末I; the lesson's own material row pays three.
                if (id == QuartzUpgradeGuideQuest &&
                    Triggers.ContainsKey(QuartzUpgradeMatGift) &&
                    _progress.SettledTriggers.Add(QuartzUpgradeMatGift))
                    replies.AddRange(RunTrigger(QuartzUpgradeMatGift));
                // The row that opens the naming beat is the 交流 click itself, and the tab's 95092
                // is only triggerable once step 1 reads completed (see SettleNamingStep).
                SettleNamingStep(id, replies);
                break;
            case 3:
                // Reaching a step settles the one it replaces, but only while it is still pending.
                if (step > 1) CompleteQuestStep(id, step - 1, replies);
                StartQuestStep(id, step, replies);
                // The orbment lessons' steps have no objective beyond the click that opened them.
                // Their client gates are CheckCompletedStep of the new step (90122/90123/...), which
                // needs pending_step 0, so the step is settled in the same batch and the next hand
                // appears -- the same contract SettleNamingStep uses.
                if (IsOrbmentLesson(id))
                {
                    CompleteQuestStep(id, step, replies);
                    // The sub-panel's hand lives on TriggerTogglable, which only re-checks on the
                    // condition-change event CompleteStep raises. A duplicate frame keeps that
                    // event from being lost while the panel is animating into place.
                    replies.Add(QuestReply(QuestCompleteStep, id, step));
                }
                SettleStartedStep(row, id, step, replies);
                // The naming beat's steps carry no objective beyond the click that opened them, and
                // its next click is gated on this step reading completed (see SettleNamingStep).
                SettleNamingStep(id, replies);
                // A story-gated tutorial opens on the step it annotates (102 step 7 -> 9003).
                // The narrower entry point is intentional: StartMapTutorial's exam repairs must not
                // run in the middle of the exam's own step chain.
                StartStoryGatedMapTutorials(replies);
                break;
            // 4 is AbortQuest. 98505 carries it for the orbment entry lesson: the city bubble and
            // the 所持物 hand belong to 9012, but once the player is inside panel_orbment that copy
            // would stack its 200003898 bubble and _ObjMS1 hand on the 9019 arts-list lesson. The
            // equip lesson is restarted by 95121 after 9076 (the character switch) closes. Only a
            // copy that has not reached the switch is abortable; a second 导力器 click during the
            // equip phase must not delete the live lesson.
            case 4:
                if (id == OrbmentGuideQuest && IsQuestCompleted(CharacterSwitchGuideQuest)) break;
                if (_progress.Quests.Remove(id))
                {
                    replies.Add(QuestReply(QuestAbort, id));
                    MarkWorldMapDirty(id, replies);
                }
                break;
        }
    }

    /// <summary>
    /// A step whose scene is delivered by the row that opens it is settled as it opens. 110327 starts
    /// step 2 and plays AVG 10007 in the same row; when playback ends the client asks for 110329,
    /// which checks step 2 as completed -- CheckQuestCondition.cs:75 wants pending==0, and nothing
    /// the client sends in between reports the step. Without this the client refuses its own finish
    /// row (`Trigger ID 110329 is not triggerable`) and the chain dies at 2/6.
    ///
    /// The last step has the same problem from the other end: 110335 opens step 6 of quest 103 and no
    /// row in the table ever names step 6 again, so reaching it has to settle the step at once --
    /// otherwise the client never reports AllStepsCompleted and the delegation panel never grows its
    /// 回報 button (UIGuildQuestButton.cs:94). Settling the step is as far as this goes: the video
    /// shows 6/6 only in the detail panel, and the reward batch lands when the report is confirmed
    /// (CN05 0:28:24--27), which is the client's own 258 request, not this row.
    /// </summary>
    private void SettleStartedStep(JsonElement row, int id, int step, List<SyncChannels.Reply> replies)
    {
        // A data-declared step the client never reports and the next phase's rows still gate on
        // CheckCompletedStep (quest 156's six shop rows). Settle it as it opens.
        if (EarlyMainlineData.SettleStartedFor(row.Number("id")) is { } declared &&
            declared.Quest == id && declared.Step == step)
        {
            CompleteQuestStep(id, step, replies);
            return;
        }
        var checkedLater = Triggers.Values.Any(t => t.Flag("c_quest_enabled") &&
            t.Number("c_quest_ctype") == 3 && t.Number("c_quest_id") == id &&
            t.Number("c_quest_step") == step);
        if (!checkedLater)
        {
            if (step != QuestSteps(id)) return;
            CompleteQuestStep(id, step, replies);
            return;
        }
        if (row.Flag("a_avg_enabled") && FinishRowChecksStep(row, id, step))
        {
            _earlySettledQuestSteps.Add((id, step));
            CompleteQuestStep(id, step, replies);
        }
    }

    /// <summary>The row the client is handed when this row's AVG ends, if it asks for step completion.</summary>
    private bool FinishRowChecksStep(JsonElement row, int id, int step)
    {
        if (!AvgScripts.TryGetValue(row.Number("a_avg_id"), out var script)) return false;
        if (!Triggers.TryGetValue(script.Number("trigger_on_finish"), out var finish)) return false;
        return finish.Flag("c_quest_enabled") && finish.Number("c_quest_ctype") == 3 &&
               finish.Number("c_quest_id") == id && finish.Number("c_quest_step") == step;
    }

    /// <summary>
    /// The design's silent step transition: the atype-3 row that opens <paramref name="step"/> while
    /// the quest still stands on the one before it. A step whose scene reports its own advance names
    /// this row as the scene's finish, so nothing else ever asks for it -- which is exactly why a
    /// chain interrupted by a board has to apply it here.
    /// </summary>
    private JsonElement? AdvanceRowInto(int questId, int step)
    {
        var openers = Triggers.Values
            .Where(row => row.Flag("client_triggerable") && row.Flag("a_quest_enabled") &&
                          row.Number("a_quest_atype") == 3 && row.Number("a_quest_id") == questId &&
                          row.Number("a_quest_step") == step)
            .OrderBy(row => row.Number("id"))
            .ToList();
        // The design usually states its prerequisite; prefer that row when a step has more than one.
        foreach (var row in openers)
            if (row.Flag("c_quest_enabled") && row.Number("c_quest_ctype") == 3 &&
                row.Number("c_quest_id") == questId && row.Number("c_quest_step") == step - 1)
                return row;
        // A few rows ship with the condition switched off (611's 161139 opens step 7 with no gate at
        // all). The caller holds the same guard either way -- quest standing on step-1 completed with
        // nothing pending -- so an ungated opener means the same transition with the state check
        // left to the server instead of the row.
        return openers.FirstOrDefault(row => !row.Flag("c_quest_enabled"));
    }

    /// <summary>
    /// A board can stand between two scenes of one step chain. The row a win hands over is the twin
    /// that settles the step its scene belongs to, but that step was never opened: the previous
    /// scene was the twin of the step before, and it closed that step while it played. The advance
    /// row is the only thing that opens the next one, and after a fight nobody sends it.
    ///
    /// Without it the twin is refused (pending 0, one step short), the client plays the next scene
    /// anyway because the server pushed it, and the chain dies on a finish row the client will not
    /// send -- 665's 166541 checks step 5 as completed and threw `not triggerable`, leaving the
    /// AvgTrigger loading up after the last scene.
    /// </summary>
    private void OpenStepBehindFollowUp(int followUp, List<SyncChannels.Reply> replies)
    {
        if (!Triggers.TryGetValue(followUp, out var row)) return;
        if (!row.Flag("c_quest_enabled") || row.Number("c_quest_ctype") != 3) return;
        var questId = row.Number("c_quest_id");
        var step = row.Number("c_quest_step");
        if (step <= 1) return;
        if (!_progress.Quests.TryGetValue(questId, out var quest) || quest.Status != QuestPending ||
            quest.PendingStep != 0 || quest.CompletedStep != step - 1)
            return;
        if (AdvanceRowInto(questId, step) is not { } advance) return;
        ApplyRow(advance, replies);
    }

    /// <summary>The completed-step check this row's AVG finish row carries, if it has one.</summary>
    private (int Id, int Step)? FinishCheckOf(JsonElement row)
    {
        if (!row.Flag("a_avg_enabled")) return null;
        if (!AvgScripts.TryGetValue(row.Number("a_avg_id"), out var script)) return null;
        if (!Triggers.TryGetValue(script.Number("trigger_on_finish"), out var finish)) return null;
        if (!finish.Flag("c_quest_enabled") || finish.Number("c_quest_ctype") != 3) return null;
        return (finish.Number("c_quest_id"), finish.Number("c_quest_step"));
    }

    internal void StartQuest(int id, List<SyncChannels.Reply> replies)
    {
        // A Startable row means the panel may draw 接受; it is not a quest in hand, so the accept
        // replaces it in place instead of behaving as a repeat start.
        if (_progress.Quests.TryGetValue(id, out var existing) && existing.Status != QuestStartable) return;
        // The guide's hand rests on the crew list's head card, and EditTeamRule refuses a card that is
        // already in the team, so the roster has to be staged before the quest frame makes 90101 live.
        // A 非正规 card that reached the client earlier (the recruit's 咪西, the guild report's
        // giftbox) is taken back here rather than only being withheld from later grants (#42, #85).
        if (id == FormationGuideQuest) WithdrawHeldRoles(replies);
        var quest = GetOrCreateQuest(id);
        quest.Status = QuestPending;
        quest.CompletedStep = 0;
        quest.PendingStep = 1;
        quest.KilledMobs.Clear();
        replies.Add(QuestReply(QuestStart, id));
        MarkWorldMapDirty(id, replies);
        // A hand-out declared against step 1 opens with the quest. The accept assigns PendingStep=1
        // itself instead of going through StartQuestStep, so 205's optional search markers
        // (25114/25115) would otherwise wait for the next login repair before they are drawn.
        foreach (var entry in EarlyMainlineData.StoryEntriesAtStep(id, 1))
            StartQuest(entry.Quest, replies);
        // The 编成 guide's hand rests on the crew list's head card, and EditTeamRule refuses a card
        // that is already in the team. The account's team is a server-side derivation rather than a
        // board the player built yet, so the guide opens with it empty: the head card is then one the
        // drag accepts, and the row is restored when the step settles (#42).
        if (id == FormationGuideQuest) replies.Add(TeamOrderReply());
    }

    internal void StartQuestStep(int id, int step, List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending ||
            quest.PendingStep == step)
            return;
        // A step-scoped hand-out lives exactly as long as its step. The client keeps drawing a
        // marker for a type-32 tutorial quest that is still Pending, so an unvisited search point
        // would otherwise stay on the map for the rest of the chapter (CN28: 205's 空港 marker is
        // gone once 20056 advances to step 2, without AVG 20058 ever playing).
        for (var earlier = 1; earlier < step; earlier++)
            CloseStepHandOuts(id, earlier, replies);
        quest.PendingStep = step;
        // The ledger belongs to one step: PlayerQuest.cs:390 replaces the whole map on every UpdateStep,
        // and HandleCompleteStepCmd drops it, so a new step always starts at 0.
        quest.KilledMobs.Clear();
        replies.Add(QuestReply(QuestStartStep, id, step));
        // SubSceneWorld only rebuilds its city markers from InitWorldMapCity, which is driven by an
        // exploration sync (SyncWorldMapData). Its own hooks cannot stand in for it: the accept
        // raises no quest event at all, and the step/complete hooks patch icons from the old
        // CompletedStep and ignore the marker window (452's ベルガルド门 stayed open at 3/3).
        MarkWorldMapDirty(id, replies);
        // A hand-out declared against this step opens with it. 空港's token quest 26001 is the one
        // such entry: 105 step 5 is the return to Crossbell, and the marker has to be standing when
        // the district reloads, or the 选择地点 list only offers the main quest (CN10 0:08).
        foreach (var entry in EarlyMainlineData.StoryEntriesAtStep(id, step))
            StartQuest(entry.Quest, replies);
    }

    private void CompleteQuestStep(int id, int step, List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending ||
            quest.PendingStep != step)
            return;
        quest.CompletedStep = step;
        quest.PendingStep = 0;
        quest.KilledMobs.Clear();
        replies.Add(QuestReply(QuestCompleteStep, id, step));
    }

    private void CloseStepHandOuts(int parent, int step, List<SyncChannels.Reply> replies)
    {
        foreach (var entry in EarlyMainlineData.StoryEntriesAtStep(parent, step))
            CloseStepHandOut(entry.Quest, replies);
    }

    /// <summary>
    /// Closes a step-scoped hand-out the parent has left. These type-32 quests are only a map
    /// marker: their own AVG finish row settles the last step, and a marker the player never
    /// visited closes as Completed instead, which hides it for every window shape.
    /// </summary>
    private void CloseStepHandOut(int id, List<SyncChannels.Reply> replies)
    {
        // The 空港 token 26001 is a permanent hub marker, not a search point: it forwards taps to
        // whichever quest is standing at the airport and must survive its parent's step.
        if (!EarlyMainlineData.IsSearchMarkerQuest(id)) return;
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending) return;
        var steps = QuestSteps(id);
        // A visited marker already sits on its last step; leave that shape alone.
        if (steps > 0 && quest.PendingStep == 0 && quest.CompletedStep >= steps) return;
        if (quest.PendingStep != 0) CompleteQuestStep(id, quest.PendingStep, replies);
        quest.Status = QuestCompleted;
        quest.PendingStep = 0;
        quest.CompletedStep = Math.Max(quest.CompletedStep, steps);
        replies.Add(QuestReply(QuestComplete, id));
        MarkWorldMapDirty(id, replies);
    }

    /// <summary>
    /// Closes a quest and pays whatever its `trigger_on_reward` row holds. A caller that already paid
    /// the same box on its own (the training first-clear path) passes payReward:false; the battle
    /// path passes pushReward:false because it answers with one consolidated resource batch.
    /// </summary>
    internal void CompleteQuest(int id, List<SyncChannels.Reply> replies, bool pushReward = true,
        bool payReward = true)
    {
        if (!_progress.Quests.TryGetValue(id, out var quest) || quest.Status != QuestPending) return;
        var steps = QuestSteps(id);
        if (steps > 0 && quest.PendingStep != 0 && quest.PendingStep != steps) return;
        if (quest.PendingStep == steps) CompleteQuestStep(id, steps, replies);
        quest.Status = QuestCompleted;
        quest.PendingStep = 0;
        quest.CompletedStep = Math.Max(quest.CompletedStep, steps);
        // 每周成就 9241 counts the daily commissions that close inside its window.
        if (EarlyMainlineData.IsDailyQuest(id)) CreditDailyQuestCompleted();
        replies.Add(QuestReply(QuestComplete, id));
        MarkWorldMapDirty(id, replies);
        // The story is over, so the search markers its earlier steps handed out close too.
        for (var step = 1; step <= steps; step++)
            CloseStepHandOuts(id, step, replies);
        MarkAchievementsDirty();
        QueueQuestNotifications(id, replies);
        // 252's report is the airship upgrade guide's opening beat: 9025 must be pending before the
        // player opens 船内管理, or the 90251 bubble and the bridge's 下一步 target never light.
        if (id == 252) ArmAirshipRoomTutorials(replies);
        // A completion can owe a client-owned trigger row (the 剧情支援招募 notifier carousel) and
        // a manual page unlock (说明 全灭 - 使用道具). Neither has a quest action, so both are
        // declared in the story export and pushed here once.
        foreach (var trigger in EarlyMainlineData.PushesForQuest(id))
        {
            if (!_progress.SettledTriggers.Add(trigger)) continue;
            if (CanRunTrigger((uint)trigger)) replies.Add(TriggerPush((uint)trigger));
        }
        var tutorialUnlocked = false;
        foreach (var page in EarlyMainlineData.TutorialUnlocksForQuest(id))
            tutorialUnlocked |= _progress.SeenTutorials.Add(page);
        if (tutorialUnlocked)
            replies.Add(new(RpcChannels.S2C_PlayerGeneral, GeneralSyncReply,
                Json: [GeneralSyncData()]));
        if (id == FormationGuideQuest)
        {
            // The drag the guide asked for is done, so the roster it held back can arrive and the
            // account's own team row replaces the empty one the step opened with.
            RevealHeldRoles(replies);
            replies.Add(TeamOrderReply());
        }
        // The sign-in stays dark while the opening story is on screen, and the client only re-reads the
        // flag on a sync it did not ask for, so the frame that opens the door rides with this closing.
        if (id == PrologueQuest) replies.Add(LoginBonusSyncPush());

        // A quest the package never hands out opens when the one before it closes; see OpenStoryFrontier
        // for why the browse row is the only statement of that order. The chain quests are offered
        // (Startable) rather than started, so the journal draws 接受; the batch carries the refreshed
        // quest dictionary.
        OfferStoryQuests(id, replies);

        // A story-gated map tutorial closes with the quest it annotates (9003 is Michel's report
        // hint, and quest 102's report is what clears it).
        foreach (var step in EarlyMainlineData.MapTutorials)
        {
            if (!step.Enabled || step.CompleteWhen != id || step.Quest == id) continue;
            if (_progress.Quests.TryGetValue(step.Quest, out var tutorial) &&
                tutorial.Status == QuestPending)
                CloseMapTutorial(step, tutorial, replies);
        }

        var reward = Quests.TryGetValue(id, out var row) ? row.Number("trigger_on_reward") : 0;
        if (reward != 0 && payReward)
            ApplyRows(EffectRows(reward), pushReward ? replies : new List<SyncChannels.Reply>());
        // Distinguishes a real waterway clear from the old chapter-1 gate filler on later logins.
        if (id == WaterwayQuest) _progress.SettledTriggers.Add(WaterwayQuestMarker);
        ApplyQuestFollowUp(id, replies, announce: true);
        // Every exploration-area unlock adds its chapter to the training book; trigger 502 is the
        // shipped client-owned sysmsg row 2831 announcing that. 10501-10517 are the area quests.
        if (IsAreaUnlockQuest(id) &&
            _progress.SettledTriggers.Add(AreaRecollectMarkerBase - id))
            replies.Add(TriggerPush(AreaRecollectSysMsg));
        if (id == FraudQuest) AfterFraudQuestCompleted(replies);
        if (id == 201) StartAirshipTutorial(replies);
    }

    /// <summary>
    /// Quest 201 hands the party the 恩塞尔号; the next beat is the airship tutorial quest 9016.
    /// Its 95161 start row is server-only (it was previously seeded as a gate filler, which is why
    /// the whole cabin/Management guide chain never appeared).
    /// </summary>
    private void StartAirshipTutorial(List<SyncChannels.Reply> replies)
    {
        // 201 is the hand-off, so this is the first frame that can carry the starter cabins. Send it
        // now, not on the later bridge upgrade: the client's airship scene copies UnLockList when it
        // is created, and a sync after that replaces the dictionary without repainting the gates.
        replies.AddRange(SyncAirship());
        if (_progress.Quests.TryGetValue(9016, out var tutorial))
        {
            // 90161..90164 are CheckCompletedStep gates, so a live step has to be settled as it
            // opens. The old build left 9016 pending step 1, which is why the three-page book
            // appeared but its 管制室/改装 hand never did.
            if (tutorial.Status == QuestPending && tutorial.PendingStep > 0)
                CompleteQuestStep(9016, tutorial.PendingStep, replies);
            if (tutorial.Status == QuestCompleted) ArmAirshipRoomTutorials(replies);
            return;
        }
        replies.AddRange(RunTrigger(95161));
        if (_progress.Quests.TryGetValue(9016, out var started) &&
            started.Status == QuestPending && started.PendingStep == 1)
            CompleteQuestStep(9016, 1, replies);
    }

    /// <summary>
    /// The 105 report's two client-side follow-ups. CN10 0:08:46-0:08:52 films the trophy banner,
    /// the 武斗大会 teaser page and the master-quartz guidance in this order:
    ///   * S1 achievement 3381 becomes claimable and pushes its 5203381 notification;
    ///   * tutorial 102 (即将开放 - 武斗大会) is a type-2 page the client cannot queue by itself;
    ///   * the master quartz 力量 (item 91500) banner is pushed by the giftbox grant path.
    /// The city bubble 200001815 is fired by the client's own guide once the orbment panel opens.
    /// </summary>
    private void AfterFraudQuestCompleted(List<SyncChannels.Reply> replies)
    {
        // The achievement evaluation is normally deferred to the next poll; doing it here lets the
        // trophy flash ride the same reward batch the video shows it on.
        replies.AddRange(UnlockAchievements());
        if (_progress.SeenTutorials.Add((int)TournamentOpenTutorial))
            replies.Add(new(RpcChannels.S2C_PlayerGeneral, TutorialUi, IntArgs: [TournamentOpenTutorial]));
        // CN10 0:08:51: Chloe's city bubble 「将核心回路装备起来，试试效果吧～！」 is
        // `_Dialog90231`, gated on tutorial quest 9023 pending step 1. The map-tutorial entry
        // (after 105) starts 95231; the client's own 95239 closes it after the equip.
        replies.AddRange(StartMapTutorial());
    }

    /// <summary>Closes a quest the server watched to the end, such as a battle the player just won.</summary>
    public IReadOnlyList<SyncChannels.Reply> CompleteQuest(int id)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            CompleteQuest(id, replies);
            SealWorldMapSync(replies);
            return replies;
        }
    }

    private int QuestSteps(int id) => Quests.TryGetValue(id, out var quest) ? quest.Number("step_count") : 0;

    private static bool IsAreaUnlockQuest(int id) =>
        id is >= AreaUnlockQuestFirst and <= AreaUnlockQuestLast;

    private SyncChannels.Reply CurrencyReply(int type) =>
        new(RpcChannels.S2C_PlayerCurrency, CurrencyUpdate,
            Json: [JsonSerializer.Serialize(Currency(type, type switch
            {
                1 => _progress.Cash,
                16 => _progress.Mira,
                _ => _progress.ExtraCurrencies.GetValueOrDefault(type),
            }))]);

    private SyncChannels.Reply LevelReply() =>
        new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
            Json: [JsonSerializer.Serialize(Level(AccountLevelCurve, 1, PlayerLevelUid,
                _progress.PlayerLevel, _progress.PlayerXp))]);

    private SyncChannels.Reply BackpackReply() =>
        new(RpcChannels.S2C_PlayerBackpack, 145, IntArgs: [0],
            Json: [BackpackChangeData(), BackpackInfoData()], EchoId: true);
}
