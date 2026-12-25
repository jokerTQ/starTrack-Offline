using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// One account as the other accounts see it: the social directory entry every friend list, chat
/// member row and ranking board reads its name, level and numbers from. It is a snapshot, refreshed
/// by the account's own session whenever it touches a social channel and by the clone tool when a
/// new account is derived from a save.
/// </summary>
public sealed class SocialProfile
{
    public string Uid { get; set; } = "";
    public string Account { get; set; } = "";
    public string Name { get; set; } = "";
    public int Level { get; set; } = 1;
    /// <summary>总战力：名册里每个角色的面板战力之和（与武斗大会同一套 RoleScoreOf）。</summary>
    public int Power { get; set; }
    public int Mira { get; set; }
    /// <summary>角色星数：名册里每个角色的稀有度之和（design_role 的 rarity 列）。</summary>
    public int RoleStars { get; set; }
    /// <summary>角色等级：名册里每个角色的等级之和。</summary>
    public int RoleLevel { get; set; }
    public int RoleId { get; set; }
    public int RoleLv { get; set; } = 1;
    public int BracerLv { get; set; } = 1;
    /// <summary>世界讨伐：记账日的当日最佳伤害 / 累计伤害 / 公会累计伤害；跨日只看 Day 是否为当天。</summary>
    public string ChallengeDay { get; set; } = "";
    public int ChallengeHighScore { get; set; }
    public int ChallengeTotalDamage { get; set; }
    public int ChallengeGuildTotal { get; set; }
    /// <summary>公会归属；没有公会时为空。世界讨伐公会榜按 GuildUid 聚合，同名不同会不合并。</summary>
    public string GuildUid { get; set; } = "";
    public string GuildName { get; set; } = "";
    public long UpdatedAt { get; set; }

    /// <summary>Reads the visible numbers off a live or detached progress aggregate.</summary>
    public static SocialProfile From(PlayerProgress progress, string account)
    {
        var power = 0;
        var stars = 0;
        var roleLevel = 0;
        var leadId = 0;
        var leadLv = 0;
        foreach (var pid in progress.OwnedRoles)
        {
            var design = progress.DesignOf(pid);
            var level = progress.RoleLevel(pid);
            power += RoleStats.RoleScoreOf(progress, pid);
            stars += BattleTiming.RarityOf(design);
            roleLevel += level;
            if (leadId == 0 || level > leadLv)
            {
                leadId = design;
                leadLv = level;
            }
        }
        return new SocialProfile
        {
            Uid = SocialStore.UidOf(account),
            Account = PlayerProgressStore.NormalizeAccount(account),
            Name = string.IsNullOrEmpty(progress.PlayerName) ? "tester" : progress.PlayerName,
            Level = progress.PlayerLevel,
            Power = power,
            Mira = progress.Mira,
            RoleStars = stars,
            RoleLevel = roleLevel,
            RoleId = leadId,
            RoleLv = leadLv > 0 ? leadLv : 1,
            BracerLv = progress.PlayerLevel,
            ChallengeDay = progress.Challenge.Day,
            ChallengeHighScore = progress.Challenge.HighScore,
            ChallengeTotalDamage = progress.Challenge.TotalDamage,
            ChallengeGuildTotal = progress.Guild.HasGuild ? progress.Challenge.GuildTotal : 0,
            GuildUid = progress.Guild.HasGuild ? progress.Guild.Uid : "",
            GuildName = progress.Guild.HasGuild ? progress.Guild.Name : "",
            UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
        };
    }
}

/// <summary>The friend/blacklist ledger one uid owns; the other side's lists mirror it on write.</summary>
public sealed class SocialFriendState
{
    public List<string> Friends { get; set; } = new();
    /// <summary>Incoming applications waiting for this account to accept or reject.</summary>
    public List<string> Applys { get; set; } = new();
    /// <summary>Outgoing applications this account is still waiting on.</summary>
    public List<string> Waitings { get; set; } = new();
    public List<string> Blocks { get; set; } = new();
}

/// <summary>Tutor/student relations and the claims ladder for one uid.</summary>
public sealed class SocialRefereeState
{
    /// <summary>My tutor's uid; empty when I have none. While <see cref="ReferralPending"/> the client shows state "apply".</summary>
    public string Referral { get; set; } = "";
    public bool ReferralPending { get; set; }
    /// <summary>Numeric state string the client reads: the level of the last tutor reward I claimed (1 = none yet).</summary>
    public int ReferralLevel { get; set; } = 1;
    /// <summary>The students I tutor (accepted), at most 15.</summary>
    public List<string> Students { get; set; } = new();
    /// <summary>Per student uid: the level state my client prints beside that student.</summary>
    public Dictionary<string, int> StudentLevels { get; set; } = new();
    /// <summary>Accounts that applied to be my student.</summary>
    public List<string> Applys { get; set; } = new();
    public long ReferralRemovedAt { get; set; }
}

public sealed class SocialChatMessage
{
    public string Uid { get; set; } = "";
    public string Name { get; set; } = "";
    public string Msg { get; set; } = "";
    public string Pname { get; set; } = "";
    public int Ptype { get; set; }
    public string Pid { get; set; } = "";
    public int Area { get; set; }
    public long Time { get; set; }
}

/// <summary>One 电报房 (群聊) room. Type follows RoomType: 1 申请制, 2 密码, 3 公开.</summary>
public sealed class SocialRoom
{
    public string Rid { get; set; } = "";
    public string OwnerUid { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public int Type { get; set; } = 3;
    public int Tag { get; set; }
    public string Name { get; set; } = "";
    public string AdText { get; set; } = "";
    public string Comment { get; set; } = "";
    public string Password { get; set; } = "";
    public long UpdatedAt { get; set; }
    public List<string> Members { get; set; } = new();
    public List<string> Applys { get; set; } = new();
    public List<SocialChatMessage> Chat { get; set; } = new();
}

/// <summary>Whole cross-account social world; serialized to <c>Social:Store</c> (work/social.json).</summary>
public sealed class SocialState
{
    public Dictionary<string, SocialProfile> Profiles { get; set; } = new();
    public Dictionary<string, SocialFriendState> Friends { get; set; } = new();
    public Dictionary<string, SocialRefereeState> Referees { get; set; } = new();
    public Dictionary<string, List<SocialChatMessage>> Inbox { get; set; } = new();
    public List<SocialChatMessage> PublicChat { get; set; } = new();
    public Dictionary<string, SocialRoom> Rooms { get; set; } = new();
    public int NextRoomId { get; set; } = 100001;
    public Dictionary<string, SocialGuild> Guilds { get; set; } = new();
}

public enum RoomJoinResult
{
    Ok,
    Already,
    BadPassword,
    NotFound,
    NeedsApply,
    Banned,
}

/// <summary>
/// The shared world the single-account server never had: other players' profiles, friendships,
/// global/private/room chat and tutor relations, persisted as one JSON file so cloned accounts
/// survive a restart. Everything that reads or writes it goes through the one lock; the store only
/// mutates state and never sends frames -- the session is what pushes to online accounts.
/// </summary>
public static partial class SocialStore
{
    private const int MaxPublicChat = 200;
    private const int MaxRoomChat = 100;
    private const int MaxInbox = 100;

    private static readonly object Gate = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };
    private static SocialState _state = new();
    private static string _path = "";
    private static ILogger? _logger;

    /// <summary>Points the store at a file and loads it. A null path resets to a fresh in-memory world (tests).</summary>
    public static void Configure(string? path, ILogger? logger = null)
    {
        lock (Gate)
        {
            _path = path ?? "";
            _logger = logger;
            _state = Load();
        }
    }

    public static string UidOf(string account) => GameSession.GuildUidOf(PlayerProgressStore.NormalizeAccount(account));

    private static SocialState Load()
    {
        if (_path.Length == 0 || !File.Exists(_path)) return new SocialState();
        try
        {
            return JsonSerializer.Deserialize<SocialState>(File.ReadAllText(_path), JsonOptions) ?? new SocialState();
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "could not read social store at {Path}; starting empty", _path);
            return new SocialState();
        }
    }

    // Caller holds Gate.
    private static void Flush()
    {
        if (_path.Length == 0) return;
        try
        {
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var tmp = _path + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(_state, JsonOptions));
            File.Move(tmp, _path, overwrite: true);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "could not write social store at {Path}", _path);
        }
    }

    // ------------------------------------------------------------------ directory

    public static void Publish(SocialProfile profile)
    {
        if (profile.Uid.Length == 0) return;
        lock (Gate)
        {
            ApplyGuildOverlayLocked(profile);
            _state.Profiles[profile.Uid] = profile;
            Flush();
        }
    }

    /// <summary>Adds directory rows for accounts the store has never heard of; existing rows stay.</summary>
    public static void PublishMissing(IEnumerable<SocialProfile> profiles)
    {
        lock (Gate)
        {
            var changed = false;
            foreach (var profile in profiles)
                if (profile.Uid.Length != 0 && !_state.Profiles.ContainsKey(profile.Uid))
                {
                    _state.Profiles[profile.Uid] = profile;
                    changed = true;
                }
            if (changed) Flush();
        }
    }

    public static bool HasProfile(string uid)
    {
        lock (Gate) return _state.Profiles.ContainsKey(uid);
    }

    public static SocialProfile? Profile(string uid)
    {
        lock (Gate) return _state.Profiles.GetValueOrDefault(uid);
    }

    public static SocialProfile? ProfileByAccount(string account)
    {
        var uid = UidOf(account);
        lock (Gate) return _state.Profiles.GetValueOrDefault(uid);
    }

    public static SocialProfile? FindByName(string name)
    {
        var wanted = name.Trim();
        if (wanted.Length == 0) return null;
        lock (Gate)
        {
            foreach (var profile in _state.Profiles.Values)
                if (string.Equals(profile.Name, wanted, StringComparison.Ordinal)) return profile;
            return null;
        }
    }

    public static IReadOnlyList<SocialProfile> AllProfiles()
    {
        lock (Gate) return _state.Profiles.Values.ToList();
    }

    // ------------------------------------------------------------------ friends

    private static SocialFriendState FriendsOf(string uid) =>
        _state.Friends.TryGetValue(uid, out var state) ? state : _state.Friends[uid] = new SocialFriendState();

    private static void RemoveOne(List<string> list, string value) => list.RemoveAll(item => item == value);

    public static (List<string> Friends, List<string> Applys, List<string> Waitings) FriendLists(string uid)
    {
        lock (Gate)
        {
            if (!_state.Friends.TryGetValue(uid, out var state)) return ([], [], []);
            return (state.Friends.ToList(), state.Applys.ToList(), state.Waitings.ToList());
        }
    }

    public static List<string> BlockList(string uid)
    {
        lock (Gate)
            return _state.Friends.TryGetValue(uid, out var state) ? state.Blocks.ToList() : [];
    }

    /// <summary>A applies to B: A's waitings gains B, B's applys gains A. False when it is a no-op.</summary>
    public static bool ApplyFriend(string me, string target)
    {
        if (me == target || target.Length == 0) return false;
        lock (Gate)
        {
            var mine = FriendsOf(me);
            var theirs = FriendsOf(target);
            if (mine.Friends.Contains(target) || mine.Waitings.Contains(target) || theirs.Applys.Contains(me))
                return false;
            mine.Waitings.Add(target);
            theirs.Applys.Add(me);
            Flush();
            return true;
        }
    }

    /// <summary>B accepts A: the application becomes a mutual friendship.</summary>
    public static bool AcceptFriend(string me, string applicant)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            var theirs = FriendsOf(applicant);
            if (!mine.Applys.Remove(applicant)) return false;
            RemoveOne(theirs.Waitings, me);
            if (!mine.Friends.Contains(applicant)) mine.Friends.Add(applicant);
            if (!theirs.Friends.Contains(me)) theirs.Friends.Add(me);
            Flush();
            return true;
        }
    }

    public static bool RejectFriend(string me, string applicant)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            if (!mine.Applys.Remove(applicant)) return false;
            RemoveOne(FriendsOf(applicant).Waitings, me);
            Flush();
            return true;
        }
    }

    public static bool CancelFriend(string me, string target)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            if (!mine.Waitings.Remove(target)) return false;
            RemoveOne(FriendsOf(target).Applys, me);
            Flush();
            return true;
        }
    }

    public static bool RemoveFriend(string me, string target)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            var theirs = FriendsOf(target);
            var changed = mine.Friends.Remove(target);
            theirs.Friends.Remove(me);
            if (changed) Flush();
            return changed;
        }
    }

    public static bool RemoveAllFriends(string me)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            if (mine.Friends.Count == 0) return false;
            foreach (var friendUid in mine.Friends) RemoveOne(FriendsOf(friendUid).Friends, me);
            mine.Friends.Clear();
            Flush();
            return true;
        }
    }

    public static bool BlockUser(string me, string target)
    {
        if (me == target || target.Length == 0) return false;
        lock (Gate)
        {
            var mine = FriendsOf(me);
            if (mine.Blocks.Contains(target)) return false;
            mine.Blocks.Add(target);
            Flush();
            return true;
        }
    }

    public static bool UnblockUser(string me, string target)
    {
        lock (Gate)
        {
            var mine = FriendsOf(me);
            if (!mine.Blocks.Remove(target)) return false;
            Flush();
            return true;
        }
    }

    // ------------------------------------------------------------------ chat

    public static void AddPublicChat(SocialChatMessage message)
    {
        lock (Gate)
        {
            _state.PublicChat.Add(message);
            if (_state.PublicChat.Count > MaxPublicChat)
                _state.PublicChat.RemoveRange(0, _state.PublicChat.Count - MaxPublicChat);
            Flush();
        }
    }

    /// <summary>Messages newer than <paramref name="since"/>, oldest first, capped to the newest 20.</summary>
    public static List<SocialChatMessage> PublicSince(long since, int max = 20)
    {
        lock (Gate)
        {
            var fresh = _state.PublicChat.Where(message => message.Time > since).ToList();
            return fresh.Count <= max ? fresh : fresh.GetRange(fresh.Count - max, max);
        }
    }

    public static bool AddPrivateMessage(string toUid, SocialChatMessage message)
    {
        if (toUid.Length == 0) return false;
        lock (Gate)
        {
            if (!_state.Inbox.TryGetValue(toUid, out var inbox))
                _state.Inbox[toUid] = inbox = new List<SocialChatMessage>();
            inbox.Add(message);
            if (inbox.Count > MaxInbox) inbox.RemoveRange(0, inbox.Count - MaxInbox);
            Flush();
            return true;
        }
    }

    /// <summary>Hands over and clears the inbox: a private message is delivered once per poll.</summary>
    public static List<SocialChatMessage> TakeInbox(string uid)
    {
        lock (Gate)
        {
            if (!_state.Inbox.TryGetValue(uid, out var inbox) || inbox.Count == 0) return [];
            var taken = inbox.ToList();
            _state.Inbox.Remove(uid);
            Flush();
            return taken;
        }
    }

    // ------------------------------------------------------------------ rooms

    private static SocialRoom? FindRoomLocked(string rid) => _state.Rooms.GetValueOrDefault(rid);

    public static SocialRoom? Room(string rid)
    {
        lock (Gate) return FindRoomLocked(rid);
    }

    public static List<SocialRoom> RoomsOfMember(string uid)
    {
        lock (Gate)
            return _state.Rooms.Values
                .Where(room => room.Members.Contains(uid))
                .OrderByDescending(room => room.UpdatedAt)
                .ToList();
    }

    public static SocialRoom? CreateRoom(
        string ownerUid, string ownerName, int type, int tag, string name, string comment,
        string adText, string password, long now)
    {
        lock (Gate)
        {
            var rid = _state.NextRoomId.ToString();
            _state.NextRoomId++;
            var room = new SocialRoom
            {
                Rid = rid,
                OwnerUid = ownerUid,
                OwnerName = ownerName,
                Type = type is >= 1 and <= 3 ? type : 3,
                Tag = tag,
                Name = name.Trim(),
                Comment = comment,
                AdText = adText,
                Password = password,
                UpdatedAt = now,
            };
            room.Members.Add(ownerUid);
            _state.Rooms[rid] = room;
            Flush();
            return room;
        }
    }

    public static (int Total, List<SocialRoom> Page) SearchRooms(int tag, int baseIdx, int pageSize = 4)
    {
        lock (Gate)
        {
            var matching = _state.Rooms.Values
                .Where(room => tag == 0 || room.Tag == tag)
                .OrderByDescending(room => room.Members.Count)
                .ThenByDescending(room => room.UpdatedAt)
                .ToList();
            var start = Math.Clamp(baseIdx, 0, matching.Count);
            var page = matching.Skip(start).Take(pageSize).ToList();
            return (matching.Count, page);
        }
    }

    public static RoomJoinResult JoinRoom(string rid, string uid, string password, long now)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null) return RoomJoinResult.NotFound;
            if (room.Members.Contains(uid)) return RoomJoinResult.Already;
            if (room.Type == 1) return RoomJoinResult.NeedsApply;
            if (room.Type == 2 && !string.Equals(room.Password, password, StringComparison.Ordinal))
                return RoomJoinResult.BadPassword;
            room.Members.Add(uid);
            RemoveOne(room.Applys, uid);
            room.UpdatedAt = now;
            Flush();
            return RoomJoinResult.Ok;
        }
    }

    public static bool ApplyRoom(string rid, string uid, long now)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || room.Type != 1) return false;
            if (room.Members.Contains(uid) || room.Applys.Contains(uid)) return false;
            room.Applys.Add(uid);
            room.UpdatedAt = now;
            Flush();
            return true;
        }
    }

    public static bool CancelRoomApply(string rid, string uid)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || !room.Applys.Remove(uid)) return false;
            Flush();
            return true;
        }
    }

    /// <summary>Owner accepts (accept=true) or refuses an applicant. Accept moves the uid to Members.</summary>
    public static bool ResolveRoomApply(string rid, string applicantUid, bool accept, long now)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || !room.Applys.Remove(applicantUid)) return false;
            if (accept && !room.Members.Contains(applicantUid)) room.Members.Add(applicantUid);
            room.UpdatedAt = now;
            Flush();
            return true;
        }
    }

    public static bool KickMember(string rid, string memberUid)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || memberUid == room.OwnerUid) return false;
            if (!room.Members.Remove(memberUid)) return false;
            Flush();
            return true;
        }
    }

    /// <summary>Leaves a room. The owner leaving disbands it instead (Disbanded=true).</summary>
    public static (bool Changed, bool Disbanded) LeaveRoom(string rid, string uid, long now)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || !room.Members.Contains(uid)) return (false, false);
            if (room.OwnerUid == uid)
            {
                _state.Rooms.Remove(rid);
                Flush();
                return (true, true);
            }
            room.Members.Remove(uid);
            room.UpdatedAt = now;
            Flush();
            return (true, false);
        }
    }

    public static bool DisbandRoom(string rid, string ownerUid)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null || room.OwnerUid != ownerUid) return false;
            _state.Rooms.Remove(rid);
            Flush();
            return true;
        }
    }

    public static bool EditRoom(string rid, int type, string text)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null) return false;
            if (type == 1) room.Name = text.Trim();
            else if (type == 2) room.AdText = text;
            else if (type == 3) room.Comment = text;
            else return false;
            Flush();
            return true;
        }
    }

    public static void AppendRoomChat(string rid, SocialChatMessage message)
    {
        lock (Gate)
        {
            var room = FindRoomLocked(rid);
            if (room is null) return;
            room.Chat.Add(message);
            if (room.Chat.Count > MaxRoomChat) room.Chat.RemoveRange(0, room.Chat.Count - MaxRoomChat);
            Flush();
        }
    }

    // ------------------------------------------------------------------ referees

    private static SocialRefereeState RefereeOf(string uid) =>
        _state.Referees.TryGetValue(uid, out var state) ? state : _state.Referees[uid] = new SocialRefereeState();

    public static SocialRefereeState? RefereeState(string uid)
    {
        lock (Gate) return _state.Referees.GetValueOrDefault(uid);
    }

    /// <summary>Student applies to a tutor by uid. False when I already have a tutor or am myself in the way.</summary>
    public static bool RefereeApply(string me, string tutorUid)
    {
        if (me == tutorUid || tutorUid.Length == 0) return false;
        lock (Gate)
        {
            var mine = RefereeOf(me);
            if (mine.Referral.Length > 0) return false;
            var tutor = RefereeOf(tutorUid);
            if (tutor.Students.Contains(me) || tutor.Applys.Contains(me)) return false;
            mine.Referral = tutorUid;
            mine.ReferralPending = true;
            mine.ReferralLevel = 1;
            tutor.Applys.Add(me);
            Flush();
            return true;
        }
    }

    public static bool RefereeAccept(string tutorUid, string applicantUid)
    {
        lock (Gate)
        {
            var tutor = RefereeOf(tutorUid);
            if (!tutor.Applys.Remove(applicantUid)) return false;
            if (tutor.Students.Count >= 15) return false;
            if (!tutor.Students.Contains(applicantUid)) tutor.Students.Add(applicantUid);
            tutor.StudentLevels[applicantUid] = 1;
            var student = RefereeOf(applicantUid);
            student.Referral = tutorUid;
            student.ReferralPending = false;
            student.ReferralLevel = 1;
            Flush();
            return true;
        }
    }

    public static bool RefereeReject(string tutorUid, string applicantUid)
    {
        lock (Gate)
        {
            var tutor = RefereeOf(tutorUid);
            if (!tutor.Applys.Remove(applicantUid)) return false;
            // A refused application still names the tutor on the student's side until it is cleared,
            // otherwise 导师搜索 would draw a pending card for someone who already said no.
            var student = RefereeOf(applicantUid);
            if (student.Referral == tutorUid && student.ReferralPending) student.Referral = "";
            Flush();
            return true;
        }
    }

    /// <summary>
    /// 341 remove_referee: removes a student of mine, or -- when the uid is my tutor -- drops my
    /// tutor (the client's 导师信息 page reuses the same request). Either side is mirrored.
    /// </summary>
    public static bool RefereeRemove(string me, string targetUid)
    {
        lock (Gate)
        {
            var changed = false;
            var mine = RefereeOf(me);
            if (mine.Students.Remove(targetUid))
            {
                mine.StudentLevels.Remove(targetUid);
                var student = RefereeOf(targetUid);
                if (student.Referral == me) student.Referral = "";
                changed = true;
            }
            if (mine.Referral == targetUid)
            {
                mine.Referral = "";
                mine.ReferralPending = false;
                var tutor = RefereeOf(targetUid);
                RemoveOne(tutor.Students, me);
                tutor.StudentLevels.Remove(me);
                RemoveOne(tutor.Applys, me);
                changed = true;
            }
            if (changed) Flush();
            return changed;
        }
    }

    /// <summary>342 cancel: withdraws my pending application to the tutor (an accepted tutor is removed with 344).</summary>
    public static bool ReferralCancel(string me)
    {
        lock (Gate)
        {
            var mine = RefereeOf(me);
            if (mine.Referral.Length == 0 || !mine.ReferralPending) return false;
            var tutor = RefereeOf(mine.Referral);
            RemoveOne(tutor.Applys, me);
            mine.Referral = "";
            mine.ReferralPending = false;
            Flush();
            return true;
        }
    }

    /// <summary>344 remove_referral: drops my tutor and starts the removal cooldown.</summary>
    public static bool ReferralRemove(string me, long now)
    {
        lock (Gate)
        {
            var mine = RefereeOf(me);
            if (mine.Referral.Length == 0) return false;
            var tutor = RefereeOf(mine.Referral);
            RemoveOne(tutor.Students, me);
            tutor.StudentLevels.Remove(me);
            RemoveOne(tutor.Applys, me);
            mine.Referral = "";
            mine.ReferralPending = false;
            mine.ReferralRemovedAt = now;
            Flush();
            return true;
        }
    }

    /// <summary>
    /// 343 rewards: moves the tutor-side ladder state up to my current level and reports the rungs
    /// the claim pays (both sides' mails). Null when the relation cannot claim -- no tutor, a pending
    /// application, or no rung left for this level (already claimed, or below the first rung).
    /// </summary>
    internal static (string TutorUid, IReadOnlyList<TutorData.Rung> Rungs)? ReferralClaim(string me, int level)
    {
        if (level < 1) level = 1;
        lock (Gate)
        {
            var mine = RefereeOf(me);
            if (mine.Referral.Length == 0 || mine.ReferralPending) return null;
            var rungs = TutorData.Claimable(level, mine.ReferralLevel);
            if (rungs.Count == 0) return null;
            mine.ReferralLevel = level;
            var tutor = RefereeOf(mine.Referral);
            if (tutor.Students.Contains(me)) tutor.StudentLevels[me] = level;
            Flush();
            return (mine.Referral, rungs);
        }
    }
}