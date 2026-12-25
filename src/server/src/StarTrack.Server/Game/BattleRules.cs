using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The battle numbers no shipped table carries.
///
/// Three families live here, each with its source written down in the data file: client code
/// constants the server has to mirror (S BREAK gate, standby tarry), reference-server/site values
/// (AI chances, AT-bonus pool, damage variance, DoT shares), and revival-side policies (CP per
/// action/hit, S-craft chance, heal coefficient, winnability budget). Keeping
/// them in one embedded document means a calibration edits data, not C#, and the C# constants that
/// used to be scattered are now reads from this one place.
/// </summary>
public static class BattleRules
{
    public sealed record CpRules(
        [property: JsonPropertyName("per_action")] int PerAction,
        [property: JsonPropertyName("per_hit")] int PerHit,
        [property: JsonPropertyName("sbreak_gate")] int SbreakGate);

    public sealed record TimingRules(
        [property: JsonPropertyName("standby_tarry")] float StandbyTarry);

    public sealed record AiRules(
        [property: JsonPropertyName("craft_chance")] double CraftChance,
        [property: JsonPropertyName("art_chance")] double ArtChance,
        [property: JsonPropertyName("scraft_chance")] double ScraftChance,
        // The HP percentage (of max) below which a recovery skill is worth an enemy's turn. The
        // reference's on_action_request has no such gate -- it rolls a craft and casts it -- which
        // is why a full-HP 寒冰至尊 kept burning its 50% craft roll on 超回复 (4065, GainHp 10%
        // max). A row that heals nothing is now skipped instead of spent.
        [property: JsonPropertyName("heal_threshold")] int HealThreshold = 70);

    public sealed record AtBonusRules(
        [property: JsonPropertyName("window")] int Window,
        [property: JsonPropertyName("pool")] List<int[]> Pool);

    public sealed record DamageRules(
        [property: JsonPropertyName("variance_divisor")] float VarianceDivisor,
        [property: JsonPropertyName("attack_scale")] float AttackScale,
        [property: JsonPropertyName("def_scale")] float DefScale,
        [property: JsonPropertyName("crit_attack_scale")] float CritAttackScale,
        [property: JsonPropertyName("crit_def_scale")] float CritDefScale,
        [property: JsonPropertyName("overcoming_percent")] int OvercomingPercent,
        [property: JsonPropertyName("weak_percent")] int WeakPercent);

    public sealed record HealingRules(
        [property: JsonPropertyName("ats_percent")] float AtsPercent);

    public sealed record DotRules(
        [property: JsonPropertyName("toxic")] int Toxic,
        [property: JsonPropertyName("burn")] int Burn,
        [property: JsonPropertyName("freeze")] int Freeze);

    public sealed record BalanceRules(
        [property: JsonPropertyName("round_budget")] int RoundBudget);

    private sealed class Document
    {
        [JsonPropertyName("cp")] public CpRules Cp { get; init; } = new(10, 10, 99);
        [JsonPropertyName("timing")] public TimingRules Timing { get; init; } = new(20f);
        [JsonPropertyName("ai")] public AiRules Ai { get; init; } = new(0.5, 0.35, 0.25);
        [JsonPropertyName("at_bonus")] public AtBonusRules AtBonus { get; init; } = new(5, []);
        [JsonPropertyName("damage")] public DamageRules Damage { get; init; } =
            new(15f, 2.5f, 1.25f, 1.5f, 0.5f, 134, 66);
        [JsonPropertyName("healing")] public HealingRules Healing { get; init; } = new(100f);
        [JsonPropertyName("dot")] public DotRules Dot { get; init; } = new(7, 10, 13);
        [JsonPropertyName("balance")] public BalanceRules Balance { get; init; } = new(200);
    }

    private static readonly Document Table = Load();

    public static CpRules Cp => Table.Cp;
    public static TimingRules Timing => Table.Timing;
    public static AiRules Ai => Table.Ai;
    public static AtBonusRules AtBonus => Table.AtBonus;
    public static DamageRules Damage => Table.Damage;
    public static HealingRules Healing => Table.Healing;
    public static DotRules Dot => Table.Dot;
    public static BalanceRules Balance => Table.Balance;

    private static Document Load()
    {
        using var stream = typeof(BattleRules).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-rules.json")
            ?? throw new InvalidOperationException("battle-rules.json is missing");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("battle-rules.json is malformed");
    }
}
