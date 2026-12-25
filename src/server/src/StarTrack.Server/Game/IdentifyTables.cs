using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// What a 鉴定 opens: the reward model behind each identifying item, from work/export_identify.py.
///
/// The panel sends one argument-less request and expects every identifying stack in the bag to be
/// settled at once, so the server needs the whole tree per item id. The rule is not in the decompile;
/// it was reconstructed from the shipped tables and the one independent implementation that documents
/// it (Akatsuki_Offline_1.0, rewards.py):
///
/// - `param2 == 1` names a **giftbox**: every fixed slot (type 1 currency / 2 item / 3 role) is paid,
///   then **one** of its pools is picked and drawn `max(1, times)` times. giftbox 29116 lists one pool
///   per equipment tier -- one tier per box, not all three.
/// - `param2 == 0` names an **itemdrop**: a draw pool. One slot is picked uniformly and paid, and a
///   slot that points at another pool recurses. itemdrop 29117 holds the same item at x1/x2/x3, which
///   can only be alternatives -- paying all three would be x6.
/// - A **star-stone pool** (every slot type 2 with a class-16 item, or nested star-stone pools) is the
///   one special case: one nested pool is picked when there is one, and a direct slot always pays
///   **one** stone regardless of its amount column.
///
/// <see cref="ContainerFor"/> returning null is the "leave it" answer: an identifying item the export
/// could not resolve stays in the plain bag and is never consumed.
/// </summary>
public static class IdentifyTables
{
    public sealed class Slot
    {
        /// <summary>1 currency, 2 item, 3 role, 4 another pool.</summary>
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    public sealed class PoolRef
    {
        public int id { get; init; }
        public int times { get; init; }
    }

    public sealed class Container
    {
        /// <summary>"giftbox" (fixed slots plus one pool) or "itemdrop" (one draw).</summary>
        public string kind { get; init; } = "";
        public int giftbox { get; init; }
        public int pool { get; init; }
        public List<Slot> entries { get; init; } = [];
        public List<PoolRef> pools { get; init; } = [];
    }

    public sealed class Pool
    {
        public List<Slot> slots { get; init; } = [];
        public bool star { get; init; }
    }

    /// <summary>One container's pay-out, keyed the way the reply's three lists are.</summary>
    public sealed class Payout
    {
        public SortedDictionary<int, int> Items { get; } = [];
        public SortedDictionary<int, int> Currencies { get; } = [];
        public SortedDictionary<int, int> Roles { get; } = [];

        public void Add(int type, int id, int amount)
        {
            if (id <= 0 || amount <= 0) return;
            var target = type switch
            {
                1 => Currencies,
                2 => Items,
                3 => Roles,
                _ => null,
            };
            if (target is null) return;
            target[id] = target.GetValueOrDefault(id) + amount;
        }

        public void Merge(Payout other)
        {
            foreach (var (id, amount) in other.Currencies) Add(1, id, amount);
            foreach (var (id, amount) in other.Items) Add(2, id, amount);
            foreach (var (id, amount) in other.Roles) Add(3, id, amount);
        }
    }

    private sealed class Document
    {
        public Dictionary<int, Container> containers { get; init; } = [];
        public Dictionary<int, Pool> pools { get; init; } = [];
        public List<int> remains { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly HashSet<int> Remains = Files.remains.ToHashSet();

    public static Container? ContainerFor(int itemId) => Files.containers.GetValueOrDefault(itemId);

    public static Pool? PoolOf(int poolId) => Files.pools.GetValueOrDefault(poolId);

    /// <summary>
    /// ItemType.Remains (class 8), the class the client files under ClientBackpackType.Remains = 6.
    /// `PanelIdentify` lists exactly that bag, so a stack served under any other key never reaches it.
    /// Only containers the export could resolve are listed: one the server cannot settle would sit in
    /// the panel forever, keeping the 礼包鉴定 red dot on.
    /// </summary>
    public static bool IsRemains(int itemId) => Remains.Contains(itemId);

    /// <summary>The ids filed under the remains bag, for the data tests that check every one resolves.</summary>
    public static IReadOnlyCollection<int> RemainsIds => Remains;

    /// <summary>One container's contents. <paramref name="random"/> is the caller's, so tests can seed it.</summary>
    public static Payout Roll(Container container, Random random)
    {
        var payout = new Payout();
        if (container.kind == "giftbox")
        {
            foreach (var slot in container.entries) payout.Add(slot.type, slot.id, slot.amount);
            if (container.pools.Count > 0)
            {
                var pick = container.pools[random.Next(container.pools.Count)];
                for (var draw = 0; draw < Math.Max(1, pick.times); draw++)
                    RollPool(pick.id, payout, random, 0);
            }
            return payout;
        }
        RollPool(container.pool, payout, random, 0);
        return payout;
    }

    /// <summary>rewards.roll_itemdrop_into: one uniform slot, recursing through pool references.</summary>
    private static void RollPool(int poolId, Payout payout, Random random, int depth)
    {
        if (depth > 8) return;
        var pool = PoolOf(poolId);
        if (pool is null || pool.slots.Count == 0) return;
        if (pool.star)
        {
            RollStar(pool, payout, random, depth);
            return;
        }
        var slot = pool.slots[random.Next(pool.slots.Count)];
        if (slot.type == 4)
        {
            RollPool(slot.id, payout, random, depth + 1);
            return;
        }
        payout.Add(slot.type, slot.id, slot.amount);
    }

    /// <summary>
    /// rewards.roll_star_pool_into: a 星石 pool names tiers of stones, so one tier is picked and then
    /// one stone out of it -- and a stone always pays one, whatever its amount column says.
    /// </summary>
    private static void RollStar(Pool pool, Payout payout, Random random, int depth)
    {
        var nested = pool.slots.Where(slot => slot.type == 4).ToList();
        if (nested.Count > 0)
        {
            RollPool(nested[random.Next(nested.Count)].id, payout, random, depth + 1);
            return;
        }
        var direct = pool.slots.Where(slot => slot.type == 2).ToList();
        if (direct.Count == 0) return;
        payout.Add(2, direct[random.Next(direct.Count)].id, 1);
    }

    private static Document Load()
    {
        using var stream = typeof(IdentifyTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.identify.json")
            ?? throw new InvalidOperationException("identify.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("identify.json is empty");
    }
}
