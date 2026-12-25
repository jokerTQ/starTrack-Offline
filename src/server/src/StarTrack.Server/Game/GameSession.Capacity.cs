using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 背包/仓库扩容 (BackpackRpcCmd 29/30). The Item tab's + button prices the click itself (70 BC,
/// +1 dungeon slot or +5 warehouse slots) and only asks the server to execute it; the cap it reads
/// from the info rows is server state. The row also carries the purchase count and limit, so the
/// client's own CanBuyCapacity gate and this handler agree on the same ladder.
/// </summary>
public sealed partial class GameSession
{
    private const uint BuyCapacityRequest = 29;
    private const uint BuyCapacityReply = 30;

    private IReadOnlyList<SyncChannels.Reply> BuyCapacity(int bagType)
    {
        var backpack = bagType == BackpackRows.Dungeon;
        var storage = bagType == BackpackRows.Storage;
        if (!backpack && !storage) return CapacityRefusedReply();

        var buys = backpack ? _progress.BackpackBuys : _progress.StorageBuys;
        var limit = backpack ? BackpackRows.BackpackBuyLimit : BackpackRows.StorageBuyLimit;
        if (buys >= limit || _progress.Cash < BackpackRows.CapacityBuyCost)
            return CapacityRefusedReply();

        AddCurrency(1, -BackpackRows.CapacityBuyCost);
        if (backpack) _progress.BackpackBuys++;
        else _progress.StorageBuys++;

        return
        [
            CurrencyReply(1),
            BackpackReply(),
            new(RpcChannels.S2C_PlayerBackpack, BuyCapacityReply, IntArgs: [0, 0], EchoId: true),
        ];
    }

    /// <summary>
    /// HandleBuyBackpackCapacity reads intargs[1] and draws message 7606 on a non-zero value; intargs[0]
    /// is the generic backpack errno the dispatcher checks first.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> CapacityRefusedReply() =>
        [new(RpcChannels.S2C_PlayerBackpack, BuyCapacityReply, IntArgs: [0, 1], EchoId: true)];
}
