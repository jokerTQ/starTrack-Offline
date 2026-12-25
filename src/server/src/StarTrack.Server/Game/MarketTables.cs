using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The special store's server-side half. PlayerMarket receives its whole shelf in the 272/273 reply
/// -- the client has no design table for market products -- so this export is the roster, not a
/// mirror of one.
///
/// The shelf has eight slots in three client bands (m_Aitems / m_Bitems / m_Citems). Four rows were
/// on the shelf in both recorded CN rolls (CN13 14:47 and CN56 0:25) and stay there; the other four
/// rotate one A, one B and two C rows from the pools. The first shelf is the exact CN13 roll,
/// because that video was recorded at the same story point quest 156 opens.
///
/// Refresh prices are the client's own progressive_price rows: RefreshMax is the number of rows with
/// a non-zero MarketRefreshPrice, and row id RefreshMax - refresh_count + 1 prices the next refresh,
/// so a fresh shelf (count = RefreshMax) starts at row 1 = 10 BC. The refresh-ticket item is
/// system_define row market+5 = 6, an id the CN item table does not ship, which is why the panel
/// always falls back to the BC ladder.
/// </summary>
public static class MarketTables
{
    public const int MarketId = 1;

    /// <summary>R_DesignCostRow's sparse pair form, shared with the shop tables.</summary>
    public sealed class Cost
    {
        public int[][] currency { get; init; } = [];
        public int[][] items { get; init; } = [];

        public IEnumerable<(int Id, int Amount)> Currencies => Pairs(currency);
        public IEnumerable<(int Id, int Amount)> Items => Pairs(items);

        private static IEnumerable<(int, int)> Pairs(int[][] source) =>
            source.Where(pair => pair.Length >= 2 && pair[1] != 0)
                .Select(pair => (pair[0], pair[1]));
    }

    public sealed class Entry
    {
        /// <summary>2 = A band, 1 = B band, 0 = C band, matching MarketItem's dictionary.</summary>
        public int group { get; init; }
        public int item { get; init; }
        public int count { get; init; }
        public int cost { get; init; }
    }

    public sealed class RotatingPools
    {
        public List<Entry> a { get; init; } = [];
        public List<Entry> b { get; init; } = [];
        public List<Entry> c { get; init; } = [];
    }

    private sealed class Document
    {
        public int market { get; init; }
        public int refresh_max { get; init; }
        public int[] refresh_prices { get; init; } = [];
        public int refresh_item { get; init; }
        public int[] auto_refresh_hours { get; init; } = [];
        public List<Entry> initial { get; init; } = [];
        public List<Entry> always { get; init; } = [];
        public RotatingPools rotating { get; init; } = new();
        public Dictionary<int, Cost> costs { get; init; } = [];
    }

    private static readonly Document File = Load();

    public static IReadOnlyList<Entry> Initial => File.initial;
    public static IReadOnlyList<Entry> Always => File.always;
    public static RotatingPools Rotating => File.rotating;
    public static int RefreshMax => File.refresh_max;
    public static int RefreshItem => File.refresh_item;
    public static IReadOnlyList<int> AutoRefreshHours => File.auto_refresh_hours;
    public static IReadOnlyList<int> RefreshPrices => File.refresh_prices;

    /// <summary>The price of the next refresh while <paramref name="remaining"/> refreshes are left.</summary>
    public static int RefreshPrice(int remaining)
    {
        var index = RefreshMax - remaining;
        return index >= 0 && index < File.refresh_prices.Length ? File.refresh_prices[index] : 0;
    }

    public static Cost? CostFor(int costId) => File.costs.GetValueOrDefault(costId);

    private static Document Load()
    {
        var assembly = typeof(MarketTables).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.market.json")
            ?? throw new InvalidOperationException("Market design data is missing.");
        var file = JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Market design data is malformed.");
        if (file.market != MarketId || file.refresh_max <= 0 || file.refresh_prices.Length < file.refresh_max)
            throw new InvalidOperationException("Market design data is inconsistent.");
        return file;
    }
}
