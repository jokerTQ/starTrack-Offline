using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The runtime half of 装备: what a save carries and how it is rendered into the role payload.
///
/// RoleData holds the client-side copy in three shapes, and each one reads a different design table:
///
/// - equipment[0..1] are *equipment* ids from R_DesignRoleRow.Weapon/Armor, with their levels. They
///   are the character's innate weapon and armor, upgraded by command 35, and their attributes come
///   from EquipmentForm.GetEquipmentAttrs(level).
/// - equipment_item is a dictionary of the four EquipmentItemType slots, and its values are *item*
///   ids from bag 2. EquipmentItem.GetAttrs derives the attributes from the item row's param1 and the
///   enhancement level, so a worn item must arrive with an enhancement block: the client constructor
///   reads Lv from it without checking for null.
/// - The wear count lives in the same enhancement block. A fresh design row starts with N free
///   wears (-1 unlimited); command 33 spends one, and at 0 the UI asks for item 100 x1 or Cash 50
///   before it even sends the request. The server mirrors both the spend and the charge.
///
/// Generate the data with work/export_equipment.py.
/// </summary>
public static class EquipmentState
{
    /// <summary>Gives every owned character without a record the innate gear its role row names.</summary>
    public static void EnsureOwned(PlayerProgress progress)
    {
        foreach (var pid in progress.OwnedRoles)
            if (!progress.Equipment.ContainsKey(pid)) Create(progress, pid);
    }

    /// <summary>
    /// RoleData.SetRoleFormula for one character: the role row's weapon and armor ids. Null when the
    /// role has no design row with gear -- an enemy or a guest with no build.
    /// </summary>
    public static PlayerProgress.RoleEquipment? Create(PlayerProgress progress, int pid)
    {
        if (EquipmentTables.GearFor(progress.DesignOf(pid)) is not { } gear) return null;

        var record = new PlayerProgress.RoleEquipment(pid);
        record.SetInnate(EquipmentTables.TypeWeapon, gear.weapon, 0);
        record.SetInnate(EquipmentTables.TypeArmor, gear.armor, 0);
        progress.Equipment[pid] = record;
        return record;
    }

    /// <summary>A role granted at runtime gets its gear the moment it enters the roster.</summary>
    public static PlayerProgress.RoleEquipment? EnsureRole(PlayerProgress progress, int pid) =>
        progress.Equipment.TryGetValue(pid, out var record) ? record : Create(progress, pid);

    /// <summary>
    /// The two arrays RoleData.SetRoleFormula consumes. Index 2 is the optional item slot, which no
    /// role row in the exported table fills, so it stays 0.
    /// </summary>
    public static (int[] Ids, int[] Levels) InnateArrays(PlayerProgress progress, int roleId)
    {
        var ids = new int[4];
        var levels = new int[4];
        if (progress.Equipment.TryGetValue(roleId, out var record))
        {
            ids[0] = record.InnateId(EquipmentTables.TypeWeapon);
            levels[0] = record.InnateLevel(EquipmentTables.TypeWeapon);
            ids[1] = record.InnateId(EquipmentTables.TypeArmor);
            levels[1] = record.InnateLevel(EquipmentTables.TypeArmor);
        }
        return (ids, levels);
    }

    /// <summary>RoleData.equipment_item: slot number -> the enhanced item the client builds.</summary>
    public static string WornItemsJson(PlayerProgress progress, int roleId)
    {
        var items = new Dictionary<string, object>();
        if (progress.Equipment.TryGetValue(roleId, out var record))
            foreach (var (slot, worn) in record.Worn.OrderBy(pair => pair.Key))
                items[slot.ToString()] = ItemJson(
                    worn.ItemId, worn.Uid, worn.Level, worn.Xp, worn.EquippedTimes);
        return JsonSerializer.Serialize(items);
    }

    /// <summary>
    /// The attrs block a bag cell needs. The client rebuilds EquipmentItem from the bag payload; a
    /// missing enhancement block would make it fall back to design values keyed by the item id, and
    /// for the 369 items whose enhanced row has a different id that fallback reads the wrong row.
    /// The level and xp are what a 工房 upgrade writes, so the next wear picks them up.
    /// </summary>
    public static Dictionary<string, object>? BagAttrs(PlayerProgress progress, int itemId)
    {
        if (EquipmentTables.ItemFor(itemId) is not { enhanced: not 0 } item ||
            EquipmentTables.EnhancedFor(item.enhanced) is not { } enhanced)
            return null;

        var installed = progress.ItemEnhancements.GetValueOrDefault(itemId);
        return new Dictionary<string, object>
        {
            ["enhancement"] = Enhancement(
                enhanced.level_group, installed?.Level ?? 0, WearCount(progress, itemId),
                enhanced.equipped_times, installed?.Xp ?? 0),
        };
    }

    /// <summary>Remaining free wears of a bag copy, seeded from the item's design row.</summary>
    public static int WearCount(PlayerProgress progress, int itemId) =>
        progress.ItemWearCounts.TryGetValue(itemId, out var count) ? count : DefaultWearCount(itemId);

    public static int DefaultWearCount(int itemId) =>
        EquipmentTables.ItemFor(itemId) is { enhanced: not 0 } item &&
        EquipmentTables.EnhancedFor(item.enhanced) is { } enhanced
            ? enhanced.equipped_times
            : 0;

    private static object ItemJson(
        int itemId, string uid, int level, int xp, int equippedTimes) => new
    {
        capacity = 1,
        iid = itemId,
        quantity = 1,
        uid,
        attrs = new Dictionary<string, object>
        {
            ["enhancement"] = Enhancement(
                LevelGroupOf(itemId), level, equippedTimes, DefaultWearCount(itemId), xp),
        },
    };

    private static object Enhancement(
        int levelGroup, int level, int equippedTimes, int maxEquippedTimes, int xp = 0) => new
    {
        equipped_times = equippedTimes,
        max_equipped_times = maxEquippedTimes,
        level = new
        {
            id = levelGroup,
            // LevelType has no equipment member; the client's own EnhancementData constructor leaves
            // this at the default and only Level.Id/Lv participate in attribute derivation.
            type = 0,
            uid = "",
            lv = (EquipmentTables.LevelFor(levelGroup)?.lv_min ?? 0) + level,
            xp,
        },
    };

    private static int LevelGroupOf(int itemId) =>
        EquipmentTables.ItemFor(itemId) is { enhanced: not 0 } item &&
        EquipmentTables.EnhancedFor(item.enhanced) is { } enhanced
            ? enhanced.level_group
            : 0;
}
