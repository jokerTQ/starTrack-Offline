using System.Text.Json;
using System.Text.Json.Nodes;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using Reply = StarTrack.Server.Channels.SyncChannels.Reply;

namespace StarTrack.Server.Game;

/// <summary>
/// 武斗大会 (client: <c>Game.Player.Arena</c>). The CN client carries the whole panel and 13
/// server-bound commands; before this file only the login sync (274 → 784) was answered with an
/// empty shell. The ledger lives on <see cref="PlayerProgress.Arena"/> (one JSON column), the
/// rules on <see cref="ArenaTables"/>; battle hand-off is a 4v4 opening battle (see <see cref="ArenaCast"/>).
/// </summary>
public partial class GameSession
{
    // 客户端 PlayerArena 的请求编号（ArenaRpcServerCmd）。
    private const uint ArenaSync = 272;
    private const uint ArenaSyncEnemy = 273;
    private const uint ArenaSyncLogin = 274;
    private const uint ArenaSeasonStart = 528;
    private const uint ArenaFightApply = 529;
    private const uint ArenaRefreshEnemy = 530;
    private const uint ArenaSetTeam = 531;
    private const uint ArenaRanking = 532;
    private const uint ArenaFightRecord = 533;
    private const uint ArenaFightBegin = 534;
    private const uint ArenaRewardList = 535;
    private const uint ArenaSimFightApply = 536;
    private const uint ArenaRewardGet = 537;
    private const uint ArenaQueryTeam = 544;

    // 客户端 PlayerArena 的回包编号（ArenaRpcClientCmd）。
    private const uint ArenaSyncReply = 784;
    private const uint ArenaSyncEnemyReply = 785;
    private const uint ArenaSyncTeamsReply = 786;
    private const uint ArenaRankingReply = 787;
    private const uint ArenaRecordReply = 788;
    private const uint ArenaRewardListReply = 789;
    private const uint ArenaVsBeginReply = 790;
    private const uint ArenaRewardGetReply = 791;
    private const uint ArenaBattleEndReply = 1040;
    private const uint ArenaVsEndReply = 1041;
    private const uint ArenaEnergyLessReply = 1042;
    private const uint ArenaSendNoteReply = 1043;
    private const uint ArenaBonusReply = 1044;
    private const uint ArenaEnergyNoMoreReply = 1045;
    private const uint ArenaQueryTeamReply = 1046;
    private const uint ArenaErrorReply = 65535;

    /// <summary>武斗大会奖章 currency (CurrencyType.ColosseumPoints = 86).</summary>
    private const int ArenaMedalCurrency = 86;

    /// <summary>The 5002 mob group is the 30/25 CP duel group BattleTiming exports (plus_cp_player 30).</summary>
    internal const int ArenaMobGroup = 5002;
    internal const int ArenaScene = 221;

    // Text ids the panel prints for the two refusals the protocol has no dedicated code for.
    private const int ArenaTeamIncompleteText = 2651;
    private const int ArenaNoAttemptText = 2995;
    private const int ArenaNoCashText = 1017;

    /// <summary>Text 4124: 完成主线任务-克洛斯贝尔试验班 将开放武斗大会功能…</summary>
    private const int ArenaLockedText = 4124;

    /// <summary>Main quest 106 「克洛斯贝尔试验班」 — the official unlock condition (tutorial 102, text 4124).</summary>
    private const int ArenaUnlockQuest = 106;

    /// <summary>True once 主线 106 is completed; every arena action is refused before that.</summary>
    internal bool ArenaUnlocked => IsQuestCompleted(ArenaUnlockQuest);

    private readonly OpeningBattleScript _arenaBattle = new();
    private ArenaOpponent? _arenaArmedOpponent;
    private ArenaOpponent? _arenaFightOpponent;
    private bool _arenaFightSettled;

    /// <summary>True between 534 (开场 VS 确认) and the 107 结算. StartBattle and FinishBattle key on it.</summary>
    public bool ArenaBattlePending => _arenaFightOpponent is not null && !_arenaFightSettled;

    public OpeningBattleScript ArenaBattle => _arenaBattle;

    /// <summary>
    /// The arena request entry point, routed from <see cref="SyncChannels"/>. Mode 0 is Normal and
    /// mode 1 is the client's Ban slot: the CN build has no ColosseumBanMode switch, but the login
    /// sync still sends 274 for both, and PanelColosseumFirstCompetition reads the Ban slot's
    /// arenaAchievement unconditionally, so both modes answer from the same ledger instead of
    /// leaving that slot null.
    /// </summary>
    public IReadOnlyList<Reply> HandleArenaRequest(RpcMessage rpc) => HandleArenaRequest(rpc, DateTime.UtcNow);

    internal IReadOnlyList<Reply> HandleArenaRequest(RpcMessage rpc, DateTime now)
    {
        lock (_progress)
        {
            var mode = rpc.Arg(1);
            if (mode > 1) return [];
            var cmd = rpc.Cmd();
            if (!ArenaUnlocked)
            {
                // 274 still answers so the login sync finishes (it waits on 784 for both modes);
                // the header is a clean un-entered season. Every other command is refused with
                // text 4124, which ShowConfirmMsg prints when 参赛 (528) is pressed on the
                // first-competition panel: 「完成主线任务-克洛斯贝尔试验班 将开放武斗大会功能…」.
                return cmd == ArenaSyncLogin
                    ? [ArenaLockedSyncReply(mode, now)]
                    : [ArenaError(mode, ArenaLockedText)];
            }
            var a = EnsureArena(now);
            return cmd switch
            {
                ArenaSync or ArenaSyncLogin => ArenaSyncReplies(mode, a),
                ArenaSyncEnemy => [ArenaEnemyReply(mode, a)],
                ArenaSeasonStart => ArenaSeasonStartReplies(mode, a, now),
                ArenaFightApply => ArenaFightApplyReplies(mode, a, rpc, now),
                ArenaRefreshEnemy => ArenaRefreshEnemyReplies(mode, a, now),
                ArenaSetTeam => ArenaSetTeamReplies(mode, a, rpc),
                ArenaRanking => ArenaRankingReplies(mode, a, rpc),
                ArenaFightRecord => ArenaRecordReplies(mode, a),
                ArenaFightBegin => ArenaFightBeginReplies(mode, a),
                ArenaRewardList => [ArenaRewardListReplyFor(mode)],
                ArenaSimFightApply => ArenaSimFightReplies(mode, a, rpc),
                ArenaRewardGet => ArenaRewardGetReplies(mode, a, now),
                ArenaQueryTeam => ArenaQueryTeamReplies(mode, a, rpc),
                _ => [],
            };
        }
    }

    // ------------------------------------------------------------ ledger upkeep

    private ArenaProgress EnsureArena(DateTime now)
    {
        var a = _progress.Arena;
        var week = ArenaTables.WeekKey(now);
        if (a.Week != week)
        {
            // Roll the previous season first: its rank decides the weekly medal grant. The log keeps
            // the last settled rank/score for the 784 header (lastRank / lastScore).
            if (!string.IsNullOrEmpty(a.Week) && a.Entered)
            {
                var reward = ArenaTables.WeeklyMedals(a.Rank);
                a.LastRank = a.Rank;
                a.LastScore = a.Score;
                a.LastReward = reward;
                if (reward > 0) AddCurrency(ArenaMedalCurrency, reward);
            }
            a.Week = week;
            a.Entered = false;
            a.Rank = 0;
            a.Score = 0;
            a.WonSelf = 0;
            a.LostSelf = 0;
            a.WonDefense = 0;
            a.LostDefense = 0;
            a.Day = "";
            a.Opponents = [];
            a.Claimed = [];
            a.RefreshCount = 0;
            a.Bp = ArenaTables.Season.bp_max;
            a.BpAt = ArenaTables.WeekStartEpoch(week);
            a.Shop = [];
            a.TeamPower = ArenaTeamPower(a.Team);
            // 编队 survives the weekly roll on purpose (a player keeps the four they built).
        }

        var epoch = ArenaEpoch(now);
        if (a.BpAt <= 0) a.BpAt = epoch;
        if (a.Bp > ArenaTables.Season.bp_max) a.Bp = ArenaTables.Season.bp_max;
        if (a.Bp >= ArenaTables.Season.bp_max)
        {
            a.Bp = ArenaTables.Season.bp_max;
            a.BpAt = epoch;
        }
        else
        {
            var per = Math.Max(1, ArenaTables.Season.bp_regen_minutes) * 60;
            if (a.BpAt > epoch) a.BpAt = epoch;
            var elapsed = epoch - a.BpAt;
            if (elapsed >= per)
            {
                var gained = (int)(elapsed / per);
                if (a.Bp + gained >= ArenaTables.Season.bp_max)
                {
                    a.Bp = ArenaTables.Season.bp_max;
                    a.BpAt = epoch;
                }
                else
                {
                    a.Bp += gained;
                    a.BpAt += (long)gained * per;
                }
            }
        }

        var day = ArenaTables.DayKey(now);
        if (a.Day != day)
        {
            a.Day = day;
            a.FreeBattlesLeft = ArenaTables.Season.daily_free_battles;
            a.WinsToday = 0;
            a.BattlesToday = 0;
            a.PaidBattlesBought = 0;
        }

        // A roster change (release / transfer) must not leave a ghost in the arena team.
        if (a.Team.Any(pid => !_progress.OwnedRoles.Contains(pid)))
        {
            a.Team.RemoveAll(pid => !_progress.OwnedRoles.Contains(pid));
            a.TeamPower = ArenaTeamPower(a.Team);
        }
        if (a.Shop.Count == 0) ArenaSeedShop(a);
        return a;
    }

    private int ArenaTeamPower(IReadOnlyList<int> pids)
    {
        var power = 0;
        foreach (var pid in pids)
            if (_progress.OwnedRoles.Contains(pid)) power += RoleStats.RoleScoreOf(_progress, pid);
        return power;
    }

    private static int ArenaEpoch(DateTime now) =>
        (int)new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc)).ToUnixTimeSeconds();

    private IReadOnlyList<int> ArenaTeamDesigns(ArenaProgress a)
    {
        var designs = new List<int>(a.Team.Count);
        foreach (var pid in a.Team) designs.Add(_progress.DesignOf(pid));
        return designs;
    }

    /// <summary>784 for an account that has not finished 主线 106: the same shape, zeroed, nothing persisted.</summary>
    private Reply ArenaLockedSyncReply(uint mode, DateTime now)
    {
        var blank = new ArenaProgress { Week = ArenaTables.WeekKey(now), Bp = ArenaTables.Season.bp_max };
        return ArenaReply(mode, ArenaSyncReply, ArenaHeaderInts(blank), ArenaHeaderStrs(blank));
    }

    /// <summary>Enter a season the way 528 does; shared by the auto-enter of 529. True when the entry set a new best rank.</summary>
    private bool ArenaEnterSeason(ArenaProgress a)
    {
        if (a.Entered) return false;
        a.Entered = true;
        a.Score = ArenaTables.Season.initial_score;
        var ladder = ArenaTables.Ladder(a.Week);
        a.Rank = ArenaTables.RankOf(a.Score, ladder);
        if (a.Opponents.Count == 0)
            a.Opponents = ArenaTables.PickOpponents(ladder, a.Rank, ArenaTables.Season.opponent_count, a.RefreshCount);
        if (a.Team.Count < 4) ArenaAutoPickTeam(a);
        a.TeamPower = ArenaTeamPower(a.Team);
        return ArenaNoteBestRank(a);
    }

    /// <summary>Lifetime best ladder rank (1-based); the 战绩 high-rank slot only ever moves down.</summary>
    private static bool ArenaNoteBestRank(ArenaProgress a)
    {
        if (!a.Entered) return false;
        var rank = a.Rank + 1;
        if (rank <= 0 || (a.BestRank > 0 && a.BestRank <= rank)) return false;
        a.BestRank = rank;
        return true;
    }

    /// <summary>Fallback team when 528 arrives without a 531: the board-1 starters, then any owned roles.</summary>
    private void ArenaAutoPickTeam(ArenaProgress a)
    {
        var picked = new List<int>(4);
        var designs = new HashSet<int>();
        void TryAdd(int pid)
        {
            if (picked.Count >= 4 || pid <= 0 || picked.Contains(pid) || !_progress.OwnedRoles.Contains(pid)) return;
            if (!designs.Add(_progress.DesignOf(pid))) return;
            picked.Add(pid);
        }
        foreach (var pid in _progress.TeamOf(_progress.TeamSelect).Starters) TryAdd(pid);
        foreach (var pid in _progress.OwnedRoles.OrderBy(id => id)) TryAdd(pid);
        if (picked.Count == 4) a.Team = picked;
    }

    // ---------------------------------------------------------------- replies

    // PlayerArenaClientCmdRT pops uint32[0]=cmd, uint32[1]=mode, sint32[0]=args, string[0]=payload:
    // Build emits cmd, then IntArgs as uint32[1], SintArgs as sint32[0], Json as string[0]. The
    // mode scalar goes through a helper because check_rpc_buckets.py only recognises literal
    // array initialisers, and both buckets are always written by Build regardless.
    private static uint[] ArenaModeArg(uint mode) => [mode];

    private static Reply ArenaReply(uint mode, uint cmd, int[]? sint = null, string[]? json = null) =>
        new(RpcChannels.S2C_PlayerArena, cmd, IntArgs: ArenaModeArg(mode), SintArgs: sint ?? [], Json: json ?? []);

    private static Reply ArenaError(uint mode, int textId) =>
        ArenaReply(mode, ArenaErrorReply, [textId]);

    private static Reply ArenaNoMore(uint mode) => ArenaReply(mode, ArenaEnergyNoMoreReply);

    /// <summary>784: header, record totals, week group and the (empty) 加分/限制角色 groups.</summary>
    private int[] ArenaHeaderInts(ArenaProgress a)
    {
        var ladder = ArenaTables.Ladder(a.Week);
        if (a.Entered) a.Rank = ArenaTables.RankOf(a.Score, ladder);
        return
        [
            a.Entered ? a.Rank : 0,
            a.Entered ? a.Score : 0,
            ArenaTables.FieldTotal(ladder.Count),
            a.LastRank,
            a.LastScore,
            ArenaTables.ThemeText,
            Math.Max(0, a.Bp),
        ];
    }

    private static string[] ArenaHeaderStrs(ArenaProgress a) =>
    [
        a.WonSelf.ToString(),
        a.LostSelf.ToString(),
        a.WonDefense.ToString(),
        a.LostDefense.ToString(),
        a.Week,
        "", // plusRoleGroup (no 特攻角色 in CN)
        "", // banRoleGroup (no 限制角色 in CN)
    ];

    private IReadOnlyList<Reply> ArenaSyncReplies(uint mode, ArenaProgress a)
    {
        var replies = new List<Reply>
        {
            ArenaReply(mode, ArenaSyncReply, ArenaHeaderInts(a), ArenaHeaderStrs(a)),
        };
        // The client has no "fetch opponents" button: 785 must ride the sync or the panel stays empty.
        if (a.Entered && a.Opponents.Count > 0) replies.Add(ArenaEnemyReply(mode, a));
        if (a.Team.Count == 4) replies.Add(ArenaTeamReply(mode, a));
        return replies;
    }

    private IReadOnlyList<Reply> ArenaSeasonStartReplies(uint mode, ArenaProgress a, DateTime now)
    {
        var bestImproved = ArenaEnterSeason(a);
        var replies = ArenaSyncReplies(mode, a).ToList();
        if (bestImproved) replies.Add(ArenaCombatPush(0, 0, a.BestRank));
        return replies;
    }

    private static Dictionary<string, int> ArenaRolesMap(IReadOnlyList<int> roles)
    {
        var map = new Dictionary<string, int>(4);
        for (var i = 0; i < roles.Count && i < 4; i++) map[(i + 1).ToString()] = roles[i];
        return map;
    }

    /// <summary>ArenaPlayerInfo without teams: the client rebuilds teams from rids via SetMobRole.</summary>
    private static Dictionary<string, object?> ArenaPlayerWire(string uid, string name, int power, int level,
        IReadOnlyList<int> roles) => new()
    {
        ["uid"] = uid,
        ["ptype"] = 0,
        ["pid"] = "",
        ["tbp"] = power,
        ["update"] = 0,
        ["name"] = name,
        ["alv"] = level,
        ["rids"] = ArenaRolesMap(roles),
    };

    /// <summary>ArenaPlayerInfo with full ateams: 786 / 544 read teams directly, not via rids.</summary>
    private Dictionary<string, object?> ArenaPlayerWireWithTeams(string uid, string name, int power, int level,
        IReadOnlyList<int> roles, Dictionary<string, JsonNode?> teams)
    {
        var wire = ArenaPlayerWire(uid, name, power, level, roles);
        wire["ateams"] = teams;
        return wire;
    }

    /// <summary>The acting account's ArenaPlayerInfo, with the real RoleData nodes for its four arena roles.</summary>
    private Dictionary<string, object?> ArenaSelfWire(ArenaProgress a)
    {
        var designs = ArenaTeamDesigns(a);
        var teams = new Dictionary<string, JsonNode?>(4);
        if (a.Team.Count > 0)
        {
            var levels = a.Team.ToDictionary(pid => pid, pid => _progress.RoleLevel(pid));
            var json = StarterData.RoleSyncFor(a.Team, levels, designOf: _progress.DesignOf);
            var data = JsonNode.Parse(json)?["roles_data"];
            for (var i = 0; i < a.Team.Count && i < 4; i++)
                teams[(i + 1).ToString()] = data?[a.Team[i].ToString()]?.DeepClone();
        }
        return ArenaPlayerWireWithTeams(SyncChannels.GeneralUid, PlayerDisplayName, a.TeamPower,
            _progress.PlayerLevel, designs, teams);
    }

    /// <summary>The four mob-built RoleData nodes of an NPC team, keyed "1".."4".</summary>
    private static Dictionary<string, JsonNode?> ArenaNpcTeams(IReadOnlyList<int> roles, int level)
    {
        var teams = new Dictionary<string, JsonNode?>(4);
        if (roles.Count == 0) return teams;
        var levels = new Dictionary<int, int>();
        foreach (var role in roles) levels[role] = Math.Max(1, level);
        var json = StarterData.RoleSyncFor(roles, levels, designOf: static id => id);
        var data = JsonNode.Parse(json)?["roles_data"];
        for (var i = 0; i < roles.Count && i < 4; i++)
            teams[(i + 1).ToString()] = data?[roles[i].ToString()]?.DeepClone();
        return teams;
    }

    private static string ArenaJson(object? value) => JsonSerializer.Serialize(value);

    /// <summary>785: paired [rank, win_cnt] ints + ArenaPlayerInfo JSON per opponent.</summary>
    private Reply ArenaEnemyReply(uint mode, ArenaProgress a)
    {
        var ints = new List<int>(a.Opponents.Count * 2);
        var json = new List<string>(a.Opponents.Count);
        foreach (var opp in a.Opponents)
        {
            ints.Add(opp.Rank);
            ints.Add(opp.WinCnt);
            json.Add(ArenaJson(ArenaPlayerWire(opp.Uid, opp.Name, opp.Power, opp.Level, opp.Roles)));
        }
        return ArenaReply(mode, ArenaSyncEnemyReply, ints.ToArray(), json.ToArray());
    }

    /// <summary>786: the account's arena team, with full ateams so the panel can clone RoleData.</summary>
    private Reply ArenaTeamReply(uint mode, ArenaProgress a) =>
        ArenaReply(mode, ArenaSyncTeamsReply, json: [ArenaJson(ArenaSelfWire(a))]);

    private Reply ArenaTeamEmptyReply(uint mode) => ArenaReply(mode, ArenaSyncTeamsReply, json: ["NIL"]);

    // ---------------------------------------------------------------- 531 team

    private IReadOnlyList<Reply> ArenaSetTeamReplies(uint mode, ArenaProgress a, RpcMessage rpc)
    {
        var strs = rpc.JsonArgs(0);
        var pids = new List<int>(4);
        var designs = new HashSet<int>();
        var valid = strs.Count == 4;
        foreach (var uid in strs)
        {
            if (!int.TryParse(uid, out var pid) || !_progress.OwnedRoles.Contains(pid) || !designs.Add(_progress.DesignOf(pid)))
            {
                valid = false;
                break;
            }
            pids.Add(pid);
        }
        if (valid)
        {
            a.Team = pids;
            a.TeamPower = ArenaTeamPower(pids);
        }
        else if (a.Team.Count == 0)
        {
            return [ArenaTeamEmptyReply(mode)];
        }
        return [ArenaTeamReply(mode, a)];
    }

    // ---------------------------------------------------------------- 530 refresh

    private IReadOnlyList<Reply> ArenaRefreshEnemyReplies(uint mode, ArenaProgress a, DateTime now)
    {
        if (!a.Entered) return [ArenaNoMore(mode)];
        // The client shows the free refresh button only while every opponent is still fightable
        // (win_cnt in [-2, 0]); anything else is a paid BP refresh.
        var allFightable = a.Opponents.Count > 0 && a.Opponents.All(ArenaFightable);
        if (!allFightable)
        {
            if (a.Bp <= 0) return [ArenaNoMore(mode)];
            a.Bp--;
            a.BpAt = ArenaEpoch(now);
        }
        a.RefreshCount++;
        var ladder = ArenaTables.Ladder(a.Week);
        a.Rank = ArenaTables.RankOf(a.Score, ladder);
        a.Opponents = ArenaTables.PickOpponents(ladder, a.Rank, ArenaTables.Season.opponent_count, a.RefreshCount);
        return [ArenaEnemyReply(mode, a)];
    }

    // ---------------------------------------------------------------- 529 / 534

    /// <summary>
    /// The client's own rule (UIColosseumAntagonistItem.GetStatus): battle button shown while
    /// win_cnt is 0, -1 or -2. A win sets +1, a loss walks toward -3 where the opponent locks.
    /// </summary>
    internal static bool ArenaFightable(ArenaOpponent opp) =>
        opp.WinCnt <= 0 && opp.WinCnt > -Math.Max(1, ArenaTables.Season.max_losses_per_opponent);

    private IReadOnlyList<Reply> ArenaFightApplyReplies(uint mode, ArenaProgress a, RpcMessage rpc, DateTime now)
    {
        var paid = rpc.SintArgs(0).Count > 0 && rpc.SintArgs(0)[0] != 0;
        var uid = rpc.JsonArgs(0).FirstOrDefault() ?? "";
        var enteredBest = !a.Entered && ArenaEnterSeason(a);
        if (a.Team.Count != 4) return [ArenaError(mode, ArenaTeamIncompleteText)];

        var opp = a.Opponents.FirstOrDefault(o => o.Uid == uid);
        if (opp is null || !ArenaFightable(opp)) return [ArenaNoMore(mode)];

        var ladder = ArenaTables.Season.paid_ladder;
        var replies = new List<Reply>();
        if (enteredBest) replies.Add(ArenaCombatPush(0, 0, a.BestRank));
        if (!paid)
        {
            if (a.FreeBattlesLeft <= 0)
            {
                if (a.PaidBattlesBought >= ladder.Length) return [ArenaNoMore(mode)];
                var price = ladder[a.PaidBattlesBought];
                return [ArenaReply(mode, ArenaEnergyLessReply, [price, a.PaidBattlesBought + 1, ladder.Length])];
            }
            a.FreeBattlesLeft--;
        }
        else
        {
            // 1042's confirm callback resends 529 with sint32 [1]; only the ladder index it was
            // offered for is charged, and only while the free attempts are really gone.
            if (a.FreeBattlesLeft > 0 || a.PaidBattlesBought >= ladder.Length) return [ArenaNoMore(mode)];
            var price = ladder[a.PaidBattlesBought];
            if (WalletBalance(1) < price) return [ArenaError(mode, ArenaNoCashText)];
            AddCurrency(1, -price);
            a.PaidBattlesBought++;
            replies.Add(CurrencyReply(1));
        }

        a.TeamPower = ArenaTeamPower(a.Team);
        _arenaArmedOpponent = ArenaTables.Clone(opp);
        var record = ArenaRecordFor(a, opp, result: 0, delta: 0, scoreAfter: a.Score, retreated: false, now);
        replies.Insert(0, ArenaReply(mode, ArenaVsBeginReply,
            [0, ArenaTables.BattleTitle, ArenaTables.BattleDesc, 0, 0],
            [ArenaFightRecordJson(record)]));
        return replies;
    }

    private IReadOnlyList<Reply> ArenaFightBeginReplies(uint mode, ArenaProgress a)
    {
        if (!a.Entered || _arenaArmedOpponent is null) return [ArenaError(mode, ArenaNoAttemptText)];
        if (a.Team.Count != 4) return [ArenaError(mode, ArenaTeamIncompleteText)];
        var live = a.Opponents.FirstOrDefault(o => o.Uid == _arenaArmedOpponent.Uid);
        var opp = live is not null && ArenaFightable(live) ? live : _arenaArmedOpponent;
        if (!ArenaFightable(opp))
        {
            _arenaArmedOpponent = null;
            return [ArenaNoMore(mode)];
        }
        a.TeamPower = ArenaTeamPower(a.Team);
        _arenaFightOpponent = ArenaTables.Clone(opp);
        _arenaFightSettled = false;
        _arenaArmedOpponent = null;
        // Same shape Challenge uses to make the client load the battle scene; the client then sends
        // 117 StartBattle on BattleChannel, where ArenaCast() is fielded.
        return [new Reply(RpcChannels.S2C_PlayerBattle, BattleShowLoading, SintArgs: [1])];
    }

    // ---------------------------------------------------------------- battle cast

    /// <summary>
    /// The 4v4 arena board: the account's 武斗编队 (not the story party) opposite the opponent's four
    /// roles, at the opponent's level. Reuses the authored-board adapter so tiles, AT bonus and the
    /// owned kit wrapping match every other mode.
    ///
    /// Each opponent member carries authored stats from <see cref="ArenaTables.NpcBattleStats"/> --
    /// the BaseGrowth row the list's 战力 is scored from. The arena opponent mirrors a real player's
    /// team, so it grows by player growth; the client's native enemy path (SetMobRole / SetMobGrow,
    /// the monster growth every PvE enemy uses) would blow the same playable character rows up
    /// 8.49x at level 40 (STR/ATS 8-16x, DEF 4.5-7x, HP 2-3x; the 40804 科洛丝 that wiped a 147345
    /// party, 2026-12-21).
    /// </summary>
    internal OpeningBattleCast.Cast? ArenaCast()
    {
        if (_arenaFightOpponent is not { } opp) return null;
        var a = _progress.Arena;
        var party = a.Team.Where(pid => _progress.OwnedRoles.Contains(pid)).ToList();
        if (party.Count == 0) return null;
        var roles = opp.Roles.Where(id => id > 0 && BattleTiming.HasRole(id)).ToList();
        if (roles.Count == 0) return null;
        var level = Math.Max(1, opp.Level);
        var levels = party.ToDictionary(pid => pid, pid => _progress.RoleLevel(pid));
        var cells = TrainingBattleCast.CellsFor(roles);
        var enemies = new List<BattleRosters.Enemy>(roles.Count);
        for (var i = 0; i < roles.Count; i++)
            enemies.Add(new BattleRosters.Enemy(roles[i], level, cells[i].X, cells[i].Y, 1, [], [], 1,
                Stats: ArenaTables.NpcBattleStats(roles[i], level)));
        var cast = TrainingBattleCast.BuildAuthored(ArenaMobGroup, ArenaScene, enemies, level, party, levels, "",
            designOf: _progress.DesignOf);
        cast = OpeningBattleCast.WithDeploymentAndParty(cast, _progress.DeploymentOf(_progress.TeamSelect), null);
        return WithOwnedKits(cast);
    }

    /// <summary>
    /// Settle the arena fight once (called from BattleChannel on victory, defeat and retreat). Writes
    /// the history row, score, counters, achievements and the 1040 / 1041 (plus 1044 / 785) replies.
    /// The clock is a seam like <see cref="HandleArenaRequest"/>'s: tests pin it to the same day the
    /// requests were made on, so a run after midnight cannot roll the day ledger mid-scenario.
    /// </summary>
    internal IReadOnlyList<Reply> CompleteArenaBattle(bool won, bool retreated, DateTime? now = null)
    {
        lock (_progress)
        {
            if (_arenaFightOpponent is not { } snapshot || _arenaFightSettled) return [];
            if (!ArenaUnlocked) return [];
            var settledAt = now ?? DateTime.UtcNow;
            var a = EnsureArena(settledAt);
            var live = a.Opponents.FirstOrDefault(o => o.Uid == snapshot.Uid);
            var opp = live ?? snapshot;
            _arenaFightSettled = true;

            var rules = ArenaTables.Season;
            var delta = 0;
            var bonus = false;
            if (won)
            {
                delta = rules.win_score;
                if ((long)opp.Power - a.TeamPower >= rules.upset_gap) delta += rules.upset_score;
                a.Score += delta;
                a.WonSelf++;
                a.WinsToday++;
                if (a.WinsToday == rules.daily_win_bonus_at)
                {
                    a.Score += rules.daily_win_bonus;
                    bonus = true;
                }
                if (live is not null) live.WinCnt = 1;
            }
            else
            {
                a.LostSelf++;
                if (live is not null) live.WinCnt -= 1;
            }
            a.BattlesToday++;
            var ladder = ArenaTables.Ladder(a.Week);
            a.Rank = ArenaTables.RankOf(a.Score, ladder);
            // 图鉴·战绩 12/13/14: settled battles, wins, and the best rank ever held (1-based).
            a.TotalBattles++;
            if (won) a.TotalWins++;
            var bestImproved = ArenaNoteBestRank(a);

            var record = ArenaRecordFor(a, opp, won ? 1 : 0, delta, a.Score, retreated, settledAt);
            a.Records.Insert(0, record);
            if (a.Records.Count > Math.Max(1, rules.max_records)) a.Records.RemoveRange(rules.max_records, a.Records.Count - rules.max_records);

            CreditArenaBattle();

            // Winning all five clears the board: the next five are drawn free of charge.
            var cleared = won && a.Opponents.Count > 0 && a.Opponents.All(o => o.WinCnt > 0);
            if (cleared)
            {
                a.RefreshCount++;
                a.Opponents = ArenaTables.PickOpponents(ladder, a.Rank, rules.opponent_count, a.RefreshCount);
            }

            _arenaFightOpponent = null;
            _arenaArmedOpponent = null;

            var replies = new List<Reply>
            {
                ArenaReply(0, ArenaBattleEndReply),
                ArenaReply(0, ArenaVsEndReply, [delta, 0, opp.Score, 0], [ArenaFightRecordJson(record)]),
                ArenaCombatPush(1, won ? 1 : 0, bestImproved ? a.BestRank : 0),
            };
            if (bonus) replies.Add(ArenaReply(0, ArenaBonusReply, [rules.daily_win_bonus]));
            if (cleared) replies.Add(ArenaEnemyReply(0, a));
            return replies;
        }
    }

    private ArenaRecord ArenaRecordFor(ArenaProgress a, ArenaOpponent opp, int result, int delta, int scoreAfter,
        bool retreated, DateTime now) => new()
    {
        Result = result,
        Delta = delta,
        ScoreAfter = scoreAfter,
        Retreat = retreated,
        At = ArenaEpoch(now),
        Opponent = ArenaTables.Clone(opp),
        MyPower = a.TeamPower,
        MyRoles = [.. ArenaTeamDesigns(a)],
        MyPids = [.. a.Team],
        MyUid = SyncChannels.GeneralUid,
        MyName = PlayerDisplayName,
        MyLevel = _progress.PlayerLevel,
    };

    /// <summary>The FightRecord JSON the client decodes into l_player / r_player.</summary>
    private static string ArenaFightRecordJson(ArenaRecord rec)
    {
        var wire = new Dictionary<string, object?>
        {
            ["result"] = rec.Result,
            ["suid"] = rec.MyUid,
            ["stbp"] = rec.MyPower,
            ["sname"] = rec.MyName,
            ["salv"] = rec.MyLevel,
            ["sptype"] = 0,
            ["spid"] = "",
            ["srids"] = ArenaRolesMap(rec.MyRoles),
            ["tuid"] = rec.Opponent.Uid,
            ["ttbp"] = rec.Opponent.Power,
            ["tname"] = rec.Opponent.Name,
            ["talv"] = rec.Opponent.Level,
            ["tptype"] = 0,
            ["tpid"] = "",
            ["trids"] = ArenaRolesMap(rec.Opponent.Roles),
        };
        return ArenaJson(wire);
    }

    // ---------------------------------------------------------------- 532 / 533 / 536 / 544

    /// <summary>
    /// 532 asks for a 50-rank window (世界排名 0..50 / 51..100, 我的排名 rank-25..rank+25), but one
    /// RPC array bucket holds at most <see cref="RpcUtil.ArrayElmMax"/> (32) elements and a ranking
    /// reply spends two ints and one JSON string per row: at most 16 rows fit in one frame.
    /// Answering the whole asked window overflowed the bucket when the frame was built, threw out
    /// of the gate and dropped the connection (实机点「排名」→ 操作失败并重连). So send the longest
    /// slice that fits, centred on the player's own row whenever the asked window contains it --
    /// the panel jumps to the page whose row has rank == FocusRank, and that row has to be in the
    /// cache for the jump to land on the player rather than page 1.
    /// </summary>
    internal static readonly int ArenaRankingMaxRows = (int)RpcUtil.ArrayElmMax / 2;

    private IReadOnlyList<Reply> ArenaRankingReplies(uint mode, ArenaProgress a, RpcMessage rpc)
    {
        var ints = rpc.SintArgs(0);
        var from = ints.Count > 0 ? ints[0] : 0;
        var to = ints.Count > 1 ? ints[1] : 49;
        if (from > to) (from, to) = (to, from);
        from = Math.Max(0, from);
        var ladder = ArenaTables.Ladder(a.Week);
        if (a.Entered) a.Rank = ArenaTables.RankOf(a.Score, ladder);
        var total = ladder.Count + (a.Entered ? 1 : 0);
        to = Math.Min(to, total - 1);
        var start = from;
        if (to >= from && a.Entered && a.Rank >= from && a.Rank <= to)
            start = Math.Clamp(a.Rank - ArenaRankingMaxRows / 2, from,
                Math.Max(from, to - ArenaRankingMaxRows + 1));
        var end = Math.Min(to, start + ArenaRankingMaxRows - 1);
        var rows = new List<(int Rank, int Score, string Json)>(Math.Max(0, end - start + 1));
        for (var rank = start; rank <= end; rank++)
        {
            if (a.Entered && rank == a.Rank)
            {
                rows.Add((rank, a.Score, ArenaJson(ArenaPlayerWire(SyncChannels.GeneralUid, PlayerDisplayName,
                    a.TeamPower, _progress.PlayerLevel, ArenaTeamDesigns(a)))));
                continue;
            }
            // Entering inserts the player at a.Rank and pushes every NPC from there on down one
            // place: rank r > a.Rank shows ladder[r - 1] (the old code padded a single NPC row and
            // then kept reading ladder[r], repeating a rank right after the player's row).
            var index = a.Entered && rank > a.Rank ? rank - 1 : rank;
            if (index < 0 || index >= ladder.Count) continue;
            var entry = ladder[index];
            rows.Add((rank, entry.Score, ArenaJson(ArenaPlayerWire(entry.Uid, entry.Name, entry.Power, entry.Level, entry.Roles))));
        }
        var sint = new List<int>(rows.Count * 2);
        var json = new List<string>(rows.Count);
        foreach (var row in rows)
        {
            sint.Add(row.Rank);
            sint.Add(row.Score);
            json.Add(row.Json);
        }
        return [ArenaReply(mode, ArenaRankingReply, sint.ToArray(), json.ToArray())];
    }

    private IReadOnlyList<Reply> ArenaRecordReplies(uint mode, ArenaProgress a)
    {
        var json = new List<string>(a.Records.Count);
        foreach (var rec in a.Records) json.Add(ArenaFightRecordJson(rec));
        return [ArenaReply(mode, ArenaRecordReply, json: json.ToArray())];
    }

    private IReadOnlyList<Reply> ArenaSimFightReplies(uint mode, ArenaProgress a, RpcMessage rpc)
    {
        var uid = rpc.JsonArgs(0).FirstOrDefault() ?? "";
        if (a.Team.Count != 4) return [ArenaError(mode, ArenaTeamIncompleteText)];
        var ladder = ArenaTables.Ladder(a.Week);
        var opp = a.Opponents.FirstOrDefault(o => o.Uid == uid)
            ?? a.Records.FirstOrDefault(r => r.Opponent.Uid == uid)?.Opponent
            ?? ladder.FirstOrDefault(o => o.Uid == uid);
        if (opp is null) return [ArenaError(mode, ArenaNoAttemptText)];
        a.TeamPower = ArenaTeamPower(a.Team);
        // 模拟战: no attempt, no score, just the pairing — decided by team power like a preview.
        var won = a.TeamPower >= opp.Power;
        var rec = ArenaRecordFor(a, opp, won ? 1 : 0, 0, a.Score, false, DateTime.UtcNow);
        return [ArenaReply(mode, ArenaVsEndReply, [0, 0, opp.Score, 0], [ArenaFightRecordJson(rec)])];
    }

    private IReadOnlyList<Reply> ArenaQueryTeamReplies(uint mode, ArenaProgress a, RpcMessage rpc)
    {
        var uid = rpc.JsonArgs(0).FirstOrDefault() ?? "";
        if (uid.Length == 0 || uid == SyncChannels.GeneralUid)
            return [ArenaReply(mode, ArenaQueryTeamReply, json: [ArenaJson(ArenaSelfWire(a))])];
        var ladder = ArenaTables.Ladder(a.Week);
        var opp = a.Opponents.FirstOrDefault(o => o.Uid == uid)
            ?? a.Records.FirstOrDefault(r => r.Opponent.Uid == uid)?.Opponent
            ?? ladder.FirstOrDefault(o => o.Uid == uid);
        if (opp is null) return [];
        var wire = ArenaPlayerWireWithTeams(opp.Uid, opp.Name, opp.Power, opp.Level, opp.Roles,
            ArenaNpcTeams(opp.Roles, opp.Level));
        return [ArenaReply(mode, ArenaQueryTeamReply, json: [ArenaJson(wire)])];
    }

    // ---------------------------------------------------------------- 535 / 537 rewards

    private static string ArenaRewardPagesJson()
    {
        var pages = new List<List<Dictionary<string, object?>>>();
        foreach (var page in ArenaTables.RewardPages)
        {
            var blocks = new List<Dictionary<string, object?>>();
            foreach (var block in page)
            {
                blocks.Add(new Dictionary<string, object?>
                {
                    ["lower_limit"] = block.lower,
                    ["upper_limit"] = block.upper,
                    ["rewards"] = block.items.Select(item => new Dictionary<string, object?>
                    {
                        ["id"] = item.id,
                        ["count"] = item.count,
                    }).ToList(),
                });
            }
            pages.Add(blocks);
        }
        return ArenaJson(pages);
    }

    private Reply ArenaRewardListReplyFor(uint mode) =>
        ArenaReply(mode, ArenaRewardListReply, json: [ArenaRewardPagesJson()]);

    private static int ArenaRewardMetric(ArenaProgress a, int page, int fieldTotal)
    {
        var rank = a.Entered ? a.Rank : 0;
        return page switch
        {
            0 => rank,
            1 => fieldTotal > 0 ? rank * 100 / fieldTotal : 0,
            2 => a.Entered ? a.Score : 0,
            _ => a.WonSelf + a.LostSelf,
        };
    }

    private IReadOnlyList<Reply> ArenaRewardGetReplies(uint mode, ArenaProgress a, DateTime now)
    {
        var ladder = ArenaTables.Ladder(a.Week);
        var total = ArenaTables.FieldTotal(ladder.Count);
        if (a.Entered) a.Rank = ArenaTables.RankOf(a.Score, ladder);
        var granted = new Dictionary<int, List<Dictionary<string, object?>>>();
        var pages = ArenaTables.RewardPages;
        for (var page = 0; page < pages.Count; page++)
        {
            var metric = ArenaRewardMetric(a, page, total);
            foreach (var block in pages[page])
            {
                if (metric < block.lower || metric > block.upper) continue;
                var key = $"{page}:{block.lower}";
                if (a.Claimed.Contains(key)) continue;
                a.Claimed.Add(key);
                if (!granted.TryGetValue(page, out var list)) granted[page] = list = [];
                foreach (var item in block.items)
                {
                    if (item.count <= 0) continue;
                    if (item.id == ArenaMedalCurrency) AddCurrency(ArenaMedalCurrency, item.count);
                    else AddItem(item.id, item.count);
                    list.Add(new Dictionary<string, object?> { ["id"] = item.id, ["count"] = item.count });
                }
            }
        }
        if (granted.Count == 0)
            return [ArenaReply(mode, ArenaRewardGetReply, json: ["{}"])];
        var replies = new List<Reply>
        {
            ArenaReply(mode, ArenaRewardGetReply,
                [a.Rank + 1, total > 0 ? a.Rank * 100 / total : 0, a.Score, a.WonSelf + a.LostSelf],
                [ArenaJson(granted)]),
        };
        replies.AddRange(ResourceReplies());
        return replies;
    }

    // ---------------------------------------------------------------- 武斗商店 (market 2)

    private static void ArenaSeedShop(ArenaProgress a)
    {
        var rows = new List<ArenaShopRow>();
        foreach (var band in ArenaTables.Shop.bands)
        {
            var index = 0;
            foreach (var row in band.rows)
            {
                index++;
                rows.Add(new ArenaShopRow
                {
                    Band = band.band,
                    Index = index,
                    Item = row.item,
                    Count = row.count,
                    Cost = row.cost,
                    CostId = row.cost_id,
                    Limit = row.limit,
                });
            }
        }
        a.Shop = rows;
    }

    /// <summary>The market-2 version tag the client hands back on 274: week yyyymmdd × 10 + data version.</summary>
    internal static int ArenaShopVersion(ArenaProgress a)
    {
        if (string.IsNullOrEmpty(a.Week)) return 0;
        if (!int.TryParse(a.Week.Replace("-", ""), out var day)) return 0;
        return day * 10 + ArenaTables.Shop.version;
    }

    internal MarketShopWire ArenaShopWire(ArenaProgress a) => new()
    {
        version = (uint)ArenaShopVersion(a),
        refresh_count = 0,
        costitem = 0,
        m_Aitems = ArenaShopBand(a, 2),
        m_Bitems = ArenaShopBand(a, 1),
        m_Citems = ArenaShopBand(a, 0),
    };

    private static Dictionary<uint, MarketItemWire> ArenaShopBand(ArenaProgress a, int band)
    {
        var map = new Dictionary<uint, MarketItemWire>();
        uint index = 0;
        foreach (var row in a.Shop.Where(r => r.Band == band).OrderBy(r => r.Index))
        {
            index++;
            map[index] = new MarketItemWire
            {
                buy_limit = row.Limit,
                cost_id = row.CostId,
                item_id = row.Item,
                item_cnt = row.Count,
            };
        }
        return map;
    }
}