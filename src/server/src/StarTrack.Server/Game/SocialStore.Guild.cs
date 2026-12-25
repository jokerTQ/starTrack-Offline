namespace StarTrack.Server.Game;

/// <summary>One rung of a guild facility, stored in the shared guild record.</summary>
public sealed class SocialGuildBuild
{
    public int Level { get; set; }
    public int Xp { get; set; }
    public bool Active { get; set; }
}

/// <summary>One member's standing inside a guild. Rank is the client's GuildRank (1..6).</summary>
public sealed class SocialGuildMember
{
    public int Rank { get; set; } = 1;
    public int Contribution { get; set; }
    public long JoinedAt { get; set; }
    public long LastSeen { get; set; }
}

/// <summary>A pending application kept on the guild until approved or cancelled.</summary>
public sealed class SocialGuildApplication
{
    public long AppliedAt { get; set; }
}

/// <summary>One entry of the guild's member-facing activity log (serialized as GuildInfo.log).</summary>
public sealed class SocialGuildLog
{
    public string Event { get; set; } = "";
    public long Time { get; set; }
}

/// <summary>One line of guild chat, kept on the shared guild so members get history after relogin.</summary>
public sealed class SocialGuildChat
{
    public string Uid { get; set; } = "";
    public string Name { get; set; } = "";
    public string Msg { get; set; } = "";
    public long Time { get; set; }
}

/// <summary>
/// The shared state of one guild: every member sees the same name, bulletin, tech ladder and rank
/// titles, and membership changes are applied to this record rather than to one account's save.
/// The per-account save keeps only which guild the account belongs to (and the daily donation quota).
/// </summary>
public sealed class SocialGuild
{
    public string Uid { get; set; } = "";
    public string Name { get; set; } = "";
    public string AdText { get; set; } = "";
    public string QQ { get; set; } = "";
    public string Comment { get; set; } = "";
    public int Area { get; set; }
    public int EditTime { get; set; }
    public int UpdateTime { get; set; }
    public string OwnerUid { get; set; } = "";
    public Dictionary<int, SocialGuildBuild> Builds { get; set; } = new();
    public Dictionary<int, SocialGuildBuild> Equip { get; set; } = new();
    public Dictionary<int, string> RankLabels { get; set; } = new();
    public Dictionary<string, SocialGuildMember> Members { get; set; } = new();
    public Dictionary<string, SocialGuildApplication> Applications { get; set; } = new();
    public List<SocialGuildLog> Logs { get; set; } = new();
    public List<SocialGuildChat> Chat { get; set; } = new();

    public int Level => Builds.TryGetValue(1, out var build) ? build.Level : 1;

    public SocialGuild Clone()
    {
        var copy = new SocialGuild
        {
            Uid = Uid,
            Name = Name,
            AdText = AdText,
            QQ = QQ,
            Comment = Comment,
            Area = Area,
            EditTime = EditTime,
            UpdateTime = UpdateTime,
            OwnerUid = OwnerUid,
            Builds = Builds.ToDictionary(pair => pair.Key,
                pair => new SocialGuildBuild
                {
                    Level = pair.Value.Level, Xp = pair.Value.Xp, Active = pair.Value.Active,
                }),
            Equip = Equip.ToDictionary(pair => pair.Key,
                pair => new SocialGuildBuild
                {
                    Level = pair.Value.Level, Xp = pair.Value.Xp, Active = pair.Value.Active,
                }),
            RankLabels = RankLabels.ToDictionary(pair => pair.Key, pair => pair.Value),
            Members = Members.ToDictionary(pair => pair.Key,
                pair => new SocialGuildMember
                {
                    Rank = pair.Value.Rank,
                    Contribution = pair.Value.Contribution,
                    JoinedAt = pair.Value.JoinedAt,
                    LastSeen = pair.Value.LastSeen,
                }),
            Applications = Applications.ToDictionary(pair => pair.Key,
                pair => new SocialGuildApplication { AppliedAt = pair.Value.AppliedAt }),
            Logs = Logs.Select(entry => new SocialGuildLog { Event = entry.Event, Time = entry.Time }).ToList(),
            Chat = Chat.Select(message => new SocialGuildChat
            {
                Uid = message.Uid, Name = message.Name, Msg = message.Msg, Time = message.Time,
            }).ToList(),
        };
        return copy;
    }
}

public enum GuildCreateOutcome
{
    Ok,
    NameTaken,
    AlreadyInGuild,
    HasApplication,
}

public enum GuildApplyOutcome
{
    Ok,
    NotFound,
    AlreadyInGuild,
    AlreadyApplied,
    MemberFull,
    ApplyFull,
}

public enum GuildCheckOutcome
{
    Accepted,
    Rejected,
    NotFound,
    NoPermission,
    ApplicationNotFound,
    MemberFull,
    AlreadyInGuild,
}

public enum GuildKickOutcome
{
    Ok,
    NotFound,
    NoPermission,
    TargetNotFound,
}

public enum GuildRankOutcome
{
    Ok,
    NotFound,
    NoPermission,
    TargetNotFound,
    BadRank,
}

public enum GuildLeaveOutcome
{
    Left,
    Disbanded,
    Transferred,
    NotFound,
}

public static partial class SocialStore
{
    public const int MaxGuildApplications = 20;
    public const int MaxGuildLogs = 60;
    public const int MaxGuildChatMessages = 100;
    public const int GuildChatHistoryReplay = 50;

    private static string GuildNameLocked(string uid)
    {
        if (uid.Length > 0 && _state.Profiles.TryGetValue(uid, out var profile) &&
            profile.Name.Trim().Length > 0)
            return profile.Name.Trim();
        return "玩家";
    }

    /// <summary>
    /// Appends one entry to a guild's activity log. Call while the store gate is held. Rejected
    /// applications are not logged; membership, rank, donation and bulletin changes are.
    /// </summary>
    internal static SocialGuildLog? AddGuildLog(SocialGuild live, string text, long now)
    {
        if (text.Length == 0) return null;
        live.Logs ??= new List<SocialGuildLog>();
        var entry = new SocialGuildLog { Event = text, Time = now };
        live.Logs.Add(entry);
        if (live.Logs.Count > MaxGuildLogs)
            live.Logs.RemoveRange(0, live.Logs.Count - MaxGuildLogs);
        return entry;
    }

    /// <summary>Keeps the last <see cref="MaxGuildChatMessages"/> guild messages on the shared record.</summary>
    public static bool AppendGuildChat(string guildUid, SocialGuildChat message)
    {
        lock (Gate)
        {
            if (!_state.Guilds.TryGetValue(guildUid, out var guild)) return false;
            guild.Chat ??= new List<SocialGuildChat>();
            guild.Chat.Add(new SocialGuildChat
            {
                Uid = message.Uid, Name = message.Name, Msg = message.Msg, Time = message.Time,
            });
            if (guild.Chat.Count > MaxGuildChatMessages)
                guild.Chat.RemoveRange(0, guild.Chat.Count - MaxGuildChatMessages);
            Flush();
            return true;
        }
    }

    private static SocialGuild? GuildByMemberLocked(string uid)
    {
        foreach (var guild in _state.Guilds.Values)
            if (guild.Members.ContainsKey(uid)) return guild;
        return null;
    }

    private static SocialGuild? GuildByApplicationLocked(string uid)
    {
        foreach (var guild in _state.Guilds.Values)
            if (guild.Applications.ContainsKey(uid)) return guild;
        return null;
    }

    private static void ApplyGuildOverlayLocked(SocialProfile profile)
    {
        var guild = GuildByMemberLocked(profile.Uid);
        if (guild is not null)
        {
            profile.GuildUid = guild.Uid;
            profile.GuildName = guild.Name;
            return;
        }
        // A record exists for the guild named by the stale save, and this uid is not on its roster:
        // the account was kicked or left while offline, so the directory must stop counting it.
        if (profile.GuildUid.Length > 0 && _state.Guilds.ContainsKey(profile.GuildUid))
        {
            profile.GuildUid = "";
            profile.GuildName = "";
        }
    }

    // ------------------------------------------------------------------ guilds

    public static SocialGuild? GuildById(string uid)
    {
        lock (Gate) return _state.Guilds.TryGetValue(uid, out var guild) ? guild.Clone() : null;
    }

    public static bool GuildExists(string uid)
    {
        lock (Gate) return _state.Guilds.ContainsKey(uid);
    }

    public static SocialGuild? GuildByMember(string uid)
    {
        lock (Gate) return GuildByMemberLocked(uid)?.Clone();
    }

    public static SocialGuild? GuildByApplication(string uid)
    {
        lock (Gate) return GuildByApplicationLocked(uid)?.Clone();
    }

    public static IReadOnlyList<SocialGuild> AllGuilds()
    {
        lock (Gate) return _state.Guilds.Values.Select(guild => guild.Clone()).ToList();
    }

    public static bool GuildNameExists(string name, string? exceptUid = null)
    {
        var wanted = name.Trim();
        lock (Gate)
        {
            return _state.Guilds.Values.Any(guild =>
                (exceptUid is null || guild.Uid != exceptUid) &&
                string.Equals(guild.Name.Trim(), wanted, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>Reads guild membership for the directory, dropping stale rows of members who left.</summary>
    public static void OverlayProfiles(IEnumerable<SocialProfile> profiles)
    {
        lock (Gate)
        {
            foreach (var profile in profiles) ApplyGuildOverlayLocked(profile);
        }
    }

    /// <summary>
    /// Creates the shared record the first time a legacy save carrying a guild id touches the guild
    /// system. Existing records win, so two accounts opening the same old guild do not race.
    /// </summary>
    public static SocialGuild EnsureLegacyGuild(SocialGuild seed)
    {
        lock (Gate)
        {
            if (_state.Guilds.TryGetValue(seed.Uid, out var existing)) return existing.Clone();
            if (seed.OwnerUid.Length == 0 || !seed.Members.ContainsKey(seed.OwnerUid))
            {
                seed.OwnerUid = seed.Members.Keys.OrderBy(uid => uid, StringComparer.Ordinal).FirstOrDefault() ?? "";
            }
            if (seed.Members.TryGetValue(seed.OwnerUid, out var owner)) owner.Rank = 6;
            _state.Guilds[seed.Uid] = seed;
            Flush();
            return seed.Clone();
        }
    }

    public static GuildCreateOutcome TryCreateGuild(SocialGuild seed, out SocialGuild? guild)
    {
        lock (Gate)
        {
            guild = null;
            if (_state.Guilds.Values.Any(existing =>
                    string.Equals(existing.Name.Trim(), seed.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                return GuildCreateOutcome.NameTaken;
            if (GuildByMemberLocked(seed.OwnerUid) is not null) return GuildCreateOutcome.AlreadyInGuild;
            if (GuildByApplicationLocked(seed.OwnerUid) is not null) return GuildCreateOutcome.HasApplication;
            if (_state.Guilds.ContainsKey(seed.Uid)) seed.Uid = seed.Uid + "_1";
            AddGuildLog(seed, $"{GuildNameLocked(seed.OwnerUid)} 创建了公会「{seed.Name.Trim()}」", seed.UpdateTime);
            _state.Guilds[seed.Uid] = seed;
            Flush();
            guild = seed.Clone();
            return GuildCreateOutcome.Ok;
        }
    }

    public static GuildApplyOutcome ApplyGuild(string guildUid, string applicantUid, int maxMembers, int maxApply, long now)
    {
        lock (Gate)
        {
            if (!_state.Guilds.TryGetValue(guildUid, out var guild)) return GuildApplyOutcome.NotFound;
            if (GuildByMemberLocked(applicantUid) is not null) return GuildApplyOutcome.AlreadyInGuild;
            if (guild.Applications.ContainsKey(applicantUid)) return GuildApplyOutcome.AlreadyApplied;
            if (guild.Members.Count >= maxMembers) return GuildApplyOutcome.MemberFull;
            if (guild.Applications.Count >= maxApply) return GuildApplyOutcome.ApplyFull;

            // An account may only have one pending application: applying elsewhere moves it.
            foreach (var other in _state.Guilds.Values)
                if (other.Uid != guildUid) other.Applications.Remove(applicantUid);
            guild.Applications[applicantUid] = new SocialGuildApplication { AppliedAt = now };
            guild.UpdateTime = (int)now;
            Flush();
            return GuildApplyOutcome.Ok;
        }
    }

    public static bool CancelGuildApply(string guildUid, string applicantUid)
    {
        lock (Gate)
        {
            if (_state.Guilds.TryGetValue(guildUid, out var guild) &&
                guild.Applications.Remove(applicantUid))
            {
                Flush();
                return true;
            }
            var changed = false;
            foreach (var other in _state.Guilds.Values)
                if (other.Uid != guildUid && other.Applications.Remove(applicantUid)) changed = true;
            if (changed) Flush();
            return changed;
        }
    }

    public static GuildCheckOutcome ResolveGuildApplication(
        string guildUid, string actorUid, string applicantUid, bool accept, int maxMembers, long now,
        out SocialGuild? guild)
    {
        lock (Gate)
        {
            guild = null;
            if (!_state.Guilds.TryGetValue(guildUid, out var live)) return GuildCheckOutcome.NotFound;
            if (!live.Members.TryGetValue(actorUid, out var actor) || actor.Rank < 5)
                return GuildCheckOutcome.NoPermission;
            if (!live.Applications.ContainsKey(applicantUid)) return GuildCheckOutcome.ApplicationNotFound;
            if (!accept)
            {
                live.Applications.Remove(applicantUid);
                live.UpdateTime = (int)now;
                Flush();
                guild = live.Clone();
                return GuildCheckOutcome.Rejected;
            }
            if (GuildByMemberLocked(applicantUid) is not null)
            {
                live.Applications.Remove(applicantUid);
                Flush();
                guild = live.Clone();
                return GuildCheckOutcome.AlreadyInGuild;
            }
            if (live.Members.Count >= maxMembers) return GuildCheckOutcome.MemberFull;
            live.Applications.Remove(applicantUid);
            live.Members[applicantUid] = new SocialGuildMember
            {
                Rank = 1,
                JoinedAt = now,
                LastSeen = now,
            };
            live.UpdateTime = (int)now;
            AddGuildLog(live,
                $"{GuildNameLocked(actorUid)} 批准了 {GuildNameLocked(applicantUid)} 的入会申请", now);
            Flush();
            guild = live.Clone();
            return GuildCheckOutcome.Accepted;
        }
    }

    public static GuildKickOutcome KickMember(
        string guildUid, string actorUid, string targetUid, long now, out SocialGuild? guild)
    {
        lock (Gate)
        {
            guild = null;
            if (!_state.Guilds.TryGetValue(guildUid, out var live)) return GuildKickOutcome.NotFound;
            if (!live.Members.TryGetValue(actorUid, out var actor)) return GuildKickOutcome.NoPermission;
            if (!live.Members.TryGetValue(targetUid, out var target)) return GuildKickOutcome.TargetNotFound;
            if (actorUid == targetUid || targetUid == live.OwnerUid || actor.Rank <= target.Rank)
                return GuildKickOutcome.NoPermission;
            if (actor.Rank < 5) return GuildKickOutcome.NoPermission;
            if (actor.Rank == 5 && target.Rank >= 5) return GuildKickOutcome.NoPermission;
            live.Members.Remove(targetUid);
            live.UpdateTime = (int)now;
            AddGuildLog(live,
                $"{GuildNameLocked(actorUid)} 将 {GuildNameLocked(targetUid)} 移出了公会", now);
            Flush();
            guild = live.Clone();
            return GuildKickOutcome.Ok;
        }
    }

    public static GuildRankOutcome SetMemberRank(
        string guildUid, string actorUid, string targetUid, int newRank, long now, out SocialGuild? guild)
    {
        lock (Gate)
        {
            guild = null;
            if (newRank < 1 || newRank > 6) return GuildRankOutcome.BadRank;
            if (!_state.Guilds.TryGetValue(guildUid, out var live)) return GuildRankOutcome.NotFound;
            if (!live.Members.TryGetValue(actorUid, out var actor) || actor.Rank != 6)
                return GuildRankOutcome.NoPermission;
            if (!live.Members.TryGetValue(targetUid, out var target)) return GuildRankOutcome.TargetNotFound;
            if (actorUid == targetUid) return GuildRankOutcome.NoPermission;
            if (newRank == 6)
            {
                // Handing the guild over: the old president becomes the vice president, matching
                // the client's own set_rank handler that demotes its "1" row on a President result.
                actor.Rank = 5;
                target.Rank = 6;
                live.OwnerUid = targetUid;
                AddGuildLog(live,
                    $"{GuildNameLocked(actorUid)} 将会长转让给了 {GuildNameLocked(targetUid)}", now);
            }
            else
            {
                target.Rank = newRank;
                // The client's rankLabel table is numbered from the top (1 = 会长, 6 = 普通会员),
                // while GuildRank numbers climb from Ordinary (1) to President (6), so the log
                // must read the label with the same mirrored index the member list uses.
                var title = live.RankLabels.TryGetValue(7 - newRank, out var label) && label.Length > 0
                    ? label
                    : $"职位{newRank}";
                AddGuildLog(live,
                    $"{GuildNameLocked(actorUid)} 将 {GuildNameLocked(targetUid)} 的职位调整为「{title}」", now);
            }
            live.UpdateTime = (int)now;
            Flush();
            guild = live.Clone();
            return GuildRankOutcome.Ok;
        }
    }

    public static GuildLeaveOutcome LeaveGuild(
        string guildUid, string memberUid, long now, out SocialGuild? guild)
    {
        lock (Gate)
        {
            guild = null;
            if (!_state.Guilds.TryGetValue(guildUid, out var live)) return GuildLeaveOutcome.NotFound;
            if (!live.Members.TryGetValue(memberUid, out _)) return GuildLeaveOutcome.NotFound;

            if (memberUid == live.OwnerUid)
            {
                if (live.Members.Count <= 1)
                {
                    _state.Guilds.Remove(guildUid);
                    Flush();
                    return GuildLeaveOutcome.Disbanded;
                }
                var successor = live.Members
                    .Where(pair => pair.Key != memberUid)
                    .OrderByDescending(pair => pair.Value.Rank)
                    .ThenBy(pair => pair.Value.JoinedAt)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal)
                    .First();
                successor.Value.Rank = 6;
                live.OwnerUid = successor.Key;
                live.Members.Remove(memberUid);
                live.UpdateTime = (int)now;
                AddGuildLog(live,
                    $"{GuildNameLocked(memberUid)} 退会，{GuildNameLocked(successor.Key)} 接任会长", now);
                Flush();
                guild = live.Clone();
                return GuildLeaveOutcome.Transferred;
            }

            live.Members.Remove(memberUid);
            live.UpdateTime = (int)now;
            AddGuildLog(live, $"{GuildNameLocked(memberUid)} 退出了公会", now);
            Flush();
            guild = live.Clone();
            return GuildLeaveOutcome.Left;
        }
    }

    /// <summary>Runs a mutation against the live shared record under the store's gate, then flushes.</summary>
    public static bool WithGuild<T>(string guildUid, Func<SocialGuild, T> action, out T value)
    {
        lock (Gate)
        {
            if (!_state.Guilds.TryGetValue(guildUid, out var live))
            {
                value = default!;
                return false;
            }
            value = action(live);
            Flush();
            return true;
        }
    }
}