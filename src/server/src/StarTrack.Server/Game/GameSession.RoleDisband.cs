using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 队员解雇: retiring characters the player selected, and paying out what their rows are worth.
///
/// Two panels send this, and they differ only in how the uids arrive. 「解雇」 hands one string per
/// character (PlayerRole.cs:957-964 -> cmd 265); 「一键解雇」 joins its whole list with commas into a
/// single string (PlayerRole.cs:966-976 -> cmd 272). Everything after that is the same walk, and the
/// batch path is the reason no cap belongs here: DisbandRule caps only what a finger taps
/// (_MAX_NUMBER_TO_DISBAND is read in RoleSelected, DisbandRule.cs:38-48), while ButtonAllDisbandOnClick
/// appends straight to SelectedRoles (EditDisband.cs:211-224) -- which is how CN17 loses 17 characters in
/// the one step its record writes as 63→46.
///
/// The payout is a sum of one design column, in the direction the reply proves: 521 carries
/// intargs = [人数, 米拉] (PlayerRole.cs:570-577) into msg 7622 「解编 {0}位成员，获得 {1}米拉」, and the
/// panel's own preview line adds RoleData.Disband for each selection (EditDisband.cs:299-308), so the
/// answer can only be the same column the client read. Nothing gates the price: a 咪西 is 100 米拉 and the
/// starter 202 is 1600 because their rows say so.
///
/// The server's gate is the three things only it knows -- that the account holds the uid, that the row
/// flags ConsumeOnDisband (RoleData.cs:1629 folds it from the design table the export read), and that the
/// player has not locked the card (DisbandRule.cs:107, which 260 now puts in server state instead of only
/// in the client's copy). The rest of DisbandRule.cs is a panel's own grey-out, and each half of it has no
/// state here to check against: every role this server syncs is role_type 0, and the behaviours
/// the other gates read -- 在队/远征/工房/舱室/连续接战/无尽之塔 -- are written on the client from its own
/// state, not from a field of the sync (BehaviorInfo.IsInTeam reads a `behavior` this server always sends
/// empty, Team.SyncTeamOrder only keeps four starters and four substitutes). 远征/工房/舱室 are those
/// subsystems' own gates to add when they get state.
///
/// A refusal is still an answer: Disband latches RoleRpcClickFlag.Disband before it sends and only
/// HandleServerDisband clears it, and that handler reads intargs[1] before it dispatches the event
/// EditDisband waits on to close its loading. So the failure frame is [0, 0] -- the dialog reads it as
/// 「解编 0位成员，获得 0米拉。」, which is exactly what happened.
/// </summary>
public sealed partial class GameSession
{
    private const uint DisbandReq = 265;
    private const uint AllDisbandReq = 272;
    private const uint DisbandReply = 521;

    /// <summary>One uid per string: the 解雇 panel's selection list.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleDisband(RpcMessage rpc) =>
        rpc.Cmd() != DisbandReq ? [] : Disband(rpc.JsonArgs(0));

    /// <summary>One comma-joined list in the first string: the 一键解雇 panel's whole filtered roster.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleAllDisband(RpcMessage rpc) =>
        rpc.Cmd() != AllDisbandReq
            ? []
            : Disband((rpc.JsonArgs(0).FirstOrDefault() ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries));

    private IReadOnlyList<SyncChannels.Reply> Disband(IEnumerable<string> request)
    {
        var uids = new List<int>();
        foreach (var uid in request)
        {
            // Half a list is not half a dismissal: every check runs before the first character is retired,
            // because consuming is permanent and the panel cannot un-select what 562 already removed.
            // A locked card is on that list because both panels' own filters read the flag
            // (UIDisband.cs:221, EditDisband.cs:220) and DisbandRule.cs:107 refuses it.
            if (!int.TryParse(uid, out var pid) ||
                !_progress.OwnedRoles.Contains(pid) || uids.Contains(pid) ||
                _progress.IsRoleLocked(pid) ||
                _progress.IsKizunaMember(pid) || _progress.HasKizunaMembers(pid) ||
                !RoleConsumeTables.Consumable(_progress.DesignOf(pid), RoleConsumeTables.Disband) ||
                !RoleConsumeTables.WorthDismissing(RoleConsumeTables.RowFor(_progress.DesignOf(pid))))
                return DisbandRefused;
            uids.Add(pid);
        }
        if (uids.Count == 0) return DisbandRefused;

        var mira = uids.Sum(pid => RoleConsumeTables.MiraOf(_progress.DesignOf(pid)));
        var replies = new List<SyncChannels.Reply>();
        foreach (var pid in uids) replies.AddRange(Consume(pid));
        AddCurrency(16, mira);
        replies.AddRange(ResourceReplies());
        // Nothing else re-sends the team, so the row the removed characters were in has to go out or the
        // client keeps a uid the account no longer owns.
        replies.Add(TeamOrderReply());
        replies.Add(new(RpcChannels.S2C_PlayerRole, DisbandReply, IntArgs: [(uint)uids.Count, (uint)mira]));
        return replies;
    }

    /// <summary>[人数, 米拉] -- both read unconditionally by HandleServerDisband, so both are owed.</summary>
    private static readonly IReadOnlyList<SyncChannels.Reply> DisbandRefused =
        [new(RpcChannels.S2C_PlayerRole, DisbandReply, IntArgs: [0, 0])];
}
