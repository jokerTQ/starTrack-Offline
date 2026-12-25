using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The design half of the shops: which products a shop id serves, what each one costs and how many
/// the account may still buy.
///
/// The client builds its product list from its own copy of R_DesignShopRow and only asks the server
/// for the sold count of limited rows (PlayerShop.HandleOpenShopCmd subtracts that count from
/// Amount). The server therefore has to price the same rows the panel shows, which is why the export
/// carries the shop table itself rather than only the ids.
///
/// `cost` is the unit price: the cost row's amount already multiplied by the product's proportion.
/// export_shop.py refuses a row whose scaled amount is not integral, because the client does that
/// multiplication in float and Convert.ToInt32 it once -- an integral unit is the only shape both
/// sides round identically for every quantity.
///
/// Product type 1 pays `cost` and hands over `item_id` x `item_count`. Product type 2 is the
/// sell-sepith panel: `item_id` is the currency being sold and `cost.currency` is the Mira paid per
/// unit, the same columns read in the opposite direction.
/// </summary>
public static class ShopTables
{
    public const int ProductBuy = 1;
    public const int ProductSellSepith = 2;

    /// <summary>R_DesignCostRow's sparse pair form; see <see cref="Cost"/> in EquipmentTables.</summary>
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

    public sealed class Product
    {
        public int id { get; init; }
        public int shop_id { get; init; }
        public int product_type { get; init; }
        public int item_type { get; init; }
        public int order { get; init; }
        public int item_id { get; init; }
        public int item_count { get; init; }

        /// <summary>Total stock; -1 is unlimited and the client never counts it down.</summary>
        public int amount { get; init; }

        public int proportion { get; init; }
        public Cost cost { get; init; } = new();

        /// <summary>Requests only carry the product id, so the row has to carry its own shop.</summary>
        public int ShopId => shop_id;

        public bool IsLimited => amount >= 0;
    }

    private sealed class Document
    {
        public Dictionary<int, List<Product>> shops { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, Product> ById = Files.shops.Values
        .SelectMany(products => products)
        .ToDictionary(product => product.id);

    public static bool HasShop(int shopId) => Files.shops.ContainsKey(shopId);

    public static IReadOnlyList<Product> ProductsFor(int shopId) =>
        Files.shops.TryGetValue(shopId, out var products) ? products : [];

    public static Product? ProductFor(int id) => ById.GetValueOrDefault(id);

    private static Document Load()
    {
        var assembly = typeof(ShopTables).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.shop.json")
            ?? throw new InvalidOperationException("Shop design data is missing.");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Shop design data is malformed.");
    }
}
