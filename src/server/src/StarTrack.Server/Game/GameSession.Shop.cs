using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The shop channel: opening a store, buying normal products and selling sepith.
///
/// The client draws the product list from its own design rows and only takes two things from the
/// server: the sold count of every limited row (OpenShop 512) and the per-product quantities after
/// a purchase (BuyItem 513), which it subtracts locally. Currency and item changes therefore have to
/// travel as the ordinary resource pushes -- a 513 alone moves no money on the client.
///
/// UseApItem (263) spends one of the four 行动力回复 items panel_aprecharge lists (19995..19998,
/// +5/+10/+25/+50 AP) using ApItemTables; the bag stack goes down by the items actually used, the
/// AP pool is banked and grown through the ordinary Energy update, and the backpack push refreshes
/// the panel's item rows. When the request asks for more items than the AP cap (cap_max 9999) can
/// absorb, only the items needed to reach it are taken -- the rest stay in the bag -- and the reply
/// carries Message 1 (ShopRpcMessage.ModifyAmount), which is what makes PanelAp show text 75
/// 「补充达AP总数上限，未使用到的行动力回复已归还。」.
///
/// BuyApTimes (264) and BuyAp (262) are the 游击士币购买行动力 option (UISpendOption, item 19999
/// 行动力回复 V = +100 AP from trigger 999). The client prices the next purchase as
/// GetApPrice(BuyApTimes); the server keeps today's count on <see cref="PlayerProgress.ApBuy"/>
/// under the same 06:00 cycle as the other daily ledgers and answers BuyApTimes = Bought + 1, so
/// the panel walks ApItemTables' CN ladder 50 → 150 → 200 → 250 → … → 800 and resets each day.
/// BuyAp charges that price in 游击士币 (currency 1), grants +100 AP through ApplyEnergy and pushes
/// the next BuyApTimes so the panel re-prices itself. A full pool (ap >= cap_max 9999) answers
/// Message 1 (ShopRpcMessage.ModifyAmount), which makes PanelAp show text 76 「补充达AP总数上限，
/// 不能购买行动力。」; any other success answers 0, which PlayerShop prints as 100020035
/// 「已购入指定的物品」. SellItem / CombineQuartz / QuickBuy have no sender in the client (or no
/// model here), so they stay unanswered.
/// </summary>
public sealed partial class GameSession
{
    private const uint ShopOpenReply = 512;
    private const uint ShopBuyReply = 513;
    private const uint ShopSellSepithReply = 515;
    private const uint ShopBuyApReply = 518;
    private const uint ShopUseApItemReply = 519;
    private const uint ShopBuyApTimesReply = 520;
    private const uint ShopErrorReply = 65535;

    /// <summary>CurrencyType.Cash: 游击士币, the currency BuyAp charges.</summary>
    private const int ShopCashCurrency = 1;

    private const int ShopOpenError = 1;
    private const int ShopBuyError = 2;
    private const int ShopSellSepithError = 4;
    private const int ShopUseApItemError = 7;

    /// <summary>ShopRpcMessage.ModifyAmount: PanelAp shows the partial-fill notice only for this.</summary>
    private const uint ShopApModifyAmount = 1;

    // RpcUtil.ArrayElmMax: neither request array can carry more lines than this.
    private const int ShopMaxLines = 32;

    public IReadOnlyList<SyncChannels.Reply> HandleShopRequest(RpcMessage rpc) =>
        HandleShopRequest(rpc, DateTime.UtcNow);

    internal IReadOnlyList<SyncChannels.Reply> HandleShopRequest(RpcMessage rpc, DateTime utcNow)
    {
        lock (_progress)
        {
            return rpc.Cmd() switch
            {
                256 => OpenShopWithTutorialClosed((int)rpc.Arg(1)),
                257 => BuyShopItems(rpc),
                259 => SellSepith(rpc),
                262 => BuyAp(utcNow),
                263 => UseApItem(rpc),
                264 => [BuyApTimesReply(utcNow)],
                _ => [],
            };
        }
    }

    /// <summary>
    /// OpenShopReq. The client asks for the shop id and expects the sold count of every limited row;
    /// unlimited rows are never counted down and can be omitted. intargs[1] = 1 is the last-page
    /// marker: a zero there makes the client buffer the fragment and wait for another reply.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> OpenShop(int shopId)
    {
        if (!ShopTables.HasShop(shopId)) return [ShopRefused(ShopOpenError)];

        var sold = new Dictionary<int, int>();
        foreach (var product in ShopTables.ProductsFor(shopId))
            if (product.IsLimited && _progress.ShopSold.TryGetValue(product.id, out var count) && count > 0)
                sold[product.id] = count;

        return
        [
            new(RpcChannels.S2C_PlayerShop, ShopOpenReply,
                IntArgs: [(uint)shopId, 1],
                Json: [JsonSerializer.Serialize(new { products = sold })]),
        ];
    }

    /// <summary>
    /// Opening any real shop panel also settles the 9036 shop guide. Restricting completion to one
    /// district marker's open-market row let 9036 stay Pending and hide the left quickbar; refused
    /// shop ids do not open a panel and so do not count.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> OpenShopWithTutorialClosed(int shopId)
    {
        var open = OpenShop(shopId);
        if (open.Count > 0 && open[0].Cmd == ShopOpenReply)
            return [.. open, .. CompleteTutorialsOn("shop")];
        return open;
    }

    /// <summary>
    /// BuyItemReq (257): uint32[1] names product rows, string[0] the quantity of each line.
    ///
    /// Validation is all-or-nothing: a cart that overdraws, exceeds the remaining stock or names a
    /// sepith-selling row moves nothing. Only a fully payable cart spends and delivers, and the
    /// client's own quantity adjustment happens off the echoed ids/amounts.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyShopItems(RpcMessage rpc)
    {
        var ids = rpc.UintArgs(1);
        var amounts = rpc.JsonArgs(0);
        if (ids.Count == 0 || ids.Count != amounts.Count || ids.Count > ShopMaxLines)
            return [ShopRefused(ShopBuyError)];

        var lines = new List<(ShopTables.Product Product, int Quantity, string Text)>();
        var quantities = new Dictionary<int, long>();
        foreach (var (id, text) in ids.Zip(amounts))
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) ||
                quantity <= 0)
                return [ShopRefused(ShopBuyError)];
            if (ShopTables.ProductFor((int)id) is not { product_type: ShopTables.ProductBuy } product)
                return [ShopRefused(ShopBuyError)];
            quantities[product.id] = quantities.GetValueOrDefault(product.id) + quantity;
            lines.Add((product, quantity, text));
        }

        var currencyCost = new Dictionary<int, long>();
        var itemCost = new Dictionary<int, long>();
        foreach (var (product, quantity, _) in lines)
        {
            foreach (var (type, amount) in product.cost.Currencies)
                Add(currencyCost, type, (long)amount * quantity);
            foreach (var (item, amount) in product.cost.Items)
                Add(itemCost, item, (long)amount * quantity);
        }

        foreach (var (productId, quantity) in quantities)
        {
            var product = ShopTables.ProductFor(productId)!;
            if (product.IsLimited &&
                _progress.ShopSold.GetValueOrDefault(productId) + quantity > product.amount)
                return [ShopRefused(ShopBuyError)];
        }
        foreach (var (currency, amount) in currencyCost)
            if (amount > int.MaxValue || WalletBalance(currency) < amount)
                return [ShopRefused(ShopBuyError)];
        foreach (var (item, amount) in itemCost)
            if (amount > int.MaxValue || _progress.Items.GetValueOrDefault(item) < amount)
                return [ShopRefused(ShopBuyError)];
        if (lines.Any(line => (long)line.Product.item_count * line.Quantity > int.MaxValue))
            return [ShopRefused(ShopBuyError)];

        foreach (var (currency, amount) in currencyCost) AddCurrency(currency, -(int)amount);
        foreach (var (item, amount) in itemCost) AddItem(item, -(int)amount);
        foreach (var (product, quantity, _) in lines)
            AddItem(product.item_id, product.item_count * quantity);
        foreach (var (productId, quantity) in quantities)
            if (ShopTables.ProductFor(productId) is { IsLimited: true })
                _progress.ShopSold[productId] =
                    (int)(_progress.ShopSold.GetValueOrDefault(productId) + quantity);

        return
        [
            new(RpcChannels.S2C_PlayerShop, ShopBuyReply,
                IntArgs: [.. ids], Json: [.. amounts]),
            .. ResourceReplies(),
        ];
    }

    /// <summary>
    /// SellSepithReq (259): the mirror of the sell panel. item_id is the sepith currency being sold
    /// and the cost row's Mira is what the player receives, already scaled by proportion in the
    /// export. The client only dispatches its "done" event; the balance moves arrive as pushes.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> SellSepith(RpcMessage rpc)
    {
        var ids = rpc.UintArgs(1);
        var amounts = rpc.JsonArgs(0);
        if (ids.Count == 0 || ids.Count != amounts.Count || ids.Count > ShopMaxLines)
            return [ShopRefused(ShopSellSepithError)];

        var sold = new Dictionary<int, long>();
        long mira = 0;
        foreach (var (id, text) in ids.Zip(amounts))
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) ||
                quantity <= 0)
                return [ShopRefused(ShopSellSepithError)];
            if (ShopTables.ProductFor((int)id) is not { product_type: ShopTables.ProductSellSepith } product)
                return [ShopRefused(ShopSellSepithError)];
            sold[product.item_id] = sold.GetValueOrDefault(product.item_id) + quantity;
            mira += UnitPrice(product, 16) * quantity;
        }

        if (mira > int.MaxValue ||
            sold.Any(pair => pair.Value > int.MaxValue ||
                             _progress.ExtraCurrencies.GetValueOrDefault(pair.Key) < pair.Value))
            return [ShopRefused(ShopSellSepithError)];

        foreach (var (currency, quantity) in sold) AddCurrency(currency, -(int)quantity);
        AddCurrency(16, (int)mira);

        return
        [
            new(RpcChannels.S2C_PlayerShop, ShopSellSepithReply),
            .. ResourceReplies(),
        ];
    }

    /// <summary>
    /// UseApItemReq (263): intargs = [itemId, count]. Only the self-consuming 行动力回复 items
    /// ApItemTables carries are accepted; count must be a positive int the bag can cover, and the
    /// pool must still sit below cap_max. The dialog is client-owned, so the only popup is the
    /// partial-fill notice carried by Message 1; AP and item counts travel as resource pushes.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UseApItem(RpcMessage rpc)
    {
        var args = rpc.UintArgs(1);
        if (args.Count != 2 || args[1] == 0 || args[1] > int.MaxValue ||
            ApItemTables.RowFor((int)args[0]) is not { Energy: > 0, Consume: > 0 } item)
            return [ShopRefused(ShopUseApItemError)];

        var count = (int)args[1];
        if (count > _progress.Items.GetValueOrDefault(item.Id))
            return [ShopRefused(ShopUseApItemError)];
        var cap = EnergyTables.ActionRow.ClampMax;
        var (ap, _) = ActionPool();
        if (ap >= cap) return [ShopRefused(ShopUseApItemError)];

        // Items past the ones that reach the total cap stay in the bag (text 75).
        var needed = (cap - ap + item.Energy - 1) / item.Energy;
        var used = Math.Min(count, needed);
        if (used <= 0) return [ShopRefused(ShopUseApItemError)];

        AddItem(item.Id, -used * item.Consume);
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerShop, ShopUseApItemReply,
                IntArgs: [used < count ? ShopApModifyAmount : 0u]),
        };
        ApplyEnergy(item.Energy * used, replies);
        replies.Add(BackpackReply());
        return replies;
    }

    /// <summary>
    /// The 行动力购买 ledger for the current 06:00 cycle. A new day starts the ladder over at row 1
    /// (50 游击士币) -- the same cycle key the other daily ledgers use; the client keeps no date of
    /// its own and takes the row id from BuyApTimes on every login.
    /// </summary>
    private ApBuyProgress EnsureApBuy(DateTime utcNow)
    {
        var state = _progress.ApBuy ??= new ApBuyProgress();
        var day = EarlyMainlineData.DailyCycleKey(utcNow);
        if (state.Day != day)
        {
            state.Day = day;
            state.Bought = 0;
        }
        return state;
    }

    /// <summary>
    /// BuyApTimesReq (264): no args. SyncUtil blocks the login sync on this op, and the panel feeds
    /// the answer straight into GetApPrice(BuyApTimes), so the value is the row id of the next
    /// purchase (1 after a fresh reset, Bought + 1 afterwards), not the count already bought.
    /// </summary>
    private SyncChannels.Reply BuyApTimesReply(DateTime utcNow)
    {
        var state = EnsureApBuy(utcNow);
        return new(RpcChannels.S2C_PlayerShop, ShopBuyApTimesReply,
            IntArgs: [(uint)(state.Bought + 1)]);
    }

    /// <summary>
    /// BuyApReq (262): no args (PlayerShop.SendBuyApCmd). The panel has already checked the balance
    /// against the ladder price before it shows the confirm dialog, but the server prices from its
    /// own ledger and repeats the balance check. A full pool answers Message 1 without charging or
    /// advancing the ladder. Success charges 游击士币, banks +100 AP and pushes the next BuyApTimes
    /// so the panel both refreshes and shows the following price.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyAp(DateTime utcNow)
    {
        var state = EnsureApBuy(utcNow);
        var cap = EnergyTables.ActionRow.ClampMax;
        var (ap, _) = ActionPool();
        if (ap >= cap)
            return
            [
                new(RpcChannels.S2C_PlayerShop, ShopBuyApReply,
                    IntArgs: [ShopApModifyAmount]),
            ];

        var price = ApItemTables.PurchasePrice(state.Bought + 1);
        if (_progress.Cash < price) return [ShopRefused(ShopBuyError)];

        state.Bought++;
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerShop, ShopBuyApReply, IntArgs: [0]),
        };
        ApplyEnergy(ApItemTables.PurchaseEnergy, replies);
        ApplyCurrency(ShopCashCurrency, -price, replies);
        replies.Add(new(RpcChannels.S2C_PlayerShop, ShopBuyApTimesReply,
            IntArgs: [(uint)(state.Bought + 1)]));
        return replies;
    }

    private static long UnitPrice(ShopTables.Product product, int currency) =>
        product.cost.Currencies.Where(pair => pair.Id == currency).Sum(pair => (long)pair.Amount);

    private static void Add(Dictionary<int, long> target, int id, long amount) =>
        target[id] = target.GetValueOrDefault(id) + amount;

    private static SyncChannels.Reply ShopRefused(int errno) =>
        new(RpcChannels.S2C_PlayerShop, ShopErrorReply, IntArgs: [(uint)errno]);
}
