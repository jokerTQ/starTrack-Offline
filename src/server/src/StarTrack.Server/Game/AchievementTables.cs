using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The achievement rows this server can settle. Two kinds are exported: rows with a non-zero
/// `achv_trigger`, whose condition columns name quest/level/trigger state the server owns, and the
/// trigger-less ladder rows of 达到等级 / 成员数, whose threshold the export reads out of the row's
/// own description. Rows of neither kind stay locked instead of being granted on a guess.
/// </summary>
public static class AchievementTables
{
    public sealed class Row
    {
        public int id { get; init; }
        public int type { get; init; }
        public int parent { get; init; }
        public int Parent => parent;
        public int preceding { get; init; }
        public int expire { get; init; }
        public int notification { get; init; }
        public int trigger { get; init; }
        public int reward_point { get; init; }
        public int reward_type { get; init; }
        public int reward_id { get; init; }
        public int reward_amount { get; init; }
        public int check_count { get; init; }

        // The 成就手帐 ladders (达到等级 / 觉醒级别 / 成员数) carry no achv_trigger; their threshold
        // is written into the row's description and the export parses it out. "level" counts the
        // account level, "roles" the owned roster, "rarity" the owned characters at or above
        // ladder_rarity.
        public string ladder { get; init; } = "";
        public int ladder_value { get; init; }
        public int ladder_rarity { get; init; }

        // 新人训练 (type 5) rows have no trigger either. The export names the one server-visible
        // condition each row carries; see work/export_achievement.py's TUTORIALS map.
        public string tutorial { get; init; } = "";
        public int tutorial_value { get; init; }
        public int tutorial_arg { get; init; }

        // Story trophies (S1..) are trigger-less rows whose desc names the story beat. The export
        // pairs each with the quest its own text names (S1 = 105).
        public int story_quest { get; init; }

        // 世界探索 leaves (地下空间·A区域·普通 …, 东柏斯街道·普通的头目战 …) are settled by the
        // 3★ star row of the boss stage their own description names. The export resolves that id
        // from training_event.stage_achv, so the server never parses the text.
        public int explore_star { get; init; }

        public int Id => id;
        public int Type => type;
        /// <summary>The client's countdown slot; 1 is also shared by the 活动 tab.</summary>
        public int Expire => expire;
        /// <summary>Top-level 限时成就 tab: 1 daily, 2 weekly, 3 monthly, 4 activity, 0 permanent.</summary>
        public int period { get; init; }
        public int Period => period;
        public int Trigger => trigger;
        /// <summary>The notification row the client flashes as 「获得奖杯！」 when this row unlocks.</summary>
        public int Notification => notification;
        public int Point => reward_point;
        public int RewardType => reward_type;
        public int RewardId => reward_id;
        public int RewardAmount => reward_amount;
        public string Ladder => ladder;
        public int LadderValue => ladder_value;
        public int LadderRarity => ladder_rarity;
        public string Tutorial => tutorial;
        public int TutorialValue => tutorial_value;
        public int TutorialArg => tutorial_arg;
        public int StoryQuest => story_quest;
        public int ExploreStar => explore_star;

        /// <summary>The row's own counter target; how it is measured depends on the parent group.</summary>
        public int CheckCount => check_count;
    }

    private sealed class Document
    {
        public List<Row> rows { get; init; } = [];
        public List<JsonElement> triggers { get; init; } = [];
        public List<int> materials { get; init; } = [];
    }

    private static readonly Document Files = Load();

    public static IReadOnlyList<Row> Rows { get; } = Files.rows;

    /// <summary>ItemType.Matreials rows, the 素材猎人 counter's item set.</summary>
    public static IReadOnlySet<int> MaterialItems { get; } = Files.materials.ToHashSet();

    /// <summary>
    /// The `trigger` rows the unlock triggers recurse into, closure included. Achievement triggers
    /// are not part of the story export, so they travel with this file.
    /// </summary>
    public static IReadOnlyDictionary<int, JsonElement> Triggers { get; } = Files.triggers
        .ToDictionary(row => row.GetProperty("id").GetInt32());

    private static readonly Dictionary<int, Row> ById = Rows.ToDictionary(row => row.Id);

    public static Row? RowFor(int id) => ById.GetValueOrDefault(id);

    private static Document Load()
    {
        using var stream = typeof(AchievementTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.achievement.json")
            ?? throw new InvalidOperationException("achievement.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("achievement.json is empty");
    }
}
