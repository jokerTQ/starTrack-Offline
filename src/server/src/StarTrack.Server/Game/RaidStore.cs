using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 联战 (共斗) Raid's shared cross-account world: the rooms in the lobby and each account's saved
/// two-character team.
///
/// The client's raid panel is a thin lobby: a player saves a 职业 + 前锋/辅助 team (336), creates,
/// searches, joins, edits or leaves a room (258/257/259/260/261/262) and the 房主 readies everyone
/// and starts (337). The server keeps every room in one process-wide store because members arrive
/// on different connections; each change fans a <c>512 sync_roominfo</c> push out to every online
/// member so their waiting room repaints without polling.
///
/// Teams survive a restart through <see cref="Configure"/>'s JSON file (uid -> job/main/support);
/// rooms themselves are live-only (a stalled room is pruned after <see cref="RoomIdleSeconds"/>,
/// matching the client's 房间闲置过久自动解散 copy).
/// </summary>
public static class RaidStore
{
    public const int MaxMembers = 4;
    public const int RoomIdleSeconds = 30 * 60;

    /// <summary>Error text ids from the client text table (used by every 65535 refusal frame).</summary>
    public static class Errors
    {
        public const int SearchTooOften = 200010901;
        public const int TeamDuplicate = 200010910;
        public const int TeamIncomplete = 200010914;
        public const int RoomNameBlank = 200010917;
        public const int RoomNotFound = 200010921;
        public const int RoomFighting = 200010922;
        public const int RoomFull = 200010923;
        public const int RoomBad = 200010924;
        public const int MemberOverflow = 200010925;
        public const int ReadyTeamIncomplete = 200010926;
        public const int ReadyRoleDuplicate = 200010927;
        public const int ReadyJobDuplicate = 200010928;
        public const int NameTooLong = 200010929;
        public const int ApNotEnough = 200010931;
        public const int MemberNotReady = 200010932;
        public const int RoomDataBad = 200010933;
        public const int DifficultyBad = 200010934;
        public const int JobBad = 200010935;
        public const int RoleBad = 200010936;
        public const int AlreadyInRoom = 200010937;
        public const int StartFailed = 200010938;
        public const int GuildOnly = 200010939;
        public const int FriendOnly = 200010940;
        public const int GuildOrFriendOnly = 200010941;
        public const int TeamLockedReady = 200010970;
    }

    public sealed class TeamState
    {
        public int Job { get; set; }
        public int MainPid { get; set; }
        public int SupportPid { get; set; }
        public int MainLevel { get; set; } = 1;
        public int SupportLevel { get; set; } = 1;
        public int MainFamily { get; set; }
        public int SupportFamily { get; set; }

        public bool IsComplete => Job is >= 1 and <= 4 && MainPid > 0 && SupportPid > 0 && MainPid != SupportPid;
    }

    public sealed class MemberState
    {
        public string Uid { get; set; } = "";
        public string Account { get; set; } = "";
        public string Name { get; set; } = "";
        public bool Ready { get; set; }
        public int Job { get; set; }
        public int MainPid { get; set; }
        public int SupportPid { get; set; }
        public int MainLevel { get; set; } = 1;
        public int SupportLevel { get; set; } = 1;
        public int MainFamily { get; set; }
        public int SupportFamily { get; set; }
    }

    public sealed class RoomState
    {
        public string RoomUid { get; set; } = "";
        public string EnterKey { get; set; } = "";
        public int Stage { get; set; }
        public int Level { get; set; }
        public int Condition { get; set; }
        public string OwnerUid { get; set; } = "";
        public string OwnerAccount { get; set; } = "";
        public string OwnerGuildUid { get; set; } = "";
        public string Desc { get; set; } = "";
        public bool Fighting { get; set; }
        public long ActivityTicks { get; set; }
        public List<MemberState> Members { get; set; } = new();
    }

    /// <summary>An immutable copy of one room and its member list, safe to serialise outside the lock.</summary>
    public sealed class Snapshot
    {
        public RoomState Room { get; init; } = new();
        public List<MemberState> Members { get; init; } = new();

        public MemberState? MemberOf(string uid) =>
            Members.FirstOrDefault(member => member.Uid == uid);

        public bool IsOwner(string uid) => uid.Length > 0 && Room.OwnerUid == uid;

        public Snapshot Copy() => new()
        {
            Room = new RoomState
            {
                RoomUid = Room.RoomUid, EnterKey = Room.EnterKey, Stage = Room.Stage, Level = Room.Level,
                Condition = Room.Condition, OwnerUid = Room.OwnerUid, OwnerAccount = Room.OwnerAccount,
                OwnerGuildUid = Room.OwnerGuildUid, Desc = Room.Desc, Fighting = Room.Fighting,
                ActivityTicks = Room.ActivityTicks,
            },
            Members = Members.Select(member => new MemberState
            {
                Uid = member.Uid, Account = member.Account, Name = member.Name, Ready = member.Ready,
                Job = member.Job, MainPid = member.MainPid, SupportPid = member.SupportPid,
                MainLevel = member.MainLevel, SupportLevel = member.SupportLevel,
                MainFamily = member.MainFamily, SupportFamily = member.SupportFamily,
            }).ToList(),
        };
    }

    public sealed record Result(int Error, Snapshot? Room);

    private sealed class PersistedDoc
    {
        public Dictionary<string, TeamState> teams { get; set; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static readonly Dictionary<string, RoomState> Rooms = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, TeamState> Teams = new(StringComparer.Ordinal);
    private static string _path = "";
    private static int _nextRoomId = 100001;

    /// <summary>Points the store at a team file and resets the live rooms. Null path = in-memory only (tests).</summary>
    public static void Configure(string? path)
    {
        lock (Gate)
        {
            _path = path ?? "";
            Rooms.Clear();
            Teams.Clear();
            _nextRoomId = 100001;
            if (_path.Length > 0 && File.Exists(_path))
            {
                try
                {
                    var doc = JsonSerializer.Deserialize<PersistedDoc>(File.ReadAllText(_path))
                        ?? new PersistedDoc();
                    foreach (var pair in doc.teams) Teams[pair.Key] = pair.Value;
                }
                catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
                {
                    // A corrupt team file starts empty rather than refusing to boot.
                }
            }
        }
    }

    private static void Flush()
    {
        if (_path.Length == 0) return;
        try
        {
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var tmp = _path + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(new PersistedDoc { teams = Teams }));
            File.Move(tmp, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Team persistence is best-effort; a failed write leaves the previous file readable.
        }
    }

    public static TeamState TeamOf(string uid)
    {
        lock (Gate)
        {
            return Teams.TryGetValue(uid, out var team)
                ? new TeamState
                {
                    Job = team.Job, MainPid = team.MainPid, SupportPid = team.SupportPid,
                    MainLevel = team.MainLevel, SupportLevel = team.SupportLevel,
                    MainFamily = team.MainFamily, SupportFamily = team.SupportFamily,
                }
                : new TeamState();
        }
    }

    /// <summary>Saves the account's team and mirrors it onto the account's room slot when it has one.</summary>
    public static Result SaveTeam(string uid, int job, int mainPid, int supportPid, int mainLevel, int supportLevel, int mainFamily, int supportFamily)
    {
        lock (Gate)
        {
            Teams[uid] = new TeamState
            {
                Job = job, MainPid = mainPid, SupportPid = supportPid,
                MainLevel = Math.Max(1, mainLevel), SupportLevel = Math.Max(1, supportLevel),
                MainFamily = mainFamily, SupportFamily = supportFamily,
            };
            Flush();
            var room = RoomOfLocked(uid);
            if (room is null) return new Result(0, null);
            var member = room.Members.FirstOrDefault(m => m.Uid == uid);
            if (member is not null)
            {
                member.Job = job;
                member.MainPid = mainPid;
                member.SupportPid = supportPid;
                member.MainLevel = Math.Max(1, mainLevel);
                member.SupportLevel = Math.Max(1, supportLevel);
                member.MainFamily = mainFamily;
                member.SupportFamily = supportFamily;
                member.Ready = false;
                room.ActivityTicks = DateTime.UtcNow.Ticks;
                return new Result(0, SnapshotLocked(room));
            }
            return new Result(0, null);
        }
    }

    private static RoomState? RoomOfLocked(string uid) =>
        Rooms.Values.FirstOrDefault(room => room.Members.Any(member => member.Uid == uid));

    private static Snapshot SnapshotLocked(RoomState room) => new()
    {
        Room = new RoomState
        {
            RoomUid = room.RoomUid, EnterKey = room.EnterKey, Stage = room.Stage, Level = room.Level,
            Condition = room.Condition, OwnerUid = room.OwnerUid, OwnerAccount = room.OwnerAccount,
            OwnerGuildUid = room.OwnerGuildUid, Desc = room.Desc, Fighting = room.Fighting,
            ActivityTicks = room.ActivityTicks,
        },
        Members = room.Members.Select(member => new MemberState
        {
            Uid = member.Uid, Account = member.Account, Name = member.Name, Ready = member.Ready,
            Job = member.Job, MainPid = member.MainPid, SupportPid = member.SupportPid,
            MainLevel = member.MainLevel, SupportLevel = member.SupportLevel,
                MainFamily = member.MainFamily, SupportFamily = member.SupportFamily,
        }).ToList(),
    };

    public static Snapshot? SnapshotOfUid(string uid)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(uid);
            return room is null ? null : SnapshotLocked(room);
        }
    }

    public static Snapshot? SnapshotByRoomUid(string roomUid)
    {
        lock (Gate)
        {
            return Rooms.TryGetValue(roomUid, out var room) ? SnapshotLocked(room) : null;
        }
    }

    public static Result Create(string uid, string account, string name, string guildUid, int stage, int level,
        int condition, string desc, TeamState team)
    {
        lock (Gate)
        {
            if (RoomOfLocked(uid) is not null) return new Result(Errors.AlreadyInRoom, null);
            var id = _nextRoomId.ToString();
            _nextRoomId++;
            var room = new RoomState
            {
                RoomUid = id,
                EnterKey = id,
                Stage = stage,
                Level = level,
                Condition = condition,
                OwnerUid = uid,
                OwnerAccount = account,
                OwnerGuildUid = guildUid,
                Desc = desc,
                Fighting = false,
                ActivityTicks = DateTime.UtcNow.Ticks,
            };
            room.Members.Add(new MemberState
            {
                Uid = uid, Account = account, Name = name, Ready = false,
                Job = team.Job, MainPid = team.MainPid, SupportPid = team.SupportPid,
                MainLevel = Math.Max(1, team.MainLevel), SupportLevel = Math.Max(1, team.SupportLevel),
                MainFamily = team.MainFamily, SupportFamily = team.SupportFamily,
            });
            Rooms[id] = room;
            return new Result(0, SnapshotLocked(room));
        }
    }

    /// <summary>Finds a room by its enter key; 0 means not found.</summary>
    public static Snapshot? SnapshotByKey(string key)
    {
        lock (Gate)
        {
            return Rooms.TryGetValue(key, out var room) ? SnapshotLocked(room) : null;
        }
    }

    public static Result Join(string uid, string account, string name, string guildUid, string enterKey,
        TeamState team)
    {
        lock (Gate)
        {
            if (RoomOfLocked(uid) is not null) return new Result(Errors.AlreadyInRoom, null);
            if (string.IsNullOrEmpty(enterKey) || !Rooms.TryGetValue(enterKey, out var room))
                return new Result(Errors.RoomBad, null);
            if (room.Fighting) return new Result(Errors.RoomFighting, null);
            if (room.Members.Count >= MaxMembers) return new Result(Errors.RoomFull, null);
            var conditionError = ConditionErrorLocked(room, uid, guildUid);
            if (conditionError != 0) return new Result(conditionError, null);
            room.Members.Add(new MemberState
            {
                Uid = uid, Account = account, Name = name, Ready = false,
                Job = team.Job, MainPid = team.MainPid, SupportPid = team.SupportPid,
                MainLevel = Math.Max(1, team.MainLevel), SupportLevel = Math.Max(1, team.SupportLevel),
                MainFamily = team.MainFamily, SupportFamily = team.SupportFamily,
            });
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new Result(0, SnapshotLocked(room));
        }
    }

    private static int ConditionErrorLocked(RoomState room, string uid, string guildUid)
    {
        // 4 (路人) admits anyone; otherwise one of 1 (公会成员) / 2 (好友) must match.
        if ((room.Condition & 4) != 0) return 0;
        var guild = (room.Condition & 1) != 0 && guildUid.Length > 0 && guildUid == room.OwnerGuildUid;
        var friend = (room.Condition & 2) != 0 && SocialStore.FriendLists(uid).Friends.Contains(room.OwnerUid);
        if (guild || friend) return 0;
        if ((room.Condition & 1) != 0 && (room.Condition & 2) != 0) return Errors.GuildOrFriendOnly;
        return (room.Condition & 1) != 0 ? Errors.GuildOnly : Errors.FriendOnly;
    }

    public sealed record LeaveOutcome(int Error, bool Disbanded, string RoomUid, List<MemberState> Notify);

    public static LeaveOutcome Leave(string uid)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(uid);
            if (room is null) return new LeaveOutcome(0, false, "", []);
            var member = room.Members.FirstOrDefault(m => m.Uid == uid);
            if (member is null) return new LeaveOutcome(0, false, room.RoomUid, []);
            var owner = room.OwnerUid == uid;
            if (owner)
            {
                var others = room.Members.Where(m => m.Uid != uid)
                    .Select(CopyMember).ToList();
                Rooms.Remove(room.EnterKey);
                return new LeaveOutcome(0, true, room.RoomUid, others);
            }
            room.Members.Remove(member);
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new LeaveOutcome(0, false, room.RoomUid, []);
        }
    }

    public sealed record RemoveOutcome(int Error, MemberState? Removed, Snapshot? Room);

    public static RemoveOutcome RemoveMember(string ownerUid, int index)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(ownerUid);
            if (room is null) return new RemoveOutcome(Errors.RoomBad, null, null);
            if (room.OwnerUid != ownerUid) return new RemoveOutcome(Errors.RoomBad, null, null);
            if (room.Fighting) return new RemoveOutcome(Errors.RoomFighting, null, null);
            if (index < 0 || index >= room.Members.Count) return new RemoveOutcome(Errors.RoomDataBad, null, null);
            var target = room.Members[index];
            if (target.Uid == ownerUid) return new RemoveOutcome(Errors.RoomDataBad, null, null);
            room.Members.RemoveAt(index);
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new RemoveOutcome(0, CopyMember(target), SnapshotLocked(room));
        }
    }

    public static Result Modify(string ownerUid, int stage, int level, int condition, string desc)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(ownerUid);
            if (room is null) return new Result(Errors.RoomBad, null);
            if (room.OwnerUid != ownerUid) return new Result(Errors.RoomBad, null);
            if (room.Fighting) return new Result(Errors.RoomFighting, null);
            room.Stage = stage;
            room.Level = level;
            room.Condition = condition;
            room.Desc = desc;
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new Result(0, SnapshotLocked(room));
        }
    }

    /// <summary>Toggles a non-owner member's ready flag; the owner cannot ready (it starts the fight).</summary>
    public static Result ToggleReady(string uid)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(uid);
            if (room is null) return new Result(Errors.RoomBad, null);
            if (room.Fighting) return new Result(Errors.RoomFighting, null);
            var member = room.Members.FirstOrDefault(m => m.Uid == uid);
            if (member is null) return new Result(Errors.RoomBad, null);
            member.Ready = !member.Ready;
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new Result(0, SnapshotLocked(room));
        }
    }

    /// <summary>Owner pressed 战斗开始: flip the room into fighting, clear ready flags.</summary>
    public static Result BeginFight(string ownerUid)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(ownerUid);
            if (room is null) return new Result(Errors.RoomBad, null);
            if (room.OwnerUid != ownerUid) return new Result(Errors.RoomBad, null);
            if (room.Fighting) return new Result(Errors.RoomFighting, null);
            room.Fighting = true;
            foreach (var member in room.Members) member.Ready = false;
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new Result(0, SnapshotLocked(room));
        }
    }

    /// <summary>Prunes members whose account has no live connection; returns the survivors' snapshot.</summary>
    public static Result PruneOffline(string ownerUid, Func<string, bool> isOnline)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(ownerUid);
            if (room is null) return new Result(Errors.RoomBad, null);
            if (room.OwnerUid != ownerUid) return new Result(Errors.RoomBad, null);
            room.Members.RemoveAll(member => member.Uid != ownerUid && !isOnline(member.Account));
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return new Result(0, SnapshotLocked(room));
        }
    }

    /// <summary>
    /// A member's raid battle reached 107 (win or loss). Round over: ready flags clear and the
    /// room reopens for joining/modifying; the member's slot stays in the room.
    /// </summary>
    public static Snapshot? EndMemberFight(string uid)
    {
        lock (Gate)
        {
            var room = RoomOfLocked(uid);
            if (room is null) return null;
            foreach (var member in room.Members) member.Ready = false;
            room.Fighting = false;
            room.ActivityTicks = DateTime.UtcNow.Ticks;
            return SnapshotLocked(room);
        }
    }

    /// <summary>Drops rooms untouched for <see cref="RoomIdleSeconds"/>; returns the accounts to notify.</summary>
    public static List<MemberState> PruneIdle()
    {
        var dropped = new List<MemberState>();
        lock (Gate)
        {
            var cutoff = DateTime.UtcNow.AddSeconds(-RoomIdleSeconds).Ticks;
            foreach (var room in Rooms.Values.Where(room => room.ActivityTicks < cutoff).ToList())
            {
                dropped.AddRange(room.Members.Select(CopyMember));
                Rooms.Remove(room.EnterKey);
            }
        }
        return dropped;
    }

    public static List<Snapshot> Search(int stage, int difficultyMask, int conditionMask)
    {
        lock (Gate)
        {
            var results = new List<Snapshot>();
            foreach (var room in Rooms.Values
                         .Where(room => !room.Fighting)
                         .OrderByDescending(room => room.ActivityTicks))
            {
                if (stage != 0 && room.Stage != stage) continue;
                if (difficultyMask != 0 && (room.Level & difficultyMask) == 0) continue;
                if (conditionMask != 0 && (room.Condition & conditionMask) == 0) continue;
                results.Add(SnapshotLocked(room));
                if (results.Count >= 4) break;
            }
            return results;
        }
    }

    private static MemberState CopyMember(MemberState member) => new()
    {
        Uid = member.Uid, Account = member.Account, Name = member.Name, Ready = member.Ready,
        Job = member.Job, MainPid = member.MainPid, SupportPid = member.SupportPid,
        MainLevel = member.MainLevel, SupportLevel = member.SupportLevel,
                MainFamily = member.MainFamily, SupportFamily = member.SupportFamily,
    };

    /// <summary>Test hook: number of live rooms.</summary>
    public static int RoomCount
    {
        get { lock (Gate) return Rooms.Count; }
    }
}