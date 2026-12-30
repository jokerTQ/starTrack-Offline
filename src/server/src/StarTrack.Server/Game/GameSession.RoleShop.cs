using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 角色交换店: the two requests the panel sends, and the one frame that reports a refusal.
///
/// getValidIds (273) is the whole list the panel draws: HandleValidIds iterates the ids, resolves each
/// in its own role_shop copy and blocks a row only on a quest gate, so an id the server never sends is
/// a character the panel never shows. The list follows each row's card-pool availability window only;
/// an owned character stays listed, because 指名召集 is also where spare copies are bought for star
/// ascension (hiding owned rows made a character such as 玲 vanish the moment she was pulled while
/// her pool was open).
///
/// exchange (272) carries [roleId, tab, inviteCount]. One copy costs the row's soul item x count, and
/// the current tab's coupon covers what the soul item cannot (FreeCoupon.cs:45-74: tab 0 pays item
/// 1000, tab 1 item 999, tab 2 has none). The client's own confirmation dialog settles on the coupon
/// amount the panel read for that tab, so the server prices the same tab from the same export.
/// inviteCount is the panel's own quantity picker (UICharExChangeCount, 1..affordable), so the
/// server charges `count x inviteCount` and lands that many copies; the roster check is the same
/// one the panel runs before it sends (`RolePool.Count + inviteCount <= MaxNumber`). A full roster is
/// refused with errno 142, which the client answers with msg 200002911 (PlayerRoleShop.cs:263-273).
///
/// The replies have no errno slot: success is cmd 528 with the role id in int bucket 0, which
/// onUpdate_RoleShop feeds to the notifier, and refusal is cmd 65535 [142]. The character's arrival
/// frames (561/514/145/522) go out before the 528, because the panel refreshes the row off the
/// backpack the arrival frame carries.
/// </summary>
public sealed partial class GameSession
{
    private const uint RoleShopValidIdsRequest = 273;
    private const uint RoleShopExchangeRequest = 272;

    private const uint RoleShopValidIdsReply = 529;
    private const uint RoleShopExchangeReply = 528;
    private const uint RoleShopErrorReply = 65535;

    /// <summary>RoleShopRpcErrno.NotInValidTime, the only errno the 1.2.8 panel shows a message for.</summary>
    private const int RoleShopNotInValidTime = 142;

    public IReadOnlyList<SyncChannels.Reply> HandleRoleShopRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            return rpc.Cmd() switch
            {
                RoleShopValidIdsRequest => [RoleShopIdsReply()],
                RoleShopExchangeRequest => ExchangeRole(rpc.UintArgs(1)),
                _ => [],
            };
        }
    }

    private SyncChannels.Reply RoleShopIdsReply()
    {
        var now = RoleShopTables.LocalNowKey();
        var ids = RoleShopTables.Rows
            .Where(row => RoleShopTables.IsAvailable(row, now))
            .Select(row => row.id)
            .ToArray();
        return new(RpcChannels.S2C_PlayerRoleShop, RoleShopValidIdsReply,
            Json: [JsonSerializer.Serialize(new { ids })]);
    }

    private IReadOnlyList<SyncChannels.Reply> ExchangeRole(IReadOnlyList<uint> args)
    {
        var roleId = args.Count > 0 ? (int)args[0] : 0;
        var tab = args.Count > 1 ? (int)args[1] : 0;
        var copies = args.Count > 2 ? (int)args[2] : 0;

        if (copies <= 0 ||
            RoleShopTables.RowForRole(roleId) is not { } row ||
            !RoleShopTables.IsAvailable(row, RoleShopTables.LocalNowKey()) ||
            _progress.OwnedRoles.Count + copies > _progress.RoleWarehouseSize)
            return RoleShopRefused;

        // The panel multiplies the per-copy price by its own count picker, so the server does too.
        var total = (long)row.count * copies;
        if (total > int.MaxValue) return RoleShopRefused;
        var cost = (int)total;
        var coupon = RoleShopTables.CouponFor(tab);
        var fromSoul = Math.Min(ItemCount(row.item), cost);
        var fromCoupon = cost - fromSoul;
        if (fromCoupon > 0 && (coupon == 0 || ItemCount(coupon) < fromCoupon))
            return RoleShopRefused;

        if (fromSoul > 0) AddItem(row.item, -fromSoul);
        if (fromCoupon > 0) AddItem(coupon, -fromCoupon);

        var replies = new List<SyncChannels.Reply>();
        GrantRole(roleId, copies, replies);
        // 每周成就 9222 「指名召集咪西30次」: the shop rows priced by an introduction letter are
        // the only 指名召集 path in this build, and one order can land several copies; the row
        // counts the 咪西 obtained, not the clicks. A gacha Mishy does not count.
        if (BattleTiming.NonRegular(roleId)) CreditMishyRecruit(copies);
        replies.Add(new(RpcChannels.S2C_PlayerRoleShop, RoleShopExchangeReply,
            IntArgs: [(uint)roleId]));
        return replies;
    }

    private static readonly IReadOnlyList<SyncChannels.Reply> RoleShopRefused =
        [new(RpcChannels.S2C_PlayerRoleShop, RoleShopErrorReply, IntArgs: [RoleShopNotInValidTime])];
}
