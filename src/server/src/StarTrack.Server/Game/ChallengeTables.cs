using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 世界讨伐: the 2019-11 CN reward ladder plus the seven-day boss schedule.
///
/// The client's 挑战 panel owns the reward preview: R_DesignChallengeForm.OnParsed splits
/// challenge_reward_CNAN into reward_type 3 (世界目标), 5 (公会目标) and 4 (每战奖励), so the
/// server has to compare the same raw damage numbers against the same lower bounds. The schedule
/// is server-only -- the client never ships a boss table -- and carries the actual role/kit data
/// from battle-timing.json plus the 2019 battle dialogue ids. The 2021 three-phase fight and the
/// 2.5亿/5.5亿 ladder are deliberately not represented here; this is the 1.2.8 client (APK
/// 2020-04-23) and the 2019 operation.
/// </summary>
public static class ChallengeTables
{
    public sealed class RewardItem
    {
        public int id { get; init; }
        public int count { get; init; }
    }

    public sealed class RewardRow
    {
        public int id { get; init; }
        public int rewardType { get; init; }
        public int lower { get; init; }
        public int upper { get; init; }
        public List<RewardItem> items { get; init; } = [];
    }

    public sealed class BossRow
    {
        public int weekday { get; init; }
        public string attribute { get; init; } = "";
        public string attributeName { get; init; } = "";
        public string bossName { get; init; } = "";
        public int nameTextId { get; init; }
        public int roleId { get; init; }
        public string roleNote { get; init; } = "";
        public int ultimateSkillId { get; init; }
        public List<int> kit { get; init; } = [];
        public List<int> dialogueTextIds { get; init; } = [];
        public int enrageTextId { get; init; }
        public List<int> thresholds { get; init; } = [];
        public int enrageEveryTurns { get; init; }
        public long hp { get; init; }
    }

    private sealed class RewardDocument
    {
        public List<string> sources { get; init; } = [];
        public int timestamp { get; init; }
        public List<RewardRow> rows { get; init; } = [];
    }

    private sealed class ScheduleDocument
    {
        public List<string> sources { get; init; } = [];
        public int resetHour { get; init; }
        public int freeAttempts { get; init; }
        public List<int> paidCosts { get; init; } = [];
        public string paidCostsSource { get; init; } = "";
        public int guildCoinPer10k { get; init; }
        public int guildCoinCap { get; init; }
        public string guildCoinSource { get; init; } = "";
        public List<BossRow> bosses { get; init; } = [];
    }

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private static readonly RewardDocument Rewards = Load<RewardDocument>("challenge.json");
    private static readonly ScheduleDocument Schedule = Load<ScheduleDocument>("challenge-schedule.json");

    public const int WorldTargetType = 3;
    public const int PerFightType = 4;
    public const int GuildTargetType = 5;

    public static IReadOnlyList<RewardRow> Rows => Rewards.rows;

    public static IReadOnlyList<RewardRow> WorldTiers => Band(WorldTargetType);

    public static IReadOnlyList<RewardRow> GuildTiers => Band(GuildTargetType);

    public static RewardRow? PerFight =>
        Rewards.rows.FirstOrDefault(row => row.rewardType == PerFightType);

    public static IReadOnlyList<BossRow> Bosses => Schedule.bosses;

    public static int ResetHour => Schedule.resetHour;

    public static int FreeAttempts => Schedule.freeAttempts;

    public static IReadOnlyList<int> PaidCosts => Schedule.paidCosts;

    public static int GuildCoinPer10k => Schedule.guildCoinPer10k;

    public static int GuildCoinCap => Schedule.guildCoinCap;

    public static BossRow? BossFor(int isoWeekday) =>
        Schedule.bosses.FirstOrDefault(boss => boss.weekday == isoWeekday);

    /// <summary>The rung a cumulative damage figure lands on, or null below the first rung.</summary>
    public static RewardRow? TierFor(IReadOnlyList<RewardRow> tiers, long damage) =>
        tiers.FirstOrDefault(row => damage >= row.lower && damage <= row.upper);

    private static IReadOnlyList<RewardRow> Band(int rewardType) =>
        Rewards.rows.Where(row => row.rewardType == rewardType).OrderBy(row => row.lower).ToList();

    private static T Load<T>(string file)
    {
        using var stream = typeof(ChallengeTables).Assembly.GetManifestResourceStream(
            $"StarTrack.Server.Game.Data.{file}")
            ?? throw new InvalidOperationException($"{file} is not embedded");
        return JsonSerializer.Deserialize<T>(stream, Json)
            ?? throw new InvalidOperationException($"{file} is empty");
    }
}
