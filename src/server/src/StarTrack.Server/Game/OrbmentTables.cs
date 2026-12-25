using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The design half of the orbment (导力器): which sockets a character has, what each one accepts and
/// what changing one costs.
///
/// The client ships the same rows and derives every number the UI displays off them -- EP per socket
/// (OrbmentUtil.GetSlotEp), the element totals, the craft list -- from the layout id we send it, so
/// nothing here recomputes those. What the server owns instead is the state and its rules, which are
/// the client's own tests read from the other side:
///
/// - Orbment.TestUnlockSlot walks the link rings and refuses a socket whose predecessor in the ring is
///   still locked, so the ring order is data, not a fixed 1..6 ladder.
/// - Orbment.TestInsertQuartz compares the socket's element type, the socket's rank against the
///   quartz's rank, and the quartz's group against every other socketed quartz.
/// - Quartz.TestUpgrade requires both an upgrade cost and a next-rank item on the quartz row, which is
///   what decides whether a promotion is possible at all.
/// - CostHandler reads eight currency and eight item slots out of the cost row and requires all of them
///   to be affordable at once.
///
/// Generate the data with work/export_orbment.py.
/// </summary>
public static class OrbmentTables
{
    /// <summary>The master socket. Orbment treats slot 0 as the master and slots 1..6 as the ring.</summary>
    public const int MasterSocket = 0;
    public const int SlotCount = 6;

    /// <summary>QuartzType: R_DesignQuartzRow.type, which the two insert tests compare against.</summary>
    public const int QuartzTypeMaster = 1;
    public const int QuartzTypeSlot = 2;

    /// <summary>ElementType.Void. A socket with it takes a quartz of any element.</summary>
    public const int ElementTypeVoid = 0;

    /// <summary>
    /// ClientBackpackType.Quartz and its server-side BackpackType twin. The two are not the same
    /// number and both are on the wire: the bag keys of the backpack payload and every socket
    /// reference use 8 (OrbmentUtil.GetQuartzByBackpackSlotId only ever looks there), while the insert
    /// and upgrade requests carry the transferred form, so a reply has to answer with 5.
    /// </summary>
    public const int SocketedQuartzBag = 8;
    public const int TransferredQuartzBag = 5;

    /// <summary>
    /// ClientBackpackType.StorageNormal and its BackpackType twin. OrbmentUtil.GetQuartzsByType -- the
    /// list the socket editor's inventory reads -- is fed for every bag PlayerBackpack.IsInBackpack
    /// admits, storage included, so a loose quartz can sit in storage. It must: UIStorage is the only
    /// sell panel, it reads storage bags alone, and every shipped quartz sale row pays item 501. The
    /// transferred number is what an insert or upgrade request carries for a cell there.
    /// </summary>
    public const int LooseQuartzBag = 3;
    public const int TransferredLooseQuartzBag = 2;

    /// <summary>R_DesignOrbmentRow, the six ring sockets plus the master of one layout.</summary>
    public sealed class Layout
    {
        public int default_master_quartz { get; init; }
        public int[][] links { get; init; } = [];
        public int[] slot_element_types { get; init; } = [];
        public int[] slot_default_ranks { get; init; } = [];
        public int[] slot_default_quartzs { get; init; } = [];
        public int[] slot_costs_on_unlock { get; init; } = [];
        public int[] slot_eps_on_unlock { get; init; } = [];
        public int[][] slot_costs_on_upgrade { get; init; } = [];
        public int[][] slot_eps_on_upgrade { get; init; } = [];

        /// <summary>R_DesignOrbmentRow.HasDefaultMasterQuartz.</summary>
        public bool HasDefaultMasterQuartz => default_master_quartz > 0;

        /// <summary>Orbment.IterateLinks: the rings that exist, in table order.</summary>
        public IEnumerable<int[]> Rings => links.Where(link => link.Length > 0);

        /// <summary>R_DesignOrbmentRow.GetSlotElementType: out of range reads as Void.</summary>
        public int SlotElementType(int slot) =>
            IsSlot(slot) ? slot_element_types[slot - 1] : ElementTypeVoid;

        public int SlotDefaultRank(int slot) => IsSlot(slot) ? slot_default_ranks[slot - 1] : 0;

        public bool HasSlotDefaultQuartz(int slot) => IsSlot(slot) && slot_default_quartzs[slot - 1] > 0;

        public int SlotDefaultQuartz(int slot) => IsSlot(slot) ? slot_default_quartzs[slot - 1] : 0;

        public int SlotCostOnUnlock(int slot) => slot_costs_on_unlock[slot - 1];

        /// <summary>R_DesignOrbmentRow.HasSlotCostOnUnlock, which is what GetSlotCostOnUnlock throws 48 on.</summary>
        public bool HasSlotCostOnUnlock(int slot) => IsSlot(slot) && slot_costs_on_unlock[slot - 1] > 0;

        /// <summary>R_DesignOrbmentRow.HasSlotCostOnUpgrade for the rank the socket currently holds.</summary>
        public bool HasSlotCostOnUpgrade(int slot, int rank) =>
            IsSlot(slot) && rank > 0 && rank <= slot_costs_on_upgrade[slot - 1].Length
            && slot_costs_on_upgrade[slot - 1][rank - 1] > 0;

        public int SlotCostOnUpgrade(int slot, int rank) => slot_costs_on_upgrade[slot - 1][rank - 1];

        /// <summary>R_DesignOrbmentRow.GetSlotMaxRank: the unlock itself plus one per upgrade cost.</summary>
        public int SlotMaxRank(int slot) => IsSlot(slot) ? slot_costs_on_upgrade[slot - 1].Length + 1 : 0;

        /// <summary>
        /// OrbmentUtil.GetSlotEp: the unlock EP plus one upgrade column per rank above the first.
        /// A rank of 0 -- the socket was never raised -- is worth nothing.
        /// </summary>
        public int SlotEp(int slot, int rank)
        {
            if (!IsSlot(slot) || rank <= 0) return 0;
            var total = slot_eps_on_unlock[slot - 1];
            for (var i = 2; i <= rank; i++)
                total += SlotEpOnUpgrade(slot, i - 1);
            return total;
        }

        private int SlotEpOnUpgrade(int slot, int rank)
        {
            var ladder = slot_eps_on_upgrade[slot - 1];
            return rank > 0 && rank <= ladder.Length ? ladder[rank - 1] : 0;
        }

        /// <summary>
        /// The socket whose unlocking gates this one: the entry before it in its ring, or none when it
        /// is the ring's first socket. FindIndex starts at 1, so index 0 -- the ring's master anchor --
        /// is never a predecessor.
        /// </summary>
        public int UnlockPredecessor(int slot)
        {
            foreach (var ring in Rings)
            {
                var index = Array.IndexOf(ring, slot, 1);
                if (index > 1) return ring[index - 1];
            }
            return 0;
        }

        private bool IsSlot(int slot) => slot is >= 1 and <= SlotCount;
    }

    /// <summary>R_DesignQuartzRow, narrowed to the columns a decision reads.</summary>
    public sealed class Quartz
    {
        public int type { get; init; }
        public int group { get; init; }
        public int rank { get; init; }
        public int cost_on_upgrade { get; init; }
        public int xp_on_upgrade { get; init; }
        public int rank_on_upgrade { get; init; }
        public int element_type { get; init; }

        /// <summary>GetAttrs' seven slots, same layout as an equipment row's six.</summary>
        public int[] attrs { get; init; } = [];
        public int[] value_types { get; init; } = [];
        public int[] init { get; init; } = [];
        public int[] grow { get; init; } = [];

        /// <summary>Quartz.GetAttrs(lv), one entry per non-empty slot.</summary>
        public IEnumerable<(int Attribute, int ValueType, int Value)> AttrsAt(int level)
        {
            for (var i = 0; i < attrs.Length && i < init.Length && i < grow.Length; i++)
            {
                if (attrs[i] <= 0) continue;
                var type = i < value_types.Length ? value_types[i] : 0;
                yield return (attrs[i], type, (int)MathF.Floor(init[i] + level * grow[i]));
            }
        }

        /// <summary>Quartz.XpCap. A socket quartz's row keeps 0, so only a master gates on xp.</summary>
        public int XpCap => xp_on_upgrade;

        /// <summary>R_DesignQuartzRow.HasGroup: 0 belongs to no exclusive family.</summary>
        public bool HasGroup => group != 0;

        public bool HasCostOnUpgrade => cost_on_upgrade > 0;

        /// <summary>R_DesignQuartzRow.HasRankOnUpgrade. Its value is the item a promotion turns into.</summary>
        public bool HasRankOnUpgrade => rank_on_upgrade > 0;
    }

    /// <summary>CostHandler's row: every non-zero pair it demands at once.</summary>
    public sealed class Cost
    {
        public int[] currency_types { get; init; } = [];
        public int[] currency_amounts { get; init; } = [];
        public int[] item_ids { get; init; } = [];
        public int[] item_amounts { get; init; } = [];

        public IEnumerable<(int Id, int Amount)> Currencies => Zip(currency_types, currency_amounts);
        public IEnumerable<(int Id, int Amount)> Items => Zip(item_ids, item_amounts);

        private static IEnumerable<(int, int)> Zip(int[] ids, int[] amounts) =>
            ids.Zip(amounts).Where(pair => pair.Second != 0)
                .Select(pair => (pair.First, pair.Second));
    }

    /// <summary>R_DesignItemRow's param1 and class, kept only for the three classes OrbmentUtil.IsQuartz admits.</summary>
    public sealed class ItemLink
    {
        public int quartz { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("class")]
        public int item_class { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, int> role_orbments { get; init; } = [];
        public Dictionary<int, Layout> orbments { get; init; } = [];
        public Dictionary<int, Quartz> quartz { get; init; } = [];
        public Dictionary<int, ItemLink> quartz_items { get; init; } = [];
        public Dictionary<int, Cost> costs { get; init; } = [];
    }

    private static readonly Document Files = Load();

    /// <summary>R_DesignRoleRow.Orbment: the layout a character uses, 0 when it names none.</summary>
    public static int OrbmentIdFor(int roleId) =>
        Files.role_orbments.TryGetValue(roleId, out var id) ? id : 0;

    public static Layout? LayoutForRole(int roleId) => LayoutFor(OrbmentIdFor(roleId));

    public static Layout? LayoutFor(int orbmentId) =>
        orbmentId != 0 && Files.orbments.TryGetValue(orbmentId, out var layout) ? layout : null;

    public static Quartz? QuartzFor(int quartzId) =>
        Files.quartz.TryGetValue(quartzId, out var quartz) ? quartz : null;

    /// <summary>
    /// The quartz row behind an item id -- OrbmentUtil.GetQuartzId off R_DesignItemRow.param1, and null
    /// for anything that is not a quartz item. This is the only door from a bag cell to a rule.
    /// </summary>
    public static Quartz? QuartzForItem(int itemId) =>
        Files.quartz_items.TryGetValue(itemId, out var link) ? QuartzFor(link.quartz) : null;

    public static Cost? CostFor(int costId) =>
        costId != 0 && Files.costs.TryGetValue(costId, out var cost) ? cost : null;

    private static Document Load()
    {
        var assembly = typeof(OrbmentTables).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.orbment.json")
            ?? throw new InvalidOperationException("Orbment design data is missing.");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Orbment design data is malformed.");
    }
}
