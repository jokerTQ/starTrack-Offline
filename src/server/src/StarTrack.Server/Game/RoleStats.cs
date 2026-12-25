namespace StarTrack.Server.Game;

/// <summary>
/// RoleData.SetRoleGrow + SetRoleFormula replayed over a saved build, for the numbers a battle
/// script has to agree with.
///
/// The client derives a role's stats itself from the RoleSync payload: the level table and rarity
/// grow the base, then SetRoleFormula adds the orbment's socket EP, the innate weapon/armor, every
/// worn EquipmentItem and every socketed quartz -- in that order, one AddAttribute step at a time.
/// The server owns no copy of those numbers, so a battle that spends EP or computes damage has to
/// run the same composition instead of reading the role row alone.
///
/// What this models:
/// <list type="bullet">
/// <item>Socket EP from <see cref="OrbmentTables.Layout.SlotEp"/>, added to MaxEp before any attr.</item>
/// <item>Innate equipment[0..2] at their saved upgrade level; a zero or missing row falls back to
/// the role row's weapon/armor, exactly as SetRoleFormula does.</item>
/// <item>Worn EquipmentItems at the level the 工房 wrote, with the client's 0.7 rate for weapon and
/// armor pieces that are not the character's master type.</item>
/// <item>Quartz attrs at the level the payload carries. RoleSyncFor ships quartz_lv as zeros and
/// every shipped quartz row has a zero grow column, so that level is 0.</item>
/// </list>
///
/// <list type="bullet">
/// <item>辅佐编成 (kizuna): RoleData.SetRoleFormula adds CalculateKizunaAdditionPercent's STR/DEF/ATS/ADF
/// percentages after gear and quartz. <see cref="KizunaTables"/> supplies the summed percentage from
/// the assigned members' own composed 战力, and <see cref="KizunaCardOf"/> builds the fields the
/// client needs to replay the same arithmetic from the role payload.</item>
/// </list>
///
/// Not modelled: the avatar/attr-bonus tables, star plate (panel stats), star stone and enchant/extra
/// attrs. The server never writes any of them into a save, so a payload it produces cannot carry
/// them; a role that somehow did would need those columns exported before this could claim to match.
/// </summary>
public static class RoleStats
{
    // RoleAttribute ids, named the way EquipmentRow.AttrsAt returns them.
    private const int MaxHpAttribute = 2;
    private const int MaxEpAttribute = 4;
    private const int StrAttribute = 6;
    private const int DefAttribute = 7;
    private const int AtsAttribute = 8;
    private const int AdfAttribute = 9;
    private const int SpdAttribute = 10;
    private const int MovAttribute = 11;
    private const int DexAttribute = 12;
    private const int AglAttribute = 13;
    private const int RngAttribute = 14;
    private const int HitAttribute = 15;
    private const int HitExtraRateAttribute = 16;
    private const int MissAttribute = 17;
    private const int MissExtraRateAttribute = 18;
    private const int CriticalExtraAttribute = 20;
    private const int CriticalExtraRateAttribute = 21;

    private const int ValueTypePercent = 2;

    /// <summary>The client's rate for a worn weapon/armor that is not the character's master type.</summary>
    private const float OffMasterRate = 0.7f;

    /// <summary>
    /// The battle copy of <see cref="Compose"/>: the same equipment/quartz composition plus the
    /// character's star-plate LINE effects. The account panel keeps using <see cref="Compose"/>; the
    /// original server only applied these battle-start effects to the team it sent into battle, which
    /// is why the panel shows 630/312 HP and the battle HUD shows 652/328.
    /// </summary>
    public static BattleTiming.Growth ComposeBattle(PlayerProgress progress, int pid, int level)
    {
        var composed = Compose(progress, pid, level);
        var design = progress.DesignOf(pid);
        var roleGroup = AdvanceTables.RoleGroupOf(design);
        if (roleGroup == 0) return composed;
        var effects = StarPlateTables.EffectsFor(progress, pid, roleGroup);
        if (effects.Count == 0) return composed;
        return StarPlateTables.Apply(composed, BattleTiming.BaseGrowth(design, level), effects);
    }

    public static BattleTiming.Growth Compose(PlayerProgress progress, int pid, int level) =>
        Compose(progress, pid, level, applyKizuna: true);

    private static BattleTiming.Growth Compose(
        PlayerProgress progress, int pid, int level, bool applyKizuna)
    {
        // The build (orbment/equipment records) belongs to the instance; every design-table read --
        // growth row, layout, innate gear -- belongs to the design row the instance was cloned from.
        var design = progress.DesignOf(pid);
        var baseStats = BattleTiming.BaseGrowth(design, level);
        var composer = new Composer(baseStats);

        // SetRoleFormula adds the socket EP before it copies any attr row in.
        if (OrbmentTables.LayoutForRole(design) is { } layout &&
            progress.Orbments.TryGetValue(pid, out var orbment))
            for (var socket = 1; socket <= OrbmentTables.SlotCount; socket++)
                composer.AddMaxEp(layout.SlotEp(socket, orbment.SlotRank(socket)));

        var gear = EquipmentTables.GearFor(design);
        var (innate, innateLevels) = EquipmentState.InnateArrays(progress, pid);
        for (var slot = 0; slot < EquipmentTables.TypeCount; slot++)
        {
            var equipmentId = innate[slot];
            var row = EquipmentTables.EquipmentFor(equipmentId);
            if (row is null)
            {
                // SetRoleFormula replaces an id EquipmentForm does not have with the role row's own.
                equipmentId = gear?.Innate(slot) ?? 0;
                row = EquipmentTables.EquipmentFor(equipmentId);
            }
            if (row is not null) composer.Apply(row.AttrsAt(innateLevels[slot]), 1f);
        }

        if (progress.Equipment.TryGetValue(pid, out var equipment))
            foreach (var (slot, worn) in equipment.Worn.OrderBy(pair => pair.Key))
            {
                if (EquipmentTables.ItemFor(worn.ItemId) is not { equipment: not 0 } item ||
                    EquipmentTables.EquipmentFor(item.equipment) is not { } row) continue;
                composer.Apply(row.AttrsAt(worn.Level), RateFor(gear, slot, row));
            }

        var (_, quartz) = OrbmentState.CardArrays(progress, pid);
        foreach (var itemId in quartz)
        {
            if (itemId == 0) continue;
            if (OrbmentTables.QuartzForItem(itemId) is { } row)
                composer.Apply(row.AttrsAt(0), 1f);
        }

        // SetRoleFormula adds the kizuna percentages last, after star plate and stone in the client;
        // those two are not modelled here, and a percentage is measured against the base role stats
        // anyway, so applying it now lands on the same integer.
        if (applyKizuna)
            foreach (var (attribute, percent) in KizunaTables.AdditionPercents(progress, pid))
                composer.ApplyPercent(attribute, percent);

        return composer.Build();
    }

    /// <summary>
    /// RoleData.GetRoleScore over the composed panel stats. RoleScoreOf is used for a leader's own
    /// card; member scores skip kizuna so KizunaTables can never recurse through a malformed save.
    /// </summary>
    public static int RoleScoreOf(PlayerProgress progress, int pid) =>
        Score(Compose(progress, pid, progress.RoleLevel(pid)));

    internal static int ScoreWithoutKizuna(PlayerProgress progress, int pid) =>
        Score(Compose(progress, pid, progress.RoleLevel(pid), applyKizuna: false));

    private static int Score(BattleTiming.Growth stats) =>
        RoleAttributes.Score(stats.AttributeOf);

    /// <summary>
    /// The kizuna fields one RoleData payload carries: kizuna_members / _score / _group_id and the
    /// leader uid this role serves as a 辅佐官 for. The scores are the members' composed panel 战力,
    /// matching what the client's RoleData.GetRoleScore reports for the same role card.
    /// </summary>
    public sealed record KizunaCard(string[] Members, int[] Scores, int[] GroupIds, string Assist);

    public static KizunaCard KizunaCardOf(PlayerProgress progress, int pid)
    {
        var members = progress.RoleKizunaMembers(pid);
        var ids = new string[members.Count];
        var scores = new int[members.Count];
        var groups = new int[members.Count];
        for (var i = 0; i < members.Count; i++)
        {
            var member = members[i];
            ids[i] = member.ToString();
            scores[i] = ScoreWithoutKizuna(progress, member);
            groups[i] = AdvanceTables.RoleGroupOf(progress.DesignOf(member));
        }
        var assist = progress.KizunaAssistOf(pid);
        return new KizunaCard(ids, scores, groups, assist == 0 ? "" : assist.ToString());
    }

    public static IReadOnlyDictionary<int, KizunaCard> KizunaCardsOf(
        PlayerProgress progress, IEnumerable<int> pids) =>
        pids.Distinct().ToDictionary(pid => pid, pid => KizunaCardOf(progress, pid));

    /// <summary>
    /// RoleData.IsMasterWeapon/IsMasterArmor: a row that is unavailable or not the character's
    /// master subtype pays full rate; a worn weapon or armor that is off-type pays 0.7.
    /// </summary>
    private static float RateFor(EquipmentTables.RoleGear? gear, int slot, EquipmentTables.EquipmentRow row)
    {
        if (slot == EquipmentTables.SlotWeapon)
            return IsMasterWeapon(gear, row) ? 1f : OffMasterRate;
        if (slot == EquipmentTables.SlotArmor)
            return IsMasterArmor(gear, row) ? 1f : OffMasterRate;
        return 1f;
    }

    private static bool IsMasterWeapon(EquipmentTables.RoleGear? gear, EquipmentTables.EquipmentRow row) =>
        gear is null || row.main_type != EquipmentTables.SlotWeapon || gear.master_weapon == 0
            || row.sub_type == 0 || gear.master_weapon == row.sub_type;

    private static bool IsMasterArmor(EquipmentTables.RoleGear? gear, EquipmentTables.EquipmentRow row) =>
        gear is null || row.main_type != EquipmentTables.SlotArmor || gear.master_armor == 0
            || row.sub_type == 0 || gear.master_armor == row.sub_type;

    /// <summary>
    /// AddAttribute over the dimensions Growth carries. Percent steps are measured against
    /// the base the role row derived -- never against the running number -- and each step rounds on
    /// its own: up for a gain, down for a loss.
    /// </summary>
    private sealed class Composer(BattleTiming.Growth baseStats)
    {
        private int _maxHp = baseStats.MaxHp;
        private int _maxEp = baseStats.MaxEp;
        private int _str = baseStats.Str;
        private int _def = baseStats.Def;
        private int _ats = baseStats.Ats;
        private int _adf = baseStats.Adf;
        private int _spd = baseStats.Spd;
        private int _dex = baseStats.Dex;
        private int _agl = baseStats.Agl;
        private int _mov = baseStats.Mov;
        private int _rng = baseStats.Rng;
        private int _hit = baseStats.Hit;
        private int _hitExtraRate = baseStats.HitExtraRate;
        private int _miss = baseStats.Miss;
        private int _missExtraRate = baseStats.MissExtraRate;
        private int _criticalExtra = baseStats.CriticalExtra;
        private int _criticalExtraRate = baseStats.CriticalExtraRate;

        /// <summary>MaxEp += GetSlotEp; this is the one step that is not an AddAttribute.</summary>
        public void AddMaxEp(int ep) => _maxEp += ep;

        public void Apply(IEnumerable<(int Attribute, int ValueType, int Value)> attrs, float rate)
        {
            foreach (var (attribute, valueType, value) in attrs)
            {
                if (value == 0 || NameOf(attribute).Length == 0) continue;
                // AttrPlus hands AddAttribute the already-scaled value, so the percent is measured
                // against the same float product the client forms.
                var scaled = value * rate;
                var step = valueType == ValueTypePercent
                    ? BaseOf(attribute) * scaled / 100f
                    : scaled;
                ApplyStep(attribute, step);
            }
        }

        /// <summary>
        /// One kizuna percentage step. RoleData.CalculateKizunaAdditionPercent accumulates float
        /// percentages per attribute and adds the sum once through AddAttribute(ValueType.Percent),
        /// so the step is measured against the base and rounded up once.
        /// </summary>
        public void ApplyPercent(string attribute, float percent)
        {
            if (percent == 0f) return;
            var id = AttributeIdOf(attribute);
            if (id < 0 || NameOf(id).Length == 0) return;
            ApplyStep(id, BaseOf(id) * percent / 100f);
        }

        private void ApplyStep(int attribute, float step)
        {
            var next = step > 0f
                ? MathF.Ceiling(CurrentOf(attribute) + step)
                : MathF.Floor(CurrentOf(attribute) + step);
            var minimum = BattleTiming.Limits.MinOf(NameOf(attribute));
            if (next < minimum) next = minimum;
            Set(attribute, (int)next);
        }

        private static int AttributeIdOf(string name) => name switch
        {
            "MaxHp" => MaxHpAttribute,
            "MaxEp" => MaxEpAttribute,
            "Str" => StrAttribute,
            "Def" => DefAttribute,
            "Ats" => AtsAttribute,
            "Adf" => AdfAttribute,
            "Spd" => SpdAttribute,
            "Mov" => MovAttribute,
            "Dex" => DexAttribute,
            "Agl" => AglAttribute,
            "Rng" => RngAttribute,
            "Hit" => HitAttribute,
            "HitExtraRate" => HitExtraRateAttribute,
            "Miss" => MissAttribute,
            "MissExtraRate" => MissExtraRateAttribute,
            "CriticalExtra" => CriticalExtraAttribute,
            "CriticalExtraRate" => CriticalExtraRateAttribute,
            _ => -1,
        };

        public BattleTiming.Growth Build() => baseStats with
        {
            MaxHp = _maxHp,
            MaxEp = _maxEp,
            Str = _str,
            Def = _def,
            Ats = _ats,
            Adf = _adf,
            Spd = _spd,
            Dex = _dex,
            Agl = _agl,
            Mov = _mov,
            Rng = _rng,
            Hit = _hit,
            HitExtraRate = _hitExtraRate,
            Miss = _miss,
            MissExtraRate = _missExtraRate,
            CriticalExtra = _criticalExtra,
            CriticalExtraRate = _criticalExtraRate,
        };

        private int BaseOf(int attribute) => attribute switch
        {
            MaxHpAttribute => baseStats.MaxHp,
            MaxEpAttribute => baseStats.MaxEp,
            StrAttribute => baseStats.Str,
            DefAttribute => baseStats.Def,
            AtsAttribute => baseStats.Ats,
            AdfAttribute => baseStats.Adf,
            SpdAttribute => baseStats.Spd,
            MovAttribute => baseStats.Mov,
            DexAttribute => baseStats.Dex,
            AglAttribute => baseStats.Agl,
            RngAttribute => baseStats.Rng,
            HitAttribute => baseStats.Hit,
            HitExtraRateAttribute => baseStats.HitExtraRate,
            MissAttribute => baseStats.Miss,
            MissExtraRateAttribute => baseStats.MissExtraRate,
            CriticalExtraAttribute => baseStats.CriticalExtra,
            CriticalExtraRateAttribute => baseStats.CriticalExtraRate,
            _ => 0,
        };

        private int CurrentOf(int attribute) => attribute switch
        {
            MaxHpAttribute => _maxHp,
            MaxEpAttribute => _maxEp,
            StrAttribute => _str,
            DefAttribute => _def,
            AtsAttribute => _ats,
            AdfAttribute => _adf,
            SpdAttribute => _spd,
            MovAttribute => _mov,
            DexAttribute => _dex,
            AglAttribute => _agl,
            RngAttribute => _rng,
            HitAttribute => _hit,
            HitExtraRateAttribute => _hitExtraRate,
            MissAttribute => _miss,
            MissExtraRateAttribute => _missExtraRate,
            CriticalExtraAttribute => _criticalExtra,
            CriticalExtraRateAttribute => _criticalExtraRate,
            _ => 0,
        };

        private void Set(int attribute, int value)
        {
            switch (attribute)
            {
                case MaxHpAttribute: _maxHp = value; break;
                case MaxEpAttribute: _maxEp = value; break;
                case StrAttribute: _str = value; break;
                case DefAttribute: _def = value; break;
                case AtsAttribute: _ats = value; break;
                case AdfAttribute: _adf = value; break;
                case SpdAttribute: _spd = value; break;
                case MovAttribute: _mov = value; break;
                case DexAttribute: _dex = value; break;
                case AglAttribute: _agl = value; break;
                case RngAttribute: _rng = value; break;
                case HitAttribute: _hit = value; break;
                case HitExtraRateAttribute: _hitExtraRate = value; break;
                case MissAttribute: _miss = value; break;
                case MissExtraRateAttribute: _missExtraRate = value; break;
                case CriticalExtraAttribute: _criticalExtra = value; break;
                case CriticalExtraRateAttribute: _criticalExtraRate = value; break;
            }
        }

        private static string NameOf(int attribute) => attribute switch
        {
            MaxHpAttribute => "MaxHp",
            MaxEpAttribute => "MaxEp",
            StrAttribute => "Str",
            DefAttribute => "Def",
            AtsAttribute => "Ats",
            AdfAttribute => "Adf",
            SpdAttribute => "Spd",
            MovAttribute => "Mov",
            DexAttribute => "Dex",
            AglAttribute => "Agl",
            RngAttribute => "Rng",
            HitAttribute => "Hit",
            HitExtraRateAttribute => "HitExtraRate",
            MissAttribute => "Miss",
            MissExtraRateAttribute => "MissExtraRate",
            CriticalExtraAttribute => "CriticalExtra",
            CriticalExtraRateAttribute => "CriticalExtraRate",
            _ => "",
        };
    }
}
