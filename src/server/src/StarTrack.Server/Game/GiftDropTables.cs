using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The itemdrop pools named by giftbox type-4 slots in the server's gift data, exported by
/// <c>work/export_gift_drops.py</c>. A type-4 slot in a giftbox holds an itemdrop row id, not an
/// item id: the server used to treat that id as an item, so chapter 6-8 training clears paid blank
/// bag rows (pool 79/80/100001...) instead of their contents.
///
/// Rule (same model as <see cref="IdentifyTables"/> and AKATSUKI_REFERENCE §2.3):
/// - A giftbox pays every fixed type 1/2/3 slot; if it carries one or more type-4 slots, **one**
///   pool is picked uniformly and drawn <c>max(1, amount)</c> times.
/// - An itemdrop pool is a uniform draw over its slots; another type-4 slot recurses (depth <= 8).
/// - A star-stone pool picks one nested pool when present, and a direct slot always pays one stone
///   regardless of its amount column.
/// </summary>
public static class GiftDropTables
{
    public sealed class Slot
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    public sealed class Pool
    {
        public List<Slot> slots { get; init; } = [];
        public bool star { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, Pool> pools { get; init; } = [];
    }

    /// <summary>One paid slot, matching the giftbox type vocabulary: 1 currency, 2 item, 3 role.</summary>
    public sealed record Rolled(int Type, int Id, int Amount);

    private static readonly Dictionary<int, Pool> Pools = Load();

    /// <summary>
    /// Pool ids that the old giftbox path paid as item ids into chapter 6-8 training bags before
    /// type-4 slots were resolved. Login cleanup drops any such leftover blank-named stacks; none
    /// of these is a real item granted by another system.
    /// </summary>
    private static readonly int[] LegacyTrainingPoolIds =
        [79, 80, 100001, 100002, 100003, 100011, 100012, 100013];

    public static Pool? PoolOf(int poolId) => Pools.GetValueOrDefault(poolId);

    /// <summary>Remove the pool-id stacks a pre-fix training clear left in the account's bags.</summary>
    public static void RemoveLegacyPoolItems(PlayerProgress progress)
    {
        foreach (var poolId in LegacyTrainingPoolIds)
        {
            progress.Items.Remove(poolId);
            progress.StorageItems.Remove(poolId);
        }
    }

    /// <summary>Roll one giftbox's type-4 slots as one box opening.</summary>
    public static IReadOnlyList<Rolled> RollBox(IReadOnlyList<(int PoolId, int Times)> pools, Random random)
    {
        if (pools.Count == 0) return [];
        var payout = new List<Rolled>();
        var pick = pools[random.Next(pools.Count)];
        for (var draw = 0; draw < Math.Max(1, pick.Times); draw++)
            RollPool(pick.PoolId, payout, random, 0);
        return payout;
    }

    /// <summary>One itemdrop draw, exposed for tests and single-pool diagnostics.</summary>
    public static IReadOnlyList<Rolled> RollPool(int poolId, Random random)
    {
        var payout = new List<Rolled>();
        RollPool(poolId, payout, random, 0);
        return payout;
    }

    private static void RollPool(int poolId, List<Rolled> payout, Random random, int depth)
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
        if (slot.type is 1 or 2 or 3 && slot.id > 0 && slot.amount > 0)
            payout.Add(new Rolled(slot.type, slot.id, slot.amount));
    }

    private static void RollStar(Pool pool, List<Rolled> payout, Random random, int depth)
    {
        var nested = pool.slots.Where(slot => slot.type == 4).ToList();
        if (nested.Count > 0)
        {
            RollPool(nested[random.Next(nested.Count)].id, payout, random, depth + 1);
            return;
        }
        var direct = pool.slots.Where(slot => slot.type == 2 && slot.id > 0).ToList();
        if (direct.Count == 0) return;
        payout.Add(new Rolled(2, direct[random.Next(direct.Count)].id, 1));
    }

    private static Dictionary<int, Pool> Load()
    {
        using var stream = typeof(GiftDropTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.gift-drop-pools.json")
            ?? throw new InvalidOperationException("gift-drop-pools.json is not embedded");
        var document = JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("gift-drop-pools.json is empty");
        return document.pools;
    }
}
