using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The design-table numbers a battle runs on, mirrored from the shipped tables.
///
/// Two halves, both forced on us by the client's own arithmetic:
///
/// Timeline. The client recomputes every delay itself -- TimeLineCtrl.CalcDelay is tarry*100/spd --
/// and reconciles ours against it on each turn end ("timeline Delay not match C:... S:..., try sync
/// to fix"), so the server has to agree with it exactly.
///
/// Stats. RoleData derives a battle unit's HP/EP/STR/DEF/ATS/ADF/SPD/DEX/AGL/MOV/RNG from the role
/// row at the level the BattleInput names (SetMobGrow, RoleData.cs:1647), and PlayerBattle adds the
/// starting CP named by the mob_group row. Neither number is ever sent to us, so to pay a cost,
/// break a chanted spell or decide who is still standing the server mirrors the same derivation.
///
/// SPD has two growth paths: an owned role grows through SetRoleGrow (level table's lvMin plus a
/// rarity factor that is 0 for the CN01 guests), while a guest carried through
/// BattleInput.team_roles with faction/resume set and every battle mob grow through SetMobGrow
/// (level-1 * spdr, no rarity factor). Only the owned path then runs SetRoleFormula, which adds the
/// default weapon/armor attribute slots -- none of them touch SPD today, but the summation is kept
/// so that stays true if a row ever does.
///
/// Generate the data with work/export_battle_timing.py.
/// </summary>
public static class BattleTiming
{
    private const int SpdCap = 130;
    private const int SpdAttributeId = 10;

    /// <summary>EnExpend: what a skill spends. 0 spends nothing.</summary>
    public const int ExpendCp = 1;
    public const int ExpendEp = 2;
    public const int ExpendHp = 3;

    /// <summary>EnCostType.Value / NowValuePercent / MaxValuePercent.</summary>
    public const int CostTypeValue = 0;
    public const int CostTypeNowValuePercent = 1;
    public const int CostTypeMaxValuePercent = 2;

    /// <summary>EnSubType.SCraft. Its row spends the whole current CP with cost_type 1.</summary>
    public const int SubTypeScraft = 1;

    /// <summary>EnSubType.Art -- the 魔法 tab's rows (BannedByStatus groups 3/4 as arts).</summary>
    public const int SubTypeArt = 3;

    /// <summary>
    /// EnSubType.BattleAt. Row 240002 is the CN01 clown's 「让你们瞧瞧我的真本事」: power 0,
    /// delay 0, NameVisible, director "battle_at". The client prints the name as the battle line;
    /// it is a performance, not an action, so the script does not spend AT for it.
    /// </summary>
    public const int SubTypeBattleAt = 4;

    /// <summary>
    /// EnArea shapes that resolve to one victim. Anything wider -- a circle, a rectangle or the
    /// whole map -- reaches every living unit on the opposing side, which on this board is either
    /// the single boss or the three guests.
    /// </summary>
    public const int AreaSingle = 1;
    public const int AreaCircle0 = 2;

    /// <summary>
    /// One <c>R_DesignSkillForm</c> row. The Ao CRAFT_INFO vocabulary maps as follows:
    /// <c>spell_delay</c> = AriaTime (chant), <c>delay</c> = SkillTime (action/delay),
    /// <c>expend/cost_type/cost</c> = EP_CP, <c>element</c> = Attribute,
    /// <c>target/area/rng</c> = Target/RangeType/RangeSize, and <c>adds[]</c> = State1/2
    /// plus their parameters and durations.
    /// </summary>
    private sealed class SkillRow
    {
        /// <summary>R_DesignSkillForm's action index: the wheel slot / client craft_data index.</summary>
        public int order { get; init; }
        /// <summary>0 = injurious (damage), non-zero = non-injurious (heal/buff).</summary>
        public int formula { get; init; }
        public float delay { get; init; }
        public int expend { get; init; }
        public int cost_type { get; init; }
        public int cost { get; init; }
        public int atk_type { get; init; }
        public int def_type { get; init; }
        public int sub_type { get; init; }
        public int target { get; init; }
        public bool select_map { get; init; }
        public float rng { get; init; }
        public bool plus_role_rng { get; init; }
        public float hit { get; init; }
        public float power { get; init; }
        public float spell_delay { get; init; }
        public int element { get; init; }
        public int kb_order { get; init; }
        public int kb_direction { get; init; }
        public int kb_distance { get; init; }
        public int area { get; init; }
        public List<SkillAddRow> adds { get; init; } = [];
        // Only the sub_type 4 support arts carry the explicit flag; null means "use the legacy
        // non-injury formula/power heuristic" for the mob and craft rows.
        public bool? heals { get; init; }
        public string? cleanse { get; init; }
        // The export marks every row the client titles 自爆: it is a release-on-death blast, never
        // an AI action. Kept out of the AI pool, played off the killing blow (DeathBombHits).
        public bool death_trigger { get; init; }
        // Description-only clauses the server owns: 千手悔拳's 「不给其反击机会」, 星杯领域's
        // 「最大CP时两次」 and 极光之雨's 「最大CP时完全回复」.
        public bool no_counter { get; init; }
        public bool max_cp_double_guard { get; init; }
        public bool max_cp_full_heal { get; init; }
        public bool max_cp_def_up { get; init; }
        public bool strip_magic_guards { get; init; }
        public int max_cp_all_element_reduce { get; init; }
        public bool strip_death_wards { get; init; }
        public int max_cp_damage_reduce { get; init; }
    }

    private sealed class SkillAddRow
    {
        public int status { get; init; }
        public List<int> @params { get; init; } = [];
    }

    private sealed class RoleRow
    {
        public float spd { get; init; }
        public float spdr { get; init; }
        public int rarity { get; init; }
        public int weapon { get; init; }
        public int armor { get; init; }
        public int craft_group { get; init; }
        public int counter { get; init; }
        public int level_group { get; init; }
        public int training_group { get; init; }
        public float hp { get; init; }
        public float hpr { get; init; }
        public int ep { get; init; }
        public float str { get; init; }
        public float strr { get; init; }
        public float def { get; init; }
        public float defr { get; init; }
        public float ats { get; init; }
        public float atsr { get; init; }
        public float adf { get; init; }
        public float adfr { get; init; }
        public float dex { get; init; }
        public float dexr { get; init; }
        public float agl { get; init; }
        public float aglr { get; init; }
        public int mov { get; init; }
        public int rng { get; init; }
        public int exp { get; init; }
        public int element { get; init; }
        public int element_effect { get; init; }
        public int common_atk { get; init; }
        /// <summary>R_DesignRoleRow.StatusResistOnView, the status_group the role resists with.</summary>
        public int status_resist_group { get; init; }
        public int faction { get; init; }
        public int size { get; init; }
        public int level_manual { get; init; }
        public bool non_regular { get; init; }
        /// <summary>
        /// R_DesignRoleRow.AiPolicy: the row a quest-tuned variant delegates its species behaviour
        /// to (200000166 清扫机器人 names the species sweeper 900616). Death-bomb lookup follows it
        /// when the variant's own skill columns drop the 自爆 column.
        /// </summary>
        public string ai_policy { get; init; } = "";
        public List<int> skills { get; init; } = [];
        /// <summary>R_DesignRoleRow.AddSkills: the passive/support skills applied when battle starts.</summary>
        public List<int> add_skills { get; init; } = [];
        /// <summary>R_DesignRoleRow.GiftGroup (CN layout int32_69), the drop table DropSepithData reads.</summary>
        public int gift_group { get; init; }
        /// <summary>The giftbox's sepith currency map: ids 32-38 (earth..mirage) to amounts.</summary>
        public Dictionary<string, int> sepith { get; init; } = new();
    }

    /// <summary>
    /// The seven incoming multipliers a role's element_effect row carries, in ElementType order.
    /// RoleData.SetBaseRole copies them onto EarthAdd..MirageAdd; the client only draws them (the
    /// monster record's art-effectiveness card), so the battle server is what applies them.
    /// </summary>
    private sealed class ElementEffectRow
    {
        public int earth { get; init; }
        public int water { get; init; }
        public int fire { get; init; }
        public int wind { get; init; }
        public int time { get; init; }
        public int space { get; init; }
        public int mirage { get; init; }
    }

    private sealed class StatusRow
    {
        public int icon { get; init; }
        public int @case { get; init; }
        public List<int> @params { get; init; } = [];
        public int flags { get; init; }
        public AttrRow? attr { get; init; }
        // R_DesignStatusRow's event counter: the icon badge counts down from the cap when the row
        // marks it visible, and each guarded hit raises the counter by one.
        public int event_counter_cap { get; init; }
        public bool event_counter_visible { get; init; }
        public int excluding_group { get; init; }
    }

    /// <summary>
    /// One row of R_DesignStatusGroupRow. The client uses it only for the monster record's
    /// "resist status on view" list; the original server is what rolled it. <see cref="Chance"/> is
    /// the affinity percentage from _groupParams[0] (100 = always lands, 0 = never), so the resist
    /// roll is 100 - chance.
    /// </summary>
    private sealed class StatusGroupRow
    {
        [JsonPropertyName("id")] public int StatusId { get; init; }
        [JsonPropertyName("case")] public int CaseId { get; init; }
        [JsonPropertyName("context")] public int Context { get; init; }
        [JsonPropertyName("chance")] public int Chance { get; init; }
    }

    /// <summary>What the case writes: which attribute, which way, and where the row keeps the size.</summary>
    private sealed class AttrRow
    {
        public string name { get; init; } = "";
        public bool add { get; init; }
        public int type_at { get; init; }
        public int value_at { get; init; }
    }

    private sealed class MobGroupRow
    {
        public bool not_show_victory { get; init; }
        public bool not_show_loading { get; init; }
        public int mob_class { get; init; }
        public int combat_state { get; init; }
        public int deployment { get; init; }
        public int plus_cp_player { get; init; }
        public int plus_cp_enemy { get; init; }
    }

    /// <summary>
    /// One `level` row and the `level_ival` rows its interval range names -- the whole shape
    /// R_DesignLevelRow.OnParsed builds, so a curve is read the way the client reads it.
    /// </summary>
    private sealed class LevelRow
    {
        public int lv_min { get; init; }
        public int lv_max { get; init; }
        public Dictionary<string, int> xp_caps { get; init; } = new();
        public Dictionary<string, bool> auto_update { get; init; } = new();
    }

    /// <summary>What consuming one character of this training group at this level hands over.</summary>
    private sealed class TrainingRow
    {
        public int xp { get; init; }
        public int currency_type { get; init; }
        public int currency_amount { get; init; }
    }

    private sealed class EquipmentRow
    {
        public int[] attrs { get; init; } = [];
        public int[] init { get; init; } = [];
    }

    private sealed class AtBonusRow
    {
        public int @case { get; init; }
        public int icon { get; init; }
        public int num { get; init; }
        public int info { get; init; }
    }

    /// <summary>
    /// What one skill_target row names: which side the cursor may pick and which side the cast
    /// actually lands on. Both are role_target row ids -- not bitmasks themselves -- and `area` is
    /// the EnArea shape the skill's circle/line covers.
    /// </summary>
    private sealed class SkillTargetRow
    {
        public int select { get; init; }
        public int cast { get; init; }
        public int area { get; init; }
        public bool select_map { get; init; }
    }

    /// <summary>One role_target row: nine bools in SkillTarget enum order.</summary>
    private sealed class RoleTargetRow
    {
        public bool[] flags { get; init; } = [];
    }

    /// <summary>
    /// One battle item row. ItemUIState reads Param1 as a skill id and the item's own Delay as its
    /// tarry; BattleGroup says which item tab/battle menu owns it.
    /// </summary>
    private sealed class ItemRow
    {
        public int @class { get; init; }
        public int setting { get; init; }
        public int action { get; init; }
        public int param1 { get; init; }
        public int delay { get; init; }
        public int battle_group { get; init; }
    }

    private sealed class ItemSettingRow
    {
        public int battle_group { get; init; }
    }

    /// <summary>AttributeLimits as the export ships it; see RoleAttributes for what each column means.</summary>
    private sealed class AttributeLimitRows
    {
        public int infinite { get; init; } = -1;
        public Dictionary<string, int> cap_point { get; init; } = new();
        public Dictionary<string, int> cap_percent { get; init; } = new();
        public Dictionary<string, int> min { get; init; } = new();
        public Dictionary<string, int> @default { get; init; } = new();
    }

    private sealed class TimingDocument
    {
        public Dictionary<string, SkillRow> skills { get; init; } = new();
        public List<int> art_skills { get; init; } = [];

        public Dictionary<string, RoleRow> roles { get; init; } = new();
        public Dictionary<string, StatusRow> statuses { get; init; } = new();
        public Dictionary<string, List<StatusGroupRow>> status_groups { get; init; } = new();
        [JsonPropertyName("status_group_members")]
        public Dictionary<string, List<int>> status_group_members { get; init; } = new();
        public Dictionary<string, MobGroupRow> mob_groups { get; init; } = new();
        public Dictionary<string, SkillTargetRow> skill_targets { get; init; } = new();
        public Dictionary<string, RoleTargetRow> role_targets { get; init; } = new();
        public Dictionary<string, ElementEffectRow> element_effects { get; init; } = new();
        public Dictionary<string, LevelRow> levels { get; init; } = new();
        public Dictionary<string, Dictionary<string, TrainingRow>> training_costs { get; init; } = new();
        public Dictionary<string, EquipmentRow> equipment { get; init; } = new();
        public Dictionary<string, AtBonusRow> at_bonuses { get; init; } = new();
        public Dictionary<string, ItemRow> items { get; init; } = new();
        public Dictionary<string, ItemSettingRow> item_settings { get; init; } = new();
        public AttributeLimitRows attribute_limits { get; init; } = new();
    }

    private static readonly TimingDocument Document = Load();

    /// <summary>The client's own limits on what a status may do to an attribute.</summary>
    public static AttributeLimits Limits { get; } = ReadLimits(Document.attribute_limits);

    private static AttributeLimits ReadLimits(AttributeLimitRows rows)
    {
        if (rows.cap_point.Count == 0 || rows.cap_percent.Count == 0 || rows.@default.Count == 0)
        {
            throw new InvalidOperationException(
                "attribute limits are missing from the export; re-run work/export_battle_timing.py");
        }
        if (rows.infinite != -1)
        {
            throw new InvalidOperationException(
                $"StatusDefine.ATTR_CAP_INFINITE is {rows.infinite}, not the -1 the clamping assumes");
        }
        return new AttributeLimits(rows.cap_point, rows.cap_percent, rows.min, rows.@default)
        {
            Infinite = rows.infinite,
        };
    }

    private static readonly Dictionary<int, RoleRow> Roles = Document.roles.ToDictionary(
        pair => int.Parse(pair.Key), pair => pair.Value);

    /// <summary>Game.Battle.Skill.SkillTarget, the nine sides a skill may select or cast on.</summary>
    public const int TargetSelf = 1;
    public const int TargetSelfDeath = 2;
    public const int TargetSelfTeam = 4;
    public const int TargetSelfTeamDeaths = 8;
    public const int TargetSelfTeamSubstitute = 0x10;
    public const int TargetSelfTeamDeathSubstitute = 0x20;
    public const int TargetEnemyTeam = 0x40;
    public const int TargetEnemyTeamSubstitute = 0x80;
    public const int TargetDungeonPlayer = 0x100;

    /// <summary>
    /// A skill row as the server needs it: what it spends, what it is measured against, how long it
    /// takes and which statuses come with it. Hit is the row's own accuracy bonus in percentage
    /// points: 0 leaves the DEX/AGL roll alone, 100 is the design's forced hit (every S-craft row
    /// ships 100, which is why an S BREAK never misses while an ordinary craft can).
    /// </summary>
    public sealed record Skill(
        int Id, int Order, int Formula, int Expend, int CostType, int Cost, int AtkType, int DefType, float Power,
        float Hit,
        float SpellDelay, float Delay, int Element, int SubType, int Target, int Area,
        float Rng, bool PlusRoleRng, bool SelectMap, int SelectTargets, int CastTargets,
        int KbOrder, int KbDirection, int KbDistance,
        IReadOnlyList<Status> Statuses,
        bool? Heals = null, IReadOnlyList<int>? CleanseCases = null, bool DeathTrigger = false,
        bool NoCounter = false, bool MaxCpDoubleGuard = false, bool MaxCpFullHeal = false,
        bool MaxCpDefUp = false, bool StripMagicGuards = false, int MaxCpAllElementReduce = 0,
        bool StripDeathWards = false, int MaxCpDamageReduce = 0)
    {
        /// <summary>
        /// BattleUnit.CurrRng: a skill's own range, plus the role's RNG when its row says so. The
        /// client then lets the unit spend movement before the attack, so the tile it can actually
        /// reach is this number plus MOV (Game.Battle.Map.BattleMovableCtrl.GetAttackPath2).
        /// </summary>
        public float AttackRange(int roleRng) => Rng + (PlusRoleRng ? roleRng : 0);

        public float Reach(int roleRng, int mov) => AttackRange(roleRng) + mov;

        /// <summary>
        /// The cursor names the caster itself, not another unit. R_DesignSkillTargetRow splits the row
        /// into two sides: `select` is what the player points at, `cast` is whom the area then
        /// reaches. A self-centred craft such as Joshua's 雷光击 is Select=Self but Cast=EnemyTeam:
        /// the player clicks the caster and the circle around the caster hits the enemies. Mixing the
        /// two sides is what made the server move the caster onto an enemy tile it cannot stand on.
        /// </summary>
        public bool SelectsSelf =>
            (SelectTargets & (TargetSelf | TargetSelfDeath)) != 0 &&
            (SelectTargets & (TargetSelfTeam | TargetSelfTeamDeaths |
                TargetSelfTeamSubstitute | TargetSelfTeamDeathSubstitute |
                TargetEnemyTeam | TargetEnemyTeamSubstitute)) == 0;

        /// <summary>The cast side can reach the opposing team (an attack, debuff or enemy skill).</summary>
        public bool TargetsEnemy =>
            (CastTargets & (TargetEnemyTeam | TargetEnemyTeamSubstitute)) != 0;

        /// <summary>The select side is the caster or its own team, so no movement is needed to aim.</summary>
        public bool SelectsSameSide =>
            (SelectTargets & (TargetSelf | TargetSelfTeam | TargetSelfDeath |
                TargetSelfTeamDeaths | TargetSelfTeamSubstitute |
                TargetSelfTeamDeathSubstitute)) != 0 &&
            (SelectTargets & (TargetEnemyTeam | TargetEnemyTeamSubstitute)) == 0;
    }

    /// <summary>What SetMobGrow derives for a role row at a level; the client computes the same.</summary>
    /// <remarks>
    /// <c>Arts</c> is the design row's six skill columns, carried for the operator page's role view.
    /// It is deliberately unread by any beat: the enemy AI reads the same columns through
    /// <see cref="SkillsOfRole"/>, and a player-side unit may only cast its own kit, so an owned
    /// character can never pick up the monster kit its model also plays.
    /// </remarks>
    public sealed record Growth(
        int MaxHp, int MaxEp, int Str, int Def, int Ats, int Adf, int Spd, int Dex, int Agl,
        int Mov, int Rng, int ProvideExp, int CommonAtk, IReadOnlyList<int> Arts,
        // The four hit/evade dimensions SetRoleFormula adds from equipment and quartz. SetMobGrow
        // leaves them at 0, which is what RoleDefine.ATTRIBUTE_DEFAULT says too.
        int Hit = 0, int Miss = 0, int HitExtraRate = 0, int MissExtraRate = 0,
        // RoleDefine.ATTRIBUTE_DEFAULT gives these two a 0 base and equipment/quartz raise them;
        // Critical itself has no default row, so its statuses stay a raw rate (BattleStatuses.CritRate).
        int CriticalExtra = 0, int CriticalExtraRate = 0)
    {
        /// <summary>
        /// The number this unit's own attribute is worth before any status touches it, by the name the
        /// client's RoleAttribute enum uses. Null for the dimensions SetMobGrow does not derive -- hit,
        /// miss, critical, luck and the element columns; RoleAttributes.BaseOf gives those the value
        /// RoleDefine.ATTRIBUTE_DEFAULT starts them at, which is the base a percent on them is measured
        /// against.
        /// </summary>
        public int? AttributeOf(string name) => name switch
        {
            "MaxHp" => MaxHp,
            "MaxEp" => MaxEp,
            "Str" => Str,
            "Def" => Def,
            "Ats" => Ats,
            "Adf" => Adf,
            "Spd" => Spd,
            "Dex" => Dex,
            "Agl" => Agl,
            "Mov" => Mov,
            "Rng" => Rng,
            "Hit" => Hit,
            "Miss" => Miss,
            "HitExtraRate" => HitExtraRate,
            "MissExtraRate" => MissExtraRate,
            "CriticalExtra" => CriticalExtra,
            "CriticalExtraRate" => CriticalExtraRate,
            _ => null,
        };
    }

    /// <summary>
    /// A status instance as the client's Status class deserializes it. <c>Flags</c> is the row's
    /// StatusContextFlag, which the client filters its own pool by and which says whether the
    /// original server ages the status during a fight. <c>Attr</c> is null for the cases that gate
    /// behaviour instead of writing a number. <c>Icon</c> is the row's StatusIcon: the 1081 rows are
    /// identical in case and params, and only the icon tells 物理吸收 (1012) from 魔法吸收 (1054).
    /// </summary>
    public sealed record Status(int Id, int Case, IReadOnlyList<int> Params, int Flags,
        AttrEffect? Attr = null)
    {
        public int Icon { get; init; }

        // R_DesignStatusRow's event counter (int32_10 / boolean_11). 0 means the row has none.
        public int EventCounterCap { get; init; }
        public bool EventCounterVisible { get; init; }
        public int ExcludingGroup { get; init; }
    }

    /// <summary>
    /// The attribute a status case rewrites, read off the client's own handler classes: the factory
    /// names the class for the case and the class names the attribute and the direction it works in.
    /// Nothing in the client does the arithmetic -- the IncreaseOrDecreaseAttr classes have no
    /// consumers -- so the number that reaches the panel comes from the server's role_update_by_status.
    /// </summary>
    public sealed record AttrEffect(string Attribute, bool Add, int TypeAt, int ValueAt)
    {
        /// <summary>
        /// The pair RoleData.AddAttribute is handed: the row's own value type, and its amount once the
        /// attribute's cap has clamped it, in the direction the handler names. Both families run the
        /// parameter through StatusUtil.CapAttr before anything reads it
        /// (GainOrLoseAttr.GetCaseParam(1), IncreaseOrDecreaseAttr.GetCaseParam(2)), and the ceiling
        /// sits on that one parameter rather than on the sum -- two +40% buffs are not one +80%.
        /// A short parameter list says nothing: no value type, no movement.
        /// </summary>
        internal (int ValueType, int Value) Parametrise(IReadOnlyList<int> caseParams)
        {
            if (TypeAt >= caseParams.Count || ValueAt >= caseParams.Count) return (0, 0);
            var capped = RoleAttributes.CapAttr(Attribute, caseParams[TypeAt], caseParams[ValueAt]);
            return (caseParams[TypeAt], Add ? capped : -capped);
        }

        /// <summary>
        /// How far this status moves the attribute, given what it is worth with nothing on it. Point
        /// is the row's own number; Percent is read as a share of that base, which is the only reading
        /// the pair supports once the client's cap helper (StatusUtil.IsAttrPercentCapReached) treats
        /// it as a magnitude next to the same attribute. ToPoint and ToPercent have no cap rule there
        /// and appear in no status or skill row, so a row naming one moves nothing.
        /// </summary>
        public float? DeltaOf(IReadOnlyList<int> caseParams, int baseValue)
        {
            var (valueType, value) = Parametrise(caseParams);
            return valueType switch
            {
                AttrValueType.Point or AttrValueType.Percent =>
                    RoleAttributes.Step(valueType, value, baseValue),
                _ => null,
            };
        }
    }

    /// <summary>What the client reads off the mob_group row at battle start.</summary>
    public sealed record MobGroup(
        int CombatState, int Deployment, int MobClass, bool NotShowVictory, bool NotShowLoading,
        int PlusCpPlayer, int PlusCpEnemy);

    /// <summary>
    /// An at_bonus row. ATBonusData ships only its id and resolves everything else through
    /// RTDesignUtil.ATBonusForm.GetRow(Id), so the server has the same columns to work with: the
    /// case, the icon that names which resource/effect the row grants, and the panel's number.
    /// </summary>
    public sealed record AtBonus(int Id, int Case, int Icon, int Num, int Info)
    {
        /// <summary>ATBonusCase.NoDelay -- the single case GetTarry reads (TimeLineManager.cs:256).</summary>
        public bool IsNoDelay => Case == AtBonusCaseNoDelay;
        public bool IsRestore => Case == AtBonusCaseRestore;
        public bool IsCritical => Case == AtBonusCaseCritical;
        public bool IsGuard => Case == AtBonusCaseGuard;
        public bool IsDeath => Case == AtBonusCaseDamage;
    }

    public const int AtBonusCaseNone = 0;
    public const int AtBonusCaseRestore = 1;
    public const int AtBonusCaseDamage = 11;
    public const int AtBonusCaseCritical = 12;
    public const int AtBonusCaseGuard = 13;
    public const int AtBonusCaseNoDelay = 21;

    /// <summary>Every at_bonus id the export carries, for a fight's random window.</summary>
    public static IReadOnlyList<int> AtBonusIds { get; } =
        Document.at_bonuses.Keys.Select(int.Parse).OrderBy(id => id).ToArray();

    /// <summary>The at_bonus row, or null when the export does not carry the id.</summary>
    public static AtBonus? AtBonusOf(int id) =>
        Document.at_bonuses.TryGetValue(id.ToString(), out var row)
            ? new AtBonus(id, row.@case, row.icon, row.num, row.info)
            : null;

    /// <summary>
    /// A battle item, resolved through ItemSetting.BattleGroup. Param1 is the skill the item casts;
    /// Delay is the item's own tarry, not the skill's.
    /// </summary>
    public sealed record Item(int Id, int SkillId, int Delay, int Class, int BattleGroup);

    public static IReadOnlyList<int> ItemIds { get; } =
        Document.items.Keys.Select(int.Parse).OrderBy(id => id).ToArray();

    public static Item? ItemOf(int id) =>
        Document.items.TryGetValue(id.ToString(), out var row)
            ? new Item(id, row.param1, row.delay, row.@class, row.battle_group)
            : null;

    /// <summary>
    /// Resolve one role_target row id to the SkillTarget bits. A row the export cannot name falls
    /// back to the enemy team: that is what every attack row in this slice means, and a silent
    /// "no target" would turn a missing row into a skill that does nothing.
    /// </summary>
    private static int TargetFlagsOf(int roleTargetId)
    {
        if (!Document.role_targets.TryGetValue(roleTargetId.ToString(), out var row) ||
            row.flags.Length < 9)
        {
            return 0;
        }
        int[] bits =
        [
            TargetSelf, TargetSelfDeath, TargetSelfTeam, TargetSelfTeamDeaths,
            TargetSelfTeamSubstitute, TargetSelfTeamDeathSubstitute,
            TargetEnemyTeam, TargetEnemyTeamSubstitute, TargetDungeonPlayer,
        ];
        var flags = 0;
        for (var i = 0; i < bits.Length; i++)
        {
            if (row.flags[i]) flags |= bits[i];
        }
        return flags;
    }

    /// <summary>The skill row, or null when the export does not carry it.</summary>
    public static Skill? SkillOf(int skillId)
    {
        if (!Document.skills.TryGetValue(skillId.ToString(), out var row))
        {
            return null;
        }
        Document.skill_targets.TryGetValue(row.target.ToString(), out var target);
        var select = target is null ? TargetEnemyTeam : TargetFlagsOf(target.select);
        var cast = target is null ? select : TargetFlagsOf(target.cast);
        // role_target 1 is the empty "Map" row; a cast must still name a side, so an empty cast
        // inherits the select side (and a row that named neither remains an enemy skill).
        if (cast == 0) cast = select == 0 ? TargetEnemyTeam : select;
        return new Skill(skillId, row.order, row.formula, row.expend, row.cost_type, row.cost, row.atk_type, row.def_type,
            row.power, row.hit, row.spell_delay, row.delay, row.element, row.sub_type, row.target,
            target?.area ?? row.area, row.rng, row.plus_role_rng,
            target?.select_map ?? row.select_map, select, cast,
            row.kb_order, row.kb_direction, row.kb_distance, StatusesOf(row),
            row.heals, CleanseCasesOf(row.cleanse), row.death_trigger,
            row.no_counter, row.max_cp_double_guard, row.max_cp_full_heal, row.max_cp_def_up, row.strip_magic_guards, row.max_cp_all_element_reduce,
            row.strip_death_wards, row.max_cp_damage_reduce);
    }

    /// <summary>
    /// The role's own 自爆 row, the blast a beaten unit sets off. Every 自爆 in the skill table is a
    /// death_trigger row (the export marks them by name), and the role's design skill columns are
    /// what the client preloads, so the blast always plays from the victim's own row: 熔岩软体兽
    /// uses 20001, the sweepers 5018/5022, the bomb frogs 3616/4071. A quest-tuned story row may
    /// override those columns and drop the 自爆 one (200000166 清扫机器人 carries 4728/4729/4731
    /// only); its ai_policy still names the species row that carries it (900616 → 5018), so the
    /// lookup follows that link. Non-numeric policies (bandit AI bands like "0,8801,8811") stop it.
    /// </summary>
    public static Skill? SelfDestructOfRole(int roleId)
    {
        var seen = new HashSet<int>();
        for (var row = roleId; row != 0 && seen.Add(row);)
        {
            if (!Roles.TryGetValue(row, out var role)) return null;
            foreach (var id in role.skills)
                if (SkillOf(id) is { DeathTrigger: true } skill) return skill;
            row = int.TryParse(role.ai_policy, out var policy) ? policy : 0;
        }
        return null;
    }

    /// <summary>
    /// The status cases a support art's description promises to remove. Its add rows (10102/10111/
    /// 10112) are Basic markers with no case, so the client prints the removal but the original
    /// server is the side that sends the Remove frames. 能力低下 covers the StatusCase.Decrease*
    /// attribute family (513-557) plus the hit/miss and critical-extra downs; cost and damage rows
    /// are a different family and stay.
    /// </summary>
    private static readonly int[] AilmentCases =
    [
        BattleStatuses.Case.BanCrafts, BattleStatuses.Case.BanArts, BattleStatuses.Case.BanItems,
        BattleStatuses.Case.Stun, BattleStatuses.Case.Petrify, BattleStatuses.Case.Chaos,
        BattleStatuses.Case.Blind, BattleStatuses.Case.Flee, BattleStatuses.Case.Sleep,
        BattleStatuses.Case.Toxic, BattleStatuses.Case.Burn, BattleStatuses.Case.Freeze,
    ];

    private static readonly int[] DebuffCases =
    [
        513, 515, 517, 519, 521, 523, 525, 527, 529, 531, 533, 535, 537, 539, 541,
        543, 545, 547, 549, 551, 553, 555, 557, 673, 675, 677, 679,
    ];

    public static IReadOnlyList<int> CleanseCasesOf(string? cleanse) => cleanse switch
    {
        "burn" => [BattleStatuses.Case.Burn],
        "ailments" => AilmentCases,
        "debuffs" => DebuffCases,
        // 「解除全状态异常/能力低下」 clears both families, as its text promises.
        "all" => [.. AilmentCases, .. DebuffCases],
        _ => [],
    };

    /// <summary>
    /// The ids the client can name on opcode 103. R_DesignSkillForm.OnParsed keeps every row with
    /// Type == Magic and the MobArt flag clear as its art pool, RoleData.SetRoleGrow then rebuilds a
    /// character's arts from its orbment and quartz elements against that pool, and the 魔法 tab is
    /// whatever survives. No payload field adds to it, so this is the whole set the server has to be
    /// able to resolve -- anything outside is an id only a story guest can carry.
    /// </summary>
    public static readonly IReadOnlySet<int> ArtSkills = Document.art_skills.ToHashSet();

    /// <summary>
    /// Highest damaging-art power per element among the client-offerable art pool (協奏曲's
    /// 「使用7种属性最高级导力魔法时」). Element 0 / absent returns 0.
    /// </summary>
    private static readonly Lazy<IReadOnlyDictionary<int, int>> TopArtPowerTable = new(() =>
    {
        var best = new Dictionary<int, int>();
        foreach (var id in ArtSkills)
        {
            if (!Document.skills.TryGetValue(id.ToString(), out var row) ||
                row.sub_type != 3 || row.formula != 0 || row.atk_type != 1 ||
                row.element is < 1 or > 7) continue;
            var power = (int)MathF.Round(row.power);
            if (!best.TryGetValue(row.element, out var old) || power > old)
                best[row.element] = power;
        }
        return best;
    });

    public static int TopArtPower(int element) =>
        TopArtPowerTable.Value.TryGetValue(element, out var power) ? power : 0;

    /// <summary>
    /// What a cast pays from the pool its <c>expend</c> names. EnCostType decides whether the
    /// <c>cost</c> column is an absolute value or a percentage of the current or maximum pool --
    /// 玲·歼灭 spends 100% of what she has, which is why the S BREAK clears the bar rather than
    /// subtracting a fixed 100.
    ///
    /// SkillInfo.ComputeCost then scales that number by the role's own rates: an EP row by the
    /// element's EpCostRate, a CP row by CpCostRate plus CpCostPoint. An S BREAK is exempt from the
    /// CP pair (the client's <c>SubType != SCraft</c> branch), which is why its 100% of current CP
    /// stays exactly the whole bar. The rates are ordinary RoleAttributes (41-49), so a status that
    /// writes CpCostPoint -- 221 lowers it by 6, 620 raises it by 4 -- changes the number the wheel
    /// shows and therefore the number the server has to charge.
    /// </summary>
    public static int CostOf(Skill skill, int current, int max,
        int epRatePercent = 100, int cpRatePercent = 100, int cpCostPoint = 0)
    {
        var cost = AdjustedCost(skill, skill.Cost, epRatePercent, cpRatePercent, cpCostPoint);
        return skill.CostType switch
        {
            CostTypeNowValuePercent => (int)MathF.Floor(current * cost / 100f),
            CostTypeMaxValuePercent => (int)MathF.Floor(max * cost / 100f),
            _ => cost,
        };
    }

    /// <summary>SkillInfo.ComputeCost's two branches, on the row's own cost column.</summary>
    private static int AdjustedCost(Skill skill, int cost,
        int epRatePercent, int cpRatePercent, int cpCostPoint)
    {
        if (skill.Expend == ExpendEp)
            return (int)MathF.Floor(cost * epRatePercent / 100f);
        if (skill.Expend == ExpendCp && skill.SubType != SubTypeScraft)
            return Math.Max(0, (int)MathF.Floor(cost * cpRatePercent / 100f + cpCostPoint));
        return cost;
    }

    /// <summary>
    /// RoleData.GetSkillInfoEffect's EpCostRate dictionary: element 0 is fixed at 100, and 1..7 are
    /// the role's own attributes. Null means "not an element an EP cost is scaled by".
    /// </summary>
    public static string? EpCostRateAttribute(int element) => element switch
    {
        1 => "EarthEpCostRate",
        2 => "WaterEpCostRate",
        3 => "FireEpCostRate",
        4 => "WindEpCostRate",
        5 => "TimeEpCostRate",
        6 => "SpaceEpCostRate",
        7 => "MirageEpCostRate",
        _ => null,
    };

    /// <summary>The status rows a skill applies, with the case parameters the table ships.</summary>
    public static IReadOnlyList<Status> StatusesOf(int skillId) =>
        Document.skills.TryGetValue(skillId.ToString(), out var row) ? StatusesOf(row) : [];

    /// <summary>
    /// Every battle status the full design table can apply, whether or not one of the 73 exported
    /// skills names it today. The engine is generic; this is the catalogue it can resolve.
    /// </summary>
    public static IReadOnlyList<int> StatusIds { get; } =
        Document.statuses.Keys.Select(int.Parse).OrderBy(id => id).ToArray();

    /// <summary>Membership of a named-effect status_group (e.g. 612 可憐な羽, 463 AT DOWN).</summary>
    public static IReadOnlySet<int> StatusGroupMembers(int groupId) =>
        Document.status_group_members.TryGetValue(groupId.ToString(), out var ids)
            ? ids.ToHashSet()
            : new HashSet<int>();

    /// <summary>True when the status's own row names an excluding group containing the given id.</summary>
    public static bool StatusExcludes(int excludingStatusId, int incomingStatusId)
    {
        if (StatusOf(excludingStatusId) is not { ExcludingGroup: > 0 } status) return false;
        return StatusGroupMembers(status.ExcludingGroup).Contains(incomingStatusId);
    }

    /// <summary>The status row, or null when the export does not carry the id.</summary>
    public static Status? StatusOf(int id) =>
        Document.statuses.TryGetValue(id.ToString(), out var row)
            ? new Status(id, row.@case, row.@params, row.flags, ToEffect(row.attr))
            {
                Icon = row.icon,
                EventCounterCap = row.event_counter_cap,
                EventCounterVisible = row.event_counter_visible,
                ExcludingGroup = row.excluding_group,
            }
            : null;

    /// <summary>
    /// The cases R_DesignStatusGroupRow calls "能力低下" (200000). The row is keyed by a pseudo
    /// status id rather than by the individual case, so the lookup has to widen the same way
    /// Akatsuki's _status_resist_chance does.
    /// </summary>
    private static readonly int[] StatDownCases =
    [
        517, 519, 521, 523, 525, 527, 529, 531, 533, 535, 537, 539, 541,
        673, 675, 677, 679, 681, 683, 685, 687, 689, 691, 693,
    ];

    /// <summary>
    /// How likely this role is to resist one status, 0..100. R_DesignRoleRow.StatusResistOnView
    /// names a status_group; each row in it carries an affinity percentage in _groupParams[0]
    /// (100 = always lands, 0 = never), so the resist chance is 100 - the best matching affinity.
    /// A role with group 0 has no row and resists nothing, which is the client's own default.
    /// </summary>
    public static int StatusResistChanceFor(int roleId, int statusId, int caseId)
    {
        if (!Roles.TryGetValue(roleId, out var role) || role.status_resist_group == 0) return 0;
        if (!Document.status_groups.TryGetValue(role.status_resist_group.ToString(), out var rows))
            return 0;

        var wanted = new HashSet<int>();
        if (statusId != 0) wanted.Add(statusId);
        if (caseId == 1056) wanted.Add(200001);
        if (caseId is 262 or 263) wanted.Add(199999);
        if (StatDownCases.Contains(caseId)) wanted.Add(200000);

        var best = -1;
        foreach (var row in rows)
        {
            var matches = row.StatusId != 0
                ? wanted.Contains(row.StatusId)
                : row.CaseId != 0 && row.CaseId == caseId;
            if (matches) best = Math.Max(best, row.Chance);
        }
        return best < 0 ? 0 : Math.Clamp(100 - best, 0, 100);
    }

    private static IReadOnlyList<Status> StatusesOf(SkillRow row)
    {
        return row.adds
            .Where(add => Document.statuses.ContainsKey(add.status.ToString()))
            .Select(add =>
            {
                var status = Document.statuses[add.status.ToString()];
                // Status.GetCaseParam indexes the wire list straight, with no fallback to the row --
                // the ctor that meant to pad it loops over an empty list. So a cast that only names
                // the first parameter still has to ship the row's tail, or the handler throws.
                var parameters = status.@params.ToArray();
                for (var i = 0; i < add.@params.Count && i < parameters.Length; i++)
                {
                    parameters[i] = add.@params[i];
                }
                return new Status(add.status, status.@case, parameters, status.flags,
                    ToEffect(status.attr))
                {
                    Icon = status.icon,
                    EventCounterCap = status.event_counter_cap,
                    EventCounterVisible = status.event_counter_visible,
                    ExcludingGroup = status.excluding_group,
                };
            }).ToList();
    }

    private static AttrEffect? ToEffect(AttrRow? row) => row is null ? null
        : new AttrEffect(row.name, row.add, row.type_at, row.value_at);

    /// <summary>
    /// design_role's element column (ElementType.Void=0, Earth=1, Water=2, Fire=3, Wind=4,
    /// Time=5, Space=6, Mirage=7). The element matchup ring uses this on normal attacks.
    /// </summary>
    public static int RoleElement(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.element : 0;

    /// <summary>
    /// design_role's LevelManual column -- the level the client plays this row at. UIMonsterRecord.cs:61
    /// reads it and hands it to GetMobClone, so picking a species row picks its level too; that is what
    /// lets a training board name its enemy without a hand-written level anywhere.
    /// </summary>
    public static int LevelManual(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.level_manual : 0;

    /// <summary>
    /// design_role's size column: 1 is a body-Three unit, which occupies the whole 3x3 cell its tile
    /// names (BattleRoleProperty.cs:190 reads the same column for the footprint). Such a unit has to be
    /// deployed on a 3x3 cell's center or its own body hangs off the board, so a roster assigns tiles by
    /// this number rather than by rank.
    /// </summary>
    public static int BodySize(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.size : 0;

    /// <summary>
    /// The board side a unit's body covers. <c>design_role.size</c> is the client's
    /// <c>EnDeploymentSize</c>: 1 is Three (a 3x3 footprint), everything else is One (1x1). This
    /// build's enum carries no 2x2 size; the eight-hundred-odd size-1 rows are all bosses/large
    /// monsters that occupy the whole 3x3 cell their tile names.
    /// </summary>
    public static int FootprintSide(int roleId) => BodySize(roleId) == 1 ? 3 : 1;

    /// <summary>
    /// The tiles a body covers when its center is (x, y), in the client's own
    /// <c>DeploymentDefine.GetSize</c> shape. The engine, the roster validator and the operator
    /// page all read this one helper, so a change to the footprint cannot reach only one of them.
    /// </summary>
    public static IEnumerable<(int X, int Y)> Footprint(int roleId, int x, int y)
    {
        if (FootprintSide(roleId) == 1)
        {
            yield return (x, y);
            yield break;
        }
        for (var dx = -1; dx <= 1; dx++)
            for (var dy = -1; dy <= 1; dy++)
                yield return (x + dx, y + dy);
    }

    /// <summary>Whether every cell of a body at (x, y) is inside a width x height board.</summary>
    public static bool FootprintInside(int roleId, int x, int y, int width, int height)
    {
        var half = FootprintSide(roleId) / 2;
        return x - half >= 0 && x + half < width && y - half >= 0 && y + half < height;
    }

    /// <summary>
    /// The xp a consumed character hands to its trainer, read by that character's own training group
    /// and level. SafeGetRow answers a group or level it has no row for with the default struct --
    /// no xp, no cost -- and a monster row's group is 0, which is not in the table at all, so the
    /// same "no row" falls out here instead of throwing.
    /// </summary>
    public static (int Xp, int CurrencyType, int CurrencyAmount) TrainingCostOf(
        int trainingGroup, int level)
    {
        TrainingRow? row = null;
        if (Document.training_costs.TryGetValue(trainingGroup.ToString(), out var group))
            group.TryGetValue(level.ToString(), out row);
        return (row?.xp ?? 0, row?.currency_type ?? 0, row?.currency_amount ?? 0);
    }

    /// <summary>design_role's TrainingGroup column -- the role_training ladder a character pays with.</summary>
    public static int TrainingGroupOf(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.training_group : 0;

    /// <summary>PlayerRole.CalcTrainingResult skips a consumed character whose row is not in the table.</summary>
    public static bool HasRole(int roleId) => Roles.ContainsKey(roleId);

    /// <summary>The role ids the battle tables carry; the operator page lists every selectable one.</summary>
    public static IEnumerable<int> RoleIds => Roles.Keys;

    /// <summary>design_role's rarity column: the star band kizuna_unlock reads.</summary>
    public static int RarityOf(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.rarity : 0;

    /// <summary>The six skill columns a role row names, in row order; the role's own arts/crafts.</summary>
    public static IReadOnlyList<int> SkillsOfRole(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.skills : [];

    /// <summary>
    /// R_DesignRoleRow.AddSkills -- the five passive/support skills a role carries. The client only
    /// reads the array in CheckStatusResisOnView, so the original server is what applied it: a mob's
    /// own marker passives live here (100023 → 15005), and a support character's team-wide 辅助技能
    /// does too (800840 → 12247). The side each one lands on comes from its own skill_target row.
    /// </summary>
    public static IReadOnlyList<int> AddSkillsOfRole(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.add_skills : [];

    /// <summary>
    /// The design row an operator reads beside a level-scaled stat block. <see cref="Hp"/> and
    /// <see cref="HpRate"/> are the two numbers <see cref="MobGrowth"/> composes: a row whose base HP
    /// is 0 still grows through its rate, which is why a catalogue entry can show no flat HP and still
    /// have plenty at a battle level.
    /// </summary>
    public sealed record RoleFacts(
        float Hp, float HpRate, int Ep, float Str, float StrRate, float Def, float DefRate,
        float Ats, float AtsRate, float Adf, float AdfRate, float Spd, float SpdRate,
        float Dex, float DexRate, float Agl, float AglRate, int Mov, int Rng, int Exp,
        int Faction, int Size, int Rarity, int LevelGroup, int TrainingGroup,
        int CommonAtk, IReadOnlyList<int> Skills);

    public static RoleFacts? FactsOf(int roleId)
    {
        if (!Roles.TryGetValue(roleId, out var role)) return null;
        return new RoleFacts(
            role.hp, role.hpr, role.ep,
            role.str, role.strr, role.def, role.defr,
            role.ats, role.atsr, role.adf, role.adfr,
            role.spd, role.spdr, role.dex, role.dexr,
            role.agl, role.aglr, role.mov, role.rng, role.exp,
            role.faction, role.size, role.rarity,
            role.level_group, role.training_group, role.common_atk, role.skills);
    }

    /// <summary>
    /// The craft_learning group the client rebuilds an owned role's 战技 tab from. RoleData.CraftGroup
    /// reads the same column off the design row; the server needs it to hand the client a craft_data
    /// entry, because PlayerRole.CheckAndSetCraft clears the list for any group it was not synced.
    /// </summary>
    public static int CraftGroupOf(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.craft_group : 0;

    /// <summary>The role's 反击 skill id (R_DesignRoleRow._counter), or 0 when it cannot counter.</summary>
    public static int CounterOf(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.counter : 0;

    /// <summary>
    /// design_role's NonRegular column -- 1 for the 咪西 rows the story hands out, 0 for a character
    /// the account can build. It is the client's own gate, not ours: EditTeamRule refuses a team slot
    /// for such a card (「此角色无法加入队伍」, :31-34 and :124-127) and TrainingRule a feed slot. The
    /// 编成 crew list does not hide that card, though -- it sorts with RoleSorting, which orders by
    /// level descending and knows nothing about the Mask bit UIRoleDataMng would sink, so a fixed-LV30
    /// 咪西 is that list's head card whatever the payload order is (#85).
    /// </summary>
    public static bool NonRegular(int roleId) => Roles.TryGetValue(roleId, out var role) && role.non_regular;

    /// <summary>
    /// The sepith a defeated enemy pays. The client builds the same map from the role's
    /// GiftGroup: DropSepithData.Create (Game.Player.Role/DropSepithData.cs:25) resolves the group
    /// as a giftbox and keeps its type-1 currency entries; UISepithCard shows that pool in the
    /// battle watch and monster record. The seven ids are 32-38 (earth, water, fire, wind, time,
    /// space, mirage); level is not an input, the pool is fixed per role row.
    /// </summary>
    public static IReadOnlyDictionary<int, int> SepithOf(int roleId)
    {
        if (!Roles.TryGetValue(roleId, out var role) || role.sepith.Count == 0)
            return EmptySepith;
        return role.sepith.ToDictionary(
            pair => int.Parse(pair.Key, System.Globalization.CultureInfo.InvariantCulture),
            pair => pair.Value);
    }

    private static readonly IReadOnlyDictionary<int, int> EmptySepith =
        new Dictionary<int, int>();

    /// <summary>
    /// The `level` row a character's Level frame names. RoleData.LevelMin / LevelMax (:286-288) and
    /// Level.Row (Level.cs:29) both resolve a level track through this id, and for a character the id
    /// is its own design row's level_group -- which is why a Level frame cannot borrow another track's.
    /// </summary>
    public static LevelCurve CurveOfRole(int roleId) =>
        Curve(Roles.TryGetValue(roleId, out var role)
            ? role.level_group
            : throw new InvalidOperationException(
                $"role {roleId} is not in the exported design rows, so no level curve names it"));

    public static LevelCurve Curve(int levelGroup) =>
        Document.levels.TryGetValue(levelGroup.ToString(), out var row)
            ? new LevelCurve(row.lv_min, row.lv_max, row.xp_caps, row.auto_update)
            : throw new InvalidOperationException(
                $"level row {levelGroup} is not in the export; re-run work/export_battle_timing.py");

    /// <summary>
    /// The `level` row id a character's Level frame has to carry. Tolerant where
    /// <see cref="CurveOfRole"/> is not: a login sync that throws would strand the client on the loading
    /// panel, and a row the export cannot name reads as 0, which the client's SafeGetRow answers with
    /// its default rather than with an exception.
    /// </summary>
    public static int LevelRowOfRole(int roleId) =>
        Roles.TryGetValue(roleId, out var role) ? role.level_group : 0;

    /// <summary>
    /// The level a character arrives at: where its own curve starts. That is 1 for a trainable role but
    /// 30 for the fixed-level award rows, and the Level frame has to say the same number or the panel
    /// draws a character one level below the stats its row composes. Nothing may throw here: an owned
    /// role the export cannot name would otherwise fail the whole login sync.
    /// </summary>
    public static int StartingLevel(int roleId) =>
        Roles.TryGetValue(roleId, out var role) &&
        Document.levels.TryGetValue(role.level_group.ToString(), out var row)
            ? row.lv_min
            : 1;

    /// <summary>One level track, walked the way Level.cs walks it.</summary>
    public sealed record LevelCurve(
        int LvMin, int LvMax,
        IReadOnlyDictionary<string, int> XpCaps,
        IReadOnlyDictionary<string, bool> AutoUpdate)
    {
        /// <summary>Level.XpCap: the top level has no cap, because nothing is left to reach.</summary>
        public int XpCap(int lv) => lv < LvMax ? XpCaps.GetValueOrDefault(lv.ToString()) : 0;

        /// <summary>Whether the client would step over this level by itself, or wait for a request.</summary>
        public bool AutoUpdatesAt(int lv) => AutoUpdate.GetValueOrDefault(lv.ToString());

        /// <summary>
        /// Level.CalcNewLv: spend the gain against each level's cap in turn and stop where the xp runs
        /// out. At the ceiling the leftover is floored by the (empty) cap, so a maxed track parks at
        /// its cap instead of counting up forever.
        /// </summary>
        public (int Lv, int Xp) AddXp(int lv, int xp, int gain)
        {
            while (true)
            {
                var need = XpCap(lv) - xp;
                if (lv >= LvMax) return (lv, Math.Min(xp + gain, need));
                if (gain < need) return (lv, xp + gain);
                if (!AutoUpdatesAt(lv)) return (lv, need);
                gain -= need;
                lv++;
                xp = 0;
            }
        }
    }

    /// <summary>
    /// RoleData.SetMobGrow mirrored: the stats the client derives for this role row at this level.
    /// The rows are float32 on both sides and FloorToInt floors toward negative infinity in both
    /// languages, so the same expressions land on the same integers.
    /// </summary>
    public static Growth MobGrowth(int roleId, int level)
    {
        if (!Roles.TryGetValue(roleId, out var role))
        {
            throw new InvalidOperationException($"role {roleId} is not in the exported design rows");
        }
        var hpLv = level <= 25
            ? MathF.Pow(level, 1.8f) + level * 20f + 100f
            : MathF.Pow(level, 1.6f) + level * 40f + 100f;
        return new Growth(
            (int)MathF.Floor(role.hp + role.hpr * hpLv),
            role.ep,
            (int)MathF.Floor(role.str + role.strr * level * 9.15f),
            (int)MathF.Floor(role.def + role.defr * (MathF.Pow(level, 1.1f) + level * 3.75f + 15f)),
            (int)MathF.Floor(role.ats + role.atsr * (MathF.Pow(level, 1.1f) + level * 10f + 30f)),
            (int)MathF.Floor(role.adf + (level - 1) * role.adfr),
            (int)Math.Floor(Math.Round(role.spd + (level - 1) * role.spdr, 4)),
            (int)MathF.Floor(role.dex + (level - 1) * role.dexr),
            (int)MathF.Floor(role.agl + (level - 1) * role.aglr),
            role.mov,
            role.rng,
            role.exp,
            role.common_atk,
            role.skills);
    }

    // RoleAttribute ids for the slots SetRoleFormula sums at equipment level 0.
    private const int MaxHpAttribute = 2;
    private const int MaxEpAttribute = 4;
    private const int StrAttribute = 6;
    private const int DefAttribute = 7;
    private const int AtsAttribute = 8;
    private const int AdfAttribute = 9;
    private const int MovAttribute = 11;
    private const int DexAttribute = 12;
    private const int AglAttribute = 13;
    private const int RngAttribute = 14;

    /// <summary>
    /// Game.Player.Role/RoleAttribute.cs. Only the ids a board may hand the client are named; the
    /// frame that carries them is S2CAttrUpdate, whose intargs are [order, id, value].
    /// </summary>
    public static readonly IReadOnlyDictionary<string, int> RoleAttributeIds =
        new Dictionary<string, int>
        {
            ["Hp"] = 1,
            ["MaxHp"] = 2,
            ["Ep"] = 3,
            ["MaxEp"] = 4,
            ["Cp"] = 5,
            ["Str"] = 6,
            ["Def"] = 7,
            ["Ats"] = 8,
            ["Adf"] = 9,
            ["Spd"] = 10,
            ["Mov"] = 11,
            ["Dex"] = 12,
            ["Agl"] = 13,
            ["Rng"] = 14,
            ["Hit"] = 15,
            ["HitExtraRate"] = 16,
            ["Miss"] = 17,
            ["MissExtraRate"] = 18,
        };

    /// <summary>
    /// The stats a board may author itself instead of deriving from the role row. CN01's staging
    /// needs the three pools (MaxHp/MaxEp/SPD) and the four attack/defence columns the video's
    /// damage numbers pin (Joshua's 3816 and Ren's 34750); the rest stay on SetMobGrow.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, Func<Growth, int, Growth>> Drafts =
        new Dictionary<string, Func<Growth, int, Growth>>
        {
            ["MaxHp"] = (stats, value) => stats with { MaxHp = value },
            ["MaxEp"] = (stats, value) => stats with { MaxEp = value },
            ["Str"] = (stats, value) => stats with { Str = value },
            ["Def"] = (stats, value) => stats with { Def = value },
            ["Ats"] = (stats, value) => stats with { Ats = value },
            ["Adf"] = (stats, value) => stats with { Adf = value },
            ["Spd"] = (stats, value) => stats with { Spd = value },
            ["Dex"] = (stats, value) => stats with { Dex = value },
            ["Agl"] = (stats, value) => stats with { Agl = value },
            ["Hit"] = (stats, value) => stats with { Hit = value },
            ["Miss"] = (stats, value) => stats with { Miss = value },
        };

    /// <summary>Whether <see cref="Drafted"/> knows this stat name.</summary>
    public static bool CanAuthor(string name) => Drafts.ContainsKey(name);

    /// <summary>
    /// The growth a board asked for instead of the one the role row derives. This is staging, not a
    /// second formula: the CN01 party is shown at the numbers the video's panel reads, and no level of
    /// the guest rows produces them. The fight's every other number -- damage, AT, the shared curve --
    /// still runs off the returned struct, so a board that authors nothing behaves as before.
    /// </summary>
    public static Growth Drafted(Growth stats, IReadOnlyDictionary<string, int> overrides)
    {
        foreach (var (name, value) in overrides)
        {
            if (!Drafts.TryGetValue(name, out var draft))
                throw new InvalidOperationException($"'{name}' is not a stat a board may author");
            stats = draft(stats, value);
        }
        return stats;
    }

    /// <summary>
    /// RoleData.SetRoleGrow for an owned role: the rarity-scaled growth from the level table's
    /// minimum, with no SetRoleFormula step applied. A guest carried with faction/resume set grows
    /// through <see cref="MobGrowth"/> instead, and every battle mob does too.
    /// </summary>
    public static Growth BaseGrowth(int roleId, int level)
    {
        if (!Roles.TryGetValue(roleId, out var role))
        {
            throw new InvalidOperationException($"role {roleId} is not in the exported design rows");
        }
        var grow = RarityGrow(role.rarity);
        var steps = level - LevelMin(role.level_group);
        int Grown(float value, float rate) => (int)MathF.Floor(value + steps * rate * grow);
        return new Growth(
            Grown(role.hp, role.hpr * 25f),
            role.ep,
            Grown(role.str, role.strr),
            Grown(role.def, role.defr),
            Grown(role.ats, role.atsr),
            Grown(role.adf, role.adfr),
            (int)Math.Floor(Math.Round(role.spd + steps * role.spdr * grow, 4)),
            Grown(role.dex, role.dexr),
            Grown(role.agl, role.aglr),
            role.mov,
            role.rng,
            role.exp,
            role.common_atk,
            role.skills);
    }

    /// <summary>
    /// SetRoleGrow plus the role row's default weapon/armor at equipment level 0 -- the build a
    /// RoleSync payload ships before any orbment, quartz or worn item is applied. <see cref="RoleStats"/>
    /// is the full SetRoleFormula composition a battle uses; this overload stays for callers that
    /// want the bare table derivation.
    ///
    /// The CN04 formation panel reads Role.Hp, not MaxHp (issue #17), so its 630/312/625 are a
    /// current-HP snapshot and must not be imported here as a second max-HP baseline.
    /// </summary>
    public static Growth OwnedGrowth(int roleId, int level)
    {
        if (!Roles.TryGetValue(roleId, out var role))
        {
            throw new InvalidOperationException($"role {roleId} is not in the exported design rows");
        }
        var stats = BaseGrowth(roleId, level);
        return stats with
        {
            MaxHp = stats.MaxHp + EquipmentBonus(role, MaxHpAttribute),
            MaxEp = stats.MaxEp + EquipmentBonus(role, MaxEpAttribute),
            Str = stats.Str + EquipmentBonus(role, StrAttribute),
            Def = stats.Def + EquipmentBonus(role, DefAttribute),
            Ats = stats.Ats + EquipmentBonus(role, AtsAttribute),
            Adf = stats.Adf + EquipmentBonus(role, AdfAttribute),
            Spd = stats.Spd + EquipmentBonus(role, SpdAttributeId),
            Dex = stats.Dex + EquipmentBonus(role, DexAttribute),
            Agl = stats.Agl + EquipmentBonus(role, AglAttribute),
            Mov = stats.Mov + EquipmentBonus(role, MovAttribute),
            Rng = stats.Rng + EquipmentBonus(role, RngAttribute),
        };
    }

    /// <summary>The mob_group row: starting CP per side, the combat banner and the wave flags.</summary>
    public static MobGroup MobGroupOf(int groupId) =>
        Document.mob_groups.TryGetValue(groupId.ToString(), out var row)
            ? new MobGroup(row.combat_state, row.deployment, row.mob_class, row.not_show_victory,
                row.not_show_loading, row.plus_cp_player, row.plus_cp_enemy)
            : throw new InvalidOperationException($"mob_group {groupId} is not exported");

    /// <summary>
    /// The Trails hit formula: the miss chance is AGL / (5 x DEX), i.e. 100 - 20 x AGL/DEX.
    /// DEX/AGL are the values SetMobGrow/SetRoleFormula derive; HIT/MISS are the flat
    /// accuracy/evasion points equipment and statuses add, and the two extra-rate columns scale
    /// DEX/AGL before the division. Blind subtracts its own parameter from the final percentage.
    /// The client has no roll of its own -- SkillInfo copies `hit` and never reads it -- so a
    /// physical beat is the server's call. Arts skip this and always land. A skill row's own
    /// `hit` column is not part of this arithmetic: OpeningBattleScript adds it as an accuracy
    /// bonus, which is what makes an S-craft (hit 100) a forced hit.
    /// </summary>
    public static float HitChancePercent(int dex, int hit, int hitExtraRate,
        int agl, int miss, int missExtraRate, int blindPenalty = 0)
    {
        var hitv = dex + hit + dex * hitExtraRate / 100f;
        var evdv = agl + miss + agl * missExtraRate / 100f;
        if (hitv <= 0f) return 10f;
        var chance = 100f - 100f * evdv / (hitv * 5f) - blindPenalty;
        return Math.Clamp(chance, 10f, 100f);
    }

    /// <summary>
    /// The percentage of an element's damage this role takes, read off the role's element_effect
    /// row. 0 is ElementType.Void -- a skill that names no element is not scaled. The client keeps
    /// the same seven numbers on RoleData.EarthAdd..MirageAdd but never applies them to a hit.
    /// </summary>
    public static int ElementPercent(int roleId, int element)
    {
        if (element <= 0) return 100;
        if (!Roles.TryGetValue(roleId, out var role))
        {
            throw new InvalidOperationException($"role {roleId} is not in the exported design rows");
        }
        if (!Document.element_effects.TryGetValue(role.element_effect.ToString(), out var effect))
        {
            throw new InvalidOperationException(
                $"role {roleId} names element_effect {role.element_effect}, which is not exported");
        }
        return element switch
        {
            1 => effect.earth,
            2 => effect.water,
            3 => effect.fire,
            4 => effect.wind,
            5 => effect.time,
            6 => effect.space,
            7 => effect.mirage,
            _ => 100,
        };
    }

    /// <summary>
    /// TimeLineCtrl.CalcDelay, bit for bit: float tarry*100/spd (spd clamped 0..130),
    /// then MathUtil.SafeFloorToInt(v, 4) = Floor(Round(v, 4)).
    /// </summary>
    public static int CalcDelay(float tarry, int spd)
    {
        spd = Math.Clamp(spd, 0, SpdCap);
        if (tarry == 0f || spd == 0)
        {
            return 0;
        }
        var value = tarry * 100f / spd;
        return (int)Math.Floor(Math.Round(value, 4));
    }

    /// <summary>The tarry after a normal attack or craft, straight from the skill row.</summary>
    public static float SkillTarry(int skillId) =>
        Document.skills.TryGetValue(skillId.ToString(), out var row) ? row.delay : 0f;

    /// <summary>Charge time for a spell, from the same row. Zero means the skill is not chanted.</summary>
    public static float SpellDelay(int skillId) =>
        Document.skills.TryGetValue(skillId.ToString(), out var row) ? row.spell_delay : 0f;

    /// <summary>
    /// SkillInfo.ComputeSpellingTarry: floor(spell_delay * SpellingTarry[element] / 100). The map is
    /// the RoleData.spelling_tarry_change the client already holds, so the AT preview and the
    /// server's Spend use the same number.
    /// </summary>
    public static float SpellDelayFor(Skill skill, IReadOnlyDictionary<int, int>? change) =>
        change is not null && change.TryGetValue(skill.Element, out var percent)
            ? MathF.Floor(skill.SpellDelay * percent / 100f)
            : skill.SpellDelay;

    /// <summary>
    /// The unit's SPD at its level. mobGrowth selects SetMobGrow (guests carried through
    /// BattleInput.team_roles and every battle mob); otherwise SetRoleGrow + equipment.
    /// </summary>
    public static int Spd(int roleId, int level, bool mobGrowth)
    {
        if (!Roles.TryGetValue(roleId, out var role))
        {
            return 0;
        }
        var baseSpd = mobGrowth
            ? (int)Math.Floor(Math.Round(role.spd + (level - 1) * role.spdr, 4))
            : (int)Math.Floor(Math.Round(
                role.spd + (level - LevelMin(role.level_group)) * role.spdr * RarityGrow(role.rarity), 4));
        // AddAttribute is exact for integer slot values, so Ceil/Floor never shift the sum.
        return mobGrowth ? baseSpd : baseSpd + EquipmentBonus(role, SpdAttributeId);
    }

    // RARITY_GROW: 0 for rarity 0 (the CN01 guests grow through SetMobGrow instead),
    // 1 for every other rarity.
    private static float RarityGrow(int rarity) => rarity == 0 ? 0f : 1f;

    private static int LevelMin(int levelGroup) =>
        Document.levels.TryGetValue(levelGroup.ToString(), out var row) ? row.lv_min : 1;

    /// <summary>
    /// SetRoleFormula's equipment contribution to one attribute, at equipment level 0 (the level
    /// the client's RoleSync payload ships with): floor(init + lv*grow) over the slots naming it.
    /// </summary>
    private static int EquipmentBonus(RoleRow role, int attributeId)
    {
        var total = 0;
        foreach (var equipmentId in new[] { role.weapon, role.armor })
        {
            if (equipmentId == 0 || !Document.equipment.TryGetValue(equipmentId.ToString(), out var row))
            {
                continue;
            }
            for (var i = 0; i < row.attrs.Length && i < row.init.Length; i++)
            {
                if (row.attrs[i] == attributeId)
                {
                    total += row.init[i];
                }
            }
        }
        return total;
    }

    private static TimingDocument Load()
    {
        var assembly = typeof(BattleTiming).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.battle-timing.json")
            ?? throw new InvalidOperationException("Battle timing data is missing.");
        return JsonSerializer.Deserialize<TimingDocument>(stream)
            ?? throw new InvalidOperationException("Battle timing data is malformed.");
    }
}
