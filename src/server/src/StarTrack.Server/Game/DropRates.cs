using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace StarTrack.Server.Game;

/// <summary>
/// The drop chances behind every repeatable battle reward list, editable from <c>/tool/drops</c>.
///
/// The client's giftbox/itemdrop tables carry no rate column: a reward list is only "what may
/// drop", and the official server decides what actually lands. CN08 f_0407's ten sweeps of
/// 战斗(10)★ are the only measurement this slice has (未鉴定防具 5, 普通板金 4, 中和剂 2,
/// 青铜咪西★2介绍信 1, 青铜咪西★1介绍信 10); every other family follows a tier ladder.
///
/// Resolution is one line, mirroring <see cref="BattleRosters"/>:
///   stage override ?? item override ?? embedded default ?? 100 for an unclassified item.
/// The embedded <c>drop-rate-defaults.json</c> is the read-only base; <c>work/drop-rates.json</c>
/// is the one editable layer and is re-read by file timestamp, so a save is live without a rebuild.
/// </summary>
public static class DropRates
{
    public sealed record Resolution(int Chance, string Source);

    public sealed record ItemInfo(
        int Id, string Name, int Class, int Subtype, string Category,
        int Chance, string Source, int DefaultChance, string DefaultSource);

    private sealed class DefaultItem
    {
        public string Name { get; set; } = "";
        public int Class { get; set; }
        public int Subtype { get; set; }
        public string Category { get; set; } = "unknown";
        public int Chance { get; set; } = 100;
        public string Source { get; set; } = "keep";
    }

    private sealed class DefaultsDocument
    {
        public int Version { get; set; }
        public string Source { get; set; } = "";
        public Dictionary<string, DefaultItem> Items { get; set; } = new(StringComparer.Ordinal);
        public Dictionary<string, string> StageNames { get; set; } = new(StringComparer.Ordinal);
        public Dictionary<string, string> BookNames { get; set; } = new(StringComparer.Ordinal);
        public Dictionary<string, string> ChapterNames { get; set; } = new(StringComparer.Ordinal);
    }

    public sealed class OverlayDocument
    {
        public int Version { get; set; } = 1;
        public string Source { get; set; } = "";
        public string UpdatedAt { get; set; } = "";
        public Dictionary<string, int> Items { get; set; } = new(StringComparer.Ordinal);
        public Dictionary<string, Dictionary<string, int>> Stages { get; set; } =
            new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };

    private static string _path = "";
    private static ILogger? _logger;
    private static long _stamp = -1;
    private static readonly DefaultsDocument Defaults = LoadDefaults();
    private static OverlayDocument _overlay = new();
    private static string? _lastError;

    /// <summary>The overlay file the page reads and writes; empty disables the editable layer.</summary>
    public static string OverlayPath => _path;

    public static string? LastError
    {
        get { lock (Gate) { EnsureFresh(); return _lastError; } }
    }

    public static string DefaultSource => Defaults.Source;

    public static string OverlaySource
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.Source; } }
    }

    public static string OverlayUpdatedAt
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.UpdatedAt; } }
    }

    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _stamp = -1;
            _overlay = new OverlayDocument();
            _lastError = null;
        }
    }

    /// <summary>One entry's chance and where it came from (stage / item / default / fixed).</summary>
    public static Resolution Resolve(string key, int type, int itemId)
    {
        lock (Gate)
        {
            EnsureFresh();
            // Currency (1) and roles (3) always land; only item rows are probabilistic.
            if (type != 2) return new Resolution(100, "fixed");
            var itemKey = itemId.ToString(CultureInfo.InvariantCulture);
            if (_overlay.Stages.TryGetValue(key, out var stage) &&
                stage.TryGetValue(itemKey, out var stageChance))
                return new Resolution(stageChance, "stage");
            if (_overlay.Items.TryGetValue(itemKey, out var itemChance))
                return new Resolution(itemChance, "item");
            if (Defaults.Items.TryGetValue(itemKey, out var item))
                return new Resolution(item.Chance, item.Source);
            return new Resolution(100, "unknown");
        }
    }

    public static int Chance(string key, int type, int itemId) => Resolve(key, type, itemId).Chance;

    public static ItemInfo? Item(int itemId)
    {
        lock (Gate)
        {
            EnsureFresh();
            var key = itemId.ToString(CultureInfo.InvariantCulture);
            if (!Defaults.Items.TryGetValue(key, out var item)) return null;
            var chance = _overlay.Items.TryGetValue(key, out var overridden) ? overridden : item.Chance;
            var source = _overlay.Items.ContainsKey(key) ? "item" : item.Source;
            return new ItemInfo(itemId, item.Name, item.Class, item.Subtype, item.Category,
                chance, source, item.Chance, item.Source);
        }
    }

    public static IReadOnlyList<ItemInfo> AllItems
    {
        get
        {
            lock (Gate)
            {
                EnsureFresh();
                return Defaults.Items.Keys
                    .Select(key => int.Parse(key, CultureInfo.InvariantCulture))
                    .OrderBy(id => id)
                    .Select(id => Item(id)!)
                    .ToArray();
            }
        }
    }

    public static string ItemName(int itemId) => Item(itemId)?.Name ?? $"item {itemId}";

    public static string StageName(int stageId)
    {
        lock (Gate)
        {
            return Defaults.StageNames.GetValueOrDefault(
                stageId.ToString(CultureInfo.InvariantCulture)) ?? "";
        }
    }

    public static string BookName(int textId) =>
        Defaults.BookNames.GetValueOrDefault(textId.ToString(CultureInfo.InvariantCulture)) ?? "";

    public static string ChapterName(int textId) =>
        Defaults.ChapterNames.GetValueOrDefault(textId.ToString(CultureInfo.InvariantCulture)) ?? "";

    /// <summary>Persist one stage item's chance. Throws with a readable reason on bad input.</summary>
    public static void Save(string key, int itemId, int chance, string source = "tool")
    {
        Validate(key, itemId, chance);
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            if (!document.Stages.TryGetValue(key, out var stage))
                document.Stages[key] = stage = new Dictionary<string, int>(StringComparer.Ordinal);
            stage[itemId.ToString(CultureInfo.InvariantCulture)] = chance;
            Stamp(document, source);
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
        }
    }

    public static void SaveMany(string key, IReadOnlyDictionary<int, int> rates,
        string source = "tool")
    {
        foreach (var (itemId, chance) in rates) Validate(key, itemId, chance);
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            if (!document.Stages.TryGetValue(key, out var stage))
                document.Stages[key] = stage = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (itemId, chance) in rates)
                stage[itemId.ToString(CultureInfo.InvariantCulture)] = chance;
            Stamp(document, source);
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
        }
    }

    /// <summary>Persist one item's global chance (applies to every stage without its own override).</summary>
    public static void SaveItem(int itemId, int chance, string source = "tool")
    {
        if (chance is < 0 or > 100)
            throw new InvalidOperationException($"item {itemId}: chance {chance} is outside 0..100");
        if (!Defaults.Items.ContainsKey(itemId.ToString(CultureInfo.InvariantCulture)))
            throw new InvalidOperationException($"item {itemId} is not in the drop-rate defaults");
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            document.Items[itemId.ToString(CultureInfo.InvariantCulture)] = chance;
            Stamp(document, source);
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
        }
    }

    public static bool Clear(string key, int itemId)
    {
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            if (!document.Stages.TryGetValue(key, out var stage) ||
                !stage.Remove(itemId.ToString(CultureInfo.InvariantCulture)))
                return false;
            if (stage.Count == 0) document.Stages.Remove(key);
            Stamp(document, "tool");
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
            return true;
        }
    }

    public static bool ClearKey(string key)
    {
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            if (!document.Stages.Remove(key)) return false;
            Stamp(document, "tool");
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
            return true;
        }
    }

    /// <summary>Drop one item's global override, leaving its stage overrides intact.</summary>
    public static bool ClearItem(int itemId)
    {
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            if (!document.Items.Remove(itemId.ToString(CultureInfo.InvariantCulture))) return false;
            Stamp(document, "tool");
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
            return true;
        }
    }

    /// <summary>Drop every override; the embedded defaults take over again.</summary>
    public static void Reset()
    {
        lock (Gate)
        {
            var document = new OverlayDocument();
            Stamp(document, "tool");
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
        }
    }

    /// <summary>The item ids a stage's repeatable reward list actually carries (type 2 only).</summary>
    public static IReadOnlySet<int> StageItems(string key)
    {
        var ids = new HashSet<int>();
        if (key.StartsWith("stage:", StringComparison.Ordinal) &&
            int.TryParse(key.AsSpan(6), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var stageId))
        {
            if (StageRow(stageId) is { } row && row.Number("rush_gift") is var giftId && giftId != 0 &&
                EarlyMainlineData.HasGift(giftId))
                foreach (var entry in EarlyMainlineData.Gifts(giftId).EnumerateArray())
                    if (entry.Number("type") == 2)
                        ids.Add(entry.Number("id"));
        }
        else if (key.StartsWith("activity:", StringComparison.Ordinal) &&
                 int.TryParse(key.AsSpan(9), NumberStyles.Integer, CultureInfo.InvariantCulture,
                     out var activityId) &&
                 ActivityTables.ById.TryGetValue(activityId, out var stage))
        {
            foreach (var entry in stage.rush_gift)
                if (entry.type == 2)
                    ids.Add(entry.id);
        }
        return ids;
    }

    public static void Validate(string key, int itemId, int chance)
    {
        if (chance is < 0 or > 100)
            throw new InvalidOperationException($"item {itemId}: chance {chance} is outside 0..100");
        var items = StageItems(key);
        if (items.Count == 0)
            throw new InvalidOperationException($"{key}: no repeatable item reward list");
        if (!items.Contains(itemId))
            throw new InvalidOperationException($"{key}: item {itemId} is not in this stage's reward list");
    }

    private static JsonElement? StageRow(int stageId)
    {
        if (EarlyMainlineData.Training.TryGetValue(stageId, out var training)) return training;
        if (EarlyMainlineData.ExplorationStages.TryGetValue(stageId, out var exploration))
            return exploration;
        return null;
    }

    private static void Stamp(OverlayDocument document, string source)
    {
        document.Source = string.IsNullOrWhiteSpace(source) ? "tool" : source;
        document.UpdatedAt = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
    }

    private static void EnsureFresh()
    {
        if (string.IsNullOrWhiteSpace(_path))
        {
            _overlay = new OverlayDocument();
            _lastError = null;
            return;
        }

        var stamp = FileStamp(_path);
        if (stamp == _stamp) return;
        _stamp = stamp;

        if (!File.Exists(_path))
        {
            _overlay = new OverlayDocument();
            _lastError = null;
            return;
        }

        try
        {
            _overlay = ReadDocumentOnDisk();
            _lastError = null;
            _logger?.LogInformation("drop rates loaded from {Path}", _path);
        }
        catch (Exception error)
        {
            // Keep the last good copy: a half-written file must not make every drop guaranteed.
            _lastError = error.Message;
            _logger?.LogWarning(error, "drop-rate file {Path} could not be read; keeping {Items} item(s)",
                _path, _overlay.Items.Count);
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

    private static OverlayDocument ReadDocumentOnDisk()
    {
        if (string.IsNullOrWhiteSpace(_path) || !File.Exists(_path)) return new OverlayDocument();
        var text = File.ReadAllText(_path);
        if (string.IsNullOrWhiteSpace(text)) return new OverlayDocument();
        return JsonSerializer.Deserialize<OverlayDocument>(text, Json) ?? new OverlayDocument();
    }

    private static void WriteDocumentOnDisk(OverlayDocument document)
    {
        if (string.IsNullOrWhiteSpace(_path))
            throw new InvalidOperationException("drop rates are disabled (Drops:Rates is empty)");
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(document, Json));
        File.Move(temp, _path, overwrite: true);
    }

    private static DefaultsDocument LoadDefaults()
    {
        using var stream = typeof(DropRates).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.drop-rate-defaults.json")
            ?? throw new InvalidOperationException("drop-rate-defaults.json is not embedded");
        return JsonSerializer.Deserialize<DefaultsDocument>(stream, Json)
            ?? throw new InvalidOperationException("drop-rate-defaults.json is empty");
    }
}
