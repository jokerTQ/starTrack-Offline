using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// The 特售商店 (special market). Its shelf is not in any client design table: PlayerMarket receives
/// the whole MarketShop JSON in the sync/refresh reply and UIMarketList draws exactly that. The
/// shipped client half is complete -- 272 sync, 273 refresh, 274 buy; replies 528/529/530 with
/// intargs [LeftTime] / [market] / [market, key, band] -- so this file owns the missing half: a
/// persistent shelf, the BC refresh ladder and the purchase.
///
/// The shelf has eight rows in three bands. Four were on both recorded CN shelves (CN13 14:47 and
/// CN56 0:25) and stay; the other four rotate one A, one B and two C rows. The first shelf is the
/// exact CN13 roll. Refresh prices are the client's own progressive_price rows indexed by the
/// remaining count, so a fresh shelf (10) costs 10 BC, then 20, 40 ... 300, and a shelf with no
/// refreshes left is refused. A ticket would replace the BC price in the panel, but system_define
/// names item 6, which the CN item table never ships, so the fallback is the only reachable path.
/// </summary>
public sealed partial class GameSession
{
    private const uint MarketSyncRequest = 272;
    private const uint MarketRefreshRequest = 273;
    private const uint MarketBuyRequest = 274;

    private const uint MarketSyncReply = 528;
    private const uint MarketRefreshReply = 529;
    private const uint MarketBuyReply = 530;
    private const uint MarketErrorReply = 65535;

    /// <summary>RoleMarketRpcErrno.CooldownNotOver, the one errno the panel prints a message for.</summary>
    private const int MarketCooldown = 141;

    /// <summary>The three auto-refresh hours (09:00/18:00/00:00), independent of host timezone.</summary>
    private static readonly int[] MarketHours = [.. MarketTables.AutoRefreshHours];

    public IReadOnlyList<SyncChannels.Reply> HandleMarketRequest(RpcMessage rpc) =>
        HandleMarketRequest(rpc, ServerClock.Now);

    /// <summary>Test seam: the auto-refresh boundary has to be steerable without waiting for a clock.</summary>
    internal IReadOnlyList<SyncChannels.Reply> HandleMarketRequest(RpcMessage rpc, DateTime now)
    {
        lock (_progress)
        {
            var shelf = EnsureMarket(now);
            // 武斗商店 only exists for accounts past 主线 106; before that the sync carries market 1
            // alone and any buy aimed at market 2 is refused like a stale shelf.
            var arena = ArenaUnlocked ? EnsureArena(DateTime.UtcNow) : null;
            return rpc.Cmd() switch
            {
                // Any special-market open satisfies the 9036 shop guide. The client bubble toggle
                // (_Dialog90361, AllPassed) never reports to the skip button, so missing this close
                // leaves 9036 Pending and hides the left quickbar via trigger 90369.
                MarketSyncRequest => [.. SyncMarket(shelf, arena, now), .. CompleteTutorialsOn("shop")],
                MarketRefreshRequest => rpc.Arg(1) == (uint)MarketTables.MarketId
                    ? RefreshMarket(shelf, now)
                    : MarketRefused(),
                MarketBuyRequest => rpc.UintArgs(1) is { Count: > 0 } buy && buy[0] == ArenaMarketId
                    ? (arena is null ? MarketRefused() : BuyFromArenaShop(rpc, arena))
                    : BuyFromMarket(rpc, shelf, now),
                _ => [],
            };
        }
    }

    private IReadOnlyList<SyncChannels.Reply> SyncMarket(MarketStore shelf, ArenaProgress? arena, DateTime now)
    {
        var payload = new Dictionary<uint, MarketShopWire>
        {
            [(uint)MarketTables.MarketId] = MarketWire(shelf),
        };
        // 武斗商店 (MarketType.Colosseum = 2): the whole sync replaces the client's MarketDatas,
        // so both shelves ride every sync once unlocked or opening one would drop the other.
        if (arena is not null) payload[ArenaMarketId] = ArenaShopWire(arena);
        return
        [
            new(RpcChannels.S2C_PlayerMarket, MarketSyncReply,
                IntArgs: [(uint)SecondsToNextBoundary(now)],
                Json: [JsonSerializer.Serialize(payload)]),
        ];
    }

    private const uint ArenaMarketId = 2u;

    /// <summary>
    /// 274 with market 2: the 武斗商店 prices in 武斗大会奖章 (currency 86) through real cost rows
    /// (159231-159335, currency [86] only), decrements the weekly row limit on the arena ledger and
    /// answers with the same 530 market buy frame market 1 uses.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyFromArenaShop(RpcMessage rpc, ArenaProgress arena)
    {
        if (!ArenaUnlocked) return MarketRefused();
        var args = rpc.UintArgs(1);
        if (args.Count < 4 || args[0] != ArenaMarketId || args[1] != (uint)ArenaShopVersion(arena))
            return MarketRefused();
        var band = (int)args[3];
        if (band is not (2 or 1 or 0)) return MarketRefused();
        var rows = arena.Shop.Where(row => row.Band == band).OrderBy(row => row.Index).ToList();
        var index = (int)args[2];
        if (index < 1 || index > rows.Count) return MarketRefused();
        var row = rows[index - 1];
        if (row.Limit <= 0) return MarketRefused();
        if (WalletBalance(ArenaMedalCurrency) < row.Cost) return MarketRefused();

        AddCurrency(ArenaMedalCurrency, -row.Cost);
        AddItem(row.Item, row.Count);
        row.Limit--;
        return
        [
            new(RpcChannels.S2C_PlayerMarket, MarketBuyReply,
                IntArgs: [ArenaMarketId, (uint)index, (uint)band]),
            .. ResourceReplies(),
        ];
    }

    private IReadOnlyList<SyncChannels.Reply> RefreshMarket(MarketStore shelf, DateTime now)
    {
        var price = MarketTables.RefreshPrice(shelf.RefreshCount);
        if (shelf.RefreshCount <= 0 || price <= 0 || _progress.Cash < price)
            return MarketRefused();

        AddCurrency(1, -price);
        shelf.RefreshCount--;
        Reroll(shelf);
        shelf.Version = ServerClock.EpochOf(now);
        PersistMarket(shelf);
        return
        [
            new(RpcChannels.S2C_PlayerMarket, MarketRefreshReply,
                IntArgs: [(uint)MarketTables.MarketId], Json: [ShopJson(shelf)]),
            .. ResourceReplies(),
        ];
    }

    private IReadOnlyList<SyncChannels.Reply> BuyFromMarket(
        RpcMessage rpc, MarketStore shelf, DateTime now)
    {
        var args = rpc.UintArgs(1);
        if (args.Count < 4 || args[0] != (uint)MarketTables.MarketId ||
            args[1] != (uint)shelf.Version)
            return MarketRefused();

        var band = (int)args[3];
        if (band is not (2 or 1 or 0)) return MarketRefused();
        var rows = shelf.Items.Where(item => item.Group == band).ToList();
        var index = (int)args[2];
        if (index < 1 || index > rows.Count) return MarketRefused();
        var row = rows[index - 1];
        if (row.Limit <= 0) return MarketRefused();
        if (MarketTables.CostFor(row.Cost) is not { } cost) return MarketRefused();

        var currencyCost = cost.Currencies.ToList();
        var itemCost = cost.Items.ToList();
        if (currencyCost.Any(pair => WalletBalance(pair.Id) < pair.Amount)) return MarketRefused();
        if (itemCost.Any(pair => _progress.Items.GetValueOrDefault(pair.Id) < pair.Amount))
            return MarketRefused();

        foreach (var (currency, amount) in currencyCost) AddCurrency(currency, -amount);
        foreach (var (item, amount) in itemCost) AddItem(item, -amount);
        AddItem(row.Item, row.Count);
        row.Limit--;
        PersistMarket(shelf);

        return
        [
            new(RpcChannels.S2C_PlayerMarket, MarketBuyReply,
                IntArgs: [(uint)MarketTables.MarketId, (uint)index, (uint)band]),
            .. ResourceReplies(),
        ];
    }

    private static IReadOnlyList<SyncChannels.Reply> MarketRefused() =>
        [new(RpcChannels.S2C_PlayerMarket, MarketErrorReply, IntArgs: [MarketCooldown])];

    /// <summary>
    /// A missing shelf is seeded with the CN13 roll; a shelf from an earlier boundary is rerolled and
    /// given its refresh budget back. Both changes are persisted here, so a login after 09:00 sees
    /// the new shelf even if the panel was never opened.
    /// </summary>
    private MarketStore EnsureMarket(DateTime now)
    {
        var shelf = LoadMarket();
        var cycle = CycleStart(now).ToString("yyyyMMddHH");
        if (shelf.Items.Count == 0)
        {
            shelf = NewShelf(MarketTables.Initial, cycle, ServerClock.EpochOf(now));
            PersistMarket(shelf);
        }
        else if (shelf.Cycle != cycle)
        {
            Reroll(shelf);
            shelf.RefreshCount = MarketTables.RefreshMax;
            shelf.Cycle = cycle;
            shelf.Version = ServerClock.EpochOf(now);
            PersistMarket(shelf);
        }
        return shelf;
    }

    private static MarketStore NewShelf(
        IEnumerable<MarketTables.Entry> entries, string cycle, int version) => new()
    {
        Version = version,
        RefreshCount = MarketTables.RefreshMax,
        Cycle = cycle,
        Items = [.. entries.Select(entry => new MarketItemStore
        {
            Group = entry.group,
            Item = entry.item,
            Count = entry.count,
            Cost = entry.cost,
            Limit = 1,
        })],
    };

    /// <summary>One A, one B and two C rows from the rotating pools, then the four fixed rows.</summary>
    private static void Reroll(MarketStore shelf)
    {
        var rotating = MarketTables.Rotating;
        var picks = new List<MarketTables.Entry>
        {
            PickOne(rotating.a),
            PickOne(rotating.b),
        };
        picks.AddRange(PickMany(rotating.c, 2));
        picks.AddRange(MarketTables.Always);

        shelf.Items.Clear();
        foreach (var entry in picks)
            shelf.Items.Add(new MarketItemStore
            {
                Group = entry.group,
                Item = entry.item,
                Count = entry.count,
                Cost = entry.cost,
                Limit = 1,
            });
    }

    private static MarketTables.Entry PickOne(IReadOnlyList<MarketTables.Entry> pool) =>
        pool[Random.Shared.Next(pool.Count)];

    private static IEnumerable<MarketTables.Entry> PickMany(
        IReadOnlyList<MarketTables.Entry> pool, int count)
    {
        var indices = Enumerable.Range(0, pool.Count).ToList();
        for (var i = 0; i < count && indices.Count > 0; i++)
        {
            var slot = Random.Shared.Next(indices.Count);
            yield return pool[indices[slot]];
            indices.RemoveAt(slot);
        }
    }

    /// <summary>
    /// The client reads the price as progressive_price[RefreshMax - refresh_count + 1], so the
    /// index into the exported ladder is RefreshMax - refresh_count.
    /// </summary>
    private static int SecondsToNextBoundary(DateTime now)
    {
        foreach (var hour in MarketHours.Order())
        {
            var candidate = now.Date.AddHours(hour);
            if (candidate > now) return (int)(candidate - now).TotalSeconds;
        }
        var next = now.Date.AddDays(1).AddHours(MarketHours.Min());
        return (int)(next - now).TotalSeconds;
    }

    private static DateTime CycleStart(DateTime now)
    {
        DateTime? start = null;
        foreach (var hour in MarketHours)
        {
            var candidate = now.Date.AddHours(hour);
            if (candidate <= now) start = candidate;
        }
        return start ?? now.Date.AddDays(-1).AddHours(MarketHours.Max());
    }

    private MarketStore LoadMarket()
    {
        if (string.IsNullOrEmpty(_progress.MarketState)) return new MarketStore();
        try
        {
            return JsonSerializer.Deserialize<MarketStore>(_progress.MarketState) ?? new MarketStore();
        }
        catch (JsonException)
        {
            return new MarketStore();
        }
    }

    private void PersistMarket(MarketStore shelf) =>
        _progress.MarketState = JsonSerializer.Serialize(shelf);

    private string ShopJson(MarketStore shelf) => JsonSerializer.Serialize(MarketWire(shelf));

    private static MarketShopWire MarketWire(MarketStore shelf) => new()
    {
        version = (uint)shelf.Version,
        refresh_count = shelf.RefreshCount,
        costitem = MarketTables.RefreshItem,
        m_Aitems = Band(shelf, 2),
        m_Bitems = Band(shelf, 1),
        m_Citems = Band(shelf, 0),
    };

    /// <summary>
    /// The client's three dictionaries are keyed 1..N and its buy request turns the selected index
    /// back into the same key, so the keys must stay contiguous and ordered the way the list is.
    /// </summary>
    private static Dictionary<uint, MarketItemWire> Band(MarketStore shelf, int group) =>
        shelf.Items.Where(item => item.Group == group)
            .Select((item, index) => (Key: (uint)(index + 1), Item: new MarketItemWire
            {
                buy_limit = item.Limit,
                cost_id = item.Cost,
                item_id = item.Item,
                item_cnt = item.Count,
            }))
            .ToDictionary(pair => pair.Key, pair => pair.Item);

    public sealed class MarketStore
    {
        public int Version { get; set; }
        public int RefreshCount { get; set; }
        public string Cycle { get; set; } = "";
        public List<MarketItemStore> Items { get; set; } = [];
    }

    public sealed class MarketItemStore
    {
        public int Group { get; set; }
        public int Item { get; set; }
        public int Count { get; set; }
        public int Cost { get; set; }
        public int Limit { get; set; }
    }

    public sealed class MarketShopWire
    {
        public uint version { get; init; }
        public int refresh_count { get; init; }
        public int costitem { get; init; }
        public Dictionary<uint, MarketItemWire> m_Aitems { get; init; } = [];
        public Dictionary<uint, MarketItemWire> m_Bitems { get; init; } = [];
        public Dictionary<uint, MarketItemWire> m_Citems { get; init; } = [];
    }

    public sealed class MarketItemWire
    {
        public int buy_limit { get; init; }
        public int cost_id { get; init; }
        public int item_id { get; init; }
        public int item_cnt { get; init; }
    }
}
