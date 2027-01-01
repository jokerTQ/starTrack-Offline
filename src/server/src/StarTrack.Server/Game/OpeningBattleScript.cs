using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// CN01's opening fight, run off the design tables instead of a transcript.
///
/// What stays scripted is the story: which skill each unit reaches for, in what order. Everything
/// else is computed the way the client computes it -- BattleTiming.MobGrowth for the stats, the
/// skill row for the cost, power, tarry and statuses, the mob_group row for the starting CP -- so
/// editing a row moves the fight instead of being contradicted by a constant.
///
/// Damage is the one number the client cannot give us. It has no formula at all: every hit it shows
/// arrives in a BattleAttackInfo, so the original server's curve is not in the build. The shape is
/// the tables' own (attacker stat x power/100, minus the matching resist) and one documented
/// coefficient sets the magnitude.
///
/// The fight that comes out of it follows the video's staging: Joshua opens with 雷光击, Estelle
/// chants 炎蝶之舞 and lands it on her next turn, the clown answers with 伪·盐之桩, and Ren's
/// S BREAK ends the fight. The beats are what the battle tutorials walk the player through, so the
/// wheel and the plan name the same rows; a player who picks something else still gets paid for it.
/// </summary>
public sealed class OpeningBattleScript : IBattleScript
{
    /// <summary>ShowMovePreview's tarry, and the same standby cost the client charges to wait.</summary>
    private static readonly float StandbyTarry = BattleRules.Timing.StandbyTarry;

    /// <summary>
    /// CP a unit is handed for acting and for being hit. The client never computes CP -- the only CP
    /// arithmetic in the build is the cost modifier at SkillInfo.cs:346 -- so this is a revival-side
    /// rule, not a table read. It is what carries 玲 from the mob_group's 90 to the S BREAK gate.
    /// </summary>
    private static readonly int CpPerAction = BattleRules.Cp.PerAction;

    /// <summary>
    /// Our CP economy deliberately differs from Akatsuki's: both acting and being hit restore 10.
    /// The one shared rule is that a miss pays nobody -- the acting unit banks its 10 only when the
    /// beat actually lands on at least one target, and a victim banks its 10 only when the hit
    /// removes HP. A guard or a miss therefore leaves both bars alone.
    /// </summary>
    private static readonly int CpPerHit = BattleRules.Cp.PerHit;

    /// <summary>BattleRoleProperty gates the S BREAK button on Cp > 99 with a default scraft equipped.</summary>
    private static readonly int SBreakCpGate = BattleRules.Cp.SbreakGate;
    /// <summary>CombatRecordData's 15-slot order: 9 is S-Break発動.</summary>
    private const int CombatSlotSBreak = 9;

    /// <summary>
    /// A scripted beat of -1 is the story's dialogue turn: the unit waits, the client plays the
    /// voice/AVG line, and the turn still closes so the burn tick lands. CN01's clown has one before
    /// 伪·盐之桩, which is why its 10% burn ticks twice (2500 + 2500).
    /// </summary>
    private const int WaitBeat = -1;

    /// <summary>
    /// Skill row 100000 (icon_temp / battle_at) is the client's ATBonusSkill. It has a camera-only
    /// battle script, so a BattleAttackInfo naming it plays the heal numbers and the small AT-bonus
    /// effect without a full craft animation. This id is a client constant, not a server guess.
    /// </summary>
    private const int AtBonusSkill = 100000;

    /// <summary>
    /// Skill row 100091 (icon_temp / battle_blood) is the blood-loss presentation row: a zero-power
    /// self-team row whose battle script is named `battle_blood`, so a BattleAttackInfo naming it
    /// floats the HP number without playing a craft. The poison/burn/freeze tick rides it; the
    /// arithmetic stays on the server, the client only needs the diff and the HUD refresh.
    /// </summary>
    internal const int DotSkill = 100091;

    // RoleAttribute.Hp / Ep / Cp -- the three resources S2CAttrUpdate can move.
    private const int AttrHp = 1;
    private const int AttrEp = 3;
    private const int AttrCp = 5;

    // AT bonus sprite ids. The icon sprites are misleadingly named in this build: 1102's sprite is
    // "restorecp" but its own info text (1122 = TL_ATtext_epheal) and the reference server both read
    // it as EP, and 1103 ("restoreep" / TL_ATtext_cpheal) as CP. The info text is what the client
    // shows when the bonus fires (UIATBonusInfo.UpdateInfo), so that is the mapping used here.
    private const int AtBonusIconHp = 1101;
    private const int AtBonusIconEp = 1102;
    private const int AtBonusIconCp = 1103;

    private readonly List<Unit> _units = [];
    private OpeningBattleCast.Cast _cast = OpeningBattleCast.Opening;
    private BattleTimeline _timeline = new();
    private AtBonusQueue _atBonus = new();
    private BattleStatuses _statuses = new();
    /// <summary>
    /// The turn slot whose restore was already announced by 211, so BeginTurn skips it. It is keyed
    /// by the slot alone, not by the unit: a slot's restore belongs to the slot. Keying it by unit
    /// paid a second time whenever a different unit began a beat on the same slot, which is exactly
    /// what an S BREAK does when it interrupts the front unit.
    /// </summary>
    private int? _atBonusRestored;

    /// <summary>
    /// The unit 108 named as the S BREAK speller, waiting for its 101. A scraft cast from the craft
    /// wheel instead is a normal turn action and must not move the timeline; only this pending
    /// speller turns the next scraft row into the interrupt the client's SBreakState is waiting for.
    /// </summary>
    private int? _sbreakSpeller;

    /// <summary>The value last written onto each unit's attribute through role_update_by_status.</summary>
    private readonly Dictionary<(int Order, string Attribute), int> _written = [];

    /// <summary>
    /// The roll behind status resistance and any future hit/crit check. Tests set this to a seeded
    /// instance; live play uses the shared generator.
    /// </summary>
    internal Random Rng { get; set; } = Random.Shared;

    /// <summary>
    /// The hit roll's own stream. Tests pin it to an always-hit default so pre-hit formulas stay
    /// deterministic; a test that wants MISS assigns its own sequence. Production reuses Random.Shared.
    /// </summary>
    internal static Random HitRngDefault { get; set; } = Random.Shared;
    internal Random HitRng { get; set; } = HitRngDefault;

    /// <summary>
    /// Whether a skill's own status chance is rolled. The authored fights (the opening replay and
    /// their deterministic tests) keep every status the row names; a live session turns this on so
    /// 全身麻醉's 30% sleep really is 30%. The target's own status_group resistance is always rolled.
    /// </summary>
    public bool StatusChanceEnabled { get; set; }

    /// <summary>
    /// Ao's ±basic/15 damage roll. Live fights keep it on; authored arithmetic (the CN01 video
    /// calibration, deterministic tests) turns it off rather than asserting a random sample.
    /// </summary>
    internal bool DamageVarianceEnabled { get; set; } = true;

    /// <summary>
    /// The frames that make the client's RoleData agree with the board before the first turn: the
    /// authored stats (S2CAttrUpdate) and the statuses the video shows over each head (513 Append).
    /// They ride the 114 the client sends when the battle FSM reaches StartStatusState -- the one
    /// moment PlayerStatus is asked to hand over what is already standing.
    /// </summary>
    private List<SyncChannels.Reply> _opening = [];
    // Command auras are source-bound: a dead commander's statuses leave the party, and a revived one
    // puts them back. The state is compared at every turn close, not in the HP setter, so the frames
    // ride the action that caused the transition.
    private readonly Dictionary<int, bool> _auraActive = [];
    private readonly List<int> _auraStatusIds = [];
    private bool _aurasReady;

    /// <summary>Master quartz trigger counts per battle, keyed by (board order, title id).</summary>
    private readonly Dictionary<(int Order, int Key), int> _mqTriggerCounts = [];

    /// <summary>The sepith the kill passives added this battle, keyed by currency id (32..38).</summary>
    private readonly SortedDictionary<int, int> _sepithBonus = [];

    private static readonly int[] SepithCurrencyIds = [32, 33, 34, 35, 36, 37, 38];

    private bool _tutorialPushed;

    /// <summary>
    /// Paid the moment the last enemy falls, before the S2CEndBattle frame is written. The result
    /// panel draws each sepith as Balance - gained, so the balance has to include the reward by the
    /// time the panel reads it; cmd 107 (where the reward used to be paid) arrives only after the
    /// player closes that panel, which left every row negative.
    /// </summary>
    public Func<IReadOnlyList<SyncChannels.Reply>>? BeforeVictoryFrame { get; set; }

    /// <summary>
    /// True while the fight is one link of a wave chain (连续接战) with another wave behind it.
    /// A mid-chain win closes with an empty reward string and no victory hook: the client's
    /// GameWinState sees HasNext and a null RewardData, skips the result panel and goes straight to
    /// Deinitialize (107), where the session hands over the next wave's ShowLoading. Only the last
    /// wave pays and draws the result. Set by BattleChannel.StartBattle after Start resets it.
    /// </summary>
    public bool HasNextWave { get; set; }

    /// <summary>
    /// The 图鉴's watch writer. A skill that applies StatusCase.Observe (1285) lands on an enemy:
    /// the journal records the target's role id and returns the 515 push the first time, or null
    /// when it was already watched. The client's UIWatch only reveals the attribute/status cards
    /// when PlayerMonsterBook.IsWatched(roleId) is true, so the push has to travel with this beat.
    /// </summary>
    public Func<int, SyncChannels.Reply?>? WatchMonster { get; set; }

    /// <summary>
    /// The 戦闘手帳 counter writer: the slot index (0 total, 1 common, 3 victory, 9 S-break) and the
    /// 517 delta that goes back with the beat. Slots are CombatRecordData's own order.
    /// </summary>
    public Func<int, SyncChannels.Reply?>? CombatStat { get; set; }

    public bool Started { get; private set; }
    public bool Victory { get; private set; }
    public bool Defeat { get; private set; }
    public bool Finished { get; private set; }

    /// <summary>Actual HP removed from enemy units this fight; the world boss damage ledger.</summary>
    internal long DamageDealt { get; private set; }

    /// <summary>世界讨伐's last-dialogue enrage: below this HP percent the boss repeats its ultimate.</summary>
    public int EnrageSkillId { get; set; }
    public int EnrageBelowPercent { get; set; }
    public int EnrageEveryTurns { get; set; }
    private readonly Dictionary<int, int> _enrageActs = [];

    /// <summary>
    /// The 追击 passive each unit brought, resolved once from its learned skill rows. A passive whose
    /// behaviour lives only in its description (127934 必杀之破 and its Ⅱ/Ⅲ tiers) has no status case
    /// to read at hit time, so the row is looked up by skill id here instead of by a status the table
    /// never carries.
    /// </summary>
    private readonly Dictionary<int, BattlePassiveEffects.Pursuit?> _pursuit = [];

    /// <summary>The 「使用「X」后获得状态」 passive each unit brought (疾驱·改 → 漆黑之牙 后隐身).</summary>
    private readonly Dictionary<int, BattlePassiveEffects.AfterSkill?> _afterSkill = [];

    /// <summary>Per-board-order passive mechanics registered at battle start: immunity clauses and
    /// 受到伤害时回复 HP amounts (再生 I).</summary>
    private readonly Dictionary<int, int> _onHurtHeal = [];
    private readonly Dictionary<int, BattlePassiveEffects.OnHurtPartyBuff> _onHurtPartyBuff = [];
    private readonly Dictionary<int, BattlePassiveEffects.HurtSelfRule> _hurtSelf = [];
    private readonly Dictionary<int, BattlePassiveEffects.KillRewardRule> _killReward = [];
    private readonly Dictionary<int, List<(int Cp, int Left)>> _turnEndCp = [];
    private readonly Dictionary<int, BattlePassiveEffects.DamageStackRule> _damageStack = [];
    private readonly Dictionary<int, int> _damageStackCount = [];
    private readonly Dictionary<int, BattlePassiveEffects.WardRewardRule> _wardReward = [];
    private readonly Dictionary<int, List<(int Skill, BattlePassiveEffects.HpAboveBuffRule Rule, bool Active)>> _hpAboveBuffs = [];
    private readonly Dictionary<int, (int Cp, int Left)> _aegisEyeCp = [];
    private readonly Dictionary<int, int> _wardRewardCount = [];
    private readonly Dictionary<int, BattlePassiveEffects.CraftFearRule> _craftFear = [];
    private readonly Dictionary<int, BattlePassiveEffects.DualProcRule> _dualProc = [];
    private readonly HashSet<int> _dualProcPending = [];
    private readonly Dictionary<int, List<BattlePassiveEffects.PreSkillSelfRule>> _preSkillSelf = [];
    private readonly Dictionary<int, BattlePassiveEffects.WindScytheRule> _windScythe = [];
    private readonly Dictionary<int, BattlePassiveEffects.AttackedDebuffRule> _attackedDebuff = [];
    private readonly Dictionary<int, BattlePassiveEffects.ArtCraftGuardRule> _artCraftGuard = [];
    private readonly HashSet<int> _artCraftGuardPending = [];
    private readonly Dictionary<int, List<(int Status, IReadOnlyList<int> Params, int Source)>> _attackedDebuffPending = [];
    private readonly Dictionary<int, BattlePassiveEffects.FineFight> _fineFight = [];
    private readonly Dictionary<int, int> _featherOnHit = [];
    private readonly Dictionary<int, BattlePassiveEffects.Wuxiang> _wuxiang = [];
    private readonly Dictionary<int, int> _wuxiangStacks = [];
    private readonly Dictionary<int, BattlePassiveEffects.Tieqi> _tieqi = [];
    private readonly Dictionary<int, BattlePassiveEffects.OnAttackHit> _onAttackHit = [];
    private readonly Dictionary<int, BattlePassiveEffects.AegisEye> _aegisEye = [];
    private readonly Dictionary<int, BattlePassiveEffects.MajuanLegacy> _majuanLegacy = [];
    private readonly Dictionary<int, List<BattlePassiveEffects.ThresholdDamage>> _thresholdDamage = [];
    private readonly Dictionary<int, BattlePassiveEffects.Struggle> _struggle = [];
    private readonly HashSet<int> _struggleResult = [];
    private readonly Dictionary<int, BattlePassiveEffects.ZeroDrive> _zeroDrive = [];
    private readonly Dictionary<int, BattlePassiveEffects.Ensemble> _ensemble = [];
    private readonly Dictionary<int, List<BattlePassiveEffects.OnHitDebuff>> _onHitDebuff = [];
    private readonly Dictionary<int, BattlePassiveEffects.WindFang> _windFang = [];
    private readonly Dictionary<int, IReadOnlyList<BattlePassiveEffects.NamedAfterSkillRule>> _namedAfterSkill = [];
    private readonly Dictionary<int, BattlePassiveEffects.AzureBlade> _azureBlade = [];
    private readonly Dictionary<int, int> _baJianStacks = [];
    private readonly Dictionary<int, IReadOnlyList<BattlePassiveEffects.NamedAfterPartyRule>> _namedAfterParty = [];
    private readonly Dictionary<int, BattlePassiveEffects.ProcBuff> _procBuff = [];
    private readonly HashSet<int> _procBuffPending = [];
    private readonly Dictionary<int, BattlePassiveEffects.ThresholdForm> _thresholdForm = [];
    private readonly HashSet<int> _thresholdFormActive = [];
    private readonly Dictionary<int, BattlePassiveEffects.BailianGuard> _bailian = [];
    private readonly HashSet<int> _bailianActive = [];
    private readonly Dictionary<int, bool> _bailianStartedHigh = [];
    private readonly Dictionary<int, int> _analysisApply = [];
    private readonly Dictionary<int, BattlePassiveEffects.RoyalOrder> _royalOrder = [];
    private readonly Dictionary<int, int> _onHurtHealPercent = [];
    private readonly Dictionary<int, BattlePassiveEffects.IceProtectionRule> _iceProtection = [];
    private readonly Dictionary<int, List<BattlePassiveEffects.AfterUsePartyRule>> _afterUseParty = [];
    private readonly Dictionary<int, BattlePassiveEffects.AttackCraftPartyRule> _attackCraftParty = [];
    private readonly HashSet<int> _attackCraftPartyPending = [];
    private readonly Dictionary<int, BattlePassiveEffects.PartyPursuitRule> _partyPursuit = [];
    private readonly HashSet<int> _partyPursuitPending = [];
    private readonly Dictionary<int, BattlePassiveEffects.DragonArts> _dragonArts = [];
    private readonly Dictionary<int, BattlePassiveEffects.Rakshasa> _rakshasa = [];
    private readonly Dictionary<int, BattlePassiveEffects.Valkyrie> _valkyrie = [];
    private readonly HashSet<int> _goldenRakshasaPending = [];
    private readonly Dictionary<int, int> _cpBanTurns = [];
    private readonly Dictionary<int, BattlePassiveEffects.FiePassiveRule> _fiePassive = [];
    private readonly HashSet<int> _fiePursuitPending = [];
    private readonly HashSet<int> _tieqiPending = [];
    private readonly HashSet<(int Order, int Skill)> _registeredPassiveMechanics = [];

    /// <summary>The unit whose turn it is -- the timeline's front.</summary>
    private int Actor => _timeline.Front;

    public int FrontRoleId => Of(Actor).RoleId;

    /// <summary>The board order of the unit whose beat is next, for tests and battle-log probes.</summary>
    internal int FrontOrder => Actor;

    /// <summary>The CP one unit holds, exposed for tests and battle-log probes.</summary>
    internal int CpOf(int order) => Of(order).Cp;
    /// <summary>The HP one unit holds, exposed for tests and battle-log probes.</summary>
    internal int HpOf(int order) => Of(order).Hp;

    /// <summary>The live status ids on one board order, for tests that pin the passive wiring.</summary>
    internal IReadOnlyList<int> StatusesForTest(int order) =>
        _statuses.Of(order).Select(entry => entry.Id).ToArray();

    /// <summary>The case params of one live status, for tests that pin the master quartz numbers.</summary>
    internal IReadOnlyList<int> StatusParamsForTest(int order, int statusId) =>
        _statuses.Of(order).First(entry => entry.Id == statusId).CaseParams;

    /// <summary>Runs the command/aura source check without a turn, for death/revive regressions.</summary>
    internal IReadOnlyList<SyncChannels.Reply> AuraFramesForTest() => AuraFrames();

    /// <summary>The EP one unit holds, exposed for tests and battle-log probes.</summary>
    internal int EpOf(int order) => Of(order).Ep;

    /// <summary>An EP probe: writes the pool directly, the same way an art's Pay would.</summary>
    internal void SetEpForProbe(int order, int value) => Of(order).Ep = value;

    /// <summary>A CP probe: writes the pool directly, the same way an action's bank would.</summary>
    internal void SetCpForProbe(int order, int value) => Of(order).Cp = value;

    /// <summary>The composed MaxHp a unit's heals/DoT are clamped to, exposed for tests.</summary>
    internal int MaxHpOf(int order) => MaxHpOf(Of(order));

    /// <summary>The composed MaxEp a unit's pool is clamped to, exposed for tests and the dungeon ledger.</summary>
    internal int MaxEpOf(int order) => MaxEpOf(Of(order));

    /// <summary>A damage/heal probe: writes HP through the same setter every real hit uses.</summary>
    internal void SetHpForProbe(int order, int value) => Of(order).Hp = value;

    /// <summary>
    /// Sets HP and runs the master quartz crisis/heavy-wound checks, for tests whose damage cannot
    /// be staged through the turn order. The checks are the same call the attack and DoT paths make.
    /// </summary>
    internal void SetHpAndCheckMasterQuartzForTest(int order, int value)
    {
        Of(order).Hp = value;
        MasterQuartzHpTriggers([]);
    }

    /// <summary>The on-hit pair without staging a turn, for tests of the DEF-down and instant death.</summary>
    internal IReadOnlyList<int> MasterQuartzOnHitForTest(int sourceOrder, int victimOrder)
    {
        var result = MasterQuartzOnHit(Of(sourceOrder), Of(victimOrder));
        if (result.Killed) Of(victimOrder).Hp = 0;
        return result.Statuses.Select(status => status.Id).ToArray();
    }

    /// <summary>The attack path's one-hit guard/reflect consumption, exposed for its own tests.</summary>
    internal bool ConsumeGuardForTest(int order, bool magic) =>
        _statuses.ConsumeImmune(order, magic).Count > 0;

    /// <summary>The same call's frames, so a test can tell an Event frame from a Remove.</summary>
    internal IReadOnlyList<SyncChannels.Reply> ConsumeGuardFramesForTest(int order, bool magic) =>
        _statuses.ConsumeImmune(order, magic);

    internal bool ConsumeReflectForTest(int order, bool magic) =>
        _statuses.ConsumeReflect(order, magic).Count > 0;

    /// <summary>The absorb proc without staging an enemy hit, for the 灵猫 test.</summary>
    internal int AbsorbForTest(int order, int damage) => MasterQuartzAbsorb(Of(order), damage);

    /// <summary>The composed crit rate a hit would roll, for the master quartz crit tests.</summary>
    internal int CritRateForTest(int order) =>
        Effective(Of(order), "CriticalExtraRate") + _statuses.CritRate(order);

    /// <summary>The evade roll without staging a miss, for the 「回避时」 passive's own test.</summary>
    internal bool MasterQuartzEvadeCritForTest(int order)
    {
        MasterQuartzEvadeCrit(Of(order));
        return Of(order).NextCritical;
    }

    internal float SpellDelayForTest(int order, int skillId) =>
        SpellDelayFor(Of(order), BattleTiming.SkillOf(skillId)!);

    internal float ReleaseDelayForTest(int order, int skillId) =>
        ReleaseDelay(Of(order), BattleTiming.SkillOf(skillId)!);

    internal float SkillTarryForTest(int order, int skillId) =>
        SkillTarryFor(Of(order), BattleTiming.SkillOf(skillId)!);

    internal int CostForTest(int order, int skillId) =>
        CostOf(Of(order), BattleTiming.SkillOf(skillId)!);

    internal int WuxiangStacksForTest(int order) => _wuxiangStacks.GetValueOrDefault(order);

    internal int EffectiveForTest(int order, string attribute) => Effective(Of(order), attribute);

    internal int IgnoreShieldChanceForTest(int order, int skillType) =>
        _statuses.IgnoreShieldChance(order, skillType);

    /// <summary>The tile a unit currently stands on, for battle-log probes and range regressions.</summary>
    internal (int X, int Y) PositionOf(int order) => (Of(order).X, Of(order).Y);

    /// <summary>
    /// The operator rehearsal's view of every unit: the pools the engine currently holds, the tile it
    /// stands on and the statuses actually applied. Read-only; <see cref="BattlePreview"/> is the only
    /// caller and feeds nothing back, so the preview and the live fight read one board.
    /// </summary>
    internal IReadOnlyList<BattlePreview.UnitState> PreviewUnits() =>
        _units.OrderBy(unit => unit.Order).Select(unit => new BattlePreview.UnitState(
            unit.Order, unit.RoleId, unit.Level, !unit.Enemy, unit.X, unit.Y,
            unit.Hp, MaxHpOf(unit), unit.Ep, MaxEpOf(unit), unit.Cp,
            unit.Alive, unit.Fell, StatusesForTest(unit.Order).ToArray())).ToArray();

    /// <summary>Whether the beat at the front belongs to the account's side.</summary>
    internal bool PreviewFrontIsPlayer => !Of(Actor).Enemy;

    /// <summary>
    /// True when the front unit's beat needs no operator choice: a control status skips it, and a
    /// unit holding a chant releases the art automatically. The rehearsal resolves those on its own.
    /// </summary>
    internal bool PreviewFrontMustAuto => _statuses.BlocksAction(Actor) || Of(Actor).Chant is not null;

    /// <summary>The common attack id a manual "普通攻击" pick has to name.</summary>
    internal int PreviewCommonSkill => CommonAttack(Actor).Id;

    /// <summary>
    /// The command wheel the front player unit would be offered, with the engine's own cost and
    /// affordability rules (<see cref="CostOf"/>, <see cref="Affordable"/>) and status locks. The
    /// rehearsal only presents it; picking a row goes back through PlayManualAttack/PlaySpell, so a
    /// preview cannot price an action differently from the fight that runs it.
    /// </summary>
    internal IReadOnlyList<BattlePreview.ActionOption> PreviewActions()
    {
        var unit = Of(Actor);
        var common = CommonAttack(Actor);
        var list = new List<BattlePreview.ActionOption>
        {
            new(common.Id, "common", 0, "", !BannedByStatus(unit, common),
                BannedByStatus(unit, common), common.TargetsEnemy, common.SelectsSelf, common.SelectMap),
        };
        var seen = new HashSet<int> { common.Id };
        // The wheel offers the unit's own kit only: the design role row's skill columns are the enemy
        // AI's pool, never an owned character's arts.
        foreach (var id in unit.Kit)
        {
            if (id == 0 || !seen.Add(id)) continue;
            if (BattleTiming.SkillOf(id) is not { } skill) continue;
            var kind = skill.SubType == BattleTiming.SubTypeScraft ? "sbreak"
                : skill.SubType == BattleTiming.SubTypeArt ? "art"
                : "craft";
            var banned = BannedByStatus(unit, skill) ||
                (kind == "sbreak" && _statuses.LocksSBreak(unit.Order));
            int cost;
            string costKind;
            if (kind == "sbreak") { cost = unit.Cp; costKind = "cp"; }
            else
            {
                cost = skill.Expend switch
                {
                    BattleTiming.ExpendCp => CostOf(unit, skill),
                    BattleTiming.ExpendEp => CostOf(unit, skill),
                    _ => 0,
                };
                costKind = skill.Expend switch
                {
                    BattleTiming.ExpendCp => "cp",
                    BattleTiming.ExpendEp => "ep",
                    _ => "",
                };
            }
            list.Add(new(skill.Id, kind, cost, costKind, Affordable(unit, skill) && !banned, banned,
                skill.TargetsEnemy, skill.SelectsSelf, skill.SelectMap));
        }
        return list;
    }

    /// <summary>
    /// The player-side units that were ever at zero, for the result panel's star rate and the
    /// training stage achievements. A unit healed back above zero still counts: the recording's
    /// rule is "战斗不能" happened, not "is dead at the moment the panel opens".
    /// </summary>
    internal int FallenPartyCount() => _units.Count(unit => !unit.Enemy && unit.Fell);

    public string OpeningTimeline => _timeline.ToJson();

    /// <summary>The board this script is currently running.</summary>
    public OpeningBattleCast.Cast Cast => _cast;

    /// <summary>The tiles these attacks are performed on -- the same table BattleChannel deploys.</summary>
    public string MapDeployment => OpeningBattleCast.MapDeployment(_cast);

    /// <summary>
    /// The frames 114 is answered with, alongside the opening timeline: the board's authored stats
    /// and the statuses standing at battle start. Empty when the board authors neither.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> OpeningStatusFrames => _opening;

    public void Start() => Start(OpeningBattleCast.Opening);

    /// <summary>
    /// Staffs the board from the cast table. Owned members fight with the account's own build:
    /// <paramref name="playerStats"/> is composed from the same build the team payload renders, so the
    /// server's HP/damage and the client's bar tell one story. Everyone else takes the design role
    /// row's mob-growth path.
    /// </summary>
    public void Start(OpeningBattleCast.Cast cast,
        IReadOnlyDictionary<int, BattleTiming.Growth>? playerStats = null,
        AtBonusQueue? atBonus = null)
    {
        // Production starts from Random.Shared; give the fight its own serializable streams. Tests
        // that pin Rng/HitRng before Start keep their own generators.
        if (ReferenceEquals(Rng, Random.Shared))
            Rng = new BattleRandom((ulong)Random.Shared.NextInt64());
        if (ReferenceEquals(HitRng, Random.Shared))
            HitRng = new BattleRandom((ulong)Random.Shared.NextInt64());
        _units.Clear();
        _cast = cast;
        DamageDealt = 0;
        _enrageActs.Clear();
        var group = BattleTiming.MobGroupOf(cast.MobGroupId);
        foreach (var member in cast.All)
        {
            var stats = member.Owned && playerStats is not null &&
                        playerStats.TryGetValue(member.Order, out var owned)
                ? owned
                : BattleTiming.MobGrowth(member.RoleId, member.Level);
            // A board that authors HP/EP/SPD overrides what the row derives. It is staging, not a
            // second formula: the guests' own rows cannot reach the numbers the video's panel reads.
            stats = BattleTiming.Drafted(stats, member.AuthoredStats);
            _units.Add(new Unit(member, stats)
            {
                // A board may open a unit below its full pools (the dungeon ledger's carried wounds
                // and spent EP, passed as a per-mille share of the composed pools).
                Hp = member.HpPermille >= 0
                    ? Math.Clamp((int)((long)stats.MaxHp * member.HpPermille / 1000), 0, stats.MaxHp)
                    : stats.MaxHp,
                Ep = member.EpPermille >= 0
                    ? Math.Clamp((int)((long)stats.MaxEp * member.EpPermille / 1000), 0, stats.MaxEp)
                    : stats.MaxEp,
                Cp = member.Player ? group.PlusCpPlayer : group.PlusCpEnemy,
            });
        }
        // Seeded in the authored seat order: BattleTimeline keeps the seed order for equal delays,
        // and that seed order becomes the timeline_infos ids the client's own (delay, id) sort uses.
        // combat_state 3 is the client's ENEMY ADVANTAGE banner (training 5201-5205, the activity
        // groups whose footage opens with it): the enemy column acts once before the party. The
        // cast lists the party first, so the opening seed has to put the enemy side first; every
        // delay stays zero, which lets the server's Act() move each enemy behind the unacted ones
        // and leaves the party's normal first turn after the free enemy round. A board that authored
        // its own opening delays keeps them: the seeding is staging the operator wrote.
        var openingSeats = cast.All.OrderBy(member => member.StartSeat).ToList();
        if (group.CombatState == 3 && openingSeats.All(member => member.StartDelay == 0))
            openingSeats = openingSeats.OrderBy(member => member.Player ? 1 : 0)
                .ThenBy(member => member.StartSeat).ToList();
        _timeline = new BattleTimeline(openingSeats.Select(member => (member.Order, member.StartDelay)));
        _atBonus = atBonus ?? new AtBonusQueue(AtBonusQueue.DeclaredSlots);
        // PlayerStatus keys its pools by the same uid the client gave the unit: the role id for an
        // owned character, and BattleInput's mob_uids entry for a mob -- which the member's own Uid
        // reproduces, order suffix and all.
        _statuses = new BattleStatuses();
        foreach (var markerRule in BattlePassiveEffects.MarkerImmunityRules)
            _statuses.AddMarkerImmunity(markerRule.Marker, markerRule.Cases);
        _auraActive.Clear();
        _auraStatusIds.Clear();
        _aurasReady = false;
        _written.Clear();
        _mqTriggerCounts.Clear();
        _sepithBonus.Clear();
        _pursuit.Clear();
        _afterSkill.Clear();
        _onHurtHeal.Clear();
        _onHurtPartyBuff.Clear();
        _hurtSelf.Clear();
        _killReward.Clear();
        _turnEndCp.Clear();
        _damageStack.Clear();
        _damageStackCount.Clear();
        _wardReward.Clear();
        _hpAboveBuffs.Clear();
        _aegisEyeCp.Clear();
        _wardRewardCount.Clear();
        _craftFear.Clear();
        _dualProc.Clear();
        _dualProcPending.Clear();
        _preSkillSelf.Clear();
        _windScythe.Clear();
        _attackedDebuff.Clear();
        _artCraftGuard.Clear();
        _artCraftGuardPending.Clear();
        _attackedDebuffPending.Clear();
        _fineFight.Clear();
        _featherOnHit.Clear();
        _wuxiang.Clear();
        _wuxiangStacks.Clear();
        _tieqi.Clear();
        _onAttackHit.Clear();
        _aegisEye.Clear();
        _majuanLegacy.Clear();
        _thresholdDamage.Clear();
        _struggle.Clear();
        _struggleResult.Clear();
        _zeroDrive.Clear();
        _ensemble.Clear();
        _onHitDebuff.Clear();
        _windFang.Clear();
        _namedAfterSkill.Clear();
        _azureBlade.Clear();
        _baJianStacks.Clear();
        _namedAfterParty.Clear();
        _procBuff.Clear();
        _procBuffPending.Clear();
        _thresholdForm.Clear();
        _thresholdFormActive.Clear();
        _bailian.Clear();
        _bailianActive.Clear();
        _bailianStartedHigh.Clear();
        _analysisApply.Clear();
        _royalOrder.Clear();
        _onHurtHealPercent.Clear();
        _iceProtection.Clear();
        _afterUseParty.Clear();
        _attackCraftParty.Clear();
        _attackCraftPartyPending.Clear();
        _partyPursuit.Clear();
        _partyPursuitPending.Clear();
        _dragonArts.Clear();
        _rakshasa.Clear();
        _valkyrie.Clear();
        _goldenRakshasaPending.Clear();
        _cpBanTurns.Clear();
        _fiePassive.Clear();
        _fiePursuitPending.Clear();
        _tieqiPending.Clear();
        _registeredPassiveMechanics.Clear();
        foreach (var unit in _units) _statuses.Register(unit.Order, unit.Uid);
        _opening = [];
        foreach (var unit in _units)
        {
            _opening.AddRange(AuthoredValues(unit));
            foreach (var statusId in unit.Member.OpeningStatuses)
            {
                _opening.AddRange(_statuses.Apply(unit.Order,
                    BattleTiming.StatusOf(statusId) ??
                    throw new InvalidOperationException($"status {statusId} is not in the exported rows")));
            }
        }
        // R_DesignRoleRow.AddSkills: the role's own passive/support skills. The client never runs
        // them -- its only reader validates the resist-on-view group against this array -- so the
        // original server applied them when the board opened. The side comes from each skill's own
        // cast mask: Self for a mob marker (100023 → 15005), SelfTeam for a support passive
        // (800840 → 12247, the party-wide magic shield).
        foreach (var unit in _units)
        {
            foreach (var skillId in BattleTiming.AddSkillsOfRole(unit.RoleId))
            {
                ApplyOpeningPassive(unit, skillId);
                RegisterPassiveMechanics(unit, skillId);
            }
            // craft_learning passives (EnType 3): 热血 and friends live here, not in add_skills.
            foreach (var skillId in unit.Member.PassiveSkills)
            {
                ApplyOpeningPassive(unit, skillId);
                RegisterPassiveMechanics(unit, skillId);
            }
            // EnType 4 command/aura. Every on-field member projects its own; supports/reserves do not.
            foreach (var skillId in unit.Member.AuraSkills)
            {
                if (BattleTiming.SkillOf(skillId) is not { } aura) continue;
                _auraActive[unit.Order] = unit.Alive;
                _auraStatusIds.AddRange(aura.Statuses.Select(status => status.Id));
                ApplyOpeningPassive(unit, skillId);
                RegisterPassiveMechanics(unit, skillId);
            }
        }
        _aurasReady = _auraActive.Count > 0;
        // The master quartz battle-start slice, after the role passives so the percentages compose
        // over the same base. One status per attribute; a title that says 全体 reaches every ally.
        ApplyMasterQuartzStartEffects();
        ApplyRegularQuartzStartEffects();
        // Opening passives can raise MaxHp (the universal 5%/10% rows). Every unit starts full, so
        // the bar has to follow the new ceiling; leaving Hp at the pre-passive value showed 1043/1096.
        // A unit opened at a per-mille share (the dungeon ledger's carried wounds / spent EP) keeps
        // that share of the new ceiling instead of snapping back to full.
        foreach (var unit in _units.Where(candidate => candidate.Alive))
        {
            var maxHp = MaxHpOf(unit);
            unit.Hp = unit.Member.HpPermille >= 0
                ? Math.Clamp((int)((long)maxHp * unit.Member.HpPermille / 1000), 0, maxHp)
                : maxHp;
            if (unit.Member.EpPermille >= 0)
            {
                var maxEp = MaxEpOf(unit);
                unit.Ep = Math.Clamp((int)((long)maxEp * unit.Member.EpPermille / 1000), 0, maxEp);
            }
        }
        // A start heal lands after the ceiling so a max-HP buff cannot clip it. Battles begin at
        // full HP, so the shipped rows are visible only if a future board starts a unit damaged.
        ApplyMasterQuartzHeals();
        // A unit that opens below its 丽刃 threshold still activates the form.
        ApplyThresholdFormPassives(_opening);
        SyncHpAboveBuffs(_opening);
        foreach (var unit in _units.Where(candidate => candidate.Alive))
        {
            SyncBailianState(unit, _opening);
            SyncValkyrieState(unit, _opening);
        }
        if (_cast.Rules?.EnemyRevive is { Status: > 0 } revive)
        {
            var row = BattleTiming.StatusOf(revive.Status)
                ?? throw new InvalidOperationException(
                    $"enemy_revive status {revive.Status} is not in the exported status table");
            if (BattleStatusEffects.DeathWardOf(row.Id) is null)
                throw new InvalidOperationException(
                    $"enemy_revive status {revive.Status} is not a death ward row");
            foreach (var enemy in _units.Where(unit => unit.Enemy))
                _opening.AddRange(_statuses.Apply(enemy.Order, row));
        }
        _tutorialPushed = false;
        _atBonusRestored = null;
        _sbreakSpeller = null;
        Started = true;
        Victory = false;
        Defeat = false;
        Finished = false;
        HasNextWave = false;
    }

    /// <summary>BattleInput's at_bonus array; the window this fight rotates is seeded from here.</summary>
    public string AtBonusSeedJson => _atBonus.SeedJson;

    /// <summary>The ids behind <see cref="AtBonusSeedJson"/>, so a resumed opening rebuilds the same strip.</summary>
    public IReadOnlyList<int> AtBonusSeedIds => _atBonus.SeedIds;

    internal bool IsSbreaking => _sbreakSpeller is not null;

    /// <summary>The timeline as it stands now, for the 214 BattleInput.</summary>
    internal string CurrentTimelineJson => _timeline.ToJson();

    /// <summary>The rotated AT window as it stands now, head first.</summary>
    internal string CurrentAtBonusJson => _atBonus.CurrentWindowJson;

    /// <summary>The current tiles, keyed by board order, for the 214 map_deployment.</summary>
    internal string CurrentMapDeployment =>
        "{" + string.Join(",", _units.OrderBy(unit => unit.Order).Select(unit =>
            $"\"{unit.Order}\":{{\"position\":{{\"x\":{unit.X},\"y\":{unit.Y}}},\"direction\":{unit.Member.Direction}}}"))
        + "}";

    internal IReadOnlyDictionary<string, int> StatusFlagsOf(int order) => _statuses.FlagsOf(order);

    internal IReadOnlyList<SyncChannels.Reply> ResumeStatusFrames() => _statuses.ResumeFrames();

    /// <summary>The five resource attributes 214 has to carry; everything else is rebuilt from the build.</summary>
    internal IReadOnlyDictionary<int, float> CurrentAttributesOf(int order)
    {
        var unit = Of(order);
        return new Dictionary<int, float>
        {
            [BattleTiming.RoleAttributeIds["Hp"]] = unit.Hp,
            [BattleTiming.RoleAttributeIds["MaxHp"]] = MaxHpOf(unit),
            [BattleTiming.RoleAttributeIds["Ep"]] = unit.Ep,
            [BattleTiming.RoleAttributeIds["MaxEp"]] = MaxEpOf(unit),
            [BattleTiming.RoleAttributeIds["Cp"]] = unit.Cp,
        };
    }

    /// <summary>
    /// The chant payload 214 carries when the unit was mid-cast, or null.
    ///
    /// The client's ResumeSpell splits on targetPoint exactly the way the 205 chant frame does: a
    /// non-null point makes the spell area's Target a MapTile, a null one makes it the BattleUnit
    /// that targetBattleOrder names. ArtCastState.GetAreaFocusTile then casts that Target back to
    /// what the skill's own TargetInfo.SelectMap asks for -- a MapTile for a select-map art, a
    /// BattleUnit for every other row -- so a point on a unit-target art threw InvalidCastException
    /// on the resume, before the beat could send its 101, and the fight sat there with no action
    /// (test_61's 石之芒). Only a select-map art may carry the point; that is the same test
    /// <see cref="Chant"/> already makes for the 205.
    ///
    /// ChantTargets is the 1-based order list the cast pipeline reads (TargetsOf matches
    /// <c>unit.Order + 1</c>), so its first entry is already the wire value -- subtracting one here
    /// aimed the resumed area at the neighbouring enemy. A chant with no pick (a scripted beat)
    /// anchors on the unit standing where it was aimed; with neither it names the caster, because
    /// order 0 would resolve to the first party slot on the client.
    /// </summary>
    internal string? SpellingInfoJson(int order)
    {
        var unit = Of(order);
        if (unit.Chant is not { } skillId) return null;
        var skill = BattleTiming.SkillOf(skillId);
        var target = unit.ChantTargets is { Count: > 0 } picks
            ? _units.FirstOrDefault(candidate => candidate.Order == picks[0] - 1)
            : null;
        target ??= UnitAt(unit.ChantX, unit.ChantY) ?? unit;
        return JsonSerializer.Serialize(new
        {
            skill_id = skillId,
            target_point = skill is { SelectMap: true } && unit.ChantX is { } x && unit.ChantY is { } y
                ? new { x, y }
                : null,
            target_uid = target.Uid,
            target_battle_order = target.Order + 1,
        });
    }

    /// <summary>
    /// The mutable state a resumed script cannot rebuild from the cast and the save. The cast and
    /// the per-unit base stats are not in here: the caller rebuilds those with <see cref="Start"/>
    /// and then applies this snapshot.
    /// </summary>
    internal BattleSnapshot ExportSnapshot(BattlePhase phase, string? pendingTurnStartJson = null) => new()
    {
        Phase = phase,
        PendingTurnStartJson = pendingTurnStartJson,
        Started = Started,
        Victory = Victory,
        Defeat = Defeat,
        Finished = Finished,
        // The server has no separate IsSbreaking flag: a pending speller is the only S BREAK
        // interrupt that survives a turn boundary.
        Sbreaking = _sbreakSpeller is not null,
        TutorialPushed = _tutorialPushed,
        AtBonusRestored = _atBonusRestored,
        SbreakSpeller = _sbreakSpeller,
        AurasReady = _aurasReady,
        MainRandomState = Rng is BattleRandom mainRandom ? mainRandom.State : null,
        HitRandomState = HitRng is BattleRandom hitRandom ? hitRandom.State : null,
        Units = _units.OrderBy(unit => unit.Order).Select(unit => new UnitSnapshot(
            unit.Order, unit.RoleId, unit.Enemy, unit.Hp, unit.Ep, unit.Cp, unit.Fell, unit.Beat,
            unit.TurnClosed, unit.TurnStarted, unit.NextCritical, unit.TurnGuarded,
            unit.NextInstantDeath, unit.PinchInstantDeathChance,
            unit.Chant, unit.ChantTargets is null ? null : [.. unit.ChantTargets],
            unit.ChantX, unit.ChantY, unit.X, unit.Y)).ToList(),
        Timeline = _timeline.SnapshotSlots()
            .Select(slot => new TimelineSlotSnapshot(slot.Order, slot.Delay)).ToList(),
        AtBonus = _atBonus.SnapshotState(),
        Statuses = _statuses.SnapshotPools(),
        Written = _written
            .Select(pair => new WrittenSnapshot(pair.Key.Order, pair.Key.Attribute, pair.Value))
            .ToList(),
        Auras = _auraActive.Select(pair => new AuraSnapshot(pair.Key, pair.Value)).ToList(),
        AuraStatusIds = [.. _auraStatusIds],
        MqCounts = _mqTriggerCounts
            .Select(pair => new MqCountSnapshot(pair.Key.Order, pair.Key.Key, pair.Value))
            .ToList(),
        SepithBonus = new Dictionary<int, int>(_sepithBonus),
    };

    /// <summary>
    /// Puts a snapshot over a freshly started script. Start must have been called with the same
    /// cast and the same per-unit stats; the snapshot only carries what the fight itself moved.
    /// </summary>
    internal void ImportSnapshot(BattleSnapshot snapshot)
    {
        if (!Started)
            throw new InvalidOperationException("a battle must be started before its snapshot is applied");
        if (snapshot.Version != 1)
            throw new InvalidOperationException($"unsupported battle snapshot version {snapshot.Version}");

        foreach (var state in snapshot.Units)
        {
            var unit = _units.FirstOrDefault(candidate => candidate.Order == state.Order)
                ?? throw new InvalidOperationException(
                    $"snapshot unit {state.Order} is not on the rebuilt cast");
            if (unit.RoleId != state.RoleId)
                throw new InvalidOperationException(
                    $"snapshot unit {state.Order} is role {state.RoleId}, cast has {unit.RoleId}");
            // Fell is sticky. Setting zero first makes a revived unit keep the fallen flag after
            // the real HP is written back through the setter.
            unit.Hp = state.Fell ? 0 : state.Hp;
            if (state.Fell) unit.Hp = state.Hp;
            unit.Ep = state.Ep;
            unit.Cp = state.Cp;
            unit.Beat = state.Beat;
            unit.TurnClosed = state.TurnClosed;
            unit.TurnStarted = state.TurnStarted;
            unit.NextCritical = state.NextCritical;
            unit.TurnGuarded = state.TurnGuarded;
            unit.NextInstantDeath = state.NextInstantDeath;
            unit.PinchInstantDeathChance = state.PinchInstantDeathChance;
            unit.Chant = state.Chant;
            unit.ChantTargets = state.ChantTargets;
            unit.ChantX = state.ChantX;
            unit.ChantY = state.ChantY;
            unit.X = state.X;
            unit.Y = state.Y;
        }

        _timeline.RestoreSlots(snapshot.Timeline.Select(slot => (slot.Order, slot.Delay)));
        RemoveDeadFromTimeline();
        _atBonus = AtBonusQueue.FromSnapshot(snapshot.AtBonus);
        _statuses.RestorePools(snapshot.Statuses);
        _atBonusRestored = snapshot.AtBonusRestored;
        _sbreakSpeller = snapshot.SbreakSpeller;
        _tutorialPushed = snapshot.TutorialPushed;
        _aurasReady = snapshot.AurasReady;
        if (snapshot.MainRandomState is { } mainState)
            Rng = BattleRandom.FromState(mainState);
        if (snapshot.HitRandomState is { } hitState)
            HitRng = BattleRandom.FromState(hitState);

        _written.Clear();
        foreach (var written in snapshot.Written)
            _written[(written.Order, written.Attribute)] = written.Value;
        _auraActive.Clear();
        foreach (var aura in snapshot.Auras) _auraActive[aura.Order] = aura.Active;
        _auraStatusIds.Clear();
        _auraStatusIds.AddRange(snapshot.AuraStatusIds);
        _mqTriggerCounts.Clear();
        foreach (var count in snapshot.MqCounts)
            _mqTriggerCounts[(count.Order, count.Key)] = count.Count;
        _sepithBonus.Clear();
        foreach (var pair in snapshot.SepithBonus) _sepithBonus[pair.Key] = pair.Value;

        Started = snapshot.Started;
        Victory = snapshot.Victory;
        Defeat = snapshot.Defeat;
        Finished = snapshot.Finished;
    }

    /// <summary>
    /// Whether this board can be run to the end, by the same loop the client drives.
    ///
    /// <see cref="BoardBalance"/> is the cheaper judge and stays the one the training boards use,
    /// because those swing nothing but their common attack and the proxy is that shape on purpose. A
    /// story party casts, so its ceiling is the art rows its orbment offers -- and the boss's DEF sits
    /// above every plain swing, which the proxy cannot see either way. This asks the engine instead,
    /// so a board that would strand the client in a fight it cannot finish is refused before the AP,
    /// the hand-off and the loading panel are spent on it.
    /// </summary>
    public static bool Clearable(OpeningBattleCast.Cast cast,
        IReadOnlyDictionary<int, BattleTiming.Growth>? playerStats = null, int turnBudget = 60)
    {
        var script = new OpeningBattleScript();
        script.Start(cast, playerStats);
        for (var turn = 0; turn < turnBudget && !script.Victory; turn++) script.PlayTurn(0);
        return script.Victory;
    }

    public bool TryPushTutorial()
    {
        // The battle tutorial pages are CN01's story beats; the exam is played by a player who has
        // already been through them.
        if (_tutorialPushed || _cast.MobGroupId != OpeningBattleCast.MobGroupId) return false;
        _tutorialPushed = true;
        return true;
    }

    /// <summary>
    /// The 211 answer to 109. The AT restore is a BattleAttackInfo, not a bare AttrUpdate: the client
    /// only calls UIBattleInfo.Refresh from AttackPerformCmd.OnDataUpdate, so an AttrUpdate alone
    /// changes RoleData but leaves the HP/EP/CP bar where it was. Skill 100000 is the client's
    /// ATBonusSkill (icon_temp / battle_at, camera tracks only); statuses 901-906 carry the small
    /// restore effect. A full pool still gets the effect with no diff/role_update, matching the
    /// reference server's "已经满了也照发演出包".
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlayTurnStart()
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        // SBreakUIEndState re-sends 109 right after 210[1], with the speller already lifted to the
        // front (TimeLineCtrl.SBreak ran on the client's RPCSuccess, and PlaySBreak moved the server
        // queue with it). Wiping the marker on that re-109 made the following 101 run on the
        // interrupted unit instead -- an enemy front inverted the S-craft's target sides.
        if (_sbreakSpeller != Actor) _sbreakSpeller = null;
        var info = ApplyAtBonusAtTurnStart(Of(Actor));
        object[] infos = info is null ? [] : [info];
        return
        [
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CStartTurn,
                Json: [JsonSerializer.Serialize(infos)]),
        ];
    }

    public IReadOnlyList<SyncChannels.Reply> PlayTurn(int aiMode)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        // BattleAiMode.Simple is 半自动: the delegated side only swings its common attack, which is
        // what the client's half-auto button promises. Complex (2) is the full auto picker, and a
        // manual mode (0) only reaches here when the client delegated anyway. Enemy turns keep their
        // own picker regardless of the player's mode.
        var commonOnly = aiMode == 1 && !Of(Actor).Enemy;
        if (_statuses.BlocksAction(Actor))
        {
            return
            [
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CRequestAction, SintArgs: [aiMode]),
                .. SkipTurn(),
            ];
        }

        return
        [
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CRequestAction, SintArgs: [aiMode]),
            .. TakeTurn(commonOnly: commonOnly),
        ];
    }

    /// <summary>
    /// The player picked this action off the command wheel, so there is no RequestAction prompt to
    /// answer -- only the action itself. The wheel only offers what the unit can actually pay, so
    /// the chosen row is what runs; the scripted beat only stands in when the pick is unreadable.
    ///
    /// 101's attackers[0] names the unit the client performed as. For a normal pick that is the
    /// timeline's front, but the S BREAK is an interrupt: the player can spend another party
    /// member's bar on any ally's beat, and PlaySBreak already lifted that ally's slot to the front
    /// the way TimeLineCtrl.SBreak did on the client. The gate here keeps the row on that speller.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlayManualAttack(
        int skillId, IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null,
        int? attackerOrder = null)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        if (attackerOrder is { } oneBased && oneBased > 0 &&
            _units.FirstOrDefault(unit => unit.Order == oneBased - 1) is { Alive: true, Enemy: false } speller &&
            _sbreakSpeller == speller.Order)
        {
            // SBreakState only ever commits the speller's DefaultScraft. If the row the client
            // named is not in the server table (an upgraded/awakened S id this slice did not
            // export), treating the beat as a normal action made the interrupted front unit act --
            // when that front was an enemy the target sides inverted, the bar never moved and the
            // unit walked. Resolve it to the speller's own S row instead.
            if (BattleTiming.SkillOf(skillId) is null)
            {
                var ownScraft = ScraftOf(speller);
                if (ownScraft != 0) skillId = ownScraft;
            }
            // The queue move and the chant drop already happened at 108 (PlaySBreak), mirroring the
            // client's RPCSuccess. SBreak is not idempotent -- calling it again here would shift
            // every other unit's delay a second time.
        }
        // Any other 101 means the S BREAK was cancelled at the target pick or refused by the
        // client's own sheet; the pending speller must not turn a later craft-wheel cast into one.
        _sbreakSpeller = null;
        return TakeTurn(skillId, targetOrders, targetX, targetY);
    }

    /// <summary>
    /// The S row the client's DefaultScraft slot names for one unit. Prefer the payload override the
    /// board authored, then the first S-craft row in the kit the server handed the client.
    /// </summary>
    private int ScraftOf(Unit unit)
    {
        if (_cast.Scrafts.TryGetValue(unit.RoleId, out var authored) &&
            BattleTiming.SkillOf(authored)?.SubType == BattleTiming.SubTypeScraft)
            return authored;
        return (unit.Member.Kit ?? []).FirstOrDefault(id =>
            BattleTiming.SkillOf(id)?.SubType == BattleTiming.SubTypeScraft);
    }

    /// <summary>
    /// 108 is the player committing to the S BREAK, and 210 with intargs[0]=1 is the whole answer:
    /// it releases SBreakUIState, which opens the scraft menu after the speller has been picked.
    /// intargs[0] is that speller's 1-based order -- it need not be the timeline's front, because an
    /// S BREAK interrupts any player beat. The queue move happens here, mirroring the client's
    /// RPCSuccess; the art and its cost arrive as the next 101, so a cancelled target pick costs
    /// nothing but the slot the speller now stands on.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlaySBreak(int spellerOrder = 0)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        var speller = spellerOrder > 0 ? spellerOrder - 1 : Actor;
        // PlayerBattle.HandleSBreak turns 210[0] into BattleEvent(8, false), which is the only thing
        // SBreakUIState listens for on a refusal; a RequestAction frame would leave the menu waiting.
        if (_units.FirstOrDefault(unit => unit.Order == speller)
                is not { Alive: true, Enemy: false } chosen ||
            // BattleUnit.LockSBreak = Unactionable || BanCrafts, and RoleData folds
            // Chaos/SingleTaunt into Unactionable; the portraits hide 发动 on all of them.
            _statuses.LocksSBreak(chosen.Order))
        {
            return
            [
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSBreak, SintArgs: [0]),
            ];
        }
        _sbreakSpeller = chosen.Order;
        // SBreakUIState.RPCSuccess runs TimeLineCtrl.SBreak the moment 210[1] lands, and the
        // turnEndState path then re-sends 109. The server queue has to move with the client's, or
        // that 109 pays the slot's AT restore to the interrupted unit -- the reported "S-break
        // steals the bonus but the heal still goes to the enemy".
        _timeline.SBreak(chosen.Order);
        // The same RPCSuccess drops the speller's chant area (SBreakUIState.cs:80-83): the S-craft
        // replaces the art, it does not release it. Clearing here keeps a later cancelled pick from
        // releasing a chant the client already removed.
        chosen.Chant = null;
        chosen.ChantTargets = null;
        chosen.ChantX = null;
        chosen.ChantY = null;
        var frames = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSBreak, SintArgs: [1]),
        };
        if (CombatStat?.Invoke(CombatSlotSBreak) is { } stat) frames.Add(stat);
        return frames;
    }

    /// <summary>
    /// 103 is a chosen art whose row carries a spell_delay: the client needs the chant announced
    /// before it will spend the turn, and the damage only arrives when the unit comes back round.
    /// The pick stands in for the scripted beat, the same way a manual attack does.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlaySpell(
        int skillId, int? targetX = null, int? targetY = null)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        _sbreakSpeller = null;
        var unit = Of(Actor);
        if (_statuses.BlocksAction(Actor) || _statuses.BansArts(Actor))
        {
            unit.Chant = null;
            return SkipTurn();
        }
        // A confused unit never releases or starts an art; the beat belongs to the confused action.
        if (_statuses.HasCase(Actor, BattleStatuses.Case.Chaos)) return TakeTurn();
        // ArtSituation runs before NerfSituation in the client's situation chain, so a chant that
        // was already holding still releases when the unit is taunted mid-cast. Only a fresh art
        // pick is redirected: a taunted unit swings its common attack at the taunter.
        if (unit.Chant is not null) return ReleaseTurn(unit);
        if (Taunter(unit) is not null) return TakeTurn(commonOnly: true);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var skill = BattleTiming.SkillOf(skillId) ?? CommonAttack(Actor);
        // 103 names the tile the art was aimed at, never a unit. A unit-target art has to turn that
        // point into the order the cast pipeline reads, or TargetsOf falls back to its own default --
        // for a heal, the most wounded ally -- and the art plays on the caster while the player
        // clicked someone else.
        var targetOrders = PickAt(targetX, targetY, skill);
        if (ManualPickIsHidden(unit, skill, targetOrders, targetX, targetY)) return RejectAction();
        var moveTo = ResolveMove(unit, skill, targetOrders, targetX, targetY);
        if (moveTo is null) return RejectAction();
        if (unit.Script.Count > 0) NextBeat(unit);
        var opening = BeginTurn(unit);
        if (skill.SpellDelay > 0f)
            return [..opening, ..Chant(skill, targetOrders, targetX, targetY, moveTo)];
        Pay(unit, skill);
        return [..opening, ..Attack(unit, skill, targetOrders, targetX, targetY, moveTo)];
    }

    /// <summary>
    /// The player leaves the fight. 204 is the client's HandleRetreat frame (is-retreat flag and
    /// rate), but HandleRetreat only sets _eventType=4 -- the event is dispatched by HandleEndTurn,
    /// so a 226 has to follow or FleeState waits forever (the reported "retreat freezes the client").
    /// FleeState then shows its message and, on close, calls Deinitialize -> EndReward (107).
    /// There must be no 202 here: HandleServerEnd clears IsRetreat, which would turn the message's
    /// close into StartPerform instead of leaving the battle.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlayRetreat()
    {
        if (!Started || Finished) return [];
        RemoveDeadFromTimeline();
        Victory = false;
        Defeat = false;
        Finished = true;
        // The 脱兔 family adds to the board rate. The server's base is the 100% documented in
        // GameSession.RetreatRatePercent, so the sum is capped there; if the original base is ever
        // recovered, this is already the place the quartz's percent lands.
        var rate = Math.Min(100, GameSession.RetreatRatePercent +
            Of(Actor).Member.RegularQuartzEffects
                .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.Retreat)
                .Sum(effect => effect.Percent));
        return
        [
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CRetreat,
                SintArgs: [1, rate]),
            EndTurn(),
            .._statuses.EndBattle(),
        ];
    }

    /// <summary>Handing the board over without damage: 207 takes no payload, then the turn ends.</summary>
    public IReadOnlyList<SyncChannels.Reply> PlayWait()
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        _sbreakSpeller = null;
        if (_statuses.BlocksAction(Actor)) return SkipTurn();
        var actor = Actor;
        var unit = Of(actor);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var opening = BeginTurn(unit);
        Spend(actor, StandbyTarry);
        return
        [
            ..opening,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CWait),
            ..CloseTurn(actor),
            EndTurn(),
            ..EndOfBattleFrames(),
        ];
    }

    /// <summary>
    /// Moving costs tarry 20 and ends the turn: MoveState transitions to perform and then
    /// death-check/turn-end, and HandleEndTurn is the only place the client dispatches the move
    /// event (206 alone leaves the listener waiting).
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlayMove(int x, int y)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        _sbreakSpeller = null;
        if (_statuses.BlocksAction(Actor)) return SkipTurn();
        var actor = Actor;
        var unit = Of(actor);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        if (!BattleGrid.CanMove(unit.X, unit.Y, x, y, Effective(unit, "Mov"),
                (nextX, nextY) => BlockedByUnit(unit, nextX, nextY)))
            return RejectAction();
        var opening = BeginTurn(unit);
        unit.X = x;
        unit.Y = y;
        Spend(actor, StandbyTarry);
        return
        [
            ..opening,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CMove,
                Json: [JsonSerializer.Serialize(new { x, y })]),
            ..CloseTurn(actor),
            EndTurn(),
            ..EndOfBattleFrames(),
        ];
    }

    private IReadOnlyList<SyncChannels.Reply> TakeTurn(int chosen = 0,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null,
        bool commonOnly = false)
    {
        var actor = Actor;
        var unit = Of(actor);
        // A client-named target is a lock-on pick; hidden enemies are rejected below, while AI
        // picks are built visible-first after the skill is chosen.
        var explicitPick = targetOrders is { Count: > 0 } || targetX is not null || targetY is not null;
        // A control status interrupts a chant before the release: the unit does not get to finish
        // the cast it was holding when it lost the turn.
        if (_statuses.BlocksAction(actor))
        {
            unit.Chant = null;
            return SkipTurn();
        }
        // Case 1042 混乱: the client's NerfSituation marks the unit Unactionable and delegates the
        // beat to the server, but nothing here may cast a craft/art/S-craft -- even when the client
        // (or a preview step) named one. The reference's _confused_act rolls move / swing at an
        // ally / swing at an opponent with the common attack, and a held chant dies with the beat.
        if (_statuses.HasCase(actor, BattleStatuses.Case.Chaos))
        {
            unit.Chant = null;
            unit.ChantTargets = null;
            unit.ChantX = null;
            unit.ChantY = null;
            return ConfusedTurn(unit);
        }
        if (unit.Chant is not null) return ReleaseTurn(unit);
        unit.TurnStarted = false;
        unit.TurnClosed = false;

        // A scripted dialogue beat consumes its AT slot without an attack; the turn still closes so
        // the unit's own DoT lands (CN01's clown burns on the turn it only speaks).
        if (chosen == 0 && unit.Script.Count > 0 && unit.Beat < unit.Script.Count &&
            unit.Script[unit.Beat] == WaitBeat)
        {
            unit.Beat++;
            var waitOpening = BeginTurn(unit);
            // The dialogue line is the client's performance, not a standby action: 207's HandleWait
            // builds an empty BattleCmd and never touches the timeline, so this beat must not spend
            // one either. A zero-delay Act would still re-sort the acted unit behind anyone sharing
            // its delay, which is what would turn the video's two consecutive clown slots into
            // three actors.
            foreach (var dead in _units.Where(candidate => !candidate.Alive &&
                         _timeline.Holds(candidate.Order)).ToList())
                _timeline.Remove(dead.Order);
            return
            [
                ..waitOpening,
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CWait),
                ..CloseTurn(actor),
                EndTurn(),
                ..EndOfBattleFrames(),
            ];
        }

        // CN01's clown opens with row 240002, whose key is "battle_at" and whose name is
        // 「让你们瞧瞧我的真本事」. NameVisible makes the client print that name over the field,
        // which is the video's line at 1:30.9. The line is its own AT turn: the video shows the
        // clown taking a burn tick after the line, then casting 伪·盐之桩 on its next turn. The
        // burn rides this turn's 225 (CloseTurn merges it) with is_main_skill=false, so the
        // timeline does not move and the clown keeps the front for the cast.
        if (chosen == 0 && unit.Script.Count > 0 && unit.Beat < unit.Script.Count &&
            BattleTiming.SkillOf(unit.Script[unit.Beat]) is { SubType: BattleTiming.SubTypeBattleAt } line)
        {
            unit.Beat++;
            var lineOpening = BeginTurn(unit);
            return [..lineOpening, ..Attack(unit, line, grantsCp: false, spendAt: false)];
        }

        BattleTiming.Skill? skill;
        if (chosen == 0 && unit.Enemy && unit.Script.Count == 0 && !commonOnly)
        {
            if (EnrageSkill(unit) is { } enrage)
            {
                skill = enrage;
            }
            else
            {
                (skill, var aiTargets, var aiX, var aiY) = ChooseEnemyAi(unit);
                if (targetOrders is null or { Count: 0 } && aiTargets is { Count: > 0 })
                {
                    targetOrders = aiTargets;
                    targetX = aiX;
                    targetY = aiY;
                }
            }
        }
        else
        {
            skill = chosen == 0 ? ChooseSkill(unit, commonOnly) : ChosenSkill(unit, chosen, commonOnly);
        }
        // 703/224 (SingleTaunt/AreaTaunt) mark the unit Unactionable on the client, which is what
        // NerfSituation turns into an AI-controlled beat: the player is never offered the wheel, so
        // whatever this branch picks is the whole action. A taunted unit only swings its common
        // attack, and TargetPool's override points that swing at the taunter.
        if (Taunter(unit) is { } tauntTarget)
        {
            skill = CommonAttack(unit.Order);
            targetOrders = [tauntTarget.Order + 1];
            targetX = null;
            targetY = null;
        }
        // A caster with nothing worth casting waits where it stands; it never falls back to the
        // common attack or walks into the party. Taunt is the one rule that still forces a swing.
        if (skill is null) return SkipTurn();
        // SelectUnit.FilterSelectUnits removes invisible enemies from a non-map enemy pick; a stale
        // or forged target order must not spend the turn on a hidden victim either.
        if (explicitPick && ManualPickIsHidden(unit, skill, targetOrders, targetX, targetY))
            return RejectAction();
        // DiscState.HandleDiscLock never offers a button that the unit's own status flags locked.
        // A scripted or auto beat still has to honour the same wall: a silenced unit waits instead
        // of swinging, and a magic-sealed unit cannot fall back to its common attack either.
        if (BannedByStatus(unit, skill)) return SkipTurn();
        // The client's semi-auto pick can name the victim by tile (C2SAttack's strargs[0][3])
        // instead of by order. A unit-target skill then had no target at all: ResolveMove left the
        // body where it stood and TargetsOf fell back to any foe, so the swing played from across
        // the board. Turn that point into the order the rest of the beat already understands.
        if (targetOrders is null or { Count: 0 } && targetX is not null && targetY is not null &&
            !skill.SelectMap)
        {
            var atPoint = _units.FirstOrDefault(candidate => candidate.Alive &&
                candidate.X == targetX && candidate.Y == targetY);
            if (atPoint is not null)
            {
                targetOrders = [atPoint.Order + 1];
            }
            else if (!skill.SelectsSelf && !skill.SelectsSameSide)
            {
                // The client's semi-auto click can land on an empty tile at the edge of its
                // (design-range) overlay. Leaving targetOrders empty made ResolveMove return the
                // caster's own tile and TargetsOf fall back to the first foe with the *design*
                // range, which is how Chloe swung from two tiles out. Turn the empty point into
                // the foe nearest to it, so the normal close-in path runs.
                var nearest = AiHostileTargets(unit, skill)
                    .OrderBy(candidate => Distance(candidate, targetX.Value, targetY.Value))
                    .FirstOrDefault();
                if (nearest is not null) targetOrders = [nearest.Order + 1];
            }
        }
        // A self-centred area skill (雷光击/全身麻醉) is aimed by clicking the caster, but the
        // circle must still contain a foe. Auto mode used to cast it from anywhere: the select
        // side is Self, so ResolveMove stands still and the beat spends CP on an empty circle.
        // A self-centred area skill with every opponent hidden has no visible target either: the
        // AI waits instead of firing a circle at empty air. (The player auto branch below still
        // closes in on the nearest visible foe when one is outside the circle.)
        if (chosen == 0 && skill.SelectsSelf && skill.TargetsEnemy &&
            AiHostileTargets(unit, skill).Count == 0)
            return SkipTurn();
        if (chosen == 0 && unit.Enemy == false && skill.SelectsSelf && skill.TargetsEnemy)
        {
            var areaTargets = AiHostileTargets(unit, skill);
            if (!areaTargets.Any(other => AreaHits(unit, skill.Area, unit.X, unit.Y, other)))
            {
                var nearest = areaTargets
                    .OrderBy(other => DistanceToBody(other, unit.X, unit.Y))
                    .FirstOrDefault();
                return nearest is null ? SkipTurn() : Advance(unit, nearest);
            }
        }
        // Auto mode sends no pick at all: the client hands the beat to the server. Without one,
        // TargetsOf fell back to "any living foe", which let every card swing from across the board
        // as if its range were the whole map. Pick the nearest foe here so ResolveMove's move+range
        // check is what decides, exactly as it does for a manual click.
        //
        // The enemy side needs the same pick. A scripted beat only names a skill id, never a victim,
        // so its `targetOrders` is empty too: leaving enemies out of this branch had them stand on
        // their spawn tile and hit the party from the far side of the board (probe: enemy at (7,3)
        // swinging at (12,6), distance 5.83, RNG 1). They now close in with their own MOV and the
        // common attack lands at range, which is what the board is laid out for.
        var autoPick = !skill.SelectsSelf && targetOrders is null or { Count: 0 } &&
                       targetX is null && targetY is null;
        (int X, int Y)? moveTo = null;
        if (autoPick)
        {
            var foes = AiHostileTargets(unit, skill)
                .OrderBy(foe => Distance(unit, foe))
                .ToList();
            // Invisible opponents are simply not there for an AI beat. No visible target means the
            // unit waits where it stands (待机); waiting never deadlocks because the turn still ends.
            if (HostileOf(skill) && foes.Count == 0) return SkipTurn();
            var moveRange = Effective(unit, "Mov");
            var blocked = (Func<int, int, bool>)((x, y) => BlockedByUnit(unit, x, y));
            // An S-craft is a cut-in performed where the unit already stands (reference
            // _interrupt_info: a BattleAttackInfo inserted into the action, never a move). This has
            // to be settled before the select-map aim branch below, which otherwise picks a
            // reachable tile for a circle/full-map row and walked the caster to the party.
            if (skill.SubType == BattleTiming.SubTypeScraft)
            {
                moveTo = (unit.X, unit.Y);
            }
            else foreach (var foe in foes)
            {
                if (skill.SelectMap)
                {
                    if (BattleGrid.IsRectangle(skill.Area))
                    {
                        // The beam starts at the caster's centre and runs through the selected tile.
                        // Aiming at the foe's own tile puts the foe on that centre line, and
                        // ResolveMove stands the caster inside the row's own range (30 for every
                        // shipped rectangle), so the caster is never the pivot and the anchor at once.
                        targetOrders = [foe.Order + 1];
                        targetX = foe.X;
                        targetY = foe.Y;
                        moveTo = ResolveMove(unit, skill, targetOrders, targetX, targetY);
                        if (moveTo is null) continue;
                        break;
                    }
                    // A select-map circle is centred on the tile the caster moves to, and a body
                    // cell of the victim has to fall inside MapCircleArea.Contains.
                    var aim = BattleGrid.Reachable(unit.X, unit.Y, moveRange, blocked)
                        .Where(tile => BodyCells(foe).Any(cell => BattleGrid.AreaContains(
                            skill.Area, unit.X, unit.Y, tile.X, tile.Y, cell.X, cell.Y)))
                        .OrderBy(tile => DistanceToBody(foe, tile.X, tile.Y))
                        .Select(tile => ((int X, int Y)?)tile)
                        .FirstOrDefault();
                    if (aim is not { } point) continue;
                    targetOrders = [foe.Order + 1];
                    targetX = point.X;
                    targetY = point.Y;
                    moveTo = point;
                    break;
                }
                var pick = new[] { foe.Order + 1 };
                // The skill's own reach decides whether the caster moves; the client's wheel offers
                // exactly the same range, so no separate close-in preference is applied here.
                moveTo = ResolveMove(unit, skill, pick, null, null);
                if (moveTo is null) continue;
                targetOrders = pick;
                break;
            }
            if (foes.Count > 0 && moveTo is null)
            {
                // Nothing in reach this beat: walk toward the nearest foe with the manual move's own
                // frames (206 + end-turn) instead of swinging from where the unit stands.
                if (!skill.SelectMap && skill.AttackRange(Effective(unit, "Rng")) <= 0f) return RejectAction();
                return Advance(unit, foes[0]);
            }
        }
        if (moveTo is null)
        {
            // A manual pick names the tile/unit the player committed to. ResolveMove is the server's
            // A* stand-in: it returns the tile the caster must stand on, not just a yes/no check.
            moveTo = ResolveMove(unit, skill, targetOrders, targetX, targetY);
            if (moveTo is null)
            {
                // The client's target-select states only listen for the action they asked for: a
                // 230 (S2CRequestAction) has no listener there, so refusing a committed craft or
                // art leaves the 确定 button looking dead. The player already saw that victim on a
                // valid target tile, so spend the beat closing in with the manual move's own frames
                // instead -- exactly the fallback the common attack has always used. A same-side or
                // self pick never reaches here (ResolveMove casts in place).
                if (NearestPickedFoe(unit, targetOrders, targetX, targetY) is { } foe)
                    return Advance(unit, foe);
                return RejectAction();
            }
        }
        var opening = BeginTurn(unit);
        // The cost leaves on the cast, not on the release: the client drops the bar the moment the
        // charge starts, and a two-beat art that paid twice would spend EP its row never named.
        if (skill.SpellDelay > 0f)
            return [..opening, ..Chant(skill, targetOrders, targetX, targetY, moveTo)];

        Pay(unit, skill);
        return [..opening, ..Attack(unit, skill, targetOrders, targetX, targetY, moveTo)];
    }

    /// <summary>
    /// The row the player committed to, which stands in for the scripted beat either way: a pick the
    /// unit can pay runs as chosen, and one the export cannot name or the pool cannot cover falls back
    /// to the plan. The beat advances in both cases, or a player who keeps choosing the common attack
    /// would be handed the same scripted turn forever.
    /// </summary>
    private BattleTiming.Skill ChosenSkill(Unit unit, int skillId, bool commonOnly = false)
    {
        var chosen = BattleTiming.SkillOf(skillId);
        // An S-craft is never substituted: the client only offers it at CP > 99 and the player has
        // already picked the target, so a server row that cannot pay it is a CP-accounting bug, not
        // a reason to play some other craft in its place.
        if (chosen is not null &&
            (Affordable(unit, chosen) || chosen.SubType == BattleTiming.SubTypeScraft))
        {
            if (unit.Script.Count > 0) NextBeat(unit);
            return chosen;
        }
        return ChooseSkill(unit, commonOnly);
    }

    /// <summary>
    /// The beat this unit takes. A story guest follows its scripted plan; a board that named a kit
    /// (the exam players) spends its S-craft once the CP gate opens and otherwise picks any
    /// affordable hostile craft/art at random, with the free common attack as the fallback.
    ///
    /// The pool is the unit's own <see cref="Unit.Kit"/> and nothing else. An owned role's arts come
    /// from its account build (the crafts its ledger learned, the orbment the client rebuilds the
    /// 魔法 tab from), and a board hands a story guest its kit explicitly; the design role row's six
    /// skill columns are the *enemy* AI's pool (<see cref="ChooseEnemyAi"/>) and must never leak into
    /// a player-side beat, or a character the account owns would cast a monster's kit.
    /// </summary>
    private BattleTiming.Skill ChooseSkill(Unit unit, bool commonOnly = false)
    {
        var common = CommonAttack(unit.Order);
        // 半自动: a delegated party member only uses the ordinary swing. Scripted guests and enemies
        // never set commonOnly, so their authored skill/beat selection is untouched.
        if (commonOnly) return common;
        if (unit.Script.Count > 0)
        {
            var scripted = BattleTiming.SkillOf(NextBeat(unit)) ?? common;
            return Affordable(unit, scripted) ? scripted : common;
        }

        if (!_units.Any(other => other.Alive && IsHostile(unit, other))) return common;

        var candidates = unit.Kit
            .Select(BattleTiming.SkillOf)
            .OfType<BattleTiming.Skill>()
            // Full auto is an attacker: heals/buffs (formula != 0) and same-side rows stay off the
            // table even when their power would out-rank every damage option.
            .Where(skill => skill.Formula == 0 && skill.TargetsEnemy && Affordable(unit, skill))
            .ToList();
        // The S row is spent as soon as the client's gate opens. Ranking it against the crafts made
        // 缇欧's エーテルバスター lose every time both floored at 1 damage against a high-ADF enemy:
        // a stable sort kept ビームザンバー (earlier in her kit) on the tie, so full auto never
        // fired the S even with CP over 99.
        var scraft = candidates.FirstOrDefault(skill => skill.SubType == BattleTiming.SubTypeScraft);
        if (scraft is not null) return scraft;
        // Below the S gate every affordable craft/art is equally likely, whatever its damage. A
        // damage ranking always spent the same rows (缇欧's beam beat 绝对零度 on power), so the
        // utility rows -- freeze, debuffs -- never came out and auto looked like a fixed rotation.
        if (candidates.Count > 0) return candidates[Rng.Next(candidates.Count)];
        return common;
    }

    /// <summary>世界讨伐's last-line enrage: below the threshold, every Nth boss action is the ultimate.</summary>
    private BattleTiming.Skill? EnrageSkill(Unit unit)
    {
        if (EnrageSkillId == 0 || EnrageBelowPercent <= 0) return null;
        var maxHp = unit.Stats.MaxHp;
        if (maxHp <= 0 || (long)unit.Hp * 100 > (long)maxHp * EnrageBelowPercent) return null;
        _enrageActs.TryGetValue(unit.Order, out var acts);
        _enrageActs[unit.Order] = ++acts;
        if (EnrageEveryTurns > 0 && acts % EnrageEveryTurns != 0) return null;
        return BattleTiming.SkillOf(EnrageSkillId);
    }

    /// <summary>The next scripted skill for this unit, or its common attack once the plan runs out.</summary>
    private int NextBeat(Unit unit)
    {
        var plan = unit.Script;
        var beat = unit.Beat < plan.Count ? plan[unit.Beat] : 0;
        if (beat == WaitBeat)
        {
            unit.Beat++;
            return beat;
        }
        // The S BREAK is only ever chosen when the client would have offered it, so a CP shortfall
        // sends the unit back to its common attack instead of a cast the wheel never showed.
        if (beat != 0 && !Affordable(unit, BattleTiming.SkillOf(beat)!))
        {
            beat = 0;
        }
        unit.Beat++;
        return beat == 0 ? unit.Stats.CommonAtk : beat;
    }

    /// <summary>
    /// The reference server's enemy AI (_enemy_ai_crafts / on_action_request): a random affordable
    /// craft with ENEMY_CRAFT_CHANCE (0.5), then an art with ENEMY_ART_CHANCE (0.35), else the
    /// common attack. The target is a random living opponent, with stealth skipped unless every
    /// opponent is hidden (_pick_player_target); TargetPool already applies the taunt override.
    /// A role with no row keeps the old designed-art/kit fallback.
    ///
    /// One divergence from the reference: a support row (one whose cast side never names the enemy
    /// team) only enters the pool when it would actually change something. The reference rolls a
    /// craft and casts it, which is how 寒冰至尊 310342 -- whose whole craft pool is 4065, a
    /// GainHp 10% max self-heal -- spent half its turns topping up a full health bar while the
    /// party stood untouched. See <see cref="WorthCasting"/>.
    /// </summary>
    private (BattleTiming.Skill? Skill, IReadOnlyList<int>? Targets, int? X, int? Y)
        ChooseEnemyAi(Unit unit)
    {
        // The reference table covers ordinary mobs. A challenge schedule or an operator board may
        // carry a kit the table does not, so its own skill list is the fallback; a role with no
        // kit falls back to its design skill columns. A role with neither keeps the common attack.
        // The client has the same list through the role row (or the enemy's crafts payload).
        //
        // The design columns are read off the role row (<see cref="BattleTiming.SkillsOfRole"/>)
        // rather than off the unit's stats, because they are the *enemy* pool: the same columns on
        // an owned character belong to the monster that model plays, and no player-side beat may
        // reach them (see <see cref="ChooseSkill"/>).
        var info = BattleAiTables.Of(unit.RoleId);
        if (info is null && unit.Kit.Count > 0)
            info = BattleAiTables.FromSkills(unit.Kit, unit.Stats.CommonAtk);
        info ??= BattleAiTables.FromSkills(
            BattleTiming.SkillsOfRole(unit.RoleId), unit.Stats.CommonAtk);
        if (info is not { } pool)
            return (CommonAttack(unit.Order), null, null, null);
        // A caster (the スードルード statues) has no offensive stats: its design columns are the only
        // actions it can take, and the common attack is a 1-damage swing that would also make it
        // walk. Its crafts keep the reference roll, self-destruct row 4095 included: the totem has
        // ~500k HP behind capped DEF/ADF, so that 自滅 beat is what ends the encounter (the JP
        // guide tells the player to just wait it out). Only the reference's fall-through -- swing
        // or walk -- is replaced: the statue casts an art, or waits where it stands.
        var caster = BattleAiTables.StyleOf(unit.RoleId) == "caster";
        var crafts = _statuses.BansCrafts(unit.Order)
            ? []
            : UsableSkills(unit, pool.Crafts);
        var arts = _statuses.BansArts(unit.Order)
            ? []
            : UsableSkills(unit, pool.Arts);
        BattleTiming.Skill skill = pool.Atk != 0 && BattleTiming.SkillOf(pool.Atk) is { } tableAtk
            ? tableAtk
            : CommonAttack(unit.Order);
        // The S-craft is a candidate only when the pool names one and the unit can actually pay it:
        // Affordable is the same CP gate the wheel uses (Cp > 99), and the beat path already calls
        // Pay for any chosen skill. LocksSBreak folds the same stun/ban cases the client's
        // LockSBreak reads, so a sealed unit never reaches this branch.
        var scraft = pool.Scraft != 0 ? BattleTiming.SkillOf(pool.Scraft) : null;
        var canScraft = scraft is not null &&
                        !scraft.DeathTrigger &&
                        !_statuses.LocksSBreak(unit.Order) &&
                        !BannedByStatus(unit, scraft) &&
                        Affordable(unit, scraft);
        if (caster)
        {
            // Same priority as the reference (craft, then art), minus the common-attack fallback:
            // a statue never swings or steps. When nothing is left it waits.
            if (crafts.Count > 0 && Rng.NextDouble() < BattleAiTables.CraftChance)
                skill = crafts[Rng.Next(crafts.Count)];
            else if (arts.Count > 0)
                skill = arts[Rng.Next(arts.Count)];
            else if (crafts.Count > 0)
                skill = crafts[Rng.Next(crafts.Count)];
            else return (null, null, null, null);
        }
        else if (crafts.Count > 0 && Rng.NextDouble() < BattleAiTables.CraftChance)
            skill = crafts[Rng.Next(crafts.Count)];
        else if (canScraft && Rng.NextDouble() < BattleAiTables.ScraftChance)
            skill = scraft!;
        else if (arts.Count > 0 && Rng.NextDouble() < BattleAiTables.ArtChance)
            skill = arts[Rng.Next(arts.Count)];
        // 758 的公都警察 106108/106109/106110 把 role rng 和普攻行（8092/8093/8094）的 rng 都写成 0：
        // AttackRange 于是为 0，近战普攻连相邻格都够不到，AI 掷到普攻的回合只会原地等待，玩家看到
        // 的是「敌人不会普通攻击」。普通攻击的最小射程是 1（含对角相邻），这里只给 AI 的普攻打底；
        // 玩家手动攻击仍按设计行自己的射程判定。
        if (skill.SubType == 0 &&
            skill.AttackRange(Effective(unit, "Rng")) <= 0f)
            skill = skill with { Rng = 1f, PlusRoleRng = false };
        var target = PickAiTarget(unit, skill);
        if (target is null) return (skill, null, null, null);
        var orders = new[] { target.Order + 1 };
        // A select-map art is cast at a tile; use the chosen target's own tile so the client's
        // area overlay and the server's MapArea filter start from the same point.
        return skill.SelectMap
            ? (skill, orders, target.X, target.Y)
            : (skill, orders, null, null);
    }

    private List<BattleTiming.Skill> AffordableSkills(Unit unit, IReadOnlyList<int> ids) =>
        ids.Select(BattleTiming.SkillOf).OfType<BattleTiming.Skill>()
            .Where(skill => skill.Id != 0 && Affordable(unit, skill)).ToList();

    /// <summary>
    /// The pool the AI may actually draw from: affordable, and -- for a support row -- still useful.
    /// A hostile row is always a candidate; only rows that never name the enemy team have to pass
    /// <see cref="WorthCasting"/>. A death_trigger row (every 自爆) is never an action at all: it
    /// plays off the beating blow in <see cref="DeathBombHits"/>.
    /// </summary>
    private List<BattleTiming.Skill> UsableSkills(Unit unit, IReadOnlyList<int> ids) =>
        AffordableSkills(unit, ids)
            .Where(skill => !skill.DeathTrigger && (HostileOf(skill) || WorthCasting(unit, skill)))
            .ToList();

    /// <summary>
    /// Whether a support row still changes something, the way a player would judge the wheel:
    /// a recovery only when a unit it reaches is below the hurt threshold, a buff only when a unit
    /// it reaches is missing one of the statuses the row grants. A row that would heal a full bar or
    /// re-apply a buff that is already up is not worth the turn, so the AI falls through to its
    /// arts or its common attack instead.
    /// </summary>
    private bool WorthCasting(Unit unit, BattleTiming.Skill skill)
    {
        var pool = TargetPool(unit, skill).Where(target => target.Alive).ToList();
        if (pool.Count == 0) return false;
        if (Recovers(skill))
            return pool.Any(target => HurtPercent(target) < BattleRules.Ai.HealThreshold);
        var granted = GrantedStatuses(skill);
        // A support row with no status at all (a pure delay push, a cleanse shell) has nothing to
        // measure against; let it through rather than silently deleting it from the pool.
        if (granted.Count == 0) return true;
        return pool.Any(target => MissingAny(target, granted));
    }

    /// <summary>
    /// A row that restores a pool. The GainHp/GainEp/GainCp cases are what 4065 carries
    /// (status 509, case 256, params [2,10] = 10% of max HP); a row that instead states its heal as
    /// power over ATS ships <c>heals</c> from the exporter and carries no such status.
    /// </summary>
    private static bool Recovers(BattleTiming.Skill skill) =>
        skill.Heals == true || skill.Statuses.Any(status => status.Case
            is BattleStatuses.Case.GainHp or BattleStatuses.Case.GainEp or BattleStatuses.Case.GainCp);

    /// <summary>
    /// The statuses a support row would leave behind. The Basic shell (case 1, the log marker every
    /// add list carries) and the empty case say nothing about the row's worth, so a row that only
    /// has those is treated as having nothing to measure -- a cleanse or a delay push still goes
    /// through instead of being deleted from the pool by the redundancy test.
    /// </summary>
    private static List<int> GrantedStatuses(BattleTiming.Skill skill) =>
        skill.Statuses
            .Where(status => status.Id != 0 &&
                status.Case is not (BattleStatuses.Case.None or BattleStatuses.Case.Basic))
            .Select(status => status.Id).Distinct().ToList();

    private bool MissingAny(Unit target, IReadOnlyList<int> granted)
    {
        var carried = _statuses.Of(target.Order).Select(entry => entry.Id).ToHashSet();
        return granted.Any(id => !carried.Contains(id));
    }

    /// <summary>HP as a percentage of max, the number every heal threshold is measured against.</summary>
    private static int HurtPercent(Unit unit) =>
        unit.MaxHp <= 0 ? 100 : (int)(100L * Math.Max(0, unit.Hp) / unit.MaxHp);

    /// <summary>
    /// The side a row's cast actually reaches, resolved the way <see cref="TargetPool"/> resolves it
    /// (cast flags, else select flags, else the enemy team). The AI reads this instead of
    /// <c>Skill.TargetsEnemy</c>, which only looks at the cast column and would call a row whose
    /// export left that column empty an attack.
    /// </summary>
    private static int CastSideOf(BattleTiming.Skill skill) =>
        skill.CastTargets != 0 ? skill.CastTargets
        : skill.SelectTargets != 0 ? skill.SelectTargets
        : BattleTiming.TargetEnemyTeam;

    private static bool HostileOf(BattleTiming.Skill skill) =>
        (CastSideOf(skill) &
            (BattleTiming.TargetEnemyTeam | BattleTiming.TargetEnemyTeamSubstitute)) != 0;

    /// <summary>
    /// One target. A hostile row keeps the reference's random living opponent, with stealth skipped
    /// until only hidden units remain. A support row is aimed instead: the most hurt ally for a
    /// recovery, the first ally still missing a status for a buff -- a random pick would heal a
    /// full-HP ally next to a dying one.
    /// </summary>
    private Unit? PickAiTarget(Unit unit, BattleTiming.Skill skill)
    {
        var pool = TargetPool(unit, skill).Where(target => target.Alive).ToList();
        if (pool.Count == 0) return null;
        // Only hostile rows treat stealth as hidden; an ally is visible to its own side, so a
        // support row may still heal or buff an invisible ally. No visible foe means no target.
        if (HostileOf(skill))
        {
            pool = VisibleOnly(pool);
            if (pool.Count == 0) return null;
            return pool[Rng.Next(pool.Count)];
        }
        if (Recovers(skill)) return pool.OrderBy(HurtPercent).First();
        var granted = GrantedStatuses(skill);
        return granted.Count == 0
            ? pool[0]
            : pool.FirstOrDefault(target => MissingAny(target, granted)) ?? pool[0];
    }

    private BattleTiming.Skill CommonAttack(int order) =>
        BattleTiming.SkillOf(Of(order).Stats.CommonAtk)
        ?? throw new InvalidOperationException($"role {Of(order).RoleId} has no common attack row");

    /// <summary>
    /// DiscState.HandleDiscLock's three walls, read as skill families: BanCrafts locks the Attack
    /// button (the plain swing), the Combat button (every craft, S BREAK included) and the S BREAK
    /// button itself; BanArts locks the Magic page. A status that seals one family must not be
    /// bypassed by a scripted beat or by auto mode.
    /// </summary>
    private bool BannedByStatus(Unit unit, BattleTiming.Skill skill) =>
        _statuses.BansCrafts(unit.Order) && skill.SubType is 0 or 1 or 2 ||
        _statuses.BansArts(unit.Order) && skill.SubType is 3 or 4;

    /// <summary>
    /// The signed AT shift a skill's adds carry: GainDelay (262) delays the victim, LoseDelay (263)
    /// advances it. SkillInfo.AffectedDelay sums the same case_params for the client, so both sides
    /// apply one number.
    /// </summary>
    private static int AffectedDelayOf(BattleTiming.Skill skill)
    {
        var delay = 0;
        foreach (var status in skill.Statuses)
        {
            var amount = status.Params.Count > 0 ? status.Params[0] : 0;
            if (status.Case == BattleStatuses.Case.GainDelay) delay += amount;
            else if (status.Case == BattleStatuses.Case.LoseDelay) delay -= amount;
        }
        return delay;
    }

    private bool Affordable(Unit unit, BattleTiming.Skill skill) => skill.Expend switch
    {
        BattleTiming.ExpendCp => skill.SubType == BattleTiming.SubTypeScraft
            ? unit.Cp > SBreakCpGate
            : unit.Cp >= CostOf(unit, skill),
        BattleTiming.ExpendEp => unit.Ep >= CostOf(unit, skill),
        _ => true,
    };

    /// <summary>
    /// A non-injurious skill's recovery: its power is a percentage of the caster's ATS, matching the
    /// art/craft rows that carry no GainHp status (紧急治疗 power250, 回复术 150...). The caller
    /// clamps it to the victim's missing HP and never applies it to a hostile target.
    /// </summary>
    private int HealOf(Unit caster, Unit victim, BattleTiming.Skill skill)
    {
        var heal = skill.Power / 100f * Effective(caster, "Ats") *
                   BattleRules.Healing.AtsPercent / 100f;
        // 714/715 and 1066/1067 are read on the unit being healed, the same side the reference's
        // _heal_gain reads them from.
        var rate = _statuses.HealRate(victim.Order) + _statuses.SkillHealRate(victim.Order);
        return Math.Max(1, (int)MathF.Round(heal * (100 + rate) / 100f));
    }

    /// <summary>
    /// The cost the client's wheel shows: the row's number scaled by the role's own rates, then
    /// EnCostType applied to the pool. The rates live on the RoleData the client holds, statuses
    /// included, so this reads the same composed attributes the panel displays.
    /// </summary>
    private int CostOf(Unit unit, BattleTiming.Skill skill)
    {
        // 黄金罗刹 (JP 164671-3): non-S crafts cost 0 CP while status 11644 is live.
        if (skill.SubType == 2 && skill.Expend == BattleTiming.ExpendCp &&
            _statuses.HasStatus(unit.Order, 11644))
            return 0;
        var epRate = skill.Expend == BattleTiming.ExpendEp &&
                     BattleTiming.EpCostRateAttribute(skill.Element) is { } attribute
            ? Effective(unit, attribute)
            : 100;
        // 1060/1061 Increase/DecreaseAllEpCostRate: (ValueType, Value). The per-element rate above is
        // the element's own column; this row shifts every EP cost, as a percent or as flat points.
        var (epPercent, epPoint) = _statuses.AllEpCost(unit.Order);
        if (skill.Expend == BattleTiming.ExpendEp && epPercent != 0)
            epRate = epRate * (100 + epPercent) / 100;
        var cost = BattleTiming.CostOf(skill,
            skill.Expend == BattleTiming.ExpendEp ? unit.Ep : unit.Cp,
            skill.Expend == BattleTiming.ExpendEp ? MaxEpOf(unit) : unit.MaxCp,
            epRate, Effective(unit, "CpCostRate"), Effective(unit, "CpCostPoint"));
        if (skill.Expend == BattleTiming.ExpendEp)
        {
            cost += epPoint;
            // The regular quartz 省EP family prints "消耗 EP-N%" and has no attribute slot.
            var discount = unit.Member.RegularQuartzEffects
                .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.EpCost)
                .Sum(effect => effect.Percent);
            if (discount != 0)
                cost = (int)MathF.Floor(cost * Math.Max(0, 100 - discount) / 100f);
        }
        return Math.Max(0, cost);
    }

    /// <summary>
    /// The chant time: the client's per-element SpellTarry map first, then the regular quartz 驱动
    /// family's all-element percentage (the quartz row has no attribute slot for it).
    /// </summary>
    private float SpellDelayFor(Unit unit, BattleTiming.Skill skill)
    {
        var delay = BattleTiming.SpellDelayFor(skill, unit.Member.SpellTarryChange);
        var drive = unit.Member.RegularQuartzEffects
            .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.SpellDelay)
            .Sum(effect => effect.Percent);
        var tarryRate = _statuses.SpellTarryRate(unit.Order, skill.Element);
        return drive == 0 && tarryRate == 0
            ? delay
            : MathF.Floor(delay * Math.Max(0, 100 + tarryRate - drive) / 100f);
    }

    /// <summary>
    /// The action recovery after an art: the 铃 family only matches its own element.
    /// </summary>
    private float ReleaseDelay(Unit unit, BattleTiming.Skill skill)
    {
        var bell = unit.Member.RegularQuartzEffects
            .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.ElementDelay &&
                             effect.Element == skill.Element)
            .Sum(effect => effect.Percent);
        var delay = SkillTarryFor(unit, skill);
        return bell == 0
            ? delay
            : MathF.Floor(delay * Math.Max(0, 100 - bell) / 100f);
    }

    /// <summary>
    /// The action recovery after any cast: 1064/1065 skill-tarry statuses shift the row's own
    /// delay by their signed percent (100 => free action; e.g. Elise's 凛々しき少女).
    /// </summary>
    private float SkillTarryFor(Unit unit, BattleTiming.Skill skill)
    {
        var rate = _statuses.SkillTarryRate(unit.Order, ClientSkillType(skill.SubType));
        return rate == 0
            ? skill.Delay
            : MathF.Floor(skill.Delay * Math.Max(0, 100 + rate) / 100f);
    }

    private static BattleTiming.Status BuildStatus(int id, IReadOnlyList<int>? overrides = null)
    {
        var row = BattleTiming.StatusOf(id)
            ?? throw new InvalidOperationException($"status {id} is not in the exported rows");
        var parameters = row.Params.ToArray();
        if (overrides is not null)
            for (var i = 0; i < overrides.Count && i < parameters.Length; i++)
                parameters[i] = overrides[i];
        return new BattleTiming.Status(row.Id, row.Case, parameters, row.Flags, row.Attr)
        {
            Icon = row.Icon,
            EventCounterCap = row.EventCounterCap,
            EventCounterVisible = row.EventCounterVisible,
            ExcludingGroup = row.ExcludingGroup,
        };
    }

    /// <summary>
    /// Action-start passive refresh: 凛々しき少女 re-applies its 1-turn craft-tarry status before
    /// the craft's delay is settled, and a unit carrying 可憐な羽 refreshes the package to 2 turns
    /// when it uses an attack/craft/art/item.
    /// </summary>
    private List<SyncChannels.Reply> ActionStartPassiveFrames(Unit unit, BattleTiming.Skill skill)
    {
        var frames = new List<SyncChannels.Reply>();
        var skillType = ClientSkillType(skill.SubType);
        foreach (var passiveId in unit.Member.PassiveSkills)
        {
            if (BattlePassiveEffects.CraftDelayRefreshOf(passiveId) is not { } refresh ||
                !refresh.SkillTypes.Contains(skillType)) continue;
            frames.AddRange(_statuses.Apply(unit.Order,
                BuildStatus(refresh.Status, refresh.Params), unit.Order));
        }
        if (BattlePassiveEffects.FeatherRule is { } feather &&
            _statuses.HasStatus(unit.Order, feather.Marker))
        {
            foreach (var grant in feather.Package)
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Status, grant.Params), unit.Order));
        }
        // 武之至極: battle start, or using a craft, activates 铁骑; while it is active a craft has
        // a 30% chance to arm the next-turn buffs (delay -100% / craft damage +100% / crit damage +100%).
        if (_zeroDrive.TryGetValue(unit.Order, out var zeroDrive) &&
            zeroDrive.SkillTypes.Contains(skillType) && skill.Formula == 0)
        {
            foreach (var grant in zeroDrive.RefreshStatuses)
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
        }
        if (skillType == 2 && _tieqi.TryGetValue(unit.Order, out var tieqi))
        {
            foreach (var grant in tieqi.RefreshStatuses)
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
            if (_statuses.HasStatus(unit.Order, tieqi.TriggerMarker) &&
                (tieqi.Chance >= 100 || Rng.Next(100) < tieqi.Chance))
                _tieqiPending.Add(unit.Order);
        }
        if (_preSkillSelf.TryGetValue(unit.Order, out var preRules))
            foreach (var rule in preRules)
                if (rule.TriggerSkills.Contains(skill.Id))
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(rule.Status, rule.Params), unit.Order));
        return frames;
    }

    private void AdvanceWuxiangStacks(Unit unit, BattleTiming.Skill skill)
    {
        if (!_wuxiang.TryGetValue(unit.Order, out var rule)) return;
        var skillType = ClientSkillType(skill.SubType);
        if (skillType is not (1 or 2)) return;
        var current = _wuxiangStacks.GetValueOrDefault(unit.Order);
        if (current < rule.MaxStacks) _wuxiangStacks[unit.Order] = current + 1;
    }

    private int WuxiangCritBonus(Unit unit) =>
        _wuxiang.TryGetValue(unit.Order, out var rule)
            ? _wuxiangStacks.GetValueOrDefault(unit.Order) * rule.CritPerStack
            : 0;

    private int WuxiangDamageBonus(Unit unit) =>
        _wuxiang.TryGetValue(unit.Order, out var rule)
            ? _wuxiangStacks.GetValueOrDefault(unit.Order) * rule.DamagePerStack
            : 0;

    /// <summary>
    /// Chanting turn: pay the art's EP and tell the client who is charging, then end the turn where
    /// it stands. RPCArt.HandleCmd previews GetTarry(SpellDelay) when 205 arrives, but the preview is
    /// never accepted: ArtCastState puts Skill.Delay on the release request, so the actual AT cost
    /// is the art's Delay. Moving the caster by SpellDelay here would put the clown ahead of
    /// Estelle's release in CN01's verified opening order.
    ///
    /// The action-end settlement this beat owes (DoT, per-turn regen, crisis master quartz) must not
    /// travel as a standalone 203: PlayerBattle.HandleAttack replaces the pending BattleCmd with that
    /// frame, so the 205 just pushed would be dropped and the client would never run SpellPerformCmd
    /// (no spell FX, no timeline art icon). CloseTurn's merge path collects those infos instead, and
    /// they ride the spell command's battleTickInfo bucket (the second polling string), which
    /// PerformDataHandler.AddTickCmd plays after SpellPerformCmd.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Chant(BattleTiming.Skill skill,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null,
        (int X, int Y)? moveTo = null)
    {
        var unit = Of(Actor);
        if (moveTo is { } moved)
        {
            unit.X = moved.X;
            unit.Y = moved.Y;
        }
        var zeroDriveFrames = new List<SyncChannels.Reply>();
        if (_zeroDrive.TryGetValue(unit.Order, out var zeroDrive) &&
            zeroDrive.SkillTypes.Contains(ClientSkillType(skill.SubType)) && skill.Formula == 0)
        {
            foreach (var grant in zeroDrive.RefreshStatuses)
                zeroDriveFrames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
        }
        Pay(unit, skill);
        unit.Chant = skill.Id;
        unit.ChantTargets = targetOrders;
        unit.ChantX = targetX;
        unit.ChantY = targetY;
        // The client's RPCArt.HandleCmd previews GetTarry(SpellDelay) as soon as 205 arrives, so the
        // chant turn has to move the server queue too. The ArtCast characteristic scales the row's
        // spell_delay (SkillInfo.ComputeSpellingTarry), so the same map the client holds drives both.
        Spend(unit.Order, SpellDelayFor(unit, skill));
        var target = TargetsOf(unit, skill, targetOrders, targetX, targetY).FirstOrDefault();
        // ArtCastState.GetAreaFocusTile hands a select-map art the MapTile under the cursor and
        // every other art the BattleUnit itself, and RPCArt.AICreateArea reads the same split. A
        // non-select-map art carrying a point would be cast on a BattleUnit where a MapTile is
        // expected, so only a select-map row names one.
        var point = skill.SelectMap && target is not null ? TileOf(target) : null;
        var chantTicks = new List<object>();
        var closeFrames = CloseTurn(unit.Order, chantTicks);
        var frames = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSpell,
                SintArgs: [unit.Order],
                Json: [JsonSerializer.Serialize(new
                {
                    skill_id = skill.Id,
                    target_point = point,
                    target_uid = target?.Uid,
                    // BattleRpc carries 1-based orders; RoleData.OnDeserialized takes the zero back off.
                    target_battle_order = target is null ? 0 : target.Order + 1,
                })]),
        };
        frames.AddRange(closeFrames);
        frames.AddRange(zeroDriveFrames);
        if (chantTicks.Count > 0)
        {
            frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                SintArgs: [4],
                Json: ["[]", JsonSerializer.Serialize(chantTicks)]));
        }
        frames.Add(EndTurn());
        return frames;
    }

    /// <summary>
    /// The beat after the charge is a real AT turn: it opens, applies the slot's AT bonus, and only
    /// then releases. Resetting TurnStarted/TurnClosed matters because the chant beat already closed
    /// the previous turn; leaving them set would skip the release's status tick and AT frame.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ReleaseTurn(Unit unit)
    {
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var opening = BeginTurn(unit);
        return [..opening, ..Release(unit)];
    }

    /// <summary>The stored art fires with its own statuses and damage.</summary>
    private IReadOnlyList<SyncChannels.Reply> Release(Unit unit)
    {
        var skill = BattleTiming.SkillOf(unit.Chant!.Value)!;
        unit.Chant = null;
        var targets = unit.ChantTargets;
        var x = unit.ChantX;
        var y = unit.ChantY;
        unit.ChantTargets = null;
        unit.ChantX = null;
        unit.ChantY = null;
        return Attack(unit, skill, targets, x, y, tarry: ReleaseDelay(unit, skill));
    }

    /// <summary>
    /// ItemUIState resolves an item to a skill (Param1) and its own Delay. The item does not pay
    /// CP/EP and does not bank the per-action CP; everything else is the same cast pipeline, so a
    /// heal item's GainHp status lands in the pool and its resource tick closes on this very turn.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> PlayItem(int skillId, int delay,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null)
    {
        if (!Started || Victory || Finished) return [];
        RemoveDeadFromTimeline();
        _sbreakSpeller = null;
        if (_statuses.BlocksAction(Actor) || _statuses.BansItems(Actor)) return SkipTurn();
        var unit = Of(Actor);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var skill = BattleTiming.SkillOf(skillId) ?? CommonAttack(Actor);
        if (ManualPickIsHidden(unit, skill, targetOrders, targetX, targetY)) return RejectAction();
        var moveTo = ResolveMove(unit, skill, targetOrders, targetX, targetY);
        if (moveTo is null) return RejectAction();
        var opening = BeginTurn(unit);
        return
        [
            ..opening,
            ..Attack(unit, skill, targetOrders, targetX, targetY, moveTo,
                tarry: delay, grantsCp: false, itemUse: true),
        ];
    }

    /// <summary>
    /// The item-use passive: every 「使用回复道具时，有概率不消耗」 effect sums into one chance, and a
    /// pass keeps the bag cell. The caller rolls before PlayItem moves the turn on.
    /// </summary>
    public bool RollItemSave()
    {
        var chance = Of(Actor).Member.MasterQuartzEffects
            .Where(effect => effect.Kind == MasterQuartzTables.EffectKind.ItemSave)
            .Sum(effect => effect.Amount);
        return chance > 0 && Rng.Next(100) < chance;
    }

    private IReadOnlyList<SyncChannels.Reply> Attack(Unit unit, BattleTiming.Skill skill,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null,
        (int X, int Y)? moveTo = null, float? tarry = null, bool grantsCp = true,
        bool spendAt = true, bool itemUse = false)
    {
        // The client's RPCAttack.AddMovePerformCmd reads S2CAttack's movePosition and plays the
        // path before the swing. The server has to stand on that tile here so the frame, the range
        // check and every later turn use the same body position.
        if (moveTo is { } moved)
        {
            unit.X = moved.X;
            unit.Y = moved.Y;
        }
        var actionStartFrames = ActionStartPassiveFrames(unit, skill);
        if (unit.Alive && _iceProtection.TryGetValue(unit.Order, out var ice) &&
            (itemUse || ClientSkillType(skill.SubType) == 2))
            actionStartFrames.AddRange(ApplyIceProtection(unit, ice));
        if (unit.Alive && _dragonArts.ContainsKey(unit.Order))
            actionStartFrames.AddRange(ApplyDragonArtsUse(unit, skill, itemUse));
        if (unit.Alive && _rakshasa.ContainsKey(unit.Order))
            actionStartFrames.AddRange(ApplyRakshasaUse(unit, skill));
        AdvanceWuxiangStacks(unit, skill);
        var victims = TargetsOf(unit, skill, targetOrders, targetX, targetY);
        // The hit is measured against the attributes as they already stand, then this beat's statuses
        // land, and only then is the playback written -- so the same frame that draws the icon also
        // reports the number the icon stands for. A same-side target (a self buff, an ally heal) is
        // a real victim of the cast but not of a damage formula: it takes no HP and banks no CP.
        var attacking = victims.Any(victim => IsHostile(unit, victim));
        // AT bonus case 13 is a debuff on the slot's owner: the reference's _at_bonus_begin stores
        // 'Guard（本回合你的攻击会被对方 guard）' as at_guard[order], and on_player_attack reads it
        // off the CASTER then zeroes every hostile hit. It never shields the victim from incoming
        // damage. A guarded swing cannot crit either -- the reference discards the crit orders.
        var guardedTurn = unit.TurnGuarded;
        // The reference rolls crit_rate (percentage points) unless a force_crit row already won;
        // arts-only master quartz chances join the rate for a magical skill. A guarded swing is
        // settled without either roll, exactly as the AT-bonus crit is discarded there.
        var critRate = Effective(unit, "CriticalExtraRate") + _statuses.CritRate(unit.Order) +
            WuxiangCritBonus(unit);
        if (attacking && ClientSkillType(skill.SubType) == 3)
            critRate += unit.Member.MasterQuartzEffects
                .Where(effect => effect.Kind == MasterQuartzTables.EffectKind.ArtsCrit)
                .Sum(effect => effect.Amount);
        var guaranteedCrit = _statuses.HasStatus(unit.Order, 11622);
        var critical = attacking && !guardedTurn &&
            (guaranteedCrit || unit.NextCritical || (critRate > 0 && Rng.Next(100) < critRate));
        var instantDeath = attacking && unit.NextInstantDeath;
        if (attacking)
        {
            unit.NextCritical = false;
            unit.NextInstantDeath = false;
        }
        // Physical beats roll DEX/AGL; arts always land. A miss still appears in attackees_info so
        // the client can draw MISS, but it deals no damage, consumes no guard and applies no status.
        var hitFlags = victims
            .Select(victim => !IsHostile(unit, victim) || skill.AtkType == 1 || RollHit(unit, victim, skill))
            .ToList();
        // An evade is the defender's roll: a master quartz 「回避时」 passive may turn the next
        // attack into a critical, so the miss has to be reported to the victim's own effects.
        // A stage with the enemy_evade rule adds one extra defender roll after a physical attack
        // already passed the ordinary accuracy roll (arts remain unavoidable, matching the engine's
        // 必中 rule), and any missed/evaded player attack grants the enemy its damage-up status.
        var enemyEvadeRule = unit.Enemy ? null : _cast.Rules?.EnemyEvade;
        var enemyEvadeStatuses = new BattleTiming.Status?[victims.Count];
        var enemyEvadeFrames = new List<SyncChannels.Reply>();
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!IsHostile(unit, victim)) continue;
            if (hitFlags[i] && !unit.Enemy && victim.Enemy &&
                enemyEvadeRule is { EvadePercent: > 0 } evade && skill.AtkType != 1 &&
                HitRng.NextDouble() * 100 < evade.EvadePercent)
                hitFlags[i] = false;
            if (hitFlags[i]) continue;
            MasterQuartzEvadeCrit(victim);
            if (!unit.Enemy && victim.Enemy &&
                enemyEvadeRule is { DamageUpPercent: > 0 } damageUp)
            {
                enemyEvadeStatuses[i] = ApplyEnemyEvadeDamageUp(victim, unit,
                    damageUp.DamageUpPercent, enemyEvadeFrames);
            }
        }
        // Survivors are read before any damage lands so the kill rewards can tell a fresh kill
        // from a body the board already carried.
        var wasAlive = victims.Select(victim => victim.Alive).ToArray();
        // guards[i] means "this victim guards the blow", which is what the client draws as is_guard
        // on the victim's row; the source is the caster's slot, so every hostile target sees it.
        var guards = victims
            .Select(victim => IsHostile(unit, victim) && guardedTurn)
            .ToList();
        var damage = new List<int>();
        var immunes = new bool[victims.Count];
        var reflects = new bool[victims.Count];
        var reflectedDamage = new int[victims.Count];
        // The reflect row that fired, kept for attackees_info: R_DesignStatusRow.Fx is the reflect
        // animation itself, and it has to travel as a status entry for the client to play it (see
        // the landedStatuses note below). Captured before ConsumeReflect, which removes a 「一次」
        // row from the pool.
        var reflectFx = new BattleTiming.Status?[victims.Count];
        var magic = skill.AtkType == 1;
        var shieldBreaks = new List<SyncChannels.Reply>();
        // A识破弱点 (161011-3): remove the target's magic immunity/reflect rows before the hit,
        // so the debuff rows can land through the guard it was carrying.
        if (skill.StripMagicGuards)
        {
            for (var i = 0; i < victims.Count; i++)
            {
                if (!hitFlags[i] || !IsHostile(unit, victims[i])) continue;
                shieldBreaks.AddRange(_statuses.RemoveCases(victims[i].Order,
                    BattleStatuses.Case.ImmuneAnyDamage, BattleStatuses.Case.ReflectAnyDamage,
                    BattleStatuses.Case.ImmuneMagicalDamage, BattleStatuses.Case.ReflectMagicalDamage));
            }
        }
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!IsHostile(unit, victim) || !hitFlags[i])
            {
                damage.Add(0);
                continue;
            }
            // Guard is not a property of the victim at all, so it is settled before the victim's
            // own immunity/reflect bits: a guarded blow deals nothing and cannot be reflected.
            if (guards[i])
            {
                damage.Add(0);
                continue;
            }
            var shield = ShieldAgainst(unit, victim, skill, magic, critical, instantDeath);
            shieldBreaks.AddRange(shield.Breaks);
            if (shield.Immune)
            {
                immunes[i] = true;
                damage.Add(0);
                continue;
            }
            if (shield.Reflect)
            {
                reflectedDamage[i] = shield.Reflected;
                reflects[i] = true;
                reflectFx[i] = shield.Fx;
                damage.Add(0);
                continue;
            }
            var dealt = DamageOf(unit, victim, skill, critical);
            if (instantDeath) dealt = victim.Hp;
            damage.Add(dealt);
        }
        // 灵猫's party-wide absorb: a proc nullifies its printed share of the hit before the HP
        // write, so the attackee row and the bar tell the same number. (The JP data also heals HP;
        // the CN/TW text only says 吸收, so the heal is not invented here.)
        for (var i = 0; i < victims.Count; i++)
        {
            var absorbed = MasterQuartzAbsorb(victims[i], damage[i]);
            if (absorbed > 0) damage[i] -= absorbed;
        }
        // The hit itself always lands in full. 物理吸收/魔法吸收 pays its share back afterwards, as
        // a separate self-heal performance (AbsorbRecoveryHits): PlayerBattle applies role_update
        // before the attack plays, so a single frame could only ever show the net number -- the
        // damage-then-recovery presentation needs two perform commands on the same polling list.
        // A 战斗不能回避 charge turns a lethal write into its share instead, so the damage number
        // stays the full hit while the bar stops at 1.
        var deathWardFrames = new List<SyncChannels.Reply>();
        var deathWardSaves = new BattleStatuses.DeathWardSave?[victims.Count];
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            var dealt = damage[i];
            var before = victim.Hp;
            deathWardSaves[i] = SurviveLethal(victim, dealt, deathWardFrames, magic);
            if (deathWardSaves[i] is null) victim.Hp = Math.Max(0, victim.Hp - dealt);
            if (dealt > 0) victim.Gains(CpPerHit);
            var hitLoss = unit.Enemy && !victim.Enemy ? _cast.Rules?.CpDrain?.HitLoss ?? 0 : 0;
            if (dealt > 0 && hitLoss > 0) victim.Cp = Math.Max(0, victim.Cp - hitLoss);
            if (victim.Enemy) DamageDealt += before - victim.Hp;
        }
        // The reflected half lands on the caster as its own performance, not as an extra row in the
        // caster's own cast -- and it is applied only after the main frame is built, so neither its
        // cost_update nor its role_update can carry the post-reflect HP (that leak is what dropped
        // the bar the instant the spell was chosen). Both presentations are driven by the skill's
        // BSC, and the BSC only has takes for the dolls it is given: AttackBehavior.BscHit pops a
        // DamageArgs for the doll the take names, and BscOpponents is built from Damages -- so a
        // casting unit listed as its own attackee has no opponent take to fire, and
        // BoardAttackBehaviour (what every CN craft and art plays) draws the injured pose, the bar
        // and the number only from that callback. The reflector therefore casts the returned hit
        // itself, exactly like a counter: its own BattleAttackInfo in this same polling, with the
        // caster of the original spell as the attackee. The client then plays the reflector's cast
        // (the flash on its doll) and the caster's hit take (injured pose, red number, bar drop).
        if (spendAt) Spend(unit.Order, tarry ?? SkillTarryFor(unit, skill));
        var affectedDelay = AffectedDelayOf(skill);

        // Damage wakes Sleep -- and only Sleep. The reference's _wake_sleep_on_damage removes 1045
        // and nothing else, and the client has no damage-clears-freeze rule either: 冰冻 (1048)
        // runs out on its own counter. Remove it before this beat's own statuses land, so a skill
        // that applies Sleep is not immediately cleared by its own damage.
        var broken = victims
            .Zip(damage)
            .Where(pair => pair.Second > 0)
            .SelectMany(pair => _statuses.RemoveCases(pair.First.Order,
                BattleStatuses.Case.Sleep))
            .ToList();
        var landed = new List<SyncChannels.Reply>();
        landed.AddRange(actionStartFrames);
        landed.AddRange(shieldBreaks);
        landed.AddRange(deathWardFrames);
        landed.AddRange(enemyEvadeFrames);
        var cancels = new bool[victims.Count];
        var diffs = new int[victims.Count];
        // formula != 0 is R_DesignSkillForm's non-injurious family (heals/buffs). A heal row carries
        // its amount in power, not in an adds[] status, so it has to be paid here rather than by
        // ApplyResourceCase. Same-side only: an enemy-target non-injurious row is a debuff, not a heal.
        // The sub_type 4 support arts all share formula 1 / power 30, so the exporter marks the heal
        // arts explicitly; the older rows keep the formula heuristic.
        var heals = skill.Heals ??
            (skill.Formula != 0 && !skill.Statuses.Any(status => status.Case == BattleStatuses.Case.GainHp));
        if (heals && skill.Power > 0)
        {
            for (var i = 0; i < victims.Count; i++)
            {
                var victim = victims[i];
                if (IsHostile(unit, victim) || !victim.Alive) continue;
                var missing = MaxHpOf(victim) - victim.Hp;
                if (missing <= 0) continue;
                var heal = Math.Min(missing, HealOf(unit, victim, skill));
                if (heal <= 0) continue;
                victim.Hp += heal;
                diffs[i] = heal;
            }
        }
        var diffsEp = new int[victims.Count];
        var diffsCp = new int[victims.Count];
        var showMobInfo = new bool[victims.Count];
        var watchPushes = new List<SyncChannels.Reply>();
        // Only the statuses this beat actually put into the pool may travel in attackees_info:
        // AttackBehavior.HandleStatus adds an icon and plays its FX for every entry there
        // (AttackBehavior.cs:286-299), so a resisted row would paint a stun the unit does not have.
        // The one exception is a reflected hit, whose own row goes in below for its FX alone.
        var landedStatuses = new List<BattleTiming.Status>[victims.Count];
        for (var i = 0; i < victims.Count; i++)
        {
            landedStatuses[i] = [];
            if (enemyEvadeStatuses[i] is { } evadeStatus) landedStatuses[i].Add(evadeStatus);
            if (deathWardSaves[i] is { } save) landedStatuses[i].AddRange(save.Statuses);
            var victimUnit = Of(victims[i].Order);
            ApplyVictimEffects(unit, victimUnit, skill, i, hitFlags[i], guards[i], immunes[i],
                reflects[i], IsHostile(unit, victimUnit), damage, cancels, diffs, diffsEp,
                diffsCp, showMobInfo, landedStatuses, landed, watchPushes,
                warded: deathWardSaves[i] is not null);
        }
        // 罗刹: attack craft damage strips victim death ward and shields.
        if (unit.Alive && skill.AtkType != 1 && ClientSkillType(skill.SubType) == 2 &&
            skill.Formula == 0)
            StripRakshasaProtections(unit, victims, hitFlags, damage, landed);
        // 統制 (Rufus): enemy craft wards refresh party support; attack arts triggering a ward
        // strip every enemy death ward.
        for (var i = 0; i < victims.Count; i++)
        {
            if (!hitFlags[i] || deathWardSaves[i] is null || !IsHostile(unit, victims[i])) continue;
            if (ClientSkillType(skill.SubType) == 2)
                RefreshGovernanceOnWardTrigger(victims[i], landed);
            if (ClientSkillType(skill.SubType) == 3 && _statuses.HasStatus(unit.Order, 11595))
                foreach (var enemy in _units.Where(other => other.Enemy != unit.Enemy))
                    landed.AddRange(_statuses.RemoveCases(enemy.Order, BattleStatuses.Case.ImmuneDeath));
        }
        // 龙之连击 clause 3: enemy attack triggering Angelica's ward or killing her strips enemy wards.
        for (var i = 0; i < victims.Count; i++)
        {
            if (!hitFlags[i] || !IsHostile(unit, victims[i])) continue;
            if (deathWardSaves[i] is not null || !victims[i].Alive)
                StripEnemyDeathWardsOnAngelicaEvent(victims[i], landed);
        }
        // 王国军的精英: when an enemy normal attack / craft / pursuit triggers a death ward on
        // an ally, every battlefield ally refreshes the 3-charge ward.
        if (ClientSkillType(skill.SubType) is 1 or 2)
        {
            for (var i = 0; i < victims.Count; i++)
                if (deathWardSaves[i] is not null)
                {
                    RefreshRoyalOrderWardsOnTrigger(victims[i], landed);
                    RefreshValkyrieOnWardTrigger(victims[i], landed);
                }
        }
        // 鹰眼 (160691-3): normal attack / craft / item use cleanses living allies' ailments and
        // grants 心眼 for 3 turns (hit/evade, crit rate, crit damage, CP cost down).
        if (_aegisEye.TryGetValue(unit.Order, out var aegisEye) &&
            ClientSkillType(skill.SubType) is 1 or 2)
        {
            foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
            {
                landed.AddRange(_statuses.RemoveCases(ally.Order,
                    [.. BattleTiming.CleanseCasesOf("ailments")]));
                foreach (var grant in new[]
                         {
                             BuildStatus(614, [aegisEye.Duration, 1, aegisEye.Hit]),
                             BuildStatus(545, [aegisEye.Duration, 1, aegisEye.Evade]),
                             BuildStatus(547, [aegisEye.Duration, 1, aegisEye.Crit]),
                             BuildStatus(709, [aegisEye.Duration, aegisEye.CritDamage]),
                             BuildStatus(221, [aegisEye.Duration, 1, aegisEye.CpCost]),
                         })
                    landed.AddRange(_statuses.Apply(ally.Order, grant, unit.Order));
                if (aegisEye.CpPerTurn > 0)
                    _aegisEyeCp[ally.Order] = (aegisEye.CpPerTurn, aegisEye.Duration);
            }
            if (aegisEye.EnemyVulnerablePercent > 0)
            {
                var duration = Math.Max(1, aegisEye.EnemyVulnerableDuration);
                foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != unit.Enemy))
                    landed.AddRange(_statuses.Apply(enemy.Order,
                        BuildStatus(200010124, [duration, 1, aegisEye.EnemyVulnerablePercent]),
                        unit.Order));
            }
        }
        // 光明之环 (122671-2): at max CP the revive-heal also grants every reached living ally
        // DEF+50% for the rest of the battle (damage 0 -> permanent; text names no duration).
        if (skill.MaxCpDefUp && unit.CastAtMaxCp && !attacking)
        {
            var defBuff = BuildStatus(516, [0, 2, 50]);
            for (var i = 0; i < victims.Count; i++)
            {
                if (IsHostile(unit, victims[i]) || !victims[i].Alive) continue;
                landed.AddRange(_statuses.Apply(victims[i].Order, defBuff, unit.Order));
                landedStatuses[i].Add(defBuff);
            }
        }
        // 救赎圣坛曲 (162481-3): at max CP every reached living ally also gains all-element
        // effectiveness -30/40/50% for 5 turns (case 557 row 9652).
        if (skill.MaxCpAllElementReduce > 0 && unit.CastAtMaxCp && !attacking)
        {
            var allReduce = BuildStatus(9652, [5, 1, skill.MaxCpAllElementReduce]);
            for (var i = 0; i < victims.Count; i++)
            {
                if (IsHostile(unit, victims[i]) || !victims[i].Alive) continue;
                landed.AddRange(_statuses.Apply(victims[i].Order, allReduce, unit.Order));
                landedStatuses[i].Add(allReduce);
            }
        }
        // 神圣之环 (163451-3): at CP200 every reached living ally also gains damage reduction
        // -30/40/50% for 5 turns (FinalAtkReduceRate row 9471).
        if (skill.MaxCpDamageReduce > 0 && unit.CastAtMaxCp && !attacking)
        {
            var damageReduce = BuildStatus(9471, [5, 1, skill.MaxCpDamageReduce]);
            for (var i = 0; i < victims.Count; i++)
            {
                if (IsHostile(unit, victims[i]) || !victims[i].Alive) continue;
                landed.AddRange(_statuses.Apply(victims[i].Order, damageReduce, unit.Order));
                landedStatuses[i].Add(damageReduce);
            }
        }
        // 枪术牵制 (163121-2): a CP200 S-craft re-applies 风牙 to every living enemy.
        if (unit.Alive && unit.CastAtMaxCp && skill.SubType == BattleTiming.SubTypeScraft &&
            _windFang.TryGetValue(unit.Order, out var windFang))
        {
            foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != unit.Enemy))
                foreach (var grant in windFang.RefreshStatuses)
                    landed.AddRange(_statuses.Apply(enemy.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
        }
        // 教官的决心 (161691-3): named crafts grant 紫电·鸣 / 紫电·光 for 6 turns.
        if (_namedAfterSkill.TryGetValue(unit.Order, out var namedRules) && unit.Alive)
        {
            foreach (var namedRule in namedRules)
            {
                if (!namedRule.TriggerSkills.Contains(skill.Id)) continue;
                foreach (var grant in namedRule.Statuses)
                    landed.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
            }
        }
        // 宫廷剑术的极致 (161491-3): named crafts grant every living ally a 3-turn buff.
        if (_namedAfterParty.TryGetValue(unit.Order, out var partyRules) && unit.Alive)
        {
            foreach (var partyRule in partyRules)
            {
                if (!partyRule.TriggerSkills.Contains(skill.Id)) continue;
                foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
                    foreach (var grant in partyRule.Statuses)
                        landed.AddRange(_statuses.Apply(ally.Order,
                            BuildStatus(grant.Id, grant.Params), unit.Order));
            }
        }
        // 亚尔赛德的剑技: a damaging craft refreshes 苍刃 (3 turns), grants other allies craft
        // damage and clears 霸剑 stacks.
        if (_azureBlade.TryGetValue(unit.Order, out var azureRule) && unit.Alive &&
            ClientSkillType(skill.SubType) == 2 && skill.Formula == 0 &&
            Enumerable.Range(0, victims.Count).Any(i => hitFlags[i] && damage[i] > 0 &&
                IsHostile(unit, victims[i])))
        {
            foreach (var grant in azureRule.RefreshStatuses)
                landed.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
            _baJianStacks[unit.Order] = 0;
            if (azureRule.AllyCraftDamage > 0)
            {
                var allyBuff = BuildStatus(9472,
                    [azureRule.AllyDuration, 0, 2, azureRule.AllyCraftDamage, azureRule.AllyCraftDamage]);
                foreach (var ally in _units.Where(other => other.Alive &&
                             other.Order != unit.Order && other.Enemy == unit.Enemy))
                    landed.AddRange(_statuses.Apply(ally.Order, allyBuff, unit.Order));
            }
        }
        // 妹の務め II/III (164492-3): using any attack/craft/art/item strips the target's
        // CP-cost-reduction/zero-cost statuses on a damaging hit or a shield-blocked hit.
        if (BattlePassiveEffects.CpCostStripRule is { } cpStrip &&
            _statuses.HasStatus(unit.Order, cpStrip.Marker))
        {
            for (var i = 0; i < victims.Count; i++)
            {
                if (!hitFlags[i] || !IsHostile(unit, victims[i])) continue;
                if (damage[i] <= 0 && !guards[i] && !immunes[i]) continue;
                landed.AddRange(_statuses.RemoveCases(victims[i].Order, [.. cpStrip.Cases]));
            }
        }
        // エリアドミネーション (165331-3): attack crafts/arts remove the enemy's 空の領域 whether
        // the shield blocked the hit or damage landed.
        if (BattlePassiveEffects.AreaDominationRule is { } domination &&
            _statuses.HasStatus(unit.Order, domination.StripMarker) &&
            ClientSkillType(skill.SubType) is 2 or 3)
        {
            for (var i = 0; i < victims.Count; i++)
            {
                if (!hitFlags[i] || !IsHostile(unit, victims[i])) continue;
                if (damage[i] <= 0 && !guards[i] && !immunes[i]) continue;
                landed.AddRange(_statuses.RemoveStatus(victims[i].Order, domination.GuardStatus));
            }
        }
        // 凛々しき少女 II/III + バーニングスピリット: strip enemy 战斗不能回避 on the named
        // skills (Elise on damage/shield success; Juna only when the ward actually triggered).
        foreach (var passiveId in unit.Member.PassiveSkills)
        {
            if (BattlePassiveEffects.DeathGuardStripOf(passiveId) is not { } stripRule ||
                !stripRule.TriggerSkills.Contains(skill.Id)) continue;
            for (var i = 0; i < victims.Count; i++)
            {
                if (!hitFlags[i] || !IsHostile(unit, victims[i])) continue;
                var strip = stripRule.Condition == "ward_triggered"
                    ? deathWardSaves[i] is not null
                    : damage[i] > 0 || guards[i] || immunes[i];
                if (strip)
                    landed.AddRange(_statuses.RemoveCases(victims[i].Order,
                        BattleStatuses.Case.ImmuneDeath));
            }
        }
        // A reflected hit flashes: R_DesignStatusRow.Fx on the reflect row IS the reflect animation,
        // and 771/773/769 all point at fx 3 (status rows 87/89/91, 2015, 504, 5580-5583...), which is
        // why 物理反击/魔法反击/全伤害反击 look identical in game -- the guard rows are a different
        // effect entirely (fx 0 + floating text 61). It has to ride attackees_info: AttackBehavior
        // .OnEndFx (:286-299) is the only path that plays a status FX per event, while
        // BattleUtil.SyncUnitStatusFx and UpdateRoleStatusFx both skip one-shot rows when they
        // rebuild auras. StatusFxCtrl.AddStatus then only plays an id that is not already attached,
        // and a one-shot removes itself after LifeTime -- so every reflect has to re-send the row.
        for (var i = 0; i < victims.Count; i++)
            if (reflectFx[i] is { } flash) landedStatuses[i].Add(flash);
        // GainDelay/LoseDelay adds shift the victim's AT slot. The client does the same inside
        // TimeLinePerformCmd.AffectedChange once it sees is_delay, so the server queue has to move by
        // the same signed amount. A resisted delay row must not move it: the shift is the status
        // landing, not the hit connecting, and the flag the client reads has to say the same.
        var delayLanded = victims.Select((_, i) => landedStatuses[i].Any(status =>
            status.Case is BattleStatuses.Case.GainDelay or BattleStatuses.Case.LoseDelay)).ToArray();
        if (affectedDelay != 0)
        {
            var delayedOrders = victims.Where((_, i) => hitFlags[i] && delayLanded[i])
                .Select(victim => victim.Order).ToList();
            _timeline.ChangeDelay(delayedOrders, affectedDelay, unit.Order);
        }
        // A beaten unit's chant dies with it: the reference server sends cancel_spell for a dead
        // chanter, and the client's chant area would otherwise hang over the corpse.
        for (var i = 0; i < victims.Count; i++)
        {
            if (!hitFlags[i] || damage[i] <= 0 || victims[i].Hp > 0) continue;
            var dead = Of(victims[i].Order);
            if (dead.Chant is null) continue;
            dead.Chant = null;
            dead.ChantTargets = null;
            dead.ChantX = null;
            dead.ChantY = null;
            cancels[i] = true;
        }
        // R_DesignSkillRow's KnockbackDirection/KnockbackDistance: the client only plays the
        // new_position it is handed (AttackPerformCmd.OnMove -> MapManager.MoveUnit), so the tile
        // has to be computed here. A body-Three unit is too large to displace. Only a select-map
        // circle is centred on the chosen tile, so a pull gathers around the tile it was drawn
        // around (暗物质/紫電一閃). A rectangle is a beam that pivots on the caster and runs through
        // the chosen tile: measuring direction from the tile threw the victims before the click
        // back toward the caster, so beams and full-map rows keep the caster as the origin.
        var centre = skill.SelectMap && skill.Area is >= 2 and <= 8;
        var knockbackOriginX = centre && targetX is { } originX ? originX : unit.X;
        var knockbackOriginY = centre && targetY is { } originY ? originY : unit.Y;
        // Knockback mutates each victim's tile, and a destination is blocked by the bodies still
        // standing there. Apply it from the far side inward on a push and from the near side
        // outward on a pull: the leading bodies step into free tiles first, so a whole line shifts
        // instead of every body but the last being pinned by its neighbour.
        var knockbackPull = skill.KbDistance < 0 || skill.KbDirection == 5;
        var knockbackOrder = Enumerable.Range(0, victims.Count)
            .Where(i => hitFlags[i] && damage[i] > 0 && victims[i].Alive && IsHostile(unit, victims[i]))
            .OrderBy(i => (knockbackPull ? 1 : -1) * Math.Max(
                Math.Abs(victims[i].X - knockbackOriginX),
                Math.Abs(victims[i].Y - knockbackOriginY)))
            .ToList();
        var knockbacks = new (int X, int Y)?[victims.Count];
        var suppressKnockback = _thresholdForm.TryGetValue(unit.Order, out var formRule) &&
            formRule.NoKnockback && ClientSkillType(skill.SubType) is 1 or 2;
        if (!suppressKnockback)
            foreach (var i in knockbackOrder)
                knockbacks[i] = KnockbackOf(unit, victims[i], skill, knockbackOriginX,
                    knockbackOriginY);
        // Damage conversion (1081-1087). The attacker converts the damage it dealt into HP/EP/CP
        // (1082/1085, 1083/1086, 1084/1087); a hurt unit converts damage taken into HP (1081). The
        // reference sums the rate from the passive/status pools and rounds once per pool, with a
        // minimum of one point (battle.py:16435-16455).
        var dealtTotal = damage.Sum();
        var casterConverted = false;
        if (dealtTotal > 0 && unit.Alive)
        {
            casterConverted |= ConvertPool(unit, AttrHp, dealtTotal,
                BattleStatuses.Case.DamageConvertToHpPassive,
                BattleStatuses.Case.DamageConvertToHp);
            casterConverted |= ConvertPool(unit, AttrEp, dealtTotal,
                BattleStatuses.Case.DamageConvertToEpPassive,
                BattleStatuses.Case.DamageConvertToEp);
            casterConverted |= ConvertPool(unit, AttrCp, dealtTotal,
                BattleStatuses.Case.DamageConvertToCpPassive,
                BattleStatuses.Case.DamageConvertToCp);
        }
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!hitFlags[i] || damage[i] <= 0 || !victim.Alive || !IsHostile(unit, victim))
                continue;
            ConvertPool(victim, AttrHp, damage[i], BattleStatuses.Case.HurtConvertToHp);
        }
        // One BattleAttackInfo per cast, not one per victim. PlayerBattle deserializes strargs[0] as a
        // List<BattleAttackInfo> and PerformDataHandler plays each entry as its own full skill
        // performance, so a per-victim list turns one group art into N consecutive casts of the same
        // art. attackees_info is the dictionary that carries every victim of this one cast.
        //
        // cost_update keeps the post-cost CP the cast just took; the acting unit's final CP (the
        // +10 it banks for the turn) rides in roles_data_update instead. AttackPerformCmd applies
        // cost_update, refreshes the bar, then applies role_update -- a separate S2CAttrUpdate frame
        // arrived before that playback and was overwritten by cost_update, which is why the bar
        // stopped at the cost value while the server kept the banked CP.
        var onHurtHeals = OnHurtHealHits(victims, wasAlive, hitFlags, damage);
        var onHurtBuffs = OnHurtPartyBuffHits(victims, wasAlive, hitFlags, damage, landed);
        var wardRewards = new List<object>();
        ApplyWardRewards(victims, immunes, magic, landed, wardRewards);
        var dualProcResources = new List<object>();
        ApplyDualProc(unit, skill, victims, hitFlags, damage, landed, dualProcResources);
        var attackedResources = new List<object>();
        ApplyAttackedDebuffs(unit, victims, hitFlags, landed, attackedResources);
        // Crisis/heavy-wound checks run after every HP change this beat made and before the Hit
        // payloads are written, so a buff the victim just gained is in the same role_update.
        ApplyThresholdFormPassives(landed);
        SyncHpAboveBuffs(landed);
        var mqResources = MasterQuartzHpTriggers(landed);
        MasterQuartzKillRewards(unit, victims, wasAlive, skill, mqResources);
        ApplyPassiveKillRewards(unit, victims, wasAlive, skill, mqResources);
        // 必杀之破 clause 2 (「使用终极狼牙拳·改攻击敌人时，5%概率CP+100」): the S-craft roll. It has to
        // happen before cost_update is built, or the bar the client refreshes loses the 100.
        ApplyOnAttackHit(unit, victims, damage, hitFlags);
        ApplyBailianDamageTrigger(unit, victims, damage, hitFlags);
        PassiveScraftCp(unit, skill, attacking && hitFlags.Any(hit => hit));
        var costUpdate = ResourceUpdate(unit);
        // An S craft spends the whole bar and then banks the same +10 every other action does;
        // the user's live observation is the authority here (the CN01 frame's low CP was misread).
        // Healing/buffing has no hostile target; the +10 is for landing an attack, not for casting.
        var bankedCp = grantsCp && attacking && hitFlags.Any(hit => hit);
        if (bankedCp) unit.Gains(CpPerAction);
        var hits = new List<object>
        {
            Hit(unit, victims, damage, skill, critical, guards, hitFlags, cancels, diffs,
                diffsEp, diffsCp, knockbacks, showMobInfo, immunes, reflects, costUpdate,
                bankedCp, casterConverted, landedStatuses, delayLanded, mainSkill: spendAt),
        };
        // The returned hit plays right after the cast that fed it, one frame per reflector: the
        // reflector is the caster of its own frame and answers with its own 反击 row, so its doll
        // flashes and the original caster's doll takes the hit. It is built here, after the main
        // frame, because ReflectHits is what writes the caster's HP -- doing that earlier put the
        // post-reflect value into the main frame's cost_update and dropped the bar before anything
        // had played.
        hits.AddRange(ReflectHits(unit, victims, skill, reflects, reflectedDamage, damage.Sum(),
            landed));
        // The absorb payback rides behind the hit that fed it: the main info already drew the full
        // damage, and this second beat raises the bar back by the typed row's share.
        hits.AddRange(AbsorbRecoveryHits(unit, victims, damage, hitFlags, guards, immunes,
            reflects, magic));
        hits.AddRange(mqResources);
        hits.AddRange(onHurtHeals);
        hits.AddRange(onHurtBuffs);
        hits.AddRange(wardRewards);
        hits.AddRange(dualProcResources);
        hits.AddRange(attackedResources);
        // A missed physical beat opens the defender's 反击 window. The counter is a second
        // BattleAttackInfo in this same polling, not a second S2CAttack: HandleAttack replaces the
        // client's BattleCmd on every 203, so a separate counter 203 would drop the main swing's
        // whole payload and the player would see only a sudden counter from the old tile.
        // 千手悔拳 (131211): 「不给其反击机会」 -- the beat cannot be answered by a counter even
        // when its physical swing misses. Every other beat keeps the normal miss-counter window.
        if (!skill.NoCounter)
            hits.AddRange(CounterHits(unit, victims, hitFlags, landed));
        // 必杀之破 clause 1 (「使用音速攻击·改、零·飞狼碎击拳·改攻击敌人时，有50%概率额外触发一次追击」):
        // a follow-up swing that rides this same polling, exactly like a counter -- a second 203
        // would replace the client's BattleCmd and drop the craft that opened it.
        hits.AddRange(PursuitHits(unit, victims, damage, hitFlags, skill, landed));
        // ファインファイト (165321-3): physical attack crafts launch up to 4 fixed STR×5000%
        // pursuits on each damaged enemy, ignoring damage reduction and draining 30 CP each.
        hits.AddRange(FineFightPursuitHits(unit, victims, damage, hitFlags, skill, landed));
        hits.AddRange(BladeFlashHits(unit, victims, damage, hitFlags, skill, landed));
        hits.AddRange(FiePursuitHits(unit, victims, hitFlags, skill, landed));
        hits.AddRange(PartyPursuitHits(unit, victims, hitFlags, skill, landed));
        hits.AddRange(WindScytheHits(unit, victims, hitFlags, damage, skill, landed));
        // バーニングスピリット (165311-3): after フレアネスハート, other allies get the same
        // STR/DEF/craft-damage/CP buffs for 5 turns.
        hits.AddRange(AfterSkillPartyResources(unit, skill, landed));
        // 魔女的传承 (160291-3): using an art/craft heals all living allies 5/10/15% max HP.
        hits.AddRange(MajuanLegacyHealHits(unit, skill));
        hits.AddRange(ApplyAfterUseParty(unit, skill, itemUse, landed));
        hits.AddRange(ApplyAttackCraftParty(unit, skill, victims, hitFlags, damage, landed));
        ApplyPartyPursuitGrant(unit, skill, victims, hitFlags, damage, landed);
        ApplyDamageStack(unit, skill, victims, hitFlags, damage, landed);
        ApplyArtCraftGuard(unit, skill, victims, hitFlags, damage);
        ApplyCraftFear(unit, skill, landed);
        // A beaten unit that carries a 自爆 row (death_trigger: 熔岩软体兽's 20001, the sweepers'
        // 5018/5022, the bomb frogs' 3616/4071) explodes: the blast belongs to the killing blow,
        // never to the AI's action pool. It rides this same polling because the client only marks a
        // unit dead in DeathPerformCmd after every attack frame has played -- the beaten unit can
        // still perform its last beat.
        hits.AddRange(DeathBombHits(unit, victims, hitFlags, landed));
        // 「使用「漆黑之牙」后，进入隐身状态…持续3回合」 (疾驱·改): the carrier's own buffs land
        // with the beat that used the named skill, in the same polling tail as the other statuses.
        landed.AddRange(AfterSkillPassive(unit, skill));
        // The turn closes before the 225 is serialized: CloseTurn appends the DoT's AttackInfo to
        // this same list. It must be here rather than after the 225 because a standalone DoT frame
        // starts with S2CAttack, and PlayerBattle.HandleAttack replaces the battle cmd on every
        // 203 -- a second one would drop this attack's whole payload (every victim's hp/cp update,
        // which is exactly what kept Ren at 90 CP in the opening).
        var closeFrames = CloseTurn(unit.Order, hits);

        List<SyncChannels.Reply> frames =
        [
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                Json: [JsonSerializer.Serialize(TileOf(unit))]),
            // The 515 watch push precedes the performance: UIWatch asks IsWatched when the panel
            // opens, so the journal entry has to be in the client's map before the polling plays.
            ..watchPushes,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                SintArgs: [4], Json: [JsonSerializer.Serialize(hits), "[]"]),
        ];
        // The pool moves behind the playback that shows it: the attack info only draws the icon for
        // this beat, and UIBattleStatusIconCtrl.UpdateStatus rebuilds from PlayerStatus, so a status
        // that never reached the pool is gone at the next refresh.
        frames.AddRange(broken);
        frames.AddRange(landed);
        frames.AddRange(closeFrames);
        frames.Add(EndTurn());
        frames.AddRange(EndOfBattleFrames());
        return frames;
    }

    /// <summary>
    /// The fight is won when the enemy side is empty, not when a beat leaves somebody dead. Reading
    /// the second as a win would end the fight on the player's own loss, since the sweep test cannot
    /// tell which side the victims were on. Any turn close can empty a side -- a DoT tick at the
    /// end of a wait or a move can kill -- so every path that closes a turn appends these frames
    /// after its EndTurn.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> EndOfBattleFrames()
    {
        if (Victory || Defeat) return [];
        List<SyncChannels.Reply> frames = [];
        if (!_units.Any(unit => unit.Enemy && unit.Alive))
        {
            Victory = true;
            frames.AddRange(_statuses.EndBattle());
            if (HasNextWave)
            {
                // A wave with another behind it: no payout and no result panel. The empty reward
                // string leaves RewardData null so GameWinState.ShowResult takes its HasNext branch
                // into Deinitialize (107), which is what asks the session for the next wave.
                frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
                    Json: ["true", "", "[]"]));
            }
            else
            {
                if (BeforeVictoryFrame is not null) frames.AddRange(BeforeVictoryFrame());
                frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
                    Json: ["true", VictoryReward(), "[]"]));
            }
        }
        else if (!_units.Any(unit => !unit.Enemy && unit.Alive))
        {
            // HandleServerEnd parses the first bucket as IsGameWin; false opens the defeat/continue
            // panel. There is no reward payload on a loss.
            Defeat = true;
            Finished = true;
            frames.AddRange(_statuses.EndBattle());
            frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
                Json: ["false", "", "[]"]));
        }
        return frames;
    }

    /// <summary>
    /// A lethal blow on a 战斗不能回避 carrier stops at the charge's share -- 1 HP for 和服·莉丝's
    /// 荣耀之盾·改 -- instead of 0, spends every charge at once and applies the one-time guard.
    /// Null means the unit carries no charge and the caller lets the hit kill. The caller owns the
    /// frames and must put <see cref="BattleStatuses.DeathWardSave.Statuses"/> in the attackee's
    /// status list so the guard's icon travels with the hit that granted it.
    /// </summary>
    private BattleStatuses.DeathWardSave? SurviveLethal(Unit victim, int dealt,
        List<SyncChannels.Reply> frames, bool magicAttack = false)
    {
        if (!victim.Alive || dealt <= 0 || dealt < victim.Hp) return null;
        return ApplyDeathWard(victim, frames, magicAttack);
    }

    /// <summary>The charge itself, for a kill the caller already staged (即死, master-quartz proc).</summary>
    private BattleStatuses.DeathWardSave? ApplyDeathWard(Unit victim,
        List<SyncChannels.Reply> frames, bool magicAttack = false)
    {
        var maxHp = MaxHpOf(victim);
        var save = _statuses.SpendDeathWard(victim.Order, maxHp);
        if (save is null)
        {
            // 鋼の聖女 (132871/132872/132873): while HP is at or above 90/80/70%, a lethal blow
            // stops at 1 HP repeatedly. Unlike 战斗不能回避 this is a threshold condition, not a
            // one-shot charge; when HP is below the threshold the normal death stands.
            var threshold = BattlePassiveEffects.DeathGuardBelowAmong(victim.Member.PassiveSkills);
            if (threshold > 0 && victim.Alive && maxHp > 0 &&
                (long)victim.Hp * 100 >= (long)maxHp * threshold)
            {
                victim.Hp = 1;
                return new BattleStatuses.DeathWardSave(1, 0, [], []);
            }
            return null;
        }
        victim.Hp = Math.Clamp(save.Hp, 1, maxHp);
        if (save.Cp > 0) victim.Cp = Math.Min(victim.MaxCp, victim.Cp + save.Cp);
        frames.AddRange(save.Replies);
        // 贵族派の目論み (163881-3): a death ward trigger drains the opposing side's CP.
        foreach (var (marker, cpLoss) in new[] { (11614, 10), (11615, 20), (11616, 30) })
        {
            if (!_statuses.HasStatus(victim.Order, marker)) continue;
            foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != victim.Enemy))
                enemy.Cp = Math.Max(0, enemy.Cp - cpLoss);
            break;
        }
        // 剣術の心得 III / 妹の務め III: a magic hit that triggers 战斗不能回避 cleanses the
        // target, grants AT DOWN immunity/1 turn and refreshes 2 charges / 3 turns.
        ApplyDeathGuardRider(victim, frames, magicAttack);
        // 魔术帷帐·改: 免死后解除全状态异常、伤害减免 N% 1回合；Lv3 另获1回合延迟免疫.
        if (victim.Member.PassiveSkills.Select(BattlePassiveEffects.DeathWardRiderOf)
                .FirstOrDefault(rider => rider is not null) is { } wardRider)
        {
            if (wardRider.Cleanse)
                frames.AddRange(_statuses.RemoveCases(victim.Order,
                    [.. BattleTiming.CleanseCasesOf("all")]));
            if (wardRider.Reduce > 0)
                frames.AddRange(_statuses.Apply(victim.Order,
                    BuildStatus(8080, [wardRider.Turns, 1, wardRider.Reduce]), victim.Order));
            if (wardRider.DelayImmunityTurns > 0)
                _statuses.AddTimedImmunity(victim.Order, [BattleStatuses.Case.GainDelay],
                    wardRider.DelayImmunityTurns);
        }
        return save;
    }

    private void ApplyDeathGuardRider(Unit victim, List<SyncChannels.Reply> frames, bool magicAttack)
    {
        var rule = BattlePassiveEffects.DeathGuardTriggerRules
            .FirstOrDefault(candidate => _statuses.HasStatus(victim.Order, candidate.Marker));
        if (rule is null || (rule.MagicOnly && !magicAttack)) return;
        if (rule.Cleanse)
        {
            frames.AddRange(_statuses.RemoveCases(victim.Order,
                [.. BattleTiming.CleanseCasesOf("all")]));
            if (BattlePassiveEffects.FeatherRule is { } feather)
                frames.AddRange(_statuses.RemoveGroup(victim.Order, feather.CleanseGroup));
        }
        if (rule.Guard > 0)
            frames.AddRange(_statuses.Apply(victim.Order,
                BuildStatus(rule.Guard, rule.GuardParams), victim.Order));
        if (rule.AtDown > 0)
            frames.AddRange(_statuses.Apply(victim.Order,
                BuildStatus(rule.AtDown, rule.AtDownParams), victim.Order));
        if (rule.RefreshMarker && rule.Marker > 0)
            frames.AddRange(_statuses.Apply(victim.Order,
                BuildStatus(rule.Marker, rule.MarkerParams), victim.Order));
    }

    /// <summary>
    /// The per-victim tail every landing hit shares: the skill's own status adds, the immediate
    /// death marker, the victim's on-hurt master-quartz pair and the regular quartz procs. The
    /// main cast and the 反击 both call it -- a counter used to skip the whole tail, so its own
    /// rows never applied their sleep/stun, a player's 之刃/之牙/妨害 never fired off a counter,
    /// and a counter kill never armed the victim-side crisis passives.
    /// </summary>
    private void ApplyVictimEffects(Unit source, Unit victimUnit, BattleTiming.Skill cast,
        int index, bool hit, bool guard, bool immune, bool reflect, bool hostile,
        IList<int> damage, bool[] cancels, int[] diffs, int[] diffsEp, int[] diffsCp,
        bool[] showMobInfo, List<BattleTiming.Status>[] landedStatuses,
        List<SyncChannels.Reply> landed, List<SyncChannels.Reply> watchPushes, bool warded = false)
    {
        var landedHere = landedStatuses[index];
        // A fully blocked blow lands nothing: the AT-bonus Guard zeroes the caster's own hit and a
        // 完全防御 shield nullifies the victim's, so the skill's adds must not enter the pool. They
        // used to, and the client draws every entry in an attackee's status list -- the live report's
        // 「即死特效出来了却没死」 was a guarded 死亡扑击 sending status 141 (Fx 5) for a hit whose
        // kill the guard legitimately blocked. The master quartz on-hit pair and the regular quartz
        // procs below already skip these hits; this makes the skill's own rows agree.
        if (!hit || reflect || guard || immune) return;
        ApplyProcBuffOnHit(source, victimUnit, cast, index, damage[index], hostile, landed, diffsCp);
        // 龙之武术: when a carrier takes enemy damage, the attacking enemy loses CP-15.
        if (hostile && hit && damage[index] > 0 &&
            _statuses.HasStatus(victimUnit.Order, 11312) && source.Alive)
        {
            var cpLoss = BattlePassiveEffects.DragonArtsEnemyCpLoss;
            if (cpLoss > 0) source.Cp = Math.Max(0, source.Cp - cpLoss);
        }
        // 菲 西风妖精: damaging an enemy applies bleed (blood icon 200010011, 3 turns) and queues
        // her own 1-turn 追击 state (applied after the turn countdown).
        if (hostile && hit && !guard && !immune && !reflect && damage[index] > 0 &&
            source.Alive && _fiePassive.TryGetValue(source.Order, out var fieRule))
        {
            if (victimUnit.Alive)
            {
                var bleed = BuildStatus(fieRule.BleedStatus, [fieRule.BleedDuration]);
                var resist = BattleTiming.StatusResistChanceFor(victimUnit.RoleId, bleed.Id, bleed.Case);
                var appliedBleed = _statuses.TryApply(victimUnit.Order, bleed,
                    source.Order, resist, Rng);
                landed.AddRange(appliedBleed.Replies);
                if (appliedBleed.Applied) landedHere.Add(bleed);
            }
            _fiePursuitPending.Add(source.Order);
        }
        foreach (var status in cast.Statuses)
        {
            // 异端制裁/极光之雨/治愈之舞/光明之环: status 538 is Resurrect for a dead ally, while a
            // living ally receives the same HP/EP/CP share as a heal (回复超战技). The revive
            // params carry [type, value] pairs, e.g. [2,70,2,0,1,0] = 70% HP; 极光之雨 at max CP
            // promotes the HP pair to 100% (完全回复).
            var resurrectParams = status.Case == BattleStatuses.Case.Resurrect
                ? ResurrectParamsFor(cast, source, status)
                : status.Params;
            if (status.Case == BattleStatuses.Case.Resurrect && victimUnit.Alive)
            {
                var maxHp = MaxHpOf(victimUnit);
                var maxEp = MaxEpOf(victimUnit);
                var heal = Math.Min(maxHp - victimUnit.Hp, ReviveValue(resurrectParams, 0, maxHp));
                if (heal > 0) { victimUnit.Hp += heal; diffs[index] += heal; }
                var ep = Math.Min(maxEp - victimUnit.Ep, ReviveValue(resurrectParams, 2, maxEp));
                if (ep > 0) { victimUnit.Ep += ep; diffsEp[index] += ep; }
                var cp = Math.Min(victimUnit.MaxCp - victimUnit.Cp,
                    ReviveValue(resurrectParams, 4, victimUnit.MaxCp));
                if (cp > 0) { victimUnit.Cp += cp; diffsCp[index] += cp; }
                continue;
            }
            // DamageByCasterAttr (1078) is an immediate fixed hit (爆雷符 [6,5000] = STR×50):
            // no status duration, no DEF/element mitigation, and Guard nullifies it. It is
            // deliberately not attached to the pool; the reference resolves it and moves on.
            if (status.Case == BattleStatuses.Case.DamageByCasterAttr)
            {
                if (hostile && victimUnit.Alive && !guard && !immune)
                {
                    var fixedDamage = FixedDamage(source, status.Params);
                    if (fixedDamage > 0)
                    {
                        damage[index] += fixedDamage;
                        var ward = SurviveLethal(victimUnit, fixedDamage, landed);
                        if (ward is null) victimUnit.Hp = Math.Max(0, victimUnit.Hp - fixedDamage);
                        else
                        {
                            landedHere.AddRange(ward.Statuses);
                            warded = true;
                        }
                    }
                }
                continue;
            }
            // A hostile status is rolled against the victim's own status_group. Ally/self
            // statuses (buffs, heals) are not resisted; the client's table only gates the
            // "resist status on view" rows, and R_DesignStatusGroupRow has no ally concept.
            // The skill's own add chance comes first: sleep's [3] means 30%, and the same
            // tenths scale is what the client's description prints. The target's group then
            // shaves its own percentage off that, so P = skill chance × (100 - resist).
            if (StatusChanceEnabled && hostile &&
                BattleStatuses.OccurrenceChance(status.Case, status.Params) is { } occurrence &&
                Rng.Next(100) >= occurrence)
                continue;
            var resist = hostile
                ? BattleTiming.StatusResistChanceFor(victimUnit.RoleId, status.Id, status.Case)
                : 0;
            // 星杯领域: 「可完全防御一次攻击（最大CP时两次）」 -- the shipped 506 row carries one
            // event-counter charge; a cast paid from a full CP bar grants one extra charge so the
            // same guard row can absorb two hits before it is removed.
            var appliedStatus = cast.MaxCpDoubleGuard && source.CastAtMaxCp &&
                                status.Case == BattleStatuses.Case.ImmuneAnyDamage &&
                                status.EventCounterCap > 0
                ? status with { EventCounterCap = status.EventCounterCap + 1 }
                : status;
            var applied = _statuses.TryApply(victimUnit.Order, appliedStatus, source.Order, resist, Rng);
            landed.AddRange(applied.Replies);
            if (applied.Applied) landedHere.Add(appliedStatus);
            // GainHp/LoseHp/... are paid on this hit, not at the owner's next turn end: the
            // client handler has no countdown and the reference resolves them here.
            if (applied.Applied && BattleStatuses.IsResourceCase(appliedStatus.Case))
                ApplyResourceCase(victimUnit, appliedStatus, index, diffs, diffsEp, diffsCp);
            // A revive only fires on a defender that was already dead: the client's
            // DamageArgs.IsResurrect checks IsDeath before it re-adds the unit to the team and
            // the timeline (AttackBehavior.cs:303-309).
            if (appliedStatus.Case == BattleStatuses.Case.Resurrect && applied.Applied &&
                !victimUnit.Alive)
            {
                diffs[index] = Revive(victimUnit, resurrectParams);
                // A revive-plus-heal craft (神圣骤雨 164431-3) also heals the ally it just
                // brought back; the main heal loop ran while the unit was still dead.
                var healsRevived = cast.Heals ??
                    (cast.Formula != 0 && !cast.Statuses.Any(s => s.Case == BattleStatuses.Case.GainHp));
                if (healsRevived && cast.Power > 0 && !hostile)
                {
                    var maxHp = MaxHpOf(victimUnit);
                    var heal = Math.Min(maxHp - victimUnit.Hp, HealOf(source, victimUnit, cast));
                    if (heal > 0) { victimUnit.Hp += heal; diffs[index] += heal; }
                }
            }
            // アナライズ/观察: the hit that lands StatusCase.Observe reveals the monster's
            // 属性/状態変化/ドロップ cards in the battle watch panel (UIWatch.UpdateData reads
            // PlayerMonsterBook.IsWatched(role id)) and records it in the 図鑑's watch list.
            if (status.Case == BattleStatuses.Case.Observe && applied.Applied && hostile)
            {
                showMobInfo[index] = true;
                if (WatchMonster?.Invoke(victimUnit.RoleId) is { } watchPush)
                    watchPushes.Add(watchPush);
            }
            if (!applied.Applied || !BattleStatuses.CancelsChant(status.Case)) continue;
            if (victimUnit.Chant is null) continue;
            // 解除驱动: the chant beat already spent its AT slot and cost, so clearing the stored
            // art is the whole server-side effect. The client removes the chant area when
            // AttackeeInfo.cancel_spell arrives (AttackBehavior.cs:310).
            victimUnit.Chant = null;
            victimUnit.ChantTargets = null;
            victimUnit.ChantX = null;
            victimUnit.ChantY = null;
            cancels[index] = true;
        }
        // 即死 (1056) is the ailment whose whole effect is the kill; the status row only carries
        // a hidden marker. Only a skill whose text printed a chance may kill (params[0] is that
        // percent, copied by the exporter); a row without one keeps the old icon-only behaviour
        // rather than becoming certain death. A guarded/immune blow never reaches this line (the
        // tail above returns before any status is added). A curated 战斗不能回避 charge is spent
        // here and answers with its share; a bare ImmuneDeath marker (1058, e.g. 玲's passive)
        // still blocks the kill without being spent, which is the old reading of the row.
        if (!warded && hostile && victimUnit.Alive &&
            landedHere.Any(status =>
                status.Case == BattleStatuses.Case.ImmediateDeath &&
                status.Params.Count > 0 && status.Params[0] > 0))
        {
            if (ApplyDeathWard(victimUnit, landed) is { } ward)
                landedHere.AddRange(ward.Statuses);
            else if (!_statuses.HasCase(victimUnit.Order, BattleStatuses.Case.ImmuneDeath))
                victimUnit.Hp = 0;
        }
        // 大治愈术/纯净弧光/中/大回复术: the removal family is not a case the add row can carry
        // (10102/10111/10112 are Basic markers), so the exporter flags it and the server sends
        // the Remove frames here, on the same allies the art reached.
        if (cast.CleanseCases is { Count: > 0 } cleanse && !hostile && victimUnit.Alive)
            landed.AddRange(_statuses.RemoveCases(victimUnit.Order, [.. cleanse]));
        // 识破弱点γ (163411-4): the debuff also strips enemy 战斗不能回避 / death-ward rows.
        if (cast.StripDeathWards && hostile && hit && victimUnit.Alive)
            landed.AddRange(_statuses.RemoveCases(victimUnit.Order, BattleStatuses.Case.ImmuneDeath));
        // 银臂的守护: while 白银的守护 is active, enemy damage cleanses ailments (100%).
        if (hostile && hit && damage[index] > 0 && victimUnit.Alive &&
            _bailian.TryGetValue(victimUnit.Order, out var bailianOnHurt) &&
            _bailianActive.Contains(victimUnit.Order) && bailianOnHurt.CleanseOnHurt)
            landed.AddRange(_statuses.RemoveCases(victimUnit.Order,
                [.. BattleTiming.CleanseCasesOf("ailments")]));
        // 剣術の心得 (164471-3): an attack craft that damages an enemy has a 20/35/50% chance to
        // stamp the 可憐な羽 package (duration 2) on it. Apply() honours 妹の務め's group-612
        // exclusion and debuff immunities through TryApply.
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive &&
            damage[index] > 0 && cast.Formula == 0 && ClientSkillType(cast.SubType) == 2 &&
            _featherOnHit.TryGetValue(source.Order, out var featherChance) &&
            BattlePassiveEffects.FeatherRule is { } featherRule &&
            (featherChance >= 100 || Rng.Next(100) < featherChance))
        {
            foreach (var grant in featherRule.Package)
            {
                var appliedFeather = _statuses.TryApply(victimUnit.Order,
                    BuildStatus(grant.Status, grant.Params), source.Order, 0, Rng);
                landed.AddRange(appliedFeather.Replies);
                if (appliedFeather.Applied)
                    landedHere.Add(BuildStatus(grant.Status, grant.Params));
            }
        }
        // 亚尔赛德的剑技: while 苍刃 (9477) is active, each enemy hit adds a 霸剑 stack.
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive && damage[index] > 0 &&
            _azureBlade.TryGetValue(victimUnit.Order, out var azureVictim) &&
            _statuses.HasStatus(victimUnit.Order, azureVictim.Marker))
            _baJianStacks[victimUnit.Order] = _baJianStacks.GetValueOrDefault(victimUnit.Order) + 1;
        // 催眠曲/枪术牵制: when a 幻梦/风牙 carrier takes damage, roll the package's removal chance.
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive && damage[index] > 0)
        {
            foreach (var dispelRule in BattlePassiveEffects.OnDamagedDispelRules)
            {
                if (!dispelRule.Members.Any(id => _statuses.HasStatus(victimUnit.Order, id))) continue;
                if (dispelRule.Chance < 100 && Rng.Next(100) >= dispelRule.Chance) continue;
                foreach (var member in dispelRule.Members)
                    landed.AddRange(_statuses.RemoveStatus(victimUnit.Order, member));
            }
        }
        // 音乐才子 (162521-3): craft/art damage has 20/35/50% chance to stamp 幻梦 (9957+9958) 2 turns.
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive &&
            damage[index] > 0 && cast.Formula == 0 &&
            _onHitDebuff.TryGetValue(source.Order, out var debuffRules))
        {
            var delayDelta = 0;
            foreach (var debuffRule in debuffRules)
            {
                if (!debuffRule.SkillTypes.Contains(ClientSkillType(cast.SubType))) continue;
                if (debuffRule.Chance is > 0 and < 100 && Rng.Next(100) >= debuffRule.Chance) continue;
                foreach (var grant in debuffRule.Statuses)
                {
                    var grantStatus = BuildStatus(grant.Id, grant.Params);
                    var appliedDebuff = _statuses.TryApply(victimUnit.Order,
                        grantStatus, source.Order, 0, Rng);
                    landed.AddRange(appliedDebuff.Replies);
                    if (!appliedDebuff.Applied) continue;
                    landedHere.Add(grantStatus);
                    var amount = grantStatus.Params.Count > 0 ? grantStatus.Params[0] : 0;
                    if (grantStatus.Case == BattleStatuses.Case.GainDelay) delayDelta += amount;
                    else if (grantStatus.Case == BattleStatuses.Case.LoseDelay) delayDelta -= amount;
                }
            }
            if (delayDelta != 0 && _timeline.Holds(victimUnit.Order))
                _timeline.ChangeDelay([victimUnit.Order], delayDelta, source.Order);
        }
        // Master quartz's on-hit pair, after the skill's own statuses: the heavy-wound
        // DEF-down and the crisis-armed instant death (an ailment, so it is resisted).
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive)
        {
            var onHit = MasterQuartzOnHit(source, victimUnit);
            landed.AddRange(onHit.Replies);
            landedHere.AddRange(onHit.Statuses);
            if (onHit.Killed && !warded)
            {
                if (ApplyDeathWard(victimUnit, landed) is { } ward)
                    landedHere.AddRange(ward.Statuses);
                else if (!_statuses.HasCase(victimUnit.Order, BattleStatuses.Case.ImmuneDeath))
                    victimUnit.Hp = 0;
            }
        }
        // The regular quartz 之刃/之牙/妨害 rows proc on normal attacks and crafts (S-crafts
        // fold into Craft), not on arts. The client's mobile item text omits the trigger; the
        // same-family Trails rows print 普通攻击·战技, and the art quartz are the separate
        // 驱动/省EP/铃 families.
        if (hostile && hit && !guard && !immune && !reflect && victimUnit.Alive &&
            ClientSkillType(cast.SubType) is 1 or 2)
            RegularQuartzOnHit(source, victimUnit, index, cancels, landed, landedStatuses);
    }

    /// <summary>
    /// 傀儡的守护 161271-4: damaging an enemy with an attack craft or taking enemy damage rolls the
    /// listed chance to grant the carrier a 1-turn self buff each (statuses 9224-9226 + STR/DEF
    /// 514/516 + the 9227/9228 on-damage / on-hurt markers). While a marker is live, each qualifying
    /// hit banks CP (5 per damaged enemy, and 5 when hit); the loop runs per victim so hitting
    /// several enemies repeats both the roll and the CP gain.
    /// </summary>
    private void ApplyProcBuffOnHit(Unit source, Unit victimUnit, BattleTiming.Skill cast, int index,
        int dealt, bool hostile, List<SyncChannels.Reply> landed, int[] diffsCp)
    {
        if (!hostile || dealt <= 0) return;
        if (source.Alive && _procBuff.TryGetValue(source.Order, out var sourceRule))
        {
            var hadBuff = sourceRule.DamageCpStatus > 0 &&
                _statuses.HasStatus(source.Order, sourceRule.DamageCpStatus);
            var triggerDamage = sourceRule.OnDamage ||
                (sourceRule.OnAttackCraftDamage && cast.Formula == 0 &&
                 ClientSkillType(cast.SubType) == 2);
            if (triggerDamage && (sourceRule.Chance >= 100 || Rng.Next(100) < sourceRule.Chance))
                // The owner's own turn closes right after the attack and ticks every 1-turn status
                // once; defer the grant to CloseTurn (after TickOwner) so it lives for the next turn.
                _procBuffPending.Add(source.Order);
            if (sourceRule.DamageCp > 0 && hadBuff)
                source.Cp = Math.Min(source.MaxCp, source.Cp + sourceRule.DamageCp);
        }
        if (victimUnit.Alive && _procBuff.TryGetValue(victimUnit.Order, out var victimRule))
        {
            var hadBuff = victimRule.HurtCpStatus > 0 &&
                _statuses.HasStatus(victimUnit.Order, victimRule.HurtCpStatus);
            if (victimRule.OnHurt &&
                (victimRule.Chance >= 100 || Rng.Next(100) < victimRule.Chance))
                GrantProcBuff(victimUnit, victimRule, landed);
            if (victimRule.HurtCp > 0 && hadBuff)
            {
                var before = victimUnit.Cp;
                victimUnit.Cp = Math.Min(victimUnit.MaxCp, victimUnit.Cp + victimRule.HurtCp);
                diffsCp[index] += victimUnit.Cp - before;
            }
        }
        if (victimUnit.Alive && _hurtSelf.TryGetValue(victimUnit.Order, out var hurtSelf) &&
            (hurtSelf.Chance >= 100 || Rng.Next(100) < hurtSelf.Chance))
        {
            if (hurtSelf.At > 0 && _timeline.Holds(victimUnit.Order))
                _timeline.ChangeDelay([victimUnit.Order], -hurtSelf.At, source.Order);
            if (hurtSelf.Cp > 0)
            {
                var beforeCp = victimUnit.Cp;
                victimUnit.Cp = Math.Min(victimUnit.MaxCp, victimUnit.Cp + hurtSelf.Cp);
                diffsCp[index] += victimUnit.Cp - beforeCp;
            }
        }
    }

    private void GrantProcBuff(Unit owner, BattlePassiveEffects.ProcBuff rule,
        List<SyncChannels.Reply> landed)
    {
        foreach (var grant in rule.Statuses)
            landed.AddRange(_statuses.Apply(owner.Order, BuildStatus(grant.Id, grant.Params),
                owner.Order));
    }

    /// <summary>
    /// 黄金罗刹 164671-3: using a craft refreshes 罗刹 2 turns and, if it was active, rolls
    /// 30/40/50% to gain 黄金罗刹 1 turn (statuses 11642-11644).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ApplyRakshasaUse(Unit unit, BattleTiming.Skill skill)
    {
        var frames = new List<SyncChannels.Reply>();
        if (!unit.Alive || !_rakshasa.TryGetValue(unit.Order, out var rule)) return frames;
        if (ClientSkillType(skill.SubType) != 2) return frames;
        var active = _statuses.HasStatus(unit.Order, 11634);
        foreach (var grant in rule.RakshasaStatuses)
            frames.AddRange(_statuses.Apply(unit.Order,
                BuildStatus(grant.Id, grant.Params), unit.Order));
        if (active && (rule.ProcChance >= 100 || Rng.Next(100) < rule.ProcChance))
            // A 1-turn form gained on the owner's own action is applied after its turn countdown.
            _goldenRakshasaPending.Add(unit.Order);
        return frames;
    }

    /// <summary>罗刹: an attack craft that damages an enemy strips its death ward and shields.</summary>
    private void StripRakshasaProtections(Unit unit, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage, List<SyncChannels.Reply> landed)
    {
        if (!_statuses.HasStatus(unit.Order, 11634)) return;
        for (var i = 0; i < victims.Count; i++)
        {
            if (!hitFlags[i] || damage[i] <= 0 || !IsHostile(unit, victims[i])) continue;
            landed.AddRange(_statuses.RemoveCases(victims[i].Order,
                BattleStatuses.Case.ImmuneDeath,
                BattleStatuses.Case.ImmuneAnyDamage,
                BattleStatuses.Case.ReflectAnyDamage,
                BattleStatuses.Case.ImmunePhysicalDamage,
                BattleStatuses.Case.ReflectPhysicalDamage,
                BattleStatuses.Case.ImmuneMagicalDamage,
                BattleStatuses.Case.ReflectMagicalDamage));
        }
    }

    /// <summary>
    /// 菲 追击 (160491-3): while the 1-turn pursuit state (200010010) is active, an attack that
    /// reaches an enemy triggers one extra wind hit at 60/70/80% common-attack damage; CP is gained
    /// normally and the enemy loses 10 CP. The pursuit state is consumed by the trigger.
    /// </summary>
    private IReadOnlyList<object> FiePursuitHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, BattleTiming.Skill skill, List<SyncChannels.Reply> landed)
    {
        if (!caster.Alive || skill.Formula != 0 ||
            !_fiePassive.TryGetValue(caster.Order, out var rule) ||
            !_statuses.HasStatus(caster.Order, rule.PursuitStatus))
            return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hitFlags[i] && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        landed.AddRange(_statuses.RemoveStatus(caster.Order, rule.PursuitStatus));
        var strike = BattleTiming.SkillOf(caster.Stats.CommonAtk) ?? skill;
        var windStrike = strike with { Element = rule.WindElement };
        var magic = windStrike.AtkType == 1;
        var frames = new List<object>();
        var resources = new List<object>();
        foreach (var index in targets)
        {
            var victim = victims[index];
            var wasAlive = victim.Alive;
            var shield = ShieldAgainst(caster, victim, windStrike, magic, false, false);
            landed.AddRange(shield.Breaks);
            var dealt = 0;
            BattleStatuses.DeathWardSave? ward = null;
            if (!shield.Immune && !shield.Reflect)
            {
                dealt = DamageOf(caster, victim, windStrike) * rule.PursuitPower / 100;
                if (dealt > 0)
                {
                    var before = victim.Hp;
                    ward = SurviveLethal(victim, dealt, landed);
                    if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                    if (victim.Enemy) DamageDealt += before - victim.Hp;
                    victim.Cp = Math.Max(0, victim.Cp - rule.EnemyCpLoss);
                    caster.Gains(CpPerHit);
                    landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                    if (ward is not null)
                    {
                        RefreshRoyalOrderWardsOnTrigger(victim, landed);
                        RefreshValkyrieOnWardTrigger(victim, landed);
                    }
                    if (ward is not null || !victim.Alive)
                        StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
                }
            }
            MasterQuartzKillRewards(caster, [victim], [wasAlive], windStrike, resources);
            var cancels = new bool[1];
            var diffs = new int[1];
            var diffsEp = new int[1];
            var diffsCp = new int[1];
            var showMobInfo = new bool[1];
            var landedStatuses = new List<BattleTiming.Status>[1];
            landedStatuses[0] = [];
            if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
            if (shield.Fx is { } flash) landedStatuses[0].Add(flash);
            frames.Add(Hit(caster, [victim], [dealt], windStrike, false, [false], [true],
                cancels, diffs, diffsEp, diffsCp, [null], showMobInfo, [shield.Immune],
                [shield.Reflect], ResourceUpdate(caster), false, false, landedStatuses,
                mainSkill: false, score: dealt));
            if (shield.Reflect)
                frames.AddRange(ReflectHits(caster, [victim], windStrike, [true],
                    [shield.Reflected], dealt, landed));
        }
        ApplyThresholdFormPassives(landed);
        frames.AddRange(MasterQuartzHpTriggers(landed));
        frames.AddRange(resources);
        return frames;
    }

    /// <summary>
    /// 神速的追击 / 神速的追击·改: 普攻或战技伤害后我方全体获得 1 回合追击状态，该状态携带
    /// [duration, power, chance, element, enemy_cp_loss]；自身状态延后到 CloseTurn 结算后落地。
    /// </summary>
    private void ApplyPartyPursuitGrant(Unit unit, BattleTiming.Skill skill,
        IReadOnlyList<Unit> victims, IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage,
        List<SyncChannels.Reply> landed)
    {
        if (!unit.Alive || skill.Formula != 0 ||
            !_partyPursuit.TryGetValue(unit.Order, out var rule)) return;
        if (!rule.SkillTypes.Contains(ClientSkillType(skill.SubType))) return;
        var landedHit = false;
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i]))
            {
                landedHit = true;
                break;
            }
        if (!landedHit) return;
        int[] parameters = [rule.Duration, rule.Power, rule.Chance, rule.Element, rule.EnemyCpLoss];
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
        {
            if (ally.Order == unit.Order)
            {
                _partyPursuitPending.Add(unit.Order);
                continue;
            }
            landed.AddRange(_statuses.Apply(ally.Order, BuildStatus(rule.Status, parameters), unit.Order));
        }
    }

    /// <summary>
    /// 追击/追击·改 state hit: any ally carrying the extended pursuit marker (status 200010010 with
    /// params[1] = power) rolls the state's chance on a damaging attack and adds a wind hit at that
    /// power; CP is gained normally and the enemy loses the state's CP.
    /// </summary>
    private IReadOnlyList<object> PartyPursuitHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, BattleTiming.Skill skill, List<SyncChannels.Reply> landed)
    {
        if (!caster.Alive || skill.Formula != 0) return [];
        var entry = _statuses.Of(caster.Order).FirstOrDefault(candidate =>
            candidate.Id == 200010010 && candidate.CaseParams.Count >= 5 && candidate.CaseParams[1] > 0);
        if (entry is null) return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hitFlags[i] && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        var power = entry.CaseParams[1];
        var chance = entry.CaseParams[2];
        var element = entry.CaseParams[3];
        var enemyCpLoss = entry.CaseParams[4];
        if (chance < 100 && Rng.Next(100) >= chance) return [];
        var strike = BattleTiming.SkillOf(caster.Stats.CommonAtk) ?? skill;
        var windStrike = strike with { Element = element };
        var magic = windStrike.AtkType == 1;
        var frames = new List<object>();
        var resources = new List<object>();
        foreach (var index in targets)
        {
            var victim = victims[index];
            var wasAlive = victim.Alive;
            var shield = ShieldAgainst(caster, victim, windStrike, magic, false, false);
            landed.AddRange(shield.Breaks);
            var dealt = 0;
            BattleStatuses.DeathWardSave? ward = null;
            if (!shield.Immune && !shield.Reflect)
            {
                dealt = DamageOf(caster, victim, windStrike) * power / 100;
                if (dealt > 0)
                {
                    var before = victim.Hp;
                    ward = SurviveLethal(victim, dealt, landed);
                    if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                    if (victim.Enemy) DamageDealt += before - victim.Hp;
                    victim.Cp = Math.Max(0, victim.Cp - enemyCpLoss);
                    caster.Gains(CpPerHit);
                    landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                    if (ward is not null)
                    {
                        RefreshRoyalOrderWardsOnTrigger(victim, landed);
                        RefreshValkyrieOnWardTrigger(victim, landed);
                    }
                    if (ward is not null || !victim.Alive)
                        StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
                }
            }
            MasterQuartzKillRewards(caster, [victim], [wasAlive], windStrike, resources);
            ApplyPassiveKillRewards(caster, [victim], [wasAlive], windStrike, resources);
            var cancels = new bool[1];
            var diffs = new int[1];
            var diffsEp = new int[1];
            var diffsCp = new int[1];
            var showMobInfo = new bool[1];
            var landedStatuses = new List<BattleTiming.Status>[1];
            landedStatuses[0] = [];
            if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
            if (shield.Fx is { } flash) landedStatuses[0].Add(flash);
            frames.Add(Hit(caster, [victim], [dealt], windStrike, false, [false], [true],
                cancels, diffs, diffsEp, diffsCp, [null], showMobInfo, [shield.Immune],
                [shield.Reflect], ResourceUpdate(caster), false, false, landedStatuses,
                mainSkill: false, score: dealt));
            if (shield.Reflect)
                frames.AddRange(ReflectHits(caster, [victim], windStrike, [true],
                    [shield.Reflected], dealt, landed));
        }
        ApplyThresholdFormPassives(landed);
        frames.AddRange(MasterQuartzHpTriggers(landed));
        frames.AddRange(resources);
        return frames;
    }

    /// <summary>
    /// 剑闪 (164641-3): while status 11623 is live, an attack craft that damages enemies triggers
    /// 4 fixed STR×5000% combo hits on the first victim and 1 pursuit hit on up to 3 other victims,
    /// each ignoring damage reduction and draining enemy CP-30.
    /// </summary>
    private IReadOnlyList<object> BladeFlashHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<int> damage, IReadOnlyList<bool> hitFlags, BattleTiming.Skill skill,
        List<SyncChannels.Reply> landed)
    {
        if (!caster.Alive || skill.AtkType == 1 || skill.Formula != 0 ||
            ClientSkillType(skill.SubType) != 2 || !_statuses.HasStatus(caster.Order, 11623))
            return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hitFlags[i] && damage[i] > 0 && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        var oppress = BattlePassiveEffects.OppressRule;
        var reduceCombo = oppress is not null && _statuses.HasStatus(caster.Order, oppress.Marker);
        var firstHits = (oppress is not null && reduceCombo ? 3 : 4);
        var frames = new List<object>();
        var strike = BattleTiming.SkillOf(caster.Stats.CommonAtk) ?? skill;
        for (var t = 0; t < targets.Count && t < 4; t++)
        {
            var index = targets[t];
            var victim = victims[index];
            var hits = t == 0 ? Math.Max(1, firstHits) : 1;
            for (var n = 0; n < hits && victim.Alive; n++)
            {
                var wasAlive = victim.Alive;
                var shield = ShieldAgainst(caster, victim, skill, magic: false);
                landed.AddRange(shield.Breaks);
                var dealt = 0;
                BattleStatuses.DeathWardSave? ward = null;
                if (!shield.Immune && !shield.Reflect)
                {
                    dealt = FixedDamage(caster, [6, 5000]);
                    if (dealt > 0)
                    {
                        var before = victim.Hp;
                        ward = SurviveLethal(victim, dealt, landed, false);
                        if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                        if (victim.Enemy) DamageDealt += before - victim.Hp;
                        victim.Cp = Math.Max(0, victim.Cp - 30);
                        caster.Gains(CpPerHit);
                        landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                        if (ward is not null)
                        {
                            RefreshRoyalOrderWardsOnTrigger(victim, landed);
                            RefreshValkyrieOnWardTrigger(victim, landed);
                        }
                    }
                }
                var landedStatuses = new List<BattleTiming.Status>[1];
                landedStatuses[0] = [];
                if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
                if (shield.Fx is { } flash) landedStatuses[0].Add(flash);
                frames.Add(Hit(caster, [victim], [dealt], strike, false, [false], [true],
                    new bool[1], new int[1], new int[1], new int[1], [null], new bool[1],
                    [shield.Immune], [shield.Reflect], ResourceUpdate(caster), false, false,
                    landedStatuses, mainSkill: false, score: dealt));
                if (shield.Reflect)
                    frames.AddRange(ReflectHits(caster, [victim], strike, [true],
                        [shield.Reflected], dealt, landed));
                if (ward is null && !victim.Alive)
                    StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
            }
        }
        return frames;
    }

    /// <summary>战场女武神 164681-3: CP at/above the tier threshold grants the multi-charge ward.</summary>
    private void SyncValkyrieState(Unit unit, List<SyncChannels.Reply> frames)
    {
        if (!unit.Alive || !_valkyrie.TryGetValue(unit.Order, out var rule)) return;
        if (unit.Cp < rule.Threshold) return;
        frames.AddRange(_statuses.Apply(unit.Order,
            BuildStatus(rule.WardStatus, [rule.Charges]), unit.Order));
    }

    /// <summary>Arrow: enemy attack triggering Aurelia's ward refreshes its 4/5/6 charges.</summary>
    private void RefreshValkyrieOnWardTrigger(Unit victim, List<SyncChannels.Reply> frames)
    {
        if (!victim.Alive || !_valkyrie.TryGetValue(victim.Order, out var rule) ||
            !_statuses.HasStatus(victim.Order, rule.TriggerMarker)) return;
        frames.AddRange(_statuses.Apply(victim.Order,
            BuildStatus(rule.WardStatus, [rule.Charges]), victim.Order));
    }

    /// <summary>威圧 (JP 164701-2 / 164681-3): at a carrier's action end, all units of its side
    /// lose CP gain for 2 turns; 战场女武神 also applies 威圧 to all enemies for 1/2 turns.</summary>
    private void ApplyOppressAtActionEnd(Unit unit, List<SyncChannels.Reply> frames)
    {
        if (BattlePassiveEffects.OppressRule is { } oppress &&
            _statuses.HasStatus(unit.Order, oppress.Marker))
        {
            foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
            {
                _cpBanTurns[ally.Order] = oppress.CpForbidTurns;
                ally.CpGainBlocked = true;
            }
        }
        if (_valkyrie.TryGetValue(unit.Order, out var rule) && unit.Alive)
        {
            foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != unit.Enemy))
                foreach (var grant in rule.OppressStatuses)
                {
                    var parameters = grant.Params.ToList();
                    if (parameters.Count == 0) parameters.Add(rule.OppressDuration);
                    else parameters[0] = rule.OppressDuration;
                    frames.AddRange(_statuses.Apply(enemy.Order,
                        BuildStatus(grant.Id, parameters), unit.Order));
                }
        }
    }

    /// <summary>
    /// 学姊的风格 163671-3: using a craft or item rolls 30/40/50% to grant 龙之武术 3 turns to the
    /// party; if it is already active the carrier also has a 50% chance to refresh it for 2 turns.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ApplyDragonArtsUse(Unit unit, BattleTiming.Skill skill,
        bool itemUse)
    {
        var frames = new List<SyncChannels.Reply>();
        if (!unit.Alive || !_dragonArts.TryGetValue(unit.Order, out var rule)) return frames;
        if (!itemUse && ClientSkillType(skill.SubType) != 2) return frames;
        var active = _statuses.HasStatus(unit.Order, 11312);
        var duration = 0;
        if (rule.Chance >= 100 || Rng.Next(100) < rule.Chance)
            duration = rule.Duration;
        else if (active && (rule.ActiveRefreshChance >= 100 || Rng.Next(100) < rule.ActiveRefreshChance))
            duration = rule.ActiveDuration;
        if (duration <= 0) return frames;
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
            foreach (var grant in rule.Statuses)
            {
                var parameters = grant.Params.ToList();
                if (parameters.Count == 0) parameters.Add(duration);
                else parameters[0] = duration;
                frames.AddRange(_statuses.Apply(ally.Order,
                    BuildStatus(grant.Id, parameters), unit.Order));
            }
        return frames;
    }

    /// <summary>
    /// 統制 (Rufus 163871-3 / 163881-3): enemy craft triggering a ward on a 统制 carrier cleanses
    /// all party status ailments/debuffs and grants AT DOWN immunity 1 turn + 2-charge ward 6 turns.
    /// </summary>
    private void RefreshGovernanceOnWardTrigger(Unit victim, List<SyncChannels.Reply> frames)
    {
        if (!victim.Alive || !_statuses.HasStatus(victim.Order, 11595)) return;
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == victim.Enemy))
        {
            frames.AddRange(_statuses.RemoveCases(ally.Order,
                [.. BattleTiming.CleanseCasesOf("all")]));
            frames.AddRange(_statuses.Apply(ally.Order, BuildStatus(11408, [1]), victim.Order));
            frames.AddRange(_statuses.Apply(ally.Order, BuildStatus(11603, [6]), victim.Order));
        }
    }

    /// <summary>
    /// 龙之连击 clause 3 (163681-3): when an enemy attack triggers Angelica's death ward or kills
    /// her, every death-ward row (case 1058) on the opposing side is cleared.
    /// </summary>
    private void StripEnemyDeathWardsOnAngelicaEvent(Unit victim, List<SyncChannels.Reply> frames)
    {
        if (!victim.Member.PassiveSkills.Any(id => id is 163681 or 163682 or 163683)) return;
        foreach (var enemy in _units.Where(other => other.Enemy != victim.Enemy))
            frames.AddRange(_statuses.RemoveCases(enemy.Order, BattleStatuses.Case.ImmuneDeath));
    }

    /// <summary>
    /// 帝国皇女 / 皇族守护 (163471-3 / 163481-3): using a craft, art or item heals the party 20%
    /// (帝国皇女) and grants 天声 (crit damage +50 / crit +25 / hit +25) for 3 / 2 turns. Rules are
    /// applied shortest-duration first so the longer 3-turn package wins when both passives ride.
    /// </summary>
    private IReadOnlyList<object> ApplyAfterUseParty(Unit unit, BattleTiming.Skill skill,
        bool itemUse, List<SyncChannels.Reply> landed)
    {
        var resources = new List<object>();
        if (!unit.Alive || !_afterUseParty.TryGetValue(unit.Order, out var rules)) return resources;
        var actual = ClientSkillType(skill.SubType);
        foreach (var rule in rules.OrderBy(candidate => candidate.Duration))
        {
            if (rule.TriggerSkills is { Count: > 0 })
            {
                if (itemUse || !rule.TriggerSkills.Contains(skill.Id)) continue;
            }
            else if (!itemUse && !rule.SkillTypes.Contains(actual))
            {
                continue;
            }
            if (rule.Chance is > 0 and < 100 && Rng.Next(100) >= rule.Chance) continue;
            foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
            {
                foreach (var grant in rule.Grants)
                    landed.AddRange(_statuses.Apply(ally.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
                if (rule.HealPercent > 0)
                {
                    var maxHp = MaxHpOf(ally);
                    var heal = Math.Min(maxHp - ally.Hp, maxHp * rule.HealPercent / 100);
                    if (heal > 0)
                    {
                        ally.Hp += heal;
                        resources.Add(ResourceInfo(ally, AtBonusSkill, heal, 0, 0));
                    }
                }
                if (rule.Cp > 0)
                {
                    var before = ally.Cp;
                    ally.Cp = Math.Min(ally.MaxCp, ally.Cp + rule.Cp);
                    if (ally.Cp != before)
                        resources.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - before));
                }
            }
        }
        return resources;
    }

    /// <summary>
    /// 攻击战技击伤敌人时对我方全员生效的被动 (红骑士的奋起/美丽的公主/热血向上/少女的斗志EX):
    /// once per action, after at least one hostile target took damage, roll Chance and apply the
    /// rule's AT advance / heal / CP / status grants to the matching living allies. A 1-turn status
    /// the attacker grants itself is deferred to CloseTurn after its countdown, like ProcBuff.
    /// </summary>
    private IReadOnlyList<object> ApplyAttackCraftParty(Unit unit, BattleTiming.Skill skill,
        IReadOnlyList<Unit> victims, IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage,
        List<SyncChannels.Reply> landed)
    {
        var resources = new List<object>();
        if (!unit.Alive || skill.Formula != 0 ||
            !_attackCraftParty.TryGetValue(unit.Order, out var rule)) return resources;
        var wantedTypes = rule.SkillTypes is { Count: > 0 } ? rule.SkillTypes : [2];
        if (!wantedTypes.Contains(ClientSkillType(skill.SubType))) return resources;
        var landedHit = false;
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i])) { landedHit = true; break; }
        if (!landedHit) return resources;
        if (rule.Chance is > 0 and < 100 && Rng.Next(100) >= rule.Chance) return resources;
        var targets = _units.Where(other => other.Alive && other.Enemy == unit.Enemy &&
            (!rule.ExcludeSelf || other.Order != unit.Order)).ToList();
        if (rule.DelayAllies > 0)
        {
            var orders = targets.Where(target => _timeline.Holds(target.Order))
                .Select(target => target.Order).ToList();
            if (orders.Count > 0) _timeline.ChangeDelay(orders, -rule.DelayAllies, unit.Order);
        }
        if (rule.HealPercent > 0)
        {
            foreach (var ally in targets)
            {
                var maxHp = MaxHpOf(ally);
                var heal = Math.Min(maxHp - ally.Hp, maxHp * rule.HealPercent / 100);
                if (heal <= 0) continue;
                ally.Hp += heal;
                resources.Add(ResourceInfo(ally, AtBonusSkill, heal, 0, 0));
            }
        }
        if (rule.Cp > 0)
        {
            foreach (var ally in targets)
            {
                var before = ally.Cp;
                ally.Cp = Math.Min(ally.MaxCp, ally.Cp + rule.Cp);
                if (ally.Cp != before)
                    resources.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - before));
            }
        }
        foreach (var ally in targets)
        {
            if (ally.Order == unit.Order)
            {
                if (rule.Statuses.Count > 0) _attackCraftPartyPending.Add(unit.Order);
                continue;
            }
            foreach (var grant in rule.Statuses)
                landed.AddRange(_statuses.Apply(ally.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
        }
        return resources;
    }

    /// <summary>
    /// 冰之加护 / 冰之少女: using a craft or item re-applies the ice package (duration from the
    /// owning passive) to every living ally. Status 9765 carries the 寒霜 exclusion group.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ApplyIceProtection(Unit owner,
        BattlePassiveEffects.IceProtectionRule rule)
    {
        var frames = new List<SyncChannels.Reply>();
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == owner.Enemy))
            foreach (var grant in rule.Statuses)
            {
                var parameters = grant.Params.ToList();
                if (parameters.Count == 0) parameters.Add(rule.Duration);
                else parameters[0] = rule.Duration;
                frames.AddRange(_statuses.Apply(ally.Order,
                    BuildStatus(grant.Id, parameters), owner.Order));
            }
        return frames;
    }

    /// <summary>王国军的精英: apply / refresh the command's 3-charge death ward to every living ally.</summary>
    private void ApplyRoyalOrderWard(Unit owner, BattlePassiveEffects.RoyalOrder rule,
        List<SyncChannels.Reply> frames)
    {
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == owner.Enemy))
            frames.AddRange(_statuses.Apply(ally.Order,
                BuildStatus(rule.Ward, [rule.Turns]), owner.Order));
    }

    /// <summary>Clause 3: an enemy normal attack / craft / pursuit triggered a death ward on an ally.</summary>
    private void RefreshRoyalOrderWardsOnTrigger(Unit victim, List<SyncChannels.Reply> frames)
    {
        if (!victim.Alive) return;
        foreach (var owner in _units.Where(unit => unit.Alive && unit.Enemy == victim.Enemy &&
                     _royalOrder.ContainsKey(unit.Order)))
        {
            ApplyRoyalOrderWard(owner, _royalOrder[owner.Order], frames);
            break;
        }
    }

    /// <summary>无想棍 clause 8: at the owner's action end apply 战略分析 to every living enemy.</summary>
    private void ApplyStrategyAnalysisToEnemies(Unit owner, int turns, List<SyncChannels.Reply> frames)
    {
        if (BattlePassiveEffects.StrategyAnalysisRule is not { } analysis) return;
        foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != owner.Enemy))
            foreach (var grant in analysis.Package)
            {
                var parameters = grant.Params.ToList();
                if (parameters.Count == 0) parameters.Add(turns);
                else parameters[0] = turns;
                frames.AddRange(_statuses.Apply(enemy.Order,
                    BuildStatus(grant.Id, parameters), owner.Order));
            }
    }

    /// <summary>
    /// 银臂的守护 163311-3: 白银的守护 is active while CP is at/above the tier threshold.
    /// Crossing up applies the 3 persistent statuses and cleanses ailments; falling below removes
    /// them. The caller owns the frame list so start/turn hooks append into the right beat.
    /// </summary>
    private void SyncBailianState(Unit unit, List<SyncChannels.Reply> frames)
    {
        if (!_bailian.TryGetValue(unit.Order, out var rule) || !unit.Alive) return;
        if (unit.Cp >= rule.Threshold)
        {
            if (_bailianActive.Add(unit.Order))
            {
                foreach (var grant in rule.Statuses)
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
                frames.AddRange(_statuses.RemoveCases(unit.Order,
                    [.. BattleTiming.CleanseCasesOf("ailments")]));
            }
        }
        else if (_bailianActive.Remove(unit.Order))
        {
            foreach (var grant in rule.Statuses)
                frames.AddRange(_statuses.RemoveStatus(unit.Order, grant.Id));
        }
    }

    /// <summary>击伤敌人时 CP+10 / AT+5, once per action while 白银的守护 is active.</summary>
    private void ApplyBailianDamageTrigger(Unit unit, IReadOnlyList<Unit> victims,
        IReadOnlyList<int> damage, IReadOnlyList<bool> hitFlags)
    {
        if (!unit.Alive || !_bailian.TryGetValue(unit.Order, out var rule) ||
            !_bailianActive.Contains(unit.Order)) return;
        var landed = false;
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i])) { landed = true; break; }
        if (!landed) return;
        if (rule.DamageCp > 0) unit.Cp = Math.Min(unit.MaxCp, unit.Cp + rule.DamageCp);
        if (rule.DamageAt > 0 &&
            !(BattlePassiveEffects.OppressRule is { } oppressRule &&
              _statuses.HasStatus(unit.Order, oppressRule.Marker)))
            _timeline.ChangeDelay([unit.Order], -rule.DamageAt, unit.Order);
    }

    /// <summary>
    /// 无慈悲之刃 161871-3: once HP drops to the tier's threshold, apply the 丽刃 package
    /// (SPD+25 / ATS+50 / damage reduction 25 / attack-craft damage +50 / each-turn CP+10) until
    /// the battle ends. Called after every HP-writing beat beside the master-quartz crisis check.
    /// </summary>
    private void ApplyThresholdFormPassives(List<SyncChannels.Reply> frames)
    {
        if (_thresholdForm.Count == 0) return;
        foreach (var unit in _units.Where(candidate => candidate.Alive))
        {
            if (!_thresholdForm.TryGetValue(unit.Order, out var form) || form.HpBelow <= 0 ||
                _thresholdFormActive.Contains(unit.Order)) continue;
            if ((long)unit.Hp * 100 > (long)MaxHpOf(unit) * form.HpBelow) continue;
            _thresholdFormActive.Add(unit.Order);
            foreach (var grant in form.Statuses)
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
        }
    }

    /// <summary>
    /// 再生 I (133081): 「受到伤害时，HP回复30/60/90」 -- every surviving party member carrying the
    /// passive's marker heals after a hostile hit that dealt damage. The heal rides a second
    /// BattleAttackInfo in the same polling (the absorb-recovery shape), so the main hit still
    /// shows its own damage number and the bar rises afterwards.
    /// </summary>
    private List<object> OnHurtHealHits(IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> wasAlive, IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage)
    {
        var resources = new List<object>();
        if (_onHurtHeal.Count == 0 && _onHurtHealPercent.Count == 0) return resources;
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!wasAlive[i] || !hitFlags[i] || damage[i] <= 0 || !victim.Alive) continue;
            var flat = _onHurtHeal.TryGetValue(victim.Order, out var amount) ? amount : 0;
            var percent = _onHurtHealPercent.GetValueOrDefault(victim.Order);
            if (flat <= 0 && percent <= 0) continue;
            var maxHp = MaxHpOf(victim);
            var heal = Math.Min(maxHp - victim.Hp,
                flat + (percent > 0 ? maxHp * percent / 100 : 0));
            if (heal <= 0) continue;
            victim.Hp += heal;
            resources.Add(ResourceInfo(victim, AbsorbRecoverySkill, heal, 0, 0));
        }
        return resources;
    }

    /// <summary>
    /// 碧的斗志 (228211/228212/228213): 「受到伤害时，给予我方全体效果：HP+10%、CP+10、SPD+10%
    /// 持续5回合」. The carrier taking damage triggers one party-wide status pair (MaxHp+10%, Spd+10%
    /// for 5 turns) and an immediate +10 CP for every living ally; the status frames land in the
    /// same polling tail, and each changed CP bar rides its own resource update.
    /// </summary>
    /// <summary>
    /// 战鬼体魄·改: 自己携带的物理完全防御（case 770）挡下一次物理攻击时，我方全体 CP+10、
    /// SPD+10% 5 回合。只检查实际被消耗的物理免疫；魔法免疫不触发。
    /// </summary>
    private void ApplyWardRewards(IReadOnlyList<Unit> victims, IReadOnlyList<bool> immunes,
        bool magic, List<SyncChannels.Reply> landed, List<object> resources)
    {
        if (_wardReward.Count == 0) return;
        foreach (var victim in victims.Where((_, index) => immunes[index]))
        {
            if (!victim.Alive || !_wardReward.TryGetValue(victim.Order, out var rule)) continue;
            if (magic && !rule.AnyDamage) continue;
            var count = 1;
            if (rule.StackDamage)
            {
                count = _wardRewardCount.GetValueOrDefault(victim.Order) + 1;
                _wardRewardCount[victim.Order] = count;
            }
            var allies = _units.Where(other => other.Alive && other.Enemy == victim.Enemy).ToList();
            if (rule.At > 0)
            {
                var orders = allies.Where(other => _timeline.Holds(other.Order))
                    .Select(other => other.Order).ToList();
                if (orders.Count > 0) _timeline.ChangeDelay(orders, -rule.At, victim.Order);
            }
            var damageBonus = rule.DamagePercent * count;
            foreach (var ally in allies)
            {
                if (rule.Cp > 0)
                {
                    var before = ally.Cp;
                    ally.Cp = Math.Min(ally.MaxCp, ally.Cp + rule.Cp);
                    if (ally.Cp != before)
                        resources.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - before));
                }
                if (damageBonus > 0)
                    landed.AddRange(_statuses.Apply(ally.Order,
                        BuildStatus(724, [0, 0, 0, damageBonus, damageBonus]), victim.Order));
                if (rule.AllyShield > 0 && ally.Order != victim.Order &&
                    !_statuses.HasStatus(ally.Order, rule.AllyShield))
                    landed.AddRange(_statuses.Apply(ally.Order,
                        BuildStatus(rule.AllyShield), victim.Order));
                foreach (var grant in rule.Statuses)
                    landed.AddRange(_statuses.Apply(ally.Order,
                        BuildStatus(grant.Id, grant.Params), victim.Order));
            }
        }
    }

    /// <summary>冬季协奏曲·改/EX / 式神的庇护·改: 击伤敌人后叠加伤害/减伤/SPD 状态，最高 N 层。</summary>
    private void ApplyDamageStack(Unit unit, BattleTiming.Skill skill, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage, List<SyncChannels.Reply> landed)
    {
        if (!unit.Alive || !_damageStack.TryGetValue(unit.Order, out var rule)) return;
        if (rule.SkillTypes is { Count: > 0 } &&
            !rule.SkillTypes.Contains(ClientSkillType(skill.SubType))) return;
        var landedHit = false;
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i]))
            {
                landedHit = true;
                break;
            }
        if (!landedHit) return;
        var next = Math.Min(rule.MaxStacks, _damageStackCount.GetValueOrDefault(unit.Order) + 1);
        _damageStackCount[unit.Order] = next;
        var damageBonus = rule.Damage * next;
        var reduce = rule.Reduce * next;
        var spd = rule.Spd * next;
        var targets = rule.Party
            ? _units.Where(other => other.Alive && other.Enemy == unit.Enemy).ToList()
            : [unit];
        foreach (var target in targets)
        {
            if (damageBonus > 0)
                landed.AddRange(_statuses.Apply(target.Order,
                    BuildStatus(724, [0, 0, 0, damageBonus, damageBonus]), unit.Order));
            if (reduce > 0)
                landed.AddRange(_statuses.Apply(target.Order,
                    BuildStatus(8080, [0, 1, reduce]), unit.Order));
            if (spd > 0)
                landed.AddRange(_statuses.Apply(target.Order,
                    rule.SpdPercent
                        ? BuildStatus(41535, [0, 2, spd])
                        : BuildStatus(200010150, [0, 1, spd]), unit.Order));
        }
    }

    /// <summary>魔界使者: 使用战技时 50% 概率让敌方全体获得恐怖状态 2 回合。</summary>
    private void ApplyCraftFear(Unit unit, BattleTiming.Skill skill, List<SyncChannels.Reply> landed)
    {
        if (!unit.Alive || ClientSkillType(skill.SubType) != 2 ||
            !_craftFear.TryGetValue(unit.Order, out var rule)) return;
        if (rule.Chance is > 0 and < 100 && Rng.Next(100) >= rule.Chance) return;
        foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != unit.Enemy))
        {
            landed.AddRange(_statuses.Apply(enemy.Order,
                BuildStatus(rule.Status, [rule.Turns, 1, rule.CpCost]), unit.Order));
            if (!_turnEndCp.TryGetValue(enemy.Order, out var list))
                _turnEndCp[enemy.Order] = list = [];
            list.Add((-rule.Drain, rule.Turns));
        }
    }

    /// <summary>白色情人节·罗伊德 热血·EX: 普攻/战技击伤敌人时分开判定迷恋(嘲讽+敌CP-20)与迷人(减伤/SPD).</summary>
    private void ApplyDualProc(Unit unit, BattleTiming.Skill skill, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage, List<SyncChannels.Reply> landed,
        List<object> resources)
    {
        if (!unit.Alive || skill.Formula != 0 || !_dualProc.TryGetValue(unit.Order, out var rule)) return;
        if (ClientSkillType(skill.SubType) is not (1 or 2)) return;
        var targets = new List<Unit>();
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i]) && victims[i].Alive)
                targets.Add(victims[i]);
        if (targets.Count == 0) return;
        if (rule.Chance >= 100 || Rng.Next(100) < rule.Chance)
        {
            foreach (var victim in targets)
            {
                landed.AddRange(_statuses.Apply(victim.Order,
                    BuildStatus(rule.TauntStatus, [rule.TauntDuration]), unit.Order));
                if (rule.EnemyCpLoss > 0)
                {
                    var before = victim.Cp;
                    victim.Cp = Math.Max(0, victim.Cp - rule.EnemyCpLoss);
                    if (victim.Cp != before)
                        resources.Add(ResourceInfo(victim, AtBonusSkill, 0, 0, victim.Cp - before));
                }
            }
        }
        if (rule.Chance >= 100 || Rng.Next(100) < rule.Chance)
            _dualProcPending.Add(unit.Order);
    }

    /// <summary>圣诞·亚妮拉丝 风招来: 战技击伤敌人时发动风之镰追击(力量取 STR/ATS 较高者)，并结算双方 CP。</summary>
    private IReadOnlyList<object> WindScytheHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage, BattleTiming.Skill skill,
        List<SyncChannels.Reply> landed)
    {
        if (!caster.Alive || skill.Formula != 0 || ClientSkillType(skill.SubType) != 2 ||
            !_windScythe.TryGetValue(caster.Order, out var rule)) return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hitFlags[i] && damage[i] > 0 && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        var frames = new List<object>();
        if (rule.CpGain > 0)
        {
            var before = caster.Cp;
            caster.Cp = Math.Min(caster.MaxCp, caster.Cp + rule.CpGain);
            if (caster.Cp != before)
                frames.Add(ResourceInfo(caster, AtBonusSkill, 0, 0, caster.Cp - before));
        }
        if (rule.EnemyCpLoss > 0)
        {
            foreach (var index in targets)
            {
                var victim = victims[index];
                var before = victim.Cp;
                victim.Cp = Math.Max(0, victim.Cp - rule.EnemyCpLoss);
                if (victim.Cp != before)
                    frames.Add(ResourceInfo(victim, AtBonusSkill, 0, 0, victim.Cp - before));
            }
        }
        if (rule.Chance > 0 && (rule.Chance >= 100 || Rng.Next(100) < rule.Chance))
        {
            var windSkill = BattleTiming.SkillOf(rule.Skill) ?? skill;
            var attackStat = Math.Max(Effective(caster, "Str"), Effective(caster, "Ats"));
            var magic = windSkill.AtkType == 1;
            foreach (var index in targets)
            {
                var victim = victims[index];
                var wasAlive = victim.Alive;
                var shield = ShieldAgainst(caster, victim, windSkill, magic, false, false);
                landed.AddRange(shield.Breaks);
                var dealt = 0;
                BattleStatuses.DeathWardSave? ward = null;
                if (!shield.Immune && !shield.Reflect)
                {
                    dealt = DamageOf(caster, victim, windSkill, false, true, attackStat);
                    if (dealt > 0)
                    {
                        var before = victim.Hp;
                        ward = SurviveLethal(victim, dealt, landed);
                        if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                        if (victim.Enemy) DamageDealt += before - victim.Hp;
                        landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                        if (ward is not null)
                        {
                            RefreshRoyalOrderWardsOnTrigger(victim, landed);
                            RefreshValkyrieOnWardTrigger(victim, landed);
                        }
                        if (ward is not null || !victim.Alive)
                            StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
                    }
                }
                MasterQuartzKillRewards(caster, [victim], [wasAlive], windSkill, frames);
                ApplyPassiveKillRewards(caster, [victim], [wasAlive], windSkill, frames);
                var cancels = new bool[1];
                var diffs = new int[1];
                var diffsEp = new int[1];
                var diffsCp = new int[1];
                var showMobInfo = new bool[1];
                var landedStatuses = new List<BattleTiming.Status>[1];
                landedStatuses[0] = [];
                if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
                if (shield.Fx is { } flash) landedStatuses[0].Add(flash);
                frames.Add(Hit(caster, [victim], [dealt], windSkill, false, [false], [true],
                    cancels, diffs, diffsEp, diffsCp, [null], showMobInfo, [shield.Immune],
                    [shield.Reflect], ResourceUpdate(caster), false, false, landedStatuses,
                    mainSkill: false, score: dealt));
                if (shield.Reflect)
                    frames.AddRange(ReflectHits(caster, [victim], windSkill, [true],
                        [shield.Reflected], dealt, landed));
            }
            ApplyThresholdFormPassives(landed);
            frames.AddRange(MasterQuartzHpTriggers(landed));
        }
        return frames;
    }

    /// <summary>隼之击/改: 自己受到攻击时对攻击者施加 STR/DEF/ATS/ADF -N% 3回合、CP-10/15/20，改版附带嘲讽概率.</summary>
    private void ApplyAttackedDebuffs(Unit attacker, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, List<SyncChannels.Reply> landed, List<object> resources)
    {
        if (!attacker.Alive || _attackedDebuff.Count == 0) return;
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!hitFlags[i] || !victim.Alive || victim.Enemy == attacker.Enemy) continue;
            if (!_attackedDebuff.TryGetValue(victim.Order, out var rule) || !attacker.Alive) continue;
            if (!_attackedDebuffPending.TryGetValue(attacker.Order, out var pending))
                _attackedDebuffPending[attacker.Order] = pending = [];
            foreach (var grant in rule.Statuses)
                pending.Add((grant.Id, grant.Params, victim.Order));
            if (rule.EnemyCpLoss > 0 && attacker.Alive)
            {
                var before = attacker.Cp;
                attacker.Cp = Math.Max(0, attacker.Cp - rule.EnemyCpLoss);
                if (attacker.Cp != before)
                    resources.Add(ResourceInfo(attacker, AtBonusSkill, 0, 0, attacker.Cp - before));
            }
            if (rule.TauntChance > 0 && attacker.Alive &&
                (rule.TauntChance >= 100 || Rng.Next(100) < rule.TauntChance))
                pending.Add((rule.TauntStatus, [rule.TauntDuration], victim.Order));
        }
    }

    /// <summary>苍骑士·克萝蒂亚: 用攻击战技/导力魔法击伤敌人后获得 1 回合减伤 (回合结算后落地).</summary>
    private void ApplyArtCraftGuard(Unit unit, BattleTiming.Skill skill, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage)
    {
        if (!unit.Alive || skill.Formula != 0 || !_artCraftGuard.ContainsKey(unit.Order)) return;
        if (ClientSkillType(skill.SubType) is not (2 or 3)) return;
        for (var i = 0; i < victims.Count; i++)
            if (hitFlags[i] && damage[i] > 0 && IsHostile(unit, victims[i]))
            {
                _artCraftGuardPending.Add(unit.Order);
                return;
            }
    }

    /// <summary>HP 阈值以上状态 (荣耀之盾·改 加护 / 力学研究 集中): 过线时应用，掉线时移除。</summary>
    private void SyncHpAboveBuffs(List<SyncChannels.Reply> frames)
    {
        if (_hpAboveBuffs.Count == 0) return;
        foreach (var unit in _units.Where(candidate => candidate.Alive))
        {
            if (!_hpAboveBuffs.TryGetValue(unit.Order, out var entries)) continue;
            var maxHp = MaxHpOf(unit);
            for (var i = 0; i < entries.Count; i++)
            {
                var (skillId, rule, active) = entries[i];
                var should = maxHp > 0 && (long)unit.Hp * 100 >= (long)rule.Threshold * maxHp;
                if (should == active) continue;
                entries[i] = (skillId, rule, should);
                if (should)
                    foreach (var grant in rule.Statuses)
                        frames.AddRange(_statuses.Apply(unit.Order,
                            BuildStatus(grant.Id, grant.Params), unit.Order));
                else
                    foreach (var grant in rule.Statuses)
                        frames.AddRange(_statuses.RemoveStatus(unit.Order, grant.Id));
            }
        }
    }

    private List<object> OnHurtPartyBuffHits(IReadOnlyList<Unit> victims, IReadOnlyList<bool> wasAlive,
        IReadOnlyList<bool> hitFlags, IReadOnlyList<int> damage, List<SyncChannels.Reply> landed)
    {
        var resources = new List<object>();
        if (_onHurtPartyBuff.Count == 0) return resources;
        var triggered = new HashSet<int>();
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!wasAlive[i] || !hitFlags[i] || damage[i] <= 0 || !victim.Alive) continue;
            if (!_onHurtPartyBuff.TryGetValue(victim.Order, out var buff)) continue;
            if (!triggered.Add(victim.Order)) continue;
            foreach (var ally in _units.Where(unit => unit.Alive && unit.Enemy == victim.Enemy))
            {
                if (buff.HealPercent > 0)
                {
                    var maxHp = MaxHpOf(ally);
                    var heal = Math.Min(maxHp - ally.Hp, maxHp * buff.HealPercent / 100);
                    if (heal > 0)
                    {
                        ally.Hp += heal;
                        resources.Add(ResourceInfo(ally, AtBonusSkill, heal, 0, 0));
                    }
                }
                var cpBefore = ally.Cp;
                if (buff.Cp > 0) ally.Cp = Math.Min(ally.MaxCp, ally.Cp + buff.Cp);
                foreach (var grant in buff.Statuses)
                {
                    if (BattleTiming.StatusOf(grant.Id) is not { } row) continue;
                    var parameters = row.Params.ToArray();
                    for (var j = 0; j < grant.Params.Count && j < parameters.Length; j++)
                        parameters[j] = grant.Params[j];
                    var status = new BattleTiming.Status(row.Id, row.Case, parameters, row.Flags, row.Attr)
                    {
                        Icon = row.Icon,
                        EventCounterCap = row.EventCounterCap,
                        EventCounterVisible = row.EventCounterVisible,
                    };
                    landed.AddRange(_statuses.Apply(ally.Order, status, victim.Order));
                }
                if (ally.Cp != cpBefore)
                    resources.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - cpBefore));
            }
        }
        return resources;
    }

    /// <summary>
    /// One victim's own guard bits for one incoming hit. 完全防御 (768/770/772) nullifies the blow,
    /// 反射 (769/771/773) returns it to whoever threw it; both are all-or-nothing and both belong to
    /// the unit being hit, so every path that lands damage has to ask the same question.
    ///
    /// It lives here because the 反击 path used to compute its damage straight off
    /// <see cref="DamageOf"/>: the counter walked through 物理完全防御 that the monster had been
    /// carrying all fight, which is what the player saw. A second copy of this gate is how that
    /// happens again, so the main cast, the counter and the death blast all go through it.
    ///
    /// 1090 IgnoreShield is the CASTER's roll and bypasses immunity only -- a reflect still answers.
    /// </summary>
    private Shield ShieldAgainst(Unit caster, Unit victim, BattleTiming.Skill skill, bool magic,
        bool critical = false, bool instantDeath = false)
    {
        var ignoreShield = _statuses.IgnoreShieldChance(caster.Order, ClientSkillType(skill.SubType));
        if (!magic && ClientSkillType(skill.SubType) == 2 &&
            _fineFight.TryGetValue(caster.Order, out var fineFight))
            ignoreShield = Math.Max(ignoreShield, fineFight.ShieldPierceChance);
        var passesShield = ignoreShield > 0 && Rng.Next(100) < ignoreShield;
        if (!passesShield && _statuses.ImmuneTo(victim.Order, magic))
            return new Shield(true, false, 0, null, _statuses.ConsumeImmune(victim.Order, magic));
        // 1090 IgnoreShield 无视反射/无效: a passed roll bypasses both immunity and reflect.
        if (passesShield || !_statuses.Reflects(victim.Order, magic))
            return new Shield(false, false, 0, null, []);
        var reflected = DamageOf(caster, victim, skill, critical);
        if (instantDeath) reflected = caster.Hp;
        return new Shield(false, true, reflected, _statuses.ReflectFxStatus(victim.Order, magic),
            _statuses.ConsumeReflect(victim.Order, magic));
    }

    /// <summary>
    /// What <see cref="ShieldAgainst"/> settled. <see cref="Breaks"/> is the remove/flag traffic for
    /// a 「一次」 row that was just spent, and <see cref="Fx"/> is the reflect row itself -- the client
    /// plays its <c>R_DesignStatusRow.Fx</c> only from an attackee's status list, so the caller has to
    /// carry it into the frame.
    /// </summary>
    private readonly record struct Shield(bool Immune, bool Reflect, int Reflected,
        BattleTiming.Status? Fx, IReadOnlyList<SyncChannels.Reply> Breaks);

    /// <summary>
    /// The returned hit of a 反射, one frame per reflector, in the shape the client can animate.
    ///
    /// The caster of the original spell is the attackee and the reflector is the caster, which is
    /// the same shape <see cref="CounterHits"/> uses for 反击. It has to be a separate frame: the
    /// client's hit presentation is driven by the skill's BSC, and AttackBehavior.BscHit only pops
    /// a DamageArgs for a doll the cinematic names -- the caster track names the caster, the
    /// opponent track names BscOpponents, which SkillUtil.NormalizeSkillAttackOrder builds from
    /// Damages. A single-target row has exactly one opponent take, so a casting unit appended to
    /// its own cast as an extra attackee never gets one: no hurt pose, no number, no bar, which is
    /// what the player saw. As a frame of its own the reflector's doll plays its own beat (the
    /// flash on the monster) and the original caster's doll gets the hit take (injured pose, red
    /// number).
    ///
    /// The HP is written one reflector at a time so each frame's role_update carries the bar the
    /// client should be showing when that frame lands; a single total would put the final value in
    /// the first frame and float the second number over a bar that never moved.
    ///
    /// The frame must NOT name the reflected row. BattleUnitManager.PlayAttack picks the cinematic
    /// from <c>data.Skill.ScriptName</c>, so reusing the bounced row made the monster play the
    /// player's art back at the party (缇欧's 绝对零度改 came out of 寒冰至尊's doll). It must not name
    /// the reflector's 反击 row either: `_ctk` is the same animation as `_atk` in this game, so the
    /// beat read as an ordinary attack. A 反射 returns damage and nothing else, so the beat borrows
    /// <see cref="ReflectPresentationSkill"/> -- the generic quick-mode director <c>battle_at</c>,
    /// which has no act animation at all, and the only row in the table that pairs it with
    /// <c>formula 0</c>. That pair is what is needed: <c>battle_at</c> keeps the monster still, and
    /// formula 0 makes SkillInfo.IsInjured true so the attacker plays its hurt pose under the
    /// number (AttackBehavior.PlayInjured is gated on it). Its name row is the empty lang id 20000,
    /// so no skill banner is drawn either. The flash on the reflector is not this frame's job -- it
    /// rides the main frame as the reflect row's own FX, see the landedStatuses note there.
    /// </summary>
    private IReadOnlyList<object> ReflectHits(Unit attacker, IReadOnlyList<Unit> victims,
        BattleTiming.Skill bounced, IReadOnlyList<bool> reflects, IReadOnlyList<int> reflected,
        int score, List<SyncChannels.Reply> landed)
    {
        var returned = new List<object>();
        var casterWasAlive = attacker.Alive;
        for (var i = 0; i < victims.Count; i++)
        {
            if (!reflects[i] || reflected[i] <= 0) continue;
            var reflector = victims[i];
            var answer = BattleTiming.SkillOf(ReflectPresentationSkill)
                // A build without the row still has to return the damage; only the cinematic is
                // wrong then -- the number and the bar are ours.
                ?? bounced;
            var ward = SurviveLethal(attacker, reflected[i], landed);
            if (ward is null) attacker.Hp = Math.Max(0, attacker.Hp - reflected[i]);
            attacker.Gains(CpPerHit);
            returned.Add(Hit(reflector, [attacker], [reflected[i]], answer, false,
                [false], [true], [false], [0], [0], [0], new (int X, int Y)?[] { null }, [false],
                [false], [false], EmptyRoleUpdate, false, false, mainSkill: false, reflect: true,
                // Same score as the main frame: UIChallengeScore.Play only animates when the value
                // changes, so a 0 here would bounce the challenge counter down and back up.
                score: score, landedStatuses: [ward?.Statuses ?? []]));
        }
        // Its own spell can be the killing blow: a reflector answers, the caster takes its damage
        // back and a 自爆 carrier explodes before the client draws that death.
        if (casterWasAlive && !attacker.Alive && attacker.Enemy &&
            SelfDestructHit(attacker, landed) is { } bomb)
        {
            returned.Add(bomb);
        }
        ApplyThresholdFormPassives(landed);
        return returned;
    }

    /// <summary>
    /// 4095 is the only skill row in the table that is both <c>battle_at</c> and formula 0: the
    /// generic quick-mode director the client itself falls back to (BattleUnitManager.PlayAttack
    /// :287, PerformQuickCmd) paired with the injured flag. power 0, area 1, element 0, no spell
    /// delay, and its name column is the empty lang id 20000. 2169 (the absorb payback) uses the
    /// same director, so it is a script the battle already loads.
    /// </summary>
    private const int ReflectPresentationSkill = 4095;

    /// <summary>
    /// One missed attack gives each surviving opposing victim a counter. The reference engine
    /// (Akatsuki battle.py enemy_counter_info / player_counter_info) gates it three ways:
    /// the defender's own common-attack reach, a role that ships no counter row falls back to its
    /// common attack, and the counter itself is guaranteed to hit. Player-side roles 62101..62112
    /// are the full-map counters and skip the reach test. The counter is a free second attack: it
    /// does not spend the defender's AT slot, but it banks attack CP for the defender and hurt CP
    /// for the original attacker. It rides the same polling as the miss because a second 203 would
    /// replace the client's BattleCmd and drop the swing that opened it.
    ///
    /// 「必中」 is only about the accuracy roll. The counter is still a hit landing on a unit, so
    /// the unit answers with its own 完全防御/反射/吸收 bits exactly like it would against a cast:
    /// a 物理完全防御 monster (310341's add_skill 2014) blocked every cast and then took the
    /// party's counters, because this path went straight to <see cref="DamageOf"/>. The shield is
    /// settled here, the reflect answer is its own frame after the counter, and the typed absorb
    /// pays back behind it -- the same three beats the main cast produces.
    /// </summary>
    private IReadOnlyList<object> CounterHits(Unit attacker,
        IReadOnlyList<Unit> victims, IReadOnlyList<bool> hits, List<SyncChannels.Reply> landed)
    {
        var counters = new List<object>();
        for (var index = 0; index < victims.Count; index++)
        {
            if (!attacker.Alive) break;
            if (hits[index]) continue;
            var defender = victims[index];
            if (!defender.Alive || defender.Enemy == attacker.Enemy) continue;
            // 吟唱中不能反击. The chant beat has already spent the unit's action and the client keeps
            // the art area up until it releases; the unit has no free swing to answer a miss with.
            // A counter here made a charging caster (either side) hit back mid-cast.
            if (defender.Chant is not null) continue;
            var counterId = BattleTiming.CounterOf(defender.RoleId);
            var counter = counterId != 0 ? BattleTiming.SkillOf(counterId) : null;
            counter ??= BattleTiming.SkillOf(defender.Stats.CommonAtk);
            if (counter is null) continue;
            if (!CounterReaches(defender, attacker)) continue;

            // 必中 is the only thing the counter skips. Everything below is the ordinary swing:
            // the same crit roll, the same 完全防御/反射/吸收 gate (1090 破盾 roll included), the
            // same status adds, sleep wake, conversions and on-hit passives. A counter does NOT
            // knock its victim back -- the reference's counter frame carries no displacement.
            // The reference's counter calls player_damage/_enemy_attack_damage, i.e. the normal damage
            // function, and _counter_player_damage even folds the 「報復」 counter-crit passive into
            // fx["crit"]/["crit_extra"] before that call. The AT-bonus guard/crit/death flags are
            // NOT read here: the reference applies them in on_player_attack for the unit's own
            // beat, and a counter happens on somebody else's beat.
            var wasAlive = attacker.Alive;
            var critRate = Effective(defender, "CriticalExtraRate") +
                           _statuses.CritRate(defender.Order) +
                           WuxiangCritBonus(defender) +
                           BattlePassiveEffects.CounterCritAmong(defender.Member.PassiveSkills);
            if (ClientSkillType(counter.SubType) == 3)
                critRate += defender.Member.MasterQuartzEffects
                    .Where(effect => effect.Kind == MasterQuartzTables.EffectKind.ArtsCrit)
                    .Sum(effect => effect.Amount);
            var critical = critRate > 0 && Rng.Next(100) < critRate;
            var magic = counter.AtkType == 1;
            var immune = false;
            var reflects = false;
            var reflected = 0;
            BattleTiming.Status? reflectFx = null;
            var shield = ShieldAgainst(defender, attacker, counter, magic, critical);
            landed.AddRange(shield.Breaks);
            immune = shield.Immune;
            reflects = shield.Reflect;
            reflected = shield.Reflected;
            reflectFx = shield.Fx;
            // One victim's worth of the shared tail. Fixed damage inside the status loop writes
            // through this array, so the frame reports what the HP write actually took.
            var damage = new[] { 0 };
            BattleStatuses.DeathWardSave? counterWard = null;
            if (!immune && !reflects)
            {
                damage[0] = DamageOf(defender, attacker, counter, critical);
                var absorbed = MasterQuartzAbsorb(attacker, damage[0]);
                if (absorbed > 0) damage[0] -= absorbed;
                var before = attacker.Hp;
                counterWard = SurviveLethal(attacker, damage[0], landed);
                if (counterWard is null) attacker.Hp = Math.Max(0, attacker.Hp - damage[0]);
                if (attacker.Enemy) DamageDealt += before - attacker.Hp;
            }
            // The reference pays the hurt CP even when the counter floors to zero or is shielded;
            // the defender's attack CP is the same free payment.
            attacker.Gains(CpPerHit);
            defender.Gains(CpPerAction);
            var counterLoss = _cast.Rules?.CpDrain?.CounterLoss ?? 0;
            if (!attacker.Enemy && defender.Enemy && counterLoss > 0)
                attacker.Cp = Math.Max(0, attacker.Cp - counterLoss);

            var cancels = new bool[1];
            var diffs = new int[1];
            var diffsEp = new int[1];
            var diffsCp = new int[1];
            var showMobInfo = new bool[1];
            var landedStatuses = new List<BattleTiming.Status>[1];
            landedStatuses[0] = [];
            if (counterWard is { } save) landedStatuses[0].AddRange(save.Statuses);
            // Damage wakes Sleep (and only Sleep -- see the main cast's note; 冰冻 keeps ticking),
            // before this beat's own adds land -- otherwise a counter that applies Sleep would
            // immediately clear it.
            if (damage[0] > 0)
                landed.AddRange(_statuses.RemoveCases(attacker.Order,
                    BattleStatuses.Case.Sleep));
            ApplyVictimEffects(defender, attacker, counter, 0, true, false, immune, reflects,
                true, damage, cancels, diffs, diffsEp, diffsCp, showMobInfo, landedStatuses,
                landed, [], warded: counterWard is not null);
            ApplyBailianDamageTrigger(defender, [attacker], damage, [true]);
            if (counterWard is not null && ClientSkillType(counter.SubType) is 1 or 2)
                RefreshRoyalOrderWardsOnTrigger(attacker, landed);
            if (counterWard is not null)
                RefreshValkyrieOnWardTrigger(attacker, landed);
            if (counterWard is not null || !attacker.Alive)
                StripEnemyDeathWardsOnAngelicaEvent(attacker, landed);
            // The 反射 row is the client's flash, and it has to ride an attackee's status list.
            // The reflector is the counter's own attackee, so it belongs on this frame.
            if (reflectFx is { } flash) landedStatuses[0].Add(flash);
            // A beaten unit's chant dies with it, same as in the main cast.
            if (!attacker.Alive && attacker.Chant is not null)
            {
                attacker.Chant = null;
                attacker.ChantTargets = null;
                attacker.ChantX = null;
                attacker.ChantY = null;
                cancels[0] = true;
            }
            // 反击 does not knock its victim back: the counter is the defender's answer from where
            // it stands, and the client's counter frames carry no displacement. Only the main cast
            // reads the row's kb_direction/kb_distance.
            // Damage conversion (1081-1087): the counter's caster converts what it dealt, the
            // counter's victim converts what it took, and both follow the same per-pool rounding
            // as the main cast.
            var casterConverted = false;
            if (damage[0] > 0 && defender.Alive)
            {
                casterConverted |= ConvertPool(defender, AttrHp, damage[0],
                    BattleStatuses.Case.DamageConvertToHpPassive,
                    BattleStatuses.Case.DamageConvertToHp);
                casterConverted |= ConvertPool(defender, AttrEp, damage[0],
                    BattleStatuses.Case.DamageConvertToEpPassive,
                    BattleStatuses.Case.DamageConvertToEp);
                casterConverted |= ConvertPool(defender, AttrCp, damage[0],
                    BattleStatuses.Case.DamageConvertToCpPassive,
                    BattleStatuses.Case.DamageConvertToCp);
            }
            if (damage[0] > 0 && attacker.Alive)
                ConvertPool(attacker, AttrHp, damage[0], BattleStatuses.Case.HurtConvertToHp);
            // The counter's own kill has to pay the kill passives and arm the victim-side crisis
            // buffs, the same two checks the main cast runs after its HP changes.
            ApplyThresholdFormPassives(landed);
            var resources = MasterQuartzHpTriggers(landed);
            MasterQuartzKillRewards(defender, [attacker], [wasAlive], counter, resources);
            // A returned counter reports the damage it put on the board, so the challenge counter
            // does not step down for the counter frame and back up for the reflect frame.
            var score = reflects ? reflected : damage[0];
            counters.Add(Hit(defender, [attacker], [damage[0]], counter, critical,
                [false], [true], cancels, diffs, diffsEp, diffsCp, [null], showMobInfo,
                [immune], [reflects], ResourceUpdate(defender), false, casterConverted,
                landedStatuses, mainSkill: false, counter: true, score: score));
            if (reflects)
                counters.AddRange(ReflectHits(defender, [attacker], counter, [true],
                    [reflected], score, landed));
            if (damage[0] > 0)
                counters.AddRange(AbsorbRecoveryHits(defender, [attacker], [damage[0]], [true],
                    [false], [immune], [reflects], magic));
            // A counter can be the killing blow (the miss that opened it came from the unit now on
            // 0 HP), so the beaten enemy explodes in this same polling, before its death draws.
            if (wasAlive && !attacker.Alive && attacker.Enemy &&
                SelfDestructHit(attacker, landed) is { } bomb)
            {
                counters.Add(bomb);
            }
            counters.AddRange(resources);
        }
        return counters;
    }

    /// <summary>
    /// 必杀之破 clause 2: 「使用终极狼牙拳·改攻击敌人时，5%概率CP+100」(Ⅱ/Ⅲ 10%). An S-craft that lands
    /// rolls once for the whole beat, because the clause names the craft, not its victims. The CP
    /// lands before the frame's cost_update, so the bar the client refreshes already shows it.
    /// </summary>
    private void PassiveScraftCp(Unit unit, BattleTiming.Skill skill, bool landed)
    {
        var effect = PursuitOf(unit);
        if (effect is null || !landed || !unit.Alive) return;
        if (skill.SubType != effect.ScraftSubType || effect.ScraftCp <= 0) return;
        if (effect.ScraftChance <= 0 || Rng.Next(100) >= effect.ScraftChance) return;
        unit.Gains(effect.ScraftCp);
    }

    /// <summary>
    /// 必杀之破 clause 1: 「使用音速攻击·改、零·飞狼碎击拳·改攻击敌人时，有50%概率额外触发一次追击效果。
    /// 追击：120%伤害，CP正常增加，敌方受到追击伤害时CP-10。」 (Ⅱ 75%, Ⅲ 100%)
    ///
    /// The follow-up is a swing of the carrier's own common attack row -- 追击 is a second strike,
    /// not a replay of the craft -- scaled by the row's power percentage. It rides the SAME 225 as
    /// the craft that opened it (the counter's rule: a second S2CAttack would replace the client's
    /// BattleCmd and drop the craft's whole payload), and it is settled with the ordinary shield
    /// bits so a 完全防御/反射/吸收 target answers it the same way it answers any other hit.
    ///
    /// CP follows the description rather than the generic rule: the carrier banks the normal
    /// attack CP, and the victim does NOT bank its being-hit CP -- it loses the 10 the clause names
    /// instead, which is the point of the effect. The follow-up lands damage only: the strike row's
    /// own adds are not applied (8054 has none) and the passive's icons stay in the pool where the
    /// opening pass gave them.
    /// </summary>
    /// <summary>
    /// ファインファイト (165321-3): a physical attack craft that damaged an enemy triggers up to
    /// four pursuit hits on each damaged enemy. Each hit ignores DEF/element/damage reduction and
    /// deals STR×5000% fixed damage plus CP-30; it still respects immunity/reflect shields.
    /// </summary>
    private IReadOnlyList<object> FineFightPursuitHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<int> damage, IReadOnlyList<bool> hits, BattleTiming.Skill skill,
        List<SyncChannels.Reply> landed)
    {
        if (!caster.Alive || skill.AtkType == 1 || skill.Formula != 0 ||
            ClientSkillType(skill.SubType) != 2 ||
            !_fineFight.TryGetValue(caster.Order, out var effect) || effect.PursuitCount <= 0)
            return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hits[i] && damage[i] > 0 && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        if (effect.PursuitMaxTargets > 0 && targets.Count > effect.PursuitMaxTargets)
            targets = targets.Take(effect.PursuitMaxTargets).ToList();
        var strike = BattleTiming.SkillOf(caster.Stats.CommonAtk) ?? skill;
        var frames = new List<object>();
        foreach (var index in targets)
        {
            var victim = victims[index];
            var pursuitHits = effect.PursuitCount;
            if (BattlePassiveEffects.OppressRule is { } oppressRule &&
                _statuses.HasStatus(caster.Order, oppressRule.Marker))
                pursuitHits = Math.Max(0, pursuitHits - 1);
            for (var n = 0; n < pursuitHits && victim.Alive; n++)
            {
                var wasAlive = victim.Alive;
                var shield = ShieldAgainst(caster, victim, skill, magic: false);
                landed.AddRange(shield.Breaks);
                var dealt = 0;
                BattleStatuses.DeathWardSave? ward = null;
                if (!shield.Immune && !shield.Reflect)
                {
                    dealt = FixedDamage(caster, [6, effect.PursuitPower]);
                    if (dealt > 0)
                    {
                        var before = victim.Hp;
                        ward = SurviveLethal(victim, dealt, landed, false);
                        if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                        if (victim.Enemy) DamageDealt += before - victim.Hp;
                        if (effect.PursuitEnemyCpLoss > 0)
                            victim.Cp = Math.Max(0, victim.Cp - effect.PursuitEnemyCpLoss);
                        caster.Gains(CpPerHit);
                        landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                        if (ward is not null)
                        {
                            RefreshRoyalOrderWardsOnTrigger(victim, landed);
                            RefreshValkyrieOnWardTrigger(victim, landed);
                        }
                        if (ward is not null || !victim.Alive)
                            StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
                    }
                }
                var landedStatuses = new List<BattleTiming.Status>[1];
                landedStatuses[0] = [];
                if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
                if (shield.Fx is { } flash) landedStatuses[0].Add(flash);
                frames.Add(Hit(caster, [victim], [dealt], strike, false, [false], [true],
                    new bool[1], new int[1], new int[1], new int[1], [null], new bool[1],
                    [shield.Immune], [shield.Reflect], ResourceUpdate(caster), false, false,
                    landedStatuses, mainSkill: false, score: dealt));
                if (shield.Reflect)
                    frames.AddRange(ReflectHits(caster, [victim], strike, [true],
                        [shield.Reflected], dealt, landed));
            }
        }
        return frames;
    }

    /// <summary>
    /// バーニングスピリット (165311-3): when フレアネスハート is used, every other living ally
    /// receives the same STR/DEF +25/35/50%, attack-craft damage +50/70/100% (5 turns) and CP
    /// +25/35/50. The CP changes ride resource frames; the status frames join the polling tail.
    /// </summary>
    private IReadOnlyList<object> AfterSkillPartyResources(Unit unit, BattleTiming.Skill skill,
        List<SyncChannels.Reply> landed)
    {
        var effect = BattlePassiveEffects.BurningSpiritAmong(unit.Member.PassiveSkills);
        if (effect is null || !unit.Alive || !effect.PartyAfterSkills.Contains(skill.Id)) return [];
        var resources = new List<object>();
        foreach (var ally in _units.Where(other => other.Alive && other.Order != unit.Order &&
                     other.Enemy == unit.Enemy))
        {
            var before = ally.Cp;
            foreach (var grant in effect.Grants)
                landed.AddRange(_statuses.Apply(ally.Order,
                    BuildStatus(grant.Id, grant.Params), unit.Order));
            if (effect.Cp > 0) ally.Cp = Math.Min(ally.MaxCp, ally.Cp + effect.Cp);
            if (ally.Cp != before)
                resources.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - before));
        }
        return resources;
    }

    private void ApplyOnAttackHit(Unit unit, IReadOnlyList<Unit> victims,
        IReadOnlyList<int> damage, IReadOnlyList<bool> hits)
    {
        if (!unit.Alive || !_onAttackHit.TryGetValue(unit.Order, out var rule)) return;
        var landedHit = false;
        for (var i = 0; i < victims.Count; i++)
        {
            if (hits[i] && damage[i] > 0 && IsHostile(unit, victims[i])) { landedHit = true; break; }
        }
        if (!landedHit) return;
        var cpChance = rule.CpChance > 0 ? rule.CpChance : rule.Chance;
        if (rule.Cp > 0 && (cpChance >= 100 || Rng.Next(100) < cpChance))
            unit.Cp = Math.Min(unit.MaxCp, unit.Cp + rule.Cp);
        if (rule.Delay > 0 && (rule.Chance >= 100 || Rng.Next(100) < rule.Chance) &&
            !(BattlePassiveEffects.OppressRule is { } oppressRule &&
              _statuses.HasStatus(unit.Order, oppressRule.Marker)))
            _timeline.ChangeDelay([unit.Order], -rule.Delay, unit.Order);
    }

    private IReadOnlyList<object> MajuanLegacyHealHits(Unit unit, BattleTiming.Skill skill)
    {
        if (!unit.Alive || !_majuanLegacy.TryGetValue(unit.Order, out var rule) ||
            !rule.SkillTypes.Contains(ClientSkillType(skill.SubType)))
            return [];
        var resources = new List<object>();
        foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
        {
            var maxHp = MaxHpOf(ally);
            var heal = Math.Min(maxHp - ally.Hp, Math.Max(1, maxHp * rule.HealPercent / 100));
            if (heal <= 0) continue;
            ally.Hp += heal;
            resources.Add(ResourceInfo(ally, AbsorbRecoverySkill, heal, 0, 0));
        }
        return resources;
    }

    private IReadOnlyList<object> PursuitHits(Unit caster, IReadOnlyList<Unit> victims,
        IReadOnlyList<int> damage, IReadOnlyList<bool> hits, BattleTiming.Skill skill,
        List<SyncChannels.Reply> landed)
    {
        var effect = PursuitOf(caster);
        if (effect is null || !caster.Alive) return [];
        // The clause names the two 战技; the S-craft has its own roll above.
        if (skill.SubType != effect.CraftSubType) return [];
        var targets = Enumerable.Range(0, victims.Count)
            .Where(i => hits[i] && damage[i] > 0 && victims[i].Alive && IsHostile(caster, victims[i]))
            .ToList();
        if (targets.Count == 0) return [];
        if (effect.Chance <= 0 || Rng.Next(100) >= effect.Chance) return [];
        var strike = BattleTiming.SkillOf(caster.Stats.CommonAtk) ?? skill;
        var magic = strike.AtkType == 1;
        var frames = new List<object>();
        var resources = new List<object>();
        foreach (var index in targets)
        {
            var victim = victims[index];
            var comboCount = Math.Max(1, effect.Count);
            if (BattlePassiveEffects.OppressRule is { } oppressRule &&
                _statuses.HasStatus(caster.Order, oppressRule.Marker))
                comboCount = Math.Max(0, comboCount - 1);
            for (var n = 0; n < comboCount && victim.Alive; n++)
            {
                var wasAlive = victim.Alive;
                var shield = ShieldAgainst(caster, victim, strike, magic, false, false);
                landed.AddRange(shield.Breaks);
                var dealt = 0;
                BattleStatuses.DeathWardSave? ward = null;
                if (!shield.Immune && !shield.Reflect)
                {
                    dealt = DamageOf(caster, victim, strike) * effect.Power / 100;
                    if (dealt > 0)
                    {
                        var before = victim.Hp;
                        ward = SurviveLethal(victim, dealt, landed);
                        if (ward is null) victim.Hp = Math.Max(0, before - dealt);
                        if (victim.Enemy) DamageDealt += before - victim.Hp;
                        if (effect.EnemyCpLoss > 0)
                            victim.Cp = Math.Max(0, victim.Cp - effect.EnemyCpLoss);
                        if (ward is not null)
                            RefreshRoyalOrderWardsOnTrigger(victim, landed);
                        if (ward is not null || !victim.Alive)
                            StripEnemyDeathWardsOnAngelicaEvent(victim, landed);
                    }
                }
                if (dealt > 0)
                {
                    caster.Gains(CpPerHit);
                    // A follow-up hit wakes Sleep exactly like any other damage (see the counter note).
                    landed.AddRange(_statuses.RemoveCases(victim.Order, BattleStatuses.Case.Sleep));
                }
                MasterQuartzKillRewards(caster, [victim], [wasAlive], strike, resources);
                var cancels = new bool[1];
                var diffs = new int[1];
                var diffsEp = new int[1];
                var diffsCp = new int[1];
                var showMobInfo = new bool[1];
                var landedStatuses = new List<BattleTiming.Status>[1];
                landedStatuses[0] = [];
                if (ward is { } save) landedStatuses[0].AddRange(save.Statuses);
                var reflectFx = shield.Fx is { } flash ? new[] { flash } : null;
                if (reflectFx is not null) landedStatuses[0].AddRange(reflectFx);
                frames.Add(Hit(caster, [victim], [dealt], strike, false, [false], [true], cancels,
                    diffs, diffsEp, diffsCp, [null], showMobInfo, [shield.Immune], [shield.Reflect],
                    ResourceUpdate(caster), false, false, landedStatuses, mainSkill: false, score: dealt));
                if (shield.Reflect)
                    frames.AddRange(ReflectHits(caster, [victim], strike, [true],
                        [shield.Reflected], dealt, landed));
            }
        }
        // The follow-up's own HP changes arm the crisis buffs and pay kill rewards, the same two
        // passes the main cast and the counter run after their writes.
        ApplyThresholdFormPassives(landed);
        frames.AddRange(MasterQuartzHpTriggers(landed));
        frames.AddRange(resources);
        return frames;
    }

    /// <summary>
    /// A beaten unit's death blast. Every 自爆 row is a death_trigger row: the client's guide says
    /// 「魔兽会在死亡时自爆」 and the AI pool never offers it as an action, so the blast belongs to
    /// the death and plays from the victim's own row (熔岩软体兽 20001, the sweepers 5018/5022, the
    /// bomb frogs 3616/4071). Every living opponent takes the blast; the caster is already on 0 HP
    /// but the client has not drawn its death yet, so the frame plays from its tile. It rides the
    /// same polling as the blow that killed it -- the killing blow may be a main cast, a 反击 or the
    /// unit's own reflected spell, so the caller names the dead unit, not the damage list.
    /// </summary>
    private object? SelfDestructHit(Unit victim, List<SyncChannels.Reply> poisonedFrames)
    {
        if (BattleTiming.SelfDestructOfRole(victim.RoleId) is not { } skill) return null;
        var targets = _units.Where(unit => unit.Alive && unit.Enemy != victim.Enemy).ToList();
        if (targets.Count == 0) return null;
        var dealt = new int[targets.Count];
        var wardStatuses = new List<BattleTiming.Status>[targets.Count];
        for (var t = 0; t < targets.Count; t++)
        {
            dealt[t] = DamageOf(victim, targets[t], skill);
            wardStatuses[t] = [];
            if (SurviveLethal(targets[t], dealt[t], poisonedFrames) is { } ward)
                wardStatuses[t].AddRange(ward.Statuses);
            else
                targets[t].Hp = Math.Max(0, targets[t].Hp - dealt[t]);
        }
        var landed = Enumerable.Repeat(true, targets.Count).ToArray();
        return Hit(victim, targets, dealt, skill, false,
            new bool[targets.Count], landed, new bool[targets.Count],
            dealt, new int[targets.Count], new int[targets.Count],
            new (int X, int Y)?[targets.Count], new bool[targets.Count],
            new bool[targets.Count], new bool[targets.Count], ResourceUpdate(victim),
            false, false, landedStatuses: wardStatuses, mainSkill: false, target: TileOf(victim));
    }

    /// <summary>Every enemy victim this main cast just killed explodes (see <see cref="SelfDestructHit"/>).</summary>
    private IReadOnlyList<object> DeathBombHits(Unit attacker, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> hits, List<SyncChannels.Reply> landed)
    {
        List<object>? bombs = null;
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!hits[i] || victim.Alive) continue;
            if (!victim.Enemy || victim.Enemy == attacker.Enemy) continue;
            // A landed hit that left the victim on 0 HP is a kill even when the row itself dealt no
            // damage (即死), so the gate is the hit and the death, not damage > 0.
            if (SelfDestructHit(victim, landed) is { } bomb) (bombs ??= []).Add(bomb);
        }
        return bombs ?? (IReadOnlyList<object>)[];
    }

    /// <summary>
    /// A counter answers from the defender's own weapon reach. The client's attack range is
    /// Point.Distance (Euclidean) with MapUtil.AttackRange turning a design range of 1 into √2, so
    /// a diagonal melee swing is a legal attack and has to open the same reach for the counter.
    /// The row range is rounded and floored at one as in the reference; only the distance metric
    /// follows the client. The JP reference's manhattan check made a diagonal miss uncounterable
    /// even though the client drew the attacker as adjacent; the CN battle-2 yellow slime showed it.
    /// </summary>
    private bool CounterReaches(Unit defender, Unit attacker)
    {
        // FULL_MAP_COUNTER_ROLES = set(range(62101, 62113)) on the player side.
        if (!defender.Enemy && defender.RoleId is >= 62101 and <= 62112) return true;
        var common = BattleTiming.SkillOf(defender.Stats.CommonAtk);
        if (common is null) return true;
        var reach = BattleGrid.AttackRange(Math.Max(1f, MathF.Round(
            common.AttackRange(Effective(defender, "Rng")))));
        // RoleDeployment.GetDistance is body-to-body: a 3x3 boss standing beside the attacker is
        // distance 1 even though its center is two tiles away.
        return BattleGrid.WithinRange(BodyDistance(defender, attacker), reach);
    }

    /// <summary>
    /// R_DesignSkillRow's KnockbackDirection/KnockbackDistance for one victim, applied in place.
    /// The board may stage a story boss as immovable (CN01's clown: the video's 雷光击 lands without
    /// sliding it); the client only plays the new_position the server sends, so this is the
    /// server's call -- the client has no knockback-resistance attribute of its own. A body-Three
    /// unit is too large to displace. Only the main cast comes through here: a counter hits without
    /// knocking its victim back. The origin is the selected tile for a select-map circle and the
    /// caster for everything else, so a circle pull gathers victims around the same centre it hit.
    /// </summary>
    private (int X, int Y)? KnockbackOf(Unit unit, Unit victim, BattleTiming.Skill skill,
        int originX, int originY)
    {
        if (victim.Member.KnockbackImmune) return null;
        if (BattleTiming.BodySize(victim.RoleId) == 1) return null;
        if (BattleGrid.KnockbackDestination(originX, originY, victim.X, victim.Y,
                skill.KbDirection, skill.KbDistance,
                (x, y) => BlockedByUnit(victim, x, y), Rng) is not { } destination) return null;
        victim.X = destination.X;
        victim.Y = destination.Y;
        return destination;
    }

    /// <summary>
    /// One cast's whole payload: every victim's HP/EP/CP, the damage each one took, and the status
    /// rows this beat applies. The client plays this object once, so a group art is one performance
    /// with several damage numbers rather than one performance per victim.
    ///
    /// The unit in <c>caster</c> is the doll the client animates and the doll its cinematic's hit
    /// takes fire against: <c>BscOpponents</c> is built from <c>victims</c> (AttackArgs.AddData ->
    /// SkillUtil.NormalizeSkillAttackOrder), and AttackBehavior.BscHit only pops a damage for a doll
    /// the cinematic names. A unit that must take a hit therefore has to appear as a victim of a
    /// frame whose caster is somebody else -- it cannot ride its own cast as an extra attackee.
    /// </summary>
    private object Hit(Unit caster, IReadOnlyList<Unit> victims, IReadOnlyList<int> damage,
        BattleTiming.Skill skill, bool critical, IReadOnlyList<bool> guards,
        IReadOnlyList<bool> hits, IReadOnlyList<bool> cancels, IReadOnlyList<int> diffs,
        IReadOnlyList<int> diffsEp, IReadOnlyList<int> diffsCp,
        IReadOnlyList<(int X, int Y)?> knockbacks, IReadOnlyList<bool> showMobInfo,
        IReadOnlyList<bool> immunes, IReadOnlyList<bool> reflects,
        object costUpdate, bool bankedCp, bool casterConverted,
        IReadOnlyList<IReadOnlyList<BattleTiming.Status>>? landedStatuses = null,
        IReadOnlyList<bool>? delayLanded = null, bool mainSkill = true, bool counter = false,
        object? target = null, bool reflect = false, int? score = null)
    {
        var attackees = new Dictionary<string, object>();
        var roleUpdate = new Dictionary<string, object>();
        var byStatus = new Dictionary<string, object>();
        var affectedDelay = AffectedDelayOf(skill);
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            var matchup = MatchupPercent(caster, victim, skill);
            var elementPercent = skill.Element == 0
                ? 100
                : BattleTiming.ElementPercent(victim.RoleId, skill.Element);
            // A heal/revive rides a positive diff; a normal hit rides its damage. The client's
            // HPFTHandler draws nothing when show_hp_diff is false, which is why a miss (or a plain
            // buff) must not claim a 0.
            var diffHp = diffs[i] != 0 ? diffs[i] : damage[i];
            attackees[victim.Order.ToString()] = new
            {
                show_hp_diff = hits[i] && diffHp != 0,
                diff_hp = diffHp,
                show_ep_diff = hits[i] && diffsEp[i] != 0,
                diff_ep = diffsEp[i],
                show_cp_diff = hits[i] && diffsCp[i] != 0,
                diff_cp = diffsCp[i],
                is_hit = hits[i],
                // is_delay moves the client's own queue by AffectedDelay; it must mean the delay
                // row landed, not merely that the hit connected.
                is_delay = hits[i] && affectedDelay != 0 && (delayLanded?[i] ?? false),
                cancel_spell = cancels[i],
                show_mob_info = showMobInfo[i],
                is_critical = critical && hits[i] && IsHostile(caster, victim),
                // AttackeeInfo.is_counterattack: the HUD draws the 反击 label from this bit, and
                // the counter is a normal attack payload played after the missed beat.
                is_counterattack = counter,
                // A heal/buff on an ally is not a matchup; the client would otherwise paint WEAK on it.
                // A reflected hit is not measured against the receiving side either -- its number was
                // already settled against the reflector, so a WEAK/RESIST label would be a lie.
                is_overcoming = !reflect && hits[i] && IsHostile(caster, victim) &&
                    (skill.Element == 0 ? matchup > 100 : elementPercent > 100),
                is_resistant = !reflect && hits[i] && IsHostile(caster, victim) &&
                    (skill.Element == 0 ? matchup < 100 : elementPercent < 100),
                is_guard = hits[i] && (guards[i] || immunes[i]),
                is_reflected = reflect || reflects[i],
                new_position = knockbacks[i] is { } kb ? new { x = kb.X, y = kb.Y } : null,
                status = (landedStatuses?[i] ?? []).Select(status => new
                {
                    status_change = 1,
                    status = new
                    {
                        id = status.Id,
                        case_params = status.Params,
                        tick_counter = 0,
                        event_counter = 0,
                    },
                }).ToList(),
            };
            roleUpdate[victim.Order.ToString()] = new
            {
                hp = victim.Hp,
                ep = victim.Ep,
                cp = victim.Cp,
            };
            foreach (var (key, value) in StatusAttributes(victim)) byStatus[key] = value;
        }
        // The banked CP belongs to the caster, not to a victim. It goes in role_update so the
        // performance applies it after cost_update has dropped the bar; a self-target cast already
        // has this key and the final values simply overwrite the victim snapshot.
        if (bankedCp || casterConverted)
            roleUpdate[caster.Order.ToString()] = new
            {
                hp = caster.Hp,
                ep = caster.Ep,
                cp = caster.Cp,
            };
        return new
        {
            caster = new[] { caster.Order },
            skill = skill.Id,
            target = target ?? AimTile(victims),
            is_opening = false,
            // A dialogue line is a performance, not the unit's action: with this false the client's
            // PerformDataHandler skips AddTimelinePerformCmd, so its 0-delay preview cannot re-sort
            // the speaker behind a unit that shares its delay (Ren in the CN01 opening).
            is_main_skill = mainSkill,
            // The challenge counter is a running total drawn per frame; a follow-up beat (counter,
            // absorb, reflect) reports the frame it belongs to rather than its own small number, or
            // UIChallengeScore.Play would bounce the counter down and back up again.
            total_damage = score ?? damage.Sum(),
            attackees_info = attackees,
            extra_status = new Dictionary<string, object>(),
            cost_update = costUpdate,
            roles_data_update = new
            {
                role_update = roleUpdate,
                role_update_by_status = byStatus,
            },
        };
    }

    /// <summary>
    /// The typed absorb's payback, as its own perform command after the hit that fed it.
    ///
    /// 2006/2007 are HurtConvertToHp rows typed by the client's status icon (1012 physical, 1054
    /// magical): the matching hit still lands in full, and <c>case_params[2]</c> percent of it comes
    /// back as HP. PlayerBattle applies <c>roles_data_update</c> before the attack's playback, so a
    /// single battleAttackInfo can only ever show the net bar -- the tutorial's 「一旦攻击被吸收，
    /// 敌人的生命值就会回复」 needs the bar to drop first and rise afterwards. This appends a
    /// self-targeted, non-injurious cast (24008's <c>battle_at</c> script, the same generic director
    /// the client uses in quick mode) carrying only the positive diff; the client plays it as a
    /// second beat on the same polling list, so the heal number is green and the bar rises.
    /// </summary>
    private IReadOnlyList<object> AbsorbRecoveryHits(Unit caster,
        IReadOnlyList<Unit> victims, IReadOnlyList<int> damage,
        IReadOnlyList<bool> hits, IReadOnlyList<bool> guards, IReadOnlyList<bool> immunes,
        IReadOnlyList<bool> reflects, bool magic)
    {
        if (BattleTiming.SkillOf(AbsorbRecoverySkill) is not { } recovery) return [];
        var recoveryHits = new List<object>();
        for (var i = 0; i < victims.Count; i++)
        {
            var victim = victims[i];
            if (!hits[i] || guards[i] || immunes[i] || reflects[i] || damage[i] <= 0 ||
                !victim.Alive || !IsHostile(caster, victim)) continue;
            var rate = _statuses.AbsorbRate(victim.Order, magic);
            if (rate <= 0) continue;
            var before = victim.Hp;
            var heal = Math.Min(MaxHpOf(victim) - before,
                Math.Max(1, (int)Math.Round(damage[i] * rate / 100.0)));
            if (heal <= 0) continue;
            victim.Hp = before + heal;
            recoveryHits.Add(Hit(victim, [victim], [0], recovery, false, [false], [true], [false],
                [heal], [0], [0], [null], [false], [false], [false], EmptyRoleUpdate,
                false, false, null, null, mainSkill: false));
        }
        return recoveryHits;
    }

    /// <summary>
    /// 2169 is the grass's own nameless absorb passive: formula 1 (non-injurious), power 0, element 0,
    /// script <c>battle_at</c>. Its name text is empty, so the second beat plays the generic
    /// quick-mode director without drawing a skill banner -- 24008 also uses battle_at but carries
    /// the readable name 「10回合后，魔兽会认真起来！」, which surfaced over the monsters.
    /// </summary>
    private const int AbsorbRecoverySkill = 2169;

    private static readonly object EmptyRoleUpdate = new
    {
        role_update = new Dictionary<string, object>(),
        role_update_by_status = new Dictionary<string, object>(),
    };

    /// <summary>
    /// The point the client draws a group art around. FullMap ignores it, a single-target row uses the
    /// victim's own tile, and a circle/rectangle starts from the middle of the victims so one cast can
    /// cover a cluster instead of being anchored on whichever victim happened to sort first.
    /// </summary>
    private static object AimTile(IReadOnlyList<Unit> victims)
    {
        if (victims.Count == 0) return new { x = 0, y = 0 };
        if (victims.Count == 1) return TileOf(victims[0]);
        return new
        {
            x = (int)Math.Floor(victims.Average(victim => victim.X) + 0.5),
            y = (int)Math.Floor(victims.Average(victim => victim.Y) + 0.5),
        };
    }

    /// <summary>
    /// EnAtkType/EnDefType pick the pair: 0 is a physical hit measured against DEF, 1 an art
    /// measured against ADF. Both sides of the subtraction are the client's own derived stats, as the
    /// statuses on that unit leave them; the element multiplier is the victim's own row.
    /// </summary>
    private int DamageOf(Unit caster, Unit victim, BattleTiming.Skill skill, bool critical = false,
        bool rollVariance = true, int? attackOverride = null)
    {
        var attack = attackOverride ??
            (skill.AtkType == 1 ? Effective(caster, "Ats") : Effective(caster, "Str"));
        var resist = skill.DefType == 2 ? Effective(victim, "Adf") : Effective(victim, "Def");
        var element = BattleTiming.ElementPercent(victim.RoleId, skill.Element);
        // Ao's damage variance: ±(basic damage / 15), battle.py's PLAYER_DMG_RANDOM is the same
        // family (±5% on the attack term) for the same-game reference; the caller can pass 1 for
        // authored arithmetic. Fixed damage (1078) and DoT are deliberately outside this roll.
        var variance = DamageVarianceEnabled && rollVariance
            ? 1f + (float)((Rng.NextDouble() * 2 - 1) / 15.0)
            : 1f;
        var dealt = BattleDamage.Of(skill, attack, resist, element, critical, variance);
        var matchup = MatchupPercent(caster, victim, skill);
        if (matchup != 100)
            dealt = Math.Max(1, (int)MathF.Floor(dealt * matchup / 100f));
        // The status cases that scale a hit: 710/711 (attacker's element damage), 712/713 (victim's
        // element being-damaged), 1068/1069/1070 (skill type and own-HP conditions), 1071 (WEAK) and
        // 1080 (critical). The client's handlers expose every one of these numbers but never applies
        // them -- the server owns the whole hit -- so the sum lands here, in percent.
        var statusBonus = _statuses.ElementDamageRate(caster.Order, skill.Element) +
                          _statuses.ElementBeingDamagedRate(victim.Order, skill.Element) +
                          SkillTypeDamageBonus(caster, skill, matchup > 100, critical, rollVariance) +
                          WuxiangDamageBonus(caster);
        if (statusBonus != 0)
            dealt = Math.Max(1, (int)MathF.Floor(dealt * (100 + statusBonus) / 100f));
        // 火之刻/水之刻/...: RoleData.FireAdd..MirageAdd sits on the victim as a negative
        // percentage (add=false), so 所受X属性伤害减免N% is dealt * (100 + Add) / 100. Element 0
        // normal attacks use the attacker's own role element, the same element MatchupPercent reads.
        var reduction = ElementReductionPercent(victim, skill.Element > 0
            ? skill.Element
            : BattleTiming.RoleElement(caster.RoleId));
        if (reduction != 0)
            dealt = Math.Max(1, (int)MathF.Floor(dealt * Math.Clamp(100 + reduction, 1, 1000) / 100f));
        // RoleAttribute 24/25 and 26/27: the attacker's TotalDamage pair and the victim's
        // FinalAtkReduce pair. The reference applies the attacker's rate/point before rounding,
        // then scales by max(0, 100 - receiveRate)/100 and subtracts receivePoint.
        var totalRate = Effective(caster, "TotalDamageRate");
        var totalPoint = Effective(caster, "TotalDamagePoint");
        if (totalRate != 100 || totalPoint != 0)
            dealt = Math.Max(1, (int)MathF.Floor(dealt * totalRate / 100f + totalPoint));
        var reduceRate = Effective(victim, "FinalAtkReduceRate");
        var reducePoint = Effective(victim, "FinalAtkReducePoint");
        // ファインファイト (165321-3): a physical attack craft ignores N% of the victim's damage
        // reduction (FinalAtkReduce rate and point) before it is applied.
        if (skill.AtkType != 1 && ClientSkillType(skill.SubType) == 2 &&
            _fineFight.TryGetValue(caster.Order, out var fineFight) &&
            fineFight.IgnoreReductionPercent > 0)
        {
            var keep = Math.Max(0, 100 - fineFight.IgnoreReductionPercent);
            reduceRate = reduceRate * keep / 100;
            reducePoint = reducePoint * keep / 100;
        }
        // 統制 (Rufus 163871-3 / 163881-3): attack arts ignore 75% of the victim's damage reduction.
        if (ClientSkillType(skill.SubType) == 3 && _statuses.HasStatus(caster.Order, 11595))
        {
            reduceRate = reduceRate * 25 / 100;
            reducePoint = reducePoint * 25 / 100;
        }
        // 罗刹 / 黄金罗刹 (164671-3): attack crafts ignore 100% (golden: additional 50%) reduction.
        if (skill.AtkType != 1 && ClientSkillType(skill.SubType) == 2 && skill.Formula == 0 &&
            _statuses.HasStatus(caster.Order, 11634))
        {
            var ignore = _statuses.HasStatus(caster.Order, 11642) ? 150 : 100;
            var keep = Math.Max(0, 100 - ignore);
            reduceRate = reduceRate * keep / 100;
            reducePoint = reducePoint * keep / 100;
        }
        if (reduceRate != 0 || reducePoint != 0)
            dealt = Math.Max(1, (int)MathF.Floor(
                dealt * Math.Max(0, 100 - reduceRate) / 100f - reducePoint));
        // A training board with 同属性 restricts the player's attacks to the stage's element;
        // the check sits after the ordinary damage curve so every other bonus still applies first.
        if (!caster.Enemy && victim.Enemy && _cast.Rules?.SameElement is { } sameElement)
        {
            var attackElement = StageRules.AttackElement(skill, caster.RoleId);
            dealt = StageRules.ScaleSameElement(dealt, sameElement, attackElement,
                BattleTiming.RoleElement(victim.RoleId));
        }
        return dealt;
    }

    /// <summary>
    /// The conditional percentage rows a hit carries: 1068 by skill type (SkillDamageType +
    /// SkillType, MinValue..MaxValue), 1069/1070 by the caster's own HP ratio, 1071 while WEAK and
    /// 1080 on a critical. A deterministic caller (the auto picker) takes the range midpoint instead
    /// of rolling, so ranking cannot consume the shared RNG.
    /// </summary>
    private int SkillTypeDamageBonus(Unit caster, BattleTiming.Skill skill, bool overcoming,
        bool critical, bool roll)
    {
        var magic = skill.AtkType == 1;
        var actual = ClientSkillType(skill.SubType);
        var bonus = 0;
        foreach (var (damageType, wanted, min, max) in _statuses.SkillTypeDamageRates(caster.Order))
        {
            if (!DamageTypeMatches(damageType, magic) || !SkillTypeMatches(wanted, actual)) continue;
            bonus += max > min ? (roll ? Rng.Next(min, max + 1) : (min + max) / 2) : min;
        }
        if (_struggleResult.Contains(caster.Order) &&
            _struggle.TryGetValue(caster.Order, out var struggle) &&
            ClientSkillType(skill.SubType) == 2)
            bonus += struggle.ResultCraftDamage;
        if (_azureBlade.TryGetValue(caster.Order, out var azureBlade) &&
            ClientSkillType(skill.SubType) == 2 &&
            _baJianStacks.GetValueOrDefault(caster.Order) is var baJian && baJian > 0)
            bonus += baJian * azureBlade.BajianDamage;
        if (_ensemble.TryGetValue(caster.Order, out var ensemble) &&
            skill.SubType == 3 && skill.Element is >= 1 and <= 7 &&
            skill.Power >= BattleTiming.TopArtPower(skill.Element))
            bonus += ensemble.TopArtBonus;
        if (_thresholdDamage.TryGetValue(caster.Order, out var thresholdRules))
        {
            foreach (var rule in thresholdRules)
            {
                if (rule.SkillType != actual) continue;
                var metric = rule.Resource switch
                {
                    "Cp" => caster.Cp,
                    "EpPercent" => MaxEpOf(caster) > 0
                        ? caster.Ep * 100 / MaxEpOf(caster) : 0,
                    _ => 0,
                };
                foreach (var tier in rule.Tiers)
                {
                    if (tier.Max is not { } max || metric < max)
                    {
                        bonus += tier.Rate;
                        break;
                    }
                }
            }
        }
        var maxHp = MaxHpOf(caster);
        var hpPercent = maxHp > 0 ? caster.Hp * 100 / maxHp : 0;
        foreach (var (below, threshold, damageType, rate) in _statuses.HpDamageRates(caster.Order))
        {
            if (!DamageTypeMatches(damageType, magic)) continue;
            if (below ? hpPercent <= threshold : hpPercent >= threshold) bonus += rate;
        }
        if (overcoming) bonus += _statuses.OvercomingDamageRate(caster.Order);
        if (critical)
            bonus += _statuses.CriticalDamageRate(caster.Order) + Effective(caster, "CriticalExtra");
        // 白金: 「HP越少，攻击力越强」 with a printed maximum; linear in the missing-HP share.
        if (maxHp > 0)
            foreach (var effect in caster.Member.MasterQuartzEffects)
            {
                if (effect.Kind != MasterQuartzTables.EffectKind.LowHpDamage) continue;
                bonus += (int)MathF.Round(effect.Rate * (maxHp - caster.Hp) / (float)maxHp);
            }
        return bonus;
    }

    /// <summary>SkillDamageType: 0 Any, 1 Physical, 2 Magical.</summary>
    private static bool DamageTypeMatches(int damageType, bool magic) =>
        damageType == 0 || damageType == (magic ? 2 : 1);

    /// <summary>
    /// The client's SkillType enum, folded from EnSubType: 1 Attack (the common swing), 2 Craft
    /// (战技/S战技), 3 Art (魔法/支援魔法). SkillType rows use 0 Any, 4 AttackOrCraft, 5
    /// AttackOrArt, 6 CraftOrArt.
    /// </summary>
    private static int ClientSkillType(int subType) => subType switch
    {
        BattleTiming.SubTypeScraft or 2 => 2,
        3 or BattleTiming.SubTypeBattleAt => 3,
        _ => 1,
    };

    private static bool SkillTypeMatches(int wanted, int actual) => wanted switch
    {
        0 => true,
        1 => actual == 1,
        2 => actual == 2,
        3 => actual == 3,
        4 => actual is 1 or 2,
        5 => actual is 1 or 3,
        6 => actual is 2 or 3,
        _ => false,
    };

    /// <summary>
    /// Case 1078's immediate hit: params[0] is the caster's RoleAttribute id (1..14) and params[1]
    /// the multiplier in percent (5000 = ×50), so the reference's 爆雷符 is STR×50. The hit ignores
    /// DEF, element and damage-reduction statuses, and never drops below 1.
    /// </summary>
    private int FixedDamage(Unit caster, IReadOnlyList<int> parameters)
    {
        if (parameters.Count < 2 || parameters[1] == 0) return 0;
        var value = parameters[0] switch
        {
            1 => caster.Hp,
            2 => MaxHpOf(caster),
            3 => caster.Ep,
            4 => MaxEpOf(caster),
            5 => caster.Cp,
            6 => Effective(caster, "Str"),
            7 => Effective(caster, "Def"),
            8 => Effective(caster, "Ats"),
            9 => Effective(caster, "Adf"),
            10 => Effective(caster, "Spd"),
            11 => Effective(caster, "Mov"),
            12 => Effective(caster, "Dex"),
            13 => Effective(caster, "Agl"),
            14 => Effective(caster, "Rng"),
            _ => 0,
        };
        return value <= 0 ? 0 : Math.Max(1, (int)Math.Round(value * parameters[1] / 100.0));
    }

    /// <summary>
    /// One conversion family: the rate the unit carries (percent), applied to the damage just dealt
    /// or taken, rounded once and clamped into the pool. Returns true when a rate was present so the
    /// caller can push the caster's role_update even when the pool was already full.
    /// </summary>
    private bool ConvertPool(Unit unit, int attribute, int damage, params int[] cases)
    {
        var rate = _statuses.ConversionRate(unit.Order, cases);
        if (rate <= 0) return false;
        var maximum = attribute switch
        {
            AttrHp => MaxHpOf(unit),
            AttrCp => unit.MaxCp,
            _ => MaxEpOf(unit),
        };
        var current = attribute switch
        {
            AttrHp => unit.Hp,
            AttrCp => unit.Cp,
            _ => unit.Ep,
        };
        var amount = Math.Max(1, (int)Math.Round(damage * rate / 100.0));
        SetResource(unit, attribute, Math.Clamp(current + amount, 0, maximum));
        return true;
    }

    /// <summary>The arithmetic of <see cref="FixedDamage"/> without a battle, for tests.</summary>
    internal int FixedDamageForTest(int order, int attribute, int rate) =>
        FixedDamage(Of(order), [attribute, rate]);

    /// <summary>One hit's derived damage without the attack pipeline, for status-case tests.</summary>
    internal int DamageForTest(int casterOrder, int victimOrder, int skillId, bool critical = false) =>
        DamageOf(Of(casterOrder), Of(victimOrder), BattleTiming.SkillOf(skillId)!, critical,
            rollVariance: false);

    /// <summary>
    /// The element ring for a normal attack (skill element 0) uses the attacker's own role element;
    /// an elemental skill already carries its element in the row, and its victim-side multiplier is
    /// the element_effect table, so the ring is neutral for it.
    /// </summary>
    private static int MatchupPercent(Unit attacker, Unit victim, BattleTiming.Skill skill) =>
        skill.Element == 0
            ? BattleDamage.MatchupPercent(
                BattleTiming.RoleElement(attacker.RoleId),
                BattleTiming.RoleElement(victim.RoleId))
            : 100;

    private static readonly string[] ElementAddAttributes =
    [
        "", "EarthAdd", "WaterAdd", "FireAdd", "WindAdd", "TimeAdd", "SpaceAdd", "MirageAdd",
    ];

    /// <summary>
    /// The victim's composed elemental reduction for one element, in percent. 指挥 skills such as
    /// 艾丝蒂尔's 火之刻 write FireAdd through status 8603 with add=false, so 5% reduction is -5
    /// and the damage formula multiplies by 95/100.
    /// </summary>
    private int ElementReductionPercent(Unit victim, int element)
    {
        if (element is < 1 or > 7) return 0;
        var attribute = ElementAddAttributes[element];
        var baseValue = BattleTiming.Limits.DefaultOf(attribute) ?? 0;
        var total = 0f;
        foreach (var entry in _statuses.AttrEffects(victim.Order))
        {
            if (entry.Attr!.Attribute != attribute) continue;
            if (entry.Attr.DeltaOf(entry.CaseParams, baseValue) is float delta) total += delta;
        }
        total += _statuses.AllElementAddPercent(victim.Order);
        return (int)MathF.Floor(total);
    }

    /// <summary>
    /// What the attribute is worth with the unit's own statuses counted. Both sides of a damage
    /// subtraction read this, so the number the panel is handed and the number the fight spends are the
    /// same one -- RoleAttributes.Compose is where the client's caps, rounding and floors live.
    /// </summary>
    private int Effective(Unit unit, string attribute)
    {
        var value = Composed(unit, attribute) ?? 0;
        if (attribute == "Agl" && _wuxiang.TryGetValue(unit.Order, out var rule) &&
            _wuxiangStacks.GetValueOrDefault(unit.Order) is var stacks && stacks > 0)
        {
            var baseValue = RoleAttributes.BaseOf(unit.Stats, "Agl") ?? 0;
            value += (int)MathF.Ceiling(baseValue * rule.AglPerStack * stacks / 100f);
        }
        if (_struggleResult.Contains(unit.Order) && _struggle.TryGetValue(unit.Order, out var struggle))
        {
            if (attribute == "HitExtraRate") value += struggle.ResultHit;
            else if (attribute == "MissExtraRate") value += struggle.ResultEvade;
        }
        return value;
    }

    /// <summary>
    /// The ceiling a pool is measured against, with the statuses' own MaxHp/MaxEp writes included.
    /// The client's RoleData.MaxHp is the same composed number (role_update_by_status carries it),
    /// so clamping heals/DoT to the bare row value would make the bar and the fight disagree.
    /// </summary>
    private int MaxHpOf(Unit unit) => Effective(unit, "MaxHp");
    private int MaxEpOf(Unit unit) => Effective(unit, "MaxEp");

    /// <summary>
    /// The immediate movement a GainHp/LoseHp/GainEp/LoseEp/GainCp/LoseCp status owes the victim.
    /// The status row's merged case params carry the value type and amount; a dead unit is not
    /// revived by a resource gain (that is Resurrect's job), so it is skipped.
    /// </summary>
    private void ApplyResourceCase(Unit unit, BattleTiming.Status status, int index,
        int[] diffs, int[] diffsEp, int[] diffsCp)
    {
        if (!unit.Alive) return;
        var sign = BattleStatuses.ResourceSign(status.Case);
        switch (status.Case)
        {
            case BattleStatuses.Case.GainHp:
            case BattleStatuses.Case.LoseHp:
                var maxHp = MaxHpOf(unit);
                var hp = BattleStatuses.ResourceValue(unit.Hp, maxHp, status.Params, sign);
                var gained = hp - unit.Hp;
                // 714/715 Increase/DecreaseGainHp and 1066/1067 Increase/DecreaseSkillHealingAmount
                // scale the healing actually received; a loss is not a heal and keeps its raw size.
                var rate = _statuses.HealRate(unit.Order) + _statuses.SkillHealRate(unit.Order);
                if (gained > 0 && rate != 0)
                    hp = Math.Clamp(unit.Hp + (int)MathF.Floor(gained * (100 + rate) / 100f),
                        0, maxHp);
                diffs[index] += hp - unit.Hp;
                unit.Hp = hp;
                break;
            case BattleStatuses.Case.GainEp:
            case BattleStatuses.Case.LoseEp:
                var ep = BattleStatuses.ResourceValue(unit.Ep, MaxEpOf(unit), status.Params, sign);
                diffsEp[index] += ep - unit.Ep;
                unit.Ep = ep;
                break;
            case BattleStatuses.Case.GainCp:
            case BattleStatuses.Case.LoseCp:
                var cp = BattleStatuses.ResourceValue(unit.Cp, unit.MaxCp, status.Params, sign);
                diffsCp[index] += cp - unit.Cp;
                unit.Cp = cp;
                break;
        }
    }

    /// <summary>
    /// StatusCase.Resurrect (538): the six case parameters are HP/EP/CP type+value pairs
    /// (Game.Player.Status.Case.Resurrect). The client's DamageArgs.IsResurrect turns the dead
    /// defender back into a team member and TimeLineCtrl.Resurrect re-enters it at tarry 20, so the
    /// server restores the pools and puts it back on the queue at the same delay. Returns the HP it
    /// came back with -- the positive floating number.
    /// </summary>
    private int Revive(Unit unit, IReadOnlyList<int> parameters)
    {
        var maxHp = MaxHpOf(unit);
        var maxEp = MaxEpOf(unit);
        unit.Hp = Math.Clamp(ReviveValue(parameters, 0, maxHp), 1, maxHp);
        unit.Ep = Math.Clamp(ReviveValue(parameters, 2, maxEp), 0, maxEp);
        unit.Cp = Math.Clamp(ReviveValue(parameters, 4, unit.MaxCp), 0, unit.MaxCp);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        _timeline.Resurrect(unit.Order,
            BattleTiming.CalcDelay(20f, Effective(unit, "Spd")));
        return unit.Hp;
    }

    /// <summary>
    /// 极光之雨's 「最大CP时完全回复」: at max CP its Resurrect row's HP pair becomes 100%, for
    /// both a dead ally (revive full) and a living ally (heal to full).
    /// </summary>
    private static IReadOnlyList<int> ResurrectParamsFor(BattleTiming.Skill cast, Unit source,
        BattleTiming.Status status)
    {
        if (!cast.MaxCpFullHeal || !source.CastAtMaxCp || status.Params.Count < 2)
            return status.Params;
        var parameters = status.Params.ToArray();
        parameters[0] = 2;
        parameters[1] = 100;
        return parameters;
    }

    /// <summary>Resurrect.GetCaseParam: 1/3 are flat values, 2/4 are shares of the maximum.</summary>
    private static int ReviveValue(IReadOnlyList<int> parameters, int at, int maximum)
    {
        if (at + 1 >= parameters.Count) return 0;
        var type = parameters[at];
        var value = parameters[at + 1];
        return type is 2 or 4 ? (int)MathF.Floor(maximum * value / 100f) : value;
    }

    /// <summary>The hit chance one unit has against another, with statuses already composed.</summary>
    internal float HitChanceOf(int attackerOrder, int defenderOrder, int skillId = 0) =>
        HitChance(Of(attackerOrder), Of(defenderOrder), BattleTiming.SkillOf(skillId));

    private float HitChance(Unit attacker, Unit defender, BattleTiming.Skill? skill = null)
    {
        var chance = BattleTiming.HitChancePercent(
            Effective(attacker, "Dex"), Effective(attacker, "Hit"),
            Effective(attacker, "HitExtraRate"), Effective(defender, "Agl"),
            Effective(defender, "Miss"), Effective(defender, "MissExtraRate"),
            _statuses.ParamOf(attacker.Order, BattleStatuses.Case.Blind, 1));
        // R_DesignSkillRow._hit: the row's own accuracy bonus. Ordinary attacks/crafts carry 0 and
        // keep the DEX/AGL roll; every S-craft row carries 100 (a few 250), which clamps the chance
        // to 100 -- the design's way of saying 「强制命中」. Without this the S BREAK was rolled like
        // a plain swing, and a miss handed the defender its 反击 row: the enemy took no damage while
        // the party lost HP, which read as the S-craft hitting its own side.
        return skill is null || skill.Hit == 0f
            ? chance
            : Math.Clamp(chance + skill.Hit, 10f, 100f);
    }

    private bool RollHit(Unit attacker, Unit defender, BattleTiming.Skill? skill = null) =>
        HitRng.NextDouble() * 100 < HitChance(attacker, defender, skill);

    /// <summary>
    /// The composed value, or null when RoleData cannot hold the attribute at all -- a number invented
    /// for one of those would be the only truth the panel ever sees.
    /// </summary>
    private int? Composed(Unit unit, string attribute) =>
        RoleAttributes.Compose(unit.Stats, attribute, _statuses.AttrEffects(unit.Order));

    /// <summary>
    /// Whom a cast reaches, in the client's own area language: Single is one victim, FullMap is the
    /// whole side, and a Circle is the cluster inside its radius around an anchor. The anchor is the
    /// candidate tile covering the most opponents, so a group craft aimed at a cluster hits that
    /// cluster rather than whichever victim happened to sort first. The tutorial's 斧枪冲击 is
    /// exactly this case: the four mosquitoes stand inside Circle0 of each other and the slime does
    /// not.
    /// </summary>
    private List<Unit> TargetsOf(Unit caster, BattleTiming.Skill skill,
        IReadOnlyList<int>? targetOrders = null, int? targetX = null, int? targetY = null)
    {
        var pool = TargetPool(caster, skill);
        if (pool.Count == 0) return pool;

        var pointPick = skill.SelectMap && targetX is not null && targetY is not null;
        var hasPick = targetOrders is { Count: > 0 } || pointPick;
        // The client centres a unit-targeted area on the unit under the cursor
        // (AreaFollowUnitHandler -> CurrTile.Data.Unit), not on the first order the area happened
        // to collect. targetOrders is the whole victim set, so anchoring on its first entry could
        // rotate a line away from the clicked foe and hit a different set -- the live 激光弹·改/
        // 光束斩剑·改 report. The payload's point names that clicked tile.
        var clicked = UnitAt(targetX, targetY);
        if (clicked is not null && !pool.Any(unit => unit.Order == clicked.Order)) clicked = null;
        var picked = clicked ?? (targetOrders is { Count: > 0 }
            ? pool.FirstOrDefault(unit => targetOrders.Contains(unit.Order + 1))
            : null);

        // The select side names the caster, while the cast side names the enemies the circle
        // reaches (雷光击). The area is therefore centred on the caster, never on the picked enemy,
        // and the caster does not have to walk into range: the area itself already spans it.
        if (skill.SelectsSelf)
        {
            if (skill.Area == BattleTiming.AreaSingle)
            {
                if (pool.FirstOrDefault(unit => unit.Order == caster.Order) is { } self) return [self];
                if (picked is not null) return [picked];
                return pool.Take(1).ToList();
            }
            if (skill.Area == 0) return pool;
            // GetAreaFocusTile hands a self-selected skill the caster's own tile; the circle or
            // rectangle is then measured from there by the client's MapArea classes.
            return pool.Where(unit => AreaHits(caster, skill.Area, caster.X, caster.Y, unit)).ToList();
        }

        if (skill.Area == BattleTiming.AreaSingle)
        {
            // A client pick is exact: do not silently substitute a nearer target. A scripted/AI beat
            // has no pick and keeps the first-target rule.
            var victim = picked;
            if (victim is null && pointPick && targetX is { } px && targetY is { } py)
                victim = pool.OrderBy(unit => Distance(unit, px, py)).FirstOrDefault();
            // A same-side heal with no pick goes to the ally who needs it most, not to the caster by
            // board order. Attacks keep the first-target rule.
            if (victim is null && !hasPick)
                victim = skill.Formula != 0
                    ? pool.OrderBy(unit => (float)unit.Hp / Math.Max(1, MaxHpOf(unit))).FirstOrDefault()
                    : HostileOf(skill)
                        ? VisibleOnly(pool.Where(unit => IsHostile(caster, unit)).ToList()).FirstOrDefault()
                        : pool[0];
            // A picked victim is never re-checked against invisibility here: if it goes invisible
            // during a chant, the stored target is still hit when the art releases. Selection-time
            // lock-on filtering happens in ManualPickIsHidden / the AI target pickers.
            return victim is null || hasPick && !TargetAllowed(caster, skill, victim)
                ? [] : [victim];
        }
        if (skill.Area == 0) return pool;

        // A select-map art names the tile the client drew the circle around; its victims may sit
        // farther from the caster than the cast range, so the anchor is the tile, not a unit.
        if (skill.SelectMap && targetX is { } x && targetY is { } y)
            return pool.Where(unit => AreaHits(caster, skill.Area, x, y, unit)).ToList();

        var anchor = picked;
        if (anchor is null)
        {
            anchor = pool[0];
            var best = -1;
            foreach (var candidate in pool)
            {
                var covered = pool.Count(unit =>
                    AreaHits(caster, skill.Area, candidate.X, candidate.Y, unit));
                if (covered <= best) continue;
                anchor = candidate;
                best = covered;
            }
        }
        // A picked unit anchor must be inside the skill's own reach; the area around it may then
        // include units that are farther from the caster, which is how the client draws a circle.
        if (hasPick && !TargetAllowed(caster, skill, anchor)) return [];
        return pool.Where(unit => AreaHits(caster, skill.Area, anchor.X, anchor.Y, unit)).ToList();
    }

    /// <summary>
    /// Whether one of the candidate's body cells falls inside the skill's area, the way
    /// MapAreaBase.Contains(BattleUnit) walks LocalLoctions. The anchor is the point the client
    /// centres the shape on: the selected tile, the picked unit's tile, or the caster's own tile.
    /// </summary>
    private static bool AreaHits(Unit caster, int area, int anchorX, int anchorY, Unit candidate)
    {
        foreach (var (x, y) in BodyCells(candidate))
            if (BattleGrid.AreaContains(area, caster.X, caster.Y, anchorX, anchorY, x, y))
                return true;
        return false;
    }

    /// <summary>
    /// The live taunter this unit must attack, or null. The status keeps its source order, but only
    /// a source still standing on the opposing side can be named; the target pool and the skill
    /// restriction both read this so they cannot disagree.
    /// </summary>
    private Unit? Taunter(Unit caster) =>
        _statuses.TaunterOf(caster.Order) is int order
            ? _units.FirstOrDefault(unit => unit.Order == order && unit.Alive && IsEnemyOf(caster, unit))
            : null;

    /// <summary>Hidden by case 1049. The client removes these from unit-select enemy lists.</summary>
    private bool IsInvisible(Unit unit) =>
        _statuses.HasCase(unit.Order, BattleStatuses.Case.Invisible);

    /// <summary>
    /// A non-map skill whose cursor names the enemy side is a lock-on pick: the client's
    /// SelectUnit.FilterSelectUnits removes invisible enemies from exactly this list. Select-map
    /// rows and self/ally picks are area or support casts and keep every unit.
    /// </summary>
    private static bool IsUnitLockOn(BattleTiming.Skill skill) =>
        !skill.SelectMap &&
        (skill.SelectTargets & (BattleTiming.TargetEnemyTeam |
            BattleTiming.TargetEnemyTeamSubstitute)) != 0;

    /// <summary>
    /// Invisible units are hidden from AI: they are removed from the candidate pool, never used as
    /// a fallback. With no visible target an AI beat waits instead of swinging at empty air.
    /// </summary>
    private List<Unit> VisibleOnly(List<Unit> pool) =>
        pool.Where(unit => !IsInvisible(unit)).ToList();

    /// <summary>
    /// The hostile units an AI or auto-pick may name: only visible ones. A hidden unit is invisible
    /// to the AI even when every opponent is hidden (AI then waits).
    /// </summary>
    private List<Unit> AiHostileTargets(Unit caster, BattleTiming.Skill skill) =>
        VisibleOnly(TargetPool(caster, skill)
            .Where(target => target.Alive && IsHostile(caster, target)).ToList());

    /// <summary>
    /// Whether a client-supplied target names an invisible enemy on a lock-on skill. The client
    /// never offers one (SelectUnit filters it), so such a stale/forged pick is refused before the
    /// turn is spent; area casts still resolve their full area after a valid anchor.
    /// </summary>
    private bool ManualPickIsHidden(Unit caster, BattleTiming.Skill skill,
        IReadOnlyList<int>? targetOrders, int? targetX, int? targetY)
    {
        if (!IsUnitLockOn(skill)) return false;
        var clicked = UnitAt(targetX, targetY);
        var primary = clicked ?? (targetOrders is { Count: > 0 }
            ? _units.FirstOrDefault(unit => unit.Order == targetOrders[0] - 1)
            : null);
        return primary is not null && primary.Alive && IsHostile(caster, primary) &&
               IsInvisible(primary);
    }

    /// <summary>
    /// Every unit the skill's cast side may name. A skill_target row names its side through
    /// role_target rows (SkillTarget bits): self, own team, enemy team, and the death/substitute
    /// variants. The old code only ever returned foes, which is why a self buff or an ally heal
    /// landed on the enemy.
    /// </summary>
    private List<Unit> TargetPool(Unit caster, BattleTiming.Skill skill)
    {
        var flags = CastSideOf(skill);

        // A taunt overrides the wheel: the taunted unit can only name its taunter while that unit is
        // still alive and on the opposing side.
        if ((flags & (BattleTiming.TargetEnemyTeam | BattleTiming.TargetEnemyTeamSubstitute)) != 0 &&
            Taunter(caster) is { } taunter)
        {
            return [taunter];
        }

        // A beaten unit may only be named when the row can bring it back, and never on the enemy
        // side: the client destroys an enemy's BattleUnit after its death animation
        // (DeathBehaviour.DoCancelInvoke -> BattleUnitManager.DestroyUnit), so the next
        // attackees_info entry for that order resolves GetUnit to null and DamageArgs.IsResurrect
        // dereferences it -- the live chapter-4 freeze, where a statue's team art (时间驱动/圣灵之息)
        // kept naming a mob the party had already killed. Player dolls stay in the manager
        // (PlayDead), so a revive may still name them.
        var includeDead = (flags & (BattleTiming.TargetSelfDeath |
            BattleTiming.TargetSelfTeamDeaths |
            BattleTiming.TargetSelfTeamDeathSubstitute)) != 0 &&
            skill.Statuses.Any(status => status.Case == BattleStatuses.Case.Resurrect);
        var wantSelf = (flags & (BattleTiming.TargetSelf | BattleTiming.TargetSelfDeath)) != 0;
        var wantTeam = (flags & (BattleTiming.TargetSelfTeam |
            BattleTiming.TargetSelfTeamDeaths |
            BattleTiming.TargetSelfTeamSubstitute |
            BattleTiming.TargetSelfTeamDeathSubstitute)) != 0;
        var wantEnemy = (flags & (BattleTiming.TargetEnemyTeam |
            BattleTiming.TargetEnemyTeamSubstitute)) != 0;
        bool Reaches(Unit unit) => unit.Alive || includeDead && !unit.Enemy;

        var pool = new List<Unit>();
        // A chaotic caster's faction relation is Opponent for every other unit, which also means its
        // SelfTeam rows (heals, ally buffs) can name nobody -- SkillTargetUtil checks the same flag.
        var chaos = _statuses.HasCase(caster.Order, BattleStatuses.Case.Chaos);
        if (wantEnemy)
            pool.AddRange(chaos
                ? _units.Where(unit => unit.Order != caster.Order && Reaches(unit))
                : _units.Where(unit => IsEnemyOf(caster, unit) && Reaches(unit)));
        if (wantSelf && (includeDead || caster.Alive))
            pool.Add(caster);
        if (wantTeam && !chaos)
            pool.AddRange(_units.Where(unit => unit.Order != caster.Order &&
                !IsEnemyOf(caster, unit) && Reaches(unit)));
        // An empty or unrecognised side is still an attack: keep the old enemy-team fallback rather
        // than turning a row the export did not name into a skill that silently does nothing.
        if (pool.Count == 0 && !wantSelf && !wantTeam)
            pool.AddRange(_units.Where(unit => IsEnemyOf(caster, unit) && Reaches(unit)));
        // A self/ally row defaults to the caster when nobody picks a unit: the client draws the
        // cursor on the caster for Self, and `SelfTeam` is the extra choice, not the default. Board
        // order would otherwise hand the buff to the first ally.
        return pool.DistinctBy(unit => unit.Order)
            .OrderBy(unit => unit.Order == caster.Order ? -1 : unit.Order)
            .ToList();
    }

    /// <summary>
    /// A same-side target needs no reach; an enemy target still uses RNG + MOV. An S-craft is cast
    /// from the tile the unit already stands on -- the client's S BREAK never walks the caster to a
    /// target -- so its row's range is not used to reject the picked foe.
    /// </summary>
    private bool TargetAllowed(Unit caster, BattleTiming.Skill skill, Unit target) =>
        !IsHostile(caster, target) ||
        skill.SubType == BattleTiming.SubTypeScraft ||
        InReach(caster, skill, target);

    /// <summary>
    /// After ResolveMove has placed the body, the remaining check is the skill's own attack range
    /// only. Adding MOV here a second time would let a group art anchor a tile the unit cannot
    /// actually attack from.
    /// </summary>
    private bool InReach(Unit caster, BattleTiming.Skill skill, Unit target) =>
        BattleGrid.WithinRange(BodyDistance(caster, target),
            BattleGrid.AttackRange(skill.AttackRange(Effective(caster, "Rng"))));

    /// <summary>
    /// The tile the caster must stand on before the cast. A select-map skill names a ground tile
    /// (Nahat's 斧枪冲击 is Circle0 around the cursor); a unit-target skill names the victim and the
    /// caster moves until the victim is inside the skill's attack range. Null means no free tile can
    /// satisfy that range, so the action is rejected instead of played from the old body position.
    /// </summary>
    private (int X, int Y)? ResolveMove(Unit caster, BattleTiming.Skill skill,
        IReadOnlyList<int>? targetOrders, int? targetX, int? targetY)
    {
        // The S BREAK is performed in place. The client's SBreakState only picks the scraft row and
        // never asks for a move, so the server must not walk the caster before the cut-in.
        if (skill.SubType == BattleTiming.SubTypeScraft) return (caster.X, caster.Y);

        // The select side is the cursor. A self-selected craft (Joshua's 雷光击, most self buffs)
        // names the caster, so the body must not move even when the cast side is EnemyTeam.
        if (skill.SelectsSelf) return (caster.X, caster.Y);

        // A same-side pick (a heal or buff naming the caster's team) is cast from where the unit
        // stands; the client's SelectUnit does not ask it to walk into the ally's tile.
        if (skill.SelectsSameSide) return (caster.X, caster.Y);

        var pool = TargetPool(caster, skill);
        Unit? target = null;
        // The cursor point names the unit the player clicked; the area list may start with a
        // different victim. Walking toward targetOrders[0] would move the caster for the wrong foe
        // even when the area itself is anchored correctly.
        if (!skill.SelectMap && UnitAt(targetX, targetY) is { } clicked &&
            pool.Any(unit => unit.Order == clicked.Order))
        {
            target = clicked;
        }
        else if (targetOrders is { Count: > 0 })
        {
            target = _units.FirstOrDefault(unit => unit.Order == targetOrders[0] - 1);
            if (target is null || !pool.Any(unit => unit.Order == target.Order)) return null;
        }

        var hasPoint = skill.SelectMap && targetX is not null && targetY is not null;
        if (!hasPoint && target is null) return (caster.X, caster.Y);
        var aimX = hasPoint ? targetX!.Value : target!.X;
        var aimY = hasPoint ? targetY!.Value : target!.Y;
        // BattleUnit.CurrRng + MapUtil.AttackRange: a plain attack uses the role's own RNG, and a
        // design range of 1 also covers the diagonal neighbours. Nothing here forces a melee swing
        // to stand next to the victim; the client allows the same reach.
        var attackRange = BattleGrid.AttackRange(
            skill.AttackRange(Effective(caster, "Rng")));
        var moveRange = Effective(caster, "Mov");
        // A unit target is measured body-to-body, exactly like the client's RoleDeployment.GetDistance:
        // a 3x3 boss's centre-adjacent tiles are inside its footprint, so a centre-only check makes
        // every melee craft unreachable while a ranged one still works. The caster's own footprint
        // counts too: a body-Three attacker's centre is always two tiles from a single-cell victim
        // once its 3x3 stands adjacent, so measuring from the centre left the giant bat with no legal
        // tile and it only ever moved (序章战斗5, the taunted bat).
        // A select-map craft centres its area on the clicked tile, not on the caster. The client
        // offers the whole movement overlay for a range-0 row (SelectMap.GetRngZeroAnser), so the
        // click may be an empty tile the caster must walk onto, or the victim's own tile when the
        // row has range. If no tile satisfies the row's range exactly (the victim tile is blocked,
        // or the click is just past the server's MOV), fall back to the closest reachable tile:
        // the committed craft must still move and cast from there instead of turning into a walk.
        if (hasPoint && skill.SelectMap)
        {
            var pointMove = BattleGrid.AttackDestination(
                caster.X, caster.Y, aimX, aimY, moveRange, attackRange,
                (x, y) => BlockedByUnit(caster, x, y));
            return pointMove ?? BattleGrid.NearestReachable(
                caster.X, caster.Y, aimX, aimY, moveRange,
                (x, y) => BlockedByUnit(caster, x, y));
        }
        Func<int, int, double>? distanceToTarget = target is not null && !hasPoint
            ? (x, y) => BodyDistanceAt(caster.RoleId, x, y, target)
            : null;
        return BattleGrid.AttackDestination(
            caster.X, caster.Y, aimX, aimY, moveRange, attackRange,
            (x, y) => BlockedByUnit(caster, x, y), distanceToTarget);
    }

    /// <summary>
    /// One step toward the foe, using the manual move's own frames: the tile inside MOV that leaves
    /// the unit closest to it. The turn ends there, so a melee card closes the distance instead of
    /// standing still or swinging out of range.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Advance(Unit unit, Unit foe)
    {
        var step = BattleGrid.Reachable(unit.X, unit.Y, Effective(unit, "Mov"),
                (x, y) => BlockedByUnit(unit, x, y))
            .Where(tile => tile.X != unit.X || tile.Y != unit.Y)
            .OrderBy(tile => DistanceToBody(foe, tile.X, tile.Y))
            .Select(tile => ((int X, int Y)?)tile)
            .FirstOrDefault();
        return step is { } tile ? PlayMove(tile.X, tile.Y) : SkipTurn();
    }

    /// <summary>
    /// The unit a point-named cast landed on, expressed as the 1-based order list the cast pipeline
    /// reads. Null when the row is select-map (the point is a ground tile) or no unit stands there.
    /// </summary>
    private IReadOnlyList<int>? PickAt(int? x, int? y, BattleTiming.Skill skill)
    {
        if (skill.SelectMap) return null;
        var atPoint = UnitAt(x, y);
        return atPoint is null ? null : [atPoint.Order + 1];
    }

    /// <summary>The victim a manual pick named, by order first and by tile second.</summary>
    private Unit? NearestPickedFoe(Unit caster, IReadOnlyList<int>? targetOrders, int? targetX, int? targetY)
    {
        if (targetOrders is { Count: > 0 })
            return _units.FirstOrDefault(unit => unit.Alive && unit.Order == targetOrders[0] - 1);
        if (targetX is null || targetY is null) return null;
        return _units.FirstOrDefault(unit => unit.Alive && IsHostile(caster, unit) &&
            unit.X == targetX && unit.Y == targetY);
    }

    /// <summary>
    /// A destination is blocked when the mover's own footprint cannot stand there:
    /// BattleMovableCtrl.IsMovable walks every LocalLoctions cell at the destination and rejects an
    /// occupied or off-board one. Checking only the centre cell let a body-Three unit slide its 3x3
    /// onto another unit's tile.
    ///
    /// "Occupied" is the client's board, not the server's casualty list: see <see cref="OnBoard"/>.
    /// </summary>
    private bool BlockedByUnit(Unit mover, int x, int y) =>
        BodyCells(mover.RoleId, x, y).Any(cell =>
            !BattleGrid.InBounds(cell.X, cell.Y) ||
            _units.Any(other => other.Order != mover.Order && OnBoard(other) &&
                Occupies(other, cell.X, cell.Y)));

    /// <summary>
    /// Whether a unit still stands on the client's board, which is what MapData.Movable encodes.
    /// A fallen ENEMY leaves the board -- DeathPerformCmd.UpdateDeathData PickUnitFromMap's every
    /// Enemy-team casualty -- so its tiles go back to walkable. A fallen PARTY member stays as a
    /// corpse on its tile and keeps blocking it. Counting Alive alone made the server walk through
    /// a dead party member's tile (test_61's 缇欧) and disagree with the pathing the client drew.
    /// </summary>
    private static bool OnBoard(Unit unit) => unit.Alive || !unit.Enemy;

    /// <summary>Test seam for the board model above; see BattleMovementTests.</summary>
    internal bool BlockedForTest(int moverOrder, int x, int y) =>
        BlockedByUnit(Of(moverOrder), x, y);

    /// <summary>The unit whose footprint covers a clicked tile, or null. The client's unit-target
    /// area follows CurrTile.Data.Unit, so this is the anchor the click committed to.</summary>
    private Unit? UnitAt(int? x, int? y) =>
        x is { } px && y is { } py
            ? _units.FirstOrDefault(unit => unit.Alive &&
                BodyCells(unit).Any(cell => cell.X == px && cell.Y == py))
            : null;

    /// <summary>The cell(s) a unit's footprint occupies; a body-Three unit owns its 3x3.</summary>
    private static IEnumerable<(int X, int Y)> BodyCells(Unit unit) =>
        BattleTiming.Footprint(unit.RoleId, unit.X, unit.Y);

    private static IEnumerable<(int X, int Y)> BodyCells(int roleId, int x, int y) =>
        BattleTiming.Footprint(roleId, x, y);

    /// <summary>
    /// The minimum distance from a tile to any cell of the unit's footprint. A body-Three unit
    /// (design_role.size 1) owns its 3x3; everything else is its centre cell.
    /// </summary>
    private static double DistanceToBody(Unit unit, int x, int y)
    {
        var best = double.MaxValue;
        foreach (var (bx, by) in BodyCells(unit))
            best = Math.Min(best, BattleGrid.Distance(x, y, bx, by));
        return best;
    }

    /// <summary>The body-to-body distance between a candidate stand tile and the target's footprint.</summary>
    private static double BodyDistanceAt(int roleId, int x, int y, Unit target)
    {
        var best = double.MaxValue;
        foreach (var (ax, ay) in BodyCells(roleId, x, y))
            foreach (var (bx, by) in BodyCells(target))
                best = Math.Min(best, BattleGrid.Distance(ax, ay, bx, by));
        return best;
    }

    /// <summary>
    /// RoleDeployment.GetDistance, the client's own body-to-body range: the minimum distance between
    /// any attacker cell and any target cell. A centre-only subtraction made a 3x3 boss's every
    /// adjacent tile look occupied at range 1.
    /// </summary>
    private static double BodyDistance(Unit a, Unit b)
    {
        var best = double.MaxValue;
        foreach (var (ax, ay) in BodyCells(a))
            foreach (var (bx, by) in BodyCells(b))
                best = Math.Min(best, BattleGrid.Distance(ax, ay, bx, by));
        return best;
    }

    /// <summary>
    /// A body-Three unit occupies the 3x3 cell its center names (design_role.size); every other
    /// unit is one tile. The old collision check compared only centers, so a large enemy could be
    /// walked through with a diagonal step.
    /// </summary>
    private static bool Occupies(Unit unit, int x, int y) =>
        BattleTiming.Footprint(unit.RoleId, unit.X, unit.Y).Contains((x, y));

    /// <summary>The client did not commit the action: reopen the command wheel without spending the turn.</summary>
    private static IReadOnlyList<SyncChannels.Reply> RejectAction() =>
        [new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CRequestAction, SintArgs: [0])];

    /// <summary>
    /// The restore half of the AT bonus, paid when 109 opens the turn. It returns the one
    /// BattleAttackInfo 211 carries: the absolute values land through roles_data_update, the diffs
    /// make the floating +N, and status 901-906 adds the small AT-bonus effect. The same
    /// slot is then skipped by BeginTurn so the action -- or an S BREAK on the same slot -- cannot
    /// heal a second time.
    /// </summary>
    private object? ApplyAtBonusAtTurnStart(Unit unit)
    {
        var bonus = _atBonus.Head;
        if (!bonus.IsRestore || bonus.Num <= 0) return null;
        var slot = _atBonus.TurnSlots;
        if (_atBonusRestored == slot) return null;

        var attribute = bonus.Icon switch
        {
            AtBonusIconHp => AttrHp,
            AtBonusIconCp => AttrCp,
            AtBonusIconEp => AttrEp,
            _ => 0,
        };
        if (attribute == 0) return null;
        _atBonusRestored = slot;

        var maximum = attribute switch
        {
            AttrHp => MaxHpOf(unit),
            AttrCp => unit.MaxCp,
            _ => MaxEpOf(unit),
        };
        var current = attribute switch
        {
            AttrHp => unit.Hp,
            AttrCp => unit.Cp,
            _ => unit.Ep,
        };
        var amount = AtBonusAmount(attribute, bonus, maximum);
        var value = Math.Clamp(current + amount, 0, maximum);
        var delta = value - current;
        SetResource(unit, attribute, value);

        var statusId = (attribute, bonus.Num) switch
        {
            (AttrHp, >= 50) => 902,
            (AttrHp, _) => 901,
            (AttrEp, >= 50) => 904,
            (AttrEp, _) => 903,
            (AttrCp, >= 50) => 906,
            _ => 905,
        };
        var paramsJson = new[] { attribute == AttrCp ? 1 : 2, bonus.Num, 0, 0, 0, 0 };
        object[] statuses = unit.Enemy
            ? []
            : [new { status_change = 1, status = new
                {
                    id = statusId,
                    case_params = paramsJson,
                    tick_counter = 0,
                    event_counter = 0,
                } }];
        var attackee = new Dictionary<string, object?>
        {
            ["is_hit"] = true,
            ["show_hp_diff"] = attribute == AttrHp && delta != 0,
            ["diff_hp"] = attribute == AttrHp ? delta : 0,
            ["show_ep_diff"] = attribute == AttrEp && delta != 0,
            ["diff_ep"] = attribute == AttrEp ? delta : 0,
            ["show_cp_diff"] = attribute == AttrCp && delta != 0,
            ["diff_cp"] = attribute == AttrCp ? delta : 0,
            ["status"] = statuses,
        };
        var roleUpdate = new Dictionary<string, object>
        {
            [unit.Order.ToString()] = new { hp = unit.Hp, ep = unit.Ep, cp = unit.Cp },
        };
        // AttackPerformCmd.OnDataUpdate applies cost_update, refreshes the HUD, and only then
        // applies roles_data_update (AttackPerformCmd.cs:30-32). A CP restore that rode only
        // roles_data_update was written after the one Refresh(), so the CP bar never moved --
        // the reported AT-bonus CP bug. The restore rides cost_update too, which is the field the
        // HUD refreshes on; the same absolute values in roles_data_update keep the role model in
        // step. HP/EP were visible through their floating diffs, which is why only CP looked dead.
        var restoreUpdate = new
        {
            role_update = roleUpdate,
            role_update_by_status = new Dictionary<string, object>(),
        };
        return new
        {
            caster = new[] { unit.Order },
            skill = AtBonusSkill,
            target = TileOf(unit),
            is_opening = false,
            is_main_skill = false,
            total_damage = delta > 0 ? delta : 0,
            attackees_info = new Dictionary<string, object> { [unit.Order.ToString()] = attackee },
            extra_status = new Dictionary<string, object>(),
            cost_update = restoreUpdate,
            roles_data_update = restoreUpdate,
        };
    }

    /// <summary>
    /// CP's AT rows are flat points (status 905/906 carry case 1); HP/EP are percentages of the
    /// ceiling (case 2). Both restore paths -- the 109 turn-start frame and BeginTurn's fallback --
    /// have to use this one function, or the same visible row pays two different amounts.
    /// </summary>
    private static int AtBonusAmount(int attribute, BattleTiming.AtBonus bonus, int maximum) =>
        attribute == AttrCp ? bonus.Num : Math.Max(1, maximum * bonus.Num / 100);

    /// <summary>
    /// Applies the AT row the unit is standing on at the start of its beat. The client only consumes
    /// NoDelay for tarry; Restore/Critical/Guard/Damage are server-side effects, and the icon names
    /// which resource a Restore row refills (1101 HP, 1102 EP, 1103 CP -- see the icon constants).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BeginTurn(Unit unit)
    {
        if (unit.TurnStarted) return [];
        unit.TurnStarted = true;
        unit.TurnClosed = false;

        var frames = new List<SyncChannels.Reply>();
        var bonus = _atBonus.Head;
        // The reference pops this order's flags from at_death_actor/at_crit_actor/at_guard as its
        // next beat opens (battle.py _at_bonus_begin), then applies whatever the new head names.
        unit.TurnGuarded = false;
        unit.NextCritical = false;
        unit.NextInstantDeath = false;
        // 109 already played this restore as a BattleAttackInfo. Only a direct PlayTurn (tests, a
        // caller that never sends StartTurn) reaches this block for the same slot.
        if (bonus.IsRestore && bonus.Num > 0 && _atBonusRestored != _atBonus.TurnSlots)
        {
            var attribute = bonus.Icon switch
            {
                AtBonusIconHp => AttrHp,
                AtBonusIconCp => AttrCp,
                AtBonusIconEp => AttrEp,
                _ => 0,
            };
            if (attribute != 0)
            {
                var maximum = attribute switch
                {
                    AttrHp => MaxHpOf(unit),
                    AttrCp => unit.MaxCp,
                    _ => MaxEpOf(unit),
                };
                var current = attribute switch
                {
                    AttrHp => unit.Hp,
                    AttrCp => unit.Cp,
                    _ => unit.Ep,
                };
                var amount = AtBonusAmount(attribute, bonus, maximum);
                AddResource(frames, unit, attribute, current, amount, maximum);
                _atBonusRestored = _atBonus.TurnSlots;
            }
        }
        else if (bonus.IsCritical)
        {
            unit.NextCritical = true;
        }
        else if (bonus.IsGuard)
        {
            // The reference's comment on this row: 'Guard（本回合你的攻击会被对方 guard）'. It is a
            // debuff on the unit whose beat this is; Attack reads it off this unit, not a victim.
            unit.TurnGuarded = true;
        }
        else if (bonus.IsDeath)
        {
            unit.NextInstantDeath = true;
        }
        if (_bailian.TryGetValue(unit.Order, out var bailianRule))
        {
            _bailianStartedHigh[unit.Order] = unit.Cp >= bailianRule.Threshold;
            SyncBailianState(unit, frames);
        }
        unit.CpGainBlocked = _cpBanTurns.TryGetValue(unit.Order, out var banTurns) &&
            banTurns > 0;
        if (_valkyrie.TryGetValue(unit.Order, out _)) SyncValkyrieState(unit, frames);
        return frames;
    }

    /// <summary>
    /// A stunned/petrified/sleeping/frozen unit still owns an AT slot, but its beat is a wait: the
    /// client's NerfSituation hands the turn to AI rather than removing it, so the server has to
    /// answer with a real action or the queue would stop. The wait closes the turn and therefore
    /// ticks the stun's own duration; it grants no CP and deals no damage.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SkipTurn()
    {
        var actor = Actor;
        var unit = Of(actor);
        unit.Chant = null;
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var opening = BeginTurn(unit);
        Spend(actor, StandbyTarry);
        return
        [
            ..opening,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CWait),
            ..CloseTurn(actor),
            EndTurn(),
            ..EndOfBattleFrames(),
        ];
    }

    /// <summary>
    /// One beat of a confused unit (case 1042). The reference's _confused_act -- the 2026-10-22
    /// user decision -- offers three equally likely kinds: move somewhere random, common-attack a
    /// random ally, or common-attack a random opponent. It never reads the unit's kit, so a craft,
    /// art or S-craft cannot be chosen. The move stays inside the unit's own MOV (the client's
    /// GetMovePath2 builds the same A* path from the S2C move tile, and a tile past MOV would leave
    /// the client standing while the server moved); the reference teleported over the whole board,
    /// which the grid/queue must not do.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ConfusedTurn(Unit unit)
    {
        var same = _units
            .Where(other => other.Alive && other.Order != unit.Order && !IsEnemyOf(unit, other))
            .ToList();
        var otherSide = VisibleOnly(_units
            .Where(other => other.Alive && IsEnemyOf(unit, other))
            .ToList());
        var kinds = new List<int> { 0 };
        if (same.Count > 0) kinds.Add(1);
        if (otherSide.Count > 0) kinds.Add(2);
        return kinds[Rng.Next(kinds.Count)] switch
        {
            1 => ConfusedAttack(unit, same[Rng.Next(same.Count)]),
            2 => ConfusedAttack(unit, otherSide[Rng.Next(otherSide.Count)]),
            _ => ConfusedMove(unit),
        };
    }

    /// <summary>The random-move arm: any free tile inside MOV, spent as a standby beat.</summary>
    private IReadOnlyList<SyncChannels.Reply> ConfusedMove(Unit unit)
    {
        var tiles = BattleGrid
            .Reachable(unit.X, unit.Y, Effective(unit, "Mov"),
                (x, y) => BlockedByUnit(unit, x, y))
            .Where(tile => tile.X != unit.X || tile.Y != unit.Y)
            .ToList();
        if (tiles.Count == 0) return SkipTurn();
        var (x, y) = tiles[Rng.Next(tiles.Count)];
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var opening = BeginTurn(unit);
        unit.X = x;
        unit.Y = y;
        Spend(unit.Order, StandbyTarry);
        return
        [
            ..opening,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CMove,
                Json: [JsonSerializer.Serialize(new { x, y })]),
            ..CloseTurn(unit.Order),
            EndTurn(),
            ..EndOfBattleFrames(),
        ];
    }

    /// <summary>
    /// The swing arm: one common attack at the chosen unit. A target outside MOV+range turns the
    /// beat into the move arm instead of a cross-board teleport -- ResolveMove then finds the stand
    /// tile the client's own attack move would use.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ConfusedAttack(Unit unit, Unit target)
    {
        var common = CommonAttack(unit.Order);
        var moveTo = ResolveMove(unit, common, [target.Order + 1], null, null);
        if (moveTo is null) return ConfusedMove(unit);
        unit.TurnStarted = false;
        unit.TurnClosed = false;
        var opening = BeginTurn(unit);
        return [..opening, ..Attack(unit, common, [target.Order + 1], moveTo: moveTo)];
    }

    private static double Distance(Unit a, Unit b) => Distance(a, b.X, b.Y);

    private static double Distance(Unit unit, int x, int y)
    {
        var dx = unit.X - x;
        var dy = unit.Y - y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static bool IsEnemyOf(Unit caster, Unit other) => caster.Enemy != other.Enemy;

    /// <summary>
    /// SkillTargetUtil.IsPossibleTarget swaps the faction relation for Opponent while the caster
    /// carries RoleStatusFlag.Chaos, so a confused unit's every *other* unit is a hostile target --
    /// damage, guard and status resistance all follow the same side test.
    /// </summary>
    private bool IsHostile(Unit caster, Unit other) =>
        other.Order != caster.Order &&
        (IsEnemyOf(caster, other) || _statuses.HasCase(caster.Order, BattleStatuses.Case.Chaos));

    /// <summary>
    /// The beat's cost, in the row's own arithmetic. cost_type decides whether a percent is taken of
    /// what the unit holds or of its maximum, which is why the S BREAK (100% of current CP) spends
    /// the whole bar while a 30-CP art spends 30.
    /// </summary>
    private void Pay(Unit unit, BattleTiming.Skill skill)
    {
        unit.CastAtMaxCp = unit.Alive && unit.Cp >= unit.MaxCp;
        var cost = CostOf(unit, skill);
        if (skill.Expend == BattleTiming.ExpendEp) unit.Ep = Math.Max(0, unit.Ep - cost);
        else if (skill.Expend == BattleTiming.ExpendCp) unit.Cp = Math.Max(0, unit.Cp - cost);
        // EnExpend.HP (3): 黄金琼液 161841-3 / 军服·兰迪 128851 cost 30% max HP, never self-KO.
        if (skill.Expend == BattleTiming.ExpendHp && unit.Alive)
        {
            var hpCost = BattleTiming.CostOf(skill, unit.Hp, MaxHpOf(unit));
            if (hpCost > 0) unit.Hp = Math.Max(1, unit.Hp - hpCost);
        }
    }

    /// <summary>
    /// The front unit spends its turn; the queue re-sorts and normalises itself. The tarry is the
    /// slot's own GetTarry answer -- the bonus that closed the previous turn, not this unit's. The SPD
    /// has to be the one the client is holding, because TimeLineCtrl.CalcDelay divides the same tarry
    /// by it and reconciles the result against this frame, and a status that rewrote the number would
    /// otherwise leave the two sides computing different delays.
    /// </summary>
    /// <summary>
    /// Takes every dead unit out of the AT queue. Spend already sweeps bodies on 0 HP at the moment
    /// the turn is spent, but a victim can still die after that point -- from a pursuit follow-up,
    /// an ImmediateDeath/MasterQuartz on-hit kill in ApplyVictimEffects, or a death blast -- and a
    /// corpse left on the queue wins a later Actor pick. The server would then play an attack whose
    /// caster is a dead unit; the client plays death animations out (DeathBehaviour destroys enemy
    /// units one second after stopping), so by the time that ghost frame's performance runs its
    /// caster BattleUnit is disposed and SkillUtil.NormalizeSkillAttackOrder NREs on the kb4
    /// comparer's Deployment.Center. Prune at every beat boundary, including the restored snapshot.
    /// </summary>
    private void RemoveDeadFromTimeline()
    {
        foreach (var dead in _units.Where(unit => !unit.Alive && _timeline.Holds(unit.Order)).ToList())
        {
            _timeline.Remove(dead.Order);
        }
    }

    private void Spend(int order, float tarry)
    {
        _timeline.Act(_atBonus.TarryFor(tarry), Effective(Of(order), "Spd"));
        RemoveDeadFromTimeline();
    }

    /// <summary>
    /// What the closing of a turn does to the unit that just took it: resource statuses move HP/EP/CP,
    /// then one step on every countdown, and the flags re-pushed if any of them ran out. A chant is
    /// two beats of the same turn, so TurnClosed keeps the clock from running twice.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> CloseTurn(int order, List<object>? mergeHits = null)
    {
        var unit = Of(order);
        if (unit.TurnClosed)
        {
            RemoveDeadFromTimeline();
            return [];
        }
        unit.TurnClosed = true;
        if (_cpBanTurns.TryGetValue(order, out var banBefore))
        {
            if (banBefore <= 1)
            {
                _cpBanTurns.Remove(order);
                unit.CpGainBlocked = false;
            }
            else _cpBanTurns[order] = banBefore - 1;
        }

        var frames = new List<SyncChannels.Reply>();
        if (unit.Alive)
        {
            // DoT settles after this unit's own action, before the countdown moves. The tick may
            // empty the bar (sustained damage kills); this path writes the HP itself so the death
            // lands exactly at the tick the client is shown.
            var dots = _statuses.DotDamage(order, unit.Hp, MaxHpOf(unit));
            var tickInfos = new List<object>();
            var wardFrames = new List<SyncChannels.Reply>();
            if (dots.Count > 0)
            {
                foreach (var dot in dots) SetResource(unit, AttrHp, dot.HpAfter);
                // A bare AttrUpdate changes RoleData but never refreshes the HP bar (the client only
                // calls UIBattleInfo.Refresh from AttackPerformCmd.OnDataUpdate), so the poisoned
                // unit's turn showed no damage at all. The tick travels as a blood-loss performance,
                // the same way the AT-bonus restore rides a BattleAttackInfo.
                tickInfos.Add(ResourceInfo(unit, DotSkill, dots.Sum(dot => dot.Damage), 0, 0));
                // A 战斗不能回避 charge turns the killing tick into its share, exactly like a
                // lethal hit; it must land before the death/self-destruct gate below.
                if (unit.Hp <= 0) ApplyDeathWard(unit, wardFrames);
                // The killing tick is a death like any other: a 自爆 carrier explodes before the
                // client's DeathPerformCmd draws the death.
                if (!unit.Alive && unit.Enemy && SelfDestructHit(unit, wardFrames) is { } bomb)
                    tickInfos.Add(bomb);
            }
            // Crisis/heavy-wound checks see the DoT loss and run before the periodic heal below.
            ApplyThresholdFormPassives(frames);
            tickInfos.AddRange(MasterQuartzHpTriggers(frames));
            if (tickInfos.Count > 0)
            {
                if (mergeHits is not null)
                {
                    // The attack's 225 is still in the client's battle cmd. A second S2CAttack here
                    // would reset that cmd (PlayerBattle.HandleAttack assigns a new BattleCmd), and
                    // the attack's performance -- with every victim's hp/cp update -- would be
                    // dropped. Put the tick in the same AttackInfo list instead.
                    mergeHits.AddRange(tickInfos);
                }
                else
                {
                    frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                        Json: [JsonSerializer.Serialize(TileOf(unit))]));
                    frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                        SintArgs: [4],
                        Json: [JsonSerializer.Serialize(tickInfos), "[]"]));
                }
            }
            if (dots.Count > 0)
            {
                frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttrUpdate,
                    SintArgs: [unit.Order, AttrHp, unit.Hp]));
            }
            // The killing tick ends the unit's settlement: a regen row must not revive it on the
            // same close the bar reached 0.
            if (unit.Alive) frames.AddRange(PeriodicStatusTick(unit, mergeHits));
            frames.AddRange(wardFrames);
            // 战略分析: a carrier's action end drains CP-10 from every unit on its own side.
            if (BattlePassiveEffects.StrategyAnalysisRule is { } analysis && unit.Alive &&
                analysis.DrainCp > 0 &&
                analysis.DrainMarkers.Any(marker => _statuses.HasStatus(order, marker)))
            {
                var drainInfos = new List<object>();
                foreach (var ally in _units.Where(other => other.Alive && other.Enemy == unit.Enemy))
                {
                    var before = ally.Cp;
                    ally.Cp = Math.Max(0, ally.Cp - analysis.DrainCp);
                    if (ally.Cp != before)
                        drainInfos.Add(ResourceInfo(ally, AtBonusSkill, 0, 0, ally.Cp - before));
                }
                if (drainInfos.Count > 0)
                {
                    if (mergeHits is not null) mergeHits.AddRange(drainInfos);
                    else
                    {
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                            Json: [JsonSerializer.Serialize(TileOf(unit))]));
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                            SintArgs: [4],
                            Json: [JsonSerializer.Serialize(drainInfos), "[]"]));
                    }
                }
            }
        }
        if (!unit.Alive && _timeline.Holds(order)) _timeline.Remove(order);
        var hadStruggle = unit.Alive && _struggle.TryGetValue(order, out var struggleRule) &&
            _statuses.HasStatus(order, struggleRule.PeriodMarker);
        frames.AddRange(_statuses.TickOwner(order));
        if (unit.Alive)
        {
            SyncHpAboveBuffs(frames);
            // 回合结束时 CP 回复 (危险陷阱·改 128121-3 / 压制准备 129931-3): 按剩余回合递减，
            // Turns < 0 为整场战斗。CP 变化作为 ResourceInfo 附在 225 上。
            if (_turnEndCp.TryGetValue(order, out var turnEndList) && turnEndList.Count > 0)
            {
                var totalCp = 0;
                var keep = new List<(int Cp, int Left)>();
                foreach (var (cp, left) in turnEndList)
                {
                    if (left == 0) continue;
                    totalCp += cp;
                    if (left > 0) keep.Add((cp, left - 1));
                    else keep.Add((cp, left));
                }
                _turnEndCp[order] = keep;
                if (totalCp != 0)
                {
                    var beforeTurnCp = unit.Cp;
                    unit.Cp = Math.Clamp(unit.Cp + totalCp, 0, unit.MaxCp);
                    if (unit.Cp != beforeTurnCp)
                    {
                        var turnInfos = new List<object>
                        {
                            ResourceInfo(unit, AtBonusSkill, 0, 0, unit.Cp - beforeTurnCp),
                        };
                        if (mergeHits is not null) mergeHits.AddRange(turnInfos);
                        else
                        {
                            frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                                Json: [JsonSerializer.Serialize(TileOf(unit))]));
                            frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                                SintArgs: [4],
                                Json: [JsonSerializer.Serialize(turnInfos), "[]"]));
                        }
                    }
                }
            }
            // 心眼·改 每回合 CP+5: 按剩余回合递减，CP 变化附带 ResourceInfo。
            if (_aegisEyeCp.TryGetValue(order, out var eyeCp) && eyeCp.Left != 0)
            {
                var beforeEyeCp = unit.Cp;
                unit.Cp = Math.Clamp(unit.Cp + eyeCp.Cp, 0, unit.MaxCp);
                if (eyeCp.Left > 0)
                {
                    if (eyeCp.Left <= 1) _aegisEyeCp.Remove(order);
                    else _aegisEyeCp[order] = (eyeCp.Cp, eyeCp.Left - 1);
                }
                if (unit.Cp != beforeEyeCp)
                {
                    var eyeInfos = new List<object>
                    {
                        ResourceInfo(unit, AtBonusSkill, 0, 0, unit.Cp - beforeEyeCp),
                    };
                    if (mergeHits is not null) mergeHits.AddRange(eyeInfos);
                    else
                    {
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                            Json: [JsonSerializer.Serialize(TileOf(unit))]));
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                            SintArgs: [4],
                            Json: [JsonSerializer.Serialize(eyeInfos), "[]"]));
                    }
                }
            }
            // 傀儡的守护: a buff proc'd during this unit's own action is applied after its countdown
            // so the 1-turn package survives into the next owner turn (same shape as 武之至極).
            if (_procBuffPending.Remove(order) && _procBuff.TryGetValue(order, out var procBuff))
                GrantProcBuff(unit, procBuff, frames);
            if (_attackCraftPartyPending.Remove(order) &&
                _attackCraftParty.TryGetValue(order, out var craftPartyRule))
                foreach (var grant in craftPartyRule.Statuses)
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
            if (_partyPursuitPending.Remove(order) &&
                _partyPursuit.TryGetValue(order, out var partyPursuitRule))
                frames.AddRange(_statuses.Apply(unit.Order, BuildStatus(partyPursuitRule.Status,
                    [partyPursuitRule.Duration, partyPursuitRule.Power, partyPursuitRule.Chance,
                     partyPursuitRule.Element, partyPursuitRule.EnemyCpLoss]), unit.Order));
            if (_dualProcPending.Remove(order) &&
                _dualProc.TryGetValue(order, out var dualPending))
                foreach (var grant in dualPending.SelfStatuses)
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
            if (_artCraftGuardPending.Remove(order) &&
                _artCraftGuard.TryGetValue(order, out var artGuard))
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(8080, [1, 1, artGuard.Reduce]), unit.Order));
            if (_attackedDebuffPending.Remove(order, out var attackDebuffs))
                foreach (var (statusId, statusParams, sourceOrder) in attackDebuffs)
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(statusId, statusParams), sourceOrder));
            if (_goldenRakshasaPending.Remove(order) &&
                _rakshasa.TryGetValue(order, out var goldenRule))
                foreach (var grant in goldenRule.GoldenStatuses)
                    frames.AddRange(_statuses.Apply(unit.Order,
                        BuildStatus(grant.Id, grant.Params), unit.Order));
            if (_fiePursuitPending.Remove(order) &&
                _fiePassive.TryGetValue(order, out var fiePending))
                frames.AddRange(_statuses.Apply(unit.Order,
                    BuildStatus(fiePending.PursuitStatus, [fiePending.PursuitDuration]), unit.Order));
            SyncBailianState(unit, frames);
            SyncValkyrieState(unit, frames);
            ApplyOppressAtActionEnd(unit, frames);
            if (_analysisApply.TryGetValue(order, out var analysisTurns))
                ApplyStrategyAnalysisToEnemies(unit, analysisTurns, frames);
            if (_royalOrder.TryGetValue(order, out var royal))
                ApplyRoyalOrderWard(unit, royal, frames);
            if (hadStruggle && _struggle.TryGetValue(order, out var activeStruggle))
            {
                // 奋斗行动: 奋斗期间 each turn end AT+10 (advance by 10).
                if (activeStruggle.TurnEndAt > 0 &&
                    !(BattlePassiveEffects.OppressRule is { } oppressRule &&
                      _statuses.HasStatus(order, oppressRule.Marker)))
                    _timeline.ChangeDelay([order], -activeStruggle.TurnEndAt, order);
                if (!_statuses.HasStatus(order, activeStruggle.PeriodMarker))
                    _struggleResult.Add(order);
            }
            // 武之至極: the 30% next-turn buffs land after this turn's countdown, so they survive
            // into the next owner turn (1 turn each).
            if (_tieqiPending.Remove(order) && _tieqi.TryGetValue(order, out var tieqi))
                foreach (var grant in tieqi.NextTurnBuffs)
                    frames.AddRange(_statuses.Apply(order,
                        BuildStatus(grant.Id, grant.Params), order));
            // 妹の務め III (164493): turn end grants 2 charges of 战斗不能回避 / 3 turns.
            if (_statuses.HasStatus(order, 11409))
                frames.AddRange(_statuses.Apply(order, BuildStatus(11406, [3]), order));
            // エリアドミネーション (165331-3): at action end roll 30/50/100% to gain 空の領域
            // (11807, three damage-immunity charges). The tier marker itself names the chance.
            if (BattlePassiveEffects.AreaDominationRule is { } domination)
            {
                foreach (var pair in domination.TurnEndChanceByMarker)
                {
                    if (!int.TryParse(pair.Key, out var marker) ||
                        !_statuses.HasStatus(order, marker)) continue;
                    if (pair.Value >= 100 || Rng.Next(100) < pair.Value)
                        frames.AddRange(_statuses.Apply(order,
                            BuildStatus(domination.GuardStatus), order));
                    break;
                }
            }
            // バーニングスピリット (165311-3): at Juna's action end every living enemy loses
            // 25/35/50 CP.
            var spirit = BattlePassiveEffects.BurningSpiritAmong(unit.Member.PassiveSkills);
            if (spirit is not null && spirit.TurnEndEnemyCpDrain > 0)
            {
                var drainInfos = new List<object>();
                foreach (var enemy in _units.Where(other => other.Alive && other.Enemy != unit.Enemy))
                {
                    var before = enemy.Cp;
                    enemy.Cp = Math.Max(0, enemy.Cp - spirit.TurnEndEnemyCpDrain);
                    if (enemy.Cp != before)
                        drainInfos.Add(ResourceInfo(enemy, AtBonusSkill, 0, 0, enemy.Cp - before));
                }
                if (drainInfos.Count > 0)
                {
                    if (mergeHits is not null) mergeHits.AddRange(drainInfos);
                    else
                    {
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                            Json: [JsonSerializer.Serialize(TileOf(unit))]));
                        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                            SintArgs: [4],
                            Json: [JsonSerializer.Serialize(drainInfos), "[]"]));
                    }
                }
            }
        }
        frames.AddRange(AuraFrames());
        RemoveDeadFromTimeline();
        return frames;
    }

    /// <summary>
    /// The resource rows a unit is standing on (statuses such as 9003/9058/10301): once per turn,
    /// when the owner's action closes. The table that says which status pays what is exported from
    /// the client's own status rows and passive descriptions -- this method only applies it.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> PeriodicStatusTick(Unit unit,
        List<object>? mergeHits = null)
    {
        var hp = 0;
        var ep = 0;
        var cp = 0;
        foreach (var entry in _statuses.Of(unit.Order))
        {
            if (BattleStatusEffects.Of(entry.Id) is not { } effect) continue;
            var amount = effect.Param is { } param && entry.CaseParams.Count > param
                ? entry.CaseParams[param]
                : effect.Amount;
            switch (effect.Attribute)
            {
                case "Hp":
                    hp += effect.Percent ? MaxHpOf(unit) * amount / 100 : amount;
                    break;
                case "Ep":
                    ep += effect.Percent ? MaxEpOf(unit) * amount / 100 : amount;
                    break;
                case "Cp":
                    cp += effect.Percent ? unit.MaxCp * amount / 100 : amount;
                    break;
                default:
                    continue;
            }
        }
        // 银臂的守护: CP <= threshold at action end pays CP+20, unless 白银的守护 was up this
        // turn or the unit started the turn at/above the threshold (the crossing turn is skipped).
        if (_bailian.TryGetValue(unit.Order, out var bailianLow) && bailianLow.LowCp > 0 &&
            unit.Cp <= bailianLow.Threshold && !_bailianActive.Contains(unit.Order) &&
            !(_bailianStartedHigh.TryGetValue(unit.Order, out var startedHigh) && startedHigh))
            cp += bailianLow.LowCp;
        // The stage's CP-drain rule settles when the player's own action closes, alongside the
        // periodic resource rows. It is a loss after the action's own gain, so waiting or being
        // unable to act still pays it (the wiki comment: 「何もしなくてもCPが低下する」).
        var cpDrain = !unit.Enemy && unit.Alive ? _cast.Rules?.CpDrain?.ActionLoss ?? 0 : 0;
        if (hp == 0 && ep == 0 && cp == 0 && cpDrain <= 0) return [];

        var beforeHp = unit.Hp;
        var beforeEp = unit.Ep;
        var beforeCp = unit.Cp;
        var periodicFrames = new List<SyncChannels.Reply>();
        if (hp < 0)
        {
            // Bleed/negative periodic damage: clamp at 0 and let death wards answer a lethal tick.
            if (unit.Alive && unit.Hp + hp <= 0)
            {
                if (ApplyDeathWard(unit, periodicFrames) is null) unit.Hp = 0;
            }
            else unit.Hp = Math.Clamp(unit.Hp + hp, 0, MaxHpOf(unit));
        }
        else unit.Hp = Math.Min(MaxHpOf(unit), unit.Hp + hp);
        unit.Ep = Math.Min(MaxEpOf(unit), unit.Ep + ep);
        unit.Cp = Math.Max(0, Math.Min(unit.MaxCp, unit.Cp + cp) - cpDrain);
        var diffHp = unit.Hp - beforeHp;
        var diffEp = unit.Ep - beforeEp;
        var diffCp = unit.Cp - beforeCp;
        if (diffHp == 0 && diffEp == 0 && diffCp == 0) return periodicFrames;

        // The restore rides a BattleAttackInfo for the same reason the AT-bonus restore does: a bare
        // AttrUpdate changes RoleData but never refreshes the HUD (only AttackPerformCmd.OnDataUpdate
        // calls UIBattleInfo.Refresh). 100000 is the client's camera-only ATBonusSkill.
        var info = ResourceInfo(unit, AtBonusSkill, diffHp, diffEp, diffCp);
        if (mergeHits is not null)
        {
            // This runs from CloseTurn right after an attack: the attack's 225 is still the client's
            // live BattleCmd. A second 203 here would replace it and drop the swing's whole payload.
            mergeHits.Add(info);
            return periodicFrames;
        }
        return
        [
            ..periodicFrames,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttack,
                Json: [JsonSerializer.Serialize(TileOf(unit))]),
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CSkillPolling,
                SintArgs: [4],
                Json: [JsonSerializer.Serialize(new[] { info }), "[]"]),
        ];
    }

    /// <summary>
    /// Re-syncs source-bound command auras with their owner's life state. A dead commander removes
    /// every command status it had put on the party; a revived one re-applies them. Returns only the
    /// frames for a transition, so it is safe to call at every turn close.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> AuraFrames()
    {
        if (!_aurasReady) return [];
        var changed = false;
        foreach (var unit in _units.Where(candidate => !candidate.Enemy &&
                     candidate.Member.AuraSkills.Count > 0))
        {
            var alive = unit.Alive;
            if (_auraActive.GetValueOrDefault(unit.Order) == alive) continue;
            _auraActive[unit.Order] = alive;
            changed = true;
        }
        if (!changed) return [];
        var frames = new List<SyncChannels.Reply>();
        foreach (var recipient in _units.Where(candidate => !candidate.Enemy))
            foreach (var statusId in _auraStatusIds.Distinct())
                frames.AddRange(_statuses.RemoveStatus(recipient.Order, statusId));
        foreach (var source in _units.Where(candidate => !candidate.Enemy && candidate.Alive))
            foreach (var skillId in source.Member.AuraSkills)
            {
                if (BattleTiming.SkillOf(skillId) is not { } aura) continue;
                foreach (var status in aura.Statuses)
                    foreach (var recipient in PassiveTargets(source, aura).Where(candidate => candidate.Alive))
                        frames.AddRange(_statuses.Apply(recipient.Order, status, source.Order));
            }
        return frames;
    }

    /// <summary>Applies one opening passive/aura row through its own cast-side target mask.</summary>
    private void ApplyOpeningPassive(Unit source, int skillId)
    {
        if (BattleTiming.SkillOf(skillId) is not { } passive) return;
        var recipients = PassiveTargets(source, passive);
        // A monster's passive is its species trait, not a cast: 310341 骷髅战士 carries 4063 →
        // 2014 物理完全防御 and 310342 寒冰至尊 carries 4064 → 2015 魔法反弹 for the whole fight, so the
        // row stays after it blocks (the stage text is a lesson, not a one-shot). A party-side
        // passive keeps the old reading: its 「一次」 arts are spent when they fire.
        foreach (var status in passive.Statuses)
            foreach (var recipient in recipients)
                _opening.AddRange(_statuses.Apply(recipient.Order, status, source.Order,
                    sticky: source.Enemy));
    }

    /// <summary>
    /// Registers the non-status half of a passive at battle start: immunity clauses (概率免疫X /
    /// 所有状态无效) and 受到伤害时回复 HP markers. The passive's own cast side decides which units
    /// receive it (Self / SelfTeam), so a party-wide passive protects every ally and a self passive
    /// only its carrier. The same skill id is registered once per recipient.
    /// </summary>
    private void RegisterPassiveMechanics(Unit source, int skillId)
    {
        if (BattleTiming.SkillOf(skillId) is not { } passive) return;
        var rule = BattlePassiveEffects.ImmunityOf(skillId);
        var extraImmunities = BattlePassiveEffects.ExtraImmunitiesOf(skillId);
        // 再生 I's marker (8044/8045/8046) carries the on-hurt heal amount; the passive itself
        // grants that marker to every ally through its cast side.
        var heal = passive.Statuses
            .Select(status => BattlePassiveEffects.OnHurtHealOf(status.Id))
            .DefaultIfEmpty(0).Max();
        var partyBuff = BattlePassiveEffects.OnHurtPartyBuffOf(skillId);
        var hurtSelf = BattlePassiveEffects.HurtSelfOf(skillId);
        var killReward = BattlePassiveEffects.KillRewardOf(skillId);
        var turnEndCp = BattlePassiveEffects.TurnEndCpOf(skillId);
        var damageStack = BattlePassiveEffects.DamageStackOf(skillId);
        var hpAboveBuff = BattlePassiveEffects.HpAboveBuffOf(skillId);
        var wardReward = BattlePassiveEffects.WardRewardOf(skillId);
        var craftFear = BattlePassiveEffects.CraftFearOf(skillId);
        var dualProc = BattlePassiveEffects.DualProcOf(skillId);
        var preSkillSelf = BattlePassiveEffects.PreSkillSelfOf(skillId);
        var windScythe = BattlePassiveEffects.WindScytheOf(skillId);
        var attackedDebuff = BattlePassiveEffects.AttackedDebuffOf(skillId);
        var artCraftGuard = BattlePassiveEffects.ArtCraftGuardOf(skillId);
        var fineFight = BattlePassiveEffects.FineFightOf(skillId);
        var featherChance = BattlePassiveEffects.FeatherOnHitOf(skillId);
        var wuxiang = BattlePassiveEffects.WuxiangOf(skillId);
        var tieqi = BattlePassiveEffects.TieqiOf(skillId);
        var onAttackHit = BattlePassiveEffects.OnAttackHitOf(skillId);
        var aegisEye = BattlePassiveEffects.AegisEyeOf(skillId);
        var majuan = BattlePassiveEffects.MajuanLegacyOf(skillId);
        var threshold = BattlePassiveEffects.ThresholdDamageOf(skillId);
        var struggle = BattlePassiveEffects.StruggleOf(skillId);
        var zeroDrive = BattlePassiveEffects.ZeroDriveOf(skillId);
        var ensemble = BattlePassiveEffects.EnsembleOf(skillId);
        var onHitDebuff = BattlePassiveEffects.OnHitDebuffOf(skillId);
        var windFang = BattlePassiveEffects.WindFangOf(skillId);
        var namedAfter = BattlePassiveEffects.NamedAfterSkillOf(skillId);
        var azureBlade = BattlePassiveEffects.AzureBladeOf(skillId);
        var namedAfterParty = BattlePassiveEffects.NamedAfterPartyOf(skillId);
        var procBuff = BattlePassiveEffects.ProcBuffOf(skillId);
        var thresholdForm = BattlePassiveEffects.ThresholdFormOf(skillId);
        var bailian = BattlePassiveEffects.BailianGuardOf(skillId);
        var openingGrants = BattlePassiveEffects.OpeningGrantsOf(skillId);
        var analysisAfter = BattlePassiveEffects.StrategyAnalysisAfterActionOf(skillId);
        var royalOrder = BattlePassiveEffects.RoyalOrderOf(skillId);
        var healPercent = BattlePassiveEffects.OnHurtHealPercentOf(skillId);
        var iceProtection = BattlePassiveEffects.IceProtectionOf(skillId);
        var afterUse = BattlePassiveEffects.AfterUsePartyOf(skillId);
        var useSkillParty = BattlePassiveEffects.UseSkillPartyOf(skillId);
        var attackCraftParty = BattlePassiveEffects.AttackCraftPartyOf(skillId);
        var partyPursuit = BattlePassiveEffects.PartyPursuitOf(skillId);
        var dragonArts = BattlePassiveEffects.DragonArtsOf(skillId);
        var rakshasa = BattlePassiveEffects.RakshasaOf(skillId);
        var valkyrie = BattlePassiveEffects.ValkyrieOf(skillId);
        var fiePassive = BattlePassiveEffects.FiePassiveOf(skillId);
        if (rule is null && extraImmunities is null && heal <= 0 && partyBuff is null && hurtSelf is null &&
            killReward is null && turnEndCp is null && damageStack is null && hpAboveBuff is null &&
            wardReward is null && craftFear is null && dualProc is null && preSkillSelf is null &&
            windScythe is null && attackedDebuff is null && artCraftGuard is null &&
            fineFight is null &&
            featherChance <= 0 && wuxiang is null && tieqi is null && onAttackHit is null &&
            aegisEye is null && majuan is null && threshold is null && struggle is null &&
            zeroDrive is null && ensemble is null && onHitDebuff is null && windFang is null &&
            namedAfter is null && azureBlade is null && namedAfterParty is null &&
            procBuff is null && thresholdForm is null && bailian is null &&
            openingGrants is null && analysisAfter <= 0 && royalOrder is null &&
            healPercent <= 0 && iceProtection is null && afterUse is null &&
            useSkillParty is null && attackCraftParty is null && partyPursuit is null &&
            dragonArts is null && rakshasa is null && valkyrie is null && fiePassive is null)
            return;
        foreach (var recipient in PassiveTargets(source, passive))
        {
            if (!_registeredPassiveMechanics.Add((recipient.Order, skillId))) continue;
            if (rule is not null)
                _statuses.AddImmunity(recipient.Order, rule.Cases, rule.Statuses, rule.Chance);
            if (extraImmunities is not null)
                foreach (var extra in extraImmunities)
                    _statuses.AddImmunity(recipient.Order, extra.Cases, extra.Statuses, extra.Chance);
            if (heal > 0)
                _onHurtHeal[recipient.Order] = _onHurtHeal.GetValueOrDefault(recipient.Order) + heal;
            if (partyBuff is not null)
                _onHurtPartyBuff[recipient.Order] = partyBuff;
            if (hurtSelf is not null) _hurtSelf[recipient.Order] = hurtSelf;
            if (killReward is not null) _killReward[recipient.Order] = killReward;
            if (turnEndCp is not null)
            {
                if (!_turnEndCp.TryGetValue(recipient.Order, out var turnEndList))
                    _turnEndCp[recipient.Order] = turnEndList = [];
                turnEndList.Add((turnEndCp.Cp, turnEndCp.Turns > 0 ? turnEndCp.Turns : -1));
            }
            if (damageStack is not null) _damageStack[recipient.Order] = damageStack;
            if (hpAboveBuff is not null)
            {
                if (!_hpAboveBuffs.TryGetValue(recipient.Order, out var hpAboveList))
                    _hpAboveBuffs[recipient.Order] = hpAboveList = [];
                if (!hpAboveList.Any(entry => entry.Skill == skillId))
                    hpAboveList.Add((skillId, hpAboveBuff, false));
            }
            if (wardReward is not null) _wardReward[recipient.Order] = wardReward;
            if (craftFear is not null) _craftFear[recipient.Order] = craftFear;
            if (dualProc is not null) _dualProc[recipient.Order] = dualProc;
            if (preSkillSelf is not null)
            {
                if (!_preSkillSelf.TryGetValue(recipient.Order, out var preList))
                    _preSkillSelf[recipient.Order] = preList = [];
                preList.Add(preSkillSelf);
            }
            if (windScythe is not null) _windScythe[recipient.Order] = windScythe;
            if (attackedDebuff is not null) _attackedDebuff[recipient.Order] = attackedDebuff;
            if (artCraftGuard is not null) _artCraftGuard[recipient.Order] = artCraftGuard;
            if (fineFight is not null)
                _fineFight[recipient.Order] = fineFight;
            if (featherChance > 0)
                _featherOnHit[recipient.Order] =
                    Math.Max(_featherOnHit.GetValueOrDefault(recipient.Order), featherChance);
            if (wuxiang is not null) _wuxiang[recipient.Order] = wuxiang;
            if (tieqi is not null) _tieqi[recipient.Order] = tieqi;
            if (onAttackHit is not null) _onAttackHit[recipient.Order] = onAttackHit;
            if (aegisEye is not null) _aegisEye[recipient.Order] = aegisEye;
            if (majuan is not null) _majuanLegacy[recipient.Order] = majuan;
            if (threshold is not null)
            {
                if (!_thresholdDamage.TryGetValue(recipient.Order, out var list))
                    _thresholdDamage[recipient.Order] = list = [];
                list.Add(threshold);
            }
            if (struggle is not null) _struggle[recipient.Order] = struggle;
            if (zeroDrive is not null) _zeroDrive[recipient.Order] = zeroDrive;
            if (ensemble is not null) _ensemble[recipient.Order] = ensemble;
            if (onHitDebuff is not null)
            {
                if (!_onHitDebuff.TryGetValue(recipient.Order, out var debuffList))
                    _onHitDebuff[recipient.Order] = debuffList = [];
                debuffList.Add(onHitDebuff);
            }
            if (windFang is not null) _windFang[source.Order] = windFang;
            if (namedAfter is not null) _namedAfterSkill[recipient.Order] = namedAfter;
            if (azureBlade is not null) _azureBlade[recipient.Order] = azureBlade;
            if (namedAfterParty is not null) _namedAfterParty[recipient.Order] = namedAfterParty;
            if (procBuff is not null) _procBuff[recipient.Order] = procBuff;
            if (thresholdForm is not null)
            {
                _thresholdForm[recipient.Order] = thresholdForm;
                foreach (var grant in thresholdForm.OpeningStatuses)
                    _opening.AddRange(_statuses.Apply(recipient.Order,
                        BuildStatus(grant.Id, grant.Params), recipient.Order));
            }
            if (bailian is not null) _bailian[recipient.Order] = bailian;
            if (openingGrants is not null)
                foreach (var grant in openingGrants)
                    _opening.AddRange(_statuses.Apply(recipient.Order,
                        BuildStatus(grant.Id, grant.Params), recipient.Order));
            if (analysisAfter > 0) _analysisApply[recipient.Order] = analysisAfter;
            if (royalOrder is not null) _royalOrder[source.Order] = royalOrder;
            if (healPercent > 0)
                _onHurtHealPercent[recipient.Order] =
                    Math.Max(_onHurtHealPercent.GetValueOrDefault(recipient.Order), healPercent);
            if (iceProtection is not null &&
                (!_iceProtection.TryGetValue(recipient.Order, out var existingIce) ||
                 iceProtection.Duration > existingIce.Duration))
                _iceProtection[recipient.Order] = iceProtection;
            if (afterUse is not null)
            {
                if (!_afterUseParty.TryGetValue(recipient.Order, out var afterUseList))
                    _afterUseParty[recipient.Order] = afterUseList = [];
                afterUseList.Add(afterUse);
            }
            if (useSkillParty is not null)
            {
                if (!_afterUseParty.TryGetValue(recipient.Order, out var useSkillList))
                    _afterUseParty[recipient.Order] = useSkillList = [];
                useSkillList.AddRange(useSkillParty);
            }
            if (attackCraftParty is not null)
                _attackCraftParty[recipient.Order] = attackCraftParty;
            if (partyPursuit is not null) _partyPursuit[recipient.Order] = partyPursuit;
            if (dragonArts is not null) _dragonArts[recipient.Order] = dragonArts;
            if (rakshasa is not null) _rakshasa[recipient.Order] = rakshasa;
            if (valkyrie is not null) _valkyrie[recipient.Order] = valkyrie;
            if (fiePassive is not null) _fiePassive[recipient.Order] = fiePassive;
        }
    }

    /// <summary>
    /// The 追击 passive this unit carries, or null. Read from its learned skill rows because the
    /// shipped table carries no case for it: 必杀之破 adds 9195/9201/9207/8267, all
    /// <c>StatusCase.Basic</c> with zero params, and the client's assembly never names those ids --
    /// the numbers are in the passive's own description (see BattlePassiveEffects).
    /// </summary>
    private BattlePassiveEffects.Pursuit? PursuitOf(Unit unit)
    {
        if (_pursuit.TryGetValue(unit.Order, out var cached)) return cached;
        var found = BattlePassiveEffects.PursuitAmong(unit.Member.PassiveSkills);
        _pursuit[unit.Order] = found;
        return found;
    }

    /// <summary>The after-skill status passive this unit carries, or null.</summary>
    private BattlePassiveEffects.AfterSkill? AfterSkillOf(Unit unit)
    {
        if (_afterSkill.TryGetValue(unit.Order, out var cached)) return cached;
        var found = BattlePassiveEffects.AfterSkillAmong(unit.Member.PassiveSkills);
        _afterSkill[unit.Order] = found;
        return found;
    }

    /// <summary>
    /// Applies the statuses a 「使用「X」后」 passive grants when this unit uses one of its trigger
    /// skills. The status rows come from the exported passive table; each grant overrides the row's
    /// duration/value parameters (隐身 3 回合、暴击率 +20%、暴击伤害 +30%).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> AfterSkillPassive(Unit unit, BattleTiming.Skill skill)
    {
        var effect = AfterSkillOf(unit);
        if (effect is null || !unit.Alive || !effect.TriggerSkills.Contains(skill.Id)) return [];
        var frames = new List<SyncChannels.Reply>();
        foreach (var grant in effect.Statuses)
        {
            if (BattleTiming.StatusOf(grant.Id) is not { } row) continue;
            var parameters = row.Params.ToArray();
            for (var i = 0; i < grant.Params.Count && i < parameters.Length; i++)
                parameters[i] = grant.Params[i];
            var status = new BattleTiming.Status(row.Id, row.Case, parameters, row.Flags, row.Attr)
            {
                Icon = row.Icon,
                EventCounterCap = row.EventCounterCap,
                EventCounterVisible = row.EventCounterVisible,
            };
            frames.AddRange(_statuses.Apply(unit.Order, status, unit.Order));
        }
        return frames;
    }

    /// <summary>The units a passive skill reaches, read off its own cast-side SkillTarget bits.</summary>
    private List<Unit> PassiveTargets(Unit caster, BattleTiming.Skill passive)
    {
        var flags = passive.CastTargets;
        var targets = new List<Unit>();
        if ((flags & (BattleTiming.TargetSelf | BattleTiming.TargetSelfDeath)) != 0)
            targets.Add(caster);
        if ((flags & (BattleTiming.TargetSelfTeam | BattleTiming.TargetSelfTeamDeaths |
                      BattleTiming.TargetSelfTeamSubstitute |
                      BattleTiming.TargetSelfTeamDeathSubstitute)) != 0)
            targets.AddRange(_units.Where(other => other.Order != caster.Order &&
                other.Enemy == caster.Enemy));
        if ((flags & (BattleTiming.TargetEnemyTeam | BattleTiming.TargetEnemyTeamSubstitute)) != 0)
            targets.AddRange(_units.Where(other => other.Enemy != caster.Enemy));
        return targets.DistinctBy(other => other.Order).ToList();
    }

    /// <summary>
    /// The master quartz battle-start buffs. The reference server applies the equipped row's
    /// start effects as statuses on the wearer (battle.py passive_inject) and drops a second copy
    /// of the same status on one unit; a title that says 全体 reaches every on-field ally instead.
    /// Applied after the role passives so the percentages compose over the same base, and before
    /// the MaxHp refresh below so a future max-HP effect lands on the bar too.
    /// </summary>
    private void ApplyMasterQuartzStartEffects()
    {
        var allies = _units.Where(unit => !unit.Enemy && unit.Alive).ToList();
        var applications = new List<(Unit Recipient, BattleTiming.Status Status)>();
        foreach (var source in allies)
        {
            foreach (var effect in source.Member.MasterQuartzEffects)
            {
                if (effect.Trigger != MasterQuartzTables.TriggerKind.Start) continue;
                if (effect.Kind == MasterQuartzTables.EffectKind.Sleep)
                {
                    ApplyMasterQuartzSleep(source, effect);
                    continue;
                }
                if (effect.Kind != MasterQuartzTables.EffectKind.Status) continue;
                var status = MasterQuartzStatus(effect);
                if (!effect.Party)
                {
                    applications.Add((source, status));
                    continue;
                }
                foreach (var recipient in allies) applications.Add((recipient, status));
            }
        }
        var seen = new HashSet<(int Order, int Status)>();
        foreach (var (recipient, status) in applications)
        {
            if (!seen.Add((recipient.Order, status.Id))) continue;
            _opening.AddRange(_statuses.Apply(recipient.Order, status));
        }
    }

    /// <summary>
    /// The regular quartz 缚魔 family: at battle start each wearer rolls its chance per living
    /// enemy, then the enemy's status_group resistance, and applies SPD/MOV downs for the status
    /// row's default duration.
    /// </summary>
    private void ApplyRegularQuartzStartEffects()
    {
        foreach (var source in _units.Where(unit => !unit.Enemy && unit.Alive))
        {
            foreach (var effect in source.Member.RegularQuartzEffects
                .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.StartDebuff))
            {
                foreach (var enemy in _units.Where(unit => unit.Enemy && unit.Alive))
                {
                    if (Rng.Next(100) >= effect.Chance) continue;
                    ApplyRegularQuartzDebuff(source, enemy, 125, 2, effect.Spd);
                    if (effect.Mov > 0)
                        ApplyRegularQuartzDebuff(source, enemy, 128, 1, effect.Mov);
                }
            }
        }
    }

    private void ApplyRegularQuartzDebuff(Unit source, Unit enemy, int statusId, int valueType,
        int value)
    {
        var row = BattleTiming.StatusOf(statusId)
            ?? throw new InvalidOperationException(
                $"regular quartz status {statusId} is not in the exported rows");
        var turns = row.Params.Count > 0 && row.Params[0] > 0 ? row.Params[0] : 3;
        var status = new BattleTiming.Status(row.Id, row.Case,
            [turns, valueType, value, 0, 0, 0], row.Flags, row.Attr);
        var resist = BattleTiming.StatusResistChanceFor(enemy.RoleId, status.Id, status.Case);
        _opening.AddRange(_statuses.TryApply(enemy.Order, status, source.Order, resist, Rng).Replies);
    }

    /// <summary>
    /// The sleep title rolls once per living enemy: the effect's own percent first, then the
    /// enemy's status_group resistance, the same pair a hostile skill's status goes through.
    /// </summary>
    private void ApplyMasterQuartzSleep(Unit source, MasterQuartzTables.Effect effect)
    {
        var status = MasterQuartzStatus(effect);
        foreach (var enemy in _units.Where(unit => unit.Enemy && unit.Alive))
        {
            if (Rng.Next(100) >= effect.Amount) continue;
            var resist = BattleTiming.StatusResistChanceFor(enemy.RoleId, status.Id, status.Case);
            _opening.AddRange(_statuses.TryApply(enemy.Order, status, source.Order, resist, Rng).Replies);
        }
    }

    /// <summary>A start heal is a resource change, not a status: role_update's twin is S2CAttrUpdate.</summary>
    private void ApplyMasterQuartzHeals()
    {
        foreach (var unit in _units.Where(candidate => !candidate.Enemy && candidate.Alive))
        {
            foreach (var effect in unit.Member.MasterQuartzEffects
                .Where(effect => effect.Kind == MasterQuartzTables.EffectKind.HealHp &&
                                 effect.Trigger == MasterQuartzTables.TriggerKind.Start))
            {
                var healed = Math.Min(MaxHpOf(unit), unit.Hp + effect.Amount);
                if (healed == unit.Hp) continue;
                unit.Hp = healed;
                _opening.Add(AttributeUpdate(unit.Order, BattleTiming.RoleAttributeIds["Hp"], healed));
            }
        }
    }

    private static BattleTiming.Status MasterQuartzStatus(MasterQuartzTables.Effect effect)
    {
        var row = BattleTiming.StatusOf(effect.StatusId)
            ?? throw new InvalidOperationException(
                $"master quartz status {effect.StatusId} is not in the exported rows");
        return new BattleTiming.Status(row.Id, row.Case, effect.Params, row.Flags, row.Attr);
    }

    /// <summary>
    /// Crisis / heavy-wound checks after HP loss. The per-battle limit counts the proc, not the
    /// resist: an attempt the target resists still spends the battle's allowance. Status frames go
    /// into <paramref name="frames"/>; the returned BattleAttackInfos carry every resource the same
    /// beat must show (CP/EP gains and the party heal), because a bare AttrUpdate never refreshes
    /// the HUD.
    /// </summary>
    private List<object> MasterQuartzHpTriggers(List<SyncChannels.Reply> frames)
    {
        var resources = new List<object>();
        foreach (var unit in _units.Where(candidate => !candidate.Enemy && candidate.Alive))
        {
            if (unit.Member.MasterQuartzEffects.Count == 0) continue;
            var maxHp = MaxHpOf(unit);
            foreach (var effect in unit.Member.MasterQuartzEffects)
            {
                if (effect.Trigger == MasterQuartzTables.TriggerKind.Start || effect.OnHit) continue;
                if (effect.HpBelow <= 0 || unit.Hp * 100 > maxHp * effect.HpBelow) continue;
                if (!MasterQuartzCanTrigger(unit, effect)) continue;
                MasterQuartzMarkTriggered(unit, effect);
                switch (effect.Kind)
                {
                    case MasterQuartzTables.EffectKind.Status:
                    {
                        frames.AddRange(_statuses.Apply(unit.Order, MasterQuartzStatus(effect)));
                        if (effect.SelfHeal > 0)
                        {
                            var maximum = MaxHpOf(unit);
                            var heal = Math.Min(maximum - unit.Hp, effect.SelfHeal);
                            if (heal > 0)
                            {
                                unit.Hp += heal;
                                resources.Add(ResourceInfo(unit, AtBonusSkill, heal, 0, 0));
                            }
                        }
                        var cpBefore = unit.Cp;
                        var epBefore = unit.Ep;
                        unit.Cp = Math.Min(unit.MaxCp, unit.Cp + effect.Cp);
                        unit.Ep = Math.Min(MaxEpOf(unit), unit.Ep + effect.Ep);
                        if (unit.Cp != cpBefore || unit.Ep != epBefore)
                            resources.Add(ResourceInfo(unit, AtBonusSkill, 0,
                                unit.Ep - epBefore, unit.Cp - cpBefore));
                        break;
                    }
                    case MasterQuartzTables.EffectKind.HealParty:
                    {
                        foreach (var ally in _units.Where(other => !other.Enemy && other.Alive &&
                                                                    other.Order != unit.Order))
                        {
                            var maximum = MaxHpOf(ally);
                            var heal = Math.Min(maximum - ally.Hp, maximum * effect.HealPct / 100);
                            if (heal <= 0) continue;
                            ally.Hp += heal;
                            resources.Add(ResourceInfo(ally, AtBonusSkill, heal, 0, 0));
                        }
                        break;
                    }
                    case MasterQuartzTables.EffectKind.InstantDeath:
                    {
                        // The crisis only arms the chance; each later attack rolls it.
                        unit.PinchInstantDeathChance =
                            Math.Max(unit.PinchInstantDeathChance, effect.Amount);
                        break;
                    }
                }
            }
        }
        return resources;
    }

    /// <summary>
    /// The on-hit half of the master quartz: the heavy-wound DEF-down attempt and the crisis-time
    /// instant-death roll. Instant death is an ailment like petrify/poison: the roll is the proc,
    /// then the target's status_group resistance is checked before the status lands, and a landed
    /// status is what kills (the caller drops the victim's HP so the same hit's role_update shows 0).
    /// </summary>
    private (List<SyncChannels.Reply> Replies, List<BattleTiming.Status> Statuses, bool Killed)
        MasterQuartzOnHit(Unit source, Unit victim)
    {
        var replies = new List<SyncChannels.Reply>();
        var statuses = new List<BattleTiming.Status>();
        var killed = false;
        if (source.Enemy || source.Member.MasterQuartzEffects.Count == 0)
            return (replies, statuses, false);
        var maxHp = MaxHpOf(source);
        foreach (var effect in source.Member.MasterQuartzEffects)
        {
            if (effect.Trigger == MasterQuartzTables.TriggerKind.Start) continue;
            if (effect.OnHit)
            {
                if (effect.HpBelow <= 0 || source.Hp * 100 > maxHp * effect.HpBelow) continue;
                if (!MasterQuartzCanTrigger(source, effect)) continue;
                MasterQuartzMarkTriggered(source, effect);
                var status = MasterQuartzStatus(effect);
                var resist = BattleTiming.StatusResistChanceFor(victim.RoleId, status.Id, status.Case);
                var applied = _statuses.TryApply(victim.Order, status, source.Order, resist, Rng);
                replies.AddRange(applied.Replies);
                if (applied.Applied) statuses.Add(status);
                continue;
            }
            if (effect.Kind != MasterQuartzTables.EffectKind.InstantDeath ||
                source.PinchInstantDeathChance <= 0 || !victim.Alive ||
                _statuses.HasCase(victim.Order, BattleStatuses.Case.ImmuneDeath)) continue;
            if (Rng.Next(100) >= source.PinchInstantDeathChance) continue;
            var death = MasterQuartzStatus(effect);
            var deathResist = BattleTiming.StatusResistChanceFor(victim.RoleId, death.Id, death.Case);
            var landed = _statuses.TryApply(victim.Order, death, source.Order, deathResist, Rng);
            replies.AddRange(landed.Replies);
            if (!landed.Applied) continue;
            statuses.Add(death);
            killed = true;
        }
        return (replies, statuses, killed);
    }

    /// <summary>
    /// The regular quartz on-hit families. 之刃 puts an ailment on the victim and 之牙 lowers one
    /// attribute, each with the quartz's printed chance and then the victim's status_group
    /// resistance. 妨害 clears the victim's chant outright. Only normal attacks reach here: the
    /// caller checks the folded SkillType is Attack.
    /// </summary>
    private void RegularQuartzOnHit(Unit source, Unit victim, int index, bool[] cancels,
        List<SyncChannels.Reply> landed, List<BattleTiming.Status>[] landedStatuses)
    {
        foreach (var effect in source.Member.RegularQuartzEffects)
        {
            if (effect.Kind == RegularQuartzTables.EffectKind.Interrupt)
            {
                if (StatusChanceEnabled && Rng.Next(100) >= effect.Chance) continue;
                if (victim.Chant is null) continue;
                victim.Chant = null;
                victim.ChantTargets = null;
                victim.ChantX = null;
                victim.ChantY = null;
                cancels[index] = true;
                continue;
            }
            if (effect.Kind != RegularQuartzTables.EffectKind.Status) continue;
            if (StatusChanceEnabled && Rng.Next(100) >= effect.Chance) continue;
            var row = BattleTiming.StatusOf(effect.StatusId);
            if (row is null) continue;
            var status = new BattleTiming.Status(row.Id, row.Case, effect.Params ?? row.Params,
                row.Flags, row.Attr);
            var resist = BattleTiming.StatusResistChanceFor(victim.RoleId, status.Id, status.Case);
            var applied = _statuses.TryApply(victim.Order, status, source.Order, resist, Rng);
            landed.AddRange(applied.Replies);
            if (applied.Applied) landedStatuses[index].Add(status);
        }
    }

    /// <summary>
    /// The 「回避时」 passive: the defender's own effect rolls its printed chance and, on a pass,
    /// arms the next attack as critical. The engine has no crit-rate stat, so NextCritical is the
    /// only critical path a percentage can feed.
    /// </summary>
    private void MasterQuartzEvadeCrit(Unit victim)
    {
        if (victim.Enemy) return;
        foreach (var effect in victim.Member.MasterQuartzEffects)
        {
            if (effect.Kind != MasterQuartzTables.EffectKind.EvadeCrit) continue;
            if (Rng.Next(100) < effect.Amount) victim.NextCritical = true;
        }
    }

    private const int EnemyEvadeDamageUpStatus = 724;

    /// <summary>
    /// The enemy's 「回避后伤害上升」 bonus: status 724 is the shipped 1068
    /// IncreaseTotalDamageBySkillType row (params: DamageType, SkillType, Min, Max). Re-applying the
    /// same id refreshes instead of stacking, which is what the status pool already does.
    /// </summary>
    private BattleTiming.Status ApplyEnemyEvadeDamageUp(Unit victim, Unit source, int percent,
        List<SyncChannels.Reply> frames)
    {
        var row = BattleTiming.StatusOf(EnemyEvadeDamageUpStatus)
            ?? throw new InvalidOperationException(
                $"enemy_evade damage-up status {EnemyEvadeDamageUpStatus} is not in the exported status table");
        var status = new BattleTiming.Status(row.Id, row.Case,
            [0, 0, 0, percent, percent, 0], row.Flags, row.Attr)
        {
            Icon = row.Icon,
            EventCounterCap = row.EventCounterCap,
            EventCounterVisible = row.EventCounterVisible,
        };
        frames.AddRange(_statuses.Apply(victim.Order, status, source.Order));
        return status;
    }

    /// <summary>
    /// Kill rewards: attack/craft kills pay CP, art kills pay EP, and the HP/EP family pays both.
    /// The resources ride the same 225 as the hit (ResourceInfo) so the HUD refreshes; the kill
    /// count is per victim that was alive before this beat and is not now.
    /// </summary>
    /// <summary>击杀敌人时 CP 奖励 (过激杀戮·改/EX 134101-3): 普攻/战技击杀每个敌人给 CP。</summary>
    private void ApplyPassiveKillRewards(Unit unit, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> wasAlive, BattleTiming.Skill skill, List<object> resources)
    {
        if (!unit.Alive || !_killReward.TryGetValue(unit.Order, out var rule) || rule.Cp <= 0) return;
        var kills = 0;
        for (var i = 0; i < victims.Count; i++)
            if (wasAlive[i] && !victims[i].Alive) kills++;
        if (kills == 0) return;
        if (!rule.SkillTypes.Contains(ClientSkillType(skill.SubType))) return;
        if (rule.Chance is > 0 and < 100 && Rng.Next(100) >= rule.Chance) return;
        var before = unit.Cp;
        unit.Cp = Math.Min(unit.MaxCp, unit.Cp + rule.Cp * kills);
        if (unit.Cp != before)
            resources.Add(ResourceInfo(unit, AtBonusSkill, 0, 0, unit.Cp - before));
    }

    private void MasterQuartzKillRewards(Unit unit, IReadOnlyList<Unit> victims,
        IReadOnlyList<bool> wasAlive, BattleTiming.Skill skill, List<object> resources)
    {
        if (unit.Enemy || (unit.Member.MasterQuartzEffects.Count == 0 &&
                           unit.Member.RegularQuartzEffects.Count == 0)) return;
        var kills = 0;
        for (var i = 0; i < victims.Count; i++)
            if (wasAlive[i] && !victims[i].Alive) kills++;
        if (kills == 0) return;
        var skillType = ClientSkillType(skill.SubType);
        foreach (var effect in unit.Member.MasterQuartzEffects)
        {
            var applies = effect.Kind switch
            {
                MasterQuartzTables.EffectKind.KillSepithAttack => skillType is 1 or 2,
                MasterQuartzTables.EffectKind.KillSepithArt => skillType == 3,
                _ => false,
            };
            if (!applies) continue;
            for (var kill = 0; kill < kills; kill++)
            {
                if (Rng.Next(100) >= effect.Amount) continue;
                foreach (var id in SepithCurrencyIds)
                    _sepithBonus[id] = _sepithBonus.GetValueOrDefault(id) + effect.Sepith;
            }
        }
        // The regular quartz 耀脉 family procs on any kill and adds the same amount to every
        // element's sepith.
        foreach (var effect in unit.Member.RegularQuartzEffects
            .Where(effect => effect.Kind == RegularQuartzTables.EffectKind.KillSepith))
        {
            for (var kill = 0; kill < kills; kill++)
            {
                if (Rng.Next(100) >= effect.Chance) continue;
                foreach (var id in SepithCurrencyIds)
                    _sepithBonus[id] = _sepithBonus.GetValueOrDefault(id) + effect.Amount;
            }
        }
        var cp = 0;
        var ep = 0;
        var hp = 0;
        foreach (var effect in unit.Member.MasterQuartzEffects)
        {
            switch (effect.Kind)
            {
                case MasterQuartzTables.EffectKind.KillCp when skillType is 1 or 2:
                    cp += effect.Cp * kills;
                    break;
                case MasterQuartzTables.EffectKind.KillEp when skillType == 3:
                    ep += effect.Ep * kills;
                    break;
                case MasterQuartzTables.EffectKind.KillHpEp:
                    hp += effect.SelfHeal * kills;
                    ep += effect.Ep * kills;
                    break;
            }
        }
        if (cp == 0 && ep == 0 && hp == 0) return;
        var hpBefore = unit.Hp;
        var epBefore = unit.Ep;
        var cpBefore = unit.Cp;
        unit.Hp = Math.Min(MaxHpOf(unit), unit.Hp + hp);
        unit.Ep = Math.Min(MaxEpOf(unit), unit.Ep + ep);
        unit.Cp = Math.Min(unit.MaxCp, unit.Cp + cp);
        resources.Add(ResourceInfo(unit, AtBonusSkill,
            unit.Hp - hpBefore, unit.Ep - epBefore, unit.Cp - cpBefore));
    }

    /// <summary>The sepith this battle's kill passives added, merged into the victory payload.</summary>
    public IReadOnlyDictionary<int, int> SepithBonus => _sepithBonus;

    /// <summary>
    /// The victory payload with the kill passives' sepith merged into its <c>sepiths</c> map. Story
    /// boards pay that map through PayStoryBattleBeforeResult; a training/activity board's sepith is
    /// a stage gift, not enemy drops, so its payload is left as the stage built it.
    /// </summary>
    private string VictoryReward()
    {
        if (_sepithBonus.Count == 0 || _cast.Training || string.IsNullOrEmpty(_cast.Reward))
            return _cast.Reward;
        if (JsonNode.Parse(_cast.Reward) is not JsonObject reward) return _cast.Reward;
        var sepiths = reward["sepiths"] as JsonObject ?? new JsonObject();
        foreach (var (id, amount) in _sepithBonus)
        {
            var key = id.ToString();
            sepiths[key] = (sepiths[key]?.GetValue<int>() ?? 0) + amount;
        }
        reward["sepiths"] = sepiths;
        return reward.ToJsonString();
    }

    /// <summary>
    /// 灵猫's absorb: a party-wide passive, so any living ally wearing it can proc for any member.
    /// The roll is per hit; the returned share is subtracted from that hit's damage.
    /// </summary>
    private int MasterQuartzAbsorb(Unit victim, int damage)
    {
        if (victim.Enemy || damage <= 0) return 0;
        foreach (var source in _units.Where(unit => !unit.Enemy && unit.Alive))
        {
            foreach (var effect in source.Member.MasterQuartzEffects)
            {
                if (effect.Kind != MasterQuartzTables.EffectKind.Absorb) continue;
                if (Rng.Next(100) >= effect.Amount) continue;
                return damage * effect.Rate / 100;
            }
        }
        return 0;
    }

    private bool MasterQuartzCanTrigger(Unit unit, MasterQuartzTables.Effect effect) =>
        effect.Limit <= 0 ||
        _mqTriggerCounts.GetValueOrDefault((unit.Order, effect.Key)) < effect.Limit;

    private void MasterQuartzMarkTriggered(Unit unit, MasterQuartzTables.Effect effect)
    {
        if (effect.Limit <= 0) return;
        _mqTriggerCounts[(unit.Order, effect.Key)] =
            _mqTriggerCounts.GetValueOrDefault((unit.Order, effect.Key)) + 1;
    }

    /// <summary>
    /// The one BattleAttackInfo a resource tick sends: the unit is its own caster and victim, and the
    /// performance carries the absolute pools so cost_update's refresh moves the bars. The DoT tick
    /// and the periodic status restore share it; only the sign of the diffs and the presentation row
    /// differ.
    /// </summary>
    private object ResourceInfo(Unit unit, int skill, int diffHp, int diffEp, int diffCp)
    {
        var attackee = new Dictionary<string, object?>
        {
            ["show_hp_diff"] = diffHp != 0,
            ["diff_hp"] = diffHp,
            ["show_ep_diff"] = diffEp != 0,
            ["diff_ep"] = diffEp,
            ["show_cp_diff"] = diffCp != 0,
            ["diff_cp"] = diffCp,
            ["is_hit"] = true,
            ["is_critical"] = false,
            ["is_overcoming"] = false,
            ["is_guard"] = false,
            ["is_resistant"] = false,
            ["is_reflected"] = false,
            ["cancel_spell"] = false,
            ["show_mob_info"] = false,
            ["is_delay"] = false,
            ["new_position"] = null,
            ["status"] = Array.Empty<object>(),
        };
        var update = new
        {
            role_update = new Dictionary<string, object>
            {
                [unit.Order.ToString()] = new { hp = unit.Hp, ep = unit.Ep, cp = unit.Cp },
            },
            role_update_by_status = new Dictionary<string, object>(),
        };
        return new
        {
            caster = new[] { unit.Order },
            skill,
            target = TileOf(unit),
            is_opening = false,
            is_main_skill = false,
            total_damage = Math.Max(0, diffHp),
            attackees_info = new Dictionary<string, object>
            {
                [unit.Order.ToString()] = attackee,
            },
            extra_status = new Dictionary<string, object>(),
            cost_update = update,
            roles_data_update = update,
        };
    }

    private static void AddResource(List<SyncChannels.Reply> frames, Unit unit, int attribute,
        int current, int delta, int maximum)
    {
        if (delta == 0) return;
        var value = Math.Clamp(current + delta, 0, maximum);
        if (value == current) return;
        SetResource(unit, attribute, value);
        frames.Add(new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttrUpdate,
            SintArgs: [unit.Order, attribute, value]));
    }

    private static void SetResource(Unit unit, int attribute, int value)
    {
        switch (attribute)
        {
            case AttrHp: unit.Hp = value; break;
            case AttrEp: unit.Ep = value; break;
            case AttrCp: unit.Cp = value; break;
        }
    }

    private Unit Of(int order) => _units.First(unit => unit.Order == order);

    private static object TileOf(Unit unit) => new { x = unit.X, y = unit.Y };

    /// <summary>
    /// The S2CAttrUpdate frames for a board-authored stat. HandleAttrUpdate (PlayerBattle.cs:1363)
    /// writes the value straight onto BattleRoles[order], which is the same RoleData the panel and the
    /// client's own AT arithmetic read -- so HP/EP/SPD have to arrive this way, or the bar would still
    /// show what SetMobGrow derived. A ceiling implies its current value, so MaxHp also sets Hp.
    /// </summary>
    private IEnumerable<SyncChannels.Reply> AuthoredValues(Unit unit)
    {
        foreach (var (name, value) in unit.Member.AuthoredStats)
        {
            yield return AttributeUpdate(unit.Order, BattleTiming.RoleAttributeIds[name], value);
            if (name == "MaxHp") yield return AttributeUpdate(unit.Order, AttrHp, value);
            else if (name == "MaxEp") yield return AttributeUpdate(unit.Order, AttrEp, value);
        }
    }

    private static SyncChannels.Reply AttributeUpdate(int order, int attribute, int value) =>
        new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CAttrUpdate,
            SintArgs: [order, attribute, value]);

    private object ResourceUpdate(Unit unit) => new
    {
        role_update = new Dictionary<string, object>
        {
            [unit.Order.ToString()] = new { hp = unit.Hp, ep = unit.Ep, cp = unit.Cp },
        },
        role_update_by_status = StatusAttributes(unit),
    };

    /// <summary>
    /// The attributes this unit's statuses have rewritten, in the shape PlayerRole.UpdateRoleByStatus
    /// (:1296) stores: it writes new_value straight onto RoleData and reads nothing else, so the server
    /// owes it the composed number and owes it again when the status that moved it is gone. Only the
    /// attributes whose value actually differs from what the client was last told are named, so a frame
    /// with nothing to say sends an empty dictionary.
    /// </summary>
    private Dictionary<string, object> StatusAttributes(Unit unit)
    {
        var changed = new Dictionary<string, object>();
        foreach (var attribute in AttributesToWrite(unit))
        {
            if (RoleAttributes.BaseOf(unit.Stats, attribute) is not int baseValue) continue;
            if (Composed(unit, attribute) is not int value) continue;
            var holds = _written.TryGetValue((unit.Order, attribute), out var last) ? last : baseValue;
            if (value == holds) continue;
            if (value == baseValue) _written.Remove((unit.Order, attribute));
            else _written[(unit.Order, attribute)] = value;
            changed[attribute] = new { difference = value - holds, new_value = value };
        }
        return changed.Count == 0
            ? []
            : new Dictionary<string, object>
            {
                [unit.Order.ToString()] = new { role_update = changed, uid = unit.Uid },
            };
    }

    /// <summary>
    /// The attributes a frame may have to speak for: the ones a standing status moves, plus the ones
    /// recorded as written. The second group is how an expiry reaches the client at all -- once the pool
    /// has dropped the status nothing names the attribute any more, and the number the client is holding
    /// would stay lowered. Materialised because the loop edits the record it reads.
    /// </summary>
    private List<string> AttributesToWrite(Unit unit) =>
        [.. _statuses.AttrEffects(unit.Order).Select(entry => entry.Attr!.Attribute)
            .Concat(_written.Keys.Where(key => key.Order == unit.Order).Select(key => key.Attribute))
            .Distinct()];

    private SyncChannels.Reply EndTurn() =>
        new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndTurn,
            Json: [_timeline.ToJson(), _atBonus.ProduceTurnSlot()]);

    public bool TryFinish()
    {
        if (!Started || !Victory || Finished) return false;
        Finished = true;
        return true;
    }

    /// <summary>
    /// Retires a GM sandbox the client closed (107/102) without a scripted victory. Unlike
    /// <see cref="TryFinish"/> this needs no win, so the next sandbox can start; the script keeps its
    /// last state for logs and nothing reads it once the plan is gone.
    /// </summary>
    internal void CloseSandbox()
    {
        Finished = true;
    }

    /// <summary>
    /// Replaces the reward payload that 202 will carry. The training result's `death` count is not
    /// known when the board starts, so the victory hook recomputes the same payload just before the
    /// end-battle frame.
    /// </summary>
    internal void SetReward(string reward) => _cast = _cast with { Reward = reward };

    public IReadOnlyList<SyncChannels.Reply> ForceEnd()
    {
        if (!Started || Finished) return [];
        Victory = true;
        // A forced mid-chain win follows the same hand-off as a fought one: the next wave still
        // owns the payout and the result panel.
        if (HasNextWave)
            return [.. _statuses.EndBattle(),
                new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
                    Json: ["true", "", "[]"])];
        var paid = BeforeVictoryFrame?.Invoke() ?? [];
        return [.. _statuses.EndBattle(), .. paid,
            new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
                Json: ["true", VictoryReward(), "[]"])];
    }

    /// <summary>
    /// The 202 a resumed finished fight replays. The win's payout already left on the winning beat
    /// (the training gift/XP and the story settle), so this rebuilds only the result-panel payload;
    /// it must not run <see cref="BeforeVictoryFrame"/> again. A client that disconnected at the
    /// result screen leaves the record at AwaitingAction with Victory true (test_61), and the 214
    /// needs both the finish flag and this frame to open the result instead of a dead turn.
    /// </summary>
    internal SyncChannels.Reply VictoryEndReply() =>
        new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
            // A mid-chain win carries no result payload, exactly like its fought 202: the resumed
            // client must close through 107 into the next wave instead of opening a result panel.
            Json: ["true", HasNextWave ? "" : VictoryReward(), "[]"]);

    /// <summary>The defeat twin of <see cref="VictoryEndReply"/>; it carries no reward object.</summary>
    internal SyncChannels.Reply DefeatEndReply() =>
        new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CEndBattle,
            Json: ["false", "", "[]"]);

    private sealed class Unit(OpeningBattleCast.Member member, BattleTiming.Growth stats)
    {
        public int Order => Member.Order;
        public int RoleId => Member.RoleId;
        public int Level => Member.Level;
        public OpeningBattleCast.Member Member { get; } = member;
        public int X { get; set; } = member.X;
        public int Y { get; set; } = member.Y;
        public bool Enemy => !Member.Player;
        public BattleTiming.Growth Stats { get; } = stats;

        /// <summary>
        /// HP writes are the one place every damage path funnels through: a direct hit, an instant
        /// death, a counter and a burn tick all end here. Recording the zero crossing here keeps
        /// "战斗不能" sticky even if a later heal raises the bar again.
        /// </summary>
        public int Hp
        {
            get => _hp;
            set
            {
                _hp = value;
                if (value <= 0)
                {
                    Fell = true;
                    // CN08 r09 f_0370: the two units dropped to HP 0 show CP 0 in the same frame
                    // while EP stays at 97/99. The victim's own on-hit CP bank must not survive
                    // the kill, so Gains refuses a dead unit (below).
                    Cp = 0;
                }
            }
        }

        private int _hp;
        public bool Fell { get; private set; }
        public int Ep { get; set; }
        public int Cp { get; set; }
        public int Beat { get; set; }

        /// <summary>Whether this unit's turn clock has already been closed (a chant is two beats).</summary>
        public bool TurnClosed { get; set; }

        /// <summary>Whether the turn-start AT bonus has already been applied for this beat.</summary>
        public bool TurnStarted { get; set; }

        public bool NextCritical { get; set; }
        /// <summary>
        /// True when the action's cost was paid while CP sat at the bar's ceiling. 星杯领域's
        /// 「最大CP时两次」完全防御 and 极光之雨's 「最大CP时完全回复」 read this after Pay has
        /// already emptied the bar, so the flag has to be captured before the deduction.
        /// </summary>
        public bool CastAtMaxCp { get; set; }
        /// <summary>
        /// AT case 13: this unit's own attacks are guarded (deal nothing) for the turn. The
        /// reference stores it as at_guard[order] and reads it off the caster, not the victim.
        /// </summary>
        public bool TurnGuarded { get; set; }
        public bool NextInstantDeath { get; set; }

        /// <summary>The crisis-time instant-death chance this unit's master quartz armed, 0 when none.</summary>
        public int PinchInstantDeathChance { get; set; }

        public int? Chant { get; set; }
        public IReadOnlyList<int>? ChantTargets { get; set; }
        public int? ChantX { get; set; }
        public int? ChantY { get; set; }
        public IReadOnlyList<int> Kit => Member.Skills;
        public IReadOnlyList<int> Script => Member.Script;
        public string Uid => Member.Uid;
        public int MaxHp => Stats.MaxHp;
        public int MaxEp => Stats.MaxEp;
        public int MaxCp => 200;
        public bool Alive => Hp > 0;

        /// <summary>CP stops at the bar the client draws, and the S BREAK gate is one below it.</summary>
        public bool CpGainBlocked { get; set; }

        public void Gains(int amount)
        {
            if (!Alive || CpGainBlocked) return;
            Cp = Math.Min(MaxCp, Cp + amount);
        }
    }
}
