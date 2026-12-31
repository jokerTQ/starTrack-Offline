using System.Text.Json;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The statuses a fight is carrying, one pool per unit.
///
/// The client owns the display and the gating but not the clock. Basic-family handlers read their cap
/// off case_params[0] (Game.Player.Status.Case/Basic.cs:5) and the client prints that countdown on the
/// icon, but the attribute and delay families hardcode -1, and the only place TickCounter ever moves
/// in the whole build is PlayerStatus.HandleTickCmd (:200), driven by status cmd 515; nothing
/// decrements on its own and Status.Alive is read by nobody. Occurrence is the same story: SkillInfo
/// copies the row's `hit` and never reads it, and Game.Battle/ClientProbability.cs has no call sites,
/// so a status lands, and leaves, because this class says so.
/// The attack info's `status` array is playback only -- UIBattleStatusIconCtrl.UpdateStatus (:120-129)
/// rebuilds the icons from PlayerStatus.GetStatuses, so a pool the server never wrote to loses every
/// icon at the next rebuild.
/// </summary>
public sealed class BattleStatuses
{
    /// <summary>Game.Player.Status.StatusCase, the cases that gate what a unit may do.</summary>
    public static class Case
    {
        /// <summary>StatusCase.None (StatusCase.cs:5): the row's own marker, no handler at all.</summary>
        public const int None = 0;

        /// <summary>
        /// StatusCase.Basic (StatusCase.cs:6): the plain icon-and-tick row. A skill's add list uses
        /// it for the shell it prints in the log ("已获得状态"), so it says nothing about what the
        /// row is worth -- 4065 adds 2008 (case 1, params all zero) next to its real GainHp 509.
        /// </summary>
        public const int Basic = 1;

        public const int GainHp = 256;
        public const int LoseHp = 257;
        public const int GainEp = 258;
        public const int LoseEp = 259;
        public const int GainCp = 260;
        public const int LoseCp = 261;
        // GainDelay/LoseDelay are the skill's AT-shift adds: the client turns them into
        // SkillInfo.AffectedDelay (positive delays the victim, negative advances it) and applies
        // the number through TimeLineCtrl.ChangeDelay.
        public const int GainDelay = 262;
        public const int LoseDelay = 263;
        public const int DecreaseDef = 519;
        public const int BanCrafts = 1024;
        public const int BanArts = 1025;
        public const int BanItems = 1026;
        public const int Stun = 1040;
        public const int Petrify = 1041;
        public const int Chaos = 1042;
        public const int Blind = 1043;
        public const int Flee = 1044;
        public const int Sleep = 1045;
        public const int Toxic = 1046;
        public const int Burn = 1047;
        public const int Freeze = 1048;
        public const int Invisible = 1049;
        public const int ImmediateDeath = 1056;
        public const int Resurrect = 1057;
        public const int ImmuneDeath = 1058;
        public const int InterruptSpellingSkill = 1059;
        public const int IncreaseCritical = 538;
        public const int DecreaseCritical = 539;
        public const int IncreaseCriticalExtra = 676;
        public const int DecreaseCriticalExtra = 677;
        public const int IncreaseCriticalExtraRate = 678;
        public const int DecreaseCriticalExtraRate = 679;
        public const int IncreaseGainHp = 714;
        public const int DecreaseGainHp = 715;
        public const int ImmuneAnyDamage = 768;
        public const int ReflectAnyDamage = 769;
        public const int ImmunePhysicalDamage = 770;
        public const int ReflectPhysicalDamage = 771;
        public const int ImmuneMagicalDamage = 772;
        public const int ReflectMagicalDamage = 773;
        public const int IncreaseAllEpCostRate = 1060;
        public const int DecreaseAllEpCostRate = 1061;
        public const int IncreaseSkillHealingAmount = 1066;
        public const int DecreaseSkillHealingAmount = 1067;
        public const int IncreaseTotalDamageBySkillType = 1068;
        public const int IncreaseTotalDamageByIncreaseHp = 1069;
        public const int IncreaseTotalDamageByDecreaseHp = 1070;
        public const int IncreaseTotalDamageIfOvercoming = 1071;
        public const int IncreaseElementDamage = 710;
        public const int DecreaseElementDamage = 711;
        public const int IncreaseElementBeingDamaged = 712;
        public const int DecreaseElementBeingDamaged = 713;
        public const int DamageByCasterAttr = 1078;
        public const int IncreaseCriticalDamage = 1080;
        public const int IgnoreShield = 1090;
        public const int HurtConvertToHp = 1081;
        public const int DamageConvertToHpPassive = 1082;
        public const int DamageConvertToEpPassive = 1083;
        public const int DamageConvertToCpPassive = 1084;
        public const int DamageConvertToHp = 1085;
        public const int DamageConvertToEp = 1086;
        public const int DamageConvertToCp = 1087;
        public const int Observe = 1285;
        public const int SingleTaunt = 1088;
        public const int AreaTaunt = 1089;
    }

    /// <summary>Game.Player.Role/RoleStatusFlag.cs -- the numbers the client's wheel and AI check.</summary>
    private static class Flag
    {
        public const string BanArts = "BanArts";
        public const string BanCrafts = "BanCrafts";
        public const string BanItem = "BanItem";
        public const string Unactionable = "Unactionable";
        public const string Chaos = "Chaos";
        public const string Invisible = "Invisible";
        public const string ImmuneDeath = "ImmuneDeath";
        public const string SingleTaunt = "SingleTaunt";
        public const string AreaTaunt = "AreaTaunt";
    }

    /// <summary>
    /// Which flags a case sets. The client has no such table -- StatusCase handlers are data holders
    /// and every gate reads RoleStatusFlag -- so this is the case name read against the flag name.
    /// </summary>
    private static readonly IReadOnlyDictionary<int, string[]> CaseFlags =
        new Dictionary<int, string[]>
        {
            [Case.BanCrafts] = [Flag.BanCrafts],
            [Case.BanArts] = [Flag.BanArts],
            [Case.BanItems] = [Flag.BanItem],
            [Case.Stun] = [Flag.Unactionable],
            [Case.Petrify] = [Flag.Unactionable],
            [Case.Sleep] = [Flag.Unactionable],
            [Case.Freeze] = [Flag.Unactionable],
            [Case.Chaos] = [Flag.Chaos],
            [Case.Invisible] = [Flag.Invisible],
            [Case.ImmuneDeath] = [Flag.ImmuneDeath],
            [Case.SingleTaunt] = [Flag.SingleTaunt],
            [Case.AreaTaunt] = [Flag.AreaTaunt],
        };

    /// <summary>One live status. The wire shape is Game.Player.Status/Status.cs:16-26.</summary>
    public sealed class Entry(int id, int @case, IReadOnlyList<int> caseParams, int flags,
        BattleTiming.AttrEffect? attr, int? sourceOrder = null, int tickCounter = 0,
        bool sticky = false, int eventCounter = 0, int eventCounterCap = 0,
        bool eventCounterVisible = false, int excludingGroup = 0)
    {
        public int Id { get; } = id;
        public int Case { get; } = @case;
        public IReadOnlyList<int> CaseParams { get; } = caseParams;
        public int Flags { get; } = flags;
        public int ExcludingGroup { get; } = excludingGroup;

        /// <summary>The attribute this case rewrites, or null when it only gates behaviour.</summary>
        public BattleTiming.AttrEffect? Attr { get; } = attr;

        /// <summary>
        /// The unit that applied this status, when it matters. Taunt is the first user: the client's
        /// Status payload has no caster field, so the server has to remember who the taunted unit
        /// must turn on.
        /// </summary>
        public int? SourceOrder { get; } = sourceOrder;

        /// <summary>
        /// A standing trait rather than a one-shot shield. A monster's own passive (add_skills) grants
        /// its guard/absorb for the whole fight -- 骷髅战士 keeps 物理完全防御 after blocking a blow,
        /// 寒冰至尊 keeps 魔法反弹 after returning one -- so blocking a hit must not take the row off
        /// the pool. Only the arts that promise 「一次」 (123/1123 金刚石屏障, 321/1321 反射屏障) and the
        /// crisis/title rows are spent, and those are applied without this flag.
        /// </summary>
        public bool Sticky { get; } = sticky;

        /// <summary>
        /// Status's own field default is -1, but the value on the wire is the one that counts, and
        /// CheckTickCounter keeps a status alive while tick &lt; cap. Opening at 0 is what makes a cap
        /// of 3 read as three turns of its owner; opening at -1 would quietly buy a fourth.
        /// </summary>
        public int TickCounter { get; private set; } = tickCounter;

        /// <summary>
        /// R_DesignStatusRow's event counter, the number UIStatusIcon prints when the row marks it
        /// visible. Starting at 0 (not the client's -1 field default) is what makes 战鬼体魄·改's cap
        /// 3 read as three uses; the old hardcoded -1 made the badge show cap + 1 = 4. A guarded hit
        /// raises it once.
        /// </summary>
        public int EventCounter { get; private set; } = eventCounter;

        public int EventCounterCap { get; } = eventCounterCap;
        public bool EventCounterVisible { get; } = eventCounterVisible;
        public bool EventExpired => EventCounterCap > 0 && EventCounter >= EventCounterCap;

        public void AdvanceEvent() => EventCounter++;

        /// <summary>
        /// The row's first case parameter, which is what <c>Basic.TickCounterCap</c> returns and so
        /// what the client's icon badge counts down from. The attribute and delay handlers
        /// (GainOrLoseAttr.cs:38, GainOrLoseDelay.cs:16) override the cap to -1 instead, so those
        /// icons never show a countdown -- the number here is then only this class's own clock and
        /// taking the status off is entirely the server's call. Status.Alive reads the same rule but
        /// has no consumers anywhere in the client, so nothing self-expires.
        /// </summary>
        public int TickCap => CaseParams.Count > 0 ? CaseParams[0] : 0;

        /// <summary>
        /// A status ages only when its own context row says it does: StatusContextFlag
        /// TickOrEventOnBattle is the column that names which statuses the original server ticks
        /// during a fight, and the 382 rows without it (dungeon markers that merely travel into a
        /// battle) are not among them. A positive cap is still needed, because the attribute and
        /// delay families override the client's cap to -1 and so have no countdown to advance.
        /// </summary>
        public bool Timed => (Flags & StatusContext.TickOrEventOnBattle) != 0 && TickCap > 0;

        public bool Expired => Timed && TickCounter >= TickCap;

        public void Tick() => TickCounter++;

        public string Json => JsonSerializer.Serialize(new
        {
            id = Id,
            case_params = CaseParams,
            tick_counter = TickCounter,
            event_counter = EventCounter,
        });
    }

    private sealed record Holder(string Uid, List<Entry> Entries);

    private readonly Dictionary<int, Holder> _pools = [];

    /// <summary>The board order to uid map the client keys its pools by: role id for the guests, mob uid for the boss.</summary>
    public void Register(int order, string uid) => _pools[order] = new Holder(uid, []);

    /// <summary>Every pool with its live entries and tick counters, for a battle snapshot.</summary>
    internal List<StatusPoolSnapshot> SnapshotPools() =>
        _pools.OrderBy(pair => pair.Key).Select(pair => new StatusPoolSnapshot(
            pair.Key, pair.Value.Uid,
            pair.Value.Entries.Select(entry => new StatusEntrySnapshot(
                entry.Id, entry.Case, [.. entry.CaseParams], entry.Flags, entry.TickCounter,
                entry.SourceOrder,
                entry.Attr is { } attr
                    ? new AttrEffectSnapshot(attr.Attribute, attr.Add, attr.TypeAt, attr.ValueAt)
                    : null, entry.Sticky, entry.EventCounter, entry.EventCounterCap,
                entry.EventCounterVisible)).ToList())).ToList();

    /// <summary>
    /// The 513/213 frames a resumed login needs after 214: RoleData.status_flag alone only sets the
    /// wheel gates, while the icons and countdowns are rebuilt from PlayerStatus's own pool.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> ResumeFrames()
    {
        var frames = new List<SyncChannels.Reply>();
        foreach (var pool in _pools.OrderBy(pair => pair.Key))
        {
            if (pool.Value.Entries.Count == 0) continue;
            foreach (var entry in pool.Value.Entries) frames.Add(Append(pool.Key, entry));
            frames.Add(Flags(pool.Key));
        }
        return frames;
    }

    /// <summary>Replaces every pool from a snapshot; the caller has already rebuilt the units.</summary>
    internal void RestorePools(IReadOnlyList<StatusPoolSnapshot> pools)
    {
        _pools.Clear();
        foreach (var pool in pools)
        {
            var entries = pool.Entries.Select(entry => new Entry(
                entry.Id, entry.Case, entry.Params, entry.Flags,
                entry.Attr is { } attr
                    ? new BattleTiming.AttrEffect(attr.Attribute, attr.Add, attr.TypeAt, attr.ValueAt)
                    : null,
                entry.SourceOrder, entry.TickCounter, entry.Sticky,
                entry.EventCounter, entry.EventCounterCap, entry.EventCounterVisible,
                BattleTiming.StatusOf(entry.Id)?.ExcludingGroup ?? 0)).ToList();
            _pools[pool.Order] = new Holder(pool.Uid, entries);
        }
    }

    /// <summary>Exact-id presence check for marker statuses.</summary>
    public bool HasStatus(int order, int statusId) =>
        _pools[order].Entries.Any(entry => entry.Id == statusId);

    /// <summary>
    /// 1064/1065 IncreaseOrDecreaseAllElementSkillTarry: case_params = [duration, SkillType, rate].
    /// Positive rate slows, negative speeds; SkillType follows the client enum (0 Any, 1 Attack,
    /// 2 Craft, 3 Art, 4 AttackOrCraft, 5 AttackOrArt, 6 CraftOrArt).
    /// </summary>
    public int SkillTarryRate(int order, int skillType)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is not (1064 or 1065) || entry.CaseParams.Count < 3) continue;
            var wanted = entry.CaseParams[1];
            var matches = wanted switch
            {
                0 => true,
                1 => skillType == 1,
                2 => skillType == 2,
                3 => skillType == 3,
                4 => skillType is 1 or 2,
                5 => skillType is 1 or 3,
                6 => skillType is 2 or 3,
                _ => false,
            };
            if (!matches) continue;
            rate += entry.Case == 1064 ? entry.CaseParams[2] : -entry.CaseParams[2];
        }
        return rate;
    }

    /// <summary>
    /// 1072/1073 (element-specific) and 1074/1075 (all-element) spell-tarry modifiers. Params:
    /// 1072/3 [duration, element, rate], 1074/5 [duration, rate]. Positive slows, negative speeds.
    /// </summary>
    public int SpellTarryRate(int order, int element)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is 1074 or 1075 && entry.CaseParams.Count >= 2)
                rate += entry.Case == 1074 ? entry.CaseParams[1] : -entry.CaseParams[1];
            else if (entry.Case is 1072 or 1073 && entry.CaseParams.Count >= 3 &&
                     entry.CaseParams[1] == element)
                rate += entry.Case == 1072 ? entry.CaseParams[2] : -entry.CaseParams[2];
        }
        return rate;
    }

    /// <summary>556/557 Increase/DecreaseAllElementAdd: signed all-element Add delta (percent points).</summary>
    public int AllElementAddPercent(int order)
    {
        var total = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is not (556 or 557) || entry.CaseParams.Count < 3) continue;
            var sign = entry.Case == 556 ? 1 : -1;
            total += sign * entry.CaseParams[2];
        }
        return total;
    }

    public IReadOnlyList<Entry> Of(int order) => _pools[order].Entries;

    /// <summary>
    /// The statuses on this unit that rewrite one of its numbers. The client never adds them up: the
    /// IncreaseOrDecreaseAttr handlers have no consumers, and PlayerRole.UpdateRoleByStatus (:1296)
    /// just writes whatever new_value the frame carries, so whatever the pool holds is the whole truth
    /// of the attribute and the composition is the caller's.
    /// </summary>
    public IEnumerable<Entry> AttrEffects(int order) =>
        _pools[order].Entries.Where(entry => entry.Attr is not null);

    /// <summary>
    /// The three damage-over-time cases and their share of max HP, applied after the affected
    /// unit's own action. The official Japanese wiki's 戦闘 page states 毒 7%, 炎傷 10% and 凍結
    /// 13% of max HP (https://akatuki.swiki.jp/index.php?戦闘); the private server's 5/6/7% was a
    /// misread, and the CN01 clown's 2500 tick only closes with 10% of its 25000 HP.
    /// </summary>
    private static readonly (int Case, int Percent)[] DotCases =
    [
        (Case.Toxic, BattleRules.Dot.Toxic),
        (Case.Burn, BattleRules.Dot.Burn),
        (Case.Freeze, BattleRules.Dot.Freeze),
    ];

    /// <summary>One DoT tick: the case, the HP removed, and the HP before/after.</summary>
    public sealed record DotHit(int Case, int Damage, int HpBefore, int HpAfter);

    /// <summary>
    /// The end-of-action damage the unit's poison/burn/freeze rows owe. Each case is applied once
    /// even if the pool holds duplicate rows (the client's _status_entry finds the first row for a
    /// case). A DoT tick can empty the bar: the user confirmed the live game kills with sustained
    /// damage, so the HP may fall to 0 (the private server's 1-HP floor was not authoritative). A
    /// dead-or-empty unit takes nothing.
    /// </summary>
    public IReadOnlyList<DotHit> DotDamage(int order, int hp, int maxHp)
    {
        var hits = new List<DotHit>();
        if (hp <= 0 || maxHp <= 0) return hits;
        foreach (var (caseId, percent) in DotCases)
        {
            if (!_pools[order].Entries.Any(entry => entry.Case == caseId)) continue;
            var damage = Math.Max(1, (int)MathF.Round(maxHp * percent / 100f));
            var after = Math.Max(0, hp - damage);
            var applied = hp - after;
            if (applied <= 0) continue;
            hits.Add(new DotHit(caseId, applied, hp, after));
            hp = after;
            if (hp <= 0) break;
        }
        return hits;
    }

    /// <summary>
    /// The resource half of the status clock. StatusCase.GainHp/LoseHp/GainEp/LoseEp/GainCp/LoseCp
    /// carry params [type, amount]: type 1 is a point value, type 2 a percentage of the resource's
    /// ceiling. The client's handlers are data shells (the server owns this arithmetic), so this is
    /// the only place the current HP/EP/CP can move from a status.
    /// </summary>
    /// <summary>
    /// The six resource cases are the immediate half of a status, not a per-turn regeneration.
    /// GainOrLoseAttr overrides TickCounterCap to -1 in the client (GainOrLoseAttr.cs:34), so the
    /// icon has no countdown, and the reference resolves the case while the hit is being played
    /// (`_apply_resource_cases` in battle.py). The turn-end path must not pay them again.
    /// </summary>
    public static bool IsResourceCase(int caseId) =>
        caseId is Case.GainHp or Case.LoseHp or Case.GainEp or Case.LoseEp or Case.GainCp
            or Case.LoseCp;

    /// <summary>Gain carries the magnitude, Lose negates it; types 3/4 ignore the sign.</summary>
    public static int ResourceSign(int caseId) =>
        caseId is Case.GainHp or Case.GainEp or Case.GainCp ? 1 : -1;

    /// <summary>
    /// battle.py's _resource_delta: value types 1/2 are a signed point/percent amount, 3/4 are the
    /// absolute value to move to (the sign does not apply). Percent branches round the same way the
    /// client's Mathf.Round does (banker's), and the result is clamped into the pool.
    /// </summary>
    public static int ResourceValue(int current, int maximum, IReadOnlyList<int> parameters,
        int sign)
    {
        if (parameters.Count < 2) return current;
        var type = parameters[0];
        var value = parameters[1];
        var delta = type switch
        {
            AttrValueType.ToPoint => value - current,
            AttrValueType.ToPercent => (int)Math.Round(maximum * value / 100.0) - current,
            AttrValueType.Percent => sign * (int)Math.Round(maximum * value / 100.0),
            _ => sign * value,
        };
        return Math.Clamp(current + delta, 0, maximum);
    }

    /// <summary>
    /// True when this unit may not take an action this turn. Stun/Petrify/Sleep/Freeze are the
    /// cases that make the unit skip; Chaos is deliberately not here -- the client hands a chaotic
    /// unit to AI, and the server still owes it a beat.
    /// </summary>
    public bool BlocksAction(int order) =>
        _pools[order].Entries.Any(entry =>
            entry.Case == Case.Stun || entry.Case == Case.Petrify ||
            entry.Case == Case.Sleep || entry.Case == Case.Freeze);

    /// <summary>
    /// One parameter of the first live status carrying this case, or 0. Blind uses this: the
    /// client's status row keeps the hit penalty in case_params[1] (30 in the shipped row), and the
    /// server's hit roll is the only place that number is read.
    /// </summary>
    public int ParamOf(int order, int caseId, int index) =>
        _pools[order].Entries
            .Where(entry => entry.Case == caseId)
            .Select(entry => entry.CaseParams.Count > index ? entry.CaseParams[index] : 0)
            .FirstOrDefault();

    /// <summary>
    /// The unit a taunt forces this unit to attack, or null. The most recently applied taunt wins;
    /// a taunt whose source is no longer on the board is ignored by the caller.
    /// </summary>
    public int? TaunterOf(int order) =>
        _pools[order].Entries.LastOrDefault(entry =>
            entry.Case == Case.SingleTaunt || entry.Case == Case.AreaTaunt)?.SourceOrder;

    /// <summary>
    /// Take one exact status id off a unit. Commands need this because several unrelated buffs share
    /// a case (IncreaseStr etc.), so removing by case would strip the wrong one.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> RemoveStatus(int order, int statusId)
    {
        var holder = _pools[order];
        var removed = holder.Entries.Where(entry => entry.Id == statusId).ToList();
        if (removed.Count == 0) return [];
        var replies = new List<SyncChannels.Reply>();
        foreach (var entry in removed)
        {
            holder.Entries.Remove(entry);
            replies.Add(Remove(order, entry));
        }
        replies.Add(Flags(order));
        return replies;
    }

    /// <summary>Remove every status id in a named-effect status_group (e.g. 612 可憐な羽).</summary>
    public IReadOnlyList<SyncChannels.Reply> RemoveGroup(int order, int groupId)
    {
        var members = BattleTiming.StatusGroupMembers(groupId);
        var holder = _pools[order];
        var removed = holder.Entries.Where(entry => members.Contains(entry.Id)).ToList();
        if (removed.Count == 0) return [];
        var replies = new List<SyncChannels.Reply>();
        foreach (var entry in removed)
        {
            holder.Entries.Remove(entry);
            replies.Add(Remove(order, entry));
        }
        replies.Add(Flags(order));
        return replies;
    }

    /// <summary>
    /// Take every status of these cases off a unit and tell the client. Damage breaks Sleep and
    /// Freeze; the caller decides which cases a hit wakes, so the rule stays next to the hit.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> RemoveCases(int order, params int[] cases)
    {
        var holder = _pools[order];
        var removed = holder.Entries.Where(entry => cases.Contains(entry.Case)).ToList();
        if (removed.Count == 0) return [];
        var replies = new List<SyncChannels.Reply>();
        foreach (var entry in removed)
        {
            holder.Entries.Remove(entry);
            replies.Add(Remove(order, entry));
        }
        replies.Add(Flags(order));
        return replies;
    }

    /// <summary>
    /// The chance a skill's add carries for an ailment-type status. The six add params are the
    /// status's own override; for the control family the first one is the printed chance in tenths
    /// (全身麻醉's [3] = 30%), and the client's own description follows the same scale. A family
    /// with no entry here lands at 100%, so buffs/attribute rows are not gated by their first
    /// parameter. The caller multiplies this by the target's own resistance roll.
    /// </summary>
    public static int? OccurrenceChance(int @case, IReadOnlyList<int> caseParams) => @case switch
    {
        Case.Stun or Case.Petrify or Case.Chaos or Case.Blind or Case.Flee or Case.Sleep or
        Case.Toxic or Case.Burn or Case.Freeze or Case.BanCrafts or Case.BanArts or Case.BanItems
            => caseParams.Count > 0 && caseParams[0] > 0
                ? Math.Clamp(caseParams[0] * 10, 0, 100)
                : null,
        // 141's add carries no duration; the export copies the printed "N%概率" from the skill text
        // into params[0] as a percent (20 = 20%), not the control family's tenths. A row without a
        // printed number stays null: the status still lands, but the attack path will not kill
        // without a chance on record.
        Case.ImmediateDeath
            => caseParams.Count > 0 && caseParams[0] > 0
                ? Math.Clamp(caseParams[0], 0, 100)
                : null,
        _ => null,
    };

    /// <summary>
    /// The result of one status roll. <see cref="Applied"/> is false when the target resisted, in
    /// which case <see cref="Replies"/> is empty and the caller must not send an Append.
    /// </summary>
    public sealed record ApplyResult(bool Applied, IReadOnlyList<SyncChannels.Reply> Replies);

    /// <summary>One passive immunity clause: a chance roll against a set of status cases/ids.</summary>
    public sealed record ImmunityRule(int Chance, IReadOnlySet<int> Cases, IReadOnlySet<int> Statuses);

    private readonly Dictionary<int, List<ImmunityRule>> _immunities = [];
    private readonly Dictionary<int, List<(IReadOnlySet<int> Cases, int Left)>> _timedImmunities = [];

    /// <summary>临时状态异常免疫（按该单位自己的回合结算递减；免死触发后的延迟免疫等）。</summary>
    public void AddTimedImmunity(int order, IEnumerable<int> cases, int turns)
    {
        if (turns <= 0) return;
        if (!_timedImmunities.TryGetValue(order, out var list))
            _timedImmunities[order] = list = [];
        list.Add((cases.ToHashSet(), turns));
    }
    private readonly List<(int Marker, HashSet<int> Cases)> _markerImmunities = [];

    /// <summary>
    /// Registers a passive immunity on one board order. 无眠守护 immune to Sleep 30/50/100%,
    /// 天堂之眼 to BanArts 30/50/100%, 天堂之愿 to 新月护罩's haste status 9061, 一心不乱 to Chaos,
    /// 鋼の聖女 to all ailments and debuffs. Rules are deduplicated because a support passive reaches
    /// every party member's skill list.
    /// </summary>
    public void AddImmunity(int order, IEnumerable<int> cases, IEnumerable<int> statuses, int chance)
    {
        if (chance <= 0) return;
        var caseSet = cases.ToHashSet();
        var statusSet = statuses.ToHashSet();
        if (caseSet.Count == 0 && statusSet.Count == 0) return;
        if (!_immunities.TryGetValue(order, out var rules))
            _immunities[order] = rules = [];
        if (rules.Any(rule => rule.Chance == chance && rule.Cases.SetEquals(caseSet) &&
                              rule.Statuses.SetEquals(statusSet)))
            return;
        rules.Add(new ImmunityRule(chance, caseSet, statusSet));
    }

    /// <summary>A temporary immunity marker (e.g. 9894): while present, statuses of the listed cases are blocked.</summary>
    public void AddMarkerImmunity(int marker, IEnumerable<int> cases)
    {
        if (marker <= 0) return;
        _markerImmunities.Add((marker, cases.ToHashSet()));
    }

    private bool Immune(int order, BattleTiming.Status status, Random rng)
    {
        foreach (var (marker, cases) in _markerImmunities)
        {
            if (cases.Contains(status.Case) && _pools[order].Entries.Any(entry => entry.Id == marker))
                return true;
        }
        if (_timedImmunities.TryGetValue(order, out var timed))
            foreach (var (cases, left) in timed)
                if (left > 0 && cases.Contains(status.Case)) return true;
        if (!_immunities.TryGetValue(order, out var rules)) return false;
        foreach (var rule in rules)
        {
            if (!rule.Cases.Contains(status.Case) && !rule.Statuses.Contains(status.Id)) continue;
            if (rule.Chance >= 100 || rng.Next(100) < rule.Chance) return true;
        }
        return false;
    }

    /// <summary>
    /// Apply one status after the target's own immunity and resistance rolls. The client never
    /// rolls this: the skill row's `hit` is copied and never read, and StatusCase handlers only
    /// hold data. Immunities (passive 「N%概率免疫X」) roll first; the resistance then comes from
    /// R_DesignStatusGroupRow through <see cref="BattleTiming.StatusResistChanceFor"/>; a chance of 0
    /// means the row has no resistance entry, so the status lands as before.
    /// </summary>
    public ApplyResult TryApply(int order, BattleTiming.Status status, int? sourceOrder,
        int resistChance, Random rng)
    {
        if (Excluded(order, status.Id)) return new ApplyResult(false, []);
        if (Immune(order, status, rng)) return new ApplyResult(false, []);
        if (resistChance > 0 && rng.Next(100) < resistChance)
            return new ApplyResult(false, []);
        return new ApplyResult(true, Apply(order, status, sourceOrder));
    }

    /// <summary>
    /// A status whose row names an excludingGroup blocks incoming members of that group (11399
    /// 妹の務め excludes group 612 可憐な羽; 11408 AT DOWN无效 excludes group 463 AT DOWN rows).
    /// </summary>
    public bool Excluded(int order, int incomingStatusId) =>
        _pools[order].Entries.Any(entry =>
            entry.ExcludingGroup > 0 &&
            BattleTiming.StatusGroupMembers(entry.ExcludingGroup).Contains(incomingStatusId));

    /// <summary>
    /// A hit's status arrives on the unit. Re-applying refreshes rather than stacks: HandleAppendCmd
    /// (:163-176) drops the append when TryGetStatus already finds the id, so the pool can only change
    /// through Remove-then-Append, which is also what resets the countdown.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> Apply(int order, BattleTiming.Status status,
        int? sourceOrder = null, bool sticky = false)
    {
        var holder = _pools[order];
        if (!sticky && Excluded(order, status.Id)) return [];
        var existing = holder.Entries.Find(entry => entry.Id == status.Id);
        var replies = new List<SyncChannels.Reply>();
        // A newly applied excluding status clears the group it excludes (command immunity removes
        // an already-landed 可憐な羽 package, AT DOWN immunity clears an existing delay row).
        if (!sticky && status.ExcludingGroup > 0)
        {
            var members = BattleTiming.StatusGroupMembers(status.ExcludingGroup);
            foreach (var gone in holder.Entries.Where(entry => members.Contains(entry.Id)).ToList())
            {
                holder.Entries.Remove(gone);
                replies.Add(Remove(order, gone));
            }
        }
        var entry = new Entry(status.Id, status.Case, status.Params, status.Flags, status.Attr,
            sourceOrder, sticky: sticky, eventCounterCap: status.EventCounterCap,
            eventCounterVisible: status.EventCounterVisible,
            excludingGroup: status.ExcludingGroup);
        if (existing is not null)
        {
            holder.Entries.Remove(existing);
            replies.Add(Remove(order, existing));
        }
        holder.Entries.Add(entry);
        replies.Add(Append(order, entry));
        replies.Add(Flags(order));
        return replies;
    }

    /// <summary>
    /// The owner's turn closed, so every timed status on it moves one step and the ones that reached
    /// their cap leave. Which statuses age is the row's own TickOrEventOnBattle flag; that they age
    /// once per turn of the affected unit is still the revival-side reading, because the client never
    /// decides when to advance and no column names whose turn boundary counts.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> TickOwner(int order)
    {
        var holder = _pools[order];
        var replies = new List<SyncChannels.Reply>();
        foreach (var entry in holder.Entries.Where(candidate => candidate.Timed).ToList())
        {
            entry.Tick();
            if (entry.Expired) replies.Add(Remove(order, entry));
            else replies.Add(Tick(order, entry));
        }
        var before = holder.Entries.Count;
        holder.Entries.RemoveAll(entry => entry.Expired);
        if (holder.Entries.Count != before) replies.Add(Flags(order));
        if (_timedImmunities.TryGetValue(order, out var timedList))
        {
            for (var i = 0; i < timedList.Count; i++)
                timedList[i] = (timedList[i].Cases, timedList[i].Left - 1);
            timedList.RemoveAll(entry => entry.Left <= 0);
        }
        return replies;
    }

    /// <summary>
    /// The fight is over, so the statuses whose context row says ClearOnBattleEnded leave the client's
    /// pool. It has to be said out loud: PlayerStatus._pools is only rebuilt on a 512 sync, and the
    /// client sends one of those at login, so anything left here would still be over the unit's head
    /// in the next battle. HandleClearCmd (:217) applies the row's own flag, so a status the table
    /// wants kept across fights stays.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> EndBattle() =>
        _pools.Values
            .Where(holder => holder.Entries.Any(entry =>
                (entry.Flags & StatusContext.ClearOnBattleEnded) != 0))
            .Select(holder => new SyncChannels.Reply(RpcChannels.S2C_PlayerStatus, StatusChannel.Clear,
                IntArgs: [(uint)StatusContext.ClearOnBattleEnded], Json: [holder.Uid]))
            .ToList();

    /// <summary>The flag dictionary the client pushes onto RoleData.StatusFlag.</summary>
    public Dictionary<string, int> FlagsOf(int order) =>
        _pools[order].Entries
            .Where(entry => CaseFlags.ContainsKey(entry.Case))
            .SelectMany(entry => CaseFlags[entry.Case])
            .GroupBy(name => name)
            .ToDictionary(group => group.Key, group => group.Count());

    /// <summary>
    /// Ao's CraftConditions mask, derived server-side from the case protocol. The client never sees
    /// this: it still receives status ids and case_params. Unmapped Ao sources (Rage, Vanish, Boost,
    /// GreenPepper) stay declared but are never set, and Dead is left to the caller that owns HP.
    /// </summary>
    [Flags]
    public enum CraftCondition
    {
        None = 0,
        Poison = 1 << 0,
        Frozen = 1 << 1,
        Landification = 1 << 2,
        Sleeping = 1 << 3,
        BanArts = 1 << 4,
        Darkness = 1 << 5,
        BanCraft = 1 << 6,
        Confusion = 1 << 7,
        Stun = 1 << 8,
        OnehitKill = 1 << 9,
        Burning = 1 << 10,
        Rage = 1 << 11,
        ArtsGuard = 1 << 12,
        CraftGuard = 1 << 13,
        MaxGuard = 1 << 14,
        Vanish = 1 << 15,
        StrUp = 1 << 16,
        DefUp = 1 << 17,
        AtsUp = 1 << 18,
        AdfUp = 1 << 19,
        DexUp = 1 << 20,
        AglUp = 1 << 21,
        MovUp = 1 << 22,
        SpdUp = 1 << 23,
        HPRecovery = 1 << 24,
        CPRecovery = 1 << 25,
        Stealth = 1 << 26,
        ArtsReflect = 1 << 27,
        Boost = 1 << 28,
        CraftReflect = 1 << 29,
        GreenPepper = 1 << 30,
        Dead = 1 << 31,
    }

    /// <summary>The live status pool folded into Ao's condition bits.</summary>
    public CraftCondition ConditionsOf(int order)
    {
        var mask = CraftCondition.None;
        foreach (var entry in _pools[order].Entries)
        {
            mask |= entry.Case switch
            {
                Case.Toxic => CraftCondition.Poison,
                Case.Freeze => CraftCondition.Frozen,
                Case.Petrify => CraftCondition.Landification,
                Case.Sleep => CraftCondition.Sleeping,
                Case.BanArts => CraftCondition.BanArts,
                Case.Blind => CraftCondition.Darkness,
                Case.BanCrafts => CraftCondition.BanCraft,
                Case.Chaos => CraftCondition.Confusion,
                Case.Stun => CraftCondition.Stun,
                Case.ImmediateDeath => CraftCondition.OnehitKill,
                Case.Burn => CraftCondition.Burning,
                Case.ImmuneAnyDamage => CraftCondition.MaxGuard,
                Case.ImmunePhysicalDamage => CraftCondition.CraftGuard,
                Case.ImmuneMagicalDamage => CraftCondition.ArtsGuard,
                Case.Invisible => CraftCondition.Stealth,
                Case.ReflectAnyDamage => CraftCondition.ArtsReflect | CraftCondition.CraftReflect,
                Case.ReflectPhysicalDamage => CraftCondition.CraftReflect,
                Case.ReflectMagicalDamage => CraftCondition.ArtsReflect,
                _ => CraftCondition.None,
            };
            if (entry.Attr is { Add: true } attr)
            {
                mask |= attr.Attribute switch
                {
                    "Str" => CraftCondition.StrUp,
                    "Def" => CraftCondition.DefUp,
                    "Ats" => CraftCondition.AtsUp,
                    "Adf" => CraftCondition.AdfUp,
                    "Dex" => CraftCondition.DexUp,
                    "Agl" => CraftCondition.AglUp,
                    "Mov" => CraftCondition.MovUp,
                    "Spd" => CraftCondition.SpdUp,
                    _ => CraftCondition.None,
                };
            }
        }
        return mask;
    }

    // DiscState.HandleDiscLock: BanCrafts locks Attack, Combat and S BREAK; BanArts locks Magic;
    // BanItem locks Item. The client never offers a button those flags lock, so a scripted or auto
    // beat must not play one either.
    public bool BansCrafts(int order) => (ConditionsOf(order) & CraftCondition.BanCraft) != 0;
    public bool BansArts(int order) => (ConditionsOf(order) & CraftCondition.BanArts) != 0;
    public bool BansItems(int order) => FlagsOf(order).ContainsKey(Flag.BanItem);

    /// <summary>Whether the pool is carrying one of these cases right now.</summary>
    public bool HasCase(int order, params int[] cases) =>
        _pools[order].Entries.Any(entry => cases.Contains(entry.Case));

    /// <summary>
    /// The conversion rate a unit carries for one family (1081 hurt-to-HP, 1082/1085 dealt-to-HP,
    /// 1083/1086 dealt-to-EP, 1084/1087 dealt-to-CP). The reference reads case_params[2], falling
    /// back to [1], and treats the number as a percentage of the damage (battle.py:7537-7584,
    /// 16435-16448). Passive and active rows contribute to the same family.
    ///
    /// The 1081 rows carrying an absorb icon do not join this sum: <see cref="AbsorbRate"/> settles
    /// their damage type first, and a hit of the other type must land normally instead of being
    /// converted.
    /// </summary>
    public int ConversionRate(int order, params int[] cases)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (!cases.Contains(entry.Case) || entry.CaseParams.Count < 2) continue;
            if (entry.Case == Case.HurtConvertToHp && AbsorbIconOf(entry.Id) != 0) continue;
            rate += entry.CaseParams.Count > 2 && entry.CaseParams[2] != 0
                ? entry.CaseParams[2]
                : entry.CaseParams[1];
        }
        return rate;
    }

    /// <summary>
    /// The client's StatusIcon ids that type a HurtConvertToHp row. 1012 is
    /// <c>ui_icon_state_immunephysdmg</c> and 1054 <c>ui_icon_state_reflectspelldmg</c>; the case and
    /// params of the two rows are identical, so the icon is the only thing that tells 物理吸收 from
    /// 魔法吸收 (2006/2007, and the 100% story rows 68053/68056 use the same pair).
    /// </summary>
    private const int AbsorbPhysicalIcon = 1012;
    private const int AbsorbMagicalIcon = 1054;

    private static int AbsorbIconOf(int statusId) =>
        BattleTiming.StatusOf(statusId) is { Icon: AbsorbPhysicalIcon or AbsorbMagicalIcon } status
            ? status.Icon
            : 0;

    /// <summary>
    /// The share of a matching hit this unit pays back as HP. A 1081 row typed by the damage icon
    /// (2006/2007) only answers its own damage type: the hit still lands in full, and this percentage
    /// comes back as a separate heal beat after it (the tutorial's 物理吸收/魔法吸收). A hit of the
    /// other type is not absorbed at all.
    /// </summary>
    public int AbsorbRate(int order, bool magic)
    {
        var icon = magic ? AbsorbMagicalIcon : AbsorbPhysicalIcon;
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case != Case.HurtConvertToHp || entry.CaseParams.Count < 2) continue;
            if (AbsorbIconOf(entry.Id) != icon) continue;
            rate += entry.CaseParams.Count > 2 && entry.CaseParams[2] != 0
                ? entry.CaseParams[2]
                : entry.CaseParams[1];
        }
        return rate;
    }

    /// <summary>
    /// 710/711 IncreaseOrDecreaseElementDamage. The handler reads case_params[1] as the ElementType
    /// and [2] as the signed percent this unit's damage of that element gains. 0 is ElementType.Void
    /// (an elementless skill), not a wildcard.
    /// </summary>
    public int ElementDamageRate(int order, int element) =>
        _pools[order].Entries.Sum(entry => entry.Case switch
        {
            Case.IncreaseElementDamage when entry.CaseParams.Count >= 3 && entry.CaseParams[1] == element
                => entry.CaseParams[2],
            Case.DecreaseElementDamage when entry.CaseParams.Count >= 3 && entry.CaseParams[1] == element
                => -entry.CaseParams[2],
            _ => 0,
        });

    /// <summary>712/713 IncreaseOrDecreaseElementBeingDamaged: the same pair on the victim's side.</summary>
    public int ElementBeingDamagedRate(int order, int element) =>
        _pools[order].Entries.Sum(entry => entry.Case switch
        {
            Case.IncreaseElementBeingDamaged when entry.CaseParams.Count >= 3 && entry.CaseParams[1] == element
                => entry.CaseParams[2],
            Case.DecreaseElementBeingDamaged when entry.CaseParams.Count >= 3 && entry.CaseParams[1] == element
                => -entry.CaseParams[2],
            _ => 0,
        });

    /// <summary>
    /// 1068 IncreaseTotalDamageBySkillType: (DamageType, SkillType, MinValue, MaxValue). DamageType
    /// is SkillDamageType (0 Any, 1 Physical, 2 Magical) and SkillType the client's SkillType enum
    /// (0 Any, 1 Attack, 2 Craft, 3 Art, 4 AttackOrCraft, 5 AttackOrArt, 6 CraftOrArt).
    /// </summary>
    public IReadOnlyList<(int DamageType, int SkillType, int Min, int Max)> SkillTypeDamageRates(int order) =>
        _pools[order].Entries
            .Where(entry => entry.Case == Case.IncreaseTotalDamageBySkillType && entry.CaseParams.Count >= 5)
            .Select(entry => (entry.CaseParams[1], entry.CaseParams[2], entry.CaseParams[3], entry.CaseParams[4]))
            .ToList();

    /// <summary>
    /// 1069/1070: (Below, HpPercent, DamageType, Rate). IncreaseHp grants the rate while the unit's
    /// HP is at or above the threshold, DecreaseHp while it is at or below it.
    /// </summary>
    public IReadOnlyList<(bool Below, int HpPercent, int DamageType, int Rate)> HpDamageRates(int order) =>
        _pools[order].Entries
            .Where(entry => (entry.Case is Case.IncreaseTotalDamageByIncreaseHp or
                    Case.IncreaseTotalDamageByDecreaseHp) && entry.CaseParams.Count >= 4)
            .Select(entry => (entry.Case == Case.IncreaseTotalDamageByDecreaseHp,
                entry.CaseParams[1], entry.CaseParams[2], entry.CaseParams[3]))
            .ToList();

    /// <summary>
    /// 538/539 Increase/DecreaseCritical: the raw percentage-point crit rate. The client gives
    /// Critical no ATTRIBUTE_DEFAULT row, so it cannot be composed as an attribute and is summed
    /// here. 678/679 write CriticalExtraRate, which equipment also raises, so those go through
    /// RoleAttributes.Compose instead of this raw sum; the caller adds both halves.
    /// </summary>
    public int CritRate(int order)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.CaseParams.Count < 3) continue;
            if (entry.Case is not (Case.IncreaseCritical or Case.DecreaseCritical)) continue;
            if (entry.CaseParams[1] != AttrValueType.Point) continue;
            rate += entry.Case == Case.IncreaseCritical ? entry.CaseParams[2] : -entry.CaseParams[2];
        }
        return rate;
    }

    /// <summary>1071 IncreaseTotalDamageIfOvercoming: case_params[1] is the percent while WEAK.</summary>
    public int OvercomingDamageRate(int order) =>
        _pools[order].Entries
            .Where(entry => entry.Case == Case.IncreaseTotalDamageIfOvercoming && entry.CaseParams.Count >= 2)
            .Sum(entry => entry.CaseParams[1]);

    /// <summary>1080 IncreaseCriticalDamage: case_params[1] is the extra percent on a critical hit.</summary>
    public int CriticalDamageRate(int order) =>
        _pools[order].Entries
            .Where(entry => entry.Case == Case.IncreaseCriticalDamage && entry.CaseParams.Count >= 2)
            .Sum(entry => entry.CaseParams[1]);

    /// <summary>1066/1067 Increase/DecreaseSkillHealingAmount: the signed percent a heal gains.</summary>
    public int SkillHealRate(int order)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is not (Case.IncreaseSkillHealingAmount or Case.DecreaseSkillHealingAmount) ||
                entry.CaseParams.Count < 2) continue;
            rate += entry.Case == Case.IncreaseSkillHealingAmount
                ? entry.CaseParams[1] : -entry.CaseParams[1];
        }
        return rate;
    }

    /// <summary>
    /// 1060/1061 Increase/DecreaseAllEpCostRate: (ValueType, Value). ValueType 1 is a flat point
    /// adjustment, 2 a percentage. Returns the pair the EP cost arithmetic applies.
    /// </summary>
    public (int Percent, int Point) AllEpCost(int order)
    {
        var percent = 0;
        var point = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is not (Case.IncreaseAllEpCostRate or Case.DecreaseAllEpCostRate) ||
                entry.CaseParams.Count < 3) continue;
            var sign = entry.Case == Case.IncreaseAllEpCostRate ? 1 : -1;
            if (entry.CaseParams[1] == AttrValueType.Point) point += sign * entry.CaseParams[2];
            else percent += sign * entry.CaseParams[2];
        }
        return (percent, point);
    }

    /// <summary>
    /// 1090 IgnoreShield: (SkillType, Probability). A hit of that skill type rolls the chance to
    /// bypass the victim's guard/immunity bits. SkillType follows the client's SkillType enum.
    /// </summary>
    public int IgnoreShieldChance(int order, int skillType)
    {
        var chance = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case != Case.IgnoreShield || entry.CaseParams.Count < 3) continue;
            var wanted = entry.CaseParams[1];
            var matches = wanted switch
            {
                0 => true,
                1 => skillType == 1,
                2 => skillType == 2,
                3 => skillType == 3,
                4 => skillType is 1 or 2,
                5 => skillType is 1 or 3,
                6 => skillType is 2 or 3,
                _ => false,
            };
            if (!matches) continue;
            chance = Math.Max(chance, entry.CaseParams[2]);
        }
        return Math.Clamp(chance, 0, 100);
    }

    /// <summary>
    /// Increase/DecreaseGainHp (714/715): the heal-amount multiplier a unit carries.
    /// IncreaseOrDecreaseGainHp reads the value type at case_params[1] and the percent at [2];
    /// 715 negates it. The reference's _heal_gain aggregates the same rows before a GainHp case is
    /// paid.
    /// </summary>
    public int HealRate(int order)
    {
        var rate = 0;
        foreach (var entry in _pools[order].Entries)
        {
            if (entry.Case is not (Case.IncreaseGainHp or Case.DecreaseGainHp)) continue;
            if (entry.CaseParams.Count < 3) continue;
            var value = entry.CaseParams[2];
            rate += entry.Case == Case.IncreaseGainHp ? value : -value;
        }
        return rate;
    }

    /// <summary>
    /// StatusCase.ImmuneAnyDamage/ImmunePhysicalDamage/ImmuneMagicalDamage (768/770/772): the
    /// whole hit is nullified. The CN rows carry only a duration, and the Ao engine's MaxGuard is
    /// the same all-or-nothing bit, so no percentage is read.
    /// </summary>
    public bool ImmuneTo(int order, bool magic) =>
        HasCase(order, Case.ImmuneAnyDamage) ||
        HasCase(order, magic ? Case.ImmuneMagicalDamage : Case.ImmunePhysicalDamage);

    /// <summary>
    /// StatusCase.ReflectAnyDamage/ReflectPhysicalDamage/ReflectMagicalDamage (769/771/773): the
    /// engine's ArtsReflect/CraftReflect is an all-or-nothing bit, and the CN rows again carry only
    /// a duration. The hit is returned to its caster instead of landing on this unit.
    /// </summary>
    public bool Reflects(int order, bool magic) =>
        HasCase(order, Case.ReflectAnyDamage) ||
        HasCase(order, magic ? Case.ReflectMagicalDamage : Case.ReflectPhysicalDamage);

    /// <summary>
    /// The guard row that just blocked this hit advances its event counter: the icon badge counts
    /// EventCountdown (cap - counter), so a 3-use shield sends Event frames and turns 3 into 2, then
    /// 1, and leaves on the third. A row without an event counter is a one-shot and leaves at once.
    /// Sticky rows (monster passives) never reach here.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> ConsumeImmune(int order, bool magic)
    {
        var holder = _pools[order];
        var entry = holder.Entries.FirstOrDefault(entry =>
                !entry.Sticky && entry.Case == Case.ImmuneAnyDamage)
            ?? holder.Entries.FirstOrDefault(entry => !entry.Sticky && entry.Case ==
                (magic ? Case.ImmuneMagicalDamage : Case.ImmunePhysicalDamage));
        return entry is null ? [] : SpendGuard(holder, order, entry);
    }

    /// <summary>The reflect row that returned a hit is spent the same way -- a passive one is not.</summary>
    public IReadOnlyList<SyncChannels.Reply> ConsumeReflect(int order, bool magic)
    {
        var holder = _pools[order];
        var entry = holder.Entries.FirstOrDefault(entry =>
                !entry.Sticky && entry.Case == Case.ReflectAnyDamage)
            ?? holder.Entries.FirstOrDefault(entry => !entry.Sticky && entry.Case ==
                (magic ? Case.ReflectMagicalDamage : Case.ReflectPhysicalDamage));
        return entry is null ? [] : SpendGuard(holder, order, entry);
    }

    /// <summary>One blocked/reflected hit costs one use; the row leaves only when the last is gone.</summary>
    private IReadOnlyList<SyncChannels.Reply> SpendGuard(Holder holder, int order, Entry entry)
    {
        if (entry.EventCounterCap > 0)
        {
            entry.AdvanceEvent();
            if (entry.EventExpired)
            {
                holder.Entries.Remove(entry);
                return [Remove(order, entry), Flags(order)];
            }
            return [Event(order, entry)];
        }
        holder.Entries.Remove(entry);
        return [Remove(order, entry), Flags(order)];
    }

    /// <summary>
    /// What one lethal blow did to a 战斗不能回避 carrier: the HP/CP its charges restore and the
    /// guard rows they grant. The caller writes HP after this; the replies are already pool traffic.
    /// </summary>
    public sealed record DeathWardSave(int Hp, int Cp,
        IReadOnlyList<BattleTiming.Status> Statuses, IReadOnlyList<SyncChannels.Reply> Replies);

    /// <summary>
    /// 战斗不能回避: a `StatusCase.ImmuneDeath` (1058) row with an event counter is one charge per
    /// count.
    ///
    /// The shipped row carries neither the recovery share nor the guard; both live in the granting
    /// passive's text (和服·莉丝's 荣耀之盾·改: 「即将阵亡时紧急回复HP1（仅一次），获得一次的完全
    /// 防御」). 9185 is that row. The exported `death_ward` table names which case-1058 rows are real
    /// lethal-damage wards instead of instant-death-only markers, so a bare marker (2042 and the
    /// like) keeps blocking 即死 without becoming a free extra life.
    ///
    /// Every matching charge fires on one blow -- the text says 「身上有多个免死状态将同时触发」 --
    /// so all of them are spent and the strongest share wins; the CP and the guard are paid once.
    /// Null means the unit carries no charge and the caller lets the blow kill.
    /// </summary>
    public DeathWardSave? SpendDeathWard(int order, int maxHp)
    {
        var holder = _pools[order];
        var wards = holder.Entries
            .Where(entry => !entry.Sticky &&
                            entry.Case == Case.ImmuneDeath &&
                            entry.EventCounterCap > 0 &&
                            entry.EventCounter < entry.EventCounterCap &&
                            BattleStatusEffects.DeathWardOf(entry.Id) is not null)
            .ToList();
        if (wards.Count == 0) return null;

        var hp = 0;
        var cp = 0;
        var guards = new List<BattleTiming.Status>();
        var replies = new List<SyncChannels.Reply>();
        var removed = false;
        foreach (var entry in wards)
        {
            var effect = BattleStatusEffects.DeathWardOf(entry.Id)!;
            var share = effect.HpPercent > 0 ? maxHp * effect.HpPercent / 100 : effect.Hp;
            hp = Math.Max(hp, share);
            cp += effect.Cp;
            if (effect.Guard != 0 && BattleTiming.StatusOf(effect.Guard) is { } guard)
                guards.Add(guard);
            entry.AdvanceEvent();
            if (entry.EventExpired)
            {
                holder.Entries.Remove(entry);
                replies.Add(Remove(order, entry));
                removed = true;
            }
            else
            {
                replies.Add(Event(order, entry));
            }
        }
        // The one-time 完全防御 lands after the charges are spent, so its icon is the last thing
        // the next refresh shows. Re-applying the same guard id refreshes rather than stacks.
        foreach (var guard in guards.DistinctBy(status => status.Id))
            replies.AddRange(Apply(order, guard));
        if (removed) replies.Add(Flags(order));
        return new DeathWardSave(Math.Max(1, hp), cp, guards, replies);
    }

    /// <summary>
    /// The reflect row that is about to return a hit, as the client needs to see it in
    /// <c>attackees_info[*].status</c>. <c>R_DesignStatusRow.Fx</c> is the reflect animation itself:
    /// case 769/771/773 point at fx 3 in every reflect row the game ships (87 物理反射, 89/504/2015
    /// 魔法反射, 91 全伤害反射, 5580-5583, 9214/9215...), which is why the three kinds of 反击 look
    /// identical on screen. The guard rows are a different effect (fx 0 plus floating text 61).
    ///
    /// The client plays a status FX only from an event path -- AttackBehavior.OnEndFx (:286-299) and
    /// UpdateStatusPerformCmd.SafeUpdateStatus -- while BattleUtil.SyncUnitStatusFx and
    /// UpdateRoleStatusFx deliberately skip one-shot rows when they rebuild auras, and
    /// StatusFxCtrl.AddStatus ignores an id that is already attached. A reflect that is not re-sent
    /// as a status entry therefore never flashes.
    ///
    /// Must be read before <see cref="ConsumeReflect"/>, which removes a 「一次」 row from the pool.
    /// </summary>
    public BattleTiming.Status? ReflectFxStatus(int order, bool magic)
    {
        var holder = _pools[order];
        var entry = holder.Entries.FirstOrDefault(entry => entry.Case == Case.ReflectAnyDamage)
            ?? holder.Entries.FirstOrDefault(entry => entry.Case ==
                (magic ? Case.ReflectMagicalDamage : Case.ReflectPhysicalDamage));
        return entry is null
            ? null
            : new BattleTiming.Status(entry.Id, entry.Case, entry.CaseParams, entry.Flags);
    }

    /// <summary>
    /// StatusCase.InterruptSpellingSkill (1059) is the explicit 解除驱动; the four cases the client
    /// folds into RoleStatusFlag.Unactionable stop a chant for the same reason. Damage alone does
    /// not: a plain hit only cancels when one of these statuses actually lands.
    /// </summary>
    public static bool CancelsChant(int caseId) =>
        caseId == Case.InterruptSpellingSkill ||
        caseId is Case.Stun or Case.Petrify or Case.Sleep or Case.Freeze;

    /// <summary>
    /// BattleUnit.LockSBreak: RoleData.OnStatusFlagChanged folds Chaos and SingleTaunt into the same
    /// Unactionable flag the stun family sets, and LockSBreak adds BanCrafts on top. AreaTaunt is
    /// deliberately absent -- RoleData does not name it in that fold.
    /// </summary>
    public bool LocksSBreak(int order) =>
        BlocksAction(order) || BansCrafts(order) ||
        HasCase(order, Case.Chaos, Case.SingleTaunt);

    /// <summary>
    /// The three id-carrying pushes. PlayerStatusClientCmdRT pops <c>uint32[1]</c> for the argument
    /// list, not <c>sint32[0]</c> the way PlayerBattleClientCmdRT does, so a status id belongs in
    /// IntArgs: in SintArgs the client's list stays empty and HandleTickCmd/HandleRemoveCmd/
    /// HandleClearCmd throw on <c>intargs[0]</c> before they reach the pool.
    /// </summary>
    private SyncChannels.Reply Append(int order, Entry entry) =>
        new(RpcChannels.S2C_PlayerStatus, StatusChannel.Append,
            Json: [$"{{\"uid\":{JsonSerializer.Serialize(_pools[order].Uid)},\"status\":{entry.Json}}}"]);

    private SyncChannels.Reply Remove(int order, Entry entry) =>
        new(RpcChannels.S2C_PlayerStatus, StatusChannel.Remove,
            IntArgs: [(uint)entry.Id], Json: [_pools[order].Uid]);

    private SyncChannels.Reply Tick(int order, Entry entry) =>
        new(RpcChannels.S2C_PlayerStatus, StatusChannel.Tick,
            IntArgs: [(uint)entry.Id], Json: [_pools[order].Uid]);

    /// <summary>One use of an event-counter status; the client's HandleEventCmd raises its counter.</summary>
    private SyncChannels.Reply Event(int order, Entry entry) =>
        new(RpcChannels.S2C_PlayerStatus, StatusChannel.Event,
            IntArgs: [(uint)entry.Id], Json: [_pools[order].Uid]);

    private SyncChannels.Reply Flags(int order) =>
        new(RpcChannels.S2C_PlayerBattle, BattleChannel.S2CRoleStatusFlag,
            SintArgs: [order], Json: [JsonSerializer.Serialize(FlagsOf(order))]);
}

/// <summary>
/// Game.Player.Status/StatusContextFlag, the bits the status row's context column folds twelve bools
/// into. The client filters its own pool by them; the server owes them a lifecycle.
/// </summary>
public static class StatusContext
{
    public const int ShowOnBattle = 0x80;
    public const int TickOrEventOnBattle = 0x100;
    public const int AddOnBattle = 0x200;
    public const int ClearOnBattleEnded = 0x400;
}

/// <summary>Game.Player.Status/StatusRpcClientCmd.cs -- what the client's PlayerStatus channel answers.</summary>
public static class StatusChannel
{
    public const uint Sync = 512;
    public const uint Append = 513;
    public const uint Remove = 514;
    public const uint Tick = 515;
    public const uint Event = 516;
    public const uint Clear = 517;
    public const uint Refresh = 518;
    public const uint Reset = 528;
    public const uint Error = 65535;

    /// <summary>The one request the client makes: 256 asks for the whole pool, answered in segments.</summary>
    public const uint C2SSync = 256;
}
