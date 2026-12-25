using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The shipped 行动力回复 items that <c>panel_aprecharge</c>'s UIItemOption children offer:
/// 19995 行动力回复 I (+5), 19996 II (+10), 19997 III (+25) and 19998 IV (+50).
///
/// The client reads an item's recovery value from its param1 trigger's ModifyEnergy action
/// (action 8193 -> a_energy_val) and sends Shop 263 UseApItem [itemId, count]. Those trigger rows
/// (995..998) also consume one of the same item (a_item -1) and require one in the bag (c_item >= 1),
/// which is exactly what the server repeats before it touches AP or the bag.
///
/// The same file carries the 游击士币购买 option (UISpendOption, item 19999 行动力回复 V, trigger 999
/// +100 AP with no self-consume): <see cref="PurchaseEnergy"/> is that +100 and
/// <see cref="PurchasePrice"/> walks the CN progressive_price AP ladder (50,150,...,800; the -1 tail
/// repeats 800). 19999 is not exported as a usable item and UseApItem refuses it.
/// </summary>
public static class ApItemTables
{
    public sealed class Row
    {
        public int id { get; init; }
        public int energy { get; init; }
        public int consume { get; init; }

        public int Id => id;
        public int Energy => energy;
        public int Consume => consume;
    }

    public sealed class PurchaseRow
    {
        public int item { get; init; }
        public int energy { get; init; }
        public List<int> prices { get; init; } = [];

        public int Item => item;
        public int Energy => energy;
        public IReadOnlyList<int> Prices => prices;
    }

    private sealed class Document
    {
        public List<Row> rows { get; init; } = [];
        public PurchaseRow purchase { get; init; } = new();
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, Row> ById = Files.rows.ToDictionary(row => row.id);

    public static Row? RowFor(int id) => ById.GetValueOrDefault(id);

    public static IReadOnlyCollection<Row> All => ById.Values;

    public static PurchaseRow Purchase => Files.purchase;

    public static int PurchaseEnergy => Files.purchase.energy;

    /// <summary>
    /// The BC price for the purchase the client's BuyApTimes names (1-based row id; the client sends
    /// Bought + 1). Past the last rung the ladder repeats its final price, which is what GetApPrice's
    /// _lastData fallback draws for the -1 tail and unknown ids.
    /// </summary>
    public static int PurchasePrice(int times)
    {
        var prices = Files.purchase.prices;
        if (prices.Count == 0) throw new InvalidOperationException("ap-items.json has no AP prices");
        var index = Math.Clamp(times, 1, prices.Count) - 1;
        return prices[index];
    }

    private static Document Load()
    {
        using var stream = typeof(ApItemTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.ap-items.json")
            ?? throw new InvalidOperationException("ap-items.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("ap-items.json is empty");
    }
}