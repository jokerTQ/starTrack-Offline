using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The passives whose behaviour is written only in their description.
///
/// The shipped passive shell is an EnType-3 skill row that adds <c>StatusCase.Basic</c> rows with
/// every case param zero: the icon is real, the effect is not in the table. 黑道·瘦狼's 必杀之破
/// (127934 / Ⅱ 127935 / Ⅲ 127936) is the first such row the server had to run. Its add list is
/// 9195/9201/9207/8267 (all Basic, all zero-param, and none of them named anywhere in the
/// decompiled assembly), plus 724 -- the one clause that IS data-driven, a
/// <c>IncreaseTotalDamageBySkillType</c> row carrying the 15/25/35% in its params, which the
/// existing 1068 path already applied. The other two clauses (the follow-up swing and the S-craft
/// CP roll) existed nowhere but in the text; work/export_battle_passive_effects.py reads them back
/// out of the description into the file below, and this class is the typed view of that file.
/// </summary>
public static class BattlePassiveEffects
{
    /// <summary>
    /// One 追击 passive: an extra follow-up swing after a damaging craft, a CP roll on the S-craft,
    /// and a flat damage bonus on everything the carrier deals.
    /// </summary>
    public sealed record Pursuit(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("power")] int Power,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("scraft_chance")] int ScraftChance,
        [property: JsonPropertyName("scraft_cp")] int ScraftCp,
        [property: JsonPropertyName("damage_percent")] int DamagePercent,
        [property: JsonPropertyName("craft_sub_type")] int CraftSubType,
        [property: JsonPropertyName("scraft_sub_type")] int ScraftSubType,
        [property: JsonPropertyName("statuses")] IReadOnlyList<int> Statuses,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("count")] int Count = 1);

    /// <summary>
    /// One 「使用「X」后获得状态」 passive clause: the skill ids whose use triggers it and the
    /// statuses it grants the carrier. 疾驱·改 (121331/121332/121333) is the first family: after
    /// 漆黑之牙 it grants invisibility (200010049), crit rate +20% (90083) and crit damage +30%
    /// (200010050) for 3 turns. The add list only carries Basic shells, so the description export
    /// supplies the trigger ids and the status parameter overrides.
    /// </summary>
    public sealed record AfterSkill(
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int> TriggerSkills,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record StatusGrant(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("params")] IReadOnlyList<int> Params);

    /// <summary>
    /// One 「N%概率免疫X」/「所有状态异常无效」 passive clause. Cases are StatusCase ids immune to
    /// the effect, Statuses are exact status ids immune (e.g. 天堂之愿 ignores 新月护罩's 9061
    /// haste), and Chance is the independent roll (100 = always immune).
    /// </summary>
    public sealed record ImmunityRule(
        [property: JsonPropertyName("cases")] IReadOnlyList<int> Cases,
        [property: JsonPropertyName("statuses")] IReadOnlyList<int> Statuses,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>
    /// 受到伤害时给予我方全体的效果 (碧的斗志): temporary MaxHp/Spd statuses plus an immediate CP gain.
    /// </summary>
    public sealed record OnHurtPartyBuff(
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("heal_percent")] int HealPercent = 0);

    /// <summary>受到伤害时自身获得 AT 推进与 CP (精度提升·改/EX).</summary>
    public sealed record HurtSelfRule(
        [property: JsonPropertyName("at")] int At,
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>击杀敌人时获得的 CP (过激杀戮·改/EX).</summary>
    public sealed record KillRewardRule(
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>回合结束时 CP 回复 (危险陷阱·改 / 压制准备): Turns 0 = 整场战斗.</summary>
    public sealed record TurnEndCpRule(
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("turns")] int Turns,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>击伤敌人时给自己叠加的状态 (冬季协奏曲·改/EX): 每层伤害/减伤/SPD.</summary>
    public sealed record DamageStackRule(
        [property: JsonPropertyName("max_stacks")] int MaxStacks,
        [property: JsonPropertyName("damage")] int Damage,
        [property: JsonPropertyName("reduce")] int Reduce,
        [property: JsonPropertyName("spd")] int Spd,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("party")] bool Party = false,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int>? SkillTypes = null,
        [property: JsonPropertyName("spd_percent")] bool SpdPercent = false);

    /// <summary>HP 在阈值以上时获得的状态 (荣耀之盾·改 加护 / 力学研究 集中).</summary>
    public sealed record HpAboveBuffRule(
        [property: JsonPropertyName("threshold")] int Threshold,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>物理免疫盾被消耗时给予我方全体的奖励 (战鬼体魄·改).</summary>
    public sealed record WardRewardRule(
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("any_damage")] bool AnyDamage = false,
        [property: JsonPropertyName("at")] int At = 0,
        [property: JsonPropertyName("damage_percent")] int DamagePercent = 0,
        [property: JsonPropertyName("stack_damage")] bool StackDamage = false,
        [property: JsonPropertyName("ally_shield")] int AllyShield = 0);

    /// <summary>白色情人节·罗伊德 热血·EX: 普攻/战技击伤敌人时分开判定迷恋/迷人.</summary>
    public sealed record DualProcRule(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("taunt_status")] int TauntStatus,
        [property: JsonPropertyName("taunt_duration")] int TauntDuration,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("self_statuses")] IReadOnlyList<StatusGrant> SelfStatuses,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>使用指定战技前给自己施加临时状态 (舰长莉夏武器：爆雷符EX/幻月之舞EX 无视护盾概率).</summary>
    public sealed record PreSkillSelfRule(
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int> TriggerSkills,
        [property: JsonPropertyName("status")] int Status,
        [property: JsonPropertyName("params")] IReadOnlyList<int> Params,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>圣诞·亚妮拉丝 风招来: 战技击伤敌人时概率风之镰追击 + 攻击者 CP + 受击敌人 CP 减少.</summary>
    public sealed record WindScytheRule(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("cp_gain")] int CpGain,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("skill")] int Skill,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>圣诞·肯帕雷拉 魔术帷帐·改: 免死触发后的解除异常/减伤/延迟免疫.</summary>
    public sealed record DeathWardRiderRule(
        [property: JsonPropertyName("cleanse")] bool Cleanse,
        [property: JsonPropertyName("reduce")] int Reduce,
        [property: JsonPropertyName("turns")] int Turns,
        [property: JsonPropertyName("delay_immunity_turns")] int DelayImmunityTurns,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>隼之击/改: 自己受到攻击时对攻击者施加属性下降/CP 损失/嘲讽.</summary>
    public sealed record AttackedDebuffRule(
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("taunt_chance")] int TauntChance,
        [property: JsonPropertyName("taunt_status")] int TauntStatus,
        [property: JsonPropertyName("taunt_duration")] int TauntDuration,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>苍骑士·克萝蒂亚: 使用攻击战技/导力魔法击伤敌人后获得 1 回合减伤.</summary>
    public sealed record ArtCraftGuardRule(
        [property: JsonPropertyName("reduce")] int Reduce,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>使用战技时概率让敌方全体陷入恐怖 (魔界使者).</summary>
    public sealed record CraftFearRule(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("cp_cost")] int CpCost,
        [property: JsonPropertyName("drain")] int Drain,
        [property: JsonPropertyName("turns")] int Turns,
        [property: JsonPropertyName("status")] int Status,
        [property: JsonPropertyName("source")] string Source);


    /// <summary>Elise 凛々しき少女: refresh status 11379 before a craft's delay is settled.</summary>
    public sealed record CraftDelayRefresh(
        [property: JsonPropertyName("status")] int Status,
        [property: JsonPropertyName("params")] IReadOnlyList<int> Params,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("source")] string Source);

    public sealed record FeatherGrant(
        [property: JsonPropertyName("status")] int Status,
        [property: JsonPropertyName("params")] IReadOnlyList<int> Params);

    /// <summary>可憐な羽 package: marker 11398 plus the 7 attribute rows in status_group 612.</summary>
    public sealed record Feather(
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("reapply_turns")] int ReapplyTurns,
        [property: JsonPropertyName("cleanse_group")] int CleanseGroup,
        [property: JsonPropertyName("on_hit")] Dictionary<string, int> OnHit,
        [property: JsonPropertyName("package")] IReadOnlyList<FeatherGrant> Package,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>Magic-triggered death-guard rider (164473 passive / 164493 command).</summary>
    public sealed record DeathGuardTrigger(
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("marker_params")] IReadOnlyList<int> MarkerParams,
        [property: JsonPropertyName("guard")] int Guard,
        [property: JsonPropertyName("guard_params")] IReadOnlyList<int> GuardParams,
        [property: JsonPropertyName("at_down")] int AtDown,
        [property: JsonPropertyName("at_down_params")] IReadOnlyList<int> AtDownParams,
        [property: JsonPropertyName("cleanse")] bool Cleanse,
        [property: JsonPropertyName("refresh_marker")] bool RefreshMarker,
        [property: JsonPropertyName("turn_end_guard")] bool TurnEndGuard,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("magic_only")] bool MagicOnly = true);

    public sealed record DeathGuardStrip(
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int> TriggerSkills,
        [property: JsonPropertyName("condition")] string Condition,
        [property: JsonPropertyName("source")] string Source);

    public sealed record CpCostStrip(
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("cases")] IReadOnlyList<int> Cases,
        [property: JsonPropertyName("source")] string Source);

    public sealed record BurningSpirit(
        [property: JsonPropertyName("party_after_skills")] IReadOnlyList<int> PartyAfterSkills,
        [property: JsonPropertyName("grants")] IReadOnlyList<StatusGrant> Grants,
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("turn_end_enemy_cp_drain")] int TurnEndEnemyCpDrain,
        [property: JsonPropertyName("scraft_death_guard_strip")] bool ScraftDeathGuardStrip,
        [property: JsonPropertyName("source")] string Source);

    public sealed record FineFight(
        [property: JsonPropertyName("ignore_reduction_percent")] int IgnoreReductionPercent,
        [property: JsonPropertyName("shield_pierce_chance")] int ShieldPierceChance,
        [property: JsonPropertyName("pursuit_count")] int PursuitCount,
        [property: JsonPropertyName("pursuit_power")] int PursuitPower,
        [property: JsonPropertyName("pursuit_enemy_cp_loss")] int PursuitEnemyCpLoss,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("pursuit_max_targets")] int PursuitMaxTargets = 0);

    public sealed record AreaDomination(
        [property: JsonPropertyName("guard_status")] int GuardStatus,
        [property: JsonPropertyName("strip_marker")] int StripMarker,
        [property: JsonPropertyName("turn_end_chance_by_marker")] Dictionary<string, int> TurnEndChanceByMarker,
        [property: JsonPropertyName("source")] string Source);


    /// <summary>亚里欧斯 无想剑: attack/craft stacks up to N, each +25% damage / +15% crit / +15% AGL.</summary>
    public sealed record Wuxiang(
        [property: JsonPropertyName("max_stacks")] int MaxStacks,
        [property: JsonPropertyName("damage_per_stack")] int DamagePerStack,
        [property: JsonPropertyName("crit_per_stack")] int CritPerStack,
        [property: JsonPropertyName("agl_per_stack")] int AglPerStack,
        [property: JsonPropertyName("source")] string Source);

    /// <summary>阿瑞安赫德 武之至極: 铁骑 package refresh on craft + 30% next-turn buff roll.</summary>
    public sealed record Tieqi(
        [property: JsonPropertyName("refresh_statuses")] IReadOnlyList<StatusGrant> RefreshStatuses,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("trigger_marker")] int TriggerMarker,
        [property: JsonPropertyName("next_turn_buffs")] IReadOnlyList<StatusGrant> NextTurnBuffs,
        [property: JsonPropertyName("source")] string Source);


    public sealed record OnAttackHit(
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("delay")] int Delay,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("cp_chance")] int CpChance = 0);

    public sealed record AegisEye(
        [property: JsonPropertyName("hit")] int Hit,
        [property: JsonPropertyName("evade")] int Evade,
        [property: JsonPropertyName("crit")] int Crit,
        [property: JsonPropertyName("crit_damage")] int CritDamage,
        [property: JsonPropertyName("cp_cost")] int CpCost,
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("cp_per_turn")] int CpPerTurn = 0,
        [property: JsonPropertyName("enemy_vulnerable_percent")] int EnemyVulnerablePercent = 0,
        [property: JsonPropertyName("enemy_vulnerable_duration")] int EnemyVulnerableDuration = 0);

    public sealed record MajuanLegacy(
        [property: JsonPropertyName("heal_percent")] int HealPercent,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("source")] string Source);


    public sealed record ThresholdTier(
        [property: JsonPropertyName("max")] int? Max,
        [property: JsonPropertyName("rate")] int Rate);

    public sealed record ThresholdDamage(
        [property: JsonPropertyName("resource")] string Resource,
        [property: JsonPropertyName("skill_type")] int SkillType,
        [property: JsonPropertyName("tiers")] IReadOnlyList<ThresholdTier> Tiers,
        [property: JsonPropertyName("source")] string Source);


    public sealed record Struggle(
        [property: JsonPropertyName("period_marker")] int PeriodMarker,
        [property: JsonPropertyName("turn_end_at")] int TurnEndAt,
        [property: JsonPropertyName("result_craft_damage")] int ResultCraftDamage,
        [property: JsonPropertyName("result_hit")] int ResultHit,
        [property: JsonPropertyName("result_evade")] int ResultEvade,
        [property: JsonPropertyName("result_ignore_reduction")] int ResultIgnoreReduction,
        [property: JsonPropertyName("source")] string Source);

    public sealed record ZeroDrive(
        [property: JsonPropertyName("refresh_statuses")] IReadOnlyList<StatusGrant> RefreshStatuses,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("source")] string Source);


    public sealed record Ensemble(
        [property: JsonPropertyName("top_art_bonus")] int TopArtBonus,
        [property: JsonPropertyName("source")] string Source);

    public sealed record OnHitDebuff(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record OnDamagedDispel(
        [property: JsonPropertyName("members")] IReadOnlyList<int> Members,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("source")] string Source);


    public sealed record WindFang(
        [property: JsonPropertyName("refresh_statuses")] IReadOnlyList<StatusGrant> RefreshStatuses,
        [property: JsonPropertyName("source")] string Source);


    public sealed record NamedAfterSkillRule(
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int> TriggerSkills,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);


    public sealed record AzureBlade(
        [property: JsonPropertyName("refresh_statuses")] IReadOnlyList<StatusGrant> RefreshStatuses,
        [property: JsonPropertyName("ally_craft_damage")] int AllyCraftDamage,
        [property: JsonPropertyName("ally_duration")] int AllyDuration,
        [property: JsonPropertyName("bajian_damage")] int BajianDamage,
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("source")] string Source);


    public sealed record NamedAfterPartyRule(
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int> TriggerSkills,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);









    public sealed record FiePassiveRule(
        [property: JsonPropertyName("bleed_status")] int BleedStatus,
        [property: JsonPropertyName("bleed_duration")] int BleedDuration,
        [property: JsonPropertyName("pursuit_status")] int PursuitStatus,
        [property: JsonPropertyName("pursuit_duration")] int PursuitDuration,
        [property: JsonPropertyName("pursuit_power")] int PursuitPower,
        [property: JsonPropertyName("wind_element")] int WindElement,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("source")] string Source);

    public sealed record Rakshasa(
        [property: JsonPropertyName("proc_chance")] int ProcChance,
        [property: JsonPropertyName("rakshasa_statuses")] IReadOnlyList<StatusGrant> RakshasaStatuses,
        [property: JsonPropertyName("golden_statuses")] IReadOnlyList<StatusGrant> GoldenStatuses,
        [property: JsonPropertyName("ignore_reduction")] int IgnoreReduction,
        [property: JsonPropertyName("golden_ignore_reduction")] int GoldenIgnoreReduction,
        [property: JsonPropertyName("source")] string Source);

    public sealed record Valkyrie(
        [property: JsonPropertyName("threshold")] int Threshold,
        [property: JsonPropertyName("charges")] int Charges,
        [property: JsonPropertyName("ward_status")] int WardStatus,
        [property: JsonPropertyName("trigger_marker")] int TriggerMarker,
        [property: JsonPropertyName("oppress_duration")] int OppressDuration,
        [property: JsonPropertyName("oppress_statuses")] IReadOnlyList<StatusGrant> OppressStatuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record Oppress(
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("cp_forbid_turns")] int CpForbidTurns,
        [property: JsonPropertyName("source")] string Source);

    public sealed record DragonArts(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("active_refresh_chance")] int ActiveRefreshChance,
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("active_duration")] int ActiveDuration,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record AfterUsePartyRule(
        [property: JsonPropertyName("heal_percent")] int HealPercent,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("grants")] IReadOnlyList<StatusGrant> Grants,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("trigger_skills")] IReadOnlyList<int>? TriggerSkills = null,
        [property: JsonPropertyName("chance")] int Chance = 100,
        [property: JsonPropertyName("cp")] int Cp = 0);

    /// <summary>
    /// 攻击战技击伤敌人时对我方全员生效的被动 (红骑士的奋起/美丽的公主/热血向上):
    /// optional self exclusion, allies' AT advance by DelayAllies, heal/CP, and status grants.
    /// </summary>
    public sealed record AttackCraftPartyRule(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("exclude_self")] bool ExcludeSelf,
        [property: JsonPropertyName("delay_allies")] int DelayAllies,
        [property: JsonPropertyName("heal_percent")] int HealPercent,
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int>? SkillTypes = null);

    /// <summary>
    /// 神速的追击 / 神速的追击·改: 普攻或战技伤害后授予全队 1 回合追击状态，该状态携带
    /// [duration, power, chance, element, enemy_cp_loss] 参数；任何持有者攻击时按参数追加风属性伤害。
    /// </summary>
    public sealed record PartyPursuitRule(
        [property: JsonPropertyName("status")] int Status,
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("power")] int Power,
        [property: JsonPropertyName("element")] int Element,
        [property: JsonPropertyName("enemy_cp_loss")] int EnemyCpLoss,
        [property: JsonPropertyName("skill_types")] IReadOnlyList<int> SkillTypes,
        [property: JsonPropertyName("source")] string Source);

    public sealed record MarkerImmunityRule(
        [property: JsonPropertyName("marker")] int Marker,
        [property: JsonPropertyName("cases")] IReadOnlyList<int> Cases,
        [property: JsonPropertyName("source")] string Source);

    public sealed record IceProtectionRule(
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record StrategyAnalysis(
        [property: JsonPropertyName("drain_cp")] int DrainCp,
        [property: JsonPropertyName("drain_markers")] IReadOnlyList<int> DrainMarkers,
        [property: JsonPropertyName("package")] IReadOnlyList<StatusGrant> Package,
        [property: JsonPropertyName("apply_after_action")] Dictionary<string, int> ApplyAfterAction,
        [property: JsonPropertyName("source")] string Source);

    public sealed record RoyalOrder(
        [property: JsonPropertyName("turns")] int Turns,
        [property: JsonPropertyName("ward")] int Ward,
        [property: JsonPropertyName("source")] string Source);

    public sealed record BailianGuard(
        [property: JsonPropertyName("threshold")] int Threshold,
        [property: JsonPropertyName("low_cp")] int LowCp,
        [property: JsonPropertyName("damage_cp")] int DamageCp,
        [property: JsonPropertyName("damage_at")] int DamageAt,
        [property: JsonPropertyName("cleanse_on_hurt")] bool CleanseOnHurt,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record ThresholdForm(
        [property: JsonPropertyName("opening_statuses")] IReadOnlyList<StatusGrant> OpeningStatuses,
        [property: JsonPropertyName("no_knockback")] bool NoKnockback,
        [property: JsonPropertyName("hp_below")] int HpBelow,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("source")] string Source);

    public sealed record ProcBuff(
        [property: JsonPropertyName("chance")] int Chance,
        [property: JsonPropertyName("on_damage")] bool OnDamage,
        [property: JsonPropertyName("on_attack_craft_damage")] bool OnAttackCraftDamage,
        [property: JsonPropertyName("on_hurt")] bool OnHurt,
        [property: JsonPropertyName("statuses")] IReadOnlyList<StatusGrant> Statuses,
        [property: JsonPropertyName("damage_cp_status")] int DamageCpStatus,
        [property: JsonPropertyName("damage_cp")] int DamageCp,
        [property: JsonPropertyName("hurt_cp_status")] int HurtCpStatus,
        [property: JsonPropertyName("hurt_cp")] int HurtCp,
        [property: JsonPropertyName("source")] string Source);

    private sealed class Document
    {
        [JsonPropertyName("pursuit")]
        public Dictionary<string, Pursuit> Pursuit { get; init; } = new();

        [JsonPropertyName("after_skill")]
        public Dictionary<string, AfterSkill> AfterSkill { get; init; } = new();

        [JsonPropertyName("counter_crit")]
        public Dictionary<string, int> CounterCrit { get; init; } = new();

        [JsonPropertyName("immunity")]
        public Dictionary<string, ImmunityRule> Immunity { get; init; } = new();

        [JsonPropertyName("extra_immunity")]
        public Dictionary<string, List<ImmunityRule>> ExtraImmunity { get; init; } = new();

        [JsonPropertyName("on_hurt_heal")]
        public Dictionary<string, int> OnHurtHeal { get; init; } = new();

        [JsonPropertyName("death_guard_below")]
        public Dictionary<string, int> DeathGuardBelow { get; init; } = new();

        [JsonPropertyName("on_hurt_party_buff")]
        public Dictionary<string, OnHurtPartyBuff> OnHurtPartyBuff { get; init; } = new();

        [JsonPropertyName("hurt_self")]
        public Dictionary<string, HurtSelfRule> HurtSelf { get; init; } = new();

        [JsonPropertyName("kill_reward")]
        public Dictionary<string, KillRewardRule> KillReward { get; init; } = new();

        [JsonPropertyName("turn_end_cp")]
        public Dictionary<string, TurnEndCpRule> TurnEndCp { get; init; } = new();

        [JsonPropertyName("damage_stack")]
        public Dictionary<string, DamageStackRule> DamageStack { get; init; } = new();

        [JsonPropertyName("hp_above_buff")]
        public Dictionary<string, HpAboveBuffRule> HpAboveBuff { get; init; } = new();

        [JsonPropertyName("ward_reward")]
        public Dictionary<string, WardRewardRule> WardReward { get; init; } = new();

        [JsonPropertyName("craft_fear")]
        public Dictionary<string, CraftFearRule> CraftFear { get; init; } = new();

        [JsonPropertyName("dual_proc")]
        public Dictionary<string, DualProcRule> DualProc { get; init; } = new();

        [JsonPropertyName("pre_skill_self")]
        public Dictionary<string, PreSkillSelfRule> PreSkillSelf { get; init; } = new();

        [JsonPropertyName("wind_scythe")]
        public Dictionary<string, WindScytheRule> WindScythe { get; init; } = new();

        [JsonPropertyName("death_ward_rider")]
        public Dictionary<string, DeathWardRiderRule> DeathWardRider { get; init; } = new();

        [JsonPropertyName("attacked_debuff")]
        public Dictionary<string, AttackedDebuffRule> AttackedDebuff { get; init; } = new();

        [JsonPropertyName("art_craft_guard")]
        public Dictionary<string, ArtCraftGuardRule> ArtCraftGuard { get; init; } = new();

        [JsonPropertyName("craft_delay_refresh")]
        public Dictionary<string, CraftDelayRefresh> CraftDelayRefresh { get; init; } = new();

        [JsonPropertyName("feather")]
        public Feather? Feather { get; init; }

        [JsonPropertyName("death_guard_trigger")]
        public Dictionary<string, DeathGuardTrigger> DeathGuardTrigger { get; init; } = new();

        [JsonPropertyName("death_guard_strip")]
        public Dictionary<string, DeathGuardStrip> DeathGuardStrip { get; init; } = new();

        [JsonPropertyName("cp_cost_strip")]
        public CpCostStrip? CpCostStrip { get; init; }

        [JsonPropertyName("burning_spirit")]
        public Dictionary<string, BurningSpirit> BurningSpirit { get; init; } = new();

        [JsonPropertyName("fine_fight")]
        public Dictionary<string, FineFight> FineFight { get; init; } = new();

        [JsonPropertyName("area_domination")]
        public AreaDomination? AreaDomination { get; init; }

        [JsonPropertyName("wuxiang")]
        public Dictionary<string, Wuxiang> Wuxiang { get; init; } = new();

        [JsonPropertyName("tieqi")]
        public Dictionary<string, Tieqi> Tieqi { get; init; } = new();

        [JsonPropertyName("on_attack_hit")]
        public Dictionary<string, OnAttackHit> OnAttackHit { get; init; } = new();

        [JsonPropertyName("aegis_eye")]
        public Dictionary<string, AegisEye> AegisEye { get; init; } = new();

        [JsonPropertyName("majuan_legacy")]
        public Dictionary<string, MajuanLegacy> MajuanLegacy { get; init; } = new();

        [JsonPropertyName("threshold_damage")]
        public Dictionary<string, ThresholdDamage> ThresholdDamage { get; init; } = new();

        [JsonPropertyName("struggle")]
        public Dictionary<string, Struggle> Struggle { get; init; } = new();

        [JsonPropertyName("zero_drive")]
        public Dictionary<string, ZeroDrive> ZeroDrive { get; init; } = new();

        [JsonPropertyName("ensemble")]
        public Dictionary<string, Ensemble> Ensemble { get; init; } = new();

        [JsonPropertyName("on_hit_debuff")]
        public Dictionary<string, OnHitDebuff> OnHitDebuff { get; init; } = new();

        [JsonPropertyName("on_damaged_dispel")]
        public List<OnDamagedDispel> OnDamagedDispel { get; init; } = new();

        [JsonPropertyName("wind_fang")]
        public Dictionary<string, WindFang> WindFang { get; init; } = new();

        [JsonPropertyName("named_after_skill")]
        public Dictionary<string, List<NamedAfterSkillRule>> NamedAfterSkill { get; init; } = new();

        [JsonPropertyName("azure_blade")]
        public Dictionary<string, AzureBlade> AzureBlade { get; init; } = new();

        [JsonPropertyName("named_after_party")]
        public Dictionary<string, List<NamedAfterPartyRule>> NamedAfterParty { get; init; } = new();

        [JsonPropertyName("proc_buff")]
        public Dictionary<string, ProcBuff> ProcBuff { get; init; } = new();

        [JsonPropertyName("threshold_form")]
        public Dictionary<string, ThresholdForm> ThresholdForm { get; init; } = new();

        [JsonPropertyName("bailian_guard")]
        public Dictionary<string, BailianGuard> BailianGuard { get; init; } = new();

        [JsonPropertyName("opening_grants")]
        public Dictionary<string, List<StatusGrant>> OpeningGrants { get; init; } = new();

        [JsonPropertyName("strategy_analysis")]
        public StrategyAnalysis? StrategyAnalysis { get; init; }

        [JsonPropertyName("royal_order")]
        public Dictionary<string, RoyalOrder> RoyalOrder { get; init; } = new();

        [JsonPropertyName("ice_protection")]
        public Dictionary<string, IceProtectionRule> IceProtection { get; init; } = new();

        [JsonPropertyName("on_hurt_heal_percent")]
        public Dictionary<string, int> OnHurtHealPercent { get; init; } = new();

        [JsonPropertyName("after_use_party")]
        public Dictionary<string, AfterUsePartyRule> AfterUseParty { get; init; } = new();

        [JsonPropertyName("attack_craft_party")]
        public Dictionary<string, AttackCraftPartyRule> AttackCraftParty { get; init; } = new();

        [JsonPropertyName("party_pursuit")]
        public Dictionary<string, PartyPursuitRule> PartyPursuit { get; init; } = new();

        [JsonPropertyName("use_skill_party")]
        public Dictionary<string, List<AfterUsePartyRule>> UseSkillParty { get; init; } = new();

        [JsonPropertyName("marker_immunity")]
        public List<MarkerImmunityRule> MarkerImmunity { get; init; } = new();

        [JsonPropertyName("dragon_arts")]
        public Dictionary<string, DragonArts> DragonArts { get; init; } = new();

        [JsonPropertyName("rakshasa")]
        public Dictionary<string, Rakshasa> Rakshasa { get; init; } = new();

        [JsonPropertyName("valkyrie")]
        public Dictionary<string, Valkyrie> Valkyrie { get; init; } = new();

        [JsonPropertyName("oppress")]
        public Oppress? Oppress { get; init; }

        [JsonPropertyName("fie_passive")]
        public Dictionary<string, FiePassiveRule> FiePassive { get; init; } = new();
    }

    private static readonly Document Loaded = Load();
    private static readonly IReadOnlyDictionary<int, Pursuit> Table =
        Loaded.Pursuit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AfterSkill> AfterSkillTable =
        Loaded.AfterSkill.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, int> CounterCritTable =
        Loaded.CounterCrit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ImmunityRule> ImmunityTable =
        Loaded.Immunity.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, List<ImmunityRule>> ExtraImmunityTable =
        Loaded.ExtraImmunity.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, int> OnHurtHealTable =
        Loaded.OnHurtHeal.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, int> DeathGuardTable =
        Loaded.DeathGuardBelow.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, OnHurtPartyBuff> OnHurtPartyBuffTable =
        Loaded.OnHurtPartyBuff.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, HurtSelfRule> HurtSelfTable =
        Loaded.HurtSelf.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, KillRewardRule> KillRewardTable =
        Loaded.KillReward.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, TurnEndCpRule> TurnEndCpTable =
        Loaded.TurnEndCp.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DamageStackRule> DamageStackTable =
        Loaded.DamageStack.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, HpAboveBuffRule> HpAboveBuffTable =
        Loaded.HpAboveBuff.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, WardRewardRule> WardRewardTable =
        Loaded.WardReward.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, CraftFearRule> CraftFearTable =
        Loaded.CraftFear.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DualProcRule> DualProcTable =
        Loaded.DualProc.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, PreSkillSelfRule> PreSkillSelfTable =
        Loaded.PreSkillSelf.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, WindScytheRule> WindScytheTable =
        Loaded.WindScythe.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DeathWardRiderRule> DeathWardRiderTable =
        Loaded.DeathWardRider.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AttackedDebuffRule> AttackedDebuffTable =
        Loaded.AttackedDebuff.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ArtCraftGuardRule> ArtCraftGuardTable =
        Loaded.ArtCraftGuard.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, CraftDelayRefresh> CraftDelayTable =
        Loaded.CraftDelayRefresh.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DeathGuardTrigger> DeathGuardTriggerTable =
        Loaded.DeathGuardTrigger.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DeathGuardStrip> DeathGuardStripTable =
        Loaded.DeathGuardStrip.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, BurningSpirit> BurningSpiritTable =
        Loaded.BurningSpirit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, FineFight> FineFightTable =
        Loaded.FineFight.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Wuxiang> WuxiangTable =
        Loaded.Wuxiang.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Tieqi> TieqiTable =
        Loaded.Tieqi.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, OnAttackHit> OnAttackHitTable =
        Loaded.OnAttackHit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AegisEye> AegisEyeTable =
        Loaded.AegisEye.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, MajuanLegacy> MajuanLegacyTable =
        Loaded.MajuanLegacy.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ThresholdDamage> ThresholdDamageTable =
        Loaded.ThresholdDamage.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Struggle> StruggleTable =
        Loaded.Struggle.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ZeroDrive> ZeroDriveTable =
        Loaded.ZeroDrive.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Ensemble> EnsembleTable =
        Loaded.Ensemble.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, OnHitDebuff> OnHitDebuffTable =
        Loaded.OnHitDebuff.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, WindFang> WindFangTable =
        Loaded.WindFang.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, List<NamedAfterSkillRule>> NamedAfterSkillTable =
        Loaded.NamedAfterSkill.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AzureBlade> AzureBladeTable =
        Loaded.AzureBlade.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, List<NamedAfterPartyRule>> NamedAfterPartyTable =
        Loaded.NamedAfterParty.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ProcBuff> ProcBuffTable =
        Loaded.ProcBuff.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, ThresholdForm> ThresholdFormTable =
        Loaded.ThresholdForm.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, BailianGuard> BailianGuardTable =
        Loaded.BailianGuard.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, List<StatusGrant>> OpeningGrantsTable =
        Loaded.OpeningGrants.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, RoyalOrder> RoyalOrderTable =
        Loaded.RoyalOrder.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, int> AnalysisAfterActionTable =
        (Loaded.StrategyAnalysis?.ApplyAfterAction ?? new Dictionary<string, int>())
        .ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, IceProtectionRule> IceProtectionTable =
        Loaded.IceProtection.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, int> OnHurtHealPercentTable =
        Loaded.OnHurtHealPercent.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AfterUsePartyRule> AfterUsePartyTable =
        Loaded.AfterUseParty.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, AttackCraftPartyRule> AttackCraftPartyTable =
        Loaded.AttackCraftParty.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, PartyPursuitRule> PartyPursuitTable =
        Loaded.PartyPursuit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, List<AfterUsePartyRule>> UseSkillPartyTable =
        Loaded.UseSkillParty.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, DragonArts> DragonArtsTable =
        Loaded.DragonArts.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Rakshasa> RakshasaTable =
        Loaded.Rakshasa.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, Valkyrie> ValkyrieTable =
        Loaded.Valkyrie.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    private static readonly IReadOnlyDictionary<int, FiePassiveRule> FiePassiveTable =
        Loaded.FiePassive.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);

    /// <summary>The 追击 passive this skill id carries, or null when it carries none.</summary>
    public static Pursuit? PursuitOf(int skillId) =>
        Table.TryGetValue(skillId, out var effect) ? effect : null;

    /// <summary>The first 追击 passive among a unit's learned skill rows.</summary>
    public static Pursuit? PursuitAmong(IEnumerable<int> skillIds)
    {
        foreach (var skillId in skillIds)
            if (PursuitOf(skillId) is { } effect)
                return effect;
        return null;
    }

    /// <summary>The after-skill status passive this skill id carries, or null.</summary>
    public static AfterSkill? AfterSkillOf(int skillId) =>
        AfterSkillTable.TryGetValue(skillId, out var effect) ? effect : null;

    /// <summary>The first after-skill status passive among a unit's learned skill rows.</summary>
    public static AfterSkill? AfterSkillAmong(IEnumerable<int> skillIds)
    {
        foreach (var skillId in skillIds)
            if (AfterSkillOf(skillId) is { } effect)
                return effect;
        return null;
    }

    /// <summary>反击时暴击率加成 for one learned passive row, or 0.</summary>
    public static int CounterCritOf(int skillId) =>
        CounterCritTable.TryGetValue(skillId, out var value) ? value : 0;

    public static int CounterCritAmong(IEnumerable<int> skillIds) =>
        skillIds.Sum(CounterCritOf);

    /// <summary>The immunity clause one passive row carries, or null.</summary>
    public static ImmunityRule? ImmunityOf(int skillId) =>
        ImmunityTable.TryGetValue(skillId, out var rule) ? rule : null;

    public static IReadOnlyList<ImmunityRule>? ExtraImmunitiesOf(int skillId) =>
        ExtraImmunityTable.TryGetValue(skillId, out var rules) ? rules : null;

    public static ImmunityRule? ImmunityAmong(IEnumerable<int> skillIds)
    {
        foreach (var skillId in skillIds)
            if (ImmunityOf(skillId) is { } rule)
                return rule;
        return null;
    }

    /// <summary>受到伤害时回复的固定 HP (再生 I and family), or 0.</summary>
    public static int OnHurtHealOf(int skillId) =>
        OnHurtHealTable.TryGetValue(skillId, out var value) ? value : 0;

    public static int OnHurtHealAmong(IEnumerable<int> skillIds) =>
        skillIds.Sum(OnHurtHealOf);

    /// <summary>HP が N% 以上の時、戦闘不能寸前に HP1 で止まる (鋼の聖女), or 0.</summary>
    public static int DeathGuardBelowOf(int skillId) =>
        DeathGuardTable.TryGetValue(skillId, out var value) ? value : 0;

    public static int DeathGuardBelowAmong(IEnumerable<int> skillIds) =>
        skillIds.Select(DeathGuardBelowOf).DefaultIfEmpty(0).Max();

    public static OnHurtPartyBuff? OnHurtPartyBuffOf(int skillId) =>
        OnHurtPartyBuffTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static HurtSelfRule? HurtSelfOf(int skillId) =>
        HurtSelfTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static KillRewardRule? KillRewardOf(int skillId) =>
        KillRewardTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static TurnEndCpRule? TurnEndCpOf(int skillId) =>
        TurnEndCpTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static DamageStackRule? DamageStackOf(int skillId) =>
        DamageStackTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static HpAboveBuffRule? HpAboveBuffOf(int skillId) =>
        HpAboveBuffTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static WardRewardRule? WardRewardOf(int skillId) =>
        WardRewardTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static CraftFearRule? CraftFearOf(int skillId) =>
        CraftFearTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static DualProcRule? DualProcOf(int skillId) =>
        DualProcTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static PreSkillSelfRule? PreSkillSelfOf(int skillId) =>
        PreSkillSelfTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static WindScytheRule? WindScytheOf(int skillId) =>
        WindScytheTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static DeathWardRiderRule? DeathWardRiderOf(int skillId) =>
        DeathWardRiderTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static AttackedDebuffRule? AttackedDebuffOf(int skillId) =>
        AttackedDebuffTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static ArtCraftGuardRule? ArtCraftGuardOf(int skillId) =>
        ArtCraftGuardTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static CraftDelayRefresh? CraftDelayRefreshOf(int skillId) =>
        CraftDelayTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Feather? FeatherRule => Loaded.Feather;

    public static int FeatherOnHitOf(int skillId) =>
        Loaded.Feather?.OnHit.TryGetValue(skillId.ToString(), out var chance) == true ? chance : 0;

    public static int FeatherOnHitAmong(IEnumerable<int> skillIds) =>
        skillIds.Select(FeatherOnHitOf).DefaultIfEmpty(0).Max();

    public static IReadOnlyList<DeathGuardTrigger> DeathGuardTriggerRules =>
        DeathGuardTriggerTable.Values.ToList();

    public static DeathGuardTrigger? DeathGuardTriggerForMarker(int marker) =>
        DeathGuardTriggerTable.Values.FirstOrDefault(rule => rule.Marker == marker);

    public static DeathGuardTrigger? DeathGuardTriggerForSkill(int skillId) =>
        DeathGuardTriggerTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static DeathGuardStrip? DeathGuardStripOf(int skillId) =>
        DeathGuardStripTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static CpCostStrip? CpCostStripRule => Loaded.CpCostStrip;

    public static BurningSpirit? BurningSpiritOf(int skillId) =>
        BurningSpiritTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static BurningSpirit? BurningSpiritAmong(IEnumerable<int> skillIds)
    {
        foreach (var skillId in skillIds)
            if (BurningSpiritOf(skillId) is { } effect)
                return effect;
        return null;
    }

    public static FineFight? FineFightOf(int skillId) =>
        FineFightTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static AreaDomination? AreaDominationRule => Loaded.AreaDomination;

    public static Wuxiang? WuxiangOf(int skillId) =>
        WuxiangTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Tieqi? TieqiOf(int skillId) =>
        TieqiTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static OnAttackHit? OnAttackHitOf(int skillId) =>
        OnAttackHitTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static AegisEye? AegisEyeOf(int skillId) =>
        AegisEyeTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static MajuanLegacy? MajuanLegacyOf(int skillId) =>
        MajuanLegacyTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static ThresholdDamage? ThresholdDamageOf(int skillId) =>
        ThresholdDamageTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Struggle? StruggleOf(int skillId) =>
        StruggleTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static ZeroDrive? ZeroDriveOf(int skillId) =>
        ZeroDriveTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Ensemble? EnsembleOf(int skillId) =>
        EnsembleTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static OnHitDebuff? OnHitDebuffOf(int skillId) =>
        OnHitDebuffTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IReadOnlyList<OnDamagedDispel> OnDamagedDispelRules => Loaded.OnDamagedDispel;

    public static WindFang? WindFangOf(int skillId) =>
        WindFangTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IReadOnlyList<NamedAfterSkillRule>? NamedAfterSkillOf(int skillId) =>
        NamedAfterSkillTable.TryGetValue(skillId, out var rules) ? rules : null;

    public static AzureBlade? AzureBladeOf(int skillId) =>
        AzureBladeTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IReadOnlyList<NamedAfterPartyRule>? NamedAfterPartyOf(int skillId) =>
        NamedAfterPartyTable.TryGetValue(skillId, out var rules) ? rules : null;

    public static ProcBuff? ProcBuffOf(int skillId) =>
        ProcBuffTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static ThresholdForm? ThresholdFormOf(int skillId) =>
        ThresholdFormTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static BailianGuard? BailianGuardOf(int skillId) =>
        BailianGuardTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IReadOnlyList<StatusGrant>? OpeningGrantsOf(int skillId) =>
        OpeningGrantsTable.TryGetValue(skillId, out var grants) ? grants : null;

    public static StrategyAnalysis? StrategyAnalysisRule => Loaded.StrategyAnalysis;

    public static int StrategyAnalysisAfterActionOf(int skillId) =>
        AnalysisAfterActionTable.TryGetValue(skillId, out var turns) ? turns : 0;

    public static RoyalOrder? RoyalOrderOf(int skillId) =>
        RoyalOrderTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IceProtectionRule? IceProtectionOf(int skillId) =>
        IceProtectionTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static int OnHurtHealPercentOf(int skillId) =>
        OnHurtHealPercentTable.TryGetValue(skillId, out var percent) ? percent : 0;

    public static AfterUsePartyRule? AfterUsePartyOf(int skillId) =>
        AfterUsePartyTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static AttackCraftPartyRule? AttackCraftPartyOf(int skillId) =>
        AttackCraftPartyTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static PartyPursuitRule? PartyPursuitOf(int skillId) =>
        PartyPursuitTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static IReadOnlyList<AfterUsePartyRule>? UseSkillPartyOf(int skillId) =>
        UseSkillPartyTable.TryGetValue(skillId, out var rules) ? rules : null;

    public static IReadOnlyList<MarkerImmunityRule> MarkerImmunityRules => Loaded.MarkerImmunity;

    public static DragonArts? DragonArtsOf(int skillId) =>
        DragonArtsTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static int DragonArtsEnemyCpLoss =>
        Loaded.DragonArts.Values.Select(rule => rule.EnemyCpLoss).DefaultIfEmpty(0).Max();

    public static Rakshasa? RakshasaOf(int skillId) =>
        RakshasaTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Valkyrie? ValkyrieOf(int skillId) =>
        ValkyrieTable.TryGetValue(skillId, out var effect) ? effect : null;

    public static Oppress? OppressRule => Loaded.Oppress;

    public static FiePassiveRule? FiePassiveOf(int skillId) =>
        FiePassiveTable.TryGetValue(skillId, out var effect) ? effect : null;

    private static Document Load()
    {
        using var stream = typeof(BattlePassiveEffects).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-passive-effects.json");
        if (stream is null) return new Document();
        return JsonSerializer.Deserialize<Document>(stream) ?? new Document();
    }
}
