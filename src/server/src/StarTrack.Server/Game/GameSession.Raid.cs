using System.Globalization;
using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Game;

/// <summary>
/// 联战 (共斗) Raid: rooms, teams, ready/start and each member's BOSS battle.
///
/// The client's PlayerRaid channel speaks sint32 on both sides: request cmd in sint32[0], int args
/// in sint32[1], string args in string[0]. Replies are therefore always built with
/// <c>CmdIsSint32: true</c>.
///
/// Sync strategy: the client never sends 256 on its own (RequestServerRoomSync has no caller), so
/// the server pushes <c>512 sync_roominfo</c> ([RaidRoomData JSON, RoomMemberDic JSON, ""]) to
/// every online member after any lobby change, and the create/join replies carry the same payload
/// because their handlers read strargs[0]/[1] directly.
///
/// Battle: the packaged client has no networked battle sync for raids, so 开战 costs each member
/// the stage's AP, arms their own raid battle and pushes 229 ShowLoading; each client answers 117
/// and fights the same BOSS roster with its own 职业 + 前锋/辅助 team. A win pays boxWin 共斗徽章
/// (currency 87, inferred — see RaidTables) to each member's own account.
/// </summary>
public sealed partial class GameSession
{
    // RaidRpcRequestCmd / RaidRpcReplyCmd
    private const uint RaidSyncReq = 256;
    private const uint RaidSearchReq = 257;
    private const uint RaidCreateReq = 258;
    private const uint RaidJoinReq = 259;
    private const uint RaidLeaveReq = 260;
    private const uint RaidRemoveReq = 261;
    private const uint RaidModifyReq = 262;
    private const uint RaidModifyTeamReq = 336;
    private const uint RaidReadyStartReq = 337;

    private const uint RaidSyncReply = 512;
    private const uint RaidSearchReply = 528;
    private const uint RaidCreateReply = 529;
    private const uint RaidJoinReply = 530;
    private const uint RaidLeaveReply = 531;
    private const uint RaidRemoveReply = 532;
    private const uint RaidModifyReply = 533;
    private const uint RaidModifyTeamReply = 592;
    private const uint RaidReadyStartReply = 593;
    private const uint RaidErrorReply = 65535;

    private const int RaidDescMaxLength = 24;

    private bool _raidBattlePending;
    private RaidBattlePlan? _raidPlan;
    private long _lastRaidSearchTicks;

    private sealed record RaidBattlePlan(string RoomUid, int Stage, int Difficulty, int EnemyLevel, int Job,
        int MainPid, int SupportPid, int EnemyCount);

    internal bool RaidBattlePending => _raidBattlePending;

    private readonly OpeningBattleScript _raidBattle = new();
    internal OpeningBattleScript RaidBattle => _raidBattle;

    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleRaidRequestAsync(RpcMessage rpc, CancellationToken ct)
    {
        if (!_ownProfilePublished) PublishOwnProfile();
        ct.ThrowIfCancellationRequested();
        await Task.CompletedTask.ConfigureAwait(false);
        var cmd = rpc.SintArgs(0).Count > 0 ? (uint)rpc.SintArgs(0)[0] : 0u;
        var ints = rpc.SintArgs(1);
        var strs = rpc.JsonArgs(0);
        var uid = SocialUid();

        switch (cmd)
        {
            case RaidSyncReq:
                return SyncRoomReply(uid);
            case RaidSearchReq:
                return SearchRooms(ints);
            case RaidCreateReq:
                return CreateRoom(uid, ints, strs);
            case RaidJoinReq:
                return JoinRoom(uid, strs);
            case RaidLeaveReq:
                return LeaveRoom(uid);
            case RaidRemoveReq:
                return RemoveMember(uid, ints);
            case RaidModifyReq:
                return ModifyRoom(uid, ints, strs);
            case RaidModifyTeamReq:
                return ModifyTeam(uid, ints, strs);
            case RaidReadyStartReq:
                return ReadyOrStart(uid);
            default:
                return [RaidError(RaidStore.Errors.RoomDataBad)];
        }
    }

    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleRaidRequestAsync(RpcMessage rpc)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        return await HandleRaidRequestAsync(rpc, cts.Token).ConfigureAwait(false);
    }

    // ------------------------------------------------------------------ wire helpers

    private static SyncChannels.Reply RaidFrame(uint cmd, int[]? sint = null, string[]? json = null) =>
        new(RpcChannels.S2C_PlayerRaid, cmd, SintArgs: sint ?? [], Json: json ?? [], CmdIsSint32: true);

    private static SyncChannels.Reply RaidError(int textId) => RaidFrame(RaidErrorReply, [textId]);

    private static Dictionary<string, object?> RaidRoomWire(RaidStore.RoomState room, int memberCount) => new()
    {
        ["level"] = room.Level,
        ["room_uid"] = room.RoomUid,
        ["stage"] = room.Stage,
        ["condition"] = room.Condition,
        ["enter_key"] = room.EnterKey,
        ["owner_uid"] = room.OwnerUid,
        ["fighting"] = room.Fighting,
        ["room_desc"] = room.Desc,
        ["member_count"] = memberCount,
    };

    private static Dictionary<string, object?> RaidRoleWire(int pid, int level) => new()
    {
        ["id"] = pid,
        ["level"] = Math.Max(1, level),
        ["attr_bonus"] = 0,
    };

    private static (string RoomJson, string MemberJson) RaidJson(RaidStore.Snapshot snapshot)
    {
        var roomJson = JsonSerializer.Serialize(RaidRoomWire(snapshot.Room, snapshot.Members.Count));
        var members = new Dictionary<string, object?>();
        for (var index = 0; index < snapshot.Members.Count; index++)
        {
            var member = snapshot.Members[index];
            var roles = new Dictionary<string, object?>();
            if (member.MainPid > 0) roles["1"] = RaidRoleWire(member.MainPid, member.MainLevel);
            if (member.SupportPid > 0) roles["2"] = RaidRoleWire(member.SupportPid, member.SupportLevel);
            members[index.ToString(CultureInfo.InvariantCulture)] = new Dictionary<string, object?>
            {
                ["index"] = index,
                ["name"] = member.Name,
                ["job"] = member.Job,
                ["ready"] = member.Ready,
                ["simple_role_data_list"] = roles,
            };
        }
        var memberJson = JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["room_member_list"] = members,
        });
        return (roomJson, memberJson);
    }

    private static SyncChannels.Reply RaidSyncFrame(RaidStore.Snapshot snapshot)
    {
        var (roomJson, memberJson) = RaidJson(snapshot);
        return RaidFrame(RaidSyncReply, [], [roomJson, memberJson, ""]);
    }

    private static SyncChannels.Reply RaidRoomDataFrame(uint cmd, RaidStore.Snapshot snapshot)
    {
        var (roomJson, memberJson) = RaidJson(snapshot);
        return RaidFrame(cmd, [], [roomJson, memberJson, ""]);
    }

    private static void PushRaidSync(RaidStore.Snapshot snapshot)
    {
        var frame = RaidSyncFrame(snapshot);
        foreach (var member in snapshot.Members) PushToAccount(member.Account, frame);
    }

    private static void PushRaidLeave(string account, int textId = 0)
    {
        if (account.Length == 0) return;
        PushToAccount(account, textId > 0 ? RaidFrame(RaidLeaveReply, [textId]) : RaidFrame(RaidLeaveReply));
    }

    // ------------------------------------------------------------------ validation helpers

    private string RaidGuildUid() => _progress.Guild.HasGuild ? GuildUidOf(Account) : "";

    /// <summary>Validates the account's saved raid team; 0 means usable.</summary>
    private int ValidateOwnTeam(RaidStore.TeamState team, bool requireComplete)
    {
        if (team.Job == 0 && team.MainPid == 0 && team.SupportPid == 0)
            return requireComplete ? RaidStore.Errors.TeamIncomplete : 0;
        if (team.Job is < 1 or > 4) return RaidStore.Errors.JobBad;
        if (team.MainPid <= 0 || team.SupportPid <= 0) return RaidStore.Errors.TeamIncomplete;
        if (team.MainPid == team.SupportPid) return RaidStore.Errors.RoleBad;
        return ValidateRolePair(team.MainPid, team.SupportPid);
    }

    private int ValidateRolePair(int mainPid, int supportPid)
    {
        if (!_progress.OwnedRoles.Contains(mainPid) || !_progress.OwnedRoles.Contains(supportPid))
            return RaidStore.Errors.RoleBad;
        var mainDesign = _progress.DesignOf(mainPid);
        var supportDesign = _progress.DesignOf(supportPid);
        if (mainDesign == 0 || supportDesign == 0) return RaidStore.Errors.RoleBad;
        if (_progress.RoleFamily(mainPid) == _progress.RoleFamily(supportPid))
            return RaidStore.Errors.RoleBad;
        return 0;
    }

    /// <summary>Rejects a job or a character family another member already brought into the room.</summary>
    private static int RoomDuplicateError(RaidStore.Snapshot snapshot, string uid, int job,
        int mainFamily, int supportFamily)
    {
        foreach (var other in snapshot.Members)
        {
            if (other.Uid == uid) continue;
            if (other.Job == job) return RaidStore.Errors.TeamDuplicate;
            if (mainFamily != 0 && (other.MainFamily == mainFamily || other.SupportFamily == mainFamily))
                return RaidStore.Errors.TeamDuplicate;
            if (supportFamily != 0 && (other.MainFamily == supportFamily || other.SupportFamily == supportFamily))
                return RaidStore.Errors.TeamDuplicate;
        }
        return 0;
    }

    private int ValidateRoomArgs(int stage, int difficulty, int condition, string desc)
    {
        if (RaidTables.StageOf(stage) is null) return RaidStore.Errors.RoomDataBad;
        if (RaidTables.ApOf(stage, difficulty) < 0) return RaidStore.Errors.DifficultyBad;
        if (condition <= 0 || (condition & ~7) != 0) return RaidStore.Errors.RoomDataBad;
        if (string.IsNullOrWhiteSpace(desc)) return RaidStore.Errors.RoomNameBlank;
        if (desc.Trim().Length > RaidDescMaxLength) return RaidStore.Errors.NameTooLong;
        return 0;
    }

    private RaidStore.TeamState OwnTeam()
    {
        var team = RaidStore.TeamOf(SocialUid());
        if (team.MainPid > 0 && _progress.OwnedRoles.Contains(team.MainPid))
        {
            team.MainLevel = Math.Max(1, _progress.RoleLevel(team.MainPid));
            team.MainFamily = _progress.RoleFamily(team.MainPid);
        }
        if (team.SupportPid > 0 && _progress.OwnedRoles.Contains(team.SupportPid))
        {
            team.SupportLevel = Math.Max(1, _progress.RoleLevel(team.SupportPid));
            team.SupportFamily = _progress.RoleFamily(team.SupportPid);
        }
        return team;
    }

    // ------------------------------------------------------------------ lobby commands

    private IReadOnlyList<SyncChannels.Reply> SyncRoomReply(string uid)
    {
        var snapshot = RaidStore.SnapshotOfUid(uid);
        if (snapshot is null) return [RaidFrame(RaidSyncReply)];
        return [RaidSyncFrame(snapshot)];
    }

    private IReadOnlyList<SyncChannels.Reply> SearchRooms(IReadOnlyList<int> ints)
    {
        var now = DateTime.UtcNow.Ticks;
        if (_lastRaidSearchTicks != 0 && now - _lastRaidSearchTicks < TimeSpan.TicksPerSecond)
            return [RaidError(RaidStore.Errors.SearchTooOften)];
        _lastRaidSearchTicks = now;

        var stage = ints.Count > 0 ? ints[0] : 0;
        var difficulty = ints.Count > 1 ? ints[1] : 0;
        var condition = ints.Count > 2 ? ints[2] : 0;
        if (stage != 0 && RaidTables.StageOf(stage) is null) return [RaidError(RaidStore.Errors.RoomDataBad)];

        var dropped = RaidStore.PruneIdle();
        foreach (var member in dropped) PushRaidLeave(member.Account, 200010955);

        var results = RaidStore.Search(stage, difficulty, condition);
        var list = new Dictionary<string, object?>();
        for (var index = 0; index < results.Count; index++)
            list[(index + 1).ToString(CultureInfo.InvariantCulture)] =
                RaidRoomWire(results[index].Room, results[index].Members.Count);
        var json = JsonSerializer.Serialize(new Dictionary<string, object?> { ["search_result"] = list });
        return [RaidFrame(RaidSearchReply, [], [json])];
    }

    private IReadOnlyList<SyncChannels.Reply> CreateRoom(string uid, IReadOnlyList<int> ints, IReadOnlyList<string> strs)
    {
        var stage = ints.Count > 0 ? ints[0] : 0;
        var difficulty = ints.Count > 1 ? ints[1] : 0;
        var condition = ints.Count > 2 ? ints[2] : 0;
        var desc = (strs.Count > 0 ? strs[0] : "").Trim();
        var error = ValidateRoomArgs(stage, difficulty, condition, desc);
        if (error != 0) return [RaidError(error)];

        var team = OwnTeam();
        error = ValidateOwnTeam(team, requireComplete: true);
        if (error != 0) return [RaidError(error)];

        var result = RaidStore.Create(uid, Account, PlayerDisplayName, RaidGuildUid(), stage, difficulty,
            condition, desc, team);
        if (result.Error != 0 || result.Room is null) return [RaidError(result.Error)];
        return [RaidRoomDataFrame(RaidCreateReply, result.Room)];
    }

    private IReadOnlyList<SyncChannels.Reply> JoinRoom(string uid, IReadOnlyList<string> strs)
    {
        var key = (strs.Count > 0 ? strs[0] : "").Trim();
        if (key.Length == 0) return [RaidError(RaidStore.Errors.RoomBad)];
        var team = OwnTeam();
        var teamError = ValidateOwnTeam(team, requireComplete: true);
        if (teamError != 0) return [RaidError(teamError)];

        var result = RaidStore.Join(uid, Account, PlayerDisplayName, RaidGuildUid(), key, team);
        if (result.Error != 0 || result.Room is null) return [RaidError(result.Error)];
        // Everyone in the room repaints: the joiner from the 530 payload, the others from this push.
        PushRaidSync(result.Room);
        return [RaidRoomDataFrame(RaidJoinReply, result.Room)];
    }

    private IReadOnlyList<SyncChannels.Reply> LeaveRoom(string uid)
    {
        var outcome = RaidStore.Leave(uid);
        if (outcome.Error != 0) return [RaidError(outcome.Error)];
        foreach (var member in outcome.Notify) PushRaidLeave(member.Account, 200010908);
        if (!outcome.Disbanded && outcome.RoomUid.Length > 0 &&
            RaidStore.SnapshotByRoomUid(outcome.RoomUid) is { } remaining)
            PushRaidSync(remaining);
        return [RaidFrame(RaidLeaveReply)];
    }

    private IReadOnlyList<SyncChannels.Reply> RemoveMember(string uid, IReadOnlyList<int> ints)
    {
        var arg = ints.Count > 0 ? ints[0] : 0;
        var outcome = RaidStore.RemoveMember(uid, arg - 1);
        if (outcome.Error != 0 || outcome.Room is null) return [RaidError(outcome.Error != 0 ? outcome.Error : RaidStore.Errors.RoomDataBad)];
        if (outcome.Removed is not null) PushRaidLeave(outcome.Removed.Account, 200010952);
        PushRaidSync(outcome.Room);
        return [RaidFrame(RaidRemoveReply)];
    }

    private IReadOnlyList<SyncChannels.Reply> ModifyRoom(string uid, IReadOnlyList<int> ints, IReadOnlyList<string> strs)
    {
        var stage = ints.Count > 0 ? ints[0] : 0;
        var difficulty = ints.Count > 1 ? ints[1] : 0;
        var condition = ints.Count > 2 ? ints[2] : 0;
        var desc = (strs.Count > 0 ? strs[0] : "").Trim();
        var error = ValidateRoomArgs(stage, difficulty, condition, desc);
        if (error != 0) return [RaidError(error)];

        var result = RaidStore.Modify(uid, stage, difficulty, condition, desc);
        if (result.Error != 0 || result.Room is null) return [RaidError(result.Error)];
        PushRaidSync(result.Room);
        return [RaidFrame(RaidModifyReply)];
    }

    private IReadOnlyList<SyncChannels.Reply> ModifyTeam(string uid, IReadOnlyList<int> ints, IReadOnlyList<string> strs)
    {
        var job = ints.Count > 0 ? ints[0] : 0;
        if (job is < 1 or > 4) return [RaidError(RaidStore.Errors.JobBad)];
        if (!int.TryParse(strs.Count > 0 ? strs[0] : "", NumberStyles.Integer, CultureInfo.InvariantCulture, out var mainPid) ||
            !int.TryParse(strs.Count > 1 ? strs[1] : "", NumberStyles.Integer, CultureInfo.InvariantCulture, out var supportPid))
            return [RaidError(RaidStore.Errors.RoleBad)];
        var roleError = ValidateRolePair(mainPid, supportPid);
        if (roleError != 0) return [RaidError(roleError)];

        var mainFamily = _progress.RoleFamily(mainPid);
        var supportFamily = _progress.RoleFamily(supportPid);
        var mainLevel = _progress.RoleLevel(mainPid);
        var supportLevel = _progress.RoleLevel(supportPid);
        var snapshot = RaidStore.SnapshotOfUid(uid);
        if (snapshot is not null)
        {
            if (snapshot.Room.Fighting) return [RaidError(RaidStore.Errors.RoomFighting)];
            if (snapshot.MemberOf(uid) is { Ready: true }) return [RaidError(RaidStore.Errors.TeamLockedReady)];
            var duplicate = RoomDuplicateError(snapshot, uid, job, mainFamily, supportFamily);
            if (duplicate != 0) return [RaidError(duplicate)];
        }

        var saved = RaidStore.SaveTeam(uid, job, mainPid, supportPid, mainLevel, supportLevel,
            mainFamily, supportFamily);
        if (saved.Error != 0) return [RaidError(saved.Error)];
        if (saved.Room is not null) PushRaidSync(saved.Room);
        return [RaidFrame(RaidModifyTeamReply)];
    }

    // ------------------------------------------------------------------ ready / start

    private IReadOnlyList<SyncChannels.Reply> ReadyOrStart(string uid)
    {
        var snapshot = RaidStore.SnapshotOfUid(uid);
        if (snapshot is null) return [RaidError(RaidStore.Errors.RoomBad)];
        if (snapshot.Room.Fighting) return [RaidError(RaidStore.Errors.RoomFighting)];
        return snapshot.IsOwner(uid) ? StartRoom(uid) : ToggleReady(uid, snapshot);
    }

    private IReadOnlyList<SyncChannels.Reply> ToggleReady(string uid, RaidStore.Snapshot snapshot)
    {
        var member = snapshot.MemberOf(uid);
        if (member is null) return [RaidError(RaidStore.Errors.RoomBad)];
        var team = OwnTeam();
        var teamError = ValidateOwnTeam(team, requireComplete: true);
        if (teamError != 0)
            return [RaidError(teamError == RaidStore.Errors.TeamIncomplete ? RaidStore.Errors.ReadyTeamIncomplete : teamError)];
        if (member.Job != team.Job || member.MainPid != team.MainPid || member.SupportPid != team.SupportPid)
        {
            // Team changed outside the room panel: sync it into the slot before readying.
            RaidStore.SaveTeam(uid, team.Job, team.MainPid, team.SupportPid, team.MainLevel, team.SupportLevel,
                team.MainFamily, team.SupportFamily);
            snapshot = RaidStore.SnapshotOfUid(uid) ?? snapshot;
            member = snapshot.MemberOf(uid) ?? member;
        }
        foreach (var other in snapshot.Members)
        {
            if (other.Uid == uid) continue;
            if (member.Job == other.Job) return [RaidError(RaidStore.Errors.ReadyJobDuplicate)];
            if (member.MainFamily != 0 && (other.MainFamily == member.MainFamily || other.SupportFamily == member.MainFamily))
                return [RaidError(RaidStore.Errors.ReadyRoleDuplicate)];
            if (member.SupportFamily != 0 && (other.MainFamily == member.SupportFamily || other.SupportFamily == member.SupportFamily))
                return [RaidError(RaidStore.Errors.ReadyRoleDuplicate)];
        }
        var result = RaidStore.ToggleReady(uid);
        if (result.Error != 0 || result.Room is null) return [RaidError(result.Error)];
        PushRaidSync(result.Room);
        return [RaidFrame(RaidReadyStartReply)];
    }

    private IReadOnlyList<SyncChannels.Reply> StartRoom(string uid)
    {
        var initial = RaidStore.SnapshotOfUid(uid);
        if (initial is null) return [RaidError(RaidStore.Errors.RoomBad)];
        // A member who has not readied blocks the start even if their socket just dropped; a ready
        // member who is no longer connected is pruned below so the remaining party can still go.
        foreach (var member in initial.Members)
        {
            if (!initial.IsOwner(member.Uid) && !member.Ready)
                return [RaidError(RaidStore.Errors.MemberNotReady)];
        }
        var pruned = RaidStore.PruneOffline(uid, account => GateService.Find(account) is not null);
        if (pruned.Error != 0 || pruned.Room is null) return [RaidError(pruned.Error)];
        var snapshot = pruned.Room;
        if (snapshot.Members.Count == 0) return [RaidError(RaidStore.Errors.StartFailed)];
        var cost = RaidTables.ApOf(snapshot.Room.Stage, snapshot.Room.Level);
        if (cost < 0) return [RaidError(RaidStore.Errors.DifficultyBad)];

        var jobs = new HashSet<int>();
        var families = new HashSet<int>();
        foreach (var member in snapshot.Members)
        {
            if (!snapshot.IsOwner(member.Uid) && !member.Ready)
                return [RaidError(RaidStore.Errors.MemberNotReady)];
            if (member.Job is < 1 or > 4 || member.MainPid <= 0 || member.SupportPid <= 0)
                return [RaidError(RaidStore.Errors.ReadyTeamIncomplete)];
            if (!jobs.Add(member.Job)) return [RaidError(RaidStore.Errors.ReadyJobDuplicate)];
            foreach (var family in new[] { member.MainFamily, member.SupportFamily })
            {
                if (family == 0) continue;
                if (!families.Add(family)) return [RaidError(RaidStore.Errors.ReadyRoleDuplicate)];
            }
        }

        var sessions = new Dictionary<string, GameSession>(StringComparer.OrdinalIgnoreCase);
        foreach (var member in snapshot.Members)
        {
            var session = string.Equals(member.Account, Account, StringComparison.OrdinalIgnoreCase)
                ? this
                : GateService.Find(member.Account)?.Session;
            if (session is null) return [RaidError(RaidStore.Errors.StartFailed)];
            if (session.ActionPool().Ap < cost) return [RaidError(RaidStore.Errors.ApNotEnough)];
            sessions[member.Account] = session;
        }

        var begun = RaidStore.BeginFight(uid);
        if (begun.Error != 0 || begun.Room is null)
            return [RaidError(begun.Error != 0 ? begun.Error : RaidStore.Errors.StartFailed)];
        var begunSnapshot = begun.Room;

        var replies = new List<SyncChannels.Reply> { RaidFrame(RaidReadyStartReply) };
        foreach (var member in begunSnapshot.Members)
        {
            var session = sessions[member.Account];
            session.PayActionAp(cost);
            session.ArmRaidBattle(begunSnapshot.Room, member);
            if (!string.Equals(member.Account, Account, StringComparison.OrdinalIgnoreCase))
            {
                PushToAccount(member.Account, RaidSyncFrame(begunSnapshot));
                PushToAccount(member.Account, session.ActionEnergyUpdate());
                PushToAccount(member.Account,
                    new SyncChannels.Reply(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
            }
            else
            {
                replies.Add(RaidSyncFrame(begunSnapshot));
                replies.Add(session.ActionEnergyUpdate());
                replies.Add(new SyncChannels.Reply(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]));
            }
        }
        return replies;
    }

    // ------------------------------------------------------------------ raid battle

    private void ArmRaidBattle(RaidStore.RoomState room, RaidStore.MemberState member)
    {
        _raidBattlePending = true;
        _raidPlan = new RaidBattlePlan(room.RoomUid, room.Stage, room.Level,
            RaidTables.LevelOf(room.Stage, room.Level), member.Job, member.MainPid, member.SupportPid,
            RaidTables.RosterOf(room.Stage, room.Level).Count);
    }

    /// <summary>
    /// The member's own 2-character board: the team picked in 联战编成 (前锋 + 辅助) faces the
    /// stage/difficulty BOSS roster on the shared layout, using the ordinary PvE monster-growth
    /// caliber every authored fight runs through.
    /// </summary>
    internal OpeningBattleCast.Cast? RaidCast()
    {
        if (!_raidBattlePending || _raidPlan is null) return null;
        var plan = _raidPlan;
        if (!_progress.OwnedRoles.Contains(plan.MainPid) || !_progress.OwnedRoles.Contains(plan.SupportPid))
            return null;
        var roles = RaidTables.RosterOf(plan.Stage, plan.Difficulty);
        if (roles.Count == 0) return null;
        var party = new[] { plan.MainPid, plan.SupportPid };
        var levels = new Dictionary<int, int>
        {
            [plan.MainPid] = Math.Max(1, _progress.RoleLevel(plan.MainPid)),
            [plan.SupportPid] = Math.Max(1, _progress.RoleLevel(plan.SupportPid)),
        };
        var cells = TrainingBattleCast.CellsFor(roles);
        var enemies = new BattleRosters.Enemy[roles.Count];
        for (var index = 0; index < roles.Count; index++)
            enemies[index] = new BattleRosters.Enemy(roles[index], plan.EnemyLevel,
                cells[index].X, cells[index].Y, 1, [], [], 1);
        var mobGroup = RaidTables.MobGroupOf(plan.Stage, plan.Difficulty);
        var roster = new BattleRosters.Roster(
            $"raid:{plan.Stage}:{plan.Difficulty}", mobGroup, RaidScene, Math.Max(1, plan.EnemyLevel), enemies,
            Source: "raid");
        var cast = BoardLibrary.BuildCast(roster, party, levels, "", designOf: _progress.DesignOf);
        if (cast is null) return null;
        cast = WithOwnedKits(cast);
        return OpeningBattleCast.WithDeploymentAndParty(cast, _progress.DeploymentOf(_progress.TeamSelect), roster.Party);
    }

    internal const int RaidScene = 221;

    /// <summary>
    /// 107 on a raid battle. The room reopens (ready flags cleared); a win pays the stage's
    /// boxWin 共斗徽章 to this account only, the other members settle their own fights.
    /// </summary>
    internal IReadOnlyList<SyncChannels.Reply> CompleteRaidBattle(bool won, bool retreated)
    {
        if (!_raidBattlePending || _raidPlan is null) return [];
        var plan = _raidPlan;
        _raidBattlePending = false;
        _raidPlan = null;
        var replies = new List<SyncChannels.Reply>();
        var snapshot = RaidStore.EndMemberFight(SocialUid());
        if (snapshot is not null)
        {
            replies.Add(RaidSyncFrame(snapshot));
            foreach (var member in snapshot.Members)
            {
                if (string.Equals(member.Account, Account, StringComparison.OrdinalIgnoreCase)) continue;
                PushToAccount(member.Account, RaidSyncFrame(snapshot));
            }
        }
        if (!won) return replies;
        var badge = RaidTables.RewardBadgeOf(plan.Stage, plan.Difficulty);
        if (badge > 0)
        {
            AddCurrency(RaidTables.BadgeCurrency, badge);
            replies.Add(CurrencyReply(RaidTables.BadgeCurrency));
        }
        RecordBattleWin(replies, plan.EnemyCount);
        return replies;
    }
}