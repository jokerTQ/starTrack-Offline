using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The enemy AI's skill pool, read from the same table shape the reference server ships as
/// mob_skills.json: one row per role naming its common attack, S-craft and the crafts/arts the AI
/// may choose. The reference picks a random affordable craft with ENEMY_CRAFT_CHANCE (0.5), then an
/// art with ENEMY_ART_CHANCE (0.35), and otherwise swings its common attack; the target is a random
/// living opponent, skipping stealth unless every opponent is hidden (battle.py:3660-3694,
/// on_action_request:5784-2114). This build has no AI table on the client side, so the server owns
/// the pool; work/export_mob_skills.py filters the reference table to the role ids this export
/// carries and to skills the client can actually preload.
/// </summary>
public static class BattleAiTables
{
    private sealed class Row
    {
        public int atk { get; init; }
        public int scraft { get; init; }
        public List<int> crafts { get; init; } = [];
        public List<int> arts { get; init; } = [];
        public string? style { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<string, Row> roles { get; init; } = [];
    }

    private static readonly Document Table = Load();

    private static readonly Dictionary<int, Row> Rows = Table.roles
        .ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);

    /// <summary>The reference's ENEMY_CRAFT_CHANCE.</summary>
    public static double CraftChance => BattleRules.Ai.CraftChance;

    /// <summary>The reference's ENEMY_ART_CHANCE.</summary>
    public static double ArtChance => BattleRules.Ai.ArtChance;

    /// <summary>
    /// The server's own S-craft roll. The reference table has no such number and never fills
    /// <c>scraft</c>; the export derives the id from the role's design skill list and this knob
    /// stays data-tunable, so 0 restores the pre-S-craft AI.
    /// </summary>
    public static double ScraftChance => BattleRules.Ai.ScraftChance;

    /// <summary>One role's AI pool, or null when the table names no skills for it.</summary>
    public static (int Atk, int Scraft, IReadOnlyList<int> Crafts, IReadOnlyList<int> Arts)? Of(
        int roleId) =>
        Rows.TryGetValue(roleId, out var row)
            ? (row.atk, row.scraft, row.crafts, row.arts)
            : null;

    /// <summary>
    /// The role's AI style, or null for the reference's craft-or-art-or-swing roll. The スードルード
    /// statues export as "caster": zero STR/ATS with capped DEF/ADF, so their whole turn is the
    /// support/magic cast their design columns name (the client shows them as magic-only enemies).
    /// </summary>
    public static string? StyleOf(int roleId) =>
        Rows.TryGetValue(roleId, out var row) ? row.style : null;

    /// <summary>
    /// A pool derived from a unit's own skill list. The reference table covers ordinary mobs, but a
    /// challenge schedule or an operator board may name a kit the table does not: its skills are
    /// what the board fields, so the AI has to see the same rows. The sub-type split mirrors the
    /// reference table's columns and the exporter's filter (1 = S-craft, 2 = craft, 3/4 = magic).
    /// </summary>
    public static (int Atk, int Scraft, IReadOnlyList<int> Crafts, IReadOnlyList<int> Arts)?
        FromSkills(IReadOnlyList<int> skills, int atk)
    {
        if (skills.Count == 0) return null;
        var crafts = new List<int>();
        var arts = new List<int>();
        var scraft = 0;
        foreach (var id in skills)
        {
            if (id == 0 || BattleTiming.SkillOf(id) is not { } skill) continue;
            switch (skill.SubType)
            {
                case BattleTiming.SubTypeScraft when scraft == 0:
                    scraft = id;
                    break;
                case 2 when !crafts.Contains(id):
                    crafts.Add(id);
                    break;
                case BattleTiming.SubTypeArt or BattleTiming.SubTypeBattleAt
                    when !arts.Contains(id):
                    arts.Add(id);
                    break;
            }
        }
        return crafts.Count == 0 && arts.Count == 0 && scraft == 0
            ? null
            : (atk, scraft, crafts, arts);
    }

    private static Document Load()
    {
        var assembly = typeof(BattleAiTables).Assembly;
        using var stream = assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.mob-skills.json")
            ?? throw new InvalidOperationException("the AI skill table is missing");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("the AI skill table is malformed");
    }
}
