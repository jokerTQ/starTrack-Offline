using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Game;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Channels;

/// <summary>
/// The battle conversation.
///
/// The client never decides to fight, but it does drive every turn: it waits for ShowLoading,
/// asks for the battle with StartBattle, and then walks BattleStateMachine, requesting each step.
/// So this channel answers rather than narrates -- pushing a turn command before the state machine
/// asks for it lands in a window with no listener attached, and the battle hangs.
/// </summary>
public static class BattleChannel
{
    // BattleRpcServerCmd: what the client asks for.
    public const uint C2SRetreat = 102;
    public const uint C2SUse = 106;
    public const uint C2SStartTurn = 109;
    public const uint C2SRequestAction = 111;
    public const uint C2SOpeningSkill = 114;
    public const uint C2SStartBattle = 117;
    public const uint C2SEndReward = 107;

    // BattleRpcClientCmd: what the client then acts out.
    public const uint S2CStartBattle = 201;
    public const uint S2CEndBattle = 202;
    public const uint S2CAttack = 203;
    public const uint S2CRetreat = 204;
    public const uint S2CSpell = 205;
    public const uint S2CMove = 206;
    public const uint S2CWait = 207;
    public const uint S2CSBreak = 210;
    public const uint S2CStartTurn = 211;
    /// <summary>BattleRpcClientCmd.Resume: the 214 the client's HandleResume rebuilds a fight from.</summary>
    public const uint S2CResume = 214;
    public const uint S2CEndReward = 209;
    public const uint S2COpeningSkill = 218;
    public const uint S2CSkillPolling = 225;
    public const uint S2CEndTurn = 226;
    public const uint S2CRequestAction = 230;
    public const uint S2CAttrUpdate = 224;

    /// <summary>
    /// BattleRpcClientCmd.RoleStatusFlag. HandleRoleStatusFlag (PlayerBattle.cs:1123) replaces
    /// BattleRoles[intargs[0]].StatusFlag wholesale and calls OnStatusFlagChanged, which is what sets
    /// _isUnactionable -- the only thing that makes a unit lose its turn. Nothing in Game.Battle reads
    /// a StatusCase to gate acting, so this is the one channel that carries action rights.
    /// </summary>
    public const uint S2CRoleStatusFlag = 213;

    private const uint S2CTutorialUi = Game.GameSession.TutorialUi;

    /// <summary>
    /// The design row whose <c>battle_battlestart</c> script is the MASTER ARTS opening. It is a
    /// common skill, so it belongs to no role's list and the battle-timing export does not carry it;
    /// the client's own design table does, and only the id travels in the attack info.
    /// </summary>
    private const int MasterArtsOpeningSkill = 100099;
    // BattleRpcServerCmd for the player's own choices, which the delegated-AI path never sends.
    public const uint C2SAttack = 101;
    public const uint C2SSpell = 103;
    public const uint C2SMove = 104;
    public const uint C2SWait = 105;
    public const uint C2SSBreak = 108;

    /// <summary>
    /// Training uses its isolated one-role team, while the opening story battle injects the three
    /// temporary story roles. HandleServerStart prefers team_roles without changing the saved team.
    ///
    /// map_deployment is keyed by the unit's board order -- BattleDataInitializer gives role index
    /// j order j, and BbDataConverter logs "None OrderID in DeploymentInfos" and NREs without it --
    /// and is filled from OpeningBattleCast, which is the same source the script uses for every
    /// attack's caster tile. The party stands on bb_scene_b21's layer 1 (kind 1, x5-11/y10-15
    /// facing 6) and the boss on one of layer 500's (kind 16) four anchors; putting the party on the
    /// low-y half stands them on the enemy side, which is what flips them to the top of the screen.
    ///
    /// non_player_team is not about the team at all: it gates PlayerBattle.SaveOriginalRole, whose one
    /// reader is the result panel's level-up cut-in, so an owned party has to clear it or 战斗结算 throws
    /// and never sends 107. Cast.NonPlayerTeam answers it per board.
    /// </summary>
    private const string BattleInput = """
    {"type":0,"mob_ids":[21],"mob_uids":["21"],"mob_lv":1,"enemy_roles":[],"battle_scene_id":221,
     "combat_state":0,"total_mob_ids":[21],"mob_group_id":129,"continue":false,"deployment":0,
     "retreat_rate":0,"trigger_id":60007,"now_wave":1,"max_wave":1,"has_next":false,
     "map_deployment":{},"owner_uid":{},
     "timeline":null,
     "cost_update":[],"roles_data_update":[],"battle_attack_info":[]}
    """;

    public static RpcChannel Bind(ILogger logger) =>
        new(RpcChannels.C2S_PlayerBattle, (conn, rpc, ct) => Handle(conn, logger, rpc, ct));

    private static async Task Handle(ClientConnection conn, ILogger logger, RpcMessage rpc, CancellationToken ct)
    {
        Game.IBattleScript battle = conn.Session.HasGmBattle
            ? conn.Session.GmBattle
            : conn.Session.CurrentTrainingId != 0
                ? conn.Session.TrainingBattle
                : conn.Session.CurrentChallengeWeekday != 0
                    ? conn.Session.ChallengeBattle
                    : conn.Session.ArenaBattlePending
                        ? conn.Session.ArenaBattle
                        : conn.Session.DungeonBattlePending
                            ? conn.Session.DungeonBattle
                            : conn.Session.RaidBattlePending
                                ? conn.Session.RaidBattle
                                : conn.Session.OpeningBattle;
        var intArgs = rpc.Sint32.Count > 0 ? rpc.Sint32[0] : [];
        var cmd = rpc.Cmd();
        logger.LogInformation("battle request {Cmd} s32={Args}", cmd, string.Join(",", intArgs));
        if (cmd == C2SAttack) LogAttack(logger, rpc);
        var frames = cmd switch
        {
            // A DataSegment<BattleInput>: the bare segment count first, then that many bodies,
            // because HandleServerStart only runs once Recover() reports the segment complete.
            C2SStartBattle => StartBattle(conn.Session),
            C2SRetreat => Retreat(conn, battle),
            // HandleOpeningSkill needs the _battleCmd the client made in OpeningSkill(), so one
            // message closes the request out; it is also the first Timeline the client sees. The
            // board's authored stats and its battle-start statuses ride in front of it: this is the
            // moment PlayerStatus hands over what is already standing, and RoleData exists by now.
            C2SOpeningSkill =>
            [
                .. battle.OpeningStatusFrames,
                .. OpeningMasterArtsFrames(conn.Session, battle.Cast),
                new SyncChannels.Reply(RpcChannels.S2C_PlayerBattle, S2COpeningSkill,
                    Json: [battle.OpeningTimeline]),
            ],
            // strargs[0] is the list of attacks that happen at turn start; none do here.
            C2SStartTurn => StartTurn(conn.Session, battle),
            // The player chose this action off the command wheel rather than delegating it, so the
            // server answers with the action itself instead of a RequestAction prompt. The row the
            // wheel offered is named in strargs[2], and the server honors it rather than the beat its
            // script had planned.
            C2SAttack => Attack(battle, rpc),
            // 103 carries the SpellingInfo the client built when the player committed to an art; the
            // skill id is intargs[1], the same field PlayerBattle.Spell fills with the chosen row.
            C2SSpell => Spell(battle, rpc, intArgs.Count > 1 ? intArgs[1] : 0),
            // 108 is the S BREAK click, with the chosen speller as its first int. The battle tutorial
            // page rides with it: the video flips the 战斗-S BREAK page at 发动, before the portrait
            // menu opens, so the page is queued ahead of the ack that releases the menu.
            C2SSBreak => SBreak(conn.Session, battle, rpc),
            // 104 carries [order, x, y] for a tile the client already validated; 206 allows it
            // and the EndTurn closes the turn out (HandleEndTurn is what dispatches event 6).
            C2SMove => battle.PlayMove(intArgs.Count > 1 ? intArgs[1] : 0, intArgs.Count > 2 ? intArgs[2] : 0),
            C2SWait => battle.PlayWait(),
            C2SUse => UseItem(conn.Session, battle, rpc),
            C2SRequestAction => battle.PlayTurn(intArgs.Count > 0 ? intArgs[0] : 0),
            // HandleEndReward restores the pre-battle roles and clears IsInBattle. The first
            // finish also completes Quest 101 and pays its one-time reward.
            C2SEndReward => FinishBattle(conn, battle),
            _ => [],
        };

        // 114 means the opening skill played; the next 109 opens a beat, so the record no longer
        // needs the resume_opening branch.
        if (cmd == C2SOpeningSkill && battle is Game.OpeningBattleScript openingSkill)
            conn.Session.CaptureBattleResume(openingSkill, Game.BattlePhase.AwaitingTurnStart);

        // An action that actually closed a beat leaves the next 109 to open the following one; its
        // 226/202 is the marker. A rejected pick answers 230 only and must keep AwaitingAction, or a
        // reconnect would skip the beat the player is still choosing.
        if (battle is Game.OpeningBattleScript opening &&
            frames.Any(frame => frame.Channel == RpcChannels.S2C_PlayerBattle &&
                                frame.Cmd is S2CEndTurn or S2CEndBattle))
        {
            var endBattleJson = frames.FirstOrDefault(frame =>
                frame.Channel == RpcChannels.S2C_PlayerBattle && frame.Cmd == S2CEndBattle)?.Json;
            conn.Session.CaptureBattleResume(opening,
                opening.Finished ? Game.BattlePhase.Finished : Game.BattlePhase.AwaitingNextBeat,
                endBattleJson: endBattleJson);
        }

        // A training wipe has no reward path: the client may close the defeat panel with 107 or
        // with 102, and either way the next 挑战 must not see a live owner. Releasing it here keeps
        // the retry button usable even if the client never sends either close command.
        if (battle is Game.OpeningBattleScript { Defeat: true } &&
            conn.Session.CurrentTrainingId != 0 &&
            conn.Session.TrainingBattleStartedId == conn.Session.CurrentTrainingId)
            conn.Session.AbandonTrainingBattle();
        // A tower wipe releases the floor for the same reason: the next 117 must be free to be a story
        // fight, and a lost run has nothing left to settle.
        if (battle is Game.OpeningBattleScript { Defeat: true } && conn.Session.TowerBattlePending)
            conn.Session.AbandonTowerBattle();

        foreach (var frame in frames)
        {
            await conn.Send(MessageType.Rpc,
                new ClientMessage { RpcPack = { SyncChannels.Build(frame, id: 0) } }, ct);
        }
    }

    /// <summary>
    /// 102 is the player leaving the fight. 204 carries the retreat decision and rate the client's
    /// HandleRetreat reads; the client's FleeState then closes through EndReward (107), which is
    /// where the server answers 209. Do not add a 202 false here: HandleServerEnd clears IsRetreat,
    /// so the message's close would resume the battle instead of leaving it. A training run also has
    /// to release its owner; a story run drops the pending hand-off so the next StartBattle cannot
    /// settle the abandoned board.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> Retreat(
        ClientConnection conn, Game.IBattleScript battle)
    {
        var frames = battle.PlayRetreat();
        conn.Session.ClearBattleResume();
        if (conn.Session.HasGmBattle) conn.Session.EndGmBattle();
        else if (conn.Session.CurrentTrainingId != 0) conn.Session.AbandonTrainingBattle();
        // 武斗大会: a retreat is a loss; the arena ledger settles on the 107 EndReward that follows,
        // so only the generic battle resume is dropped here (never a story hand-off).
        else if (conn.Session.ArenaBattlePending) conn.Session.AbandonPendingBattle();
        // 地城探索: a retreat is a failed run; the dungeon battle settles on the 107 EndReward that
        // follows (CompleteDungeonBattle won:false), so only the generic battle resume is dropped.
        else if (conn.Session.DungeonBattlePending) conn.Session.AbandonPendingBattle();
        // 联战: a retreat is a failed raid fight; the settlement rides the 107 EndReward that follows
        // (CompleteRaidBattle won:false), so only the generic battle resume is dropped here.
        else if (conn.Session.RaidBattlePending) conn.Session.AbandonPendingBattle();
        // 无限之塔: a retreat is a lost run. The key is already spent, so only the armed floor is
        // dropped -- and it must not reach the story branch, which would look for a hand-off pair.
        else if (conn.Session.TowerBattlePending) conn.Session.AbandonTowerBattle();
        else
        {
            // A fled story board is abandoned exactly like a lost one: a chained fight stands on
            // completed_step = N-1 while its board plays, so fleeing it would leave the retry
            // marker gated on a step nothing opened. The pairing has to be read before the
            // hand-off is dropped.
            var handoff = conn.Session.CurrentChallengeWeekday == 0
                ? conn.Session.PendingBattleHandoff()
                : null;
            conn.Session.AbandonPendingBattle();
            if (handoff is not null)
                return [.. frames, .. conn.Session.EndLostStoryBattle(handoff.TriggerId,
                    replayScene: false)];
        }
        return frames;
    }

    /// <summary>
    /// 106: ItemUIState already resolved the item to a skill and its own Delay (RPCItem / ItemUIState).
    /// The server verifies the bag, streams the skill as a normal attack frame (the client has no 208
    /// handler in this build), then pushes 145 so the bag drops the consumed stack. A rejected range
    /// or an empty bag leaves the wheel open and does not consume the item.
    /// </summary>
    public static IReadOnlyList<SyncChannels.Reply> UseItem(
        Game.GameSession session, Game.IBattleScript battle, RpcMessage rpc)
    {
        // PlayerBattle.Use sends intargs [SlotId, ItemId]; ItemId is the row ItemUIState resolved
        // Param1 from, and the bag slot is not needed to identify the effect.
        var ints = rpc.Sint32.Count > 0 ? rpc.Sint32[0] : [];
        var itemId = ints.Count > 1 ? ints[1] : 0;
        var item = Game.BattleTiming.ItemOf(itemId);
        var reject = new SyncChannels.Reply(RpcChannels.S2C_PlayerBattle,
            S2CRequestAction, SintArgs: [0]);
        if (item is null || session.ItemCountOf(itemId) < 1) return [reject];
        // strargs are [attackers, attackees, point], each a JSON body. RPCAttack's item handler
        // reads the attack frame's S2CAttack movePosition, so the normal cast pipeline is the one
        // the client already knows how to replay for an item.
        var strs = rpc.String.Count > 0 ? rpc.String[0] : [];
        var targets = strs.Count > 1 ? ParseIntArray(strs[1]) : [];
        var (x, y) = ParsePoint(strs.Count > 2 ? strs[2] : null);
        // The master quartz item-save roll belongs to the unit that requested the item, so it is
        // read before PlayItem closes that unit's turn.
        var saved = battle.RollItemSave();
        var frames = battle.PlayItem(item.SkillId, item.Delay, targets, x, y);
        if (frames.Count == 0 ||
            frames.Any(reply => reply.Cmd == S2CRequestAction && reply.Channel == RpcChannels.S2C_PlayerBattle))
            return frames.Count == 0 ? [reject] : frames;
        if (!saved && !session.ConsumeItem(itemId)) return [reject];
        return saved ? frames : [..frames, session.BackpackUpdateReply()];
    }

    internal static IReadOnlyList<SyncChannels.Reply> StartTurn(
        Game.GameSession session, Game.IBattleScript battle)
    {
        // A resumed 109 for an AwaitingAction record gets the 211 the first socket already sent;
        // PlayTurnStart must not pay the AT restore a second time.
        if (session.TryReplayPendingTurnStart(out var replay)) return [replay!];
        var replies = new List<SyncChannels.Reply>();
        // Every tutorial frame this turn pushes is collected: a live hand is played by hand, so the
        // mode reset below belongs to these turns only (bug16 leaves every other fight on the
        // account's own 自动/半自动/手动 choice).
        var tutorialFrames = new List<SyncChannels.Reply>();
        if (!session.HasGmBattle && session.CurrentTrainingId == 0 && session.OpeningBattle.TryPushTutorial())
        {
            // Each 528 with one id is one page of UIBookTutorial -- _maxPage is the number of pushes,
            // so the order below is the order the player flips through: 魔法, 战技, then the two
            // reference pages the video opens on. The client auto-queues 32 when panel_battle opens;
            // General sync marks that one read, so it can be queued here instead of duplicating.
            foreach (var page in TutorialPages)
            {
                var push = new SyncChannels.Reply(RpcChannels.S2C_PlayerGeneral, S2CTutorialUi,
                    IntArgs: [page]);
                replies.Add(push);
                tutorialFrames.Add(push);
            }
        }
        else if (session.CurrentTrainingId != 0)
        {
            // The training fight has its own book (CN02 11:16-11:21: 行动顺序 1/4 .. 4/4). None of
            // its rows is a panel entry, so it can only arrive as pushes; the account sees it once.
            var push = session.TrainingTutorialPush();
            replies.AddRange(push);
            tutorialFrames.AddRange(push);
        }
        // The opening fight teaches one button per actor in turn order. The quest frames have to
        // arrive before the turn frame: the client re-checks every badge when a quest frame lands.
        if (session.CurrentTrainingId == 0 &&
            session.OpeningBattle is { Started: true, Finished: false, Victory: false } script)
        {
            var push = session.StartBattleTutorial(script.FrontRoleId);
            replies.AddRange(push);
            tutorialFrames.AddRange(push);
        }
        // 211 carries the turn-start AT bonus as a BattleAttackInfo. A bare AttrUpdate would not
        // refresh the client's HP/EP/CP bar, which is why the restore icons appeared to do nothing.
        var turnStart = battle.PlayTurnStart();
        if (turnStart.Count == 0)
            replies.Add(new(RpcChannels.S2C_PlayerBattle, S2CStartTurn, Json: ["[]"]));
        else
            replies.AddRange(turnStart);
        // The client is now at the command wheel (or the action is being performed). Keep the exact
        // 211 so a reconnect can replay it without touching the already-paid AT restore.
        if (battle is Game.OpeningBattleScript opening && !opening.Finished)
        {
            var pending = turnStart
                .FirstOrDefault(frame => frame.Channel == RpcChannels.S2C_PlayerBattle &&
                                         frame.Cmd == S2CStartTurn)
                ?.Json?.FirstOrDefault();
            session.CaptureBattleResume(opening, Game.BattlePhase.AwaitingAction, pending ?? "[]");
        }
        // UIAIMode listens for 230 and is enabled once panel_battle is up, so this has to follow 211
        // rather than ride with StartBattle. Only a turn that pushes a tutorial page resets the mode
        // to manual: an auto carried over from the previous fight would click through the button the
        // page is teaching. Every other battle keeps the account's own mode (bug16: 自动/半自动/手动
        // is a PlayerPrefs value keyed by uid, so it survives into the next fight once the server
        // stops overwriting it).
        if (tutorialFrames.Count > 0)
            replies.Add(new(RpcChannels.S2C_PlayerBattle, S2CRequestAction, SintArgs: [0]));
        return replies;
    }

    /// <summary>
    /// PlayerBattle.SBreak sends intargs [speller + 1] (SBreakUIState.OnSelectChar names the ally
    /// whose bar the player is spending, which need not be the timeline's front).
    /// </summary>
    internal static IReadOnlyList<SyncChannels.Reply> SBreak(
        Game.GameSession session, Game.IBattleScript battle, RpcMessage rpc)
    {
        var ints = rpc.Sint32.Count > 0 ? rpc.Sint32[0] : [];
        var spellerOrder = ints.Count > 0 ? ints[0] : 0;
        var replies = new List<SyncChannels.Reply>();
        if (session.CurrentTrainingId == 0 &&
            session.OpeningBattle is { Started: true, Finished: false, Victory: false } script &&
            session.BattleTutorialPage(script.FrontRoleId) is var page and not 0)
        {
            replies.Add(new(RpcChannels.S2C_PlayerGeneral, S2CTutorialUi, IntArgs: [(uint)page]));
        }
        replies.AddRange(battle.PlaySBreak(spellerOrder));
        // A successful 210 moved the speller to the queue's front (PlaySBreak mirrors the client's
        // TimeLineCtrl.SBreak). The record still holds the interrupted unit's AwaitingAction 211;
        // replaying that stale frame on the S-break's re-109 would name the wrong actor. Snapshot
        // the moved queue as AwaitingTurnStart so the next 109 -- live or resumed -- runs fresh.
        if (battle is Game.OpeningBattleScript opening &&
            replies.Any(reply => reply.Cmd == S2CSBreak && reply.SintArgs is [1, ..]))
        {
            session.CaptureBattleResume(opening, Game.BattlePhase.AwaitingTurnStart);
        }
        return replies;
    }

    /// <summary>
    /// The tutorial table rows the opening fight is meant to show, in the order the video flips them.
    /// tutorial id 7 is 魔法, 8 战技, 32 基本操作 (the row whose type 1 / arg1 38 / arg3 panel_battle
    /// is the battle guide's entry) and 38 基本能力. id 10, the S BREAK page, waits for 玲's beat.
    /// </summary>
    private static readonly uint[] TutorialPages = [7, 8, 32, 38];

    /// <summary>
    /// PlayerBattle.Attack fills strargs with attackers, attackees, the skill id and the target
    /// point, each JsonConvert-serialized. Both order lists are 1-based board orders; the attackees
    /// become the target the player actually committed to so range can be checked against it, and
    /// the attacker is the unit the client performed as -- the S BREAK lets that be an ally other
    /// than the timeline's front.
    /// </summary>
    internal static IReadOnlyList<SyncChannels.Reply> Attack(Game.IBattleScript battle, RpcMessage rpc)
    {
        if (rpc.String.Count == 0 || rpc.String[0].Count < 3) return battle.PlayManualAttack(0);
        var parts = rpc.String[0];
        var skill = ParseInt(parts[2]);
        var targets = ParseIntArray(parts[1]);
        var (x, y) = ParsePoint(parts.Count > 3 ? parts[3] : null);
        var attackers = ParseIntArray(parts[0]);
        return battle.PlayManualAttack(skill, targets, x, y,
            attackers.Length > 0 ? attackers[0] : null);
    }

    /// <summary>PlayerBattle.Spell: intargs[1] is the row id and strargs[0][0] the chosen point.</summary>
    private static IReadOnlyList<SyncChannels.Reply> Spell(
        Game.IBattleScript battle, RpcMessage rpc, int skill)
    {
        var (x, y) = ParsePoint(rpc.String.Count > 0 && rpc.String[0].Count > 0
            ? rpc.String[0][0] : null);
        return battle.PlaySpell(skill, x, y);
    }

    /// <summary>
    /// The attack payload in one line: attackers, targets, skill row and the clicked point. This is
    /// the only place that can tell a live "S-craft" report from an ordinary craft that the client
    /// actually named, and it is what a battle-log probe reads back.
    /// </summary>
    private static void LogAttack(ILogger logger, RpcMessage rpc)
    {
        if (rpc.String.Count == 0 || rpc.String[0].Count < 3) return;
        var parts = rpc.String[0];
        static string Text(byte[] bytes) => System.Text.Encoding.UTF8.GetString(bytes);
        logger.LogInformation(
            "battle attack attackers={Attackers} targets={Targets} skill={Skill} point={Point}",
            Text(parts[0]), Text(parts[1]), Text(parts[2]),
            parts.Count > 3 ? Text(parts[3]) : "-");
    }

    private static int ParseInt(byte[] bytes)
    {
        try { return JsonNode.Parse(System.Text.Encoding.UTF8.GetString(bytes))?.GetValue<int>() ?? 0; }
        catch (JsonException) { return 0; }
    }

    private static int[] ParseIntArray(byte[] bytes)
    {
        try
        {
            return JsonNode.Parse(System.Text.Encoding.UTF8.GetString(bytes)) is JsonArray array
                ? [.. array.Select(node => node?.GetValue<int>() ?? 0)]
                : [];
        }
        catch (JsonException) { return []; }
    }

    private static (int? X, int? Y) ParsePoint(byte[]? bytes)
    {
        if (bytes is null) return (null, null);
        try
        {
            var node = JsonNode.Parse(System.Text.Encoding.UTF8.GetString(bytes));
            if (node is JsonObject point &&
                point["x"]?.GetValue<int>() is { } x && point["y"]?.GetValue<int>() is { } y)
                return (x, y);
        }
        catch (JsonException)
        {
        }
        return (null, null);
    }

    /// <summary>
    /// The 225 the original plays between the vantage banner and the first turn when a starter wears
    /// a master quartz. Skill 100099's own script is <c>battle_battlestart</c>, whose fx package draws
    /// the MASTER ARTS banner; the reference server's <c>on_battle_ready</c> sends exactly one
    /// BattleAttackInfo with caster order 0, target (8,8), <c>is_opening</c> set (the client centers
    /// the cinematic on the map) and both update payloads empty. The empty dictionaries are not
    /// optional: AttackData reads them unconditionally. With nobody wearing one the original skips
    /// the frame, which is the same empty list here.
    /// </summary>
    internal static IReadOnlyList<SyncChannels.Reply> OpeningMasterArtsFrames(
        Game.GameSession session, Game.OpeningBattleCast.Cast cast)
    {
        if (!session.PartyHasMasterQuartz(cast)) return [];
        var emptyUpdate = new
        {
            role_update = new Dictionary<string, object>(),
            role_update_by_status = new Dictionary<string, object>(),
        };
        var info = new
        {
            caster = new[] { 0 },
            skill = MasterArtsOpeningSkill,
            target = new { x = 8, y = 8 },
            is_opening = true,
            is_main_skill = false,
            total_damage = 0,
            attackees_info = new Dictionary<string, object>(),
            extra_status = new Dictionary<string, object>(),
            cost_update = emptyUpdate,
            roles_data_update = emptyUpdate,
        };
        return
        [
            new(RpcChannels.S2C_PlayerBattle, S2CSkillPolling,
                SintArgs: [4], Json: [JsonSerializer.Serialize(new[] { info }), "[]"]),
        ];
    }

    internal static IReadOnlyList<SyncChannels.Reply> StartBattle(Game.GameSession session)
    {
        // A GM sandbox arms its plan from the console; it has no trigger row and no training stage.
        var gmPlan = session.GmBattlePlanOrNull;
        var isGm = gmPlan is not null;
        // Resolved once: the same trigger row names the board the client is about to load and the quest
        // its win settles. A training run carries its own stage instead, so no hand-off is expected.
        var handoff = isGm ? null : session.PendingBattleHandoff();
        // 无限之塔: the floor's StartStage armed the fight and the 117 has no trigger row of the
        // story's kind -- the tower's own 200xxx row names a group and a scene but no roster, so the
        // cast comes from the board the floor resolves.
        var isTower = !isGm && session.TowerBattlePending;
        var isTraining = !isGm && session.CurrentTrainingId != 0;
        var isChallenge = !isGm && !isTraining && session.CurrentChallengeWeekday != 0;
        // 武斗大会: 534 armed the fight and the 117 has no trigger row; the arena cast is a 4v4
        // authored board, so any stale story pairing must not leak into it.
        var isArena = !isGm && !isTraining && !isChallenge && !isTower && session.ArenaBattlePending;
        // 地城探索: a mob interact on the floor armed the fight; the 117 has no trigger row and the
        // cast is built from the exported mob roster, so a stale story pairing must not leak in.
        var isDungeon = !isGm && !isTraining && !isChallenge && !isTower && !isArena && session.DungeonBattlePending;
        // 联战 (共斗): the owner's 337 armed every member's own raid fight; the 117 has no trigger
        // row and the cast comes from the raid stage's exported roster + the member's 2-person team.
        var isRaid = !isGm && !isTraining && !isChallenge && !isTower && !isArena && !isDungeon &&
                     session.RaidBattlePending;
        if (isArena || isTower || isDungeon || isRaid) handoff = null;
        // 连续接战's wave chain: each battle fields one wave of the stage's wave rows, the header's
        // 战斗 N/M comes from the session's wave cursor, and only a stage with a wave behind the
        // cursor hands the client over to another battle instead of closing out.
        Game.ActivityTables.Stage? activityStage = isTraining &&
            Game.ActivityTables.ById.TryGetValue(session.CurrentTrainingId, out var activityRow)
            ? activityRow : null;
        var activityHasNext = activityStage is not null && session.ActivityHasNextWave(activityStage);
        if (!isGm && !isTraining && !isChallenge && !isArena && !isTower && !isDungeon && !isRaid && handoff is null)
            return [new(RpcChannels.S2C_PlayerBattle, 65535, SintArgs: [9997])];
        var cast = isGm
            ? session.GmBattleCast(gmPlan!)
            : isTower
                ? session.TowerCast()
                : isTraining
                    ? session.TrainingCast(session.CurrentTrainingId, session.TrainingBattleReward())
                    : isChallenge
                        ? session.ChallengeCast()
                        : isArena
                            ? session.ArenaCast()
                            : isDungeon
                                ? session.DungeonCast()
                                : isRaid
                                    ? session.RaidCast()
                                    : session.CastFor(handoff!.TriggerId);
        if (cast is null)
            return [new(RpcChannels.S2C_PlayerBattle, 65535, SintArgs: [9997])];
        // The exam's two characters already own HP1/STR1 by this beat in the video; install them
        // before the team payload is built so the client's orbment-derived 魔法 tab and the role card
        // both see the fire/water elements, not just the server's scripted Kit.
        var loadout = session.EnsureExamLoadout(cast);
        // The same wrapper for every battle mode: craft_learning passives, each on-field member's
        // command, and the paired support's AddSkills. It is a no-op for guests.
        cast = session.WithBattleSkills(cast);
        // A training board is not this file's to invent either: the stage's rows name the species, that
        // row's own level_manual names the level the whole enemy column fights at, and the CN records
        // name how many stand with it. Nothing staffable means nothing starts, and whether the party can
        // finish it was already judged before the AP was spent (ExecuteTraining).
        // Both boards run the same script now, so the local is that type rather than the interface:
        // starting a training fight means handing it the stage's cast, which the interface's plain
        // Start() has no way to pass.
        var battle = isGm
            ? session.GmBattle
            : isTraining ? session.TrainingBattle
            : isChallenge ? session.ChallengeBattle
            : isArena ? session.ArenaBattle
            : isDungeon ? session.DungeonBattle
            : isRaid ? session.RaidBattle
            : session.OpeningBattle;
        // A finished script restarts for the next fight; a story fight also restarts if the board
        // changed under it, so the tiles and actors can never come from two different casts. A
        // training stage that has not started its own script yet must also restart: reusing a
        // previous stage's rotated AT window made the client's seeded strip disagree with the row
        // BeginTurn applied. Victory/defeat are terminal even before the result's 107 sets
        // Finished: reusing that script leaves the server's dead enemy column while the client
        // builds the next fight's living one (and its timeline has orders the server no longer
        // carries), which surfaces as a win with enemies still on the board.
        if (!battle.Started || battle.Finished || battle.Victory || battle.Defeat ||
            (isGm
                ? !ReferenceEquals(session.GmBattle.Cast, cast)
                : isTraining
                    ? session.TrainingBattleStartedId != session.CurrentTrainingId
                    : isArena
                        ? !ReferenceEquals(session.ArenaBattle.Cast, cast)
                        : isDungeon
                            ? !ReferenceEquals(session.DungeonBattle.Cast, cast)
                            : isRaid
                                ? !ReferenceEquals(session.RaidBattle.Cast, cast)
                                : !ReferenceEquals(session.OpeningBattle.Cast, cast)))
        {
            // A board that authors its own start order opts out of the random window: the neutral
            // Case-None slot keeps the client's strip populated without moving tarry or restoring.
            // Training always rolls the live window. Its boards are the ones the operator previews
            // outside the gate too, where UseRandomAtBonus is deliberately left false for the
            // authored replay; that default made the training strip stay on neutral and its HP/EP
            // rewards never appear. Story/tutorial boards still opt out through cast.AtBonus.
            battle.Start(cast, isGm || isTraining ? session.TrainingPartyStats() : session.CastRoleStats(cast),
                cast.AtBonus && (isGm || isTraining || isArena || isDungeon || isRaid || session.UseRandomAtBonus)
                    ? cast.AtBonusPool is { Count: > 0 }
                        ? Game.AtBonusQueue.FromPool(cast.AtBonusPool, allowDeath: !isTraining)
                        : new Game.AtBonusQueue(allowDeath: !isTraining)
                    : null);
            if (isTraining) session.MarkTrainingBattleStarted();
        }
        // Set after Start (which clears it): a mid-chain victory closes without paying or drawing
        // the result panel, and the 107 hand-off moves the session on to the next wave.
        battle.HasNextWave = activityHasNext;
        var input = JsonNode.Parse(BattleInput)!.AsObject();
        // DiscState.HandleDiscLock hides the Flee button while this is zero; no design column
        // carries a per-board retreat rate, so the server's policy is a guaranteed retreat.
        input["retreat_rate"] = Game.GameSession.RetreatRatePercent;
        input["non_player_team"] = cast.NonPlayerTeam;
        input["timeline"] = JsonNode.Parse(battle.OpeningTimeline);
        // The window every EndTurn rotates comes from this array (PlayerBattle.cs:1617), so the fight
        // declares it once and the per-turn payloads cannot disagree with it.
        input["at_bonus"] = JsonNode.Parse(battle.AtBonusSeedJson);
        input["map_deployment"] = JsonNode.Parse(battle.MapDeployment);
        input["team_roles"] = JsonNode.Parse(session.BattleTeamData(cast));
        if (isGm)
        {
            // The sandbox borrows the template board's scene/group for the scene-set slot and the
            // plus-CP columns, but the console's combat state and deployment win. One wave and no
            // continuation: there is no next board behind a GM fight.
            input["type"] = 0;
            input["mob_group_id"] = cast.MobGroupId;
            input["battle_scene_id"] = cast.SceneId;
            input["trigger_id"] = 0;
            input["combat_state"] = gmPlan!.CombatState;
            input["deployment"] = gmPlan.Deployment;
            input["continue"] = false;
            input["has_next"] = false;
            input["now_wave"] = 1;
            input["max_wave"] = 1;
            ApplyEnemyColumns(input, cast);
        }
        else if (isTraining)
        {
            input["type"] = 3;
            if (Game.EarlyMainlineData.Training.TryGetValue(session.CurrentTrainingId, out var stage))
            {
                var triggerId = stage.GetProperty("trigger").GetInt32();
                var trigger = Game.EarlyMainlineData.Triggers[triggerId];
                var groupId = trigger.GetProperty("a_battle_mob_group").GetInt32();
                var group = Game.BattleTiming.MobGroupOf(groupId);
                input["mob_group_id"] = groupId;
                input["trigger_id"] = triggerId;
                // The stage's row names the board (1008-1012 run on 205, the rest on 221), and its group
                // names the scene-set slot and combat banner. The fixture defaults above are the
                // prologue's, so every one of these has to be overwritten for a training fight.
                input["battle_scene_id"] = trigger.GetProperty("a_battle_scene").GetInt32();
                input["combat_state"] = group.CombatState;
                input["deployment"] = group.Deployment;
            }
            else
            {
                // 大乱斗 has no trigger row; its cast carries the generated group/scene. 连续接战's
                // cast is one wave of the stage's chain, so its group is that wave's own
                // mob_group row (CP gain, banner) and now_wave/max_wave/has_next announce the
                // chain: the client's InitBattle reads them into PlayerBattle.NowWave/MaxWave/HasNext,
                // and HasNext is what makes the mid-chain 107 keep the battle scene and ask for
                // the next ShowLoading instead of closing to the exploration map.
                var group = Game.BattleTiming.MobGroupOf(cast!.MobGroupId);
                input["mob_group_id"] = cast.MobGroupId;
                input["trigger_id"] = 0;
                input["battle_scene_id"] = cast.SceneId;
                input["combat_state"] = group.CombatState;
                input["deployment"] = group.Deployment;
                if (activityStage is not null)
                {
                    input["now_wave"] = session.ActivityWaveIndex + 1;
                    input["max_wave"] = session.ActivityWaveCount(session.CurrentTrainingId);
                    input["has_next"] = activityHasNext;
                }
            }
            // SetBattleRole builds the enemy side out of these columns alone -- mob_group has no
            // roster column -- so every member of the stage's roster is named here, or the client
            // fights the prologue's 紫咪西 while the script resolves the stage's board.
            ApplyEnemyColumns(input, cast);
        }
        else if (isChallenge)
        {
            var group = Game.BattleTiming.MobGroupOf(Game.GameSession.ChallengeMobGroup);
            input["type"] = 2;
            input["mob_group_id"] = Game.GameSession.ChallengeMobGroup;
            input["battle_scene_id"] = Game.GameSession.ChallengeScene;
            input["trigger_id"] = 0;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        else if (isArena)
        {
            // 武斗大会: BattleType.Arena = 1; the 5002 group carries the duel's CP gain (30/25).
            var group = Game.BattleTiming.MobGroupOf(Game.GameSession.ArenaMobGroup);
            input["type"] = 1;
            input["mob_group_id"] = Game.GameSession.ArenaMobGroup;
            input["battle_scene_id"] = Game.GameSession.ArenaScene;
            input["trigger_id"] = 0;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        else if (isDungeon)
        {
            // 地城探索: BattleType.Normal (0) hands the win back to the floor scene. The shared 5001
            // group supplies the generic CP gain and combat banner; the row is the client's own
            // board, and the floor's enemy column rides the same authored columns as every roster.
            var group = Game.BattleTiming.MobGroupOf(Game.GameSession.DungeonMobGroup);
            input["type"] = 0;
            input["mob_group_id"] = Game.GameSession.DungeonMobGroup;
            input["battle_scene_id"] = Game.GameSession.DungeonScene;
            input["trigger_id"] = 0;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        else if (isRaid)
        {
            // 联战: BattleType.Raid (4) still maps to the ordinary battle UI (PlayerBattle.UIType only
            // special-cases Arena/Conquering). The stage's own mob_group row supplies the CP columns
            // and combat banner, and the member's team + the exported BOSS roster ride the authored
            // enemy columns.
            var group = Game.BattleTiming.MobGroupOf(cast!.MobGroupId);
            input["type"] = 4;
            input["mob_group_id"] = cast.MobGroupId;
            input["battle_scene_id"] = cast.SceneId;
            input["trigger_id"] = 0;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        else if (isTower)
        {
            // 无限之塔: the floor row names the group, the scene and the a_battle_enable id the client
            // reads its banner and CP columns from, and the board's members travel through the same
            // enemy columns every authored fight uses. BattleType.Normal (0) is the tower's own: the
            // result panel is the ordinary one, and the floor's payout rides the quest event.
            var floor = Game.EndlessTowerTables.FloorOf(session.PendingTowerFloor)!;
            var group = Game.BattleTiming.MobGroupOf(floor.MobGroup);
            input["type"] = 0;
            input["mob_group_id"] = floor.MobGroup;
            input["battle_scene_id"] = floor.Scene;
            input["trigger_id"] = floor.Trigger;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        else
        {
            // The row that handed the client this fight is also what the frame names: its
            // a_battle_mob_group is what PlayerBattle.SetBattleRole reads for the plus_cp columns,
            // its a_battle_scene picks the board, and its a_quest_id is the quest the win settles.
            // The group row also picks the scene-set slot (BoardDataSet) and the combat banner.
            // Only the member list stays with the cast table, because mob_group has no roster
            // column (§5 批次 1).
            var group = Game.BattleTiming.MobGroupOf(handoff!.MobGroupId);
            input["mob_group_id"] = handoff.MobGroupId;
            input["battle_scene_id"] = handoff.SceneId;
            input["trigger_id"] = handoff.TriggerId;
            input["combat_state"] = group.CombatState;
            input["deployment"] = group.Deployment;
            ApplyEnemyColumns(input, cast!);
        }
        var inputJson = input.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
        // Every battle, story or training, records the same opening. The synthetic hand-off for a
        // training run carries the stage's trigger/group/scene; the TrainingId is what the resume
        // path rebuilds from.
        var resumeHandoff = isTraining || isTower
            ? new Game.GameSession.BattleHandoff(
                input["trigger_id"]?.GetValue<int>() ?? 0,
                input["mob_group_id"]?.GetValue<int>() ?? 0,
                input["battle_scene_id"]?.GetValue<int>() ?? 0,
                0)
            : handoff;
        if (cast is not null && resumeHandoff is not null)
            session.CaptureOpeningResume(resumeHandoff, inputJson, ResumeRoleJson(input, cast),
                battle.AtBonusSeedIds, battle.ExportSnapshot(Game.BattlePhase.Opening),
                isTraining ? session.CurrentTrainingId : 0);
        // The battle mode is the account's own choice: the client restores BattleAiMode from its
        // per-uid PlayerPrefs and only a tutorial turn (StartTurn) forces manual.
        // The enemy side the client is about to build is the 图鉴's own evidence: its meet map is keyed by
        // these same role ids, so the journal and the board cannot disagree about who stood on the tiles.
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerBattle, S2CStartBattle, Json: ["1"]),
            new(RpcChannels.S2C_PlayerBattle, S2CStartBattle, Json: [inputJson]),
        };
        // The battle scene builds every unit's status icons once, while it loads
        // (BattleDataInitializer.InitUI -> IconCtrl.UpdateStatus), and nothing rebuilds a unit's
        // icons until an attack lands (PerformDataHandler.AddUpdateStatusPerformCmd). Statuses sent
        // with the opening timeline therefore stayed invisible until the first turn -- the live
        // report on 战斗6's 魔法吸收 icon. Push the Append rows with the start payload so the pools
        // already hold them when InitUI runs. Only the appends travel early: RoleStatusFlag indexes
        // BattleRoles, which this payload builds, so it stays on the opening response. A duplicate
        // append is a no-op client-side (TryGetStatus drops it).
        replies.AddRange(battle.OpeningStatusFrames.Where(frame =>
            frame.Channel == RpcChannels.S2C_PlayerStatus && frame.Cmd == Game.StatusChannel.Append));
        replies.AddRange(loadout);
        // A sandbox must not fill the account's 图鉴 with enemies it never really met.
        if (!isGm)
            replies.AddRange(session.RecordEncounters(cast!.Enemies.Select(member => member.RoleId)));
        return replies;
    }

    /// <summary>
    /// The flat RoleData list 214 carries. StartBattle's team_roles is two arrays (the main party and
    /// the empty reserve slot) and every player entry is normally faction Enemy only because the
    /// shared builder uses the design role's mob-growth path for guests; HandleResume splits the flat
    /// list by faction, so every party entry is rewritten to Player here. Enemies become explicit
    /// RoleData with resume=true and their authored attributes, because the opening 201 may have used
    /// the uniform mob_ids path where the client built them itself.
    /// </summary>
    private static string ResumeRoleJson(JsonObject input, OpeningBattleCast.Cast cast)
    {
        var roles = new JsonArray();
        if (input["team_roles"] is JsonArray teams)
        {
            foreach (var team in teams.OfType<JsonArray>())
            foreach (var role in team.OfType<JsonObject>())
            {
                role["faction"] = 0;
                role["resume"] = true;
                role["status_flag"] = new JsonObject();
                // RoleSyncFor's template carries spelling_info as an empty object. HandleResume's
                // ResumeSpell treats any non-null value as a chant and NREs on skillId 0, so the
                // opening has to say null explicitly. A batch-1 snapshot will put the real chant in.
                role["spelling_info"] = null;
                roles.Add(role.DeepClone());
            }
        }
        foreach (var enemy in cast.Enemies)
        {
            JsonObject role;
            if (Game.BattleTiming.FactsOf(enemy.RoleId) is { Faction: 0 })
            {
                // Same reason as ApplyEnemyColumns: a faction=0 row on the enemy side only survives
                // despawning if it carries the full role template.
                role = Game.StarterData.BattleEnemyRole(enemy.RoleId, enemy.Level, enemy.Uid, enemy.AuthoredStats);
            }
            else
            {
                role = new JsonObject
                {
                    ["id"] = enemy.RoleId,
                    ["level"] = enemy.Level,
                    ["uid"] = enemy.Uid,
                    ["faction"] = 1,
                    ["appear"] = true,
                    ["resume"] = true,
                    ["status_flag"] = new JsonObject(),
                    ["spelling_info"] = null,
                    // The same map ApplyEnemyColumns hands the authored path; RoleData's resume branch
                    // restores these over SetMobRole's derived numbers.
                    ["attribute"] = Game.StarterData.MobAttributes(enemy.AuthoredStats),
                };
            }
            AddEnemySkillPayload(role, enemy);
            roles.Add(role);
        }
        return roles.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    /// <summary>
    /// The three strings 214 carries for the record's current phase: the flat RoleData list with
    /// today's pools/status/chant, BattleInput with the current timeline/AT strip/tiles, and the
    /// BattleInfo flags that tell ResumeState which branch to take.
    /// </summary>
    internal static (string RoleJson, string InputJson, string InfoJson) ResumePayload(
        Game.BattleResumeState resume, Game.OpeningBattleScript battle)
    {
        var info = JsonSerializer.Serialize(new
        {
            // A fight won on the winning beat but left before the client's 107 (closed at the result
            // screen, or disconnected there) is stored at AwaitingAction with Victory true. The
            // resume state has to take the finish branch or the client rebuilds a board with no
            // living enemy and waits forever for a turn.
            is_battle_finish = resume.Phase == Game.BattlePhase.Finished ||
                               battle.Victory || battle.Defeat,
            is_game_win = battle.Victory,
            is_retreat = false,
            is_sbreaking = battle.IsSbreaking,
            changed = false,
            total_damage = 0,
            continued_times = 0,
            resume_opening = resume.Phase == Game.BattlePhase.Opening,
        });
        if (resume.Snapshot is not { } snapshot)
            return (resume.RoleJson, resume.InputJson, info);

        var roles = JsonNode.Parse(resume.RoleJson) as JsonArray
            ?? throw new InvalidOperationException("resume role payload is not an array");
        var units = snapshot.Units.OrderBy(unit => unit.Order).ToList();
        if (roles.Count != units.Count)
            throw new InvalidOperationException(
                $"resume role payload has {roles.Count} entries, snapshot has {units.Count}");

        for (var index = 0; index < units.Count; index++)
        {
            if (roles[index] is not JsonObject role)
                throw new InvalidOperationException($"resume role entry {index} is not an object");
            var unit = units[index];
            role["faction"] = unit.Enemy ? 1 : 0;
            role["resume"] = true;
            // A fallen enemy is no longer on the client's board: DeathPerformCmd.UpdateDeathData
            // PickUnitFromMap's every Enemy-team casualty, so the tile it died on is free again.
            // The resume rebuild has no death step -- AppearSetter.Appear would place the corpse and
            // SetUnitToMap would keep its footprint blocked for the rest of the fight, while the
            // server (which only counts Alive units) walks through it. test_61's 寒冰至尊 was
            // re-placed as a 3x3 corpse and swallowed the tiles the party needed to reach the next
            // target. Clearing appear is what keeps both boards the same board; a fallen PARTY
            // member keeps appear, because the client leaves its corpse standing.
            role["appear"] = unit.Hp > 0 || !unit.Enemy;
            role["status_flag"] =
                JsonSerializer.SerializeToNode(battle.StatusFlagsOf(unit.Order))!;
            role["spelling_info"] = battle.SpellingInfoJson(unit.Order) is { } spelling
                ? JsonNode.Parse(spelling)
                : null;
            role["attribute"] = MergeAttributes(
                role["attribute"], battle.CurrentAttributesOf(unit.Order));
        }

        var input = JsonNode.Parse(resume.InputJson) as JsonObject
            ?? throw new InvalidOperationException("resume BattleInput is not an object");
        input["timeline"] = JsonNode.Parse(battle.CurrentTimelineJson);
        input["at_bonus"] = JsonNode.Parse(battle.CurrentAtBonusJson);
        input["map_deployment"] = JsonNode.Parse(battle.CurrentMapDeployment);
        var options = new JsonSerializerOptions { WriteIndented = false };
        return (roles.ToJsonString(options), input.ToJsonString(options), info);
    }

    /// <summary>
    /// RoleData.attribute is an array indexed by RoleAttribute - 1. Keep the base values (an enemy's
    /// authored STR/DEF, for one) and lay the five current resource numbers over them.
    /// </summary>
    private static JsonArray MergeAttributes(
        JsonNode? source, IReadOnlyDictionary<int, float> current)
    {
        var values = new Dictionary<int, float>();
        if (source is JsonArray array)
        {
            for (var index = 0; index < array.Count; index++)
                if (array[index] is JsonValue value && value.TryGetValue<float>(out var number))
                    values[index + 1] = number;
        }
        foreach (var pair in current) values[pair.Key] = pair.Value;
        return Game.StarterData.AttributeArray(values);
    }

    /// <summary>
    /// The enemy side as BattleInput carries it. <c>mob_ids</c> is the client's native path: one
    /// <c>mob_lv</c> is handed to every id (PlayerBattle.cs:1477), which is all a uniform board needs.
    /// The overlay can author a different level per unit, and that has no column on the native path
    /// -- so a mixed board is sent as <c>enemy_roles</c> instead, each entry a RoleData the client's
    /// SetBattleRole appends after the party and rebuilds from (id, level, uid). The server script
    /// already works from Member.Level, so the drawn board and the simulated one stay the same board.
    /// </summary>
    private static void ApplyEnemyColumns(JsonObject input, OpeningBattleCast.Cast cast)
    {
        var enemies = cast.Enemies.ToList();
        if (enemies.Count == 0) return;
        input["mob_lv"] = enemies[0].Level;
        input["total_mob_ids"] = JsonNode.Parse(
            JsonSerializer.Serialize(enemies.Select(member => member.RoleId)));
        var authoredStats = enemies.Any(member => member.AuthoredStats.Count > 0);
        // The client preloads only what the design role row carries (common attack, counter, skills)
        // plus RoleData.crafts. Enemy AI rows whose attack differs from the design common attack
        // (e.g. 加雷斯/扎克斯 sc085_atk) must travel through enemy_roles so AddEnemySkillPayload can
        // put that skill in crafts; the mob_ids path has nowhere to carry extra preload entries.
        var needsExtraPayload = enemies.Any(member => ExtraEnemySkills(member).Length > 0);
        if (!authoredStats && !needsExtraPayload && enemies.Select(member => member.Level).Distinct().Count() <= 1)
        {
            var ids = JsonSerializer.Serialize(enemies.Select(member => member.RoleId));
            input["mob_ids"] = JsonNode.Parse(ids);
            input["mob_uids"] = JsonNode.Parse(
                JsonSerializer.Serialize(enemies.Select(member => member.Uid)));
            input["enemy_roles"] = new JsonArray();
            return;
        }
        input["mob_ids"] = new JsonArray();
        input["mob_uids"] = new JsonArray();
        var roles = new JsonArray();
        foreach (var member in enemies)
        {
            // A playable-character design row (faction 0) cannot ride the minimal enemy object: the
            // client's RoleData sent it through OnConstructRole and NREd on null orbment/quartz.
            // Arena NPCs are the ladder's playable roster; send the full role template there.
            if (Game.BattleTiming.FactsOf(member.RoleId) is { Faction: 0 })
            {
                var full = Game.StarterData.BattleEnemyRole(member.RoleId, member.Level, member.Uid, member.AuthoredStats);
                AddEnemySkillPayload(full, member);
                roles.Add(full);
                continue;
            }
            var role = new JsonObject
            {
                ["id"] = member.RoleId,
                ["level"] = member.Level,
                ["uid"] = member.Uid,
                ["faction"] = 1,
                ["appear"] = true,
                // resume makes RoleData's callback take SetMobRole; the attribute map then restores
                // the exact HP/STR/DEF the server's script and Balance use.
                ["resume"] = true,
            };
            // Every deserialized RoleData starts from a cleared attribute dictionary; the defaults
            // have to ride along or GetSkillInfoEffect throws the moment the enemy has an art.
            role["attribute"] = Game.StarterData.MobAttributes(member.AuthoredStats);
            AddEnemySkillPayload(role, member);
            roles.Add(role);
        }
        input["enemy_roles"] = roles;
    }

    /// <summary>
    /// Skills the server may make an enemy perform that the client would not preload from its
    /// design role row. The client preloads CommonAtk, Counter and `skills` (OrderMobs /
    /// OrderOnePlayreHumRes), plus RoleData.crafts. The reference mob_skills AI table can name a
    /// different attack than the design CommonAtk (400008/400009 use sc085_atk/8137 while their
    /// design common attack is sc069_atk/sc070_atk); without putting it in `crafts` the client has
    /// no BscDirector for it and BattleUnitManager.PlayAttack NREs, freezing the battle.
    /// </summary>
    private static int[] ExtraEnemySkills(OpeningBattleCast.Member member)
    {
        var preloaded = new HashSet<int>(Game.BattleTiming.SkillsOfRole(member.RoleId));
        if (Game.BattleTiming.FactsOf(member.RoleId) is { } facts) preloaded.Add(facts.CommonAtk);
        preloaded.Add(Game.BattleTiming.CounterOf(member.RoleId));
        var used = new List<int>();
        if (member.Kit is { Length: > 0 }) used.AddRange(member.Kit);
        if (!member.Player && Game.BattleAiTables.Of(member.RoleId) is { } ai)
        {
            used.Add(ai.Atk);
            used.Add(ai.Scraft);
            used.AddRange(ai.Crafts);
            used.AddRange(ai.Arts);
        }
        return used.Where(id => id != 0 && !preloaded.Contains(id) &&
                                Game.BattleTiming.SkillOf(id) is not null)
            .Distinct().ToArray();
    }

    /// <summary>
    /// RoleData.arts is derived from the design role row, but `crafts` is a serialized list the
    /// client preloads alongside it (BattleResUtil.OrderOnePlayreHumRes). A challenge schedule's
    /// kit or an AI table attack not in the role row has to travel here, or the client freezes when
    /// it reaches the skill. Both the initial 201 and the 214 resume carry them.
    /// </summary>
    private static void AddEnemySkillPayload(JsonObject role, OpeningBattleCast.Member member)
    {
        var extraCrafts = ExtraEnemySkills(member);
        if (extraCrafts.Length == 0) return;
        role["crafts"] = JsonNode.Parse(JsonSerializer.Serialize(extraCrafts));
        var scraft = extraCrafts.FirstOrDefault(id =>
            Game.BattleTiming.SkillOf(id)?.SubType == Game.BattleTiming.SubTypeScraft);
        if (scraft != 0) role["default_scraft"] = scraft;
    }

    private static IReadOnlyList<SyncChannels.Reply> FinishBattle(
        ClientConnection conn, Game.IBattleScript battle)
    {
        var gm = conn.Session.HasGmBattle;
        conn.Session.ClearBattleResume();
        if (gm) conn.Session.EndGmBattle();
        if (conn.Session.CurrentTrainingId != 0) return conn.Session.FinishTrainingBattle();
        // 无限之塔 owns its own settlement: stars, the first clear's box, the floor's own prize and the
        // quest that opens the next floor. It has no story row, so it must not fall through to the
        // hand-off branch below (there is none -- StartBattle nulled it).
        if (conn.Session.TowerBattlePending) return conn.Session.FinishTowerBattle();

        // A win settles no quest by itself: the row that opened the fight hands the scene back to
        // the story, and the rows after it belong to an AVG chain that has nobody to report its
        // completion. The battle channel therefore pushes the aftermath AVG and applies the settle
        // rows the chain would have reached -- including an aftermath with no AVG at all. A GM
        // sandbox has no row and must not borrow a pending story pairing.
        //
        // The pairing is read before TryFinish because a loss is the one close that has no
        // settlement to consume it: a chained fight stands on completed_step = N-1 / pending 0
        // while its board plays, so the defeat has to reopen the step the win's twin would have
        // opened, or the map's retry marker is refused client-side and the story point goes dead.
        var isArena = conn.Session.ArenaBattlePending;
        var isDungeon = conn.Session.DungeonBattlePending;
        var isRaid = conn.Session.RaidBattlePending;
        var isChallenge = conn.Session.CurrentChallengeWeekday != 0;
        var handoff = gm || isChallenge || isArena || isDungeon || isRaid
            ? null
            : conn.Session.PendingBattleHandoff();
        if (!battle.TryFinish())
        {
            var stopped = new List<SyncChannels.Reply>
                { new(RpcChannels.S2C_PlayerBattle, S2CEndReward) };
            if (battle is Game.OpeningBattleScript { Defeat: true } && handoff is not null)
                stopped.AddRange(conn.Session.EndLostStoryBattle(handoff.TriggerId));
            // 武斗大会: defeat and retreat both settle the arena ledger here (the 107 after a 102
            // retreat also arrives without TryFinish succeeding); a retreat has Defeat == false.
            if (isArena)
                stopped.AddRange(conn.Session.CompleteArenaBattle(
                    won: false, retreated: battle is Game.OpeningBattleScript { Defeat: false }));
            // 地城探索: a lost (or fled) mob fight ends the run with the penalty settlement; the
            // client then leaves the floor through the complete panel's ExitGame.
            if (isDungeon)
                stopped.AddRange(conn.Session.CompleteDungeonBattle(
                    won: false, retreated: battle is Game.OpeningBattleScript { Defeat: false }));
            // 联战: a lost (or fled) raid fight reopens the room and pays nothing.
            if (isRaid)
                stopped.AddRange(conn.Session.CompleteRaidBattle(
                    won: false, retreated: battle is Game.OpeningBattleScript { Defeat: false }));
            // 世界讨伐: a loss or retreat still closes the armed fight; the damage ledger keeps
            // what the party dealt and the weekday is released so the next attempt is not stuck
            // answering as the old challenge board.
            if (isChallenge)
                stopped.AddRange(conn.Session.CompleteChallengeBattle(
                    (int)Math.Min(int.MaxValue, conn.Session.ChallengeBattle.DamageDealt)));
            return stopped;
        }

        var replies = new List<SyncChannels.Reply> { new(RpcChannels.S2C_PlayerBattle, S2CEndReward) };

        if (isDungeon)
            replies.AddRange(conn.Session.CompleteDungeonBattle(won: true, retreated: false));
        if (isRaid)
            replies.AddRange(conn.Session.CompleteRaidBattle(won: true, retreated: false));
        if (isArena)
            replies.AddRange(conn.Session.CompleteArenaBattle(won: true, retreated: false));
        if (handoff is not null)
            replies.AddRange(conn.Session.SettleStoryBattle(handoff.TriggerId));
        if (conn.Session.CurrentChallengeWeekday != 0)
            replies.AddRange(conn.Session.CompleteChallengeBattle(
                (int)Math.Min(int.MaxValue, conn.Session.ChallengeBattle.DamageDealt)));
        return replies;
    }
}
