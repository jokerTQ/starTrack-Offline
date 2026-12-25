using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 星石 design rows: which element a stone feeds, how much of it, and its level track.
///
/// A stone is an item of class 16 whose `param1` names one of these rows. The client only treats a
/// backpack entry as a stone when it carries `attr["star_stone"]` (PlayerBackpack.cs:1218-1230), so the
/// server has to keep each stone as its own instance rather than a stack -- which is why a grant becomes
/// a bag cell the way a quartz does, not a count.
///
/// The element contribution is the whole point: the plate's totals gate each LINE skill's level
/// (StarPlateData.GetSumElement -> GetRoleHasMaxLvLevelSkillDataList). `attr_list` -- the HP/STR the
/// stone also rolls -- is not in any table; see work/export_star_stone.py.
/// </summary>
public static class StarStoneTables
{
    /// <summary>ClientBackpackType.StarStone. The bag the client files stones under.</summary>
    public const int Bag = 16;

    public sealed class Stone
    {
        public int element_type { get; init; }
        /// <summary>Non-zero [element, amount] pairs, 1..7.</summary>
        public List<int[]> elements { get; init; } = [];
        public int insert_group { get; init; }
        public int level_group { get; init; }
        public int exp_group { get; init; }
        public int upgrade_cost { get; init; }
    }

    /// <summary>One item row that names a stone: the design it points at and the rank it rolls on.</summary>
    public sealed class Item
    {
        public int design { get; init; }
        public int rarity { get; init; }
    }

    public sealed class Track
    {
        public int lv_min { get; init; }
        public int lv_max { get; init; }
        public int ival_start { get; init; }
        public Dictionary<int, int> xp_caps { get; init; } = [];
    }

    public sealed class Cost
    {
        public List<int[]> currencies { get; init; } = [];
        public List<int[]> items { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<int, Stone> stones { get; init; } = [];
        public Dictionary<int, Track> levels { get; init; } = [];
        public Dictionary<int, Item> items { get; init; } = [];
        public Dictionary<int, Dictionary<int, int>> item_exp { get; init; } = [];
        public Dictionary<int, Cost> costs { get; init; } = [];
    }

    private static readonly Document Table = Load();

    /// <summary>The `star_stone` row an item names, or null when the item is not a stone at all.</summary>
    public static int? DesignOfItem(int itemId) =>
        Table.items.TryGetValue(itemId, out var item) ? item.design : null;

    public static Item? ItemOf(int itemId) => Table.items.GetValueOrDefault(itemId);

    public static Stone? StoneOf(int designId) => Table.stones.GetValueOrDefault(designId);

    public static Track? TrackOf(int levelGroup) => Table.levels.GetValueOrDefault(levelGroup);

    /// <summary>What one sacrifice of this exp group and level is worth (`item_exp`).</summary>
    public static int ExpOf(int expGroup, int level) =>
        Table.item_exp.TryGetValue(expGroup, out var byLevel) && byLevel.TryGetValue(level, out var exp)
            ? exp
            : 0;

    /// <summary>The per-level price of strengthening (`cost` row named by `upgradePrice`).</summary>
    public static Cost? CostOf(int costId) => Table.costs.GetValueOrDefault(costId);

    /// <summary>
    /// The fixed bundle a stone gains when it reaches +3 / +6 / +9. Both sources list the same numbers
    /// (日服 wiki「强化 +3/6/9 追加 DEF+15、ADF+15、HP+50、EP+5、STR+5、ATS+5、DEX+1、AGL+1」, 国服实测
    /// 的 +3/+6/+9 三档合计 HP150), and nothing in the design tables carries them, so they live here.
    /// </summary>
    public static IReadOnlyDictionary<int, int> MilestoneBonus { get; } = new Dictionary<int, int>
    {
        [2] = 50,   // MaxHp
        [4] = 5,    // MaxEp
        [6] = 5,    // Str
        [7] = 15,   // Def
        [8] = 5,    // Ats
        [9] = 15,   // Adf
        [12] = 1,   // Dex
        [13] = 1,   // Agl
    };

    /// <summary>Levels at which the milestone bundle is added.</summary>
    public static bool IsMilestone(int level) => level is 3 or 6 or 9;

    /// <summary>How much of one element this stone feeds.</summary>
    public static int ElementOf(Stone stone, int element)
    {
        foreach (var pair in stone.elements)
            if (pair.Length >= 2 && pair[0] == element) return pair[1];
        return 0;
    }

    /// <summary>
    /// The attribute a stone rolls, by item rank. Anchored where the sources agree -- rank 1 from the
    /// 贴吧 measurements (HP 50-100, STR/ATS 5-10, DEF/ADF 15-30, EP 5-10), rank 6 from the Japanese wiki
    /// (HP 300/350, 90/105, 30/35) -- and interpolated in between; see reports/AKATSUKI_OFFLINE_1.0_REVIEW.md §15.1.
    /// Each row is [HP base, HP plus, STR base, STR plus, DEF base, DEF plus, EP base, EP plus].
    /// </summary>
    private static readonly int[][] Ladder =
    [
        [50, 100, 5, 10, 15, 30, 5, 10],
        [100, 150, 10, 15, 30, 45, 10, 15],
        [150, 200, 15, 20, 45, 60, 15, 20],
        [200, 250, 20, 25, 60, 75, 20, 25],
        [250, 300, 25, 30, 75, 90, 25, 30],
        [300, 350, 30, 35, 90, 105, 30, 35],
    ];

    /// <summary>MaxHp / MaxEp / Str / Def / Ats / Adf -- the six the 台服 notice names.</summary>
    private static readonly int[] RollableStats = [2, 4, 6, 7, 8, 9];

    /// <summary>
    /// One stone's stat lines. Rank 1-5 roll one; rank 6 rolls two (「最初から追加ステータスが付与されて
    /// いる」). The roll is made once, at creation, and stored -- the client only ever reads it back.
    /// </summary>
    public static Dictionary<int, int> Roll(int rank, Random random)
    {
        var row = Ladder[Math.Clamp(rank, 1, Ladder.Length) - 1];
        var rolled = new Dictionary<int, int>();
        var primary = RollableStats[random.Next(RollableStats.Length)];
        rolled[primary] = ValueOf(row, primary, random);
        if (rank < 6) return rolled;

        var secondary = RollableStats[random.Next(RollableStats.Length)];
        while (secondary == primary) secondary = RollableStats[random.Next(RollableStats.Length)];
        rolled[secondary] = ValueOf(row, secondary, random);
        return rolled;
    }

    private static int ValueOf(int[] row, int attrId, Random random)
    {
        // HP occupies the first pair, EP the last, and STR/ATS and DEF/ADF share a pair each.
        var pair = attrId switch { 2 => 0, 6 or 8 => 1, 7 or 9 => 2, 4 => 3, _ => 0 };
        return row[pair * 2 + random.Next(2)];
    }

    private static Document Load()
    {
        using var stream = typeof(StarStoneTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.star-stone.json")
            ?? throw new InvalidOperationException("star-stone.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("star-stone.json is empty");
    }
}
