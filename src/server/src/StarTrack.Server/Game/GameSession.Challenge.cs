using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;

namespace StarTrack.Server.Game;

/// <summary>
/// 挑战: the damage race's panel state, its daily reward claim and the three ranking pushes.
///
/// The client owns no part of this mode. <c>PanelChallenge.OpenPanel</c> sends sync (272) and then
/// paints the panel from the reply: the remaining free attempts (the wire's <c>battleCnt</c>, printed
/// as <c>{0}/3</c>), the best and cumulative damage, the unclaimed daily reward count, the level's
/// reset countdown and the day key. The three ranking tabs have no request command at all; the
/// server pushes them, and <c>PlayerChallenge</c> keys the top list off the day key so a new day
/// clears the client's cached rows.
///
/// The wire shapes are the generated class's own:
///
///   sync       272 -> 784  sint32[rank, highScore, battleCnt, rewardsGot, totalDamage,
///                                 cashCount, resetCount, guildTotal], string 0 = day key
///   fight      528 -> 229 ShowLoading; the client opens the board with 117
///   reward_get 529 -> 785  sint32[lastWorldDamage, lastGuildDamage],
///                           string 0/1 = reward block arrays (see RewardBlocksJson)
///   push           787 friend rows, 788 top rows, 789 guild rows
///   error      65535       sint32[content id]
///
/// 788 is a <c>DataSegment&lt;List&lt;string&gt;&gt;</c>: the header frame only carries <c>"1"</c>, then the
/// body frame carries the team strings and friend rows. The top and guild lists spend two ints per
/// row (rank is 0-based; the client prints rank+1) and one RPC bucket holds at most 32 ints, so each
/// board is capped at 16 rows. The rankings come from the shared multi-account directory (live
/// progress for online accounts, saved snapshots for the rest), scoped to the current daily cycle.
/// </summary>
public sealed partial class GameSession
{
    private const uint ChallengeSyncRequest = 272;
    private const uint ChallengeFightRequest = 528;
    private const uint ChallengeRewardRequest = 529;

    private const uint ChallengeSyncReply = 784;
    private const uint ChallengeRewardReply = 785;
    private const uint ChallengeFriendRankingReply = 787;
    private const uint ChallengeTopRankingReply = 788;
    private const uint ChallengeGuildRankingReply = 789;
    private const uint ChallengeBattleRewardReply = 786;
    private const uint ChallengeErrorReply = 65535;

    /// <summary>Two ints per row and <c>RpcUtil.ArrayElmMax</c> (32) per bucket: at most 16 rows.</summary>
    private const int ChallengeRankingMaxRows = (int)RpcUtil.ArrayElmMax / 2;

    internal const int ChallengeMobGroup = 5001;
    internal const int ChallengeScene = 221;

    /// <summary>The ISO weekday (1=Mon..7=Sun) 528 armed; 0 when no challenge fight is pending.</summary>
    internal int CurrentChallengeWeekday { get; private set; }

    /// <summary>Set when the armed fight's EndReward paid the 786; a second 107 is a no-op.</summary>
    private bool _challengeBattleSettled;

    /// <summary>2555 发生错误（№666），请通知客服人员 -- the client's own text for an unserviceable request.</summary>
    private const int ChallengeUnavailableMessage = 2555;

    public IReadOnlyList<SyncChannels.Reply> HandleChallengeRequest(RpcMessage rpc)
    {
        lock (_progress) return HandleChallengeRequestLocked(rpc, profiles: null);
    }

    /// <summary>
    /// Gate path: pull the shared account directory first (live progress for online accounts, saved
    /// snapshots for the rest) so the three boards rank every account, not just the caller. The
    /// store's read uses non-blocking gates, so awaiting it before taking this account's lock cannot
    /// deadlock against another session.
    /// </summary>
    internal async Task<IReadOnlyList<SyncChannels.Reply>> HandleChallengeRequestAsync(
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
                // A directory read is best-effort: the board still draws the caller's own row.
            }
        }
        lock (_progress) return HandleChallengeRequestLocked(rpc, profiles);
    }

    private IReadOnlyList<SyncChannels.Reply> HandleChallengeRequestLocked(
        RpcMessage rpc, IReadOnlyList<SocialProfile>? profiles)
    {
        return rpc.Cmd() switch
        {
            ChallengeSyncRequest => ChallengeSync(profiles),
            // [0] is a free attempt, [1] the paid attempt. 528 spends the attempt and pushes
            // ShowLoading; the client then opens the board with 117.
            ChallengeFightRequest => StartChallengeFight(
                rpc.Sint32.SelectMany(bucket => bucket).FirstOrDefault() != 0),
            ChallengeRewardRequest => ChallengeReward(profiles),
            _ => [],
        };
    }

    private sealed record ChallengeStanding(
        string Uid, string Account, string Name, int Level,
        int HighScore, int TotalDamage, int GuildTotal, string GuildUid, string GuildName);

    private sealed record ChallengeGuildStanding(string Key, string Name, int TotalDamage);

    private static string GuildKey(string guildUid, string guildName) =>
        guildUid.Length > 0 ? "uid:" + guildUid : guildName.Length > 0 ? "name:" + guildName : "";

    /// <summary>
    /// One row per saved account, with the caller's live aggregate layered over its directory row
    /// and every other account scoped to the current 06:00 cycle (a stale day reads as zero).
    /// </summary>
    private List<ChallengeStanding> BuildStandings(
        IReadOnlyList<SocialProfile>? profiles, string dayKey)
    {
        var byAccount = new Dictionary<string, ChallengeStanding>(StringComparer.OrdinalIgnoreCase);
        if (profiles is not null)
        {
            foreach (var profile in profiles)
            {
                if (profile.Account.Length == 0) continue;
                var account = PlayerProgressStore.NormalizeAccount(profile.Account);
                var sameDay = profile.ChallengeDay == dayKey;
                byAccount[account] = new ChallengeStanding(
                    profile.Uid, account, profile.Name, profile.Level,
                    sameDay ? profile.ChallengeHighScore : 0,
                    sameDay ? profile.ChallengeTotalDamage : 0,
                    sameDay ? profile.ChallengeGuildTotal : 0,
                    profile.GuildUid, profile.GuildName);
            }
        }

        var self = PlayerProgressStore.NormalizeAccount(Account);
        var guild = _progress.Guild;
        byAccount[self] = new ChallengeStanding(
            SocialUid(), self, PlayerDisplayName, _progress.PlayerLevel,
            _progress.Challenge.HighScore, _progress.Challenge.TotalDamage,
            guild.HasGuild ? _progress.Challenge.GuildTotal : 0,
            guild.HasGuild ? guild.Uid : "",
            guild.HasGuild ? guild.Name : "");
        return byAccount.Values.ToList();
    }

    private static List<ChallengeStanding> TopStandings(IReadOnlyList<ChallengeStanding> standings) =>
        standings.Where(row => row.HighScore > 0)
            .OrderByDescending(row => row.HighScore)
            .ThenBy(row => row.Account, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private int OwnTopRank(IReadOnlyList<ChallengeStanding> top)
    {
        var self = PlayerProgressStore.NormalizeAccount(Account);
        for (var i = 0; i < top.Count; i++)
            if (string.Equals(top[i].Account, self, StringComparison.OrdinalIgnoreCase)) return i;
        return 0;
    }

    /// <summary>
    /// Guild totals are shared: accounts carrying the same guild id (cloned saves keep the source's
    /// guild) add their day's damage into one row.
    /// </summary>
    private static List<ChallengeGuildStanding> BuildGuildStandings(
        IReadOnlyList<ChallengeStanding> standings)
    {
        var groups = new Dictionary<string, (string Name, long Total)>(StringComparer.Ordinal);
        foreach (var row in standings)
        {
            var key = GuildKey(row.GuildUid, row.GuildName);
            if (key.Length == 0 || row.GuildName.Length == 0) continue;
            if (groups.TryGetValue(key, out var existing))
            {
                groups[key] = (existing.Name.Length > 0 ? existing.Name : row.GuildName,
                    Math.Min(int.MaxValue, existing.Total + row.GuildTotal));
            }
            else
            {
                groups[key] = (row.GuildName, row.GuildTotal);
            }
        }
        return groups
            .Select(pair => new ChallengeGuildStanding(pair.Key, pair.Value.Name, (int)pair.Value.Total))
            .OrderByDescending(row => row.TotalDamage)
            .ThenBy(row => row.Name, StringComparer.Ordinal)
            .ToList();
    }

    private int OwnGuildTotal(IReadOnlyList<ChallengeGuildStanding> guilds)
    {
        var guild = _progress.Guild;
        if (!guild.HasGuild) return 0;
        var key = GuildKey(guild.Uid, guild.Name);
        foreach (var row in guilds)
            if (row.Key == key) return row.TotalDamage;
        return _progress.Challenge.GuildTotal;
    }

    /// <summary>
    /// 272. The daily ledger rolls over on the first sync after the 06:00 cycle; everything else is
    /// account state. The countdown is sent negative because <c>PanelChallenge.setCountDown</c>
    /// negates it before formatting, so -3600 renders as 剩余1小时.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ChallengeSync(IReadOnlyList<SocialProfile>? profiles)
    {
        var challenge = _progress.Challenge;
        var dayKey = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        challenge.EnsureDay(dayKey);
        var standings = BuildStandings(profiles, dayKey);
        var guilds = BuildGuildStandings(standings);
        var guildTotal = OwnGuildTotal(guilds);
        var top = TopStandings(standings);
        RefreshRewardCount(guildTotal);
        var cashCount = challenge.BattlesLeft == 0 && challenge.PaidCount < ChallengeTables.PaidCosts.Count
            ? ChallengeTables.PaidCosts[challenge.PaidCount]
            : 0;
        var ints = new[]
        {
            OwnTopRank(top),                // rank: 0-based; the panel only prints it when score > 0
            challenge.HighScore,
            challenge.BattlesLeft,          // battleCnt: free attempts remaining, not attempts spent
            challenge.RewardsGot,
            challenge.TotalDamage,
            cashCount,                      // cashCount: next rung of the paid-attempt ladder
            -SecondsUntilDailyCycle(),      // resetCount is negated by the panel
            guildTotal,                     // guildTotal: only travels while the account is in a guild
        };
        var teamCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        return
        [
            ChallengeReply(ChallengeSyncReply, ints, dayKey),
            ChallengeFriendRankingReplies(standings, teamCache),
            .. ChallengeTopRankingReplies(standings, teamCache),
            .. ChallengeGuildRankingReplies(guilds),
        ];
    }

    /// <summary>The row's party RoleData JSON, built once per account per sync.</summary>
    private string ChallengeTeamJson(ChallengeStanding row, Dictionary<string, string> teamCache)
    {
        if (teamCache.TryGetValue(row.Account, out var cached)) return cached;
        var json = string.Equals(row.Account, PlayerProgressStore.NormalizeAccount(Account),
            StringComparison.OrdinalIgnoreCase)
            ? TeamSnapshot.Json(_progress, _progress.TeamSelect)
            : _progressStore?.TeamSnapshotJson(row.Account) ?? "[[],[]]";
        teamCache[row.Account] = json;
        return json;
    }

    /// <summary>
    /// 787: the caller's friends that have a score today, best first; 0-based rank. Each row carries
    /// its full two-row party so the client's team info popup has the same cards the friend fields.
    /// </summary>
    private SyncChannels.Reply ChallengeFriendRankingReplies(
        IReadOnlyList<ChallengeStanding> standings, Dictionary<string, string> teamCache)
    {
        var ownUid = SocialUid();
        var friends = SocialStore.FriendLists(ownUid).Friends;
        var friendSet = new HashSet<string>(friends, StringComparer.Ordinal);
        var rows = standings
            .Where(row => row.HighScore > 0 && friendSet.Contains(row.Uid))
            .OrderByDescending(row => row.HighScore)
            .ThenBy(row => row.Account, StringComparer.OrdinalIgnoreCase)
            .Take((int)RpcUtil.ArrayElmMax)
            .ToList();
        var json = new List<string>(rows.Count);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var team = ChallengeTeamJson(row, teamCache);
            json.Add(JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["uid"] = row.Uid,
                ["rank"] = i,
                ["hs"] = row.HighScore,
                ["lv"] = row.Level,
                ["team"] = JsonNode.Parse(team),
            }));
        }
        return new(RpcChannels.S2C_PlayerChallenge, ChallengeFriendRankingReply, Json: json.ToArray());
    }

    /// <summary>
    /// 788: two frames, because <c>PlayerChallenge.TopRankingReply</c> feeds the first string to a
    /// <c>DataSegment</c> header and returns until its data segment arrives. The header frame carries
    /// only <c>"1"</c>; the body frame carries the team strings and friend rows. 0 rows send
    /// <c>"1"</c> then <c>"[]"</c> + <c>"[]"</c> so the client resets its segment and clears the board.
    /// Each team string is the row's <c>List&lt;List&lt;RoleData&gt;&gt;</c> so clicking a top row opens
    /// the same team popup a friend row does.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ChallengeTopRankingReplies(
        IReadOnlyList<ChallengeStanding> standings, Dictionary<string, string> teamCache)
    {
        var top = TopStandings(standings).Take(ChallengeRankingMaxRows).ToList();
        if (top.Count == 0)
        {
            return
            [
                ChallengeReply(ChallengeTopRankingReply, [], "1"),
                ChallengeReply(ChallengeTopRankingReply, [], "[]", "[]"),
            ];
        }

        var self = PlayerProgressStore.NormalizeAccount(Account);
        var ints = new List<int>(top.Count * 2);
        var teams = new List<string>(top.Count);
        var friends = new List<string>(top.Count);
        for (var i = 0; i < top.Count; i++)
        {
            var row = top[i];
            var isSelf = string.Equals(row.Account, self, StringComparison.OrdinalIgnoreCase);
            ints.Add(i);
            ints.Add(row.HighScore);
            teams.Add(ChallengeTeamJson(row, teamCache));
            friends.Add(JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["uid"] = isSelf ? SyncChannels.GeneralUid : row.Uid,
                ["playername"] = row.Name,
                ["ptype"] = 0,
                ["pid"] = "",
                ["alv"] = row.Level,
            }));
        }
        return
        [
            ChallengeReply(ChallengeTopRankingReply, [], "1"),
            ChallengeReply(ChallengeTopRankingReply, ints.ToArray(),
                JsonSerializer.Serialize(teams), JsonSerializer.Serialize(friends)),
        ];
    }

    /// <summary>789: guilds ranked by shared damage; 0-based rank, at most 16 rows.</summary>
    private IReadOnlyList<SyncChannels.Reply> ChallengeGuildRankingReplies(
        IReadOnlyList<ChallengeGuildStanding> guilds)
    {
        if (guilds.Count == 0)
            return [ChallengeReply(ChallengeGuildRankingReply, [])];

        var guild = _progress.Guild;
        var ownKey = guild.HasGuild ? GuildKey(guild.Uid, guild.Name) : "";
        var ownIndex = ownKey.Length > 0
            ? guilds.ToList().FindIndex(row => row.Key == ownKey)
            : -1;
        var shown = new List<(int Rank, ChallengeGuildStanding Row)>();
        for (var i = 0; i < guilds.Count && i < ChallengeRankingMaxRows; i++)
            shown.Add((i, guilds[i]));
        if (ownIndex >= ChallengeRankingMaxRows && shown.Count > 0)
            shown[^1] = (ownIndex, guilds[ownIndex]);

        var ints = new List<int>(shown.Count * 2);
        var names = new List<string>(shown.Count);
        foreach (var (rank, row) in shown)
        {
            ints.Add(rank);
            ints.Add(row.TotalDamage);
            names.Add(row.Name);
        }
        return
        [
            ChallengeReply(ChallengeGuildRankingReply, ints.ToArray(), names.ToArray()),
        ];
    }

    /// <summary>528: spend one attempt and ask the client to load the day's boss board.</summary>
    private IReadOnlyList<SyncChannels.Reply> StartChallengeFight(bool paid)
    {
        var dayKey = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        var challenge = _progress.Challenge;
        challenge.EnsureDay(dayKey);
        var weekday = IsoWeekday(dayKey);
        if (weekday == 0 || ChallengeTables.BossFor(weekday) is null)
            return [ChallengeError(ChallengeUnavailableMessage)];

        if (paid)
        {
            if (challenge.BattlesLeft > 0 || challenge.PaidCount >= ChallengeTables.PaidCosts.Count)
                return [ChallengeError(ChallengeUnavailableMessage)];
            var cost = ChallengeTables.PaidCosts[challenge.PaidCount];
            if (WalletBalance(1) < cost) return [ChallengeError(ChallengeUnavailableMessage)];
            AddCurrency(1, -cost);
            challenge.PaidCount++;
        }
        else
        {
            if (challenge.BattlesLeft == 0) return [ChallengeError(ChallengeUnavailableMessage)];
            challenge.BattlesLeft--;
        }

        // 每周成就 9230/9232/9234 count a participation, which the spent attempt already is.
        CreditChallengeBattle();
        CurrentChallengeWeekday = weekday;
        _challengeBattleSettled = false;
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1]),
        };
        if (paid) replies.Add(CurrencyReply(1));
        return replies;
    }

    /// <summary>The day's boss on the authored adapter: the account party opposite one boss column.</summary>
    internal OpeningBattleCast.Cast? ChallengeCast()
    {
        if (CurrentChallengeWeekday == 0 ||
            ChallengeTables.BossFor(CurrentChallengeWeekday) is not { } boss) return null;
        var level = Math.Max(1, BattleTiming.LevelManual(boss.roleId));
        var cell = TrainingBattleCast.CellsFor([boss.roleId])[0];
        var stats = new Dictionary<string, int>
        {
            ["MaxHp"] = (int)Math.Min(boss.hp, int.MaxValue),
        };
        var enemy = new BattleRosters.Enemy(
            boss.roleId, level, cell.X, cell.Y, 1, boss.kit.ToArray(), [], 1, Stats: stats);
        var roster = new BattleRosters.Roster(
            $"challenge:{boss.weekday}", ChallengeMobGroup, ChallengeScene, level,
            [enemy], Source: "challenge-schedule");
        ChallengeBattle.EnrageSkillId = boss.ultimateSkillId;
        ChallengeBattle.EnrageBelowPercent = boss.thresholds.Count > 0 ? boss.thresholds[^1] : 0;
        ChallengeBattle.EnrageEveryTurns = boss.enrageEveryTurns;
        return AuthoredCast(roster);
    }

    /// <summary>Pays the armed fight once: damage ledger, per-fight items and the 786 frame.</summary>
    internal IReadOnlyList<SyncChannels.Reply> CompleteChallengeBattle(int damage)
    {
        if (CurrentChallengeWeekday == 0 || _challengeBattleSettled) return [];
        _challengeBattleSettled = true;
        var challenge = _progress.Challenge;
        challenge.EnsureDay(EarlyMainlineData.DailyCycleKey(DateTime.UtcNow));
        var dealt = Math.Max(0, damage);
        if (dealt > challenge.HighScore) challenge.HighScore = dealt;
        challenge.TotalDamage = (int)Math.Min(int.MaxValue, (long)challenge.TotalDamage + dealt);
        if (_progress.Guild.HasGuild)
            challenge.GuildTotal = (int)Math.Min(int.MaxValue, (long)challenge.GuildTotal + dealt);
        // 每周成就 9235-9239's damage tiers; the daily 9155-9157 rows read TotalDamage directly.
        CreditChallengeDamage(dealt);
        RefreshRewardCount();

        IReadOnlyList<ChallengeTables.RewardItem> items = ChallengeTables.PerFight?.items ?? [];
        foreach (var item in items) AddItem(item.id, item.count);
        var json = JsonSerializer.Serialize(
            items.Select(item => new { id = item.id, count = item.count }));
        var replies = new List<SyncChannels.Reply>
        {
            new(RpcChannels.S2C_PlayerChallenge, ChallengeBattleRewardReply, Json: [json]),
        };
        if (items.Count > 0) replies.Add(BackpackReply());
        CurrentChallengeWeekday = 0;
        return replies;
    }

    /// <summary>The ISO weekday (Monday=1..Sunday=7) of a "yyyy-MM-dd HH:mm" cycle key; 0 if static.</summary>
    private static int IsoWeekday(string dayKey)
    {
        if (dayKey.Length < 10 ||
            !DateTime.TryParseExact(dayKey[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date)) return 0;
        return date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
    }

    /// <summary>
    /// 529. The two strings are the world-target and guild-target reward blocks (JSON arrays in the
    /// LuaTableConverter shape; see RewardBlocksJson). Every rung the current damage has crossed above
    /// the claimed lower is paid once, the claimed lower advances to the last newly reached rung, and
    /// a paid claim immediately pushes a fresh 784 so the panel swaps 领取奖励/准备 without reopening.
    /// </summary>
    private IReadOnlyList<SyncChannels.Reply> ChallengeReward(IReadOnlyList<SocialProfile>? profiles)
    {
        var challenge = _progress.Challenge;
        var dayKey = EarlyMainlineData.DailyCycleKey(DateTime.UtcNow);
        challenge.EnsureDay(dayKey);
        var standings = BuildStandings(profiles, dayKey);
        var guilds = BuildGuildStandings(standings);
        var guildTotal = OwnGuildTotal(guilds);
        var world = NewTiers(ChallengeTables.WorldTiers, challenge.TotalDamage, challenge.ClaimedWorldLower);
        var guild = _progress.Guild.HasGuild
            ? NewTiers(ChallengeTables.GuildTiers, guildTotal, challenge.ClaimedGuildLower)
            : [];
        foreach (var row in world.Concat(guild))
            foreach (var item in row.items) AddItem(item.id, item.count);
        if (world.Count > 0) challenge.ClaimedWorldLower = world[^1].lower;
        if (guild.Count > 0) challenge.ClaimedGuildLower = guild[^1].lower;
        RefreshRewardCount(guildTotal);

        var replies = new List<SyncChannels.Reply>
        {
            ChallengeReply(ChallengeRewardReply,
                [challenge.TotalDamage, guildTotal],
                RewardBlocksJson(world), RewardBlocksJson(guild)),
        };
        if (world.Count + guild.Count > 0)
        {
            replies.Add(BackpackReply());
            // The client's claim handler paints the reward report but never clears rewardsGot itself;
            // the panel keeps 领取奖励 lit (and 准备 dark) until the next 784 arrives, so push one now.
            replies.Add(ChallengeSync(profiles)[0]);
        }
        return replies;
    }

    private static List<ChallengeTables.RewardRow> NewTiers(
        IReadOnlyList<ChallengeTables.RewardRow> tiers, int damage, int claimedLower) =>
        tiers.Where(row => row.lower > claimedLower && row.lower <= damage).ToList();

    /// <summary>
    /// The reward block is <c>Dictionary&lt;int, List&lt;ArenaRewardItem&gt;&gt;</c> decoded through the client's
    /// LuaTableConverter: only the JSON-array form works, because its array branch builds the int
    /// keys as index+1 and converts each element without re-entering the converter. A JSON object
    /// with lower-bound keys (or nested non-empty arrays) throws inside the converter and the panel
    /// never shows the reward report.
    /// </summary>
    private static string RewardBlocksJson(IReadOnlyList<ChallengeTables.RewardRow> rows) =>
        JsonSerializer.Serialize(rows.Select(row =>
            row.items.Select(item => new { id = item.id, count = item.count }).ToList()));

    private void RefreshRewardCount(int? guildTotal = null)
    {
        var challenge = _progress.Challenge;
        var world = NewTiers(ChallengeTables.WorldTiers,
            challenge.TotalDamage, challenge.ClaimedWorldLower).Count;
        var guild = _progress.Guild.HasGuild
            ? NewTiers(ChallengeTables.GuildTiers,
                guildTotal ?? challenge.GuildTotal, challenge.ClaimedGuildLower).Count
            : 0;
        challenge.RewardsGot = world + guild;
    }

    private static SyncChannels.Reply ChallengeError(int contentId) =>
        ChallengeReply(ChallengeErrorReply, [contentId]);

    private static SyncChannels.Reply ChallengeReply(uint cmd, int[] ints, params string[] json) =>
        new(RpcChannels.S2C_PlayerChallenge, cmd, SintArgs: ints, Json: json);

    /// <summary>Seconds from now to the next 06:00 cycle; the panel prints its negation.</summary>
    private static int SecondsUntilDailyCycle()
    {
        var now = DateTime.UtcNow;
        var next = EarlyMainlineData.NextDailyCycleUnix(now);
        return next <= 0 ? 0 : (int)Math.Max(0, next - new DateTimeOffset(now).ToUnixTimeSeconds());
    }
}
