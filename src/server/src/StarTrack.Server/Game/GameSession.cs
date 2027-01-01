using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Game;

/// <summary>Story and player resources for one connected client.</summary>
public sealed partial class GameSession
{
    public const uint SwitchCity = 5;
    /// <summary>ExplorationRpcClientCmd.Sync: city/map ints plus the two opened-place lists.</summary>
    public const uint ExplorationSyncReplyCmd = 3;
    /// <summary>ExplorationRpcClientCmd.SwitchMap: the world-map subscene, not the 3D district.</summary>
    public const uint SwitchMap = 6;
    public const uint StartingCityId = 101;
    public const uint StartingMapId = 101;
    /// <summary>商业都市柏斯, where the airship branch lands (quest 104 step 3).</summary>
    public const uint BoseCityId = 301;
    public const uint BoseMapId = 100;
    public const uint PrologueTrigger = 60007;
    /// <summary>序章 journal entry: the opening story's last beat. The daily sign-in waits for it.</summary>
    public const int PrologueQuest = 101;
    public const uint BattleShowLoading = 229;
    /// <summary>
    /// The rate BattleInput carries and the 204 retreat frame repeats. DiscState.HandleDiscLock
    /// locks the Flee button when PlayerBattle.RetreatRate is zero; no design table carries a
    /// per-board retreat rate, so the server lets the player leave any battle and advertises 100%.
    /// </summary>
    public const int RetreatRatePercent = 100;
    public const uint QuestStart = 513;
    public const uint QuestComplete = 514;
    public const uint QuestAbort = 516;
    public const uint QuestStartStep = 528;
    public const uint QuestUpdateStep = 529;
    public const uint QuestCompleteStep = 530;
    /// <summary>
    /// PlayerGeneral Tutorial_UI: one tutorial row id per frame. UIBookTutorial enqueues each id and
    /// derives the book's page count from the queue, so a book of N pages is N frames -- which is why
    /// a multi-page 说明书 needs the server to push the pages the client cannot queue by itself.
    /// </summary>
    public const uint TutorialUi = 528;
    public const uint DistrictEventCheckReply = 4;
    public const uint EnergyUpdate = 513;
    public const uint LevelUpdate = 513;
    public const uint CurrencyUpdate = 513;

    private PlayerProgress _progress = new();
    /// <summary>
    /// Checks and records the chosen 行动代号 on <see cref="_progress"/>, returning false when
    /// another account already holds it. Null while no store is attached (bare test sessions),
    /// where the naming beat has no other accounts to collide with.
    /// </summary>
    private Func<string, bool>? _claimPlayerName;
    private bool _cityEntered;
    /// <summary>
    /// This connection still owes the client the 214 that puts it back into a story fight whose
    /// opening the previous socket left. Set when the progress is attached, cleared by the 144 or
    /// by the first 109; unlike the progress record it is per-login, so the exploration sync asks
    /// for 144 only once.
    /// </summary>
    private bool _battleResumePending;
    /// <summary>
    /// A finished win whose result panel was never closed: an expired record, or an activity win
    /// that the client's 214 cannot rebuild at all. It is kept until the login hook settles its 107,
    /// so a win cannot be lost just because the player came back after the 24h window or because the
    /// server went down between the winning beat and the 109.
    /// </summary>
    private BattleResumeState? _unsettledVictory;
    /// <summary>
    /// Each bag exactly as the last frame this session sent left it on the client, keyed by bag number.
    /// BackpackChangeData compares against it so an unchanged bag stays off the wire.
    /// </summary>
    private readonly Dictionary<int, string> _bagPushed = [];
    /// <summary>
    /// Where each live plain stack last reached the client: (bag, slot) -> amount. A stack that leaves
    /// its bag, or is renumbered because an earlier stack went away, is tombstoned at its old slot --
    /// PlayerBackpack only drops a cell from the lists it derives when a push names that slot with iid
    /// 0. Keyed by slot rather than item id because the warehouse can hold the same item id the bag
    /// holds; bag 2 and the warehouse's bag 3 each name their own stack.
    /// </summary>
    private readonly Dictionary<(int Bag, int Sid), int> _itemPushed = [];
    /// <summary>
    /// The join carousels a story role grant queued before the first city switch. The video shows the
    /// banner on the first city frame, not over the prologue, so the pushes wait for
    /// EnterStartingCity rather than riding the 561 that grants the role.
    /// </summary>
    private readonly List<int> _roleJoinPending = [];
    /// <summary>
    /// Carousel trigger ids owed for master-quartz grants. AddItem is the one grant funnel, so the
    /// announcement is raised there and flushed by the channel that returns the reply batch; it is
    /// deliberately independent of which story/reward/mail path handed the quartz over.
    /// </summary>
    private readonly List<int> _masterQuartzBanners = [];
    /// <summary>
    /// A team-eligible character arrived before the city frame substituted the roster, so the first
    /// city frame owes the client a fresh 514 team order along with the join banner.
    /// </summary>
    private bool _teamOrderPending;

    /// <summary>
    /// Whether a live fight rolls the five-slot AT window. The login gate turns it on from
    /// Gate:RandomAtBonus; a directly constructed session (tests, tooling) stays deterministic.
    /// </summary>
    public bool UseRandomAtBonus { get; set; }

    public string Account { get; set; } = "";
    // The training board is no longer a one-versus-one: its roster is two to six enemies and its party
    // is the account's own characters, so it runs on the same N-vs-N script as the story boards
    // (issue #13, #32).
    public OpeningBattleScript TrainingBattle { get; } = new();
    public OpeningBattleScript OpeningBattle { get; } = new();
    /// <summary>世界讨伐's own script; the story and training instances keep their own boards.</summary>
    public OpeningBattleScript ChallengeBattle { get; } = new();
    /// <summary>地城探索's own script; a mob fight on a dungeon floor uses it, never another mode's board.</summary>
    public OpeningBattleScript DungeonBattle { get; } = new();

    public GameSession()
    {
        // The result panel reads each sepith as Balance - gained, i.e. it wants the "before" number
        // and assumes the balance already holds the reward. It is drawn on S2CEndBattle, which the
        // script writes before the player presses 战斗结束 (cmd 107) -- so paying on 107 showed
        // 0 - 30 = -30. Paying on the winning beat fixes the sign for every row.
        TrainingBattle.BeforeVictoryFrame = PayTrainingRewardBeforeResult;
        // Story boards pay their enemies' gift_group sepith pools the same way: the result panel
        // reads Balance - gained and is drawn from S2CEndBattle, before the 107 settle.
        OpeningBattle.BeforeVictoryFrame = PayStoryBattleBeforeResult;
        // Live fights roll each skill's own ailment chance (全身麻醉 30%, etc.); the authored
        // opening replay and its deterministic tests keep every status the row names.
        OpeningBattle.StatusChanceEnabled = true;
        TrainingBattle.StatusChanceEnabled = true;
        // The 図鑑's watch writer and the 戦績 counter both live on the account, not the board; the
        // engine asks through these so a battle only has to report what happened.
        OpeningBattle.WatchMonster = WatchMonster;
        TrainingBattle.WatchMonster = WatchMonster;
        OpeningBattle.CombatStat = RecordCombatStat;
        TrainingBattle.CombatStat = RecordCombatStat;
        ChallengeBattle.StatusChanceEnabled = true;
        ChallengeBattle.WatchMonster = WatchMonster;
        ChallengeBattle.CombatStat = RecordCombatStat;
        DungeonBattle.StatusChanceEnabled = true;
        DungeonBattle.WatchMonster = WatchMonster;
        DungeonBattle.CombatStat = RecordCombatStat;
        // 武斗大会 uses its own script so an arena 117 never touches the story/training ones.
        ArenaBattle.StatusChanceEnabled = true;
        ArenaBattle.WatchMonster = WatchMonster;
        ArenaBattle.CombatStat = RecordCombatStat;
    }
    /// <summary>The achievement ledger, exposed to tests that pin the stage-star grants.</summary>
    internal IReadOnlyDictionary<int, int> Achieved => _progress.Achievements;

    /// <summary>The per-stage clear ledger, writable for the legacy-save backfill test.</summary>
    internal Dictionary<int, int> TrainingRewards => _progress.TrainingReward;

    public int ActionAp => _progress.ActionAp;
    public int PlayerLevel => _progress.PlayerLevel;
    public int PlayerXp => _progress.PlayerXp;
    public int Cash => _progress.Cash;
    public int Mira => _progress.Mira;

    /// <summary>
    /// The role payload, with each character's build in the arrays RoleData derives its EP ceiling and
    /// quartz attributes from. They are the same state OrbmentSyncData renders, seen from the side that
    /// has to be re-pushed whenever a socket moves. The level rides along because SetRoleGrow composes
    /// the panel's numbers from it, and a character whose Level frame and RoleData disagree shows up as
    /// a card whose 战力 does not match its own stat list. The lock rides along for the same reason: the
    /// 一键解雇 filter and the 喂号 grey-out read RoleData.locked, so a sync that said false would put a
    /// protected character back where the player can burn it.
    /// </summary>
    public string RoleSyncData()
    {
        var orbments = new Dictionary<int, int[]>();
        var quartzes = new Dictionary<int, int[]>();
        var equipment = new Dictionary<int, int[]>();
        var equipmentLevels = new Dictionary<int, int[]>();
        var equipmentItems = new Dictionary<int, string>();
        var levels = new Dictionary<int, int>();
        // A card the 编成 guide holds back is owned but not synced; see RosterHeld.
        var roster = _progress.OwnedRoles.Where(pid => !RosterHeld(pid)).ToList();
        foreach (var pid in roster)
        {
            var build = RoleBuild(pid);
            orbments[pid] = build.Orbment;
            quartzes[pid] = build.Quartz;
            equipment[pid] = build.Equipment;
            equipmentLevels[pid] = build.EquipmentLevels;
            equipmentItems[pid] = build.EquipmentItems;
            levels[pid] = _progress.RoleLevel(pid);
        }
        return StarterData.RoleSyncFor(
            roster, levels,
            orbments: orbments, quartzes: quartzes,
            equipment: equipment, equipmentLevels: equipmentLevels, equipmentItems: equipmentItems,
            lockedRoles: _progress.LockedRoles,
            maxNumber: _progress.RoleMaxNumber, additionalNumber: _progress.RoleAdditionalNumber,
            designOf: _progress.DesignOf,
            deployments: _progress.Deployments,
            crafts: _progress.Crafts,
            attrBonuses: _progress.AttrBonuses,
            behaviors: RoleBehaviors(),
            avatars: _progress.RoleAvatars,
            kizuna: RoleStats.KizunaCardsOf(_progress, roster),
            teamSelect: _progress.TeamSelect);
    }

    /// <summary>
    /// The client's <c>RoleBehavior</c> ids the panels filter on. The cabin crew picker hides every
    /// role where <c>BehaviorInfo.IsInTeam</c> is true; team ids 2/3 cover the starters and the
    /// bottom support row. Cabin roles 11/12/15 are sent so their icons and the busy checks survive
    /// a relogin; the client used to be told an empty behavior for all of them.
    /// </summary>
    private Dictionary<int, int> RoleBehaviors()
    {
        var map = new Dictionary<int, int>();
        // A card saved in any of the five team presets is still "in a team": the 编成, 喂号,
        // 解雇 and cabin-picker rules all use BehaviorInfo.IsInTeam to keep that card reserved.
        for (var team = 1; team <= StarterData.TeamBoards; team++)
            foreach (var pid in TeamOrderPids(team)) map[pid] = 2;
        for (var team = 1; team <= StarterData.TeamBoards; team++)
            foreach (var pid in _progress.SupportSlots(team))
                if (pid > 0 && _progress.OwnedRoles.Contains(pid)) map.TryAdd(pid, 3);
        foreach (var cabin in _progress.Airship.ShipCabins.Values)
        {
            var behavior = cabin.Expedition is not null ? 15
                : cabin.ProduceLines.Count > 0 ? 12
                : 11;
            foreach (var pid in cabin.Crew) map.TryAdd(pid, behavior);
        }
        return map;
    }

    private int RoleBehaviorFor(int pid) => RoleBehaviors().GetValueOrDefault(pid);

    /// <summary>
    /// 564 frames for every role the current team/cabin state marks. Airship replies carry these so
    /// opening the cabin cannot show a team role that a later role update reset to an empty
    /// behavior; RoleUpdateFor carries the same value for one-card refreshes.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> RoleBehaviorReplies() =>
        RoleBehaviors().OrderBy(pair => pair.Key)
            .Select(pair => BehaviorReply(pair.Key, pair.Value))
            .ToList();

    private static SyncChannels.Reply BehaviorReply(int pid, int behavior) =>
        new(RpcChannels.S2C_PlayerRole, RoleChangeBehavior, IntArgs: [(uint)pid],
            Json: [behavior == 0
                ? "{}"
                : JsonSerializer.Serialize(new { id = behavior, is_real = true })]);

    /// <summary>
    /// The three arrays RoleData.SetRoleFormula reads for one character, plus the worn items. The role
    /// panel and the battle team both render from this, so a gear change cannot reach one and miss the
    /// other.
    /// </summary>
    private (int[] Orbment, int[] Quartz, int[] Equipment, int[] EquipmentLevels, string EquipmentItems)
        RoleBuild(int roleId)
    {
        var (orbment, quartz) = OrbmentState.CardArrays(_progress, roleId);
        var (equipment, equipmentLevels) = EquipmentState.InnateArrays(_progress, roleId);
        return (orbment, quartz, equipment, equipmentLevels,
            EquipmentState.WornItemsJson(_progress, roleId));
    }

    /// <summary>
    /// The side the account fields on a training board: every character it can build, ids ascending --
    /// the order the role payload and the team rows sort by -- up to the four the client puts in
    /// TeamRoles[0]. CN03 shows two members on 战斗(1) and CN08 four on 战斗(6)-(10), so a one-strong
    /// party is not what the records play (#13).
    /// </summary>
    public IReadOnlyList<int> TrainingParty() =>
        TrainingBattleCast.PartyOf(TeamRoster, _progress.DesignOf);

    /// <summary>Each party member's own level track, keyed by the instance pid the payload reads it by.</summary>
    public IReadOnlyDictionary<int, int> TrainingPartyLevels() =>
        TrainingParty().ToDictionary(pid => pid, pid => _progress.RoleLevel(pid));

    /// <summary>
    /// The 战技/S技 rows an owned character can actually use. The client rebuilds its craft tab from
    /// craft_learning at the role's rarity/avatar plus the ledger this account has trained; the server
    /// has to hand the same ids to the script or every craft the client names falls back to a common
    /// attack and the auto pool has nothing to choose from.
    /// </summary>
    internal int[] OwnedCrafts(int pid)
    {
        var design = _progress.DesignOf(pid);
        var group = BattleTiming.CraftGroupOf(design);
        if (group == 0 || GrowthTables.RoleOf(design) is not { } meta) return [];
        return GrowthTables.OwnedSkills(group, meta.rarity, meta.avatar, _progress.CraftOf(group))
            .Where(id => BattleTiming.SkillOf(id) is not null)
            .Distinct()
            .ToArray();
    }

    /// <summary>Attach each owned party member's real craft/S list to the board the script runs.</summary>
    private OpeningBattleCast.Cast WithOwnedKits(OpeningBattleCast.Cast cast)
    {
        var members = cast.Members.Select(member =>
        {
            if (!member.Player || !member.Owned || member.Kit is { Length: > 0 }) return member;
            var kit = OwnedCrafts(PlayerPid(member));
            return kit.Length > 0 ? member with { Kit = kit } : member;
        }).ToArray();
        var crafts = new Dictionary<int, int[]>(cast.Crafts);
        var scrafts = new Dictionary<int, int>(cast.Scrafts);
        foreach (var member in members.Where(member => member.Player && member.Owned))
        {
            if (member.Kit is not { Length: > 0 } kit) continue;
            crafts[member.RoleId] = kit;
            var scraft = kit.FirstOrDefault(id =>
                BattleTiming.SkillOf(id)?.SubType == BattleTiming.SubTypeScraft);
            if (scraft != 0) scrafts[member.RoleId] = scraft;
        }
        return cast with { Members = members, Crafts = crafts, Scrafts = scrafts };
    }

    /// <summary>
    /// The story-board variant: merge the owned crafts into whatever the board authored, without
    /// rewriting the craft payload. A story kit can be the arts the beat scripts (the 罗纳德 board),
    /// while the client still rebuilds each character's craft tab from the account -- the auto picker
    /// reads <see cref="OpeningBattleCast.Member.Kit"/> alone, so leaving the owned ids out made every
    /// story auto-battle swing its common attack while CP sat full (bug19).
    /// </summary>
    private OpeningBattleCast.Cast WithOwnedSkills(OpeningBattleCast.Cast cast)
    {
        var members = cast.Members.Select(member =>
        {
            if (!member.Player || !member.Owned) return member;
            var owned = OwnedCrafts(PlayerPid(member));
            if (owned.Length == 0) return member;
            var kit = (member.Kit ?? []).Concat(owned).Distinct().ToArray();
            return member with { Kit = kit };
        }).ToArray();
        return cast with { Members = members };
    }

    /// <summary>
    /// The board a training stage would run. Its trigger row names the group and the scene, its own row
    /// names the enemy species and the level the whole mob column fights at, and the account names the
    /// party. Null when the rows name nothing this server can play. The payout is handed in rather than
    /// read here because the gate asks for the same board before any AP is spent, and what a win pays is
    /// not part of what makes it winnable.
    /// </summary>
    public OpeningBattleCast.Cast? TrainingCast(int stageId, string reward,
        BattleRosters.Roster? preview = null, bool gate = true)
    {
        if (EarlyMainlineData.ExplorationStages.ContainsKey(stageId))
            return ExplorationCast(stageId, reward, preview, gate);
        // 大乱斗 stages are training_event rows without a trigger; their board is generated from
        // the detail line's boss/partners instead of a mob_group row. 连续接战's activity cast is
        // the wave the session's cursor stands on, so a 117 for 战斗 2/2 re-casts wave 2 rather
        // than re-fielding wave 1 under the second header.
        if (!EarlyMainlineData.Training.TryGetValue(stageId, out var stage))
            return ActivityTables.Has(stageId)
                ? ActivityCast(stageId, reward, wave: _activityWaveIndex)
                : null;
        if (!EarlyMainlineData.Triggers.TryGetValue(stage.Number("trigger"), out var trigger)) return null;
        var mobGroupId = trigger.Number("a_battle_mob_group");
        var sceneId = trigger.Number("a_battle_scene");
        var party = TrainingParty();
        var levels = TrainingPartyLevels();
        // One resolver for every training board: the operator overlay, else the embedded library
        // default -- the filmed 1002-1006 boards and the exported seeds are the same record shape now,
        // so the page's roster wins over the default exactly as it always won over the seed. The
        // trigger row owns the battle's group/scene identity (the overlay shapes only the enemy
        // formation), so the resolved roster is pinned to it before the shared adapter fields the cast.
        // The rehearsal hands in the page's unsaved board through `preview`; a live fight always
        // resolves the saved overlay first, then the embedded default.
        if ((preview ?? BoardLibrary.Resolve($"training:{stageId}")) is not { } roster) return null;
        var cast = BoardLibrary.BuildCast(roster with { MobGroup = mobGroupId, Scene = sceneId },
            party, levels, reward, designOf: _progress.DesignOf);
        // The party stands where the 布阵 page put it. Board 1 is the account's fighting team: the
        // team payload is derived from the roster and 263 only picks which board the panel edits, so
        // a row saved on another board is not the one this fight fields.
        return WithOwnedKits(OpeningBattleCast.WithDeploymentAndParty(
            cast, _progress.DeploymentOf(_progress.TeamSelect), roster.Party));
    }

    /// <summary>
    /// The training party's stats, composed the way the client composes them from the same team payload
    /// and keyed by board order. The script and the payload must agree or the HP bar and the damage
    /// numbers tell different stories -- which includes agreeing on the level, so this reads each
    /// character's own track rather than a caller's guess.
    /// </summary>
    public IReadOnlyDictionary<int, BattleTiming.Growth> TrainingPartyStats()
    {
        var party = TrainingParty();
        var levels = TrainingPartyLevels();
        return party.Select((pid, order) => (order, pid))
            .ToDictionary(entry => entry.order,
                entry => WithSupport(entry.order,
                    RoleStats.ComposeBattle(_progress, entry.pid, levels[entry.pid])));
    }

    /// <summary>
    /// The cast and stat map a live <c>StartBattle</c> would hand the engine for one board. Every
    /// branch is the production builder -- the training gate, the story hand-off, the activity
    /// descent or the generic authored adapter -- so the rehearsal cannot field a different board
    /// from the one the same rows would actually fight. Only the clearability gates are skipped:
    /// judging whether a board can be cleared is exactly what the rehearsal is for.
    /// </summary>
    public sealed record Rehearsal(OpeningBattleCast.Cast Cast,
        IReadOnlyDictionary<int, BattleTiming.Growth> Stats, bool Training);

    public Rehearsal? RehearsalCast(string mode, int stageId, BattleRosters.Roster? roster)
    {
        var training = mode == "training";
        OpeningBattleCast.Cast? cast = mode switch
        {
            "training" => TrainingCast(stageId, "", roster, gate: false),
            "story" => roster is { Enemies.Length: > 0 } && EarlyMainlineData.Triggers.ContainsKey(stageId)
                ? PreviewStoryCast(stageId, roster)
                : CastFor(stageId),
            "melee" => roster is { Enemies.Length: > 0 }
                ? ActivityCast(stageId, "", roster, gate: false)
                : ActivityCast(stageId, "", gate: false),
            _ => roster is { Enemies.Length: > 0 } ? AuthoredCast(roster) : null,
        };
        if (cast is null) return null;
        // StartBattle wraps every board this way before handing it to the script; the rehearsal has
        // to do the same or passive/aura statuses would be missing from the prediction.
        cast = WithBattleSkills(cast);
        return new Rehearsal(cast,
            training ? TrainingPartyStats() : CastRoleStats(cast), training);
    }

    /// <summary>
    /// A board outside the modes the server already runs (塔/副本/征服/挑战): the account's own party
    /// opposite the operator's column, through the same authored adapter the training boards use.
    /// Those modes name no group/scene the engine can read yet, so the rehearsal pins the activity
    /// row's CP policy instead of inventing a second one. The scene is only a board width/height and
    /// tile reference here; the members carry their own tiles.
    /// </summary>
    internal OpeningBattleCast.Cast? AuthoredCast(BattleRosters.Roster roster)
    {
        var party = TrainingParty();
        if (party.Count == 0) return null;
        var levels = TrainingPartyLevels();
        var group = roster.MobGroup != 0 ? roster.MobGroup : PreviewMobGroup;
        var scene = roster.Scene != 0 ? roster.Scene : PreviewScene;
        var cast = BoardLibrary.BuildCast(roster with { MobGroup = group, Scene = scene },
            party, levels, "", designOf: _progress.DesignOf);
        return WithOwnedKits(OpeningBattleCast.WithDeploymentAndParty(
            cast, _progress.DeploymentOf(_progress.TeamSelect), roster.Party));
    }

    private const int PreviewMobGroup = 5001;
    private const int PreviewScene = 221;

    /// <summary>
    /// The team slots the client lays out: three starters plus one per 辅助 slot the player's level
    /// has opened (10/12/14/16, the four locks the panel draws). A longer row is not a longer team --
    /// UIFormation fills only that many slots and leaves the rest of the cards in the crew list.
    /// </summary>
    private int TeamSlotCount =>
        3 + (PlayerLevel >= 10 ? 1 : 0) + (PlayerLevel >= 12 ? 1 : 0)
          + (PlayerLevel >= 14 ? 1 : 0) + (PlayerLevel >= 16 ? 1 : 0);

    /// <summary>
    /// The cards a team row may name, in the order <see cref="StarterData.TeamRows"/> lists them:
    /// 非正规 rows and duplicate designs never enter a team (EditTeamRule refuses both), so they must
    /// not eat the free slot the guide leaves either.
    /// </summary>
    private IEnumerable<int> TeamCards() =>
        _progress.OwnedRoles
            .Where(pid => !BattleTiming.NonRegular(_progress.DesignOf(pid)))
            .GroupBy(_progress.RoleFamily)
            .OrderBy(group => group.Key)
            .Select(group => group.Min());

    /// <summary>
    /// The roster the team rows are built from: the account's own list. The 编成 guide used to empty
    /// it so its hand could drag the head card, but the client already sorts cards that sit in a slot
    /// to the end of the crew list (EditTeamRule marks them Define.Select, whose Mask flag outranks
    /// level in UIRoleDataMng.ComparisonMethod). With the real team the head card is the first
    /// unseated one -- the card the hand rests on -- and the 编成 screen shows the members the
    /// official video shows before the drag (CN04 0:23-0:35).
    ///
    /// While the guide is live one slot is left free. The account owns more cards than the panel has
    /// slots as soon as the draw lands, and a drop onto a full team is answered with
    /// EditTeamRule.OperationStatus.TeamSlotFull instead of the 95109 the guide waits for. Leaving the
    /// last slot empty is what the video shows: two members before the drag, three after it.
    /// </summary>
    private IEnumerable<int> TeamRoster =>
        FormationGuidePending && _progress.TeamSelect == 1
            ? TeamCards().Take(Math.Max(1, TeamSlotCount - 1))
            : TeamOrderPids();

    /// <summary>
    /// The login sync's team-order list: all five boards the 编成 dropdown can reach, so
    /// PlayerRole._team has an entry for every TeamSelect the client can pick. The client indexes
    /// that list without a bounds check (GetTeamStarters / GetTeamSubstitues) and the 编成 page's
    /// switch and 返回 button call it; a one-team list made every board 2..5 throw
    /// ArgumentOutOfRangeException and left 返回 dead. A board never saved reads as team 1's story
    /// cast (team 1) or an empty board (teams 2..5), with its two rows always present.
    /// </summary>
    public string TeamOrderData()
    {
        var teams = new List<string?[][]>(StarterData.TeamBoards);
        for (var team = 1; team <= StarterData.TeamBoards; team++) teams.Add(TeamRowsFor(team));
        return JsonSerializer.Serialize(teams);
    }

    /// <summary>One team's two uid rows, the shape Team.SyncTeamOrder reads.</summary>
    private string?[][] TeamRowsFor(int team)
    {
        if (team == 1 && FormationGuidePending)
            return StarterData.TeamRows(TeamCards().Take(Math.Max(1, TeamSlotCount - 1)), _progress.DesignOf);
        return TeamSnapshot.TeamRows(_progress, team);
    }

    private int[] TeamOrderSlots(int team) => TeamSnapshot.TeamOrderSlots(_progress, team);

    private List<int> DefaultTeamPids() => TeamSnapshot.DefaultTeamPids(_progress);

    private IReadOnlyList<int> TeamOrderPids() => TeamSnapshot.TeamOrderPids(_progress, _progress.TeamSelect);

    private IReadOnlyList<int> TeamOrderPids(int team) => TeamSnapshot.TeamOrderPids(_progress, team);

    /// <summary>A story join enters the active team; a gacha pull does not. First empty of the four slots.</summary>
    private void AddTeamMember(int pid)
    {
        var team = _progress.TeamSelect;
        var slots = (int[])TeamOrderSlots(team).Clone();
        if (slots.Contains(pid)) return;
        // The board holds one card per role family, across both rows. A second costume or star rung
        // of a character already seated would be a team the client cannot represent.
        var family = _progress.RoleFamily(pid);
        bool SameFamily(int other) =>
            other > 0 && _progress.OwnedRoles.Contains(other) && _progress.RoleFamily(other) == family;
        if (slots.Any(SameFamily) || _progress.SupportSlots(team).Any(SameFamily)) return;
        var index = Array.IndexOf(slots, 0);
        if (index < 0) return;
        slots[index] = pid;
        _progress.TeamOf(team).Starters = slots;
    }

    /// <summary>
    /// The three story guests, as temporary RoleData. Levels and the S BREAK slot come from the cast
    /// table so the same numbers feed BattleInput's map_deployment, the client's SetMobGrow derivation
    /// and the script's own copy of each unit's stats.
    /// </summary>
    public string OpeningBattleTeamData() => StarterData.BattleTeamFor(
        OpeningBattleCast.Guests.Select(guest => guest.RoleId),
        OpeningBattleCast.Levels,
        OpeningBattleCast.Crafts,
        OpeningBattleCast.Scrafts,
        useDesignMobGrowth: true,
        spellTarry: OpeningBattleCast.Guests.ToDictionary(
            guest => guest.RoleId, guest => guest.SpellTarryChange));

    /// <summary>
    /// Opens the battle-button tutorial for the unit whose turn just started. The frames have to be
    /// in the same batch as the turn frame: the client re-evaluates every badge when a quest frame
    /// arrives, so a badge pushed after the wheel is already up would wait for the next beat.
    ///
    /// Only one beat is live at a time: a player who skips a button gets that quest closed when the
    /// next actor's turn opens, which is also what keeps the wheel from showing two badges at once.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> StartBattleTutorial(int roleId)
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            if (EarlyMainlineData.BattleTutorialFor(roleId) is not { } beat) return replies;
            foreach (var other in EarlyMainlineData.BattleTutorials)
                if (other.Quest != beat.Quest) CloseBattleTutorial(other, replies);
            if (_progress.Quests.ContainsKey(beat.Quest)) return replies;
            replies.AddRange(RunTrigger((uint)beat.Start));
            if (beat.ArmStep > 0) CompleteQuestStep(beat.Quest, beat.ArmStep, replies);
            return replies;
        }
    }

    /// <summary>
    /// The tutorial page the current actor's click should open, or 0 when that beat is not live. The
    /// S BREAK page is pushed with the 发动 click because that is the beat the video flips it at.
    /// </summary>
    public int BattleTutorialPage(int roleId)
    {
        lock (_progress)
        {
            if (EarlyMainlineData.BattleTutorialFor(roleId) is not { Page: > 0 } beat) return 0;
            return _progress.Quests.TryGetValue(beat.Quest, out var quest) &&
                   quest.Status == QuestPending
                ? beat.Page
                : 0;
        }
    }

    /// <summary>
    /// Closes every battle tutorial the fight leaves open. The client reports the craft and art beats
    /// itself when the target is confirmed; the S BREAK's atype-5 row has no client sender, and a
    /// skipped button would otherwise stay pending past the battle.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> CloseBattleTutorials()
    {
        lock (_progress)
        {
            var replies = new List<SyncChannels.Reply>();
            foreach (var beat in EarlyMainlineData.BattleTutorials) CloseBattleTutorial(beat, replies);
            return replies;
        }
    }

    private void CloseBattleTutorial(
        EarlyMainlineData.BattleTutorial beat, List<SyncChannels.Reply> replies)
    {
        if (!_progress.Quests.TryGetValue(beat.Quest, out var quest) || quest.Status != QuestPending)
            return;
        if (quest.PendingStep != 0) CompleteQuestStep(beat.Quest, quest.PendingStep, replies);
        replies.AddRange(RunTrigger((uint)beat.Complete));
    }

    /// <summary>
    /// The cast's stats for the members the account owns, keyed by board order. The server and the
    /// client have to compose the same numbers from the same build, whether the board is a story fight
    /// or a training one -- an owned character is not a special case.
    /// </summary>
    public IReadOnlyDictionary<int, BattleTiming.Growth> CastRoleStats(OpeningBattleCast.Cast cast) =>
        cast.All.Where(member => member.Owned)
            .ToDictionary(member => member.Order,
                member => WithSupport(member.Order,
                    RoleStats.ComposeBattle(_progress, PlayerPid(member), member.Level)));

    /// <summary>
    /// One support slot's composed stats, or null for an empty/invalid slot. The 编成 bottom row is
    /// paired with the starter in the same slot; it is not a battle unit of its own.
    /// </summary>
    private BattleTiming.Growth? SupportStats(int order)
    {
        var slots = _progress.SupportSlots();
        if (order < 0 || order >= slots.Length || slots[order] == 0) return null;
        var pid = slots[order];
        if (!_progress.OwnedRoles.Contains(pid)) return null;
        var design = _progress.DesignOf(pid);
        return BattleTiming.HasRole(design)
            ? RoleStats.Compose(_progress, pid, _progress.RoleLevel(pid))
            : null;
    }

    /// <summary>
    /// RoleUtil.CalculateAndSetSupAddValue: the paired support adds floor(stat * 0.2) of HP/EP/STR/
    /// DEF/ATS/ADF. No SPD/DEX/AGL, and no percentage of the starter's own stats.
    /// </summary>
    private BattleTiming.Growth WithSupport(int order, BattleTiming.Growth stats)
    {
        if (SupportStats(order) is not { } support) return stats;
        return stats with
        {
            MaxHp = stats.MaxHp + support.MaxHp / 5,
            MaxEp = stats.MaxEp + support.MaxEp / 5,
            Str = stats.Str + support.Str / 5,
            Def = stats.Def + support.Def / 5,
            Ats = stats.Ats + support.Ats / 5,
            Adf = stats.Adf + support.Adf / 5,
        };
    }

    /// <summary>
    /// Player-side team_roles for a cast. A guest has no saved build, so it takes the design role's
    /// mob-growth path; an owned character carries the same orbment/quartz/equipment arrays its
    /// character panel uses, and the level it is actually at, or the fight would be played out at Lv1
    /// by a character the panel already shows trained.
    /// </summary>
    public string BattleTeamData(OpeningBattleCast.Cast cast)
    {
        var players = cast.All.Where(member => member.Player).ToList();
        // An owned member travels as its instance pid (the uid the client reports back); a guest has
        // no instance and keeps its design row, which the identity fallback inside DesignOf resolves.
        var pids = players.Select(PlayerPid).ToList();
        var levels = players.ToDictionary(PlayerPid, member => member.Level);
        // The board tables key every override by design row; the payload is keyed by instance pid.
        var crafts = new Dictionary<int, int[]>(cast.Crafts);
        var scrafts = new Dictionary<int, int>(cast.Scrafts);
        foreach (var member in players.Where(member => member.Owned))
        {
            var pid = PlayerPid(member);
            if (cast.Crafts.TryGetValue(member.RoleId, out var memberCrafts)) crafts[pid] = memberCrafts;
            if (cast.Scrafts.TryGetValue(member.RoleId, out var memberScraft)) scrafts[pid] = memberScraft;
            // A story board can carry an owned party without an authored kit; the client would
            // still rebuild its craft tab, but the server's auto picker needs the ids too.
            if (!crafts.ContainsKey(pid))
            {
                var kit = OwnedCrafts(pid);
                if (kit.Length > 0) crafts[pid] = kit;
            }
            if (!scrafts.ContainsKey(pid))
            {
                var scraft = (crafts.GetValueOrDefault(pid) ?? [])
                    .FirstOrDefault(id => BattleTiming.SkillOf(id)?.SubType == BattleTiming.SubTypeScraft);
                if (scraft != 0) scrafts[pid] = scraft;
            }
        }
        var battleAttributes = new Dictionary<int, Dictionary<int, float>>();
        foreach (var member in players.Where(member => member.Owned))
        {
            var pid = PlayerPid(member);
            var design = _progress.DesignOf(pid);
            var effects = StarPlateTables.EffectsFor(
                _progress, pid, AdvanceTables.RoleGroupOf(design));
            if (effects.Count == 0) continue;
            var stats = RoleStats.ComposeBattle(_progress, pid, member.Level);
            var attrs = StarPlateTables.BattleAttributes(stats, effects);
            if (attrs.Count > 0) battleAttributes[pid] = attrs;
        }

        var kizuna = RoleStats.KizunaCardsOf(
            _progress, players.Where(member => member.Owned).Select(PlayerPid));
        if (players.Any(member => !member.Owned))
            return WithSupportAdds(StarterData.BattleTeamFor(pids,
                levels, crafts, scrafts, useDesignMobGrowth: true,
                spellTarry: players.Where(member => member.SpellTarryChange.Count > 0)
                    .ToDictionary(PlayerPid, member => member.SpellTarryChange),
                designOf: _progress.DesignOf,
                battleAttributes: battleAttributes, kizuna: kizuna), cast);

        var orbments = new Dictionary<int, int[]>();
        var quartzes = new Dictionary<int, int[]>();
        var equipment = new Dictionary<int, int[]>();
        var equipmentLevels = new Dictionary<int, int[]>();
        var equipmentItems = new Dictionary<int, string>();
        foreach (var pid in pids)
        {
            var build = RoleBuild(pid);
            orbments[pid] = build.Orbment;
            quartzes[pid] = build.Quartz;
            equipment[pid] = build.Equipment;
            equipmentLevels[pid] = build.EquipmentLevels;
            equipmentItems[pid] = build.EquipmentItems;
        }
        return WithSupportAdds(StarterData.BattleTeamFor(pids,
            levels, crafts, scrafts, orbments: orbments, quartzes: quartzes,
            equipment: equipment, equipmentLevels: equipmentLevels, equipmentItems: equipmentItems,
            designOf: _progress.DesignOf, battleAttributes: battleAttributes, kizuna: kizuna), cast);
    }

    /// <summary>
    /// Adds RoleData's sup_add_* fields to the battle team. The client's SetSupAddValue adds HP/EP to
    /// the bars and shows the other four as support gains; the server's script already fights with
    /// WithSupport applied, so the bars and the damage share one number.
    /// </summary>
    private string WithSupportAdds(string json, OpeningBattleCast.Cast cast)
    {
        if (JsonNode.Parse(json) is not JsonArray root || root.Count == 0 ||
            root[0] is not JsonArray starters) return json;
        var players = cast.All.Where(member => member.Player).OrderBy(member => member.Order).ToList();
        for (var order = 0; order < starters.Count && order < players.Count; order++)
        {
            if (!players[order].Owned || SupportStats(order) is not { } support) continue;
            if (starters[order] is not JsonObject role) continue;
            role["sup_add_hp"] = support.MaxHp / 5;
            role["sup_add_ep"] = support.MaxEp / 5;
            role["sup_add_str"] = support.Str / 5;
            role["sup_add_def"] = support.Def / 5;
            role["sup_add_ats"] = support.Ats / 5;
            role["sup_add_adf"] = support.Adf / 5;
        }
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    private int PlayerPid(OpeningBattleCast.Member member) =>
        member.Pid != 0 ? member.Pid
        : member.Owned ? _progress.PidOf(member.RoleId) : member.RoleId;

    /// <summary>
    /// Ends whichever battle is running on the operator's behalf. The battle scene binds the V key
    /// to the "battle end" GM command, and that is the only route out of a fight that does not go
    /// through NGUI's tutorial click gate.
    /// </summary>
    /// <summary>
    /// True when a live battle has settled account state (payout/quest/defeat) and therefore needs
    /// the full progress flush rather than the battle-resume-only write used between turns.
    /// </summary>
    public bool LiveBattleNeedsFullProgressSave
    {
        get
        {
            foreach (var battle in new[]
                     {
                         TrainingBattle, OpeningBattle, GmBattle, ChallengeBattle,
                         ArenaBattle, DungeonBattle, RaidBattle,
                     })
            {
                if (!battle.Started) continue;
                if (battle.Finished || battle.Defeat) return true;
                if (battle.Victory && !battle.HasNextWave) return true;
            }
            return false;
        }
    }

    public IReadOnlyList<SyncChannels.Reply> ForceEndBattle()
    {
        IBattleScript battle = HasGmBattle
            ? GmBattle
            : CurrentTrainingId != 0 ? TrainingBattle
            : CurrentChallengeWeekday != 0 ? ChallengeBattle : OpeningBattle;
        return battle.ForceEnd();
    }

    /// <summary>
    /// GM test escape hatch (`battle exit`): abandon whichever fight is live instead of forcing a
    /// win. The client GM page sends this then restarts to the login scene; without abandoning first
    /// the saved BattleResume would restore the same frozen board on reconnect. Training keeps no
    /// reward/clear record, matching a retreat, and every script is closed so the next 挑战 is not
    /// refused as "another fight is already live".
    /// </summary>
    public void ForceExitBattle()
    {
        lock (_progress)
        {
            if (HasGmBattle) EndGmBattle();
            if (CurrentTrainingId != 0) AbandonTrainingBattle();
            if (TowerBattlePending) AbandonTowerBattle();
            AbandonPendingBattle();
            if (TrainingBattle.Started) TrainingBattle.CloseSandbox();
            if (OpeningBattle.Started) OpeningBattle.CloseSandbox();
            if (ChallengeBattle.Started) ChallengeBattle.CloseSandbox();
            if (ArenaBattle.Started) ArenaBattle.CloseSandbox();
            if (DungeonBattle.Started) DungeonBattle.CloseSandbox();
            if (RaidBattle.Started) RaidBattle.CloseSandbox();
            _arenaFightOpponent = null;
            _arenaFightSettled = false;
            _dungeonBattlePending = false;
            _raidBattlePending = false;
            CurrentChallengeWeekday = 0;
            _challengeBattleSettled = false;
            ClearBattleResume();
        }
    }

    /// <summary>
    /// The whole bag state, in the shape PlayerBackpack's sync loop consumes: one entry per bag, keyed
    /// by the client's backpack number.
    ///
    /// Quartz cells get two bags because the client reads them through two different lists. A socketed
    /// cell has to sit in 8 -- it is the only bag GetQuartzByBackpackSlotId looks in, and every socket
    /// reference resolves through it -- while a loose one has to sit in 3, a storage bag, because both
    /// OrbmentUtil.GetQuartzsByType and the UIStorage sell panel read the bags IsInBackpack admits. A
    /// move is therefore a pair of writes, and the bag the cell left needs an item-0 entry:
    /// PlayerBackpack only takes a cell out of its derived lists when a push names that slot with iid 0.
    /// A sale reuses that tombstone path, so a sold cell is emitted as iid 0 once and then dropped.
    ///
    /// The full sync at login rebuilds every bag from scratch, so it passes includeTombstones: false:
    /// its handler logs a missing-item error for any iid its item table cannot resolve, 0 included.
    /// </summary>
    public string BackpackData(bool includeTombstones = true) =>
        Frame(Bags(includeTombstones), onlyChanged: false);

    /// <summary>
    /// A change frame: only the bags whose slots moved since the last frame this session sent.
    ///
    /// PlayerBackpack applies every entry it receives as a delta -- new minus old against what it holds
    /// -- and GlobalCarouselHandler.OnRoleRecommendationUpdaterEvent fires the role-shop notifier on
    /// any bag-9 entry whose pre-change count sits below the row's requirement, a zero delta included. A
    /// full-bag resend on an unrelated grant (an achievement paying out mira) is therefore read as "a
    /// letter arrived" and raises 特殊目标 over the reward report, which the official build never shows.
    /// Bags the client already holds are left out instead. Slot numbers are derived from the item table
    /// order, so a grant can renumber the untouched stacks of the same bag; that is why this compares
    /// whole bags rather than individual slots, and why a bag that did move still travels in full.
    /// </summary>
    public string BackpackChangeData() => Frame(Bags(includeTombstones: true), onlyChanged: true);

    private string Frame(Dictionary<int, Dictionary<string, object>> bags, bool onlyChanged)
    {
        var backpackType = new Dictionary<string, object>();
        foreach (var (bag, slots) in bags)
        {
            var section = JsonSerializer.Serialize(slots);
            if (onlyChanged && _bagPushed.TryGetValue(bag, out var pushed) && pushed == section) continue;
            _bagPushed[bag] = section;
            backpackType[bag.ToString()] = new { sid = slots };
        }
        return JsonSerializer.Serialize(new { backpack_type = backpackType });
    }

    private Dictionary<int, Dictionary<string, object>> Bags(bool includeTombstones)
    {
        var bags = new Dictionary<int, Dictionary<string, object>>();
        // Plain items live in client bag 2, the only non-storage bag PlayerBackpack admits to the
        // lists the equipment editor reads. Soul-class stacks go to bag 9: the client's typed
        // BackpackType.Soul count is filed by bag number, and the role shop's soul/coupon readers
        // (FreeCoupon, RoleRecommendationUpdater) only see them there. Remains-class stacks go to
        // bag 6, the bag PanelIdentify lists for 鉴定. Quartz never travels here: a grant becomes a
        // bag cell. Slot numbers start above the cell ids so the two can never collide, and stay
        // global across the bags.
        // The slot is derived from the item id, not from the stack's position in the inventory: a
        // grant of any lower-numbered item would otherwise renumber every later stack, and the client
        // reads a moved stack as a brand-new one (delta = its whole amount). For bag 9 that re-raises
        // the 指名推荐 card on every recruit, which is exactly what the official build never shows.
        // The warehouse uses its own slot range, so the same item id can sit in bag 2 and bag 3 at
        // once and each slot still names one stack.
        static int BagOf(int iid) =>
            BackpackRows.IsSoulItem(iid) ? EquipmentTables.SoulBag
            : IdentifyTables.IsRemains(iid) ? EquipmentTables.RemainsBag
            : EquipmentTables.DungeonBag;
        var slots = new List<(int Bag, int Sid, int Iid, int Amount)>();
        foreach (var (iid, amount) in _progress.Items.OrderBy(pair => pair.Key))
            slots.Add((BagOf(iid), EquipmentTables.PlainItemSlotBase + iid, iid, amount));
        foreach (var (iid, amount) in _progress.StorageItems.OrderBy(pair => pair.Key))
            slots.Add((EquipmentTables.StorageBag, EquipmentTables.StorageItemSlotBase + iid, iid, amount));

        var current = new HashSet<(int Bag, int Sid)>();
        var bagSlots = new Dictionary<int, Dictionary<string, object>>();
        foreach (var (bag, sid, iid, amount) in slots)
        {
            current.Add((bag, sid));
            // A change frame re-sends a whole bag and the client reads every entry as a delta. Bag 9
            // cannot take that: GlobalCarouselHandler.OnRoleRecommendationUpdaterEvent raises the
            // 指名推荐 card (panel_rewardnotifier type 8, "特殊目标 通关！") for any bag-9 entry whose
            // count sat below the row's requirement -- a **zero delta included** -- so re-sending an
            // unchanged 介绍信 stack popped that card on every recruit and AVG reward. An unchanged
            // stack now stays off the wire; a moved or changed one is still sent.
            if (includeTombstones && bag == EquipmentTables.SoulBag &&
                _itemPushed.TryGetValue((bag, sid), out var previous) && previous == amount)
                continue;
            if (!bagSlots.TryGetValue(bag, out var entries))
                bagSlots[bag] = entries = new Dictionary<string, object>();
            entries[sid.ToString()] = Entry(bag, sid, iid, amount,
                EquipmentState.BagAttrs(_progress, iid));
        }
        if (includeTombstones)
        {
            foreach (var ((bag, sid), _) in _itemPushed)
            {
                if (current.Contains((bag, sid))) continue;
                if (!bagSlots.TryGetValue(bag, out var entries))
                    bagSlots[bag] = entries = new Dictionary<string, object>();
                entries[sid.ToString()] = Entry(bag, sid, 0, 0);
            }
        }
        foreach (var (bag, entries) in bagSlots)
            if (entries.Count > 0) bags[bag] = entries;
        // Remember where every live stack went, so the next frame can tombstone it when it moves.
        _itemPushed.Clear();
        foreach (var (bag, sid, _, amount) in slots) _itemPushed[(bag, sid)] = amount;

        foreach (var bag in new[] { OrbmentTables.LooseQuartzBag, OrbmentTables.SocketedQuartzBag })
        {
            var cells = _progress.QuartzCells.Values
                .Where(cell => cell.ItemId != 0 && cell.Bag == bag)
                .ToDictionary(cell => cell.Sid.ToString(), cell => Entry(bag, cell.Sid, cell.ItemId, 1));
            if (includeTombstones)
                foreach (var cell in _progress.QuartzCells.Values.Where(cell => cell.PushedBag == bag &&
                             (cell.Bag != bag || cell.ItemId == 0)))
                    cells[cell.Sid.ToString()] = Entry(bag, cell.Sid, 0, 0);
            if (cells.Count > 0)
            {
                // Loose quartz cells share client bag 3 with ordinary warehouse stacks; merging is
                // what lets both arrive in one 145. Assigning would replace the stack section and
                // make the moved item vanish from the warehouse.
                if (!bags.TryGetValue(bag, out var entries))
                    bags[bag] = entries = new Dictionary<string, object>();
                foreach (var (sid, entry) in cells) entries[sid] = entry;
            }
        }

        var stones = _progress.StarStones.Values
            .Where(stone => stone.ItemId != 0 && stone.Bag == StarStoneTables.Bag)
            .ToDictionary(stone => stone.Sid.ToString(), StarStoneEntry);
        // A spent stone owes the slot an iid-0 entry, exactly like a quartz cell: the client replaces a
        // slot by sid, so an absent one would stay on screen. The row is dropped right after, which is
        // what keeps it to one push.
        foreach (var spent in _progress.StarStones.Values.Where(stone => stone.ItemId == 0))
            stones[spent.Sid.ToString()] = Entry(StarStoneTables.Bag, spent.Sid, 0, 0);
        if (stones.Count > 0) bags[StarStoneTables.Bag] = stones;
        foreach (var spent in _progress.StarStones.Values.Where(stone => stone.ItemId == 0).ToList())
            _progress.StarStones.Remove(spent.Sid);

        // Everything the payload says the client now has, so the next push knows which bags to tombstone.
        // A cell marked 0 has just been paid out and must not survive into the save as an empty slot.
        var sold = _progress.QuartzCells.Values.Where(cell => cell.ItemId == 0).ToList();
        foreach (var cell in _progress.QuartzCells.Values) cell.PushedBag = cell.Bag;
        foreach (var cell in sold) _progress.QuartzCells.Remove(cell.Sid);
        return bags;
    }

    /// <summary>
    /// One bag slot. An item id of 0 is the only thing that makes PlayerBackpack drop a cell from the
    /// lists it derives, so a move has to be written into the bag it arrives in and erased from the one
    /// it leaves. The uid is an identity string the client stores without parsing.
    /// </summary>
    private static object Entry(
        int bag, int sid, int iid, int amount, Dictionary<string, object>? attr = null) => new
    {
        sid,
        iid,
        amount,
        uid = $"{bag}:{sid}",
        attr = attr ?? new Dictionary<string, object>(),
    };

    public void AttachProgress(PlayerProgress progress, PlayerProgressStore? store = null)
    {
        _progress = progress;
        _progressStore = store;
        // The naming beat is the one general command that needs another account's state: the
        // chosen 行动代号 is unique across accounts, and the store owns both the live table and
        // the save database that decide whether one is already taken.
        _claimPlayerName = store is null ? null : name => store.TryClaimPlayerName(Account, progress, name);
        // Saves accepted under the old accept path park a side quest on pending step 1 while the
        // journal's label counts CompletedStep, so the card read 0/N. Settle the accept step for
        // every quest in `accept_settles_first_step` before the first quest sync, so those saves
        // read 1/N without a rollback.
        foreach (var id in EarlyMainlineData.AcceptSettlesFirstStep)
            if (progress.Quests.TryGetValue(id, out var accepted) && accepted.Status == QuestPending &&
                accepted.PendingStep == 1 && accepted.CompletedStep == 0)
            {
                accepted.CompletedStep = 1;
                accepted.PendingStep = 0;
            }
        // A save that walked into a StoryPoint (蒙雷茵废弃矿山 5022, 药品工厂 6042, ...) is parked in
        // a field the world map no longer draws as a city -- those landmarks only exist while a world
        // marker stands on them. Move it to a real city on the same map so the next login does not
        // reload the 探索 field; the story beats stay on the map.
        if (EarlyMainlineData.StoryPointCities.Contains(progress.CityId))
        {
            var map = progress.MapId != 0 ? progress.MapId : EarlyMainlineData.MapForCity(progress.CityId);
            var city = EarlyMainlineData.RealCityOnMap(map, progress.VisitedCities);
            if (city != 0)
            {
                progress.CityId = city;
                progress.VisitedCities.Add(city);
            }
            else
            {
                progress.CityId = (int)StartingCityId;
                progress.MapId = (int)StartingMapId;
                progress.VisitedCities.Add((int)StartingCityId);
                progress.VisitedMaps.Add((int)StartingMapId);
            }
        }
        // Quest 404's flight row 140427 moves the party to 公都亚丹特 (city 401, map 99). A save
        // that played AVG 10352/10353/10354 before the transition existed still sits in Crossbell
        // with map 99 missing; the missing map is the one-time marker, so a later voluntary trip
        // back to Crossbell (99 already visited) is left alone.
        if (progress.Quests.TryGetValue(404, out var remiferia) && remiferia.Status == QuestPending &&
            (remiferia.PendingStep >= 2 ||
                remiferia.PendingStep == 0 && remiferia.CompletedStep >= 1) &&
            !progress.VisitedMaps.Contains(99))
        {
            progress.CityId = 401;
            progress.MapId = 99;
            progress.VisitedCities.Add(401);
            progress.VisitedMaps.Add(99);
        }
        // An older GM grant could park a 分队经验值 token in the bag; it has no use action, so pay
        // its value now, before the first sync reads the level and energy books.
        ConvertTeamExpTokens();
        // A chest achieved while its band was exported as a slice is stale once the full band sets
        // the design threshold; re-lock it before the first achievement sync.
        RelockUnearnedTrainingChests();
        // A GM sandbox is in-memory only and belongs to the socket that armed it.
        _gmBattlePlan = null;
        if (GmBattle.Started) GmBattle.CloseSandbox();
        // A fight left at its opening is the one thing a new login has to be told about before the
        // general sync is asked for. Validate it now: answering checkpoint 17 for a record whose
        // board cannot be rebuilt would strand the client on its battle-loading panel.
        _battleResumePending = false;
        _unsettledVictory = null;
        if (progress.BattleResume is { } resume)
        {
            // A finished activity win has to settle here rather than ride a 214: the client's
            // HandleResume rebuilds a fight scene, and an activity win interrupted between the
            // winning beat and the 109 has none -- it null-references and every later login stalls
            // on the loading panel. Story wins still resume to their result screen.
            var finishedActivityWin = resume.TrainingId != 0 && resume.Phase == BattlePhase.Finished
                && resume.Snapshot?.Victory == true;
            if (resume.Expired(DateTime.UtcNow) || finishedActivityWin)
            {
                // A finished win still owes its 107 settlement -- story via the story settle path,
                // training via its own stage ledger. Everything else is a retreat by the 24h
                // policy and is dropped without touching rewards.
                if (resume.Phase == BattlePhase.Finished && resume.Snapshot?.Victory == true)
                    _unsettledVictory = resume;
                else
                    progress.BattleResume = null;
            }
            else if (!CanRestoreBattle(resume))
            {
                progress.BattleResume = null;
            }
            else
            {
                _battleResumePending = true;
            }
        }
        // A fresh progress means a fresh client: the next change frame owes it every bag.
        _bagPushed.Clear();
        _itemPushed.Clear();
    }

    /// <summary>Whether this connection still owes the client its 214.</summary>
    internal bool HasPendingBattleResume => _battleResumePending;

    private bool CanRestoreBattle(BattleResumeState resume)
    {
        if (resume.TrainingId != 0)
            return TrainingCast(resume.TrainingId, "", gate: false) is not null;
        try
        {
            // 无限之塔's trigger is its floor row, not a story hand-off: the board comes from the
            // roster the floor resolves, so a reconnect has to rebuild it the same way.
            if (EndlessTowerTables.FloorOfTrigger(resume.Handoff.TriggerId) is { } towerFloor)
                return TowerCast(towerFloor) is not null;
            return CastFor(resume.Handoff.TriggerId) is not null;
        }
        catch
        {
            return false;
        }
    }

    private bool IsBattleResumeUsable(BattleResumeState resume) =>
        !resume.Expired(DateTime.UtcNow) && CanRestoreBattle(resume);

    /// <summary>
    /// Runs after AttachProgress on a real login. A finished win that never reached its 107 --
    /// expired, or an activity win the client cannot rebuild a scene for -- is settled through the
    /// same 107 path (quest aftermatch, kills, XP, first-clear rewards already paid on the winning
    /// beat), then the record is cleared. Unfinished/defeat records never reach here: AttachProgress
    /// dropped them as retreats.
    /// </summary>
    internal void SettleExpiredBattleOnLogin()
    {
        if (_unsettledVictory is not { } expired) return;
        _unsettledVictory = null;
        lock (_progress)
        {
            if (!ReferenceEquals(_progress.BattleResume, expired)) return;
            if (expired.TrainingId != 0 && expired.Phase == BattlePhase.Finished &&
                expired.Snapshot?.Victory == true)
            {
                // The record knows which wave of a 连续接战 chain was won; restore the cursor so
                // the ledger below resolves the same cast the result paid for.
                _activityWaveIndex = expired.ActivityWaveIndex;
                _activityFallen = expired.ActivityFallen;
                var replies = new List<SyncChannels.Reply>();
                // What 107 would have recorded after the result panel: this run's kills and the
                // win ledger. The stage's rewards/XP/stars were already paid on the winning beat.
                var waveRoles = ActivityStageRoles(expired.TrainingId);
                if (TrainingCast(expired.TrainingId, "") is { } cast)
                {
                    CreditKills(waveRoles.Count > 0
                            ? waveRoles
                            : cast.Enemies.Select(enemy => enemy.RoleId).ToList(),
                        replies);
                    RecordBattleWin(replies, waveRoles.Count > 0 ? waveRoles.Count : cast.Enemies.Count());
                }
                if (expired.PendingTrainingQuest != 0)
                {
                    var quest = expired.PendingTrainingQuest;
                    CompleteQuest(quest, replies, pushReward: false, payReward: false);
                }
                CurrentTrainingId = 0;
                TrainingBattleStartedId = 0;
                _pendingTrainingQuest = 0;
                _battleGiftRoll = null;
                _progress.TrainingOwner = null;
                ResetActivityWaves();
            }
            else if (expired.Phase == BattlePhase.Finished && expired.Snapshot?.Victory == true &&
                     EndlessTowerTables.FloorOfTrigger(expired.Handoff.TriggerId) is { } towerFloor)
            {
                // A tower win that never reached its 107 still owes the floor. The board is rebuilt
                // from the record and the snapshot is replayed onto it, so the settlement reads the
                // same fallen count the fight ended with -- a flat "Hp is 0" tally would rate 2★
                // where the run rated 3★ off a revive. The frames are dropped: the login sync that
                // follows carries the wallet and bag the payout moved.
                if (TowerCast(towerFloor) is { } towerCast)
                {
                    _pendingTowerFloor = towerFloor.Id;
                    OpeningBattle.Start(towerCast, CastRoleStats(towerCast), null);
                    if (expired.Snapshot is { } towerSnapshot)
                        OpeningBattle.ImportSnapshot(towerSnapshot);
                    FinishTowerBattle();
                }
            }
            else if (expired.Phase == BattlePhase.Finished && expired.Snapshot?.Victory == true &&
                     CanRestoreBattle(expired))
            {
                SettleStoryBattle(expired.Handoff.TriggerId);
            }
            _progress.BattleResume = null;
        }
    }

    /// <summary>
    /// Records the opening StartBattle just sent. The current socket does not need it -- it is in
    /// the fight -- but a later login for the same account will read it back. Only the opening is
    /// stored: <see cref="ClearBattleResume"/> runs on the first 109, so this record can never
    /// rewind an action the server already resolved.
    /// </summary>
    internal void CaptureOpeningResume(BattleHandoff handoff, string inputJson, string roleJson,
        IReadOnlyList<int> atBonusSeedIds, BattleSnapshot snapshot, int trainingId = 0)
    {
        lock (_progress)
        {
            _progress.BattleResume = new BattleResumeState
            {
                Handoff = handoff,
                InputJson = inputJson,
                RoleJson = roleJson,
                AtBonusSeedIds = [.. atBonusSeedIds],
                Snapshot = snapshot,
                Phase = BattlePhase.Opening,
                TrainingId = trainingId,
                ActivityWaveIndex = _activityWaveIndex,
                ActivityFallen = _activityFallen,
            };
            _battleResumePending = false;
        }
    }

    /// <summary>
    /// Replaces the record's snapshot after a beat boundary. The base payloads stay; only the
    /// phase, the pending 211 and the mutable script state move.
    /// </summary>
    internal void CaptureBattleResume(OpeningBattleScript battle, BattlePhase phase,
        string? pendingTurnStartJson = null, string[]? endBattleJson = null)
    {
        lock (_progress)
        {
            if (_progress.BattleResume is not { } resume) return;
            _progress.BattleResume = resume with
            {
                Phase = phase,
                PendingTurnStartJson = pendingTurnStartJson,
                // A result panel resumed by 214 needs the 202's reward object; the fight is over,
                // so the last end frame is the one the result screen must draw.
                EndBattleJson = phase == BattlePhase.Finished
                    ? endBattleJson ?? resume.EndBattleJson
                    : null,
                Snapshot = battle.ExportSnapshot(phase, pendingTurnStartJson),
                PendingTrainingQuest = _pendingTrainingQuest,
                ActivityWaveIndex = _activityWaveIndex,
                ActivityFallen = _activityFallen,
            };
        }
    }

    /// <summary>
    /// A resumed 109 for an AwaitingAction record answers with the 211 the first socket already sent.
    /// It must not run PlayTurnStart again: the AT restore was paid before the break.
    /// </summary>
    internal bool TryReplayPendingTurnStart(out SyncChannels.Reply? reply)
    {
        lock (_progress)
        {
            if (_progress.BattleResume is
                { Phase: BattlePhase.AwaitingAction, PendingTurnStartJson: { } pending })
            {
                reply = new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CStartTurn,
                    Json: [pending]);
                return true;
            }
            reply = null;
            return false;
        }
    }

    internal void ClearBattleResume()
    {
        lock (_progress)
        {
            _progress.BattleResume = null;
            _battleResumePending = false;
        }
    }

    /// <summary>
    /// Answers the client's exploration 144 with the 214 the official protocol uses: a
    /// DataSegment&lt;List&lt;RoleData&gt;&gt; header and body, then BattleInput and BattleInfo in
    /// the body message's second and third string buckets. The client's HandleResume rebuilds every
    /// unit from this and dispatches battle-start, so the next 114/109 continues the same opening.
    /// Returns nothing when there is no usable record; the caller has already answered checkpoint 0
    /// in that case, because AttachProgress validates the record before the general sync.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> ResumeBattle()
    {
        lock (_progress)
        {
            if (!_battleResumePending || _progress.BattleResume is not { } resume) return [];
            if (!IsBattleResumeUsable(resume))
            {
                _progress.BattleResume = null;
                _battleResumePending = false;
                return [];
            }
            // Same cast and the same AT window as the first start. A fresh random strip would make
            // the client's timeline disagree with the script the moment the first turn opens.
            var atBonus = resume.Snapshot is { } snapshot
                ? AtBonusQueue.FromSnapshot(snapshot.AtBonus)
                : new AtBonusQueue(resume.AtBonusSeedIds);
            Game.OpeningBattleScript battle;
            if (resume.TrainingId != 0)
            {
                // Restore 连续接战's wave cursor before anything reads TrainingCast: a run dropped
                // in 战斗 2/2 must rebuild wave 2 with its banked falls, not wave 1.
                _activityWaveIndex = resume.ActivityWaveIndex;
                _activityFallen = resume.ActivityFallen;
                if (TrainingCast(resume.TrainingId, "", gate: false) is null)
                {
                    _progress.BattleResume = null;
                    _battleResumePending = false;
                    return [];
                }
                // A resumed training run is still the same attempt: the AP/entrance count was
                // already spent by ExecuteTraining, so only the owner lock is re-granted here.
                CurrentTrainingId = resume.TrainingId;
                TrainingBattleStartedId = resume.TrainingId;
                _progress.TrainingOwner = _trainingOwner;
                _pendingTrainingQuest = resume.PendingTrainingQuest;
                var trainingCast = TrainingCast(resume.TrainingId,
                    TrainingBattleReward(resume.TrainingId), gate: false)!;
                TrainingBattle.Start(trainingCast, TrainingPartyStats(), atBonus);
                TrainingBattle.HasNextWave =
                    ActivityTables.ById.TryGetValue(resume.TrainingId, out var resumedStage) &&
                    ActivityHasNextWave(resumedStage);
                if (resume.Snapshot is { } trainingSnapshot)
                    TrainingBattle.ImportSnapshot(trainingSnapshot);
                battle = TrainingBattle;
            }
            else if (EndlessTowerTables.FloorOfTrigger(resume.Handoff.TriggerId) is { } towerFloor)
            {
                // 无限之塔's record names the floor's own a_battle_enable row instead of a story
                // hand-off; arming the floor is what lets the 107 settle the same board.
                _pendingTowerFloor = towerFloor.Id;
                if (TowerCast(towerFloor) is not { } towerCast)
                {
                    _pendingTowerFloor = 0;
                    _progress.BattleResume = null;
                    _battleResumePending = false;
                    return [];
                }
                OpeningBattle.Start(towerCast, CastRoleStats(towerCast), atBonus);
                if (resume.Snapshot is { } towerSnapshot)
                    OpeningBattle.ImportSnapshot(towerSnapshot);
                battle = OpeningBattle;
            }
            else
            {
                if (CastFor(resume.Handoff.TriggerId) is not { } cast)
                {
                    _progress.BattleResume = null;
                    _battleResumePending = false;
                    return [];
                }
                OpeningBattle.Start(cast, CastRoleStats(cast), atBonus);
                if (resume.Snapshot is { } storySnapshot)
                    OpeningBattle.ImportSnapshot(storySnapshot);
                RestorePendingBattle(resume.Handoff);
                battle = OpeningBattle;
            }
            _battleResumePending = false;
            var payload = BattleChannel.ResumePayload(resume, battle);
            var frames = new List<SyncChannels.Reply>
            {
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CResume,
                    Json: ["1"], ZeroId: true),
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CResume,
                    Json: [payload.RoleJson, payload.InputJson, payload.InfoJson], ZeroId: true),
                // RoleData.status_flag gates the wheel; PlayerStatus's own pool draws the icons and
                // countdowns, so the same statuses have to be appended after the resume body.
            };
            frames.AddRange(battle.ResumeStatusFrames());
            if (resume.Phase == BattlePhase.Finished && resume.EndBattleJson is { Length: > 0 } end)
                frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle, Json: end));
            // A win/defeat resolved before the client's 107 was stored at AwaitingAction. The 214's
            // finish flag alone would take ResumeState to TurnEnd with no reward payload; replaying
            // the 202 it missed is what opens the result panel again (test_61's training 1203).
            else if (resume.Phase != BattlePhase.Finished && battle.Victory)
                frames.Add(battle.VictoryEndReply());
            else if (resume.Phase != BattlePhase.Finished && battle.Defeat)
                frames.Add(battle.DefeatEndReply());
            return frames;
        }
    }

    /// <summary>The aggregate persistence writes. Only ever read from this session's own socket loop.</summary>
    public PlayerProgress Progress => _progress;

    /// <summary>QuestSyncData shape consumed by PlayerQuest.HandleSyncCmd.</summary>
    public string QuestSyncData()
    {
        lock (_progress)
        {
            // The initial sync is also the first reading after an offline crossover. Retire the
            // previous cycle before serialising so the client never has to see a stale daily.
            EnsureDailyQuestsLocked(DateTime.UtcNow);
            var quests = _progress.Quests.Values.ToDictionary(
                q => q.Id.ToString(),
                q => new
                {
                    id = q.Id,
                    status = q.Status,
                    completed_step = q.CompletedStep,
                    pending_step = q.PendingStep,
                    // Quest.cs:25 reads this through the same LuaTableConverter as the UpdateStep push,
                    // so a reconnect restores the journal's killed/count line instead of showing 0.
                    pending_step_data = q.PendingStep != 0 && q.KilledMobs.Count > 0
                        ? (object)PendingStepData(q)
                        : null,
                });
            return JsonSerializer.Serialize(new { quests });
        }
    }

    /// <summary>The QuestPendingStepData object: killed_mobs is what CheckQuestMobCondition reads.</summary>
    internal static object PendingStepData(PlayerProgress.QuestProgress quest) =>
        new
        {
            killed_mobs = quest.KilledMobs,
            won_battles = new Dictionary<int, bool>(),
        };

    /// <summary>EnergySyncData shape consumed by PlayerEnergy.HandleSyncCmd.</summary>
    public string EnergySyncData()
    {
        var arena = EnergyTables.RowFor(16);
        return JsonSerializer.Serialize(new
        {
            energies = new Dictionary<string, object>
            {
                [EnergyTables.Action.ToString()] = ActionEnergyFrame(),
                ["16"] = Energy(16, arena.EnergyDefault, arena.CapDefault),
                // The 无限之塔 keys are an ordinary energy row, and <c>GetEnergy</c> answers 0 for an id
                // the sync never named -- so a client that was not handed 4096 reads an empty pool, and
                // an update push for it would be dropped as unknown. The panel's own refresh is the
                // same reading, so the login value is not a guess it has to catch up with.
                [EndlessTowerTables.EnergyType.ToString()] = KeyEnergyFrame(),
            },
        });
    }

    public string CurrencySyncData()
    {
        var currencies = new Dictionary<string, object>
        {
            ["1"] = Currency(1, _progress.Cash),
            ["16"] = Currency(16, _progress.Mira),
        };
        // A 513 update only lands on a type the wallet already holds (PlayerCurrency.HandleUpdateCmd
        // skips unknown keys), and every battle win pays sepiths 32..38. Seeding the seven at zero
        // is what lets their first update show without a relogin; the GM console's `currency 32`
        // rides the same frame.
        for (var type = 32; type <= 38; type++)
            currencies[type.ToString()] = Currency(type, _progress.ExtraCurrencies.GetValueOrDefault(type));
        foreach (var (type, amount) in _progress.ExtraCurrencies)
            currencies[type.ToString()] = Currency(type, amount);
        return JsonSerializer.Serialize(new { currencies });
    }

    /// <summary>
    /// The <c>level</c> row the account's own frame names. Nothing in the design tables selects it --
    /// the account is not a role row -- but its caps are evidenced: the top bar reads 下一级 260 at
    /// LV003, 700 at LV004, 1000 at LV005 and 1280 at LV006 (CN05 f_0177, CN06 f_0055/f_0310/f_0706),
    /// and row 1 is the only level row holding 200/300/500/700/1000/1300 at Lv1..6.
    /// </summary>
    private const int AccountLevelCurve = 1;

    /// <summary>
    /// The whole level book, one frame per track the account owns. A frame's <c>id</c> is the
    /// <c>level</c> row its caps come from (Level.cs:29), and for a character that row is the one its own
    /// design row names -- the account walks row 1, 克洛伊 walks 116. One id for every frame is why an
    /// exp bar reads the wrong next threshold, and one lv for every frame is why a trained character
    /// would log back in at the level it arrived at.
    /// </summary>
    public string LevelSyncData()
    {
        var levels = new Dictionary<string, object>
        {
            [PlayerLevelUid] = Level(AccountLevelCurve, 1, PlayerLevelUid, _progress.PlayerLevel, _progress.PlayerXp),
            [BracerLevelUid] = Level(AccountLevelCurve, 16, BracerLevelUid, 1, 0),
        };
        foreach (var pid in _progress.OwnedRoles)
            levels[pid.ToString()] = RoleLevelFrame(pid);
        return JsonSerializer.Serialize(new { levels });
    }

    /// <summary>One character's Level frame, as both the login sync and the single-frame pushes send it.</summary>
    private object RoleLevelFrame(int pid) =>
        Level(BattleTiming.LevelRowOfRole(_progress.DesignOf(pid)), 32, pid.ToString(),
            _progress.RoleLevel(pid), _progress.RoleXp(pid));

    private static object Level(int id, int type, string uid, int level, int xp) => new
    {
        id,
        type,
        uid,
        lv = level,
        xp,
    };

    /// <summary>
    /// Epoch seconds of the action-point clock. A seam only so tests can walk the countdown without
    /// waiting six minutes a point; every live path reads the wall clock.
    /// </summary>
    internal Func<int> ActionClock { get; set; } =
        static () => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// The action-point pool as <c>Energy.Refresh</c> reads it: one point per <c>autofill_param</c>
    /// seconds toward the display cap, and the seconds already walked toward the next point as the
    /// bias. Reading never moves the stored pair, so the login sync and the top bar's polling cannot
    /// turn into a save; a spend banks the credit through <see cref="PayActionAp"/> first.
    /// </summary>
    internal (int Ap, int Bias) ActionPool() => ActionPoolAt(ActionClock());

    internal (int Ap, int Bias) ActionPoolAt(int now)
    {
        var row = EnergyTables.ActionRow;
        var cap = _progress.ActionApCap;
        var ap = _progress.ActionAp;
        // An unstamped pool has never been banked and a pool at or over its display cap accrues
        // nothing: Energy.Refresh returns without moving either.
        if (_progress.ActionApStamp == 0 || ap >= cap || row.autofill_type != 0)
            return (ap, 0);
        if (!int.TryParse(row.autofill_param, NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var param) || param <= 0 || row.autofill_amount <= 0)
            return (ap, 0);
        var span = Math.Max(0, now - _progress.ActionApStamp);
        ap += span / param * row.autofill_amount;
        return ap >= cap ? (cap, 0) : (ap, (int)(span % param));
    }

    /// <summary>
    /// Banks the accrual the clock has produced so far, residual included, and returns the pooled
    /// value. Only the paths that change the pool call this -- a reward is added to the accrued
    /// value rather than to a stale one, and the countdown keeps the seconds it had already walked.
    /// </summary>
    private int BankActionPool()
    {
        var now = ActionClock();
        var (ap, bias) = ActionPoolAt(now);
        _progress.ActionAp = ap;
        _progress.ActionApStamp = now - bias;
        return ap;
    }

    /// <summary>
    /// Pays a cost out of the pool. False leaves the stored pair alone: a refusal costs nothing and
    /// the next reading still sees the same accrual. Internal so the pool's own tests can pay
    /// without standing up a training stage or a dungeon.
    /// </summary>
    internal bool PayActionAp(int cost)
    {
        var now = ActionClock();
        var (ap, bias) = ActionPoolAt(now);
        if (ap < cost) return false;
        _progress.ActionAp = ap - cost;
        _progress.ActionApStamp = now - bias;
        return true;
    }

    /// <summary>One action-point frame as the clock reads it now: pooled value, cap and bias.</summary>
    private object ActionEnergyFrame()
    {
        var (ap, bias) = ActionPool();
        return Energy(EnergyTables.Action, ap, _progress.ActionApCap, bias);
    }

    private SyncChannels.Reply ActionEnergyUpdate() =>
        new(RpcChannels.S2C_PlayerEnergy, EnergyUpdate,
            Json: [JsonSerializer.Serialize(ActionEnergyFrame())]);

    private static object Energy(int type, int energy, int cap, int bias = 0) => new
    {
        type,
        energy,
        energy_cap = cap,
        refresh_time_bias = bias,
        autofill_enabled = true,
    };

    private static object Currency(int type, int amount) => new
    {
        type,
        amount_r = 0,
        amount_v = amount,
    };

    private bool IsQuestCompleted(int id) =>
        _progress.Quests.TryGetValue(id, out var q) && q.Status == 4;

    private bool IsQuestPendingAt(int id, int step) =>
        _progress.Quests.TryGetValue(id, out var q) && q.Status == 3 && q.PendingStep == step;

    private bool IsQuestCompletedStep(int id, int step) =>
        _progress.Quests.TryGetValue(id, out var q) && q.Status == 3 &&
        q.PendingStep == 0 && q.CompletedStep == step;

    private bool IsQuestStepTriggerReady(int id, int step) =>
        _progress.Quests.TryGetValue(id, out var q) && q.Status == 3 &&
        (q.PendingStep == step || IsQuestCompletedStep(id, step));

    private PlayerProgress.QuestProgress GetOrCreateQuest(int id) =>
        _progress.Quests.TryGetValue(id, out var q) ? q : (_progress.Quests[id] = new PlayerProgress.QuestProgress(id));

    /// <summary>Read-only count for the battle channel's item gate.</summary>
    public int ItemCountOf(int id)
    {
        lock (_progress)
        {
            return ItemCount(id);
        }
    }

    /// <summary>Spend one battle item before the action is streamed; false leaves the turn untouched.</summary>
    public bool ConsumeItem(int id)
    {
        lock (_progress)
        {
            if (ItemCount(id) < 1) return false;
            AddItem(id, -1);
            return true;
        }
    }

    /// <summary>The 145 push that makes the client's bag row drop the consumed stack.</summary>
    public SyncChannels.Reply BackpackUpdateReply() => BackpackReply();

    /// <summary>
    /// Records the announcement a master-quartz grant owes. AddItem is the one funnel every grant
    /// path crosses (story giftbox, mail, mall, achievement reward, identify), so the banner is
    /// decoupled from the story: a quartz the client has never heard of still gets the generic
    /// 「获得新核心回路」 notifier 26.
    /// </summary>
    private void NoteMasterQuartzGrant(int itemId)
    {
        if (MasterQuartzBanner(itemId) is var trigger && trigger != 0 &&
            !_masterQuartzBanners.Contains(trigger))
            _masterQuartzBanners.Add(trigger);
    }

    /// <summary>The banner frames the current request owes and has not sent yet.</summary>
    internal IReadOnlyList<SyncChannels.Reply> TakeMasterQuartzBanners()
    {
        lock (_progress)
        {
            if (_masterQuartzBanners.Count == 0) return [];
            var replies = _masterQuartzBanners.Distinct()
                .Select(trigger => TriggerPush((uint)trigger)).ToArray();
            _masterQuartzBanners.Clear();
            return replies;
        }
    }

    internal void AddItem(int id, int amount)
    {
        // 素材猎人 counts acquisitions, not the bag's current stack: spending a material later in
        // the day must not take yesterday's daily achievement back below its threshold.
        if (amount > 0 && AchievementTables.MaterialItems.Contains(id))
            _progress.DailyAchievements.MaterialsCollected += amount;

        // A quartz is a bag cell rather than a stack: the socket editor inserts cells by sid and the
        // storage panel sells them one by one. A grant raises that many loose cells, and a deduction
        // (no shipped cost row prices a quartz) retires loose cells through the tombstone the next
        // backpack push carries. A socketed cell is never spendable, so it is not considered.
        if (OrbmentTables.QuartzForItem(id) is not null)
        {
            if (amount > 0)
            {
                NoteMasterQuartzGrant(id);
                for (var i = 0; i < amount; i++)
                    OrbmentState.AddCell(_progress, id, OrbmentTables.LooseQuartzBag);
            }
            else
            {
                for (var i = 0; i < -amount; i++)
                {
                    var cell = _progress.QuartzCells.Values
                        .Where(cell => cell.ItemId == id && cell.Bag == OrbmentTables.LooseQuartzBag)
                        .MinBy(cell => cell.Sid);
                    if (cell is null) return;
                    cell.ItemId = 0;
                }
            }
            return;
        }

        // A 星石 is a bag cell for a harder reason than a quartz: the client keys stones by the backpack
        // uid and reads attr["star_stone"] off the entry, so a stack would be logged as 「此星石為舊版
        // 道具，請銷毀」 and never reach the stone panel (PlayerBackpack.cs:1218-1230).
        if (StarStoneTables.DesignOfItem(id) is { } stoneDesign)
        {
            if (amount > 0)
            {
                for (var i = 0; i < amount; i++)
                    QueueStarStone(_progress.AddStarStone(id, stoneDesign, Random.Shared).Sid);
            }
            else
            {
                for (var i = 0; i < -amount; i++)
                {
                    var stone = _progress.StarStones.Values
                        .Where(entry => entry.ItemId == id && entry.Bag == StarStoneTables.Bag)
                        .MinBy(entry => entry.Sid);
                    if (stone is null) return;
                    stone.ItemId = 0;
                    QueueStarStoneRemoval(stone.Sid);
                }
            }
            return;
        }

        _progress.Items.TryGetValue(id, out var current);
        var next = current + amount;
        // A stack that reaches zero leaves the bag instead of lingering as an empty slot the client
        // would still list.
        if (next > 0) _progress.Items[id] = next;
        else _progress.Items.Remove(id);
    }

    /// <summary>
    /// Level.CalcNewLv for the account's own track: the gain is spent against each level's cap in turn
    /// and the walk stops where the experience runs out, so every threshold is row 1's, not a constant
    /// the server keeps to itself.
    ///
    /// Every level crossed also pays that level's display cap into the AP pool: CN44 85→203 at
    /// 115→118, CN37 72→178 at 103→106, CN67 118→269 at 148→151. The pool is exceedable, so the
    /// grant adds to what is held instead of setting the pool to the cap. Returns whether the
    /// account leveled, so the caller can push the new energy frame (the top bar records the level-up
    /// and the refill in the same instant).
    /// </summary>
    internal bool GrantPlayerXp(int amount)
    {
        var before = _progress.PlayerLevel;
        var (lv, xp) = BattleTiming.Curve(AccountLevelCurve)
            .AddXp(_progress.PlayerLevel, _progress.PlayerXp, amount);
        _progress.PlayerLevel = lv;
        _progress.PlayerXp = xp;
        if (lv != before)
        {
            var ap = BankActionPool();
            for (var level = before + 1; level <= lv; level++)
                ap += EnergyTables.ActionCapFor(level);
            _progress.ActionAp = Math.Clamp(ap, 0, EnergyTables.ActionRow.ClampMax);
            // Level achievements are trigger 3600 rows; their next poll has to re-evaluate.
            MarkAchievementsDirty();
        }
        return lv != before;
    }

    /// <summary>
    /// The exploration sync: where the player is now, plus the two places the slice opens. The
    /// client rebuilds LastCityID/LastMapID from these ints, so a save that the story moved to
    /// 商业都市柏斯 must not be answered with the prologue's Crossbell pair.
    /// </summary>
    public SyncChannels.Reply ExplorationSyncReply()
    {
        lock (_progress)
        {
            var city = _progress.CityId == 0 ? (int)StartingCityId : _progress.CityId;
            var map = _progress.MapId == 0 ? (int)StartingMapId : _progress.MapId;
            var cities = new Dictionary<int, bool> { [101] = true };
            var maps = new Dictionary<int, bool> { [101] = true };
            cities[city] = true;
            maps[map] = true;
            foreach (var visited in _progress.VisitedCities) cities[visited] = true;
            foreach (var visited in _progress.VisitedMaps) maps[visited] = true;
            // Story points travel with their world markers, not as cities. Keeping 蒙雷茵废弃矿山 out
            // of city_list leaves the landmark to WorldMapInfo.OpenCity, so tapping it plays the beat
            // on the map instead of entering a field that has nothing but an 探索 button.
            foreach (var storyPoint in EarlyMainlineData.StoryPointCities) cities.Remove(storyPoint);
            // The third int is PlayerExploration.IsReconnected. Setting it makes the district ask
            // for 144, which is the only cold-start request that leads to the 214 resume.
            return new(RpcChannels.S2C_PlayerExploration, ExplorationSyncReplyCmd,
                IntArgs: [(uint)map, (uint)city, (uint)(_battleResumePending ? 1 : 0)],
                Json: [JsonSerializer.Serialize(new { city_list = cities, map_list = maps })]);
        }
    }

    /// <summary>The client's world-map travel report (exploration 96): [map, city] in that order.</summary>
    public void UpdateLocation(int city, int map)
    {
        lock (_progress)
        {
            if (city > 0)
            {
                // A marker-only story point (蒙雷茵废弃矿山 5022 …) is not a place the save can stand
                // in: its world_event rows are action_time 1, so the beat plays on the map and the
                // client never enters. A report that names one anyway (an old quest guide whose
                // form_type said District, or any other stray path) lands on a real city of the same
                // map instead, which is also where the next login would put it.
                if (EarlyMainlineData.IsMarkerOnlyCity(city))
                    city = EarlyMainlineData.RealCityOnMap(
                        map > 0 ? map : EarlyMainlineData.MapForCity(city), _progress.VisitedCities);
                if (city > 0)
                {
                    _progress.CityId = city;
                    _progress.VisitedCities.Add(city);
                }
            }
            if (map > 0)
            {
                _progress.MapId = map;
                _progress.VisitedMaps.Add(map);
            }
        }
    }

    /// <summary>
    /// The same report, answered. Landing on a story city for the first time pops its 说明书 page:
    /// the world-map leg is client-native (HandleSwitchMap only reports the new pair), so this is
    /// the one moment the server learns the airship actually arrived. The page is marked seen so a
    /// later login does not show it again.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> LocationReport(int city, int map)
    {
        lock (_progress)
        {
            UpdateLocation(city, map);
            var replies = new List<SyncChannels.Reply>();
            if (EarlyMainlineData.WorldTutorialFor(city, map) is { } tutorial &&
                _progress.Quests.TryGetValue(tutorial.Quest, out var quest) &&
                quest.Status == QuestPending &&
                (quest.PendingStep == tutorial.Step ||
                    quest.PendingStep == 0 && quest.CompletedStep == tutorial.Step) &&
                _progress.SeenTutorials.Add(tutorial.Page))
            {
                replies.Add(new(RpcChannels.S2C_PlayerGeneral, TutorialUi,
                    IntArgs: [(uint)tutorial.Page]));
            }
            // Map 201/100 is reported both when the client switches to the Liberl region and when
            // it lands in Grancel. The switch is the world-sail click that advances 9015 to its
            // landing phase (「到达利贝尔的首都格兰赛尔上空，降落吧！」); the landing's world
            // event 52105 closes it. 90151/90152 are CheckCompletedStep gates, so the phase is the
            // completed step: 1 on the Crossbell side, 2 on the Liberl side.
            if (_progress.Quests.TryGetValue(201, out var main) &&
                main.Status == QuestPending && main.PendingStep == 4 &&
                _progress.Quests.TryGetValue(9015, out var liv) &&
                liv.Status == QuestPending)
            {
                if (city == 201 && map == 100 && liv.CompletedStep < 2)
                    replies.AddRange(RunTrigger(95152));
                // 101/101 is both the city map and the Crossbell world map. A guide left on the
                // Liberl half is wrong in either place: phase 1 points at the city entry and the
                // world-sail control again.
                else if (city == 101 && map == 101 && liv.CompletedStep >= 2)
                {
                    _progress.Quests.Remove(9015);
                    OpenLivGuide(replies);
                }
            }
            // PlayerTrigger only rechecks TriggerTogglable on a condition-change event. Re-announce
            // the live step after the scene pair changes so the map panels built at this moment
            // draw 90151/90152 instead of waiting for an unrelated quest click.
            replies.AddRange(LivGuideRefresh());
            return replies;
        }
    }

    /// <summary>
    /// The free-travel city switch (Exploration cmd 48). The client's daily-quest prompt carries
    /// only the city id; HandleSwitchCity expects [city, map], so the map comes from
    /// exploration_city. A city the account has never visited is refused: the daily list only
    /// offers unlocked cities, and the server repeats that gate before moving the scene. A live
    /// quest's own markers widen that set -- 303's 选择地点 sends the player to 蔡斯 (501) before
    /// the account has ever stood there.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleSwitchCity(int city)
    {
        lock (_progress)
        {
            if (!_progress.VisitedCities.Contains(city) && !QuestMarkerCity(city)) return [];
            var map = EarlyMainlineData.MapForCity(city);
            if (map == 0) return [];
            // Quest 763's guide used to name 5022 蒙雷茵废弃矿山 as a district, so 「前往」 asked for
            // exactly this switch and walked the player into the mine's field. A marker-only story
            // point answers with a real city on the same map instead.
            if (EarlyMainlineData.IsMarkerOnlyCity(city))
            {
                city = EarlyMainlineData.RealCityOnMap(map, _progress.VisitedCities);
                if (city == 0) return [];
            }
            var replies = new List<SyncChannels.Reply>();
            MoveCity(city, map, replies);
            return replies;
        }
    }

    /// <summary>Whether a live quest's markers name this city (the story's travel destination).</summary>
    private bool QuestMarkerCity(int city) =>
        _progress.Quests.Values.Any(quest => quest.Status == QuestPending &&
            EarlyMainlineData.MarkerCitiesFor(quest.Id).Contains(city));

    /// <summary>
    /// The one path a story/battle city move takes: persist the pair, rebuild the client's city/map
    /// list, then change the 3D scene. A free-travel report has already moved the client itself and
    /// only calls <see cref="UpdateLocation"/>; this is its server-initiated twin.
    /// </summary>
    internal void MoveCity(int city, int map, List<SyncChannels.Reply> replies)
    {
        _progress.CityId = city;
        _progress.MapId = map;
        _progress.VisitedCities.Add(city);
        _progress.VisitedMaps.Add(map);
        AddExplorationSync(replies);
        replies.Add(new(RpcChannels.S2C_PlayerExploration, SwitchCity,
            IntArgs: [(uint)city, (uint)map], Json: []));
    }

    /// <summary>
    /// The first approved trigger also puts the player where the story says they are: while the
    /// prologue AVG plays, the district loads underneath it.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> EnterStartingCity()
    {
        if (_cityEntered) return [];
        _cityEntered = true;
        var replies = new List<SyncChannels.Reply>();
        // Only the prologue AVG waits for this frame (SceneExploration.OnPanelLoaded plays it while
        // quest 101 is open). An account past the prologue already put itself into the district on
        // login, and the frame then arrives mid-session: ChangeToCity tears the current panels down,
        // which lost the achievement claim's reward reply and left its loading key spinning. The
        // join-banner queue below is not prologue-only, so it still has to go out either way.
        if (!IsQuestCompleted(PrologueQuest))
        {
            _progress.CityId = (int)StartingCityId;
            _progress.MapId = (int)StartingMapId;
            replies.Add(new(RpcChannels.S2C_PlayerExploration, SwitchCity,
                IntArgs: [StartingCityId, StartingMapId], Json: []));
        }
        // A story grant that happened before the first city frame queued its join banner. The team
        // order goes first: the client draws the banner over the roster the beat is about, and the
        // role that just joined is already team-eligible.
        if (_teamOrderPending || _roleJoinPending.Count > 0)
        {
            replies.Add(TeamOrderReply());
            _teamOrderPending = false;
        }
        foreach (var trigger in _roleJoinPending.Distinct())
            replies.Add(TriggerPush((uint)trigger));
        _roleJoinPending.Clear();
        return replies;
    }

    /// <summary>
    /// The eight [capacity, quantity, buyCapacityLimit, buyCapacity] rows SetBackpackInfo indexes by
    /// BackpackType. Every bag is read through <see cref="BackpackRows"/>, because a row is not the bag
    /// key the payload's first string is written under -- and the panels' full-bag gates read rows.
    /// </summary>
    public string BackpackInfoData() => JsonSerializer.Serialize(
        Enumerable.Range(1, BackpackRows.Count)
            .Select(row => new[]
            {
                BackpackRows.CapacityOf(_progress, row),
                BackpackRows.QuantityOf(_progress, row),
                BackpackRows.BuyLimitOf(row),
                BackpackRows.BuysOf(_progress, row),
            }));
}
