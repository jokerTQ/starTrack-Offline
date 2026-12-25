using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 活动 tab's battle stages: 大乱斗 (training_event book 19003) and 连续接战 (book 19004).
/// The client panel prints the names/dates itself; the server owns who stands on the board and
/// what a clear pays. Both exports resolve the detail line's boss/partners to role ids and expand
/// the stage's clear/rush gifts. 连续接战 chapter 0 has three section ladders (赤色星座猎兵团,
/// 克洛斯贝尔的正义, 利贝尔王室); of the three, only the first shipped in the CN APK, the other
/// two were restored from the TW table by the 2026-12-15 design hot-update.
/// </summary>
public static class ActivityTables
{
    public sealed class GiftEntry
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    public sealed class WaveEnemy
    {
        public int role { get; init; }
        public int level { get; init; }
        public Dictionary<string, int> stats { get; init; } = [];
    }

    public sealed class Wave
    {
        public int mob_group { get; init; }
        public int combat_state { get; init; }
        public int mob_class { get; init; }
        public int plus_cp_player { get; init; }
        public int plus_cp_enemy { get; init; }
        public bool show_remained_battle { get; init; }
        public List<WaveEnemy> enemies { get; init; } = [];
    }

    public sealed class Stage
    {
        public int id { get; init; }
        public int book { get; init; }
        public int chapter { get; init; }
        /// <summary>
        /// The chapter's section tab (连续接战 chapter 0 ships three ladders of 50/50/30 fights);
        /// 大乱斗 rows are single-section. `order` restarts at 1 in every section.
        /// </summary>
        public int section { get; init; }
        public int section_str { get; init; }
        public string section_name { get; init; } = "";
        public int order { get; init; }
        public string name { get; init; } = "";
        public string detail { get; init; } = "";
        public int attribute { get; init; }
        public int battle_score { get; init; }
        public int ap { get; init; }
        public int grade { get; init; }
        public int reward_exp { get; init; }
        public List<int> enemies { get; init; } = [];
        public List<string> enemy_names { get; init; } = [];
        /// <summary>The stage's own mob_group row (CP, combat banner, wave chain); 0 for 大乱斗.</summary>
        public int mob_group { get; init; }
        /// <summary>Fixed enemy build per wave. Empty for 大乱斗 and for old exports without one.</summary>
        public List<Wave> waves { get; init; } = [];
        /// <summary>The three rating achievement rows (1★/2★/3★) the stage panel lights.</summary>
        public List<int> stage_achv { get; init; } = [];
        public List<GiftEntry> clear_gift { get; init; } = [];
        public List<GiftEntry> rush_gift { get; init; } = [];
    }

    /// <summary>
    /// A chapter's 全部挑战的通关报酬 chest: the type-2 row that has no battle. The client presses it
    /// once the chapter's last stage is cleared and renders the contents from the design table's own
    /// clear_gift, so the server only has to pay the same list once and remember the clear.
    /// </summary>
    public sealed class Chest
    {
        public int id { get; init; }
        public int book { get; init; }
        public int chapter { get; init; }
        public int chapter_text { get; init; }
        public string chapter_name { get; init; } = "";
        public int section { get; init; }
        public int section_str { get; init; }
        public string section_name { get; init; } = "";
        public int sort { get; init; }
        public string name { get; init; } = "";
        /// <summary>The chapter's last battle stage; the client prints it as 依赖条件.</summary>
        public int gate_stage { get; init; }
        public int ap { get; init; }
        public List<GiftEntry> clear_gift { get; init; } = [];
    }

    private sealed class Document
    {
        public List<Stage> stages { get; init; } = [];
        public List<Chest> chests { get; init; } = [];
    }

    private static readonly Document Files = Load();

    public static IReadOnlyDictionary<int, Stage> ById { get; } =
        Files.stages.GroupBy(stage => stage.id).ToDictionary(group => group.Key, group => group.First());

    public static IReadOnlyDictionary<int, Chest> ChestById { get; } =
        Files.chests.GroupBy(chest => chest.id).ToDictionary(group => group.Key, group => group.First());

    public static bool Has(int id) => ById.ContainsKey(id);

    /// <summary>
    /// The overlay key prefix for a stage's book: 大乱斗 (19003) is <c>melee</c>, 连续接战 (19004) is
    /// <c>continuous</c>. Production and the operator page share this so a board saved under one key
    /// is the board the fight reads.
    /// </summary>
    public static string KeyPrefix(int book) => book == 19004 ? "continuous" : "melee";

    private static Document Load()
    {
        var stages = new List<Stage>();
        var chests = new List<Chest>();
        foreach (var resource in new[]
                 {
                     "StarTrack.Server.Game.Data.melee-stages.json",
                     "StarTrack.Server.Game.Data.continuous-stages.json",
                 })
        {
            using var stream = typeof(ActivityTables).Assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"{resource} is not embedded");
            var document = JsonSerializer.Deserialize<Document>(stream)
                ?? throw new InvalidOperationException($"{resource} is empty");
            stages.AddRange(document.stages);
            // Both books ship chests: 大乱斗 one per chapter (30), 连续接战 one per ten stages of
            // each section (5+5+3 = 13) whose gate is the stage right above its own sort, not the
            // chapter's last row.
            chests.AddRange(document.chests);
        }
        return new Document { stages = stages, chests = chests };
    }
}
