using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace StarTrack.Server.Game;

/// <summary>
/// The 无限之塔 tables: the one tower the CN client ships, the floors this server opens, the ladder a
/// key costs when the pool runs dry, and the two giftboxes a floor pays.
///
/// The floor list is entirely client-side -- the panel walks group rows in sort order and stops at
/// the first floor whose quest <c>QuestUtil.IsBrowsable</c> fails, so the server is never asked which
/// floor is next and must not say. What it does own is the three things the sync frame carries back
/// (the team per group, the 4096 key pool, the purchase count the price ladder indexes) plus the
/// fight a floor starts and the boxes it pays.
///
/// How many floors are open is therefore a server decision, and it is a data one: the embedded table
/// carries the first <c>--floors</c> rows of the official 120, and an operator overlay
/// (<c>Tower:Data</c>, re-read by file timestamp) can widen that without a rebuild. A floor past the
/// prefix has no row here, so <see cref="FloorOf"/> answers null and its quest is never seeded -- the
/// client draws it locked because the floor before it never completed.
///
/// The giftboxes travel with the same table because the client does not pay them: it reads the
/// first-clear box off the quest's own <c>trigger_on_reward</c> to draw the reward report, and the
/// sweep box off the row to draw the floor's reward list, but the payout is the server's. Their slots
/// keep type 4 (an <c>itemdrop</c> pool) verbatim -- that is the unidentified-weapon/armour ladder the
/// sweep boxes carry from floor 80 on.
/// </summary>
public static class EndlessTowerTables
{
    public sealed class Floor
    {
        public int id { get; init; }
        public int group { get; init; }
        public int sort { get; init; }
        public int quest { get; init; }
        public int costKey { get; init; }
        public int trigger { get; init; }
        public int mobGroup { get; init; }
        public int scene { get; init; }
        public int browseTrigger { get; init; }
        public int requiresQuest { get; init; }
        public List<int> stageAchvs { get; init; } = [];
        public int wipeOutGift { get; init; }
        public int firstReward { get; init; }
        public int unlockAchvSum { get; init; }
        public List<Reward> rewards { get; init; } = [];

        [JsonIgnore] public int Id => id;

        /// <summary>Which <c>endless_tower</c> group this floor belongs to -- one, for this movement.</summary>
        [JsonIgnore] public int Group => group;

        /// <summary>1..120 within the group; the panel's 第{0}层 label and its index into the group.</summary>
        [JsonIgnore] public int Sort => sort;

        /// <summary>The quest whose completion opens the next floor -- the client's only unlock rule.</summary>
        [JsonIgnore] public int Quest => quest;

        /// <summary>Keys one run drinks, of the pool the tower's cron row names.</summary>
        [JsonIgnore] public int CostKey => costKey;

        /// <summary>The <c>a_battle_enable</c> row the floor's fight is named after.</summary>
        [JsonIgnore] public int Trigger => trigger;

        [JsonIgnore] public int MobGroup => mobGroup;
        [JsonIgnore] public int Scene => scene;

        /// <summary>The quest this floor's browse row requires, 0 for the group's first floor.</summary>
        [JsonIgnore] public int RequiresQuest => requiresQuest;

        /// <summary>The three star achievements 扫荡 needs all of, and the only stars the floor pays.</summary>
        [JsonIgnore] public IReadOnlyList<int> StageAchvs => stageAchvs;

        /// <summary>The box a completed floor pays on a sweep, 0 meaning the floor cannot be swept.</summary>
        [JsonIgnore] public int WipeOutGift => wipeOutGift;

        /// <summary>The first-clear box, which the panel tests against the wallet cap before a run.</summary>
        [JsonIgnore] public int FirstReward => firstReward;

        /// <summary>Total-star gate. 0 on every shipped floor, which is why no star math lives here.</summary>
        [JsonIgnore] public int UnlockAchvSum => unlockAchvSum;

        /// <summary>
        /// The floor's listed prize, drawn on the card and paid on every clear. The three columns are
        /// <c>RewardReportItemType</c>, which is NOT the giftbox's 1/2/3: 0 Level, 1 Role, 2 Item,
        /// 3 Currency, 4 Energy. Every shipped floor is one currency row (米拉, id 16).
        /// </summary>
        [JsonIgnore] public IReadOnlyList<Reward> Rewards => rewards;
    }

    public sealed class Reward
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    /// <summary>One giftbox slot. Types 1 currency, 2 item, 3 role, 4 itemdrop pool (rolled once).</summary>
    public sealed class GiftSlot
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    private sealed class Gift
    {
        public int id { get; init; }
        public List<GiftSlot> slots { get; init; } = [];
    }

    private sealed class Entry
    {
        public int cronId { get; init; }
        public int group { get; init; }
        public int bg { get; init; }
        public string title { get; init; } = "";
        public int energyType { get; init; }
        public int progressiveId { get; init; }

        /// <summary>The cron row's own date slots, kept only so the unopened branch can name them.</summary>
        public List<string> openTime { get; init; } = [];
    }

    private sealed class Ladder
    {
        public int currency { get; init; }
        public List<int> prices { get; init; } = [];
        public int lastIndex { get; init; }
    }

    private sealed class Document
    {
        public Entry tower { get; init; } = new();
        public Ladder price { get; init; } = new();
        public List<Floor> floors { get; init; } = [];

        /// <summary>Box id (string, as the export keys it) to its slots in shipped order.</summary>
        public Dictionary<string, Gift> gifts { get; init; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private static Document _files = Embedded();
    private static string _path = "";
    private static ILogger? _logger;
    private static long _stamp = -1;
    private static string? _lastError;

    /// <summary>The overlay the running server re-reads; empty means the embedded table only.</summary>
    public static string Path => _path;

    /// <summary>The last overlay parse/validation error, or null. The page that wrote it shows this.</summary>
    public static string? LastError
    {
        get { lock (Gate) { EnsureFresh(); return _lastError; } }
    }

    /// <summary>
    /// Point the tower at an operator overlay. A file that does not parse (or names a floor without
    /// a box) keeps the last good table, exactly like the battle rosters: a half-written export must
    /// not empty the ladder of every account mid-session.
    /// </summary>
    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _stamp = -1;
            _files = Embedded();
            _lastError = null;
        }
    }

    /// <summary>The tower group the export ships; a sync frame that does not name it hides the tower.</summary>
    public static int Group => Current.tower.group;

    public static int CronId => Current.tower.cronId;

    public static string Title => Current.tower.title;

    /// <summary>Energy row holding the keys, from cron IntArgs[3] -- <c>PlayerEnergy.GetEnergy</c> reads
    /// 0 for an id it was never synced, which is how a missing row would look like an empty pool.</summary>
    public static int EnergyType => Current.tower.energyType;

    /// <summary><c>progressive_data</c> row the panel asks for before it prices a purchase.</summary>
    public static int ProgressiveId => Current.tower.progressiveId;

    public static IReadOnlyList<Floor> Floors => Current.floors;

    public static IReadOnlyList<Floor> GroupFloors(int group) =>
        Current.floors.Where(floor => floor.Group == group).OrderBy(floor => floor.Sort).ToList();

    public static bool HasGroup(int group) => Current.floors.Any(floor => floor.Group == group);

    public static Floor? FloorOf(int id) =>
        Current.floors.FirstOrDefault(floor => floor.Id == id);

    /// <summary>
    /// The floor an <c>a_battle_enable</c> id belongs to, or null. The tower's battle frame and its
    /// saved resume record name the trigger rather than the floor, so this is how a reconnect finds
    /// the board it has to rebuild.
    /// </summary>
    public static Floor? FloorOfTrigger(int trigger) =>
        trigger == 0 ? null : Current.floors.FirstOrDefault(floor => floor.Trigger == trigger);

    /// <summary>The wallet a key is bought from: 魔石, which <c>ConfirmBuyAP</c> reads the balance against.</summary>
    public static int PriceCurrency => Current.price.currency;

    /// <summary>
    /// Price of one key after <c>bought</c> purchases. <c>GetSequenceData</c> clamps every index past
    /// the row's last real slot down to it, and the shipped ladder is a single 50 -- so this is 50 for
    /// any count, and stays that way if a future ladder adds rungs.
    /// </summary>
    public static int KeyPrice(int bought) =>
        Current.price.prices[Math.Clamp(bought, 0, Current.price.lastIndex)];

    /// <summary>Whether the table carries this box at all. A floor naming an absent box pays nothing.</summary>
    public static bool HasGift(int box) =>
        Current.gifts.TryGetValue(box.ToString(System.Globalization.CultureInfo.InvariantCulture),
            out var gift) && gift.slots.Count > 0;

    /// <summary>
    /// One box's slots, ready for the shared gift payout (<see cref="GameSession.RollGift"/>). A box
    /// the table does not carry is empty rather than an exception: the caller only pays boxes its own
    /// floor row named, and validation already refused a table where those disagree.
    /// </summary>
    public static IReadOnlyList<(int Type, int Id, int Amount)> GiftSlots(int box) =>
        Current.gifts.TryGetValue(box.ToString(System.Globalization.CultureInfo.InvariantCulture),
            out var gift)
            ? gift.slots.Select(slot => (slot.type, slot.id, slot.amount)).ToList()
            : [];

    private static Document Current
    {
        get { lock (Gate) { EnsureFresh(); return _files; } }
    }

    private static Document Embedded()
    {
        using var stream = typeof(EndlessTowerTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.endless-tower.json")
            ?? throw new InvalidOperationException("endless-tower.json is not embedded");
        var document = JsonSerializer.Deserialize<Document>(stream, Json)
            ?? throw new InvalidOperationException("endless-tower.json is empty");
        Validate(document, "embedded endless-tower.json");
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
            // The overlay was deleted: fall back to the embedded table rather than keeping floors the
            // operator just removed.
            _files = Embedded();
            _lastError = null;
            _logger?.LogInformation("endless tower overlay {Path} is gone; using the embedded table",
                _path);
            return;
        }
        try
        {
            var document = JsonSerializer.Deserialize<Document>(File.ReadAllText(_path), Json)
                ?? throw new InvalidOperationException("endless-tower.json is empty");
            Validate(document, _path);
            _files = document;
            _lastError = null;
            _logger?.LogInformation("endless tower table loaded: {Floors} floor(s) from {Path}",
                document.floors.Count, _path);
        }
        catch (Exception error) when (error is IOException or JsonException or InvalidOperationException)
        {
            _lastError = error.Message;
            _logger?.LogWarning(error,
                "endless tower overlay {Path} could not be read; keeping {Floors} floor(s)",
                _path, _files.floors.Count);
        }
    }

    /// <summary>
    /// The invariants the rest of the server reads without checking: a floor needs an id, a quest, a
    /// sort and a group, and every box it pays has to be in the same document or a clear would pay
    /// nothing at all.
    /// </summary>
    private static void Validate(Document document, string source)
    {
        if (document.floors.Count == 0)
            throw new InvalidOperationException($"{source}: no floors");
        var ids = new HashSet<int>();
        var sorts = new HashSet<(int Group, int Sort)>();
        foreach (var floor in document.floors)
        {
            if (floor.id <= 0 || floor.quest <= 0 || floor.sort <= 0)
                throw new InvalidOperationException(
                    $"{source}: floor id/sort/quest must be positive ({floor.id}/{floor.sort}/{floor.quest})");
            if (!ids.Add(floor.id))
                throw new InvalidOperationException($"{source}: floor {floor.id} repeats");
            if (!sorts.Add((floor.group, floor.sort)))
                throw new InvalidOperationException(
                    $"{source}: group {floor.group} has two floors at sort {floor.sort}");
            foreach (var box in new[] { floor.firstReward, floor.wipeOutGift })
            {
                if (box == 0) continue;
                if (!document.gifts.TryGetValue(box.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        out var gift) || gift.slots.Count == 0)
                    throw new InvalidOperationException(
                        $"{source}: floor {floor.id} pays giftbox {box}, which the table does not carry");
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