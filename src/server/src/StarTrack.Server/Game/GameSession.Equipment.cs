using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 装备 on the wire: wearing an item into one of the four slots, upgrading the innate weapon/armor,
/// and selling a bag stack.
///
/// All three arrive on C2S_PlayerBackpack and answer with a command whose first uint32 is a
/// BackpackRpcErrno. A non-zero first value makes PlayerBackpack.OnClientCmdReceived dispatch an
/// error event and return, so a wear, workshop or recreate refusal is a reply with 255 rather than
/// silence -- except for the upgrade, whose first value stays 0 and whose second is the
/// UpgradeRpcErrno it renders, and the sale, whose first value is ignored and whose second is the
/// one HandleSellItem reads.
///
/// Two rules shape the handlers:
///
/// - The client never updates these numbers itself. The wear reply only dispatches an event, and the
///   upgrade reply only reports the errno; equipment ids, levels, worn items and their remaining wear
///   counts all arrive through a fresh role push (561), which replaces RoleData whole.
/// - Every check runs before anything moves. The UI computes the whole upgrade ladder and its total
///   cost before sending, so the server applies the same all-or-nothing rule: one unaffordable rung
///   refuses the whole count instead of stopping halfway.
/// </summary>
public sealed partial class GameSession
{
    // BackpackRpcCmd.
    private const uint SellRequest = 3;
    private const uint SellReply = 4;
    private const uint WearEquipmentRequest = 33;
    private const uint WearEquipmentReply = 34;
    private const uint UpgradeEquipmentRequest = 35;
    private const uint UpgradeEquipmentReply = 36;
    private const uint UpgradeEnhanceRequest = 97;
    private const uint UpgradeEnhanceReply = 98;
    private const uint RecreateEquipmentRequest = 99;
    private const uint RecreateEquipmentReply = 100;
    private const uint EnchantRequest = 113;
    private const uint EnchantReply = 114;
    private const uint EnchantTimesRequest = 115;
    private const uint EnchantTimesReply = 116;

    /// <summary>UITransmute.IsMaxConsume: the panel cannot hold more than five materials.</summary>
    private const int MaxWorkshopMaterials = 5;

    /// <summary>
    /// BackpackRpcErrno has only Success and a generic refusal; PlayerBackpack treats any non-zero
    /// value as an error and only special-cases 255 on the exchange path.
    /// </summary>
    private const int BackpackRefused = 255;

    // UpgradeRpcErrno.
    private const int UpgradeSuccess = 0;
    private const int UpgradeFailure = 1;
    private const int UpgradeNotEnoughCurrency = 2;
    private const int UpgradeNotEnoughItems = 3;
    private const int UpgradeMaxRankReached = 9;
    private const int UpgradeRoleRarityFail = 10;

    /// <summary>UIEquipmentUpgrade.ShowCostToWearEquipment: item 100 x1 when held, else Cash 50.</summary>
    private const int WearFeeItem = 100;
    private const int WearFeeCash = 50;

    /// <summary>
    /// A forged count must not walk a loop over the whole ladder. The client's auto upgrade sends the
    /// number of steps it could afford, which the exported chains bound far below this.
    /// </summary>
    private const int MaxUpgradeSteps = 200;

    public IReadOnlyList<SyncChannels.Reply> HandleBackpackRequest(RpcMessage rpc)
    {
        var ints = rpc.UintArgs(1);
        var strs = rpc.JsonArgs(0);
        var uid = strs.Count > 0 ? strs[0] : "";
        return rpc.Cmd() switch
        {
            SellRequest => Sell(At(ints, 0), strs.Count > 0 ? strs[0] : ""),
            ExchangeRequest => Exchange(At(ints, 0), At(ints, 1), At(ints, 2), At(ints, 3)),
            BuyCapacityRequest => BuyCapacity(At(ints, 0)),
            WearEquipmentRequest => Wear(uid, At(ints, 0), At(ints, 1), At(ints, 2), At(ints, 3)),
            UpgradeEquipmentRequest => UpgradeEquipment(uid, At(ints, 0), At(ints, 1)),
            UpgradeEnhanceRequest => UpgradeEnhancement(At(ints, 0), At(ints, 1), strs),
            RecreateEquipmentRequest => Recreate(At(ints, 0), At(ints, 1), At(ints, 2), strs),
            EnchantRequest => EnchantRefused(),
            EnchantTimesRequest => EnchantTimes(),
            IdentifyRequest => Identify(),
            _ => [],
        };
    }

    /// <summary>
    /// Command 33. An item id of 0 is an unequip; anything else names a bag cell by the transferred
    /// dungeon bag (1) and its slot id. The item must be the one the client saw there, must belong in
    /// the slot it claims, and must not be dedicated to another role group.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Wear(
        string uid, int slotType, int bag, int slotId, int itemId)
    {
        if (EquipmentOf(uid) is not { } record ||
            slotType is < EquipmentTables.SlotWeapon or > EquipmentTables.SlotJewelry)
            return WearRefused();

        if (itemId == 0)
        {
            // Unequip. An empty slot is already the requested state, so it succeeds without a reply
            // the client would not know how to render.
            if (record.Worn.Remove(slotType, out var removed)) ReturnToBag(removed);
            return WearChanged(record, paid: false);
        }

        if (bag != EquipmentTables.TransferredDungeonBag || ItemIdAtSlot(slotId) != itemId)
            return WearRefused();
        if (EquipmentTables.ItemFor(itemId) is not { equipment: not 0 } item ||
            EquipmentTables.EquipmentFor(item.equipment) is not { } equipment ||
            EquipmentTables.SlotOfClass(item.item_class) != slotType)
            return WearRefused();
        // RoleData.IsDedicated: a role group on the equipment row admits only that group.
        if (equipment.master != 0 &&
            EquipmentTables.GearFor(_progress.DesignOf(record.RoleId))?.group != equipment.master)
            return WearRefused();

        var remaining = EquipmentState.WearCount(_progress, itemId);
        var paid = false;
        if (remaining == 0)
        {
            // The UI asks for this before it sends, so a request that arrives without the fee is one
            // the server must refuse rather than allow for free.
            if (ItemCount(WearFeeItem) >= 1) AddItem(WearFeeItem, -1);
            else if (_progress.Cash >= WearFeeCash) AddCurrency(1, -WearFeeCash);
            else return WearRefused();
            paid = true;
        }
        else if (remaining > 0)
        {
            remaining--;
        }

        AddItem(itemId, -1);
        if (ItemCount(itemId) == 0) _progress.ItemWearCounts.Remove(itemId);
        if (record.Worn.Remove(slotType, out var displaced)) ReturnToBag(displaced);
        // The bag identity is where the 工房 level lives, so a fresh wear starts from it rather than
        // from zero: an upgraded item put away and worn again must keep its +N.
        var installed = _progress.ItemEnhancements.GetValueOrDefault(itemId);
        record.Worn[slotType] = new PlayerProgress.WornEquipment(
            itemId, $"worn:{record.RoleId}:{slotType}",
            installed?.Level ?? 0, installed?.Xp ?? 0, remaining);
        return WearChanged(record, paid);
    }

    /// <summary>
    /// Command 35. The first uint32 is EquipmentType + 1, so 1 is the weapon and 2 the armor; the
    /// second is how many ladder steps to walk. A step at level 9 is the tier change priced by the
    /// same rung, gated on the next row's rarity requirement exactly as UIEquipmentAutoUpgradeCost
    /// gates it.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UpgradeEquipment(string uid, int typeArg, int count)
    {
        var type = typeArg - 1;
        if (EquipmentOf(uid) is not { } record ||
            type is < EquipmentTables.TypeWeapon or > EquipmentTables.TypeArmor ||
            count <= 0 || count > MaxUpgradeSteps ||
            EquipmentTables.GearFor(_progress.DesignOf(record.RoleId)) is not { } gear)
            return UpgradeRefused(UpgradeFailure);

        var equipmentId = record.InnateId(type);
        var level = record.InnateLevel(type);
        var steps = new List<EquipmentTables.Cost>(count);

        // Projected wallet: every rung is checked against what the earlier rungs already spent.
        var cash = _progress.Cash;
        var mira = _progress.Mira;
        var extras = new Dictionary<int, int>(_progress.ExtraCurrencies);
        var items = new Dictionary<int, int>(_progress.Items);
        var failure = UpgradeSuccess;

        for (var step = 0; step < count; step++)
        {
            var row = EquipmentTables.EquipmentFor(equipmentId);
            if (row is null || !row.HasUpgrade) { failure = UpgradeMaxRankReached; break; }

            var upgradeId = row.upgrade + level;
            if (!EquipmentTables.HasUpgrade(upgradeId) ||
                EquipmentTables.CostFor(upgradeId) is not { } cost)
            {
                failure = UpgradeMaxRankReached;
                break;
            }

            var tierChange = level >= EquipmentTables.MaxLevel;
            if (tierChange)
            {
                var next = EquipmentTables.EquipmentFor(row.next);
                if (!row.HasNext || next is null ||
                    next.rarity_requirement == 0)
                {
                    failure = UpgradeMaxRankReached;
                    break;
                }
                if (gear.rarity < next.rarity_requirement)
                {
                    failure = UpgradeRoleRarityFail;
                    break;
                }
            }

            if (!CanPay(cost, cash, mira, extras, items, out failure)) break;
            steps.Add(cost);
            foreach (var (currency, amount) in cost.Currencies) Deduct(currency, amount);
            foreach (var (id, amount) in cost.Items)
                items[id] = items.GetValueOrDefault(id) - amount;

            if (tierChange)
            {
                equipmentId = row.next;
                level = 0;
            }
            else
            {
                level++;
            }

            void Deduct(int currency, int amount)
            {
                switch (currency)
                {
                    case 1: cash -= amount; break;
                    case 16: mira -= amount; break;
                    default: extras[currency] = extras.GetValueOrDefault(currency) - amount; break;
                }
            }
        }

        if (failure != UpgradeSuccess) return UpgradeRefused(failure);

        foreach (var cost in steps) SpendEquipmentCost(cost);
        record.SetInnate(type, equipmentId, level);
        // 熟练度训练: one command walks count rungs, and each rung is one training step. The action
        // itself is the 武器/防具 proficiency ladder (R_DesignText 4042), not the 工房 enhancement 97.
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.EquipmentTraining, steps.Count);

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerBackpack, UpgradeEquipmentReply,
                IntArgs: [0, UpgradeSuccess], EchoId: true),
            RoleRefresh(record.RoleId),
        ];
    }

    /// <summary>
    /// Command 97. The 工房 upgrade: a worn target absorbs up to five bag copies of the same
    /// EquipmentItemType. The client has already priced every rung it will pass through, so the
    /// server recomputes the same ladder from the design tables and refuses the whole request if
    /// one rung, one material or one cost row cannot be paid.
    ///
    /// Only worn targets are accepted. The bag serves one cell per item id, so a bag target would
    /// upgrade every copy of that stack at once -- a state the client has no way to display.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> UpgradeEnhancement(
        int transmuteType, int itemType, IReadOnlyList<string> strs)
    {
        // TransmuteType.Equipment is 0. Quartz has no level group in the exported tables.
        if (transmuteType != 0 ||
            itemType is < EquipmentTables.SlotWeapon or > EquipmentTables.SlotJewelry ||
            strs.Count is < 2 or > 2 + MaxWorkshopMaterials ||
            !int.TryParse(strs[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var roleId) ||
            !_progress.OwnedRoles.Contains(roleId) ||
            !_progress.Equipment.TryGetValue(roleId, out var record) ||
            !record.Worn.TryGetValue(itemType, out var worn) ||
            worn.Uid != strs[1])
            return WorkshopRefused();

        if (EquipmentTables.ItemFor(worn.ItemId) is not { equipment: not 0 } item ||
            EquipmentTables.SlotOfClass(item.item_class) != itemType ||
            !EquipmentTables.CanWorkshop(worn.ItemId, worn.Level))
            return WorkshopRefused();

        var materialCounts = new Dictionary<int, int>();
        var materialUids = new HashSet<string>(StringComparer.Ordinal);
        var providedExp = 0;
        foreach (var materialUid in strs.Skip(2))
        {
            if (!materialUids.Add(materialUid) || BagItemAtUid(materialUid) is not { } materialId)
                return WorkshopRefused();
            if (EquipmentTables.ItemFor(materialId) is not { enhanced: not 0 } material ||
                EquipmentTables.SlotOfClass(material.item_class) != itemType)
                return WorkshopRefused();
            var exp = EquipmentTables.ProvidedExp(materialId, MaterialLevel(materialId));
            if (exp <= 0) return WorkshopRefused();
            providedExp += exp;
            materialCounts[materialId] = materialCounts.GetValueOrDefault(materialId) + 1;
        }
        if (providedExp <= 0) return WorkshopRefused();

        var plan = EquipmentTables.PlanWorkshop(worn.ItemId, worn.Level, worn.Xp, providedExp);
        if (plan is null) return WorkshopRefused();

        // UITransmuteCost: each rung scales every nonzero slot by its rate, rounds up, and charges at
        // least one; the panel sums the rungs per currency and per item id.
        var currencies = new Dictionary<int, int>();
        var items = new Dictionary<int, int>();
        foreach (var rung in plan.Rungs)
        {
            if (EquipmentTables.CostFor(rung.CostId) is not { } cost) return WorkshopRefused();
            foreach (var (type, amount) in cost.Currencies)
                currencies[type] = currencies.GetValueOrDefault(type) + ScaledCost(rung.Rate, amount);
            foreach (var (id, amount) in cost.Items)
                items[id] = items.GetValueOrDefault(id) + ScaledCost(rung.Rate, amount);
        }
        if (currencies.Any(pair => WalletBalance(pair.Key) < pair.Value)) return WorkshopRefused();

        // Cost items and consumed materials share the bag, so project both against one balance.
        var bag = new Dictionary<int, int>(_progress.Items);
        foreach (var (id, amount) in items) bag[id] = bag.GetValueOrDefault(id) - amount;
        foreach (var (id, amount) in materialCounts) bag[id] = bag.GetValueOrDefault(id) - amount;
        if (bag.Any(pair => pair.Value < 0)) return WorkshopRefused();

        foreach (var (type, amount) in currencies) AddCurrency(type, -amount);
        foreach (var (id, amount) in items) AddItem(id, -amount);
        foreach (var (id, amount) in materialCounts) AddItem(id, -amount);

        var lvUp = plan.Level - worn.Level;
        worn.Level = plan.Level;
        worn.Xp = plan.Xp;
        // The bag identity keeps the pair, so the next unequip/re-wear round trip cannot rewind it.
        _progress.ItemEnhancements[worn.ItemId] = new PlayerProgress.ItemEnhancement(worn.Level, worn.Xp);

        return
        [
            .. ResourceReplies(),
            // Role push before the reply: the success event rebuilds the item from the client's role
            // data, so the tween has to see the new level rather than the one from before the request.
            RoleRefresh(record.RoleId),
            new(RpcChannels.S2C_PlayerBackpack, UpgradeEnhanceReply,
                IntArgs: [0, 0, (uint)lvUp], EchoId: true),
        ];
    }

    /// <summary>
    /// Command 99. A max-level item is reforged into one of its SyntheticBox results. The target's
    /// enhanced row counts the consumed materials by group, SyntheticPrice is charged whole, and a
    /// box with several variant groups is a quality roll the official server performs. A worn target
    /// comes back in the same slot with the rarity-derived wear count the client's confirmation
    /// prompt promises; a bag target consumes one copy and leaves the result in the bag.
    ///
    /// keepAttr preserves EqExtraAttrDatas. This server models no extra attributes and no design
    /// table generates them -- the official server does -- so accepting it would charge item 96 for
    /// a property the result cannot carry. It is refused rather than sold as a no-op.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Recreate(
        int transmuteType, int itemType, int keepAttr, IReadOnlyList<string> strs)
    {
        // TransmuteType.Equipment is 0. strs: [role uid or "", target uid, consumed uids...].
        if (transmuteType != 0 ||
            itemType is < EquipmentTables.SlotWeapon or > EquipmentTables.SlotJewelry ||
            keepAttr != 0 ||
            strs.Count is < 2 or > 2 + MaxWorkshopMaterials)
            return RecreateRefused();

        var roleUid = strs[0];
        PlayerProgress.RoleEquipment? wornRecord = null;
        PlayerProgress.WornEquipment? worn = null;
        int targetItemId;
        int targetLevel;
        if (roleUid.Length > 0)
        {
            if (EquipmentOf(roleUid) is not { } record ||
                !record.Worn.TryGetValue(itemType, out var wornItem) ||
                wornItem.Uid != strs[1])
                return RecreateRefused();
            wornRecord = record;
            worn = wornItem;
            targetItemId = wornItem.ItemId;
            // The bag entry and the worn entry carry the same 工房 level while worn.
            targetLevel = wornItem.Level;
        }
        else
        {
            if (BagItemAtUid(strs[1]) is not { } bagItemId) return RecreateRefused();
            targetItemId = bagItemId;
            targetLevel = MaterialLevel(targetItemId);
        }

        if (EquipmentTables.ItemFor(targetItemId) is not { enhanced: not 0 } targetItem ||
            EquipmentTables.SlotOfClass(targetItem.item_class) != itemType ||
            EquipmentTables.EnhancedFor(targetItem.enhanced) is not { } enhanced ||
            !EquipmentTables.CanRecreate(targetItemId, targetLevel) ||
            EquipmentTables.CostFor(enhanced.synthetic_price) is not { } price)
            return RecreateRefused();

        var requirement = enhanced.SyntheticRequirements
            .ToDictionary(pair => pair.Group, pair => pair.Count);
        if (requirement.Count == 0) return RecreateRefused();

        // The client offers cells of the target's own slot and counts one material per selected
        // uid, so a material is one cell of a required group and the multiset must match exactly.
        var materialGroups = new Dictionary<int, int>();
        var materialItems = new Dictionary<int, int>();
        var materialUids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var materialUid in strs.Skip(2))
        {
            if (!materialUids.Add(materialUid) || BagItemAtUid(materialUid) is not { } materialId)
                return RecreateRefused();
            if (wornRecord is null && materialId == targetItemId) return RecreateRefused();
            if (EquipmentTables.ItemFor(materialId) is not { enhanced: not 0 } material ||
                EquipmentTables.SlotOfClass(material.item_class) != itemType ||
                EquipmentTables.EnhancedFor(material.enhanced) is not { } materialRow ||
                !requirement.ContainsKey(materialRow.group))
                return RecreateRefused();
            materialGroups[materialRow.group] = materialGroups.GetValueOrDefault(materialRow.group) + 1;
            materialItems[materialId] = materialItems.GetValueOrDefault(materialId) + 1;
        }
        if (materialGroups.Count != requirement.Count ||
            requirement.Any(pair => materialGroups.GetValueOrDefault(pair.Key) != pair.Value))
            return RecreateRefused();

        var results = EquipmentTables.RecreateResults(enhanced.synthetic_box);
        if (results.Length == 0) return RecreateRefused();
        var resultItemId = results[Random.Shared.Next(results.Length)];
        if (EquipmentTables.ItemFor(resultItemId) is not { rarity: > 0 } resultItem)
            return RecreateRefused();

        // Every bag movement is projected against one balance before anything moves: materials,
        // the price row and a bag target's own copy can name the same stacks.
        var bag = new Dictionary<int, int>(_progress.Items);
        foreach (var (id, count) in materialItems) bag[id] = bag.GetValueOrDefault(id) - count;
        foreach (var (id, amount) in price.Items) bag[id] = bag.GetValueOrDefault(id) - amount;
        if (wornRecord is null) bag[targetItemId] = bag.GetValueOrDefault(targetItemId) - 1;
        if (bag.Any(pair => pair.Value < 0)) return RecreateRefused();
        foreach (var (currency, amount) in price.Currencies)
            if (WalletBalance(currency) < amount) return RecreateRefused();

        foreach (var (id, count) in materialItems) AddItem(id, -count);
        SpendEquipmentCost(price);
        var wearCount = EquipmentTables.PostRecreateWearCount(resultItem.rarity);

        if (wornRecord is not null && worn is not null)
        {
            // RoleData keeps the slot: only the item id, the level and the remaining wears change.
            worn.ItemId = resultItemId;
            worn.Level = 0;
            worn.Xp = 0;
            worn.EquippedTimes = wearCount;
            if (ItemCount(targetItemId) == 0) _progress.ItemEnhancements.Remove(targetItemId);
        }
        else
        {
            AddItem(targetItemId, -1);
            if (ItemCount(targetItemId) == 0)
            {
                _progress.ItemWearCounts.Remove(targetItemId);
                _progress.ItemEnhancements.Remove(targetItemId);
            }
            AddItem(resultItemId, 1);
            // The bag cell is rebuilt from this shared per-id count; see the class summary.
            _progress.ItemWearCounts[resultItemId] = wearCount;
        }

        var replies = new List<SyncChannels.Reply>(ResourceReplies());
        if (wornRecord is not null) replies.Add(RoleRefresh(wornRecord.RoleId));
        replies.Add(new(RpcChannels.S2C_PlayerBackpack, RecreateEquipmentReply,
            IntArgs: [0, 0, (uint)resultItemId], EchoId: true));
        return replies;
    }

    /// <summary>
    /// Command 113. The client cannot reach it without a guild build level (its own check needs
    /// level 2 and an unguilded account reads 1), and the attributes it would add are generated by
    /// the official server with no design table behind them. Refusing keeps the request from
    /// hanging while leaving the missing generator explicit.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> EnchantRefused() =>
        [new(RpcChannels.S2C_PlayerBackpack, EnchantReply, IntArgs: [BackpackRefused],
            EchoId: true)];

    /// <summary>
    /// Command 115, part of the client's sync sequence. EnchantTimes counts the enchants performed
    /// today; 113 never succeeds here, so the truthful answer is always zero. The reply must echo
    /// its id because PlayerBackpack completes an AsyncOp on it.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> EnchantTimes() =>
        [new(RpcChannels.S2C_PlayerBackpack, EnchantTimesReply, IntArgs: [0, 0], EchoId: true)];

    /// <summary>
    /// Command 3. UIStorage's sell list shows the warehouse (transferred bag 2) and the backpack
    /// (transferred bag 1) together, so one request can name stacks from both bags: the bag argument
    /// only has to be one of the two. An ordinary stack is
    /// <see cref="EquipmentTables.StorageItemSlotBase"/> or
    /// <see cref="EquipmentTables.PlainItemSlotBase"/> plus item id, and loose quartz cells use
    /// their own small sid. Design item ids reach 200,000,000, so the two stack slot ranges overlap;
    /// <see cref="SellStacks"/> resolves each slot by which bag holds the matching sellable stack.
    /// Every line is validated before any stack moves: a sale is all or nothing, and the reply's
    /// second uint32 is the one PlayerBackpack.HandleSellItem reads as an error.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> Sell(int bag, string json)
    {
        if (bag is not (EquipmentTables.TransferredDungeonBag or EquipmentTables.TransferredStorageBag) ||
            string.IsNullOrWhiteSpace(json) || ParseSellList(json) is not { Count: > 0 } wanted)
            return SellRefused();
        return SellStacks(wanted);
    }

    private IReadOnlyList<SyncChannels.Reply> SellStacks(Dictionary<int, int> wanted)
    {
        var stacks = new List<(bool Storage, int ItemId, EquipmentTables.ItemRow Item, int Amount)>();
        var cells = new List<(PlayerProgress.QuartzCell Cell, EquipmentTables.ItemRow Item)>();
        var seen = new HashSet<int>();
        foreach (var (slot, amount) in wanted)
        {
            if (amount <= 0 || !seen.Add(slot)) return SellRefused();
            if (slot >= EquipmentTables.PlainItemSlotBase)
            {
                // Both bags encode a stack as base + item id, and design item ids reach 200M, so a
                // backpack slot can sit above StorageItemSlotBase: item 200011121 in the backpack is
                // slot 201011121, which a pure range test reads as storage item 199011121 and then
                // refuses. No two design item ids differ by 1,000,000, so at most one candidate can
                // be a held, sellable stack; take it, and refuse when neither (or both) match.
                var storageId = slot - EquipmentTables.StorageItemSlotBase;
                var backpackId = slot - EquipmentTables.PlainItemSlotBase;
                var storageItem = storageId > 0 && _progress.StorageItems.GetValueOrDefault(storageId) >= amount
                    ? EquipmentTables.ItemFor(storageId) : null;
                if (storageItem is not { CanSell: true }) storageItem = null;
                var backpackItem = backpackId > 0 && _progress.Items.GetValueOrDefault(backpackId) >= amount
                    ? EquipmentTables.ItemFor(backpackId) : null;
                if (backpackItem is not { CanSell: true }) backpackItem = null;
                if (storageItem is not null && backpackItem is null)
                {
                    stacks.Add((true, storageId, storageItem, amount));
                }
                else if (backpackItem is not null && storageItem is null)
                {
                    stacks.Add((false, backpackId, backpackItem, amount));
                }
                else
                {
                    return SellRefused();
                }
            }
            else
            {
                // A socketed cell is not in storage, and a cell an orbment still points at is
                // refused rather than left dangling: the client reads a missing cell as a null quartz.
                if (amount != 1 ||
                    OrbmentState.Cell(_progress, slot) is not { ItemId: > 0, Bag: OrbmentTables.LooseQuartzBag } cell ||
                    OrbmentState.HolderOf(_progress, cell.Sid) is not null ||
                    EquipmentTables.ItemFor(cell.ItemId) is not { } item || !item.CanSell)
                    return SellRefused();
                cells.Add((cell, item));
            }
        }

        long mira = 0;
        var payouts = new Dictionary<int, int>();
        foreach (var (_, _, item, amount) in stacks)
        {
            mira += (long)item.sell * amount;
            if (EquipmentTables.CostFor(item.sell_cost) is not { } cost) continue;
            foreach (var (id, quantity) in cost.Items)
                payouts[id] = payouts.GetValueOrDefault(id) + quantity * amount;
        }
        foreach (var (_, item) in cells)
        {
            mira += item.sell;
            if (EquipmentTables.CostFor(item.sell_cost) is not { } cost) continue;
            foreach (var (id, quantity) in cost.Items)
                payouts[id] = payouts.GetValueOrDefault(id) + quantity;
        }

        foreach (var (storage, itemId, _, amount) in stacks)
        {
            if (storage)
            {
                var left = _progress.StorageItems[itemId] - amount;
                if (left == 0) _progress.StorageItems.Remove(itemId);
                else _progress.StorageItems[itemId] = left;
            }
            else
            {
                AddItem(itemId, -amount);
            }
        }
        foreach (var (cell, _) in cells) cell.ItemId = 0;
        AddCurrency(16, (int)Math.Min(mira, int.MaxValue - _progress.Mira));
        foreach (var (id, amount) in payouts) AddItem(id, amount);

        return
        [
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerBackpack, SellReply, IntArgs: [0, 0], EchoId: true),
        ];
    }

    private static Dictionary<int, int>? ParseSellList(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// The item in a plain-item bag slot, or null when the slot is not one this payload fills. The
    /// slot is `PlainItemSlotBase + item id` (see <see cref="Bags"/>), so a stack keeps its slot for
    /// as long as the account holds it and a grant can never renumber it.
    /// </summary>
    private int? ItemIdAtSlot(int slot)
    {
        var iid = slot - EquipmentTables.PlainItemSlotBase;
        return iid > 0 && _progress.Items.GetValueOrDefault(iid) > 0 ? iid : null;
    }

    /// <summary>Resolves the uid the bag payload handed out, e.g. "2:1000000", to the stack it names.</summary>
    private int? BagItemAtUid(string uid)
    {
        var parts = uid.Split(':');
        if (parts.Length != 2 ||
            !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var bag) ||
            !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var slot) ||
            bag != EquipmentTables.DungeonBag)
            return null;
        return ItemIdAtSlot(slot);
    }

    private int MaterialLevel(int itemId) =>
        _progress.ItemEnhancements.TryGetValue(itemId, out var enhancement) ? enhancement.Level : 0;

    private int WalletBalance(int currency) => currency switch
    {
        1 => _progress.Cash,
        16 => _progress.Mira,
        _ => _progress.ExtraCurrencies.GetValueOrDefault(currency),
    };

    /// <summary>UITransmuteCost's per-slot amount: ceil(rate * amount), never less than one.</summary>
    private static int ScaledCost(float rate, int amount)
    {
        var scaled = (int)Math.Ceiling(rate * amount);
        return scaled == 0 ? 1 : scaled;
    }

    /// <summary>
    /// The item goes back to the bag and its remaining wear count travels with it, because the bag
    /// cell is rebuilt from that count on the client's next look.
    /// </summary>
    private void ReturnToBag(PlayerProgress.WornEquipment worn)
    {
        AddItem(worn.ItemId, 1);
        _progress.ItemWearCounts[worn.ItemId] = worn.EquippedTimes;
        if (worn.Level == 0 && worn.Xp == 0) _progress.ItemEnhancements.Remove(worn.ItemId);
        else _progress.ItemEnhancements[worn.ItemId] = new PlayerProgress.ItemEnhancement(worn.Level, worn.Xp);
    }

    private IReadOnlyList<SyncChannels.Reply> WearChanged(PlayerProgress.RoleEquipment record, bool paid)
    {
        IReadOnlyList<SyncChannels.Reply> pushes = paid ? ResourceReplies() : [BackpackReply()];
        return
        [
            .. pushes,
            new(RpcChannels.S2C_PlayerBackpack, WearEquipmentReply, IntArgs: [0], EchoId: true),
            RoleRefresh(record.RoleId),
        ];
    }

    private static IReadOnlyList<SyncChannels.Reply> WearRefused() =>
        [new(RpcChannels.S2C_PlayerBackpack, WearEquipmentReply, IntArgs: [BackpackRefused],
            EchoId: true)];

    /// <summary>
    /// HandleSellItem reads the second uint32 as the errno; the first is not inspected on this path,
    /// so a refusal has to be [0, non-zero] or the client would treat it as a successful sale.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> SellRefused() =>
        [new(RpcChannels.S2C_PlayerBackpack, SellReply, IntArgs: [0, 1],
            EchoId: true)];

    private static IReadOnlyList<SyncChannels.Reply> UpgradeRefused(int errno) =>
        [new(RpcChannels.S2C_PlayerBackpack, UpgradeEquipmentReply, IntArgs: [0, (uint)errno],
            EchoId: true)];

    /// <summary>
    /// Command 98's first uint32 is the same BackpackRpcErrno gate as the wear reply. A non-zero
    /// value returns before the client reads lvUp, so a refusal dispatches no event at all.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> WorkshopRefused() =>
        [new(RpcChannels.S2C_PlayerBackpack, UpgradeEnhanceReply, IntArgs: [BackpackRefused],
            EchoId: true)];

    /// <summary>The same gate for command 100: a refusal dispatches no event, a success the result id.</summary>
    private static IReadOnlyList<SyncChannels.Reply> RecreateRefused() =>
        [new(RpcChannels.S2C_PlayerBackpack, RecreateEquipmentReply, IntArgs: [BackpackRefused],
            EchoId: true)];

    private static bool CanPay(
        EquipmentTables.Cost cost, int cash, int mira, Dictionary<int, int> extras,
        Dictionary<int, int> items, out int failure)
    {
        if (cost.Currencies.Any(pair => Balance(pair.Id) < pair.Amount))
        {
            failure = UpgradeNotEnoughCurrency;
            return false;
        }
        if (cost.Items.Any(pair => items.GetValueOrDefault(pair.Id) < pair.Amount))
        {
            failure = UpgradeNotEnoughItems;
            return false;
        }
        failure = UpgradeSuccess;
        return true;

        int Balance(int currency) => currency switch
        {
            1 => cash,
            16 => mira,
            _ => extras.GetValueOrDefault(currency),
        };
    }

    private void SpendEquipmentCost(EquipmentTables.Cost cost)
    {
        foreach (var (type, amount) in cost.Currencies) AddCurrency(type, -amount);
        foreach (var (id, amount) in cost.Items) AddItem(id, -amount);
    }

    private PlayerProgress.RoleEquipment? EquipmentOf(string uid) =>
        int.TryParse(uid, out var roleId) && _progress.OwnedRoles.Contains(roleId) &&
        _progress.Equipment.TryGetValue(roleId, out var record)
            ? record
            : null;
}
