using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace StarTrack.Server.Game;

/// <summary>
/// 地城探索的运营配置: the break-box lottery (which client giftbox row a smashed box pays, so the
/// floating text the client draws and the payout the server makes can never disagree) and the
/// operator overlay that lets a running server change the floor list, the mob nodes, the rosters,
/// the per-floor enemy levels and the break-box pools without a rebuild.
///
/// The embedded <c>dungeon-config.json</c> carries two things:
/// <list type="bullet">
/// <item><b>boxes</b> -- a catalog of real <c>giftbox</c> rows read from the client package: each
/// row's break-box type (3 item, 5 cash -> FX 183) and its fixed slots (currency 16 = 米拉, items
/// taken from the row's own first columns). Every pool entry names one of these rows, so the client's
/// <c>OnBreakBoxShowFX</c> finds the row and its floating text matches what <see cref="GameSession"/>
/// actually pays. A pool entry with <c>gift: 0</c> is an empty box (no FX, no payout).</item>
/// <item><b>breakBoxes</b> -- the default weighted pool per section difficulty (1 普通 / 2 困难 /
/// 3 梦魇). Weights need not sum to 100; they are compared against their sum.</item>
/// </list>
///
/// The overlay (<c>Dungeon:Config</c>, re-read by file timestamp, same as the tower table) holds
/// <b>partial</b> overrides keyed the same way the embedded export is keyed:
/// <code>
/// {
///   "version": 1, "source": "...", "updated_at": "...",
///   "sections": { "1009": { "floors": ["30013_00001", ...], "levels": [22, 24, ...] } },
///   "floors":   { "30013_00001": { "born": "...", "nodes": [ { uid, sid, kind, x, y, dir, param } ] } },
///   "rosters":  { "70831": [200000001, 200000005] },
///   "breakBoxes": { "1": [ { "gift": 1043711, "weight": 22 }, ... ] }
/// }
/// </code>
/// Anything omitted falls back to the embedded table. A file that does not parse or fails
/// validation keeps the last good overlay (a half-written save must not empty a section's floors).
/// <c>/tool/dungeon</c> writes this file through the Save* methods below.
/// </summary>
public static class DungeonConfig
{
    /// <summary>One giftbox slot: type 1 currency, 2 item, 3 role.</summary>
    public sealed class GiftSlot
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    /// <summary>One client giftbox row the dungeon may pay: id, player-facing summary, break-box type, slots.</summary>
    public sealed class BoxDef
    {
        public int id { get; init; }
        public string name { get; init; } = "";
        public int breakType { get; init; }
        public List<GiftSlot> slots { get; init; } = [];
    }

    /// <summary>One weighted entry of a break-box pool; <c>gift: 0</c> is the empty box.</summary>
    public sealed class BreakBoxEntry
    {
        public int gift { get; init; }
        public int weight { get; init; }
    }

    /// <summary>A floor node as the overlay and the tool page spell it (the embedded export keeps arrays).</summary>
    public sealed class NodeOverride
    {
        public string uid { get; init; } = "";
        public int sid { get; init; }
        public int kind { get; init; }
        public int x { get; init; }
        public int y { get; init; }
        public int dir { get; init; }
        public string param { get; init; } = "";
    }

    public sealed class FloorOverride
    {
        public string born { get; init; } = "";
        public List<NodeOverride> nodes { get; init; } = [];
    }

    public sealed class SectionOverride
    {
        public List<string>? floors { get; init; }
        public List<int>? levels { get; init; }
    }

    /// <summary>One rolled break-box payout: the giftbox row and its break-box type (3 item / 5 cash).</summary>
    public sealed record BoxDrop(int Id, int BreakType, string Name, IReadOnlyList<GiftSlot> Slots);

    private sealed class EmbeddedDoc
    {
        public List<BoxDef> boxes { get; init; } = [];
        public Dictionary<string, List<BreakBoxEntry>> breakBoxes { get; init; } = new(StringComparer.Ordinal);
    }

    public sealed class OverlayDoc
    {
        public int version { get; init; } = 1;
        public string source { get; init; } = "";
        public string updated_at { get; init; } = "";
        public Dictionary<string, SectionOverride> sections { get; init; } = new(StringComparer.Ordinal);
        public Dictionary<string, FloorOverride> floors { get; init; } = new(StringComparer.Ordinal);
        public Dictionary<string, List<int>> rosters { get; init; } = new(StringComparer.Ordinal);
        public Dictionary<string, List<BreakBoxEntry>> breakBoxes { get; init; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };

    private static readonly EmbeddedDoc Embedded = LoadEmbedded();
    private static readonly Dictionary<int, BoxDef> BoxById = Embedded.boxes.ToDictionary(box => box.id);

    private static OverlayDoc _overlay = new();
    private static string _path = "";
    private static ILogger? _logger;
    private static long _stamp = -1;
    private static string? _lastError;

    /// <summary>The overlay file the running server re-reads; empty means the embedded tables only.</summary>
    public static string OverlayPath => _path;

    /// <summary>The last overlay parse/validation error, or null. The tool page shows this.</summary>
    public static string? LastError
    {
        get { lock (Gate) { EnsureFresh(); return _lastError; } }
    }

    public static string OverlaySource
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.source; } }
    }

    public static string OverlayUpdatedAt
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.updated_at; } }
    }

    /// <summary>The giftbox rows the dungeon may pay, in the order the embedded export lists them.</summary>
    public static IReadOnlyList<BoxDef> Boxes => Embedded.boxes;

    public static BoxDef? BoxOf(int id) => BoxById.GetValueOrDefault(id);

    /// <summary>Points the dungeon tables at an operator overlay and re-reads it by timestamp.</summary>
    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _stamp = -1;
            _overlay = new OverlayDoc();
            _lastError = null;
        }
    }

    /// <summary>The default embedded pool for a difficulty, used when the overlay has no pool of its own.</summary>
    public static IReadOnlyList<BreakBoxEntry> DefaultPool(int difficulty) =>
        Embedded.breakBoxes.TryGetValue(Key(difficulty), out var pool) ? pool : [];

    /// <summary>The pool a difficulty currently rolls: the overlay's entry when it has one, else the embedded.</summary>
    public static IReadOnlyList<BreakBoxEntry> BreakBoxPool(int difficulty)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.breakBoxes.TryGetValue(Key(difficulty), out var pool) ? pool : DefaultPool(difficulty);
        }
    }

    /// <summary>
    /// Rolls one break box for the given section difficulty. Null means the box is empty (either the
    /// pool picked its <c>gift: 0</c> entry or the pool names a row the catalog does not carry).
    /// </summary>
    public static BoxDrop? RollBreakBox(int difficulty, Random rng)
    {
        var pool = BreakBoxPool(difficulty);
        var total = 0;
        foreach (var entry in pool) total += Math.Max(0, entry.weight);
        if (total <= 0) return null;
        var roll = rng.Next(total);
        foreach (var entry in pool)
        {
            if (roll < entry.weight)
                return entry.gift == 0 || !BoxById.TryGetValue(entry.gift, out var box)
                    ? null
                    : new BoxDrop(box.id, box.breakType, box.name, box.slots);
            roll -= Math.Max(0, entry.weight);
        }
        return null;
    }

    /// <summary>The overlay's floor-name list for a section, or null when the section keeps the embedded one.</summary>
    public static IReadOnlyList<string>? FloorsOfSection(int sectionId)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.sections.TryGetValue(Key(sectionId), out var section) &&
                   section.floors is { Count: > 0 }
                ? section.floors
                : null;
        }
    }

    /// <summary>The overlay's explicit per-floor enemy levels for a section, or null for the formula.</summary>
    public static IReadOnlyList<int>? LevelsOfSection(int sectionId)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.sections.TryGetValue(Key(sectionId), out var section) &&
                   section.levels is { Count: > 0 }
                ? section.levels
                : null;
        }
    }

    /// <summary>
    /// The enemy level of one floor: the section's explicit <c>levels[floorIndex]</c> when the
    /// overlay set one (positive), otherwise the shipped curve
    /// <c>8 + difficulty×12 + floorIndex×2</c> plus 3 on a section's last (boss) floor.
    /// </summary>
    public static int LevelOf(int sectionId, int floorIndex, int floorCount, int difficulty)
    {
        var levels = LevelsOfSection(sectionId);
        if (levels is not null && floorIndex >= 0 && floorIndex < levels.Count && levels[floorIndex] > 0)
            return levels[floorIndex];
        return FormulaLevel(floorIndex, floorCount, difficulty);
    }

    /// <summary>The shipped level curve: <c>8 + difficulty×12 + floorIndex×2</c>, +3 on the last floor.</summary>
    public static int FormulaLevel(int floorIndex, int floorCount, int difficulty)
    {
        var lastFloor = floorCount > 0 && floorIndex == floorCount - 1;
        return Math.Max(1, 8 + Math.Max(1, difficulty) * 12 + floorIndex * 2 + (lastFloor ? 3 : 0));
    }

    /// <summary>Every difficulty number that has a break-box pool, embedded or overlay (tool page).</summary>
    public static IReadOnlyList<int> BreakBoxPoolDifficulties
    {
        get
        {
            lock (Gate)
            {
                EnsureFresh();
                return _overlay.breakBoxes.Keys
                    .Concat(Embedded.breakBoxes.Keys)
                    .Select(key => int.Parse(key, CultureInfo.InvariantCulture))
                    .Distinct()
                    .OrderBy(difficulty => difficulty)
                    .ToList();
            }
        }
    }

    /// <summary>The overlay's break-box pool for a difficulty, or null when it keeps the embedded pool.</summary>
    public static IReadOnlyList<BreakBoxEntry>? BreakBoxOverride(int difficulty)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.breakBoxes.TryGetValue(Key(difficulty), out var pool) ? pool : null;
        }
    }

    /// <summary>Every mob group id the overlay carries a roster for (on top of the embedded ones).</summary>
    public static IReadOnlyList<int> OverlayRosterIds
    {
        get
        {
            lock (Gate)
            {
                EnsureFresh();
                return _overlay.rosters.Keys.Select(key => int.Parse(key, CultureInfo.InvariantCulture)).ToList();
            }
        }
    }

    public static FloorOverride? FloorOf(string name)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.floors.TryGetValue(name, out var floor) ? floor : null;
        }
    }

    public static IReadOnlyList<int>? RosterOf(int mobGroupId)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _overlay.rosters.TryGetValue(Key(mobGroupId), out var roles) && roles.Count > 0 ? roles : null;
        }
    }

    // ---- Tool page writes (all-or-nothing: the file is written whole and validated first) ----

    /// <summary>
    /// Replaces a section's floor list and/or level list. An empty floors list drops the floor
    /// override; an empty levels list drops the level override; a section with neither is removed.
    /// </summary>
    public static void SaveSection(int sectionId, IReadOnlyList<string>? floors, IReadOnlyList<int>? levels)
    {
        lock (Gate)
        {
            EnsureFresh();
            var next = Clone(_overlay);
            var key = Key(sectionId);
            var newFloors = floors is { Count: > 0 } ? floors.ToList() : null;
            var newLevels = levels is { Count: > 0 } ? levels.ToList() : null;
            if (newFloors is null && newLevels is null) next.sections.Remove(key);
            else next.sections[key] = new SectionOverride { floors = newFloors, levels = newLevels };
            Commit(next);
        }
    }

    /// <summary>Replaces one floor's nodes (and spawn) in the overlay.</summary>
    public static void SaveFloor(string name, string born, IReadOnlyList<NodeOverride> nodes)
    {
        lock (Gate)
        {
            EnsureFresh();
            var next = Clone(_overlay);
            next.floors[name] = new FloorOverride { born = born, nodes = nodes.ToList() };
            Commit(next);
        }
    }

    public static void ResetFloor(string name)
    {
        lock (Gate)
        {
            EnsureFresh();
            var next = Clone(_overlay);
            if (next.floors.Remove(name)) Commit(next);
        }
    }

    /// <summary>Replaces a mob group's roster; an empty list drops the override.</summary>
    public static void SaveRoster(int mobGroupId, IReadOnlyList<int> roles)
    {
        lock (Gate)
        {
            EnsureFresh();
            var next = Clone(_overlay);
            var key = Key(mobGroupId);
            if (roles.Count == 0) next.rosters.Remove(key);
            else next.rosters[key] = roles.ToList();
            Commit(next);
        }
    }

    /// <summary>Replaces one difficulty's break-box pool; an empty list drops the override (back to embedded).</summary>
    public static void SaveBreakBoxes(int difficulty, IReadOnlyList<BreakBoxEntry> entries)
    {
        lock (Gate)
        {
            EnsureFresh();
            var next = Clone(_overlay);
            var key = Key(difficulty);
            if (entries.Count == 0) next.breakBoxes.Remove(key);
            else next.breakBoxes[key] = entries.ToList();
            Commit(next);
        }
    }

    /// <summary>Drops every override (the overlay file is replaced with an empty document).</summary>
    public static void ResetAll()
    {
        lock (Gate)
        {
            EnsureFresh();
            Commit(new OverlayDoc());
        }
    }

    private static void Commit(OverlayDoc next)
    {
        Validate(next);
        if (string.IsNullOrWhiteSpace(_path))
            throw new InvalidOperationException("no dungeon overlay path is configured");
        var document = new OverlayDoc
        {
            version = 1,
            source = "tool",
            updated_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
            sections = next.sections,
            floors = next.floors,
            rosters = next.rosters,
            breakBoxes = next.breakBoxes,
        };
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(document, Json));
        File.Move(temp, _path, overwrite: true);
        _stamp = -1;
        EnsureFresh();
    }

    private static OverlayDoc Clone(OverlayDoc source) => new()
    {
        version = source.version,
        source = source.source,
        updated_at = source.updated_at,
        sections = source.sections.ToDictionary(pair => pair.Key,
            pair => new SectionOverride
            {
                floors = pair.Value.floors?.ToList(),
                levels = pair.Value.levels?.ToList(),
            }, StringComparer.Ordinal),
        floors = source.floors.ToDictionary(pair => pair.Key,
            pair => new FloorOverride
            {
                born = pair.Value.born,
                nodes = pair.Value.nodes.Select(node => new NodeOverride
                {
                    uid = node.uid, sid = node.sid, kind = node.kind,
                    x = node.x, y = node.y, dir = node.dir, param = node.param,
                }).ToList(),
            }, StringComparer.Ordinal),
        rosters = source.rosters.ToDictionary(pair => pair.Key, pair => pair.Value.ToList(), StringComparer.Ordinal),
        breakBoxes = source.breakBoxes.ToDictionary(pair => pair.Key,
            pair => pair.Value.ToList(), StringComparer.Ordinal),
    };

    private static string Key(int id) => id.ToString(CultureInfo.InvariantCulture);

    private static EmbeddedDoc LoadEmbedded()
    {
        using var stream = typeof(DungeonConfig).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.dungeon-config.json")
            ?? throw new InvalidOperationException("dungeon-config.json is not embedded");
        var document = JsonSerializer.Deserialize<EmbeddedDoc>(stream, Json)
            ?? throw new InvalidOperationException("dungeon-config.json is empty");
        if (document.boxes.Count == 0 || document.breakBoxes.Count == 0)
            throw new InvalidOperationException("dungeon-config.json: empty box catalog or pools");
        return document;
    }

    private static void EnsureFresh()
    {
        if (string.IsNullOrWhiteSpace(_path)) return;
        var stamp = FileStamp(_path);
        if (stamp == _stamp) return;
        _stamp = stamp;
        if (!File.Exists(_path))
        {
            _overlay = new OverlayDoc();
            _lastError = null;
            _logger?.LogInformation("dungeon overlay {Path} is gone; using the embedded tables", _path);
            return;
        }
        try
        {
            var document = JsonSerializer.Deserialize<OverlayDoc>(File.ReadAllText(_path), Json)
                ?? throw new InvalidOperationException("dungeon overlay is empty");
            Validate(document);
            _overlay = document;
            _lastError = null;
            _logger?.LogInformation(
                "dungeon overlay loaded: {Sections} section(s), {Floors} floor(s), {Rosters} roster(s), {Pools} break-box pool(s) from {Path}",
                document.sections.Count, document.floors.Count, document.rosters.Count,
                document.breakBoxes.Count, _path);
        }
        catch (Exception error) when (error is IOException or JsonException or InvalidOperationException)
        {
            _lastError = error.Message;
            _logger?.LogWarning(error, "dungeon overlay {Path} could not be read; keeping the last good overlay",
                _path);
        }
    }

    /// <summary>
    /// The invariants the rest of the server reads without checking: every floor name a section
    /// names must be a shipped layout, a floor needs a spawn and at least one entrance and unique
    /// non-empty uids, levels are positive, rosters name positive design ids, and every pool entry
    /// weights positively and names a catalog box (or 0 for the empty box).
    /// </summary>
    private static void Validate(OverlayDoc document)
    {
        foreach (var (key, section) in document.sections)
        {
            if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var sectionId))
                throw new InvalidOperationException($"section key '{key}' is not a number");
            if (section.floors is { Count: > 0 })
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var floor in section.floors)
                {
                    if (!DungeonFloors.IsEmbeddedFloorName(floor))
                        throw new InvalidOperationException($"section {sectionId}: floor '{floor}' is not a shipped layout");
                    if (!seen.Add(floor))
                        throw new InvalidOperationException($"section {sectionId}: floor '{floor}' repeats");
                }
            }
            if (section.levels is { Count: > 0 } levels)
            {
                foreach (var level in levels)
                    if (level <= 0)
                        throw new InvalidOperationException($"section {sectionId}: levels must be positive");
                if (section.floors is { Count: > 0 } floors && levels.Count > floors.Count)
                    throw new InvalidOperationException(
                        $"section {sectionId}: {levels.Count} levels for {floors.Count} floor(s)");
            }
        }
        foreach (var (name, floor) in document.floors)
        {
            if (!DungeonFloors.IsEmbeddedFloorName(name))
                throw new InvalidOperationException($"floor '{name}' is not a shipped layout");
            if (floor.nodes.Count == 0)
                throw new InvalidOperationException($"floor '{name}' has no nodes");
            if (!floor.nodes.Any(node => node.kind == 4))
                throw new InvalidOperationException($"floor '{name}' has no entrance");
            var uids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var node in floor.nodes)
            {
                if (string.IsNullOrWhiteSpace(node.uid) || !uids.Add(node.uid))
                    throw new InvalidOperationException($"floor '{name}': uid '{node.uid}' is empty or repeats");
                if (node.kind is < 1 or > 7)
                    throw new InvalidOperationException($"floor '{name}': kind {node.kind} is not a node kind");
                if (!DungeonFloors.IsEmbeddedAnchor(name, node.uid) || node.kind == DungeonFloors.DynamicAnchorKind)
                    continue;
                // An anchor may only become a mob or a salvage point: the client's ImportDynamicObjs
                // builds a doll / salvage model for those two kinds and nothing else.
                if (node.kind is not (1 or 2))
                    throw new InvalidOperationException(
                        $"floor '{name}': anchor '{node.uid}' can only become 1 (mob) or 2 (salvage)");
                if (node.kind == 1 && !DungeonFloors.HasEmbeddedRoster(node.sid) &&
                    !document.rosters.ContainsKey(Key(node.sid)))
                    throw new InvalidOperationException(
                        $"floor '{name}': anchor '{node.uid}' names unknown mob group {node.sid}");
                if (node.kind == 2 && !DungeonFloors.IsEmbeddedSalvageGroup(node.sid))
                    throw new InvalidOperationException(
                        $"floor '{name}': anchor '{node.uid}' names unknown salvage group {node.sid}");
            }
        }
        foreach (var (key, roles) in document.rosters)
        {
            if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                throw new InvalidOperationException($"roster key '{key}' is not a number");
            if (roles.Count == 0) throw new InvalidOperationException($"roster {key} is empty");
            if (roles.Any(role => role <= 0))
                throw new InvalidOperationException($"roster {key} has a non-positive role id");
        }
        foreach (var (key, pool) in document.breakBoxes)
        {
            if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var difficulty) ||
                difficulty < 1)
                throw new InvalidOperationException($"break-box pool key '{key}' is not a difficulty");
            if (pool.Count == 0) throw new InvalidOperationException($"break-box pool {key} is empty");
            foreach (var entry in pool)
            {
                if (entry.weight <= 0)
                    throw new InvalidOperationException($"break-box pool {key}: weight must be positive");
                if (entry.gift != 0 && !BoxById.ContainsKey(entry.gift))
                    throw new InvalidOperationException(
                        $"break-box pool {key}: giftbox {entry.gift} is not in the dungeon box catalog");
            }
        }
    }

    private static long FileStamp(string path)
    {
        try
        {
            var info = new FileInfo(path);
            return info.Exists ? info.LastWriteTimeUtc.Ticks ^ info.Length : 0;
        }
        catch (IOException)
        {
            return 0;
        }
    }
}