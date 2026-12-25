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
        [property: JsonPropertyName("source")] string Source);

    private sealed class Document
    {
        [JsonPropertyName("pursuit")]
        public Dictionary<string, Pursuit> Pursuit { get; init; } = new();
    }

    private static readonly IReadOnlyDictionary<int, Pursuit> Table = Load();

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

    private static IReadOnlyDictionary<int, Pursuit> Load()
    {
        using var stream = typeof(BattlePassiveEffects).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-passive-effects.json");
        if (stream is null) return new Dictionary<int, Pursuit>();
        var document = JsonSerializer.Deserialize<Document>(stream) ?? new Document();
        return document.Pursuit.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);
    }
}
