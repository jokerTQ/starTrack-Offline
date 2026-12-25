using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 地城探索的楼层布局与怪物阵容 (<c>dungeon-floors.json</c>, produced by
/// <c>work/export_dungeon_floors.py</c>).
///
/// The client package ships 144 floor TextAssets (`dungeon/floor/&lt;FloorName&gt;`) but no table tying
/// them to a <c>dgn_section_info</c> row; the original server named the layout in its enter reply and
/// that table is not in the APK. The export therefore builds a **self-made** mapping: each of the
/// 26 sections gets a complete shipped layout set (五层攀爬组 + 单间 BOSS 房), and the script's
/// docstring records which set belongs to which section. The 10000-prefixed skeleton layouts are not
/// used because their mob rows carry sid 0, which the client's enemy builder refuses.
///
/// Each layout is read with the same row grammar as the client's <c>NodeDataParser</c>:
/// <c>$C&lt;row&gt;_&lt;col&gt;=&lt;walk&gt;,&lt;uid&gt;:&lt;sid&gt;:&lt;model&gt;:&lt;kind&gt;:&lt;dir&gt;:&lt;params&gt;</c>.
/// Node kinds kept: 1 mob, 2 salvage, 3 gate, 4 entrance, 6 break box, 7 dynamic anchor. The player
/// spawn (kind 5) is stored as <see cref="Floor.Born"/>.
///
/// Kind-7 anchors are placeholders the original server filled through SectionFloorInfo "6". The
/// embedded export leaves them empty (the original server's anchor payloads are not in the package);
/// an operator may turn any anchor of a floor into kind 1 (mob, sid = mob group) or kind 2
/// (salvage, sid = salvage group) in the floor overlay, and <see cref="GameSession"/> then ships it
/// as a dynamic object so the client builds a real doll at that coordinate
/// (<see cref="IsEmbeddedAnchor"/>). Anchors left at kind 7 stay inert.
///
/// Enemy rosters: <c>mob_group</c> rows carry only the doll's skin and AI columns, no battle
/// members, and no rank/level column either (see <see cref="BattleRosters"/>). The export picks a
/// deterministic roster per mob group from a small pool of real monster role ids present in
/// <c>battle-timing.json</c>; boss groups (the groups standing on a section's last floor) get one
/// boss-pool role. The fight's level is not the role's own level_manual column (that would field
/// level-152 monsters on a difficulty-1 floor) — <see cref="DungeonConfig.LevelOf"/> sets it from
/// the section's difficulty and floor number (or an operator's explicit per-floor list).
///
/// Everything above is the embedded default. <see cref="DungeonConfig"/> keeps an operator overlay
/// (<c>Dungeon:Config</c>, re-read by file timestamp) that may replace a section's floor list, a
/// floor's node list, a mob group's roster and a difficulty's break-box pool; the readers below
/// merge that overlay over the embedded export, so a save at <c>/tool/dungeon</c> lands live.
/// </summary>
public static class DungeonFloors
{
    public sealed class FloorNode
    {
        public string Uid { get; init; } = "";
        public int Sid { get; init; }
        public int Kind { get; init; }
        public int X { get; init; }
        public int Y { get; init; }
        public int Dir { get; init; }
        public string Param { get; init; } = "";
    }

    public sealed class Floor
    {
        public string Name { get; init; } = "";
        public string Born { get; init; } = "";
        public IReadOnlyList<FloorNode> Nodes { get; init; } = [];

        public IEnumerable<FloorNode> OfKind(int kind) => Nodes.Where(node => node.Kind == kind);

        public FloorNode? NodeOf(int kind, int uid) =>
            Nodes.FirstOrDefault(node => node.Kind == kind && node.Uid == uid.ToString());
    }

    private sealed class RawFloor
    {
        public string born { get; init; } = "";
        public List<JsonElement> nodes { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<string, string[]> sections { get; init; } = [];
        public Dictionary<string, RawFloor> floors { get; init; } = [];
        public Dictionary<string, int[]> rosters { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<string, Floor> EmbeddedFloorByName =
        Files.floors.ToDictionary(pair => pair.Key, pair => Build(pair.Key, pair.Value));

    private static readonly Dictionary<int, IReadOnlyList<Floor>> EmbeddedFloorsBySection =
        Files.sections.ToDictionary(
            pair => int.Parse(pair.Key),
            pair => (IReadOnlyList<Floor>)pair.Value.Select(name => EmbeddedFloorByName[name]).ToList());

    private static readonly Dictionary<int, IReadOnlyList<int>> EmbeddedRosterByGroup =
        Files.rosters.ToDictionary(pair => int.Parse(pair.Key), pair => (IReadOnlyList<int>)pair.Value);

    /// <summary>Kind of a dynamic anchor in the floor grammar (never interacted with directly).</summary>
    public const int DynamicAnchorKind = 7;

    private static readonly Dictionary<string, HashSet<string>> EmbeddedAnchorsByName =
        EmbeddedFloorByName.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Nodes.Where(node => node.Kind == DynamicAnchorKind)
                .Select(node => node.Uid).ToHashSet(StringComparer.Ordinal),
            StringComparer.Ordinal);

    private static readonly HashSet<int> EmbeddedSalvageGroups =
        EmbeddedFloorByName.Values.SelectMany(floor => floor.Nodes)
            .Where(node => node.Kind == 2).Select(node => node.Sid).ToHashSet();

    /// <summary>The layouts of a section in play order; the last one is the single-room boss floor.</summary>
    public static IReadOnlyList<Floor> OfSection(int sectionId)
    {
        var names = DungeonConfig.FloorsOfSection(sectionId);
        if (names is null)
        {
            if (!EmbeddedFloorsBySection.TryGetValue(sectionId, out var embedded)) return [];
            names = embedded.Select(floor => floor.Name).ToList();
        }
        // Always go through ByName: a floor's node overlay (SaveFloor) must reach the section even
        // when the section's floor list itself was never overridden.
        var floors = new List<Floor>(names.Count);
        foreach (var name in names)
            if (ByName(name) is { } floor) floors.Add(floor);
        return floors;
    }

    public static bool HasSection(int sectionId) => EmbeddedFloorsBySection.ContainsKey(sectionId);

    /// <summary>The embedded layout set of a section, ignoring the overlay (the tool page's reset column).</summary>
    public static IReadOnlyList<Floor> EmbeddedFloorsOfSection(int sectionId) =>
        EmbeddedFloorsBySection.TryGetValue(sectionId, out var floors) ? floors : [];

    public static Floor? ByName(string name)
    {
        if (DungeonConfig.FloorOf(name) is { } overlay)
        {
            var nodes = overlay.nodes.Select(node => new FloorNode
            {
                Uid = node.uid, Sid = node.sid, Kind = node.kind,
                X = node.x, Y = node.y, Dir = node.dir, Param = node.param,
            }).ToList();
            return new Floor { Name = name, Born = overlay.born, Nodes = nodes };
        }
        return EmbeddedFloorByName.GetValueOrDefault(name);
    }

    /// <summary>The module roster of a mob group, or empty when the export has none.</summary>
    public static IReadOnlyList<int> RosterOf(int mobGroupId) =>
        DungeonConfig.RosterOf(mobGroupId)
        ?? (EmbeddedRosterByGroup.TryGetValue(mobGroupId, out var roles) ? roles : []);

    /// <summary>Every layout name the embedded export ships (the only names an overlay may use).</summary>
    public static IReadOnlyList<string> EmbeddedFloorNames =>
        EmbeddedFloorByName.Keys.OrderBy(name => name, StringComparer.Ordinal).ToList();

    public static bool IsEmbeddedFloorName(string name) => EmbeddedFloorByName.ContainsKey(name);

    /// <summary>The embedded layout of a floor, ignoring the overlay (the tool page's reset column).</summary>
    public static Floor? EmbeddedFloor(string name) => EmbeddedFloorByName.GetValueOrDefault(name);

    /// <summary>The embedded roster of a mob group, ignoring the overlay (the tool page's reset column).</summary>
    public static IReadOnlyList<int> EmbeddedRoster(int mobGroupId) =>
        EmbeddedRosterByGroup.TryGetValue(mobGroupId, out var roles) ? roles : [];

    /// <summary>True when the embedded layout carries a kind-7 dynamic anchor with this uid.</summary>
    public static bool IsEmbeddedAnchor(string name, string uid) =>
        EmbeddedAnchorsByName.TryGetValue(name, out var anchors) && anchors.Contains(uid);

    /// <summary>True when the embedded export carries a roster for this mob group.</summary>
    public static bool HasEmbeddedRoster(int mobGroupId) => EmbeddedRosterByGroup.ContainsKey(mobGroupId);

    /// <summary>True when the shipped layouts use this salvage group id (an anchor's salvage sid should be one).</summary>
    public static bool IsEmbeddedSalvageGroup(int salvageGroupId) =>
        EmbeddedSalvageGroups.Contains(salvageGroupId);

    /// <summary>Every mob group the embedded export carries a roster for.</summary>
    public static IReadOnlyList<int> EmbeddedRosterIds =>
        EmbeddedRosterByGroup.Keys.OrderBy(id => id).ToList();

    private static Floor Build(string name, RawFloor raw)
    {
        var nodes = new List<FloorNode>(raw.nodes.Count);
        foreach (var node in raw.nodes)
        {
            var values = node.EnumerateArray().ToArray();
            nodes.Add(new FloorNode
            {
                Uid = values[0].GetString() ?? "",
                Sid = values[1].GetInt32(),
                Kind = values[2].GetInt32(),
                X = values[3].GetInt32(),
                Y = values[4].GetInt32(),
                Dir = values[5].GetInt32(),
                Param = values[6].GetString() ?? "",
            });
        }
        return new Floor { Name = name, Born = raw.born, Nodes = nodes };
    }

    private static Document Load()
    {
        using var stream = typeof(DungeonFloors).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.dungeon-floors.json")
            ?? throw new InvalidOperationException("dungeon-floors.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("dungeon-floors.json is empty");
    }
}