using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The rows of the [capacity, quantity, buyCapacityLimit, buyCapacity] array PlayerBackpack builds.
///
/// The array is positional and its row number is a BackpackType, while the bag keys of the payload's
/// *first* string are ClientBackpackType. SetBackpackInfo writes `num3 = i + 1` straight into
/// `_backpackInfo` and then casts that same number to (BackpackType) to choose the tab to refresh
/// (PlayerBackpack.cs:1587-1616), and the item side is filed by the client key -- whose storage alone
/// spans six keys (`IsStorage`, :1627-1636) and whose socketed quartz bag is key 8 against
/// BackpackType.Quartz = 5 (`IsEqQuartz`, :1805-1808). A client key written as a row number therefore
/// reports one bag's fill under another bag's name, and every full-bag gate reads the wrong row:
/// `IsBackpackFull(2)` is BackpackType.Storage -- what 归还, 解雇, 训练 and 进阶 all refuse on
/// (UIRoleReturn.cs:271 and :865, UIDisband.cs:92, UITraining.cs:291, UIAdvancing.cs:240) -- and the
/// 仓库↔背包 exchange refuses to move anything before it even opens its amount input
/// (UIPrepareInventory.cs:626-647).
///
/// The capacity is the server's own number: the client has no table for it, only this payload and the
/// buy-capacity answer, so a bag's fill and its limit are read from one place here.
/// </summary>
public static class BackpackRows
{
    /// <summary>BackpackType.Dungeon: the bag the plain item stacks live in.</summary>
    public const int Dungeon = 1;

    /// <summary>
    /// BackpackType.Storage: the warehouse's ordinary stacks plus the loose quartz cells that live in
    /// the same client bag. `IsStorage` folds both client keys into this row, so the exchange panel's
    /// capacity gate and the storage header read one count.
    /// </summary>
    public const int Storage = 2;

    /// <summary>BackpackType.Quartz: the cells still in a socket.</summary>
    public const int Quartz = 5;

    /// <summary>
    /// BackpackType.Remains: the row PanelIdentify's own bag fills. A remains-class stack counted
    /// against the dungeon row would let the 鉴定 panel's bag look full while it is not.
    /// </summary>
    public const int Remains = 6;

    /// <summary>
    /// BackpackType.Soul: the row the client's typed soul lookups read. FreeCoupon.GetAmount and
    /// RoleRecommendationUpdater ask GetItemCount(BackpackType.Soul, id), which only sees stacks
    /// pushed into client bag 9, so a soul item in the dungeon bag would count as zero there.
    /// </summary>
    public const int Soul = 7;

    /// <summary>The array is read positionally up to BackpackType.StarStone.</summary>
    public const int Count = 8;

    public const int Capacity = 100;

    /// <summary>
    /// The dungeon bag's paid ladder: +1 slot per 70 BC, up to 200 purchases (100 -> 300). The client
    /// renders the price and step itself; the server owns the cap it reads from buyCapacityLimit.
    /// </summary>
    public const int BackpackBuyLimit = 200;

    /// <summary>The warehouse's paid ladder: +5 slots per 70 BC, up to 120 purchases (100 -> 700).</summary>
    public const int StorageBuyLimit = 120;
    public const int StorageCapacityStep = 5;

    /// <summary>PlayerBackpack.Buy*Capacity's literal price, repeated here for the server gate.</summary>
    public const int CapacityBuyCost = 70;

    // work/export_item_bags.py: R_DesignItemRow.Class == ItemType.Soul.
    private static readonly HashSet<int> SoulItems = LoadSoulItems();

    public static bool IsSoulItem(int itemId) => SoulItems.Contains(itemId);

    /// <summary>How many slots one bag occupies. A stack is a slot, and so is a cell.</summary>
    public static int QuantityOf(PlayerProgress progress, int row) => row switch
    {
        Dungeon => progress.Items.Keys.Count(id => !IsSoulItem(id) && !IdentifyTables.IsRemains(id)),
        Storage => progress.StorageItems.Count + CellsIn(progress, OrbmentTables.LooseQuartzBag),
        Quartz => CellsIn(progress, OrbmentTables.SocketedQuartzBag),
        Remains => progress.Items.Keys.Count(IdentifyTables.IsRemains),
        Soul => progress.Items.Keys.Count(IsSoulItem),
        _ => 0,
    };

    /// <summary>The capacity the client paints for a bag: base plus the bag's paid expansions.</summary>
    public static int CapacityOf(PlayerProgress progress, int row) => row switch
    {
        Dungeon => Capacity + progress.BackpackBuys,
        Storage => Capacity + progress.StorageBuys * StorageCapacityStep,
        _ => Capacity,
    };

    /// <summary>The purchase count in the row's buyCapacityLimit slot; 0 for bags with no ladder.</summary>
    public static int BuyLimitOf(int row) => row switch
    {
        Dungeon => BackpackBuyLimit,
        Storage => StorageBuyLimit,
        _ => 0,
    };

    /// <summary>The purchase count in the row's buyCapacity slot.</summary>
    public static int BuysOf(PlayerProgress progress, int row) => row switch
    {
        Dungeon => progress.BackpackBuys,
        Storage => progress.StorageBuys,
        _ => 0,
    };

    /// <summary>PlayerBackpack.IsBackpackFull's own comparison, over the row that bag is given.</summary>
    public static bool IsFull(PlayerProgress progress, int row) =>
        QuantityOf(progress, row) >= CapacityOf(progress, row);

    private static int CellsIn(PlayerProgress progress, int bag) =>
        progress.QuartzCells.Values.Count(cell => cell.ItemId != 0 && cell.Bag == bag);

    private sealed class ItemBags
    {
        public List<int> soul { get; init; } = [];
    }

    private static HashSet<int> LoadSoulItems()
    {
        using var stream = typeof(BackpackRows).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.item-bags.json")
            ?? throw new InvalidOperationException("item-bags.json is not embedded");
        var document = JsonSerializer.Deserialize<ItemBags>(stream)
            ?? throw new InvalidOperationException("item-bags.json is empty");
        return document.soul.ToHashSet();
    }
}
