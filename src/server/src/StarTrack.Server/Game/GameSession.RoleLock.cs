using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 队员锁定: the one grey-out of the three consume panels whose state this server can hold by itself.
///
/// Three panels write it and all three write it the same way: they diff their own cards against the lock
/// they drew them with, apply the new flag to the client's copy first, then send every changed edge in one
/// request (PanelCharInfo.cs:452-459 and :797, UIRoleMenu.cs:335-358, EditTeam.cs:195-211, all through
/// PlayerRole.cs:925-943). The dictionary is keyed by the pool key the login sync's <c>roles_data</c> used
/// -- the character's instance pid, which is the same number as its uid -- and its values are the new
/// flags, so a press is a batch of up-and-down edges rather than one tap's intent.
///
/// 516 is the same shape and the client reads it as the authority: HandleServerSetLocked writes
/// <c>RolePool[key].locked = value</c> straight over the optimistic copy it applied before it sent
/// (PlayerRole.cs:551-562), so the echo is what pulls a card back when the server will not hold what the
/// panel promised. It indexes the pool unguarded, so an entry for a uid the client no longer has would
/// throw inside dispatch -- the answer only ever names what this account owns.
///
/// Unlike 261/265/272, nothing latches a button here: <c>RoleRpcClickFlag</c> has no SetLocked member and
/// no handler clears one, so a request the server drops leaves the panel live and repaints from event 11
/// when an echo does arrive. A press that names nothing the account holds therefore gets no answer, rather
/// than a frame the client would read as a verdict about characters it has never seen.
///
/// The flag pays for itself on the other three cuts: TrainingRule.cs:225, DisbandRule.cs:107 and
/// RoleReturnRule.cs:71 all refuse a locked character -- the feed seat and the dismissal list, never the
/// base being trained (TrainingRule reads <c>BaseRole</c> for everything else) -- and 261/265/272 now read
/// that gate from server state instead of trusting the panel's.
/// </summary>
public sealed partial class GameSession
{
    private const uint SetLockedReq = 260;
    private const uint SetLockedReply = 516;

    /// <summary>strargs[0] is a JSON object of pool key to new flag, the way PlayerRole.cs:941 writes it.</summary>
    public IReadOnlyList<SyncChannels.Reply> HandleRoleSetLocked(RpcMessage rpc)
    {
        if (rpc.Cmd() != SetLockedReq ||
            !TryReadLockChanges(rpc.JsonArgs(0).FirstOrDefault(), out var changes))
            return [];

        var accepted = changes.Where(pair => _progress.OwnedRoles.Contains(pair.Key)).ToDictionary(
            pair => pair.Key, pair => pair.Value);
        if (accepted.Count == 0) return [];

        foreach (var (roleId, locked) in accepted)
            if (locked) _progress.LockedRoles.Add(roleId);
            else _progress.LockedRoles.Remove(roleId);
        return [new(RpcChannels.S2C_PlayerRole, SetLockedReply,
            Json: [JsonSerializer.Serialize(accepted)])];
    }

    /// <summary>
    /// A frame that is not the dictionary the client writes is not a lock: the empty bucket and a payload
    /// Newtonsoft would choke on both answer nothing, so no card flips on the strength of a request the
    /// panel could not have sent.
    /// </summary>
    private static bool TryReadLockChanges(string? json, out Dictionary<int, bool> changes)
    {
        changes = [];
        if (string.IsNullOrEmpty(json)) return false;
        try
        {
            changes = JsonSerializer.Deserialize<Dictionary<int, bool>>(json) ?? [];
        }
        catch (JsonException)
        {
            changes = [];
        }
        return changes.Count > 0;
    }
}
