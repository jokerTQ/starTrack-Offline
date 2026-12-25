using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 更换造型 -- UIAvatarMenu.ButtonChangeOnClick sends 270 with the picked avatar id and the pid,
/// then waits for 528 to clear RoleRpcClickFlag.AvatarChanging (PlayerRole.cs:792-802, :657-665).
/// The reply itself carries no role: the client re-reads PlayerRole.GetRole(uid) after the event,
/// so the new design row has to arrive as a 561 card first (OnRoleAvatarChangingReceived,
/// UIAvatarMenu.cs:197-205).
///
/// Switching moves only RoleDesigns[pid]. Level, experience, equipment, orbment and the craft
/// ledger are all keyed by pid or craft group, so they survive untouched -- the published rule for
/// 换装 is that the same-name craft levels, gear, proficiency and orbment carry over.
/// </summary>
public sealed partial class GameSession
{
    private const uint AvatarChangeReq = 270;
    private const uint AvatarChangeReply = 528;

    public IReadOnlyList<SyncChannels.Reply> HandleRoleAvatarChange(RpcMessage rpc) =>
        rpc.Cmd() != AvatarChangeReq
            ? []
            : ChangeAvatar((int)rpc.Arg(1), rpc.JsonArgs(0).FirstOrDefault() ?? "");

    private IReadOnlyList<SyncChannels.Reply> ChangeAvatar(int avatarId, string uid)
    {
        // A refusal still answers 528. The client latched its 更换 button before sending and only
        // this command clears it; silence would leave the whole 造型 menu permanently dead.
        var answer = new SyncChannels.Reply(
            RpcChannels.S2C_PlayerRole, AvatarChangeReply, IntArgs: [0], Json: [uid]);
        if (!int.TryParse(uid, out var pid) || !_progress.OwnedRoles.Contains(pid))
            return [answer];

        // The menu previews by mutating its RoleData reference in place. A refusal that answered only
        // 528 would make OnRoleAvatarChangingReceived re-read that same preview instead of the server
        // row, so every answer is preceded by the unchanged card.
        var card = RoleCardFor(pid, 561);
        if (_progress.RoleAvatarLevel(pid, avatarId) < 0) return [card, answer];
        var current = AdvanceTables.RoleOf(_progress.DesignOf(pid));
        if (current is null) return [card, answer];

        var target = AdvanceTables.AvatarTargetOf(
            current.role_group, current.avatar_switch_group, avatarId);
        if (target == 0 || target == _progress.DesignOf(pid)) return [card, answer];

        _progress.RoleDesigns[pid] = target;
        return [RoleCardFor(pid, 561), answer with { IntArgs = [1] }];
    }
}
