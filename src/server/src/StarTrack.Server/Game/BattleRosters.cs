using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace StarTrack.Server.Game;

/// <summary>
/// The operator-editable enemy rosters behind <c>/tool/battle</c>.
///
/// The client's design tables hand every battle its group, scene and CP policy but never the
/// members standing on the board: <c>mob_group</c> has no roster column, and one BattleInput carries
/// a single <c>mob_lv</c> for every mob id. This overlay is the one place a person says who stands
/// where, at which level, and in which wave. It is deliberately outside the assembly so the page
/// can save it while the server is running; the loader re-reads it by timestamp on the next battle
/// request, so a saved edit is live without a rebuild.
///
/// A missing file is not an error -- the embedded <see cref="BoardLibrary"/> default keeps fielding
/// every board (opening/exam, story boss, training) exactly as before; this overlay is only the editable
/// layer on top of it. A malformed file keeps the last good copy and reports the parse error to the
/// page instead of silently dropping every edit.
/// </summary>
public static class BattleRosters
{
    /// <summary>
    /// One unit of an overlay board, in the same shape as <see cref="OpeningBattleCast.Member"/> so a
    /// board can later be expressed wholly in the overlay. The per-member fields after Wave are live
    /// for the enemy side (the builders pass them into Member, including KnockbackImmune); Player/Owned/Pid
    /// and Wave are reserved for the full-board migration and stay inert today.
    /// </summary>
    public sealed record Enemy(
        int Role, int Level, int X, int Y, int Direction, int[] Kit, int[] Beats, int Wave,
        int StartDelay = 0, IReadOnlyDictionary<string, int>? Stats = null, int[]? OpeningStatus = null,
        IReadOnlyDictionary<int, int>? SpellTarry = null, int Seat = -1,
        bool Player = false, bool Owned = false, int Pid = 0, bool KnockbackImmune = false);

    /// <summary>
    /// A fixed player-side tile for one 布阵 order (0..3). A board carrying this list fields the
    /// account's own party, but on the scripted tiles instead of its saved board-1 deployment.
    /// </summary>
    public sealed record PartyPlacement(int Order, int X, int Y, int Direction);

    /// <summary>
    /// One overlay board. The board-level fields after Enemies are stored/validated for the full-board
    /// schema; the enemy builder still takes reward/levels from its caller, so they do not yet steer a
    /// fight. Source/UpdatedAt are the provenance label reserved for the single-editing-surface phase.
    /// PartyDelays/PartyKits carry the dynamic-party policies the filmed overrides (1002-1006) and the
    /// story template author by design pid; the live party is still the account's, these only shape it.
    /// </summary>
    public sealed record Roster(
        string Key, int MobGroup, int Scene, int Level, Enemy[] Enemies,
        string Reward = "", bool AtBonus = true,
        IReadOnlyDictionary<int, int>? Levels = null, IReadOnlyDictionary<int, int>? Scrafts = null,
        IReadOnlyDictionary<int, int[]>? Crafts = null, string Source = "", string UpdatedAt = "",
        IReadOnlyDictionary<int, int>? PartyDelays = null, IReadOnlyDictionary<int, int[]>? PartyKits = null,
        IReadOnlyList<PartyPlacement>? Party = null,
        IReadOnlyList<int>? AtBonusPool = null,
        StageRules? Rules = null);

    /// <summary>The JSON shape, snake_case because that is what the page writes.</summary>
    public sealed class Entry
    {
        public int MobGroup { get; set; }
        public int Scene { get; set; }
        public int Level { get; set; }
        public List<EnemyEntry> Enemies { get; set; } = [];
        public string Reward { get; set; } = "";
        public bool AtBonus { get; set; } = true;
        public Dictionary<int, int> Levels { get; set; } = new();
        public Dictionary<int, int> Scrafts { get; set; } = new();
        public Dictionary<int, int[]> Crafts { get; set; } = new();
        public string Source { get; set; } = "";
        public string UpdatedAt { get; set; } = "";
        public Dictionary<int, int> PartyDelays { get; set; } = new();
        public Dictionary<int, int[]> PartyKits { get; set; } = new();
        public List<PartyEntry> Party { get; set; } = [];
        // The at_bonus rows this board may show on its turn strip. Empty = the server's weighted
        // default pool; a non-empty list rolls the opening window and every later slot from these
        // rows only (the 三章 training boards carry 【技力值回复】, i.e. CP rows 7/8).
        public List<int> AtBonusPool { get; set; } = [];
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public StageRules? Rules { get; set; }
    }

    public sealed class PartyEntry
    {
        public int Order { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Direction { get; set; }
    }

    public sealed class EnemyEntry
    {
        public int Role { get; set; }
        public int? Level { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Direction { get; set; } = 1;
        public int[] Kit { get; set; } = [];
        public int[] Beats { get; set; } = [];
        // Reserved: the engine fields a single wave (now_wave/max_wave/has_next stay 1/1/false), so a
        // unit's wave is stored but does not yet schedule reinforcements.
        public int Wave { get; set; } = 1;
        public int StartDelay { get; set; }
        public Dictionary<string, int> Stats { get; set; } = new();
        public int[] OpeningStatus { get; set; } = [];
        public Dictionary<int, int> SpellTarry { get; set; } = new();
        public int Seat { get; set; } = -1;
        public bool Player { get; set; }
        public bool Owned { get; set; }
        public int Pid { get; set; }
        public bool KnockbackImmune { get; set; }
    }

    public sealed class Document
    {
        public int Version { get; set; } = 1;
        public Dictionary<string, Entry> Boards { get; set; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static string _path = "";
    private static ILogger? _logger;
    private static long _stamp = -1;
    private static Dictionary<string, Roster> _rosters = new(StringComparer.Ordinal);
    private static string? _lastError;

    /// <summary>The file the page reads and writes; empty disables the overlay.</summary>
    public static string Path => _path;

    public static string? LastError
    {
        get { lock (Gate) { EnsureFresh(); return _lastError; } }
    }

    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _stamp = -1;
            _rosters = new Dictionary<string, Roster>(StringComparer.Ordinal);
            _lastError = null;
        }
    }

    /// <summary>The authored roster for a key such as <c>training:1002</c> or <c>story:60103</c>.</summary>
    public static Roster? For(string key)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _rosters.GetValueOrDefault(key);
        }
    }

    public static IReadOnlyList<Roster> All
    {
        get
        {
            lock (Gate)
            {
                EnsureFresh();
                return _rosters.Values.OrderBy(roster => roster.Key, StringComparer.Ordinal).ToArray();
            }
        }
    }

    /// <summary>Whether any overlay names this group/scene, used by the fallback battle hand-off scan.</summary>
    public static bool HasForScene(int mobGroup, int scene)
    {
        lock (Gate)
        {
            EnsureFresh();
            return _rosters.Values.Any(roster => roster.MobGroup == mobGroup && roster.Scene == scene);
        }
    }

    /// <summary>Validate and persist one roster. Throws with a human-readable reason on bad input.</summary>
    public static Roster Save(string key, Entry entry)
    {
        var roster = Validate(key, entry);
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            document.Boards[key] = entry;
            WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
            return roster;
        }
    }

    public static bool Remove(string key)
    {
        lock (Gate)
        {
            var document = ReadDocumentOnDisk();
            var removed = document.Boards.Remove(key);
            if (removed) WriteDocumentOnDisk(document);
            _stamp = -1;
            EnsureFresh();
            return removed;
        }
    }

    /// <summary>Normalise one entry; public so the page can validate before it sends anything.</summary>
    public static Roster Validate(string key, Entry entry)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("roster key is empty");
        // A mode the server has no battle entry for yet (大乱斗/副本/征服) still gets to store its
        // roster; its stage row names no group or scene, so both stay zero. A half-named pair is an
        // error: the battle payload could not pick a board from it.
        if (entry.MobGroup < 0 || entry.Scene < 0 || (entry.MobGroup == 0) != (entry.Scene == 0))
            throw new InvalidOperationException(
                $"{key}: mob_group and scene must be both zero or both positive");
        if (entry.Level <= 0)
            throw new InvalidOperationException($"{key}: board level must be positive");
        if (entry.Enemies.Count == 0)
            throw new InvalidOperationException($"{key}: at least one enemy is required");
        if (!string.IsNullOrEmpty(entry.Reward))
            try { using var _ = JsonDocument.Parse(entry.Reward); }
            catch (JsonException error)
            {
                throw new InvalidOperationException($"{key}: reward is not JSON: {error.Message}");
            }

        var enemies = new List<Enemy>(entry.Enemies.Count);
        var tiles = new HashSet<(int X, int Y)>();
        foreach (var member in entry.Enemies)
        {
            if (!BattleTiming.HasRole(member.Role))
                throw new InvalidOperationException($"{key}: role {member.Role} is not in the exported battle tables");
            var level = member.Level ?? entry.Level;
            if (level <= 0)
                throw new InvalidOperationException($"{key}: role {member.Role} has level {level}");
            var side = BattleTiming.FootprintSide(member.Role);
            if (!BattleTiming.FootprintInside(member.Role, member.X, member.Y,
                    BattleBoards.Width, BattleBoards.Height))
                throw new InvalidOperationException(
                    $"{key}: role {member.Role} body ({side}x{side}) at ({member.X},{member.Y}) is " +
                    $"outside {BattleBoards.Width}x{BattleBoards.Height}");
            foreach (var (cellX, cellY) in BattleTiming.Footprint(member.Role, member.X, member.Y))
                if (!tiles.Add((cellX, cellY)))
                    throw new InvalidOperationException(
                        $"{key}: role {member.Role} body ({side}x{side}) overlaps another unit " +
                        $"at ({cellX},{cellY})");
            if (member.Wave <= 0)
                throw new InvalidOperationException($"{key}: role {member.Role} has wave {member.Wave}");
            if (member.StartDelay < 0)
                throw new InvalidOperationException($"{key}: role {member.Role} has start_delay {member.StartDelay}");
            foreach (var skill in member.Kit.Concat(member.Beats).Where(skill => skill != 0))
                if (BattleTiming.SkillOf(skill) is null)
                    throw new InvalidOperationException($"{key}: role {member.Role} names missing skill {skill}");
            var stats = member.Stats ?? new Dictionary<string, int>();
            foreach (var name in stats.Keys)
                if (!BattleTiming.CanAuthor(name))
                    throw new InvalidOperationException(
                        $"{key}: role {member.Role} authors stat '{name}', which a board cannot set");
            var openingStatus = member.OpeningStatus ?? [];
            foreach (var status in openingStatus)
                if (BattleTiming.StatusOf(status) is null)
                    throw new InvalidOperationException($"{key}: role {member.Role} names missing status {status}");
            var spellTarry = member.SpellTarry ?? new Dictionary<int, int>();
            foreach (var (element, percent) in spellTarry)
                if (element is < 0 or > 7 || percent <= 0)
                    throw new InvalidOperationException(
                        $"{key}: role {member.Role} has invalid spell_tarry {element}:{percent}");
            enemies.Add(new Enemy(member.Role, level, member.X, member.Y, member.Direction,
                member.Kit, member.Beats, member.Wave, member.StartDelay, stats, openingStatus,
                spellTarry, member.Seat, member.Player, member.Owned, member.Pid, member.KnockbackImmune));
        }
        foreach (var (pid, delay) in entry.PartyDelays)
            if (delay < 0)
                throw new InvalidOperationException($"{key}: party_delays pid {pid} has delay {delay}");
        foreach (var (role, kit) in entry.PartyKits)
            foreach (var skill in kit.Where(skill => skill > 0))
                if (BattleTiming.SkillOf(skill) is null)
                    throw new InvalidOperationException(
                        $"{key}: party_kits role {role} names missing skill {skill}");
        var party = new List<PartyPlacement>(entry.Party.Count);
        var partyOrders = new HashSet<int>();
        var partyCells = new HashSet<(int X, int Y)>();
        foreach (var placement in entry.Party)
        {
            if (placement.Order is < 0 or > 3)
                throw new InvalidOperationException(
                    $"{key}: party order {placement.Order} must be 0..3");
            if (placement.X < 0 || placement.X >= BattleBoards.Width ||
                placement.Y < 0 || placement.Y >= BattleBoards.Height)
                throw new InvalidOperationException(
                    $"{key}: party order {placement.Order} is outside " +
                    $"{BattleBoards.Width}x{BattleBoards.Height} at ({placement.X},{placement.Y})");
            if (placement.Direction is < 0 or > 8)
                throw new InvalidOperationException(
                    $"{key}: party order {placement.Order} has direction {placement.Direction}");
            if (!partyOrders.Add(placement.Order))
                throw new InvalidOperationException($"{key}: party order {placement.Order} repeats");
            if (!partyCells.Add((placement.X, placement.Y)))
                throw new InvalidOperationException(
                    $"{key}: two party members stand on ({placement.X},{placement.Y})");
            if (tiles.Contains((placement.X, placement.Y)))
                throw new InvalidOperationException(
                    $"{key}: party order {placement.Order} overlaps an enemy at " +
                    $"({placement.X},{placement.Y})");
            party.Add(new PartyPlacement(placement.Order, placement.X, placement.Y, placement.Direction));
        }
        foreach (var bonus in entry.AtBonusPool)
            if (BattleTiming.AtBonusOf(bonus) is null)
                throw new InvalidOperationException(
                    $"{key}: at_bonus_pool names row {bonus}, which the exported table does not carry");
        var rules = StageRules.Validate(key, entry.Rules);
        var atBonusPool = entry.AtBonusPool.Count > 0 ? entry.AtBonusPool.ToArray() : null;
        return new Roster(key, entry.MobGroup, entry.Scene, entry.Level, [.. enemies],
            entry.Reward, entry.AtBonus,
            entry.Levels, entry.Scrafts, entry.Crafts, entry.Source, entry.UpdatedAt,
            entry.PartyDelays, entry.PartyKits, party, atBonusPool, rules);
    }

    private static void EnsureFresh()
    {
        if (string.IsNullOrWhiteSpace(_path))
        {
            _rosters = new Dictionary<string, Roster>(StringComparer.Ordinal);
            _lastError = null;
            return;
        }

        var stamp = FileStamp(_path);
        if (stamp == _stamp) return;
        _stamp = stamp;

        if (!File.Exists(_path))
        {
            _rosters = new Dictionary<string, Roster>(StringComparer.Ordinal);
            _lastError = null;
            return;
        }

        try
        {
            var document = ReadDocumentOnDisk();
            var loaded = new Dictionary<string, Roster>(StringComparer.Ordinal);
            foreach (var (key, entry) in document.Boards)
                loaded[key] = Validate(key, entry);
            _rosters = loaded;
            _lastError = null;
            _logger?.LogInformation("battle rosters loaded: {Count} board(s) from {Path}",
                loaded.Count, _path);
        }
        catch (Exception error)
        {
            // Keep the last good copy: a half-written or hand-edited file must not disarm every
            // board that was working a moment ago. The page shows this string at the top.
            _lastError = error.Message;
            _logger?.LogWarning(error, "battle roster file {Path} could not be read; keeping {Count} board(s)",
                _path, _rosters.Count);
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

    private static Document ReadDocumentOnDisk()
    {
        if (string.IsNullOrWhiteSpace(_path) || !File.Exists(_path)) return new Document();
        var text = File.ReadAllText(_path);
        if (string.IsNullOrWhiteSpace(text)) return new Document();
        return JsonSerializer.Deserialize<Document>(text, Json) ?? new Document();
    }

    private static void WriteDocumentOnDisk(Document document)
    {
        if (string.IsNullOrWhiteSpace(_path))
            throw new InvalidOperationException("battle rosters are disabled (Battle:Rosters is empty)");
        var directory = System.IO.Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(document, Json));
        File.Move(temp, _path, overwrite: true);
    }
}
