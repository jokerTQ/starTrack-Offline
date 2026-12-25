using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 商城: the sync that states what exists for sale, and the one purchase the client can actually send.
///
/// The catalogue is not the client's to decide. <c>MallData.SetData</c> clears its pages and rebuilds
/// them from <c>goods_dic</c>, so this frame is the difference between a row nobody can buy and a row
/// nobody can see -- and the row's own columns still drive every number the panel prints beside it.
/// Both halves come out of the same export, which is the only way the price the confirm dialog shows
/// can be trusted to be the price the server debits.
///
/// What is left is the short list of things a private server is allowed to sell. Real-money rows never
/// reach this file: <c>RequestBuy</c> drops the request unless the Bili or Mars SDK is on
/// (PlayerMall.cs:169-179), so a currency-0 row is not refused, it is never asked. Of the 游击士币 rows,
/// <c>blockedOn</c> takes out the ones whose box pays a drop table or whose purchase the original server
/// followed up with a trigger or a bonus mail -- effects nothing here can run, and taking the coin to
/// deliver only half a box is worse than not listing the row.
///
/// The refusal vocabulary is the client's own. An error frame's second int is read as a row id and
/// looked up before the message is chosen (PlayerMall.cs:289-293), so an id the client was never given
/// throws inside the handler and no dialog appears at all: <see cref="MallRefuse"/> sends the id only for
/// rows in the catalogue it would build right now. That is also why a sync is never answered with 65535
/// -- 255 is the login waiter's interrupt code, and this reply is what login step 143 blocks on.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>MallRpcRequestCmd. 3 (RequestRecord) is a Bili SDK callback and never sent without one.</summary>
    private const uint MallSyncReq = 1;
    private const uint MallBuyReq = 2;

    /// <summary>MallRpcReplyCmd, the ids <c>OnClientCmdReceived</c> dispatches on.</summary>
    private const uint MallSyncReply = 257;
    private const uint MallBuyReply = 258;
    private const uint MallGrantReply = 259;
    private const uint MallErrorReply = 65535;

    /// <summary>
    /// MallRpcErrno, restricted to the four this file can mean. 1026 SyncError describes a server that
    /// failed to build the frame and 1031 a bonus mail the export never lists, while 255 CooldownNotOver
    /// is also the sync waiter's interrupt -- answering any request with it would break login rather than
    /// explain itself.
    /// </summary>
    private const int MallErrPeriod = 1027;
    private const int MallErrTimes = 1028;
    private const int MallErrGoods = 1029;
    private const int MallErrCurrency = 1030;

    /// <summary>
    /// The sync's first int is <c>PlayerMall.MonthlyCharge</c>, which only <c>PanelAgeWarning</c> reads:
    /// it compares a minor's monthly spend against 500000/2000000 to lock further payment. Nothing here
    /// takes real money, so 0 is not a placeholder but the true figure.
    /// </summary>
    private const int MallMonthlyCharge = 0;

    /// <summary>
    /// <c>handle_order</c> and <c>time_limit_starting_time</c> both default to 0. The first is added
    /// straight onto <c>BuyTimes</c> (MallData.cs:41), so a non-zero would silently shrink the stock the
    /// panel shows; it means an order the original server had taken but not yet settled, and a purchase
    /// that moves money and goods in one handler is never in that state. The second only matters for a
    /// per-player countdown, and the export asserts <c>holding_time</c> is 0 on every shipped row.
    /// </summary>
    private const int MallNoPendingOrder = 0;

    public IReadOnlyList<SyncChannels.Reply> HandleMallRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            return rpc.Cmd(MallSyncReq) switch
            {
                // The panel re-requests this on its own open and after three error codes, so it has to
                // answer the same way every time rather than only once.
                MallSyncReq => [MallSyncFrame()],
                MallBuyReq => BuyMallGoods(rpc.SintArgs(1)),
                _ => [],
            };
        }
    }

    /// <summary>
    /// Sync(1) <c>[]</c>. One frame, one string: <c>HandleSyncDataReplyCmd</c> pops <c>strargs[0]</c>
    /// unguarded and only dispatches the event login is waiting on if it deserialises, so this reply is
    /// never refused -- a refusal here is a hung login.
    /// </summary>
    private SyncChannels.Reply MallSyncFrame()
    {
        var epoch = ServerClock.WireEpoch;
        var goods = MallTables.Listed(epoch).ToDictionary(
            row => row.Id.ToString(CultureInfo.InvariantCulture),
            row => (object)new
            {
                id = row.Id,
                buy_times = MallBoughtCount(row.Id),
                handle_order = MallNoPendingOrder,
                time_limit_starting_time = MallNoPendingOrder,
            });

        return new SyncChannels.Reply(RpcChannels.S2C_PlayerMall, MallSyncReply,
            SintArgs: [MallMonthlyCharge],
            Json: [JsonSerializer.Serialize(new { goods_dic = goods })],
            CmdIsSint32: true);
    }

    /// <summary>
    /// Buy(2) <c>[row_id, times, price, currency_type]</c>, and the second is not a quantity:
    /// <c>UIMallItem.RunPay</c> hands over the row's own <c>BuyTimes</c>, so one click is one purchase
    /// and that number is the client's statement of what it thinks it has already bought.
    ///
    /// The gates run in the order their refusals are useful. An id the panel was never given, a price
    /// that disagrees with the design row, and a stale count all mean the two sides are looking at
    /// different data -- and every one of them leaves the wallet alone, because a client that has
    /// mispriced the click would otherwise be charged for a box it did not ask for.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> BuyMallGoods(IReadOnlyList<int> ints)
    {
        var rowId = MallIntAt(ints, 0);
        var claimed = MallIntAt(ints, 1);
        var price = MallIntAt(ints, 2);
        var currency = MallIntAt(ints, 3);
        var epoch = ServerClock.WireEpoch;

        if (MallTables.RowFor(rowId) is not { IsSellable: true } row)
            return MallRefuse(MallErrGoods, null);
        if (!row.IsOpen(epoch))
            return MallRefuse(MallErrPeriod, null);
        // The dialog the player just confirmed prints the design row's price and currency, so a request
        // that disagrees with either is not the click this frame is paying for.
        if (price != row.Price || currency != row.CurrencyType)
            return MallRefuse(MallErrGoods, rowId);

        var bought = MallBoughtCount(rowId);
        if (claimed != bought || !row.HasStock(bought))
            return MallRefuse(MallErrTimes, rowId);
        if (WalletBalance(row.CurrencyType) < row.Price)
            return MallRefuse(MallErrCurrency, rowId);

        var grants = new List<SyncChannels.Reply>();
        AddCurrency(row.CurrencyType, -row.Price);
        _progress.MallBought[rowId] = bought + 1;
        foreach (var entry in row.Contents)
            switch (entry.Type)
            {
                case 1: AddCurrency(entry.Id, entry.Amount); break;
                case 2: AddItem(entry.Id, entry.Amount); break;
                case 3: GrantRole(entry.Id, entry.Amount, grants); break;
            }

        // 258 opens the SDK and dispatches nothing, so the visible half is 259's 已获得 dialog and the
        // pushes underneath it; the fresh sync last is what turns the panel's remaining count down.
        return
        [
            new(RpcChannels.S2C_PlayerMall, MallBuyReply, SintArgs: [rowId], Json: [], CmdIsSint32: true),
            .. grants,
            .. ResourceReplies(),
            new(RpcChannels.S2C_PlayerMall, MallGrantReply, SintArgs: [rowId], Json: [], CmdIsSint32: true),
            MallSyncFrame(),
        ];
    }

    private int MallBoughtCount(int rowId) => _progress.MallBought.GetValueOrDefault(rowId);

    private static int MallIntAt(IReadOnlyList<int> ints, int index) => index < ints.Count ? ints[index] : 0;

    /// <summary>
    /// <c>[errno]</c>, plus <c>[rowId]</c> only when the row is in the catalogue this server would build
    /// right now. The handler reads the second int before it chooses a message and dereferences the
    /// lookup, so an id from outside the catalogue loses the dialog as well as the purchase -- which is
    /// why 1027 and 1029 travel alone and the two codes that can name a listed row carry it.
    /// </summary>
    private static IReadOnlyList<SyncChannels.Reply> MallRefuse(int errno, int? rowId) =>
        [new SyncChannels.Reply(RpcChannels.S2C_PlayerMall, MallErrorReply,
            SintArgs: rowId is null ? [errno] : [errno, rowId.Value],
            Json: [], CmdIsSint32: true)];
}
