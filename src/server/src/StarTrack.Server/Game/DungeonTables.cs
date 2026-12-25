using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 副本: the event-dungeon catalogue, the sections behind each event, and the first-floor payload the
/// enter reply carries.
///
/// The package has two tables that never point at each other directly. <c>event_dungeon</c> names an
/// instance id and a <c>pass_limit</c> list; <c>dgn_section_info</c> names the sections but has no
/// instance column. Their counts do line up: the 16 events' pass-limit lengths sum to exactly the 26
/// section rows, and both sets are ordered by id, so the export walks both in order and writes the
/// mapping. <c>DungeonSectionMappingIsContiguousAndComplete</c> pins that derivation.
///
/// The floor layout is client-side: <c>ResHolder</c> loads `dungeon/floor/&lt;FloorName&gt;`, so the
/// server only names the TextAsset. The package does not state which layout belongs to which
/// section. Until that list is recovered, <see cref="TestFloor"/> is one verified layout
/// (<c>30001_00001</c>) whose <c>InteractiveKind.Player</c> node supplies the born uid; the enter
/// reply uses it for every section. This is a test floor, not a claim about the original mapping.
/// </summary>
public static class DungeonTables
{
    public sealed class GameEvent
    {
        public int id { get; init; }
        public int instance { get; init; }
        public string name { get; init; } = "";
        public int[] pass_limit { get; init; } = [];
        public int banner2 { get; init; }
        public int banner_sort { get; init; }
    }

    public sealed class Instance
    {
        public int id { get; init; }
        public string name { get; init; } = "";
    }

    public sealed class Section
    {
        public int id { get; init; }
        public string name { get; init; } = "";
        public string desc { get; init; } = "";
        public int type { get; init; }
        public int dgn_type { get; init; }
        public int difficulty { get; init; }
        public string suggest_power { get; init; } = "";
        public int ap { get; init; }
        public int result { get; init; }
        public int default_cp { get; init; }
        public int exp { get; init; }
        public int exploration { get; init; }
        public int[] wipe_out_tickets { get; init; } = [];
    }

    /// <summary>The one layout the enter reply names until the original section→floor list is found.</summary>
    public sealed class Floor
    {
        public string name { get; init; } = "";
        public string born_uid { get; init; } = "";
        public int battle_group { get; init; }
        public int section { get; init; }
        public string source { get; init; } = "";
    }

    private sealed class Document
    {
        public List<GameEvent> events { get; init; } = [];
        public List<Instance> instances { get; init; } = [];
        public List<Section> sections { get; init; } = [];
        public Dictionary<int, List<int>> event_sections { get; init; } = [];
        public List<JsonElement> timers { get; init; } = [];
        public List<JsonElement> results { get; init; } = [];
        public List<JsonElement> break_boxes { get; init; } = [];
        public List<JsonElement> mob_ai { get; init; } = [];
        public Floor floor { get; init; } = new();
    }

    private static readonly Document Files = Load();

    public static IReadOnlyList<GameEvent> Events { get; } =
        Files.events.OrderBy(row => row.id).ToList();

    public static IReadOnlyList<Section> Sections { get; } =
        Files.sections.OrderBy(row => row.id).ToList();

    public static IReadOnlyList<Instance> Instances { get; } =
        Files.instances.OrderBy(row => row.id).ToList();

    public static Floor TestFloor => Files.floor;

    public static IReadOnlyList<JsonElement> Timers => Files.timers;
    public static IReadOnlyList<JsonElement> Results => Files.results;
    public static IReadOnlyList<JsonElement> BreakBoxes => Files.break_boxes;
    public static IReadOnlyList<JsonElement> MobAi => Files.mob_ai;

    private static readonly Dictionary<int, GameEvent> EventById =
        Events.ToDictionary(row => row.id);

    private static readonly Dictionary<int, Section> SectionById =
        Sections.ToDictionary(row => row.id);

    private static readonly Dictionary<int, GameEvent> EventByInstance =
        Events.ToDictionary(row => row.instance);

    public static GameEvent? EventFor(int id) => EventById.GetValueOrDefault(id);

    public static GameEvent? EventForInstance(int instance) => EventByInstance.GetValueOrDefault(instance);

    public static Section? SectionFor(int id) => SectionById.GetValueOrDefault(id);

    /// <summary>The sections the event's select panel lists, in display order.</summary>
    public static IReadOnlyList<Section> SectionsOf(int eventId) =>
        Files.event_sections.TryGetValue(eventId, out var ids)
            ? ids.Select(id => SectionById[id]).ToList()
            : [];

    /// <summary>The event that owns a section, or null when the section is not in the mapping.</summary>
    public static GameEvent? EventOfSection(int sectionId) =>
        Events.FirstOrDefault(eventRow =>
            Files.event_sections.TryGetValue(eventRow.id, out var ids) && ids.Contains(sectionId));

    private static Document Load()
    {
        using var stream = typeof(DungeonTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.dungeon.json")
            ?? throw new InvalidOperationException("dungeon.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("dungeon.json is empty");
    }
}
