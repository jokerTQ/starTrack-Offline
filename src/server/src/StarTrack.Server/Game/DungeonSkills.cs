using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The 8 dungeon-only arts the client's <c>DungeonSkillMenu</c> lists (<c>skill</c> rows whose
/// <c>cost_dungeon</c> column is non-zero; exactly eight rows qualify in the 1.2.8 package).
/// Exported into <c>dungeon-skills.json</c>: id, name, dungeon EP cost, the row's power (the same
/// percent-of-ATS number a battle art's heal uses, see OpeningBattleScript.HealOf), the kind
/// (heal / revive) and the target shape (1 single, 2 small circle, 3 big circle).
///
/// The server never rolls these in battle: they are cast from the dungeon's 魔法 menu (cmd 16), and
/// the answer is the client's 272 ROLE_UPDATE with the party's new HP/EP.
/// </summary>
public static class DungeonSkills
{
    public sealed class Skill
    {
        public int id { get; init; }
        public string name { get; init; } = "";
        public int cost { get; init; }
        public int power { get; init; }
        public string kind { get; init; } = "heal";
        public int area { get; init; } = 1;

        [JsonIgnore] public bool Revive => kind == "revive";

        /// <summary>大圆/完全复活 rows (322) carry power 0: the heal fills the target's HP bar.</summary>
        [JsonIgnore] public bool FullHeal => power <= 0;
    }

    private sealed class Document
    {
        public List<Skill> skills { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<int, Skill> ById = Files.skills.ToDictionary(skill => skill.id);

    public static IReadOnlyList<Skill> All => Files.skills;

    public static Skill? Of(int id) => ById.GetValueOrDefault(id);

    private static Document Load()
    {
        using var stream = typeof(DungeonSkills).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.dungeon-skills.json")
            ?? throw new InvalidOperationException("dungeon-skills.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("dungeon-skills.json is empty");
    }
}