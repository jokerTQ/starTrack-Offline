using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 武斗大会 (client: <c>Game.Player.Arena</c>, Colosseum) — the rules and tables behind the mode.
///
/// The CN client ships the whole panel: entry, team editor, opponent list, ranking, history, reward
/// pages and the battle hand-off, but no design rows for the season (there is no arena table in the
/// APK's design export). This document is therefore hand-authored from the public record:
///
///   * 国服三测公告 (2019-05-30, 87G / 第一手游网 / 3DM / 游侠): unlocks after the main quest
///     「克洛斯贝尔试验班」, resets every Thursday 06:00, weekly rewards follow rank/score/battles.
///   * 国服玩家攻略 (微博头条 2019-07-09): start CP 30/45, win +25, a fifth win in one day +50,
///     outnumbered-vs-power upset +50 at a 25000 gap, paid retries cost BC 10 → 20 → 40 → 60.
///   * 日服 (暁の軌跡) wiki: five opponents a day, three losses to one opponent lock it until the
///     list is refreshed, BP refreshes (max 3, one per hour), clearing all five refreshes the list.
///
/// What the CN build does not carry is modelled as absent on purpose, not guessed: there is no
/// ColosseumBanMode switch, so no SPECIAL/EXTRA split and no 特攻/限制角色. The unlock is gated on
/// main quest 106 「克洛斯贝尔试验班」 (text 4124); the 1000-participation core quartz 战斧 is the
/// achievement ladder 3481-3487 (counter `arena_battles`, reward 91600) and the 战绩 slots 12-14
/// live on <see cref="ArenaProgress.TotalBattles"/>/<see cref="ArenaProgress.TotalWins"/>/
/// <see cref="ArenaProgress.BestRank"/>.
/// </summary>
public static class ArenaTables
{
    public sealed class SeasonRules
    {
        public int reset_weekday { get; init; } = 4;
        public int reset_hour { get; init; } = 6;
        public int utc_offset_hours { get; init; } = 8;
        public int initial_score { get; init; } = 1000;
        public int win_score { get; init; } = 25;
        public int upset_gap { get; init; } = 25000;
        public int upset_score { get; init; } = 50;
        public int daily_win_bonus_at { get; init; } = 5;
        public int daily_win_bonus { get; init; } = 50;
        public int daily_free_battles { get; init; } = 5;
        public int[] paid_ladder { get; init; } = [];
        public int bp_max { get; init; } = 3;
        public int bp_regen_minutes { get; init; } = 60;
        public int max_losses_per_opponent { get; init; } = 3;
        public int ladder_size { get; init; } = 1000;
        public int max_records { get; init; } = 30;
        public int opponent_count { get; init; } = 5;
    }

    public sealed class RewardItem
    {
        public int id { get; init; }
        public int count { get; init; }
    }

    public sealed class RewardBlock
    {
        public int lower { get; init; }
        public int upper { get; init; }
        public List<RewardItem> items { get; init; } = [];
    }

    public sealed class WeeklyReward
    {
        public int max_rank { get; init; }
        public int medals { get; init; }
    }

    public sealed class ShopRow
    {
        public int item { get; init; }
        public int count { get; init; }
        /// <summary>The 武斗大会奖章 amount; kept explicit so the server never depends on the cost table.</summary>
        public int cost { get; init; }
        /// <summary>R_DesignCostRow id, checked against the client's cost table (currency 86 only).</summary>
        public int cost_id { get; init; }
        public int limit { get; init; }
    }

    public sealed class ShopBand
    {
        public int band { get; init; }
        public List<ShopRow> rows { get; init; } = [];
    }

    public sealed class ShopRules
    {
        public int version { get; init; } = 1;
        public List<ShopBand> bands { get; init; } = [];
    }

    private sealed class Document
    {
        public List<string> sources { get; init; } = [];
        public SeasonRules season { get; init; } = new();
        public int theme_text { get; init; }
        public int battle_title { get; init; }
        public int battle_desc { get; init; }
        public List<List<RewardBlock>> reward_pages { get; init; } = [];
        public List<WeeklyReward> weekly_rewards { get; init; } = [];
        public ShopRules shop { get; init; } = new();
    }

    private static readonly Document File = Load();

    public static SeasonRules Season => File.season;
    public static int ThemeText => File.theme_text;
    public static int BattleTitle => File.battle_title;
    public static int BattleDesc => File.battle_desc;
    public static IReadOnlyList<IReadOnlyList<RewardBlock>> RewardPages => File.reward_pages;
    public static IReadOnlyList<WeeklyReward> WeeklyRewards => File.weekly_rewards;
    public static ShopRules Shop => File.shop;

    public static int RewardPageCount => File.reward_pages.Count;

    /// <summary>The medal grant for a 0-based season rank; the last row (max_rank 0) is the floor.</summary>
    public static int WeeklyMedals(int rank0)
    {
        var place = Math.Max(0, rank0) + 1;
        foreach (var row in File.weekly_rewards)
            if (row.max_rank > 0 && place <= row.max_rank) return row.medals;
        return File.weekly_rewards.LastOrDefault(row => row.max_rank == 0)?.medals ?? 0;
    }

    private static Document Load()
    {
        var assembly = typeof(ArenaTables).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.arena.json")
            ?? throw new InvalidOperationException("Arena design data is missing.");
        var file = JsonSerializer.Deserialize<Document>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Arena design data is malformed.");
        if (file.season.daily_free_battles <= 0 || file.reward_pages.Count == 0 ||
            file.season.ladder_size <= 0 || file.season.opponent_count <= 0)
            throw new InvalidOperationException("Arena design data is inconsistent.");
        return file;
    }

    // ---------------------------------------------------------------- clock

    /// <summary>Asia/Shanghai wall clock the season boundary is written in (no DST).</summary>
    public static DateTime LocalNow(DateTime utcNow) => utcNow.AddHours(Season.utc_offset_hours);

    /// <summary>
    /// The season key: the local date of the current week's reset Thursday. Weeks run Thursday
    /// 06:00 → next Thursday 06:00; the shifted date drops the 06:00 hour before the weekday is read.
    /// </summary>
    public static string WeekKey(DateTime utcNow)
    {
        var shifted = LocalNow(utcNow).AddHours(-Season.reset_hour);
        var back = ((int)shifted.DayOfWeek - Season.reset_weekday + 7) % 7;
        return shifted.Date.AddDays(-back).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    /// <summary>Epoch seconds of the reset that opened <paramref name="weekKey"/> (Thursday 06:00 local).</summary>
    public static long WeekStartEpoch(string weekKey)
    {
        if (!DateTime.TryParseExact(weekKey, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            return 0;
        var local = date.AddHours(Season.reset_hour);
        return new DateTimeOffset(local, TimeSpan.FromHours(Season.utc_offset_hours)).ToUnixTimeSeconds();
    }

    /// <summary>The day key the daily ledger belongs to (the same 06:00 cycle the rest of the server uses).</summary>
    public static string DayKey(DateTime utcNow) => EarlyMainlineData.DailyCycleKey(utcNow);

    // ---------------------------------------------------------- NPC ladder

    private sealed class Lcg
    {
        private uint _state;
        public Lcg(uint seed) => _state = seed == 0 ? 1u : seed;
        public int Next(int max)
        {
            if (max <= 1) return 0;
            _state = _state * 1664525u + 1013904223u;
            return (int)((_state >> 16) % (uint)max);
        }
        public int Between(int low, int high) => low + Next(high - low);
    }

    private static uint Hash(string text)
    {
        var hash = 2166136261u;
        foreach (var ch in text)
        {
            hash ^= ch;
            hash *= 16777619u;
        }
        return hash;
    }

    private static readonly string[] LadderNames =
    [
        "罗伊德", "艾莉", "缇欧", "兰迪", "诺艾尔", "瓦吉", "莉夏", "艾丝蒂尔", "约修亚", "雪拉扎德",
        "奥利维尔", "克萝伊", "阿加特", "缇妲", "凯文", "莉丝", "玲", "安敦", "金", "乔丝特",
        "亚妮拉丝", "穆拉", "尤莉亚", "科洛丝", "卡西乌斯", "奈尔", "艾南", "塞西尔", "伊莉娅", "莉芙",
        "赛特", "艾莉卡", "克蕾雅", "雪伦", "维克托", "玛基亚", "阿尔伯特", "罗杰", "卡玲", "约兰",
    ];

    private static readonly object LadderGate = new();
    private static string _cachedWeek = "";
    private static List<ArenaOpponent> _cachedLadder = [];

    /// <summary>
    /// The synthetic 1000-name weekly ladder. Same week → same names, scores, teams and powers,
    /// independent of process restarts (FNV hash + 32-bit LCG, no <see cref="Random"/>).
    /// </summary>
    public static IReadOnlyList<ArenaOpponent> Ladder(string week)
    {
        lock (LadderGate)
        {
            if (_cachedWeek == week && _cachedLadder.Count > 0) return _cachedLadder;
            _cachedLadder = BuildLadder(week);
            _cachedWeek = week;
            return _cachedLadder;
        }
    }

    private static List<ArenaOpponent> BuildLadder(string week)
    {
        var rng = new Lcg(Hash("arena:" + week));
        var pool = RosterPool();
        var list = new List<ArenaOpponent>(Season.ladder_size);
        for (var i = 0; i < Season.ladder_size; i++)
        {
            // A triangular-ish spread around the starting score so the middle is crowded and the
            // top is thin, which is what makes climbing feel like climbing.
            var spread = (rng.Between(-420, 421) + rng.Between(-420, 421) + rng.Between(-420, 421)) / 3;
            var score = Math.Clamp(Season.initial_score + spread, 600, 1600);
            var level = Math.Clamp(16 + (score - 600) / 16, 16, 60);
            var roles = PickRoles(rng, pool, 4);
            var power = 0;
            foreach (var role in roles) power += MobPower(role, level);
            list.Add(new ArenaOpponent
            {
                Uid = $"npc-{i:D4}",
                Name = LadderNames[(i + rng.Next(LadderNames.Length)) % LadderNames.Length],
                Level = level,
                Power = power,
                Score = score,
                WinCnt = 0,
                Roles = roles,
            });
        }
        // Rank is the 0-based position in score order; uid breaks ties so the order is total.
        var ordered = list.OrderByDescending(entry => entry.Score).ThenBy(entry => entry.Uid).ToList();
        for (var rank = 0; rank < ordered.Count; rank++) ordered[rank].Rank = rank;
        return ordered;
    }

    /// <summary>The 0-based rank of <paramref name="score"/> when placed against the NPC ladder.</summary>
    public static int RankOf(int score, IReadOnlyList<ArenaOpponent> ladder)
    {
        // Ladder is sorted by score descending: the count of strictly higher scores is the rank.
        var rank = 0;
        while (rank < ladder.Count && ladder[rank].Score > score) rank++;
        return rank;
    }

    /// <summary>The visible field total the panel's rank-rate divides by (the player plus the ladder).</summary>
    public static int FieldTotal(int ladderSize) => ladderSize + 1;

    private static readonly int[] OpponentOffsets = [-9, -4, -1, 2, 8];

    /// <summary>
    /// The five opponents shown for a rank. Offsets straddle the player's own position so the list
    /// shows both names to chase and names slightly below; <paramref name="salt"/> (the refresh
    /// counter) nudges duplicates apart after a paid refresh.
    /// </summary>
    public static List<ArenaOpponent> PickOpponents(
        IReadOnlyList<ArenaOpponent> ladder, int myRank, int count, int salt)
    {
        var picked = new List<ArenaOpponent>(count);
        var used = new HashSet<int>();
        var nudge = salt % 3;
        for (var k = 0; k < count; k++)
        {
            var index = Math.Clamp(myRank + OpponentOffsets[k % OpponentOffsets.Length] + nudge, 0, ladder.Count - 1);
            while (used.Contains(index) && index > 0) index--;
            while (used.Contains(index) && index < ladder.Count - 1) index++;
            if (used.Contains(index)) continue;
            used.Add(index);
            picked.Add(Clone(ladder[index]));
        }
        return picked;
    }

    public static ArenaOpponent Clone(ArenaOpponent source) => new()
    {
        Uid = source.Uid,
        Name = source.Name,
        Level = source.Level,
        Power = source.Power,
        Rank = source.Rank,
        Score = source.Score,
        WinCnt = source.WinCnt,
        Roles = [.. source.Roles],
    };

    private static readonly object PoolGate = new();
    private static List<int>? _rosterPool;

    /// <summary>Playable-looking design roles the NPC teams draw from (rarity 3+, regular ids).</summary>
    private static List<int> RosterPool()
    {
        lock (PoolGate)
        {
            if (_rosterPool is { Count: > 0 }) return _rosterPool;
            _rosterPool = BattleTiming.RoleIds
                .Where(id => id is >= 200 and < 5000 &&
                             BattleTiming.RarityOf(id) >= 3 &&
                             !BattleTiming.NonRegular(id))
                .OrderBy(id => id)
                .ToList();
            if (_rosterPool.Count == 0) _rosterPool.Add(201);
            return _rosterPool;
        }
    }

    private static List<int> PickRoles(Lcg rng, IReadOnlyList<int> pool, int count)
    {
        var roles = new List<int>(count);
        var guard = 0;
        while (roles.Count < count && guard++ < 64)
        {
            var role = pool[rng.Next(pool.Count)];
            if (!roles.Contains(role)) roles.Add(role);
        }
        while (roles.Count < count) roles.Add(roles.Count % pool.Count);
        return roles;
    }

    /// <summary>
    /// The battle numbers a ladder NPC fields: the same BaseGrowth row <see cref="MobPower"/> scores,
    /// as the authored-stat map the arena board pins on each enemy. PvE enemies grow by monster growth
    /// (SetMobRole / SetMobGrow) whatever their template; the arena opponent is a mirror of a real
    /// player's team, so it grows by player growth (SetRoleGrow / BaseGrowth) like its owner. The
    /// client's native enemy path is SetMobGrow, which on playable character rows multiplies
    /// strr/defr/atsr by the mob coefficients (lv*9.15, lv^1.1+3.75lv+15, lv^1.1+10lv+30) and blows
    /// the same level-40 team listed at 40804 up to 346549 (8.49x; STR/ATS 8-16x, DEF 4.5-7x, HP
    /// 2-3x): on device that 40804 科洛丝 wiped a 147345 party while normal hits dealt 10
    /// (2026-12-21). Pinning these numbers keeps the opponent list's 战力 and the fight one story.
    /// </summary>
    public static IReadOnlyDictionary<string, int> NpcBattleStats(int roleId, int level)
    {
        if (!BattleTiming.HasRole(roleId)) return new Dictionary<string, int>();
        var g = BattleTiming.BaseGrowth(roleId, level);
        return new Dictionary<string, int>
        {
            ["MaxHp"] = g.MaxHp,
            ["MaxEp"] = g.MaxEp,
            ["Str"] = g.Str,
            ["Def"] = g.Def,
            ["Ats"] = g.Ats,
            ["Adf"] = g.Adf,
            ["Spd"] = g.Spd,
            ["Dex"] = g.Dex,
            ["Agl"] = g.Agl,
        };
    }

    /// <summary>RoleData.GetRoleScore's formula over the BaseGrowth row the arena board fields.</summary>
    public static int MobPower(int roleId, int level)
    {
        var stats = NpcBattleStats(roleId, level);
        if (stats.Count == 0) return 0;
        return RoleAttributes.Score(name => stats.TryGetValue(name, out var value) ? value : null);
    }
}