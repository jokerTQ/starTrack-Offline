using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 辅佐编成 (kizuna) -- the 辅佐官 save from PanelKizuna.
///
/// PlayerRole.ModifyKizunaMember (:780-790) latches RoleRpcClickFlag.ModifyKizunaMember and sends 268
/// with strargs[0] = [leader uid, member uids...]. The panel's minor Loading is registered before
/// the send and only HandleModifyKizunaMembers' event 16 removes it, so every request -- including
/// a malformed or refused one -- has to be answered with 524. On success the payload is the
/// KizunaModifyData the handler deserializes: role_uid, old_members, new_members, score_list and
/// group_id_list, aligned slot for slot with new_members. The client applies it to its own RoleData
/// and calls OnConstructRole on the leader, which replays the same kizuna_base_addition arithmetic
/// the server composes for battles.
///
/// Validation mirrors KizunaRule/KizunaTeamMenuRule so a request the panel should never send cannot
/// corrupt the save: the leader is owned, not a 非正规 row and not already serving as someone else's
/// 辅佐官; members are owned, distinct, not in the same role family as the leader or each other, not
/// currently in a team, not 非正规, not already a leader with members of its own, not assigned to a
/// different leader, and never more than kizuna_unlock[leader rarity].
/// </summary>
public sealed partial class GameSession
{
    private const uint ModifyKizunaReq = 268;
    private const uint ModifyKizunaReply = 524;

    private static readonly IReadOnlyList<SyncChannels.Reply> KizunaRefused =
        [new(RpcChannels.S2C_PlayerRole, ModifyKizunaReply, IntArgs: [0])];

    public IReadOnlyList<SyncChannels.Reply> HandleRoleModifyKizuna(RpcMessage rpc) =>
        rpc.Cmd() != ModifyKizunaReq ? [] : ModifyKizuna(rpc.JsonArgs(0));

    internal IReadOnlyList<SyncChannels.Reply> ModifyKizuna(IReadOnlyList<string> request)
    {
        if (request.Count == 0 || !int.TryParse(request[0], out var leader) ||
            !_progress.OwnedRoles.Contains(leader) ||
            BattleTiming.NonRegular(_progress.DesignOf(leader)) ||
            _progress.IsKizunaMember(leader))
            return KizunaRefused;

        var limit = KizunaTables.UnlockCount(BattleTiming.RarityOf(_progress.DesignOf(leader)));
        if (limit <= 0) return KizunaRefused;

        var members = new List<int>();
        var families = new HashSet<int> { _progress.RoleFamily(leader) };
        foreach (var uid in request.Skip(1))
        {
            if (!int.TryParse(uid, out var pid) || pid == leader || members.Contains(pid) ||
                !_progress.OwnedRoles.Contains(pid) ||
                BattleTiming.NonRegular(_progress.DesignOf(pid)) ||
                (_progress.IsKizunaMember(pid) && _progress.KizunaAssistOf(pid) != leader) ||
                _progress.HasKizunaMembers(pid) ||
                IsInTeam(pid) ||
                !families.Add(_progress.RoleFamily(pid)) ||
                members.Count >= limit)
                return KizunaRefused;
            members.Add(pid);
        }

        var oldMembers = _progress.RoleKizunaMembers(leader).ToArray();
        _progress.SetKizunaMembers(leader, members);

        var newUids = members.Select(member => member.ToString()).ToArray();
        var scores = members.Select(member => RoleStats.ScoreWithoutKizuna(_progress, member)).ToArray();
        var groupIds = members
            .Select(member => AdvanceTables.RoleGroupOf(_progress.DesignOf(member))).ToArray();
        var payload = JsonSerializer.Serialize(new
        {
            role_uid = leader.ToString(),
            old_members = oldMembers.Select(member => member.ToString()).ToArray(),
            new_members = newUids,
            score_list = scores,
            group_id_list = groupIds,
        });
        return
        [
            new(RpcChannels.S2C_PlayerRole, ModifyKizunaReply, IntArgs: [1], Json: [payload]),
        ];
    }

    /// <summary>Whether a role sits on either row of any saved team preset (behavior ids 2/3 the client filters on).</summary>
    private bool IsInTeam(int pid)
    {
        for (var team = 1; team <= StarterData.TeamBoards; team++)
            if (TeamOrderPids(team).Contains(pid) || _progress.SupportSlots(team).Contains(pid)) return true;
        return false;
    }
}
