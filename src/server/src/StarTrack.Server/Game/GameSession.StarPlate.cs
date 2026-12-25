using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 星盘: the socket board inside 角色详情. Two commands, no reply of their own.
///
/// `PlayerStarPlate` keeps a StarPlateData per uid and never asks for one -- there is no request command,
/// only change(1) and open(2) -- so the server answers every request by pushing the whole plate back
/// (S2C 1 `updateStarPlateData`, strings=[uid, json]). That is also how a refusal is expressed: the push
/// carries the unchanged plate, and the panel redraws what it actually has.
///
/// The client's own gate is `CostHandler.IsResourceEnough(openSlotCostId)` before it even sends
/// (UISlotSkillGroupList.cs:126-133), and opening sends *two* requests back to back -- open(2) then
/// change(1) -- so the second one has to see the first one's write. Both are handled here in arrival
/// order, on the same connection.
///
/// What the server owns is deliberately small: which LINE groups this role group has, which of them are
/// open, and which one is selected. Sockets, stones, element sums and the attribute total all belong to
/// the star_stone ledger and are pushed as empty for now.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>StarPlateCleintRpcCmd.updateStarPlateData.</summary>
    private const uint StarPlateUpdate = 1;
    /// <summary>StarPlateServerRpcCmd.changeChooseSlotSkillGroup / openSlotSkillGroup.</summary>
    private const uint StarPlateChange = 1;
    private const uint StarPlateOpen = 2;

    public IReadOnlyList<SyncChannels.Reply> HandleStarPlateRequest(RpcMessage rpc)
    {
        if (rpc.Index != RpcChannels.C2S_PlayerStarPlate) return [];
        var command = rpc.Cmd();
        var slot = (int)rpc.Arg(1);
        if (!int.TryParse(rpc.JsonArgs(0).FirstOrDefault(), out var pid) ||
            !_progress.OwnedRoles.Contains(pid))
            return [];

        var roleGroup = AdvanceTables.RoleGroupOf(_progress.DesignOf(pid));
        if (roleGroup == 0) return [];
        var plate = _progress.StarPlateOf(pid, roleGroup);

        switch (command)
        {
            case StarPlateOpen:
                OpenStarPlateLine(plate, slot);
                break;
            case StarPlateChange:
                ChooseStarPlateLine(plate, slot);
                break;
            default:
                return [];
        }
        return [StarPlatePush(pid, plate)];
    }

    /// <summary>
    /// Opening one LINE. The cost row is the design's (`star_plate.openSlotCostId`), and 100 of the 654
    /// lines price an all-zero row -- those open for free, which is not the same as "no row".
    /// </summary>
    private void OpenStarPlateLine(PlayerProgress.StarPlateProgress plate, int slot)
    {
        if (slot <= 0 || plate.OpenSlots.Contains(slot)) return;
        if (StarPlateTables.LineOf(plate.RoleGroup, slot) is not { } line) return;
        if (StarPlateTables.CostOf(line.cost) is not { } cost || !IsStarPlateCostAffordable(cost)) return;
        SpendStarPlateCost(cost);
        plate.OpenSlots.Add(slot);
    }

    /// <summary>Choosing a LINE the account has not opened keeps the current one; 0 is 「なし」.</summary>
    private static void ChooseStarPlateLine(PlayerProgress.StarPlateProgress plate, int slot)
    {
        if (slot == 0) plate.ChooseSlot = 0;
        else if (plate.OpenSlots.Contains(slot)) plate.ChooseSlot = slot;
    }

    /// <summary>
    /// Every owned character's plate, for the login push. Runs after the 导力器 sync (256) for the same
    /// reason the offline build hooks it there: the client's dispatcher is up by then and the player has
    /// not opened 角色详情 yet.
    ///
    /// A plate the account never touched is pushed from a throwaway object, not written into the save --
    /// a login should not create a row per character just to say "nothing open".
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> StarPlateSyncPushes()
    {
        var replies = new List<SyncChannels.Reply>();
        foreach (var pid in _progress.OwnedRoles.Order())
        {
            var roleGroup = AdvanceTables.RoleGroupOf(_progress.DesignOf(pid));
            if (roleGroup == 0) continue;
            var plate = _progress.StarPlates.GetValueOrDefault(pid)
                        ?? new PlayerProgress.StarPlateProgress(pid) { RoleGroup = roleGroup };
            replies.Add(StarPlatePush(pid, plate));
        }
        return replies;
    }

    private SyncChannels.Reply StarPlatePush(int pid, PlayerProgress.StarPlateProgress plate) =>
        new(RpcChannels.S2C_PlayerStarPlate, StarPlateUpdate, Json: [pid.ToString(), StarPlateJson(plate)]);

    /// <summary>
    /// StarPlateData as the client deserializes it.
    ///
    /// Two sums, two scopes -- the sources agree on this (review report §15.2): the seven elements only
    /// count the sockets of the **selected** LINE (`activeSlot`), because that is the set a LINE skill's
    /// requirement is checked against; the stat total counts **every** socketed stone, which is what the
    /// panel shows and what RoleData adds through PlayerStarPlate.GetAttrs.
    ///
    /// The two element maps are always present: `GetSumElement` hands `allStoneElementSumList` straight
    /// to the panel, and the client only seeds 1..7 itself when it had no data at all.
    /// </summary>
    internal string StarPlateJson(PlayerProgress.StarPlateProgress plate)
    {
        var open = new JsonObject();
        foreach (var slot in plate.OpenSlots.Order()) open[slot.ToString()] = 1;

        var stones = new JsonObject();
        var attrSums = new SortedDictionary<int, int>();
        var elementSums = new int[8];
        var line = StarPlateTables.LineOf(plate.RoleGroup, plate.ChooseSlot);
        foreach (var (socket, sid) in plate.Sockets.OrderBy(pair => pair.Key))
        {
            if (!_progress.StarStones.TryGetValue(sid, out var stone) || stone.ItemId == 0) continue;
            stones[socket.ToString()] = StarStoneUid(stone);
            foreach (var (attrId, value) in stone.Attrs)
                attrSums[attrId] = attrSums.GetValueOrDefault(attrId) + value;
            if (line is null || !line.active.Contains(socket)) continue;
            foreach (var pair in StarStoneTables.StoneOf(stone.DesignId)?.elements ?? [])
                if (pair.Length >= 2) elementSums[pair[0]] += pair[1];
        }

        var elements = new JsonObject();
        for (var element = 1; element <= 7; element++) elements[element.ToString()] = elementSums[element];
        var attrs = new JsonObject();
        foreach (var (attrId, value) in attrSums)
            attrs[attrId.ToString()] = new JsonObject
            {
                ["id"] = attrId,
                ["value_type"] = 1,
                ["value"] = value,
            };

        var payload = new JsonObject
        {
            ["role_group_id"] = plate.RoleGroup,
            ["choose_slot_skill_group_id"] = plate.ChooseSlot,
            ["star_stone_list"] = stones,
            ["star_stone_element_type_list"] = new JsonObject(),
            ["open_slot_skill_group_list"] = open,
            ["all_stone_element_sum_tbl"] = elements,
            ["attr_sum_list"] = attrs,
        };
        return payload.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
    }

    private bool IsStarPlateCostAffordable(StarPlateTables.Cost cost) =>
        cost.currencies.All(pair => pair.Length >= 2 && HasCurrency(pair[0], pair[1])) &&
        cost.items.All(pair => pair.Length >= 2 && ItemCount(pair[0]) >= pair[1]);

    private void SpendStarPlateCost(StarPlateTables.Cost cost)
    {
        foreach (var pair in cost.currencies)
            if (pair.Length >= 2) AddCurrency(pair[0], -pair[1]);
        foreach (var pair in cost.items)
            if (pair.Length >= 2) AddItem(pair[0], -pair[1]);
    }
}
