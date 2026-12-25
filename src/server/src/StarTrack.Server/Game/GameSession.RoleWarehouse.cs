using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 仓库扩容: what one press on the 「扩充」 button buys, and the ceiling it is pressed against.
///
/// The client owns the arithmetic it shows: <c>MaxNumber = _additionalNumber + _maxNumber</c> and
/// <c>MaxCapacity = _additionalNumber + 300</c> (PlayerRole.cs:85-87), and its 队员 label reads
/// <c>RolePool.Count/MaxNumber</c> (RoleExpandButton.cs:88). Two panels send the same request and differ
/// only in how many rungs they ask for -- the role panel presses once, for 5 格 at 70 游击士币
/// (RoleExpandButton.cs:53,60,66), and the 抽卡 button presses twice when the roster is already past its
/// 上限, for 10 格 at 140 (UIGachaLotteryButton.cs:640-643,848-849). Same 14 币/格 either way, so the step
/// and the price ride on the request's [times] rather than on which panel asked.
///
/// The reply is the new base, not the new total: HandleServerExpand assigns intargs[0] straight to
/// <c>_maxNumber</c> (PlayerRole.cs:566-571), and the panel's 上限 adds the grant back on, so a server
/// that sent the sum would count <c>additionalNumber</c> twice.
///
/// Both gates run before the wallet moves, and both are the panels' own readings of the same two numbers:
/// the role panel stops at 已达上限 (msg 1152) once MaxNumber reaches MaxCapacity, and the 抽卡 button only
/// offers its rung if MaxNumber + 10 is still inside the ceiling, else msg 83 (整理队员). One comparison
/// covers them, because a rung that lands past the ceiling is exactly the rung the second panel would not
/// offer -- and from a base of 100 in steps of 5 the walk ends on 300 without overshooting.
///
/// A refusal is still an answer. Expand latches <c>RoleRpcClickFlag.Expand</c> before it sends and only
/// HandleServerExpand clears it, and that handler also dispatches the event 12 that RoleExpandButton and
/// the 抽卡 button both wait on to unregister their "RoleExpand" spinner -- silence would leave the button
/// dead and the panel loading until the account logged in again.
/// </summary>
public sealed partial class GameSession
{
    private const uint ExpandReq = 264;
    private const uint ExpandReply = 520;
    private const int WarehouseSlots = 5;
    private const int WarehousePrice = 70;

    /// <summary>
    /// intargs[0] is how many rungs to buy. The shipped client only ever sends 1 or 2, and PlayerRole
    /// turns a 0 into a 1 before it sends (PlayerRole.cs:945-955), so the same guard goes here.
    /// </summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleExpand(RpcMessage rpc)
    {
        if (rpc.Cmd() != ExpandReq) return [];

        var times = Math.Max((int)rpc.UintArgs(1).FirstOrDefault(), 1);
        var expanded = _progress.RoleMaxNumber + times * WarehouseSlots;
        var price = times * WarehousePrice;
        // The walk is compared in the panel's own space, MaxNumber against MaxCapacity: the two differ
        // by additionalNumber on both sides, so a base comparison would let a grant push the ceiling
        // aside and land the rung past the 上限 the label reads.
        if (expanded + _progress.RoleAdditionalNumber > _progress.RoleWarehouseCeiling || Cash < price)
            return [ExpandAnswer(_progress.RoleMaxNumber)];

        AddCurrency(1, -price);
        _progress.RoleMaxNumber = expanded;
        return [CurrencyReply(1), ExpandAnswer(expanded)];
    }

    private static SyncChannels.Reply ExpandAnswer(int maxNumber) =>
        new(RpcChannels.S2C_PlayerRole, ExpandReply, IntArgs: [(uint)maxNumber]);
}
