using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Gate;

namespace StarTrack.Server.Game;

/// <summary>
/// 公会: shared guild state lives in <see cref="SocialStore"/> so every member account reads the
/// same ladder, bulletin and roster. Each account's save keeps only its membership projection
/// (<c>HasGuild</c>/<c>Uid</c>/<c>Name</c>) and its own daily donation quota.
///
/// Two client shapes still dominate the wire:
///   * 528/529 replace the client's whole GuildInfo, dropping Members/Applys/log, so every such
///     frame is followed by the two 562 frames that put the roster back.
///   * 562 is a DataSegment pair: a header frame whose only string is "1", then a body frame with
///     the roster JSON and a parallel extras string. 307 uses the same pair with flag 0 for the
///     applicant board, whose extras string is a plain uid → online-time map.
///
/// Cross-account management is real now: 304 searches guilds, 274 applies/cancels, 276 approves or
/// refuses, 277 kicks, 280 sets ranks and hands over the presidency, 278 leaves/disbands. Affected
/// online members receive push frames for the same replies the actor gets.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>GuildRpcServerCmd, the request ids UIGuild* sends.</summary>
    private const uint GuildSyncReq = 272;
    private const uint GuildCreateReq = 273;
    private const uint GuildApplyReq = 274;
    private const uint GuildCheckReq = 276;
    private const uint GuildKickReq = 277;
    private const uint GuildQuitReq = 278;
    private const uint GuildSetRankReq = 280;
    private const uint GuildDonateReq = 281;
    private const uint GuildBuildSetReq = 288;
    private const uint GuildRankLabelReq = 291;
    private const uint GuildSearchReq = 304;
    private const uint GuildMemberListReq = 306;
    private const uint GuildApplyListReq = 307;
    private const uint GuildEditReq = 308;

    /// <summary>GuildRpcClientCmd, the reply ids PlayerGuild dispatches on.</summary>
    private const uint GuildSyncReply = 528;
    private const uint GuildCreateReply = 529;
    private const uint GuildApplyReply = 530;
    private const uint GuildCheckReply = 532;
    private const uint GuildKickReply = 533;
    private const uint GuildQuitReply = 534;
    private const uint GuildDisbandReply = 535;
    private const uint GuildSetRankReply = 536;
    private const uint GuildDonateReply = 537;
    private const uint GuildBuildSetReply = 544;
    private const uint GuildCheckTargetReply = 545;
    private const uint GuildKickTargetReply = 546;
    private const uint GuildRankLabelReply = 547;
    private const uint GuildSearchReply = 560;
    private const uint GuildMembersReply = 562;
    private const uint GuildEditReply = 563;
    private const uint GuildMemberModifyReply = 564;
    private const uint GuildLogReply = 580;
    private const uint GuildErrorReply = 65535;

    /// <summary>
    /// Last guild whose chat history was seeded into this session's client channel. 528 alone
    /// replaces GuildInfo but does not clear PlayerChatRoom's 「guild」 channel; 272 also fires when
    /// the investment panel opens, so history is only replayed once per membership change.
    /// </summary>
    private string _guildChatHistoryUid = "";

    /// <summary>GuildStatus: the sync's first int picks the branch.</summary>
    private const uint GuildStatusNone = 0;
    private const uint GuildStatusMember = 1;
    private const uint GuildStatusApply = 2;

    /// <summary>GuildRpcErrno as the player sees it.</summary>
    private const int GuildErrOther = 600;
    private const int GuildErrUsedName = 601;
    private const int GuildErrMemberFull = 603;
    private const int GuildErrApplyFull = 604;
    private const int GuildErrNoGuild = 605;
    private const int GuildErrNameLength = 607;
    private const int GuildErrTextTooLong = 610;
    private const int GuildErrDonate = 613;

    /// <summary>BuildType.Skill: the only type whose ladder is priced in currencies the wallet holds.</summary>
    private const int GuildSkillType = 0;

    /// <summary>guild_level group 1 is the guild itself, and GuildInfo.Level indexes builds by it.</summary>
    private const int GuildOwnGroup = 1;

    private const uint GuildPresidentRank = 6;
    private const uint GuildVicePresidentRank = 5;
    private const uint GuildOrdinaryRank = 1;

    /// <summary>PlayerGuild.cs's <c>donateCount = 3u</c> field initializer: batches per local day.</summary>
    internal const int GuildDonationQuota = 3;

    // The client's own gates, mirrored so a GM request cannot put the server in a state no panel can
    // draw: 607 is 最少2个字，最大10个字, 931 clears a QQ past 15 (UIGuildCreate.IsQQPass) and the
    // rank ladder is six labels.
    private const int GuildNameMin = 2;
    private const int GuildNameMax = 10;
    private const int GuildTextMax = 200;
    private const int GuildQqMax = 15;
    private const int GuildRankLabelCount = 6;

    public IReadOnlyList<SyncChannels.Reply> HandleGuildRequest(RpcMessage rpc)
    {
        lock (_progress) return HandleGuildRequestLocked(rpc, profiles: null);
    }

    /// <summary>
    /// Gate path: pull the shared account directory before locking this account so rosters, search
    /// results and push targets see every account with a save. The store's read uses non-blocking
    /// gates, so awaiting before taking this account's lock cannot deadlock.
    /// </summary>
    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleGuildRequestAsync(
        RpcMessage rpc, CancellationToken ct)
    {
        IReadOnlyList<SocialProfile> profiles = [];
        if (_progressStore is not null)
        {
            try
            {
                profiles = await _progressStore.ListSocialProfilesAsync(ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A directory read is best-effort: the caller's own member row still renders.
            }
        }
        lock (_progress) return HandleGuildRequestLocked(rpc, profiles);
    }

    private IReadOnlyList<SyncChannels.Reply> HandleGuildRequestLocked(
        RpcMessage rpc, IReadOnlyList<SocialProfile>? profiles)
    {
        lock (_progress)
        {
            var guild = ResolveGuild(profiles);
            if (Account.Length > 0) PublishOwnProfile();
            var args = rpc.UintArgs(1);
            var text = rpc.JsonArgs(0);
            return rpc.Cmd() switch
            {
                GuildSyncReq => SyncGuild(guild, profiles),
                GuildCreateReq => CreateGuild(guild, args, text, profiles),
                GuildQuitReq => QuitGuild(guild, profiles),
                GuildDonateReq => Donate(guild, args, profiles),
                GuildBuildSetReq => SetTechActive(guild, args, profiles),
                GuildRankLabelReq => SetRankLabels(guild, text, profiles),
                GuildEditReq => EditGuild(guild, args, text, profiles),
                GuildMemberListReq => guild is null ? [] : MemberFrames(guild, profiles),
                GuildApplyListReq => guild is null ? [] : ApplyFrames(guild, profiles),
                GuildSearchReq => SearchGuilds(args, text, profiles),
                GuildApplyReq => ApplyToGuild(guild, args, text, profiles),
                GuildCheckReq => CheckGuildApplication(guild, args, text, profiles),
                GuildKickReq => KickGuildMember(guild, text, profiles),
                GuildSetRankReq => SetGuildMemberRank(guild, args, text, profiles),
                _ => [],
            };
        }
    }

    // ------------------------------------------------------------------ membership projection

    /// <summary>
    /// Finds the guild this account belongs to in the shared store. Legacy saves that still carry a
    /// guild id but have no shared record are migrated once from their saved guild data; a record
    /// that exists without this account on its roster means the account was kicked or left while
    /// offline, so the stale save projection is cleared.
    /// </summary>
    private SocialGuild? ResolveGuild(IReadOnlyList<SocialProfile>? profiles)
    {
        var selfUid = SocialUid();
        var guild = SocialStore.GuildByMember(selfUid);
        if (guild is null && _progress.Guild.HasGuild)
        {
            var uid = _progress.Guild.Uid;
            if (uid.Length == 0)
            {
                uid = selfUid;
                _progress.Guild.Uid = uid;
            }
            if (!SocialStore.GuildExists(uid))
            {
                guild = SocialStore.EnsureLegacyGuild(LegacyGuildSeed(uid, selfUid, profiles));
            }
        }
        if (guild is null)
        {
            if (_progress.Guild.HasGuild) _progress.Guild.Reset();
            return null;
        }
        var changedGuild = !_progress.Guild.HasGuild || _progress.Guild.Uid != guild.Uid;
        MirrorGuild(guild, _progress.Guild);
        if (changedGuild)
        {
            _progress.Guild.DonationDate = LocalDate();
            _progress.Guild.DonationsUsed = 0;
        }
        return guild;
    }

    private SocialGuild LegacyGuildSeed(
        string guildUid, string selfUid, IReadOnlyList<SocialProfile>? profiles)
    {
        var now = Now();
        var saved = _progress.Guild;
        var seed = new SocialGuild
        {
            Uid = guildUid,
            Name = saved.Name,
            AdText = saved.AdText,
            QQ = saved.QQ,
            Comment = saved.Comment,
            Area = saved.Area,
            EditTime = saved.EditTime,
            UpdateTime = saved.UpdateTime,
        };
        foreach (var (group, build) in saved.Builds)
            seed.Builds[group] = new SocialGuildBuild
            {
                Level = build.Level, Xp = build.Xp, Active = build.Active,
            };
        foreach (var (group, build) in saved.Equip)
            seed.Equip[group] = new SocialGuildBuild { Level = build.Level, Xp = build.Xp };
        foreach (var (rank, label) in saved.RankLabels) seed.RankLabels[rank] = label;
        SeedMissingBuilds(seed);

        var memberUids = new HashSet<string>(StringComparer.Ordinal) { selfUid };
        if (profiles is not null)
            foreach (var profile in profiles)
                if (profile.Uid.Length > 0 && profile.GuildUid == guildUid) memberUids.Add(profile.Uid);
        var ownerUid = memberUids.Contains(guildUid) ? guildUid : selfUid;
        foreach (var uid in memberUids)
        {
            seed.Members[uid] = new SocialGuildMember
            {
                Rank = uid == ownerUid ? (int)GuildPresidentRank : (int)GuildOrdinaryRank,
                JoinedAt = now,
                LastSeen = now,
            };
        }
        seed.OwnerUid = ownerUid;
        return seed;
    }

    private static void MirrorGuild(SocialGuild guild, PlayerProgress.GuildProgress target)
    {
        target.HasGuild = true;
        target.Uid = guild.Uid;
        target.Name = guild.Name;
        target.AdText = guild.AdText;
        target.QQ = guild.QQ;
        target.Comment = guild.Comment;
        target.Area = guild.Area;
        target.EditTime = guild.EditTime;
        target.UpdateTime = guild.UpdateTime;

        target.Builds.Clear();
        foreach (var (group, build) in guild.Builds)
            target.Builds[group] = new PlayerProgress.GuildBuildState(build.Level, build.Xp)
            {
                Active = build.Active,
            };
        target.Equip.Clear();
        foreach (var (group, build) in guild.Equip)
            target.Equip[group] = new PlayerProgress.GuildBuildState(build.Level, build.Xp);
        target.RankLabels.Clear();
        foreach (var (rank, label) in guild.RankLabels) target.RankLabels[rank] = label;
    }

    private void RefreshMirror(string guildUid)
    {
        var guild = SocialStore.GuildById(guildUid);
        if (guild is not null && _progress.Guild.HasGuild && _progress.Guild.Uid == guild.Uid)
            MirrorGuild(guild, _progress.Guild);
    }

    // ------------------------------------------------------------------ request handlers

    /// <summary>Sync(272): member, pending applicant (status 2 with the guild card), or none.</summary>
    private IReadOnlyList<SyncChannels.Reply> SyncGuild(
        SocialGuild? guild, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null)
        {
            _guildChatHistoryUid = "";
            var pending = SocialStore.GuildByApplication(SocialUid());
            if (pending is not null)
            {
                return
                [
                    new(RpcChannels.S2C_PlayerGuild, GuildSyncReply, IntArgs: [GuildStatusApply],
                        Json: [JsonSerializer.Serialize(GuildSimpleInfoObject(pending, profiles))]),
                ];
            }
            return [new(RpcChannels.S2C_PlayerGuild, GuildSyncReply, IntArgs: [GuildStatusNone], Json: [])];
        }

        var args = new List<uint> { GuildStatusMember };
        args.AddRange(guild.Builds.Where(tech => tech.Value.Active)
            .OrderBy(tech => tech.Key).Select(tech => (uint)tech.Key));
        args.Add((uint)DonationsRemaining(_progress.Guild));
        var members = BuildGuildMembers(guild, profiles);
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerGuild, GuildSyncReply, IntArgs: [.. args],
                Json: [GuildInfoJson(guild, members)]),
        };
        replies.AddRange(MemberFrames(members));
        if (_guildChatHistoryUid != guild.Uid)
        {
            _guildChatHistoryUid = guild.Uid;
            replies.AddRange(GuildChatHistoryFrames(guild));
        }
        return replies;
    }

    /// <summary>Create(273): creates the shared guild record owned by the caller.</summary>
    private IReadOnlyList<SyncChannels.Reply> CreateGuild(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<string> text,
        IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is not null) return RefuseGuild(GuildErrNoGuild);
        if (SocialStore.GuildByApplication(SocialUid()) is not null) return RefuseGuild(GuildErrOther);

        var name = Arg(text, 0).Trim();
        var ad = Arg(text, 1);
        var qq = Arg(text, 2);
        if (name.Length is < GuildNameMin or > GuildNameMax) return RefuseGuild(GuildErrNameLength, name);
        if (ad.Length > GuildTextMax || qq.Length > GuildQqMax) return RefuseGuild(GuildErrTextTooLong);

        var selfUid = SocialUid();
        var now = Now();
        var seed = new SocialGuild
        {
            Uid = GuildUidOf(Account),
            Name = name,
            AdText = ad,
            QQ = qq,
            Area = args.Count > 0 ? (int)args[0] : 0,
            Comment = "",
            EditTime = 0,
            UpdateTime = now,
            OwnerUid = selfUid,
        };
        SeedMissingBuilds(seed);
        foreach (var group in GuildTables.BuildGroups)
        {
            var unlocked = group == GuildOwnGroup || GuildTables.IsOpenAt(group, 1);
            seed.Builds[group] = new SocialGuildBuild { Level = unlocked ? 1 : 0, Xp = 0 };
        }
        foreach (var group in GuildTables.EquipGroups)
            seed.Equip[group] = new SocialGuildBuild();
        seed.Members[selfUid] = new SocialGuildMember
        {
            Rank = (int)GuildPresidentRank,
            JoinedAt = now,
            LastSeen = now,
        };

        var outcome = SocialStore.TryCreateGuild(seed, out var created);
        if (outcome == GuildCreateOutcome.NameTaken) return RefuseGuild(GuildErrUsedName, name);
        if (outcome != GuildCreateOutcome.Ok || created is null) return RefuseGuild(GuildErrOther);

        MirrorGuild(created, _progress.Guild);
        _progress.Guild.DonationDate = LocalDate();
        _progress.Guild.DonationsUsed = 0;
        PublishOwnProfile();
        _guildChatHistoryUid = created.Uid;
        var members = BuildGuildMembers(created, profiles);
        // 529 replaces MyGuild and only carries the quota, so the roster has to be re-sent after it.
        return
        [
            new(RpcChannels.S2C_PlayerGuild, GuildCreateReply,
                IntArgs: [(uint)DonationsRemaining(_progress.Guild)], Json: [GuildInfoJson(created, members)]),
            .. MemberFrames(members),
        ];
    }

    /// <summary>
    /// Quit(278): a non-president leaves the roster; a one-member president disbands the guild; a
    /// president with other members hands the guild to a successor. Remaining online members are
    /// pushed a fresh sync (or 535 when the guild is gone).
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> QuitGuild(
        SocialGuild? guild, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return RefuseGuild(GuildErrNoGuild);
        var selfUid = SocialUid();
        var outcome = SocialStore.LeaveGuild(guild.Uid, selfUid, Now(), out var updated);
        if (outcome == GuildLeaveOutcome.NotFound) return RefuseGuild(GuildErrNoGuild);
        _progress.Guild.Reset();
        _guildChatHistoryUid = "";
        if (Account.Length > 0) PublishOwnProfile();
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerGuild, GuildQuitReply, Json: []),
        };
        if (outcome == GuildLeaveOutcome.Disbanded)
        {
            var gone = new SyncChannels.Reply(RpcChannels.S2C_PlayerGuild, GuildDisbandReply, Json: [""]);
            foreach (var memberUid in guild.Members.Keys)
            {
                if (memberUid == selfUid) continue;
                PushToProfile(FindProfile(memberUid, profiles), gone);
            }
        }
        else if (updated is not null)
        {
            PushGuildSyncToOthers(updated, profiles, selfUid);
        }
        return replies;
    }

    /// <summary>Donate(281): pays into the shared tech ladder; quota stays per-account.</summary>
    private IReadOnlyList<SyncChannels.Reply> Donate(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return RefuseGuild(GuildErrNoGuild);
        if (args.Count < 4 || (int)args[0] != GuildSkillType) return RefuseGuild(GuildErrDonate);

        IReadOnlyList<SyncChannels.Reply> result;
        SocialGuildLog? appended = null;
        var found = SocialStore.WithGuild(guild.Uid, live =>
        {
            var group = (int)args[1];
            if (!live.Builds.TryGetValue(group, out var build)) return RefuseGuild(GuildErrDonate);
            if (GuildRowOf(group, build.Level) is not { needXp: > 0 } rung) return RefuseGuild(GuildErrDonate);

            var batches = 0;
            var gained = 0;
            var costs = new List<(int Material, int Cost)>();
            for (var pair = 2; pair + 1 < args.Count; pair += 2)
            {
                if (args[pair + 1] == 0) continue;
                if (rung.Material((int)args[pair]) is not { Length: 2 } price) return RefuseGuild(GuildErrDonate);
                var cost = price[0] * (int)args[pair + 1];
                if (WalletBalance((int)args[pair]) < cost) return RefuseGuild(GuildErrDonate);
                batches += (int)args[pair + 1];
                gained += price[1] * (int)args[pair + 1];
                costs.Add(((int)args[pair], cost));
            }
            if (batches == 0 || batches > DonationsRemaining(_progress.Guild)) return RefuseGuild(GuildErrDonate);

            foreach (var (material, cost) in costs) AddCurrency(material, -cost);
            if (_progress.Guild.DonationDate != LocalDate())
            {
                _progress.Guild.DonationDate = LocalDate();
                _progress.Guild.DonationsUsed = 0;
            }
            _progress.Guild.DonationsUsed += batches;

            var oldLevel = build.Level;
            var level = oldLevel;
            var xp = build.Xp + gained;
            while (GuildRowOf(group, level) is { needXp: > 0 } next && xp >= next.needXp)
            {
                xp -= next.needXp;
                level++;
            }
            build.Level = level;
            build.Xp = xp;
            if (group == GuildOwnGroup) OpenGuildBuilds(live);
            var actorName = GuildDisplayName();
            appended = SocialStore.AddGuildLog(live, group == GuildOwnGroup
                ? level > oldLevel
                    ? $"{actorName} 为公会捐献，公会升级到了 {level} 级"
                    : $"{actorName} 为公会发展捐献了 {gained} 点经验"
                : level > oldLevel
                    ? $"{actorName} 为公会科技捐献，科技设施提升到了 {level} 级"
                    : $"{actorName} 为公会科技捐献了 {gained} 点经验", Now());

            var replies = new List<SyncChannels.Reply>
            {
                new(RpcChannels.S2C_PlayerGuild, GuildDonateReply,
                    IntArgs: [(uint)GuildSkillType, (uint)group, (uint)level, (uint)xp, (uint)gained,
                        (uint)DonationsRemaining(_progress.Guild)],
                    Json: [SyncChannels.GeneralUid]),
            };
            replies.AddRange(CurrencyPushes(costs));
            return replies;
        }, out result);
        if (!found) return RefuseGuild(GuildErrNoGuild);

        RefreshMirror(guild.Uid);
        // Other online members see the ladder move too; the client handles 537 for every recipient.
        if (result.Count > 0 && result[0].Cmd == GuildDonateReply)
            foreach (var memberUid in guild.Members.Keys)
            {
                if (memberUid == SocialUid()) continue;
                PushToProfile(FindProfile(memberUid, profiles), result[0]);
            }
        if (appended is not null)
        {
            var updated = SocialStore.GuildById(guild.Uid) ?? guild;
            PushGuildLogToOthers(updated, profiles, appended, SocialUid());
            result = [.. result, GuildLogFrame(appended)];
        }
        return result;
    }

    /// <summary>BuildSet(288): switch a tech on/off within the guild's active cap.</summary>
    private IReadOnlyList<SyncChannels.Reply> SetTechActive(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return RefuseGuild(GuildErrNoGuild);
        if (args.Count == 0) return RefuseGuild(GuildErrNoGuild);

        IReadOnlyList<SyncChannels.Reply> result;
        SocialGuildLog? appended = null;
        var found = SocialStore.WithGuild(guild.Uid, live =>
        {
            if (!live.Builds.TryGetValue((int)args[0], out var build)) return RefuseGuild(GuildErrNoGuild);
            var turningOn = args.Count > 1 && args[1] != 0;
            var atCap = live.Builds.Count(tech => tech.Value.Active) >=
                        GuildTables.GuildLevel(live.Level).activeCap;
            var wasActive = build.Active;
            build.Active = turningOn && build.Level > 0 && !atCap;
            if (build.Active != wasActive)
                appended = SocialStore.AddGuildLog(live,
                    build.Active
                        ? $"{GuildDisplayName()} 开启了科技设施 {args[0]}"
                        : $"{GuildDisplayName()} 关闭了科技设施 {args[0]}", Now());
            return (IReadOnlyList<SyncChannels.Reply>)
            [
                build.Active
                    ? new(RpcChannels.S2C_PlayerGuild, GuildBuildSetReply, IntArgs: [args[0], 1])
                    : new(RpcChannels.S2C_PlayerGuild, GuildBuildSetReply, IntArgs: [args[0]]),
            ];
        }, out result);
        if (!found) return RefuseGuild(GuildErrNoGuild);
        RefreshMirror(guild.Uid);
        if (result.Count > 0 && result[0].Cmd == GuildBuildSetReply)
            foreach (var memberUid in guild.Members.Keys)
            {
                if (memberUid == SocialUid()) continue;
                PushToProfile(FindProfile(memberUid, profiles), result[0]);
            }
        if (appended is not null)
        {
            var updated = SocialStore.GuildById(guild.Uid) ?? guild;
            PushGuildLogToOthers(updated, profiles, appended, SocialUid());
            result = [.. result, GuildLogFrame(appended)];
        }
        return result;
    }

    /// <summary>SetRankLabel(291): six custom titles, stored on the shared guild record.</summary>
    private IReadOnlyList<SyncChannels.Reply> SetRankLabels(
        SocialGuild? guild, IReadOnlyList<string> text, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return RefuseGuild(GuildErrNoGuild);
        if (text.Any(label => label.Length > GuildTextMax)) return RefuseGuild(GuildErrTextTooLong);

        var labels = text.Take(GuildRankLabelCount).ToList();
        IReadOnlyList<SyncChannels.Reply> result;
        SocialGuildLog? appended = null;
        var found = SocialStore.WithGuild(guild.Uid, live =>
        {
            if (!live.Members.TryGetValue(SocialUid(), out var actor) || actor.Rank < GuildPresidentRank)
                return RefuseGuild(GuildErrOther);
            var changed = false;
            for (var rank = 0; rank < labels.Count; rank++)
            {
                if (live.RankLabels.TryGetValue(rank + 1, out var old) && old == labels[rank]) continue;
                live.RankLabels[rank + 1] = labels[rank];
                changed = true;
            }
            if (changed)
                appended = SocialStore.AddGuildLog(live, $"{GuildDisplayName()} 修改了公会职位名称", Now());
            return (IReadOnlyList<SyncChannels.Reply>)
            [
                new(RpcChannels.S2C_PlayerGuild, GuildRankLabelReply, Json: [.. labels]),
            ];
        }, out result);
        if (!found) return RefuseGuild(GuildErrNoGuild);
        RefreshMirror(guild.Uid);
        if (result.Count > 0 && result[0].Cmd == GuildRankLabelReply)
            foreach (var memberUid in guild.Members.Keys)
            {
                if (memberUid == SocialUid()) continue;
                PushToProfile(FindProfile(memberUid, profiles), result[0]);
            }
        if (appended is not null)
        {
            var updated = SocialStore.GuildById(guild.Uid) ?? guild;
            PushGuildLogToOthers(updated, profiles, appended, SocialUid());
            result = [.. result, GuildLogFrame(appended)];
        }
        return result;
    }

    /// <summary>Edit(308): 2 recruitment notice + QQ, 3 bulletin.</summary>
    private IReadOnlyList<SyncChannels.Reply> EditGuild(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<string> text,
        IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return RefuseGuild(GuildErrNoGuild);
        var type = args.Count > 0 ? (int)args[0] : 0;
        if (type is not (2 or 3)) return [];
        if (Arg(text, 0).Length > GuildTextMax || type == 2 && Arg(text, 1).Length > GuildQqMax)
            return RefuseGuild(GuildErrTextTooLong);

        IReadOnlyList<SyncChannels.Reply> result;
        SocialGuildLog? appended = null;
        var found = SocialStore.WithGuild(guild.Uid, live =>
        {
            if (!live.Members.TryGetValue(SocialUid(), out var actor) || actor.Rank < GuildPresidentRank)
                return RefuseGuild(GuildErrOther);
            if (type == 2)
            {
                var changed = live.AdText != Arg(text, 0) || live.QQ != Arg(text, 1);
                live.AdText = Arg(text, 0);
                live.QQ = Arg(text, 1);
                live.UpdateTime = Now();
                if (changed)
                    appended = SocialStore.AddGuildLog(live, $"{GuildDisplayName()} 更新了招募信息", Now());
                return (IReadOnlyList<SyncChannels.Reply>)
                [
                    new(RpcChannels.S2C_PlayerGuild, GuildEditReply, IntArgs: [2],
                        Json: [live.AdText, live.QQ]),
                ];
            }
            var commentChanged = live.Comment != Arg(text, 0);
            live.Comment = Arg(text, 0);
            live.EditTime = Now();
            if (commentChanged)
                appended = SocialStore.AddGuildLog(live, $"{GuildDisplayName()} 更新了公会公告", Now());
            return (IReadOnlyList<SyncChannels.Reply>)
            [
                new(RpcChannels.S2C_PlayerGuild, GuildEditReply, IntArgs: [3, (uint)live.EditTime],
                    Json: [live.Comment]),
            ];
        }, out result);
        if (!found) return RefuseGuild(GuildErrNoGuild);
        RefreshMirror(guild.Uid);
        if (result.Count > 0 && result[0].Cmd == GuildEditReply)
            foreach (var memberUid in guild.Members.Keys)
            {
                if (memberUid == SocialUid()) continue;
                PushToProfile(FindProfile(memberUid, profiles), result[0]);
            }
        if (appended is not null)
        {
            var updated = SocialStore.GuildById(guild.Uid) ?? guild;
            PushGuildLogToOthers(updated, profiles, appended, SocialUid());
            result = [.. result, GuildLogFrame(appended)];
        }
        return result;
    }

    /// <summary>Search(304): lists guilds filtered by name substring and optional area.</summary>
    private IReadOnlyList<SyncChannels.Reply> SearchGuilds(
        IReadOnlyList<uint> args, IReadOnlyList<string> text, IReadOnlyList<SocialProfile>? profiles)
    {
        var area = args.Count > 0 ? (int)args[0] : 0;
        var name = Arg(text, 0).Trim();
        var found = SocialStore.AllGuilds()
            .Where(guild => area == 0 || guild.Area == area)
            .Where(guild => name.Length == 0 || guild.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(guild => guild.UpdateTime)
            .ThenBy(guild => guild.Uid, StringComparer.Ordinal)
            .Take(24)
            .Select(guild => GuildSimpleInfoObject(guild, profiles))
            .ToList();
        return
        [
            new(RpcChannels.S2C_PlayerGuild, GuildSearchReply, Json: [JsonSerializer.Serialize(found)]),
        ];
    }

    /// <summary>Apply(274): apply=1 files a request, apply=0 withdraws it.</summary>
    private IReadOnlyList<SyncChannels.Reply> ApplyToGuild(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<string> text,
        IReadOnlyList<SocialProfile>? profiles)
    {
        var apply = args.Count > 0 ? args[0] : 1u;
        var targetUid = Arg(text, 0);
        var requestedName = Arg(text, 1);
        var selfUid = SocialUid();
        if (apply == 0)
        {
            SocialStore.CancelGuildApply(targetUid, selfUid);
            return
            [
                new(RpcChannels.S2C_PlayerGuild, GuildApplyReply, IntArgs: [0u],
                    Json: [targetUid, requestedName]),
            ];
        }
        if (guild is not null) return RefuseGuild(GuildErrOther);
        var target = SocialStore.GuildById(targetUid);
        if (target is null) return RefuseGuild(GuildErrNoGuild);

        var maxMembers = GuildTables.GuildLevel(target.Level).memberCap;
        var outcome = SocialStore.ApplyGuild(
            target.Uid, selfUid, maxMembers, SocialStore.MaxGuildApplications, Now());
        return outcome switch
        {
            GuildApplyOutcome.Ok or GuildApplyOutcome.AlreadyApplied =>
            [
                new(RpcChannels.S2C_PlayerGuild, GuildApplyReply, IntArgs: [1u],
                    Json: [target.Uid, target.Name]),
            ],
            GuildApplyOutcome.NotFound => RefuseGuild(GuildErrNoGuild),
            GuildApplyOutcome.MemberFull => RefuseGuild(GuildErrMemberFull),
            GuildApplyOutcome.ApplyFull => RefuseGuild(GuildErrApplyFull),
            _ => RefuseGuild(GuildErrOther),
        };
    }

    /// <summary>
    /// ApplyList(307): the applicant board in the DataSegment pair. The handler frame carries flag
    /// 0; the extras string is the plain uid → online-time map fillApply expects.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ApplyFrames(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles)
    {
        var applicants = guild.Applications.OrderBy(pair => pair.Value.AppliedAt)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal).ToList();
        if (applicants.Count == 0) return SegmentedGuild(0, "[]", "[]");
        var roster = new Dictionary<string, object>();
        var notes = new Dictionary<string, int>();
        foreach (var (uid, _) in applicants)
        {
            var profile = FindProfile(uid, profiles);
            roster[uid] = new Dictionary<string, object>
            {
                ["uid"] = uid,
                ["playername"] = profile?.Name ?? uid,
                ["pid"] = "",
                ["ptype"] = 0,
                ["alv"] = (uint)Math.Max(0, profile?.Level ?? 1),
                ["rbp"] = (uint)Math.Max(0, profile?.Power ?? 0),
                ["team"] = new JsonArray(),
            };
            notes[uid] = 0;
        }
        return SegmentedGuild(0, JsonSerializer.Serialize(roster), JsonSerializer.Serialize(notes));
    }

    /// <summary>Check(276): approve or refuse an applicant; 532 confirms and 545 updates the applicant.</summary>
    private IReadOnlyList<SyncChannels.Reply> CheckGuildApplication(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<string> text,
        IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return [];
        var agree = args.Count > 0 && args[0] != 0;
        var applicantUid = Arg(text, 0);
        var maxMembers = GuildTables.GuildLevel(guild.Level).memberCap;
        var outcome = SocialStore.ResolveGuildApplication(
            guild.Uid, SocialUid(), applicantUid, agree, maxMembers, Now(), out var updated);
        var applicantProfile = FindProfile(applicantUid, profiles) ?? SocialStore.Profile(applicantUid);

        if (outcome == GuildCheckOutcome.Accepted && updated is not null)
        {
            RefreshMirror(guild.Uid);
            var replies = new List<SyncChannels.Reply>
            {
                new(RpcChannels.S2C_PlayerGuild, GuildCheckReply, IntArgs: [1u], Json: [applicantUid]),
            };
            replies.AddRange(MemberFrames(updated, profiles));
            replies.Add(new SyncChannels.Reply(RpcChannels.S2C_PlayerGuild, GuildMemberModifyReply,
                IntArgs: [1u, (uint)updated.Members.Count], Json: []));
            if (updated.Logs.Count > 0) replies.Add(GuildLogFrame(updated.Logs[^1]));
            if (applicantProfile is not null)
            {
                var rows = BuildGuildMembers(updated, profiles, applicantUid);
                PushToProfile(applicantProfile, new SyncChannels.Reply(
                    RpcChannels.S2C_PlayerGuild, GuildCheckTargetReply,
                    IntArgs: [1u, ViewerQuota(applicantProfile.Account)],
                    Json: [GuildInfoJson(updated, rows)]));
                foreach (var frame in MemberFrames(rows)) PushToProfile(applicantProfile, frame);
                PushGuildChatHistoryToProfile(applicantProfile, updated);
            }
            PushGuildSyncToOthers(updated, profiles, SocialUid(), applicantUid);
            return replies;
        }
        if (outcome == GuildCheckOutcome.Rejected && updated is not null)
        {
            if (applicantProfile is not null)
                PushToProfile(applicantProfile, new SyncChannels.Reply(
                    RpcChannels.S2C_PlayerGuild, GuildCheckTargetReply, IntArgs: [0u], Json: [""]));
            return
            [
                new(RpcChannels.S2C_PlayerGuild, GuildCheckReply, IntArgs: [0u], Json: [applicantUid]),
            ];
        }
        return outcome switch
        {
            GuildCheckOutcome.NotFound => RefuseGuild(GuildErrNoGuild),
            GuildCheckOutcome.MemberFull => RefuseGuild(GuildErrMemberFull),
            _ => RefuseGuild(GuildErrOther),
        };
    }

    /// <summary>Kick(277): removes a lower-ranked member and pushes 546 to them if online.</summary>
    private IReadOnlyList<SyncChannels.Reply> KickGuildMember(
        SocialGuild? guild, IReadOnlyList<string> text, IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return [];
        var targetUid = Arg(text, 0);
        var outcome = SocialStore.KickMember(guild.Uid, SocialUid(), targetUid, Now(), out var updated);
        if (outcome != GuildKickOutcome.Ok || updated is null)
        {
            return outcome switch
            {
                GuildKickOutcome.NotFound => RefuseGuild(GuildErrNoGuild),
                _ => RefuseGuild(GuildErrOther),
            };
        }
        RefreshMirror(guild.Uid);
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerGuild, GuildKickReply, Json: [targetUid]),
        };
        replies.AddRange(MemberFrames(updated, profiles));
        replies.Add(new SyncChannels.Reply(RpcChannels.S2C_PlayerGuild, GuildMemberModifyReply,
            IntArgs: [1u, (uint)updated.Members.Count], Json: []));
        if (updated.Logs.Count > 0) replies.Add(GuildLogFrame(updated.Logs[^1]));
        var targetProfile = FindProfile(targetUid, profiles) ?? SocialStore.Profile(targetUid);
        if (targetProfile is not null)
        {
            PushToProfile(targetProfile, new SyncChannels.Reply(
                RpcChannels.S2C_PlayerGuild, GuildKickTargetReply, Json: [targetUid]));
            ClearGuildChatHistorySeed(targetProfile.Account);
        }
        PushGuildSyncToOthers(updated, profiles, SocialUid(), targetUid);
        return replies;
    }

    /// <summary>SetRank(280): president assigns a rank; rank 6 hands over the guild.</summary>
    private IReadOnlyList<SyncChannels.Reply> SetGuildMemberRank(
        SocialGuild? guild, IReadOnlyList<uint> args, IReadOnlyList<string> text,
        IReadOnlyList<SocialProfile>? profiles)
    {
        if (guild is null) return [];
        var newRank = args.Count > 0 ? (int)args[0] : 0;
        var targetUid = Arg(text, 0);
        var outcome = SocialStore.SetMemberRank(
            guild.Uid, SocialUid(), targetUid, newRank, Now(), out var updated);
        if (outcome != GuildRankOutcome.Ok || updated is null)
        {
            return outcome switch
            {
                GuildRankOutcome.NotFound => RefuseGuild(GuildErrNoGuild),
                _ => RefuseGuild(GuildErrOther),
            };
        }
        RefreshMirror(guild.Uid);
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerGuild, GuildSetRankReply,
                IntArgs: [(uint)newRank], Json: [targetUid]),
        };
        if (newRank == (int)GuildPresidentRank)
        {
            // The client's set_rank handler demotes its "1" row but leaves OwnerUID stale, so a
            // full sync right after it refreshes owner_uid and every other row for the old leader.
            // The full sync already carries the new log entry, so no separate 580 is appended here.
            replies.AddRange(SyncRepliesForViewer(updated, profiles, SocialUid()));
        }
        else
        {
            // set_rank itself dispatches no event; the member list UI is holding its loading lock
            // until a fresh roster lands and triggers its refresh.
            replies.AddRange(MemberFrames(updated, profiles));
            if (updated.Logs.Count > 0) replies.Add(GuildLogFrame(updated.Logs[^1]));
        }
        PushGuildSyncToOthers(updated, profiles, SocialUid());
        return replies;
    }

    // ------------------------------------------------------------------ roster / guild JSON

    /// <summary>One row of the guild roster, with the fields both 562 strings and 528 need.</summary>
    private sealed record GuildMemberRow(
        string Key, string Uid, string Name, uint Level, uint Power, uint Rank, bool Self,
        int ChallengePoint, int OnlineTime, string TeamJson);

    /// <summary>
    /// Builds the roster as seen by <paramref name="viewerUid"/> (defaults to the current session).
    /// The viewer's own row is always keyed "1"; every other member keeps its social uid.
    /// </summary>
    private IReadOnlyList<GuildMemberRow> BuildGuildMembers(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles, string? viewerUidOverride = null)
    {
        var selfUid = SocialUid();
        var viewerUid = viewerUidOverride ?? selfUid;
        var dayKey = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        var rows = new List<GuildMemberRow>();
        foreach (var (uid, member) in guild.Members)
        {
            var profile = uid == selfUid
                ? SocialProfile.From(_progress, Account)
                : FindProfile(uid, profiles);
            var isViewer = uid == viewerUid;
            var rank = (uint)Math.Clamp(member.Rank, 1, 6);
            if (uid == guild.OwnerUid) rank = GuildPresidentRank;
            var team = uid == selfUid
                ? TeamSnapshot.Json(_progress, _progress.TeamSelect)
                : profile is not null ? _progressStore?.TeamSnapshotJson(profile.Account) ?? "[[],[]]" : "[[],[]]";
            var challenge = uid == selfUid
                ? (_progress.Challenge.Day == dayKey ? _progress.Challenge.TotalDamage : 0)
                : (profile is not null && profile.ChallengeDay == dayKey ? profile.ChallengeTotalDamage : 0);
            var online = isViewer ? 0 : (int)Math.Clamp(profile?.UpdatedAt ?? 0, 0, int.MaxValue);
            rows.Add(new GuildMemberRow(
                isViewer ? SyncChannels.GeneralUid : uid,
                uid,
                profile?.Name ?? uid,
                (uint)Math.Max(0, profile?.Level ?? 0),
                (uint)Math.Max(0, profile?.Power ?? 0),
                rank,
                isViewer,
                challenge,
                online,
                team));
        }
        return rows
            .OrderByDescending(row => row.Rank)
            .ThenByDescending(row => row.Self)
            .ThenBy(row => row.Name, StringComparer.Ordinal)
            .ToList();
    }

    private IReadOnlyList<SyncChannels.Reply> MemberFrames(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles) =>
        MemberFrames(BuildGuildMembers(guild, profiles));

    private IReadOnlyList<SyncChannels.Reply> MemberFrames(IReadOnlyList<GuildMemberRow> members) =>
        SegmentedGuild(1, GuildRosterJson(members), GuildRosterNotesJson(members));

    private IReadOnlyList<SyncChannels.Reply> SyncRepliesForViewer(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles, string viewerUid)
    {
        var viewingSelf = viewerUid == SocialUid();
        var profile = FindProfile(viewerUid, profiles);
        if (!viewingSelf && profile is null) return [];
        var rows = BuildGuildMembers(guild, profiles, viewerUid);
        var args = new List<uint> { GuildStatusMember };
        args.AddRange(guild.Builds.Where(tech => tech.Value.Active)
            .OrderBy(tech => tech.Key).Select(tech => (uint)tech.Key));
        args.Add(viewingSelf
            ? (uint)DonationsRemaining(_progress.Guild)
            : ViewerQuota(profile?.Account ?? ""));
        return
        [
            new(RpcChannels.S2C_PlayerGuild, GuildSyncReply, IntArgs: [.. args],
                Json: [GuildInfoJson(guild, rows)]),
            .. MemberFrames(rows),
        ];
    }

    private SocialProfile? FindProfile(string uid, IReadOnlyList<SocialProfile>? profiles)
    {
        if (uid.Length == 0) return null;
        if (profiles is not null)
            foreach (var profile in profiles)
                if (profile.Uid == uid) return profile;
        return SocialStore.Profile(uid);
    }

    private void PushGuildSyncToOthers(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles, params string[] excluded)
    {
        var skip = new HashSet<string>(excluded, StringComparer.Ordinal);
        foreach (var memberUid in guild.Members.Keys)
        {
            if (skip.Contains(memberUid)) continue;
            var profile = FindProfile(memberUid, profiles);
            if (profile is null) continue;
            foreach (var reply in SyncRepliesForViewer(guild, profiles, memberUid))
                PushToProfile(profile, reply);
        }
    }

    private static void PushToProfile(SocialProfile? profile, SyncChannels.Reply reply)
    {
        if (profile is null || profile.Account.Length == 0) return;
        PushToAccount(profile.Account, reply);
    }

    private string GuildDisplayName()
    {
        var name = _progress.PlayerName.Trim();
        return name.Length > 0 ? name : "玩家";
    }

    private static SyncChannels.Reply GuildLogFrame(SocialGuildLog entry) =>
        new(RpcChannels.S2C_PlayerGuild, GuildLogReply, IntArgs: [],
            Json: [JsonSerializer.Serialize(new Dictionary<string, object>
            {
                ["event"] = entry.Event,
                ["time"] = entry.Time,
            })]);

    private static SyncChannels.Reply GuildChatFrame(SocialGuildChat message) =>
        new(RpcChannels.S2C_PlayerChatRoom, ChatGuildMsgReply, IntArgs: [0u],
            Json: [message.Name, message.Uid, message.Msg, "", ""]);

    private static IReadOnlyList<SyncChannels.Reply> GuildChatHistoryFrames(SocialGuild guild) =>
        (guild.Chat ?? []).TakeLast(SocialStore.GuildChatHistoryReplay).Select(GuildChatFrame).ToList();

    /// <summary>Seeds the last messages into an account's client and remembers that this session has them.</summary>
    private static void PushGuildChatHistoryToProfile(SocialProfile? profile, SocialGuild guild)
    {
        if (profile is null || profile.Account.Length == 0) return;
        var conn = GateService.Find(profile.Account);
        if (conn is null) return;
        conn.Session._guildChatHistoryUid = guild.Uid;
        foreach (var frame in GuildChatHistoryFrames(guild))
            _ = SendPushFrameAsync(conn, SyncChannels.Build(frame, id: 0));
    }

    private static void ClearGuildChatHistorySeed(string account)
    {
        if (account.Length == 0) return;
        var conn = GateService.Find(account);
        if (conn is not null) conn.Session._guildChatHistoryUid = "";
    }

    /// <summary>
    /// Pushes one new activity log entry (580) and a roster refresh so an open 成员→日志 page
    /// redraws immediately. Used for actions whose other recipients do not get a full 528 sync.
    /// </summary>
    private void PushGuildLogToOthers(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles, SocialGuildLog entry, params string[] excluded)
    {
        var skip = new HashSet<string>(excluded, StringComparer.Ordinal);
        var logFrame = GuildLogFrame(entry);
        foreach (var memberUid in guild.Members.Keys)
        {
            if (skip.Contains(memberUid)) continue;
            var profile = FindProfile(memberUid, profiles);
            if (profile is null) continue;
            PushToProfile(profile, logFrame);
            foreach (var frame in MemberFrames(BuildGuildMembers(guild, profiles, memberUid)))
                PushToProfile(profile, frame);
        }
    }

    private uint ViewerQuota(string account) =>
        _progressStore?.GuildDonationRemaining(account, LocalDate()) ?? (uint)GuildDonationQuota;

    private IReadOnlyList<SyncChannels.Reply> SegmentedGuild(uint flag, string data, string extra)
    {
        var asOf = (uint)Now();
        return
        [
            new(RpcChannels.S2C_PlayerGuild, GuildMembersReply, IntArgs: [flag, asOf], Json: ["1"]),
            new(RpcChannels.S2C_PlayerGuild, GuildMembersReply, IntArgs: [flag, asOf], Json: [data, extra]),
        ];
    }

    private Dictionary<string, object> GuildSimpleInfoObject(
        SocialGuild guild, IReadOnlyList<SocialProfile>? profiles)
    {
        var owner = guild.OwnerUid == SocialUid()
            ? _progress.PlayerName
            : FindProfile(guild.OwnerUid, profiles)?.Name ?? "";
        return new Dictionary<string, object>
        {
            ["uid"] = guild.Uid,
            ["name"] = guild.Name,
            ["owner_name"] = owner,
            ["owner_pid"] = "",
            ["owner_ptype"] = 0,
            ["ad_text"] = guild.AdText,
            ["Area"] = guild.Area,
            ["member_count"] = guild.Members.Count,
            ["updatetime"] = guild.UpdateTime,
            ["lv"] = (uint)Math.Max(1, guild.Level),
        };
    }

    private string GuildInfoJson(SocialGuild guild, IReadOnlyList<GuildMemberRow> members)
    {
        var owner = members.FirstOrDefault(member => member.Uid == guild.OwnerUid)
                    ?? members.OrderByDescending(member => member.Rank).FirstOrDefault();
        var ownerKey = owner is null ? "" : owner.Self ? SyncChannels.GeneralUid : owner.Uid;
        var equip = GuildTables.EquipGroups
            .GroupBy(GuildTables.EquipField)
            .ToDictionary(field => field.Key, _ => new Dictionary<string, object>());
        foreach (var (group, build) in guild.Equip)
            equip[GuildTables.EquipField(group)][group.ToString()] = BuildFrame(build);
        var logs = new Dictionary<string, object>();
        var logIndex = 1;
        foreach (var entry in guild.Logs ?? [])
        {
            logs[(logIndex++).ToString(CultureInfo.InvariantCulture)] = new Dictionary<string, object>
            {
                ["event"] = entry.Event,
                ["time"] = entry.Time,
            };
        }

        return JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["uid"] = guild.Uid,
            ["name"] = guild.Name,
            ["owner_name"] = owner?.Name ?? "",
            ["owner_uid"] = ownerKey,
            ["owner_pid"] = "",
            ["owner_ptype"] = 0,
            ["ad_text"] = guild.AdText,
            ["comment"] = guild.Comment,
            ["editTime"] = guild.EditTime,
            ["QQ"] = guild.QQ,
            ["Area"] = guild.Area,
            ["member_count"] = guild.Members.Count,
            ["updatetime"] = guild.UpdateTime,
            ["build"] = guild.Builds.OrderBy(tech => tech.Key).ToDictionary(
                tech => tech.Key.ToString(), tech => BuildFrame(tech.Value)),
            ["build_weapon"] = Ordered(equip["build_weapon"]),
            ["build_armor"] = Ordered(equip["build_armor"]),
            ["build_quartz"] = Ordered(equip["build_quartz"]),
            ["log"] = logs,
            ["rank_label"] = guild.RankLabels.OrderBy(title => title.Key).ToDictionary(
                title => title.Key.ToString(), title => title.Value),
        });
    }

    /// <summary>An equipment tab keyed by group number, which stringifies as 100 before 2.</summary>
    private static Dictionary<string, object> Ordered(Dictionary<string, object> tab) =>
        tab.OrderBy(entry => int.Parse(entry.Key, CultureInfo.InvariantCulture))
            .ToDictionary(entry => entry.Key, entry => entry.Value);

    /// <summary>One rung of one facility. `active` is not here: it rides in the sync's int list.</summary>
    private static object BuildFrame(SocialGuildBuild build) =>
        new Dictionary<string, object> { ["lv"] = build.Level, ["xp"] = build.Xp };

    private static string GuildRosterJson(IReadOnlyList<GuildMemberRow> members)
    {
        var roster = new Dictionary<string, object>();
        foreach (var member in members)
        {
            roster[member.Key] = new Dictionary<string, object>
            {
                ["uid"] = member.Key,
                ["playername"] = member.Name,
                ["pid"] = "",
                ["ptype"] = 0,
                ["alv"] = member.Level,
                ["rbp"] = member.Power,
                ["team"] = JsonNode.Parse(member.TeamJson) ?? new JsonArray(),
            };
        }
        return JsonSerializer.Serialize(roster);
    }

    private static string GuildRosterNotesJson(IReadOnlyList<GuildMemberRow> members)
    {
        var notes = new Dictionary<string, object>();
        foreach (var member in members)
        {
            notes[member.Key] = new Dictionary<string, object>
            {
                ["rank"] = member.Rank,
                ["contribution"] = 0,
                ["challenge_point"] = member.ChallengePoint,
                ["ol_time"] = member.OnlineTime,
            };
        }
        return JsonSerializer.Serialize(notes);
    }

    // ------------------------------------------------------------------ tables helpers

    /// <summary>Adds any missing facility groups and default rank titles to a record.</summary>
    private static void SeedMissingBuilds(SocialGuild guild)
    {
        foreach (var group in GuildTables.BuildGroups)
            guild.Builds.TryAdd(group, new SocialGuildBuild { Level = group == GuildOwnGroup ? 1 : 0 });
        foreach (var group in GuildTables.EquipGroups)
            guild.Equip.TryAdd(group, new SocialGuildBuild());
        for (var rank = 1; rank <= GuildRankLabelCount; rank++)
        {
            if (guild.RankLabels.TryGetValue(rank, out var label) && label.Length > 0) continue;
            if (rank - 1 < GuildTables.RankLabels.Count) guild.RankLabels[rank] = GuildTables.RankLabels[rank - 1];
        }
    }

    private static void OpenGuildBuilds(SocialGuild guild)
    {
        var guildLevel = guild.Level;
        foreach (var (group, build) in guild.Builds)
        {
            if (build.Level == 0 && GuildTables.IsOpenAt(group, guildLevel)) build.Level = 1;
        }
        foreach (var (group, build) in guild.Equip)
        {
            if (build.Level == 0 && GuildTables.Equip(group, 1) is { } first && first.lockLv <= guildLevel)
                build.Level = 1;
        }
    }

    private static GuildTables.Row? GuildRowOf(int group, int level) =>
        group == GuildOwnGroup
            ? level <= GuildTables.MaxGuildLevel ? GuildTables.GuildLevel(level) : null
            : GuildTables.Skill(group, level);

    private static int DonationsRemaining(PlayerProgress.GuildProgress guild) =>
        (int)GuildDonationRemaining(guild, LocalDate());

    internal static uint GuildDonationRemaining(PlayerProgress.GuildProgress guild, string today) =>
        guild.DonationDate == today
            ? (uint)Math.Max(0, GuildDonationQuota - guild.DonationsUsed)
            : GuildDonationQuota;

    private IEnumerable<SyncChannels.Reply> CurrencyPushes(IEnumerable<(int Material, int Cost)> costs) =>
        costs.Select(cost => cost.Material).Distinct().Select(CurrencyReply);

    internal static string GuildUidOf(string account)
    {
        unchecked
        {
            var hash = 2166136261u;
            foreach (var character in account)
            {
                hash ^= character;
                hash *= 16777619;
            }
            return hash.ToString(CultureInfo.InvariantCulture);
        }
    }

    private static string Arg(IReadOnlyList<string> text, int index) =>
        index < text.Count ? text[index] : "";

    private static int Now() => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    private static IReadOnlyList<SyncChannels.Reply> RefuseGuild(int errno, params string[] text) =>
        [new(RpcChannels.S2C_PlayerGuild, GuildErrorReply, IntArgs: [(uint)errno], Json: text)];
}