using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace StarTrack.Server.Game;

/// <summary>
/// 联战 (共斗) Raid's stage table: the 19 stages exported from the client's <c>raid</c> table plus
/// this project's enemy rosters / levels per difficulty.
///
/// The client's <c>raid</c> table carries only the stage name text id, the three AP costs, the
/// three <c>mob_group</c> skins (普通 / 困难 / 恶梦) and <c>boxWin</c>; <c>mob_group</c> has no
/// roster column, so <c>work/export_raid.py</c> picks real monster roles from battle-timing.json
/// the same way the dungeon export does and writes them into the embedded <c>raid.json</c>.
/// <c>boxWin</c>'s original meaning is not documented anywhere in the package: this server pays
/// it as that many 共斗徽章 (currency 87) on a win, which the operator overlay can override.
///
/// An operator overlay (<c>Raid:Config</c>, re-read by timestamp like the tower/dungeon tables)
/// overrides levels, rosters, AP, mob groups or badge rewards without a rebuild:
/// <code>
/// {
///   "version": 1, "source": "...", "updated_at": "...",
///   "stages": {
///     "1": { "levels": { "1": 12, "2": 25, "4": 40 },
///            "rosters": { "1": [200000003, 200000001], "2": [..], "4": [..] },
///            "rewardBadge": [5, 5, 5], "ap": [10, 20, 30], "mobGroup": [60010, 60028, 60054] }
///   }
/// }
/// </code>
/// Anything omitted keeps the embedded value; a file that fails to parse keeps the last good one.
/// </summary>
public static class RaidTables
{
    public const int DifficultyEasy = 1;
    public const int DifficultyHard = 2;
    public const int DifficultyHell = 4;

    /// <summary>共斗徽章's currency type. The client's CurrencyType enum stops at 86; 87 is the next slot.</summary>
    public const int BadgeCurrency = 87;

    public sealed class Stage
    {
        public int id { get; init; }
        public string name { get; init; } = "";
        public int[] ap { get; init; } = [10, 20, 30];
        public int[] mobGroup { get; init; } = [0, 0, 0];
        public int[] boxWin { get; init; } = [5, 5, 5];
        public Dictionary<string, int> levels { get; init; } = new(StringComparer.Ordinal);
        public Dictionary<string, int[]> rosters { get; init; } = new(StringComparer.Ordinal);
        public int[] rewardBadge { get; init; } = [5, 5, 5];
    }

    public sealed class StageOverride
    {
        public Dictionary<string, int>? levels { get; init; }
        public Dictionary<string, int[]>? rosters { get; init; }
        public int[]? rewardBadge { get; init; }
        public int[]? ap { get; init; }
        public int[]? mobGroup { get; init; }
    }

    private sealed class EmbeddedDoc
    {
        public int version { get; init; } = 1;
        public List<Stage> stages { get; init; } = [];
    }

    public sealed class OverlayDoc
    {
        public int version { get; init; } = 1;
        public string source { get; init; } = "";
        public string updated_at { get; init; } = "";
        public Dictionary<string, StageOverride> stages { get; init; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };
    private static readonly EmbeddedDoc Embedded = LoadEmbedded();
    private static readonly Dictionary<int, Stage> ById = Embedded.stages.ToDictionary(stage => stage.id);
    private static OverlayDoc _overlay = new();
    private static string _path = "";
    private static ILogger? _logger;
    private static long _stamp = -1;

    private static EmbeddedDoc LoadEmbedded()
    {
        using var stream = typeof(RaidTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.raid.json");
        if (stream is null) return new EmbeddedDoc();
        try
        {
            return JsonSerializer.Deserialize<EmbeddedDoc>(stream, Json) ?? new EmbeddedDoc();
        }
        catch (JsonException)
        {
            return new EmbeddedDoc();
        }
    }

    public static IReadOnlyList<Stage> Stages => Embedded.stages;

    public static Stage? StageOf(int id) => ById.GetValueOrDefault(id);

    /// <summary>Points the raid tables at an operator overlay and re-reads it by timestamp.</summary>
    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _stamp = -1;
            _overlay = new OverlayDoc();
        }
    }

    public static string OverlayPath
    {
        get { lock (Gate) return _path; }
    }

    private static string? OverlaySourceStr
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.source; } }
    }

    public static string OverlaySource
    {
        get { return OverlaySourceStr ?? ""; }
    }

    public static string OverlayUpdatedAt
    {
        get { lock (Gate) { EnsureFresh(); return _overlay.updated_at; } }
    }

    private static void EnsureFresh()
    {
        if (_path.Length == 0) return;
        long stamp;
        try
        {
            stamp = File.Exists(_path) ? File.GetLastWriteTimeUtc(_path).Ticks : 0;
        }
        catch
        {
            return;
        }
        if (stamp == _stamp) return;
        _stamp = stamp;
        if (stamp == 0)
        {
            _overlay = new OverlayDoc();
            return;
        }
        try
        {
            var parsed = JsonSerializer.Deserialize<OverlayDoc>(File.ReadAllText(_path), Json);
            if (parsed is not null) _overlay = parsed;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            _logger?.LogWarning(ex, "could not read raid overlay at {Path}", _path);
        }
    }

    private static int IndexOfDifficulty(int difficulty) =>
        difficulty == DifficultyEasy ? 0 : difficulty == DifficultyHard ? 1 : difficulty == DifficultyHell ? 2 : -1;

    private static int KeyForIndex(int index) => index switch { 0 => 1, 1 => 2, _ => 4 };

    private static StageOverride? OverrideOf(int stageId)
    {
        EnsureFresh();
        return _overlay.stages.TryGetValue(stageId.ToString(), out var entry) ? entry : null;
    }

    /// <summary>AP a stage costs at one difficulty (1 普通 / 2 困难 / 4 恶梦); -1 for an unknown pair.</summary>
    public static int ApOf(int stageId, int difficulty)
    {
        var index = IndexOfDifficulty(difficulty);
        if (index < 0) return -1;
        lock (Gate)
        {
            var stage = StageOf(stageId);
            if (stage is null) return -1;
            var ap = OverrideOf(stageId)?.ap is { Length: 3 } over ? over : stage.ap;
            return index < ap.Length && ap[index] > 0 ? ap[index] : -1;
        }
    }

    /// <summary>The stage's client mob_group row id for that difficulty (CP columns + combat banner).</summary>
    public static int MobGroupOf(int stageId, int difficulty)
    {
        var index = IndexOfDifficulty(difficulty);
        if (index < 0) return 0;
        lock (Gate)
        {
            var stage = StageOf(stageId);
            if (stage is null) return 0;
            var groups = OverrideOf(stageId)?.mobGroup is { Length: 3 } over ? over : stage.mobGroup;
            return index < groups.Length ? groups[index] : 0;
        }
    }

    /// <summary>Enemy level for a stage/difficulty; 0 means the pair is unknown.</summary>
    public static int LevelOf(int stageId, int difficulty)
    {
        var index = IndexOfDifficulty(difficulty);
        if (index < 0) return 0;
        lock (Gate)
        {
            var stage = StageOf(stageId);
            if (stage is null) return 0;
            var key = KeyForIndex(index).ToString();
            if (OverrideOf(stageId)?.levels is { } over && over.TryGetValue(key, out var overLevel) && overLevel > 0)
                return overLevel;
            return stage.levels.TryGetValue(key, out var level) && level > 0 ? level : 0;
        }
    }

    /// <summary>The monster role ids fielded at that difficulty (empty when unknown).</summary>
    public static IReadOnlyList<int> RosterOf(int stageId, int difficulty)
    {
        var index = IndexOfDifficulty(difficulty);
        if (index < 0) return [];
        lock (Gate)
        {
            var stage = StageOf(stageId);
            if (stage is null) return [];
            var key = KeyForIndex(index).ToString();
            if (OverrideOf(stageId)?.rosters is { } over && over.TryGetValue(key, out var overRoles) &&
                overRoles is { Length: > 0 })
                return overRoles;
            return stage.rosters.TryGetValue(key, out var roles) ? roles : [];
        }
    }

    /// <summary>共斗徽章 paid to each member on a win (boxWin); 0 when unknown.</summary>
    public static int RewardBadgeOf(int stageId, int difficulty)
    {
        var index = IndexOfDifficulty(difficulty);
        if (index < 0) return 0;
        lock (Gate)
        {
            var stage = StageOf(stageId);
            if (stage is null) return 0;
            var rewards = OverrideOf(stageId)?.rewardBadge is { Length: 3 } over ? over : stage.rewardBadge;
            return index < rewards.Length ? Math.Max(0, rewards[index]) : 0;
        }
    }
}