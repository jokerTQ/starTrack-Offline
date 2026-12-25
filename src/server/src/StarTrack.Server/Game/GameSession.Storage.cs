using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 仓库↔背包: BackpackRpcCmd 25, answered by cmd 26 and one 145 change frame.
///
/// The transfer panel sends the source and target <c>BackpackType</c> (1 Dungeon, 2 Storage), the
/// source slot id it saw and the amount; every other backpack command reads its errno from
/// intargs[0], so both the success and the refusal carry one. The client keeps a
/// <c>_waitForExchangeReply</c> flag until the 26 arrives, which is why a missing answer makes the
/// button look dead on every later click.
///
/// Only ordinary stacks move: soul and remains stacks never reach the transfer panel's backpack
/// list (they are served in bags 9/6), and quartz cells are already warehouse-only. The same item id
/// may sit in the bag and the warehouse at once, so this moves counts between the two maps rather
/// than relocating a single stack.
/// </summary>
public sealed partial class GameSession
{
    private const uint ExchangeRequest = 25;
    private const uint ExchangeReply = 26;

    /// <summary>BackpackRpcErrno has only Success/CooldownNotOver; any non-zero reads as a refusal.</summary>
    private const int ExchangeRefused = 1;

    private IReadOnlyList<SyncChannels.Reply> Exchange(int source, int target, int slotId, int amount)
    {
        if (amount <= 0 || source == target ||
            target is not (EquipmentTables.TransferredDungeonBag or EquipmentTables.TransferredStorageBag))
            return ExchangeRefusedReply();

        int itemId;
        if (source == EquipmentTables.TransferredDungeonBag)
        {
            if (slotId < EquipmentTables.PlainItemSlotBase) return ExchangeRefusedReply();
            itemId = slotId - EquipmentTables.PlainItemSlotBase;
            if (!_progress.Items.TryGetValue(itemId, out var have) || have < amount ||
                !IsPlainBagItem(itemId) ||
                (!_progress.StorageItems.ContainsKey(itemId) &&
                 BackpackRows.IsFull(_progress, BackpackRows.Storage)))
                return ExchangeRefusedReply();
            if (have == amount) _progress.Items.Remove(itemId);
            else _progress.Items[itemId] = have - amount;
            _progress.StorageItems[itemId] = _progress.StorageItems.GetValueOrDefault(itemId) + amount;
        }
        else
        {
            if (slotId < EquipmentTables.StorageItemSlotBase) return ExchangeRefusedReply();
            itemId = slotId - EquipmentTables.StorageItemSlotBase;
            if (!_progress.StorageItems.TryGetValue(itemId, out var have) || have < amount ||
                (!_progress.Items.ContainsKey(itemId) &&
                 BackpackRows.IsFull(_progress, BackpackRows.Dungeon)))
                return ExchangeRefusedReply();
            if (have == amount) _progress.StorageItems.Remove(itemId);
            else _progress.StorageItems[itemId] = have - amount;
            _progress.Items[itemId] = _progress.Items.GetValueOrDefault(itemId) + amount;
        }

        return
        [
            BackpackReply(),
            new(RpcChannels.S2C_PlayerBackpack, ExchangeReply, IntArgs: [0], EchoId: true),
        ];
    }

    /// <summary>
    /// The bags a warehouse stack can come from or go to. Soul and remains stacks are served in the
    /// typed bags whose panels never offer the exchange button, so a request naming one is stale.
    /// </summary>
    private static bool IsPlainBagItem(int itemId) =>
        !BackpackRows.IsSoulItem(itemId) && !IdentifyTables.IsRemains(itemId);

    /// <summary>
    /// The client's error branch reads intargs[0] and dispatches the same event 9 the success path
    /// does, so a refusal still releases the transfer panel's waiting flag.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> ExchangeRefusedReply() =>
        [new(RpcChannels.S2C_PlayerBackpack, ExchangeReply, IntArgs: [ExchangeRefused], EchoId: true)];
}
