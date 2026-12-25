using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The design half of equipment (装备): what may be worn where, what an upgrade step costs and what a
/// sale pays.
///
/// The client ships the same rows and derives every number it displays from them -- an innate weapon's
/// attrs come from EquipmentForm.GetEquipmentAttrs(level), a worn item's from EquipmentItem.GetAttrs()
/// -- so nothing here recomputes those. The server owns the state and the gates:
///
/// - RoleData.GetEquipmentItem keys worn gear by EquipmentItemType, and RoleData.SetRoleFormula adds a
///   worn weapon or armor at 0.7x unless it matches the character's master type. That is a display
///   rule; what the server has to refuse is an item that is not the slot it claims, a character the
///   account does not own, and gear dedicated to another role group (RoleData.IsDedicated).
/// - RoleData.GetEquipUpgrade builds an upgrade id as equipment.EquipUpgrade + equipmentLv; the row it
///   points at is the whole ladder. UIEquipmentAutoUpgradeCost at level 9 reads the next equipment
///   row's UpgradeRarityRequirement and refuses the tier change when the character is below it, so
///   the next tier is part of the same ladder.
/// - UIStorage.CanSell admits class != 1 with either Sell or SellCost set; Sell pays Mira and
///   SellCost names the item pair (every shipped sale row is quartz -> item 501).
/// - UpgradeHandler reads eight currency and eight item slots out of a cost row and requires all of
///   them at once.
/// - UITransmute.Recreate requires a max-level item whose enhanced row names a SyntheticBox,
///   consumes a counted multiset of material groups (SyntheticRequirement) and charges the whole
///   SyntheticPrice row. The box is a R_DesignItemDropRow: a direct type 2 leaf is the one result,
///   while type 4 entries are variant groups the client ignores and the official server rolls
///   between. The export flattens that tree so the server never reads a drop row itself.
///
/// Generate the data with work/export_equipment.py. Every exported ladder row is unconditional and
/// priced by its own id; the exporter asserts that, so the payload carries the id set alone.
/// </summary>
public static class EquipmentTables
{
    /// <summary>EquipmentType. Only these two are upgraded by command 35.</summary>
    public const int TypeWeapon = 0;
    public const int TypeArmor = 1;
    public const int TypeCount = 2;

    /// <summary>EquipmentItemType, which is also the key of RoleData.equipmentItem.</summary>
    public const int SlotWeapon = 1;
    public const int SlotArmor = 2;
    public const int SlotBoots = 3;
    public const int SlotJewelry = 4;
    public const int SlotCount = 4;

    /// <summary>IsEquipmentLvMax: the ninth upgrade turns the row into its NextEquipId at level 0.</summary>
    public const int MaxLevel = 9;

    /// <summary>
    /// R_DesignItemRow's wearable classes and the slot each one fills. The client's bag sorting uses
    /// the same mapping (PlayerBackpack.GetItemEqType); class 4 is jewelry even though its equipment
    /// row shares mainType 2 with armor.
    /// </summary>
    public static int SlotOfClass(int itemClass) => itemClass switch
    {
        12 => SlotWeapon,
        13 => SlotArmor,
        14 => SlotBoots,
        4 => SlotJewelry,
        _ => 0,
    };

    /// <summary>BackpackType.Dungeon, the transferred form a wear request carries.</summary>
    public const int TransferredDungeonBag = 1;

    /// <summary>BackpackType.Storage, the transferred form UIStorage's sell request carries.</summary>
    public const int TransferredStorageBag = 2;

    /// <summary>
    /// ClientBackpackType.DungeonNormal, the key a bag slot is served under. The two are different
    /// numbers on the two sides of the wire; BackpackReq answers with the client bag while the
    /// request names the transferred one.
    /// </summary>
    public const int DungeonBag = 2;

    /// <summary>
    /// ClientBackpackType.Soul. Soul-class stacks have to arrive in this bag because the client's
    /// typed count (BackpackType.Soul) is filed by the client bag number; see BackpackRows.Soul.
    /// </summary>
    public const int SoulBag = 9;

    /// <summary>
    /// ClientBackpackType.Remains, where ItemType.Remains stacks are served. PanelIdentify lists
    /// PlayerBackpack.EqRemainsList -- every stack it received under this key -- so a reward box
    /// sitting in the dungeon bag would never be offered for 鉴定 (CN03 12:09).
    /// </summary>
    public const int RemainsBag = 6;

    /// <summary>
    /// Plain item slots start here so they can never collide with a quartz cell's sid. QuartzCell ids
    /// are dense 1..n and interleave with the inventory, while a item stack's slot is derived from its
    /// order in the sorted item map.
    /// </summary>
    public const int PlainItemSlotBase = 1_000_000;

    /// <summary>
    /// ClientBackpackType.StorageNormal, where the warehouse's ordinary stacks are served. The same
    /// number as <see cref="OrbmentTables.LooseQuartzBag"/>: both are client bag 3, and the storage
    /// tabs separate them by the design row's StorageGroup, not by the bag key.
    /// </summary>
    public const int StorageBag = 3;

    /// <summary>
    /// Warehouse stack slots, offset above the dungeon's so the same item id can sit in both bags at
    /// once and each slot still names exactly one stack.
    /// </summary>
    public const int StorageItemSlotBase = 2_000_000;

    /// <summary>R_DesignItemRow, narrowed to the columns a wear or sale decision reads.</summary>
    public sealed class ItemRow
    {
        [JsonPropertyName("class")]
        public int item_class { get; init; }
        public int rarity { get; init; }
        public int equipment { get; init; }
        public int enhanced { get; init; }
        public int sell { get; init; }
        public int sell_cost { get; init; }

        /// <summary>UIStorage.CanSell: class 1 is unsellable, and a zero payout is not a sale.</summary>
        public bool CanSell => item_class != 1 && (sell != 0 || sell_cost != 0);
    }

    /// <summary>R_DesignEquipmentRow, narrowed to the columns a decision reads.</summary>
    public sealed class EquipmentRow
    {
        public int main_type { get; init; }
        public int sub_type { get; init; }
        public int master { get; init; }
        public int upgrade { get; init; }
        public int next { get; init; }

        /// <summary>
        /// UpgradeRarityRequirement: the role rarity the +9 tier change demands, with 0 meaning the
        /// client never offers the change at all (UIEquipmentAutoUpgradeCost stops on both).
        /// </summary>
        public int rarity_requirement { get; init; }

        /// <summary>The six GetEquipmentAttrs slots: attr id, value type, init value and per-level grow.</summary>
        public int[] attrs { get; init; } = [];
        public int[] value_types { get; init; } = [];
        public int[] init { get; init; } = [];
        public float[] grow { get; init; } = [];

        /// <summary>RoleData.GetEquipUpgrade: zero means the row has no ladder at all.</summary>
        public bool HasUpgrade => upgrade != 0;

        /// <summary>R_DesignEquipmentRow's next equipment id for the +9 step.</summary>
        public bool HasNext => next != 0;

        /// <summary>
        /// GetEquipmentAttrs(level), one entry per non-empty slot: floor(init + level * grow), with
        /// value type 0 normalised to Point exactly as OnParsed does.
        /// </summary>
        public IEnumerable<(int Attribute, int ValueType, int Value)> AttrsAt(int level)
        {
            for (var i = 0; i < attrs.Length && i < init.Length && i < grow.Length; i++)
            {
                if (attrs[i] <= 0) continue;
                var type = i < value_types.Length && value_types[i] != 0 ? value_types[i] : 1;
                yield return (attrs[i], type, (int)MathF.Floor(init[i] + level * grow[i]));
            }
        }
    }

    /// <summary>R_DesignEnhancedItemRow: level ladder, workshop rung base and initial wear count.</summary>
    public sealed class EnhancedRow
    {
        public int equipped_times { get; init; }

        /// <summary>
        /// The material group: a recreate target counts consumed copies by this id, and a copy is a
        /// material when its own enhanced row names a group the target requires.
        /// </summary>
        public int group { get; init; }
        public int next_item { get; init; }
        public int level_group { get; init; }
        public int upgrade_price { get; init; }
        public int exp_group { get; init; }

        /// <summary>SyntheticRequirement as a counted multiset: [group, copies] pairs.</summary>
        public int[][] synthetic_requirement { get; init; } = [];
        public int synthetic_price { get; init; }

        /// <summary>R_DesignItemDropRow the official server rolls a recreate result from.</summary>
        public int synthetic_box { get; init; }

        /// <summary>EquippedTimes -1 is the UI's infinity, so wearing never consumes it.</summary>
        public bool Unlimited => equipped_times < 0;

        /// <summary>
        /// TestExpUp can walk a NextItem chain, but no wearable row in this build names one. The
        /// exporter refuses that case, so a priced level group without a chain is the whole gate.
        /// </summary>
        public bool HasWorkshop => level_group != 0 && upgrade_price != 0 && next_item == 0;

        /// <summary>EnhancedItem.SyntheticRequirement, the requirement copied per consumed material.</summary>
        public IEnumerable<(int Group, int Count)> SyntheticRequirements =>
            synthetic_requirement.Where(pair => pair.Length >= 2 && pair[1] > 0)
                .Select(pair => (pair[0], pair[1]));

        /// <summary>EnhancedItem.IsLvMax plus the box CanRecreate needs.</summary>
        public bool CanRecreateAt(int levelOffset) =>
            synthetic_box != 0 && next_item == 0 &&
            LevelFor(level_group) is { } level && levelOffset == level.MaxOffset;
    }

    /// <summary>R_DesignLevelRow plus the caps of every level below lv_max.</summary>
    public sealed class LevelRow
    {
        public int lv_min { get; init; }
        public int lv_max { get; init; }

        /// <summary>Index i is the cap of lv_min + i; lv_max itself carries none.</summary>
        public int[] xp_caps { get; init; } = [];

        /// <summary>Levels are stored as a 0-based offset from lv_min, as the old LevelRow did.</summary>
        public int MaxOffset => Math.Max(lv_max - lv_min, 0);

        public int XpCap(int offset) =>
            offset >= 0 && offset < xp_caps.Length ? xp_caps[offset] : 0;
    }

    /// <summary>One rung TestExpUp asks UITransmuteCost to price at a fraction of its row.</summary>
    public sealed record WorkshopRung(int CostId, float Rate);

    /// <summary>Where the experience lands after one request, plus the rungs it passed through.</summary>
    public sealed record WorkshopPlan(IReadOnlyList<WorkshopRung> Rungs, int Level, int Xp);

    /// <summary>R_DesignRoleRow: innate gear, rarity gate and the role group dedicated gear names.</summary>
    public sealed class RoleGear
    {
        public int group { get; init; }
        public int rarity { get; init; }
        public int weapon { get; init; }
        public int armor { get; init; }
        public int master_weapon { get; init; }
        public int master_armor { get; init; }

        public int Innate(int type) => type == TypeWeapon ? weapon : armor;
    }

    /// <summary>CostHandler's row, in the sparse pair form the exporter writes.</summary>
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

    private sealed class Document
    {
        public Dictionary<int, ItemRow> items { get; init; } = [];
        public Dictionary<int, EquipmentRow> equipment { get; init; } = [];
        public Dictionary<int, EnhancedRow> enhanced { get; init; } = [];
        public Dictionary<int, LevelRow> levels { get; init; } = [];
        // [exp group, level, provided xp].
        public int[][] item_exp { get; init; } = [];
        public int[] upgrades { get; init; } = [];
        public Dictionary<int, Cost> costs { get; init; } = [];
        public Dictionary<int, RoleGear> roles { get; init; } = [];
        // Box id -> every item id the official server rolls a recreate result from.
        public Dictionary<int, int[]> recreate { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly HashSet<int> UpgradeIds = [.. Files.upgrades];
    private static readonly Dictionary<(int Group, int Level), int> ItemExp =
        Files.item_exp.Where(row => row.Length >= 3).ToDictionary(row => (row[0], row[1]), row => row[2]);

    public static ItemRow? ItemFor(int itemId) =>
        Files.items.TryGetValue(itemId, out var item) ? item : null;

    public static EquipmentRow? EquipmentFor(int equipmentId) =>
        equipmentId != 0 && Files.equipment.TryGetValue(equipmentId, out var row) ? row : null;

    public static EnhancedRow? EnhancedFor(int enhancedId) =>
        enhancedId != 0 && Files.enhanced.TryGetValue(enhancedId, out var row) ? row : null;

    public static LevelRow? LevelFor(int levelGroup) =>
        Files.levels.TryGetValue(levelGroup, out var row) ? row : null;

    /// <summary>
    /// R_DesignUpgradeRow existence behind an equipment ladder step. Every exported row is
    /// unconditional and prices itself, so an id in this set is the whole gate.
    /// </summary>
    public static bool HasUpgrade(int upgradeId) => UpgradeIds.Contains(upgradeId);

    public static Cost? CostFor(int costId) =>
        costId != 0 && Files.costs.TryGetValue(costId, out var cost) ? cost : null;

    /// <summary>R_DesignRoleRow for a character that owns gear; enemy rows are absent.</summary>
    public static RoleGear? GearFor(int roleId) =>
        Files.roles.TryGetValue(roleId, out var gear) ? gear : null;

    /// <summary>
    /// EnhancedItem.ProvidedExp: the item-exp cell keyed by the material's own group and its
    /// current Lv. A copy without an enhanced level row provides nothing and is not a material.
    /// </summary>
    public static int ProvidedExp(int itemId, int levelOffset)
    {
        if (ItemFor(itemId) is not { enhanced: not 0 } item ||
            EnhancedFor(item.enhanced) is not { } enhanced ||
            LevelFor(enhanced.level_group) is not { } level)
            return 0;
        return ExpFor(enhanced.exp_group, level.lv_min + levelOffset);
    }

    public static int ExpFor(int group, int level) =>
        ItemExp.TryGetValue((group, level), out var exp) ? exp : 0;

    /// <summary>The 工房 ladder can move this item: a priced level group and room below the cap.</summary>
    public static bool CanWorkshop(int itemId, int levelOffset)
    {
        if (ItemFor(itemId) is not { enhanced: not 0 } item ||
            EnhancedFor(item.enhanced) is not { HasWorkshop: true } enhanced ||
            LevelFor(enhanced.level_group) is not { } level)
            return false;
        return levelOffset >= 0 && levelOffset < level.MaxOffset;
    }

    /// <summary>UITransmute.IsMaxLv && CanRecreate: a box, no NextItem and the level-group cap.</summary>
    public static bool CanRecreate(int itemId, int levelOffset) =>
        ItemFor(itemId) is { enhanced: not 0 } item &&
        EnhancedFor(item.enhanced)?.CanRecreateAt(levelOffset) == true;

    /// <summary>
    /// The box's possible results. One id is the direct leaf some boxes name; several are the
    /// variant groups the official server rolls between, each group holding exactly one item and
    /// every amount being 1, so the roll is uniform over this array.
    /// </summary>
    public static int[] RecreateResults(int boxId) =>
        boxId != 0 && Files.recreate.TryGetValue(boxId, out var results) ? results : [];

    /// <summary>
    /// UITransmute.GetEquippedTimesAfterRecreate(item.Rarity + 1): the target's rarity plus one is
    /// the result's rarity, and the result keeps that many free wears -- 2 at rarity 2, 1 at 3/4 and
    /// none at 5/6. A recreated item is deliberately more worn than a fresh drop of the same tier.
    /// </summary>
    public static int PostRecreateWearCount(int rarity) => rarity switch
    {
        2 => 2,
        3 or 4 => 1,
        _ => 0,
    };

    /// <summary>
    /// EnhancedItem.TestExpUp + XpLookup for one request, without the NextItem chain this build
    /// does not ship. Each returned rung is one UITransmuteCost row, priced at that fraction;
    /// null means no cost row would be charged, which the caller reports as a refusal.
    /// </summary>
    public static WorkshopPlan? PlanWorkshop(int itemId, int levelOffset, int xp, int providedExp)
    {
        if (providedExp <= 0 || !CanWorkshop(itemId, levelOffset)) return null;
        var enhanced = EnhancedFor(ItemFor(itemId)!.enhanced)!;
        var level = LevelFor(enhanced.level_group)!;
        var (finalLevel, finalXp) = CalcNewLevel(level, levelOffset, xp, providedExp);

        var rungs = new List<WorkshopRung>();
        if (finalLevel == levelOffset)
        {
            var cap = level.XpCap(levelOffset);
            if (cap <= 0) return null;
            var rate = Round4((finalXp - xp) / (double)cap);
            if (rate > 0) rungs.Add(new(enhanced.upgrade_price + levelOffset, rate));
        }
        else
        {
            // XpLookup's dictionary: the rest of the current level, every full intermediate level,
            // then the remainder where the experience landed. A zero remainder is skipped, exactly
            // like the client's `dictionary[j] != 0` filter.
            var amounts = new Dictionary<int, int>
            {
                [levelOffset] = Math.Max(level.XpCap(levelOffset) - xp, 0),
            };
            for (var i = levelOffset + 1; i < finalLevel; i++) amounts[i] = level.XpCap(i);
            amounts[finalLevel] = finalXp;
            for (var i = levelOffset; i <= finalLevel; i++)
            {
                if (!amounts.TryGetValue(i, out var amount) || amount == 0) continue;
                var cap = level.XpCap(i);
                if (cap <= 0) continue;
                var rate = Round4(amount / (double)cap);
                if (rate > 0) rungs.Add(new(enhanced.upgrade_price + i, rate));
            }
        }

        return rungs.Count == 0 ? null : new WorkshopPlan(rungs, finalLevel, finalXp);
    }

    /// <summary>Level.CalcNewLv, on the offset form stored in PlayerProgress.WornEquipment.</summary>
    private static (int Level, int Xp) CalcNewLevel(LevelRow level, int lv, int xp, int gained)
    {
        var max = level.MaxOffset;
        var remaining = gained;
        var current = lv;
        var currentXp = xp;
        while (true)
        {
            var cap = level.XpCap(current);
            var need = Math.Max(cap - currentXp, 0);
            if (current >= max)
            {
                currentXp = Math.Min(currentXp + remaining, need);
                break;
            }
            if (remaining >= need)
            {
                current++;
                currentXp = 0;
                remaining -= need;
            }
            else
            {
                currentXp += remaining;
                remaining = 0;
            }
            if (remaining <= 0) break;
        }
        return (current, currentXp);
    }

    // The client computes the rate as (float)Math.Round((double)a / b, 4), then multiplies the
    // float by the row amount. Keeping it float here is what makes the ceil match for odd rows.
    private static float Round4(double value) => (float)Math.Round(value, 4);

    private static Document Load()
    {
        var assembly = typeof(EquipmentTables).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.equipment.json")
            ?? throw new InvalidOperationException("Equipment design data is missing.");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Equipment design data is malformed.");
    }
}
