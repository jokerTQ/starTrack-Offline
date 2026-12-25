using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// Optional per-board rules for the training stages whose quest description names a special
/// battlefield rule (CP drain, same-element damage, enemy revival, enemy evasion).
///
/// The shipped tables name the rule only in the quest's Chinese description; no column carries the
/// numbers or the exact trigger. Every value is therefore authored data on the board (and defaults
/// to no rule when absent) rather than a constant hidden in the script. The chapter-6 boards carry
/// the inferred values and a per-rule <see cref="Source"/> label, so a later calibration can replace
/// one number in <c>work/battle-rosters.json</c> without touching the engine.
/// </summary>
public sealed record StageRules
{
    [JsonPropertyName("cp_drain")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CpDrainRule? CpDrain { get; init; }

    [JsonPropertyName("same_element")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SameElementRule? SameElement { get; init; }

    [JsonPropertyName("enemy_revive")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EnemyReviveRule? EnemyRevive { get; init; }

    [JsonPropertyName("enemy_evade")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EnemyEvadeRule? EnemyEvade { get; init; }

    [JsonIgnore]
    public bool IsEmpty =>
        CpDrain is null && SameElement is null && EnemyRevive is null && EnemyEvade is null;

    /// <summary>
    /// Normalise/validate one board's rules. Null (or an object with no rule) means "no stage
    /// rule", so every existing board keeps its behaviour. Throws a readable reason for a value
    /// the engine cannot honour.
    /// </summary>
    public static StageRules? Validate(string key, StageRules? rules)
    {
        if (rules is null || rules.IsEmpty) return null;

        if (rules.CpDrain is { } drain)
        {
            if (drain.ActionLoss is < 0 or > 200)
                throw new InvalidOperationException(
                    $"{key}: rules.cp_drain.action_loss {drain.ActionLoss} must be 0..200");
            if (drain.HitLoss is < 0 or > 200)
                throw new InvalidOperationException(
                    $"{key}: rules.cp_drain.hit_loss {drain.HitLoss} must be 0..200");
            if (drain.CounterLoss is < 0 or > 200)
                throw new InvalidOperationException(
                    $"{key}: rules.cp_drain.counter_loss {drain.CounterLoss} must be 0..200");
        }

        if (rules.SameElement is { } same)
        {
            if (same.Element is < 0 or > 7)
                throw new InvalidOperationException(
                    $"{key}: rules.same_element.element {same.Element} must be 0..7");
            if (same.NonMatchPercent is < 0 or > 100)
                throw new InvalidOperationException(
                    $"{key}: rules.same_element.non_match_percent {same.NonMatchPercent} must be 0..100");
        }

        if (rules.EnemyRevive is { } revive)
        {
            if (revive.Status <= 0 || BattleTiming.StatusOf(revive.Status) is not { } status)
                throw new InvalidOperationException(
                    $"{key}: rules.enemy_revive.status {revive.Status} is not in the exported status table");
            if (BattleStatusEffects.DeathWardOf(status.Id) is null)
                throw new InvalidOperationException(
                    $"{key}: rules.enemy_revive.status {revive.Status} is not a 战斗不能回避 (death ward) row");
        }

        if (rules.EnemyEvade is { } evade)
        {
            if (evade.EvadePercent is < 0 or > 100)
                throw new InvalidOperationException(
                    $"{key}: rules.enemy_evade.evade_percent {evade.EvadePercent} must be 0..100");
            if (evade.DamageUpPercent is < 0 or > 500)
                throw new InvalidOperationException(
                    $"{key}: rules.enemy_evade.damage_up_percent {evade.DamageUpPercent} must be 0..500");
        }

        return rules;
    }

    /// <summary>
    /// Whether an attack's element matches the rule's target element. An explicit rule element wins
    /// (the stage attribute is authoritative even when the enemy model's row differs); with 0 the
    /// victim's own design row supplies it. A target with no element accepts any attack.
    /// </summary>
    public static bool SameElementMatches(SameElementRule rule, int attackElement, int targetRoleElement)
    {
        var wanted = rule.Element > 0 ? rule.Element : targetRoleElement;
        return wanted <= 0 || attackElement == wanted;
    }

    /// <summary>
    /// Scales one player-side hit by a <see cref="SameElementRule"/>. A non-matching attack keeps
    /// <see cref="SameElementRule.NonMatchPercent"/> of its damage (0 or a positive floor of 1).
    /// The engine and <see cref="BoardBalance"/> share this call so the prediction cannot disagree
    /// with the fight.
    /// </summary>
    public static int ScaleSameElement(int dealt, SameElementRule? rule, int attackElement,
        int targetRoleElement)
    {
        if (rule is null || dealt <= 0 || SameElementMatches(rule, attackElement, targetRoleElement))
            return dealt;
        if (rule.NonMatchPercent <= 0) return 0;
        return Math.Max(1, (int)MathF.Floor(dealt * rule.NonMatchPercent / 100f));
    }

    /// <summary>The element an attack is treated as carrying, shared by engine and prediction.</summary>
    public static int AttackElement(BattleTiming.Skill skill, int attackerRoleId) =>
        skill.Element > 0 ? skill.Element : BattleTiming.RoleElement(attackerRoleId);
}

/// <summary>CP the player-side unit loses after acting, being hit, or being answered by a counter.</summary>
public sealed record CpDrainRule
{
    [JsonPropertyName("action_loss")]
    public int ActionLoss { get; init; }

    [JsonPropertyName("hit_loss")]
    public int HitLoss { get; init; }

    [JsonPropertyName("counter_loss")]
    public int CounterLoss { get; init; }

    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
}

/// <summary>
/// A player attack against an enemy must carry the stage's element. <see cref="Element"/> 0 falls
/// back to the victim's role element; <see cref="NonMatchPercent"/> 0 means the hit deals no damage.
/// </summary>
public sealed record SameElementRule
{
    [JsonPropertyName("element")]
    public int Element { get; init; }

    [JsonPropertyName("non_match_percent")]
    public int NonMatchPercent { get; init; }

    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
}

/// <summary>A death-ward status applied to every enemy when the battle starts (one charge each).</summary>
public sealed record EnemyReviveRule
{
    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
}

/// <summary>
/// Enemies may evade a normal physical player attack after it passes the ordinary accuracy roll.
/// A missed/evaded player attack applies the damage-up status (case 1068) at
/// <see cref="DamageUpPercent"/>, refreshing the same status id rather than stacking it.
/// </summary>
public sealed record EnemyEvadeRule
{
    [JsonPropertyName("evade_percent")]
    public int EvadePercent { get; init; }

    [JsonPropertyName("damage_up_percent")]
    public int DamageUpPercent { get; init; }

    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
}
