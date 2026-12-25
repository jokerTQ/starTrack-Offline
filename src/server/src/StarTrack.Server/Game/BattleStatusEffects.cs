using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The status effects whose numbers live only in the granting passive's text.
///
/// The client's status table has no amount column: a periodic recovery is a `StatusCase.Basic`
/// row whose `fx` names the resource (151 HP, 152 EP, 153 CP) and whose case_params[0] is the
/// duration. 战斗不能回避 is a `StatusCase.ImmuneDeath` row (1058) whose event counter is the
/// number of charges; the recovery share and the one-time 完全防御 are not in the row at all.
/// Both families read their numbers out of the short description of the passive skill that grants
/// the status -- "每回合CP+4", "即将阵亡时紧急回复HP1/30%" -- which is the only place the shipped
/// build states them. work/export_battle_status_effects.py joins the two and writes the rows
/// below; a status whose granting description names the effect without a number carries its
/// source string here so a later calibration replaces a value instead of re-guessing it.
///
/// The settlement point has its own evidence: 米蕾优's 白银的守护 (text 793291) says
/// 「每回合行动结束时CP+20」, so the tick belongs to the closing of the owner's own action, next
/// to the damage-over-time tick, not to the turn's opening.
/// </summary>
public static class BattleStatusEffects
{
    /// <summary>One recurring effect: the attribute it moves, by how much, and where the number is from.</summary>
    public sealed record Periodic(
        [property: JsonPropertyName("attribute")] string Attribute,
        [property: JsonPropertyName("amount")] int Amount,
        [property: JsonPropertyName("percent")] bool Percent,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("param")] int? Param = null);

    /// <summary>
    /// One 战斗不能回避 charge: the share restored when a lethal blow lands (a flat point or a
    /// percent of max HP), the CP it pays, and the one-time guard row it grants (0 for none).
    /// </summary>
    public sealed record DeathWard(
        [property: JsonPropertyName("hp")] int Hp,
        [property: JsonPropertyName("hp_percent")] int HpPercent,
        [property: JsonPropertyName("cp")] int Cp,
        [property: JsonPropertyName("guard")] int Guard,
        [property: JsonPropertyName("source")] string Source);

    private sealed class Document
    {
        [JsonPropertyName("periodic")]
        public Dictionary<string, Periodic> Periodic { get; init; } = new();

        [JsonPropertyName("death_ward")]
        public Dictionary<string, DeathWard> DeathWard { get; init; } = new();
    }

    private static readonly Document Table = Load();

    /// <summary>The recurring effect this status id carries, or null when it is not one.</summary>
    public static Periodic? Of(int statusId) =>
        Table.Periodic.TryGetValue(statusId.ToString(), out var effect) ? effect : null;

    /// <summary>The death-ward effect this status id carries, or null when it is not one.</summary>
    public static DeathWard? DeathWardOf(int statusId) =>
        Table.DeathWard.TryGetValue(statusId.ToString(), out var effect) ? effect : null;

    private static Document Load()
    {
        using var stream = typeof(BattleStatusEffects).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-status-effects.json");
        if (stream is null) return new Document();
        return JsonSerializer.Deserialize<Document>(stream) ?? new Document();
    }
}
