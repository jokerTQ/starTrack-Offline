using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 新人嘉年华: the seven-day board, the 84 requests it lists and the seven day-clear gift boxes.
///
/// The client owns none of the completion state. <c>BeginnerCarnivalUtil.IsRequestCompleted</c> reads
/// <c>PlayerAchievement.GetAchievement(id).IsAchieved</c>, and a carnival achievement is an
/// <c>AchievementType.Carnival</c> row (type 8) with <c>achv_trigger = 0</c> -- there is no trigger
/// row for the usual achievement gate to evaluate. The condition therefore has to be named once, in
/// the export, where its display text can be checked against the shipped tables; this class only
/// evaluates the vocabulary that export emits.
///
/// Four kinds are settled from state the server already owns: the account level, the ship rank, a
/// quest's status, and a training stage's first clear. A fifth reads a counter this server increments
/// at the action site (role level-up, 熟练度 training, quartz promotion, orbment unlock, cabin
/// refit, enemies defeated). Everything else -- production, the martial tournament, team power, world
/// raid, awakening, guild contribution, the two recruitment splits, expeditions, the special shop --
/// is exported as <c>unsupported</c> with the reason, and stays unachieved instead of being guessed.
/// The export applies the same rule to a quest or training stage the current story slice does not
/// carry: the condition would be readable but can never become true, so it is unsupported too.
/// </summary>
public static class CarnivalTables
{
    /// <summary>The counters the server increments, keyed exactly as the export writes them.</summary>
    public enum Counter
    {
        RoleLevelUp = 1,
        EquipmentTraining = 2,
        QuartzPromotion = 3,
        MasterQuartzPromotion = 4,
        OrbmentUnlock = 5,
        CabinUpgrade = 6,
        EnemiesDefeated = 7,
        /// <summary>武斗大会: settled battles (win, loss or retreat), lifetime.</summary>
        ArenaBattles = 8,
    }

    public sealed class Row
    {
        public int id { get; init; }
        public int day { get; init; }

        /// <summary>1 is a request, 2 is that day's clear reward.</summary>
        public int type { get; init; }

        /// <summary>The type-8 achievement a request points at; 0 on a day-clear row.</summary>
        public int achievement { get; init; }

        /// <summary>A gift box id on a day-clear row; 0 on a request.</summary>
        public int reward { get; init; }
        public int category { get; init; }
        public int order { get; init; }
        public int shortcut { get; init; }
        public int main_title { get; init; }
        public int sub_title { get; init; }

        public bool IsRequest => type == 1;
        public bool IsDayClear => type == 2;
    }

    /// <summary>
    /// The one condition the export named for a request. <see cref="kind"/> is the discriminator;
    /// the other fields only mean something for the kind that names them.
    /// </summary>
    public sealed class Condition
    {
        public string kind { get; init; } = "";
        public int threshold { get; init; }
        public int quest { get; init; }
        public int stage { get; init; }
        public int counter { get; init; }
        public string reason { get; init; } = "";
    }

    public sealed class Achievement
    {
        public int id { get; init; }
        public string name { get; init; } = "";
        public int reward_type { get; init; }
        public int reward_id { get; init; }
        public int reward_amount { get; init; }
        public Condition condition { get; init; } = new();

        public int RewardType => reward_type;
        public int RewardId => reward_id;
        public int RewardAmount => reward_amount;
        public bool IsSettled => condition.kind != "unsupported";
    }

    /// <summary>One entry of a day-clear gift box; the same 1/2/3 vocabulary a trigger box uses.</summary>
    public sealed class GiftEntry
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    private sealed class Document
    {
        public List<Row> rows { get; init; } = [];
        public List<Achievement> achievements { get; init; } = [];
        public Dictionary<int, List<GiftEntry>> gift_boxes { get; init; } = [];
    }

    private const int QuestCompleted = 4;

    private static readonly Document Files = Load();

    public static IReadOnlyList<Row> Rows { get; } = Files.rows;

    public static IReadOnlyDictionary<int, Row> RowById { get; } =
        Rows.ToDictionary(row => row.id);

    public static IReadOnlyList<Achievement> Achievements { get; } = Files.achievements;

    public static IReadOnlyDictionary<int, Achievement> AchievementById { get; } =
        Achievements.ToDictionary(row => row.id);

    public static IReadOnlyDictionary<int, IReadOnlyList<GiftEntry>> GiftBoxes { get; } =
        Files.gift_boxes.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<GiftEntry>)pair.Value);

    /// <summary>The fifteen type-1 rows of one day, in display order.</summary>
    public static IEnumerable<Row> RequestsOfDay(int day) =>
        Rows.Where(row => row.IsRequest && row.day == day).OrderBy(row => row.category).ThenBy(row => row.order);

    /// <summary>The type-2 row a day's clear reward is claimed through, or null when the table has none.</summary>
    public static Row? DayClearOf(int day) => Rows.FirstOrDefault(row => row.IsDayClear && row.day == day);

    /// <summary>
    /// Whether the account has earned a request. State predicates read the same fields the rest of
    /// the server writes; a counter predicate reads the cumulative map the action sites fill.
    /// </summary>
    public static bool Achieved(Achievement achievement, PlayerProgress progress) =>
        achievement.condition.kind switch
        {
            "player_level" => progress.PlayerLevel >= achievement.condition.threshold,
            "ship_rank" => progress.Airship.ShipRank >= achievement.condition.threshold,
            "quest_cleared" => progress.Quests.TryGetValue(achievement.condition.quest, out var quest) &&
                               quest.Status == QuestCompleted,
            "training_cleared" => progress.TrainingReward.ContainsKey(achievement.condition.stage),
            "counter" => progress.CarnivalCounters.GetValueOrDefault(achievement.condition.counter) >=
                         achievement.condition.threshold,
            // An unsupported row has no server-side state to hold it true, and a row that passes a
            // condition this class does not know would be a newer export read by an older server.
            _ => false,
        };

    public static void Credit(PlayerProgress progress, Counter counter, int amount = 1)
    {
        if (amount <= 0) return;
        var key = (int)counter;
        progress.CarnivalCounters[key] = progress.CarnivalCounters.GetValueOrDefault(key) + amount;
    }

    private static Document Load()
    {
        using var stream = typeof(CarnivalTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.beginner-carnival.json")
            ?? throw new InvalidOperationException("beginner-carnival.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("beginner-carnival.json is empty");
    }
}
