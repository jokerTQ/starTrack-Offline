using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 辅佐 (kizuna) tables exported by work/export_kizuna.py.
///
/// Two effects hang off one character's selected 辅佐官:
/// <list type="bullet">
/// <item>The base addition RoleData.CalculateKizunaAdditionPercent (:2046) replays: each member's
/// panel 战力 is looked up in kizuna_base_addition and that percentage is summed into STR, DEF, ATS
/// and ADF. The client applies it as a percent of the base role stats in SetRoleFormula (:1853), so
/// this class only hands RoleStats the summed percentages.</item>
/// <item>The combo rows from kizuna_group whose every role group is present among the character and
/// its selected members (PlayerRole.GetActiveKizuna, :1674). Each active row names a passive battle
/// skill; the client only colours its description green, while the original server applied the
/// skill's statuses to the supported character at battle start.</item>
/// </list>
/// </summary>
public static class KizunaTables
{
    public sealed class BaseAdditionRow
    {
        public int id { get; init; }
        public int score { get; init; }
        public float percent { get; init; }
    }

    public sealed class KizunaRow
    {
        public List<int> role_groups { get; init; } = [];
        public int skill { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, int> unlock { get; init; } = [];
        public List<BaseAdditionRow> base_addition { get; init; } = [];
        public Dictionary<int, KizunaRow> kizuna { get; init; } = [];
        public Dictionary<int, List<int>> groups { get; init; } = [];
    }

    private static readonly Document Table = Load();

    private static readonly Dictionary<int, float> PercentById =
        Table.base_addition.ToDictionary(row => row.id, row => row.percent);

    private static readonly int MaxScore =
        Table.base_addition.Count == 0 ? 0 : Table.base_addition.Max(row => row.score);

    private static readonly int MaxScoreId = Table.base_addition.Count == 0
        ? 0
        : Table.base_addition.OrderByDescending(row => row.score).First().id;

    /// <summary>RoleData.KizunUnlockCount: kizuna_unlock.RarityLookUp[rarity], 0 when absent.</summary>
    public static int UnlockCount(int rarity) =>
        Table.unlock.TryGetValue(rarity, out var count) ? count : 0;

    /// <summary>
    /// R_DesignKizunaBaseAdditionForm.GetAdditionPercent (:165). The table's rows ascend by score:
    /// a score at or past the highest threshold gets the top percentage, and otherwise the first row
    /// whose score is strictly above the character's score selects the previous row's value. A score
    /// below the first threshold has key 0, which the lookup does not contain and returns 0.
    /// </summary>
    public static float AdditionPercent(int roleScore)
    {
        if (Table.base_addition.Count == 0) return 0f;
        if (roleScore >= MaxScore) return PercentById.GetValueOrDefault(MaxScoreId);
        var key = 0;
        foreach (var row in Table.base_addition)
        {
            if (roleScore < row.score)
            {
                key = row.id - 1;
                break;
            }
        }
        return PercentById.GetValueOrDefault(key);
    }

    /// <summary>
    /// The summed kizuna percentage for each of STR/DEF/ATS/ADF, or an empty map when the role has no
    /// members or all members score below the first threshold. The four attributes receive the same
    /// number, matching RoleData.CalculateKizunaAdditionPercent.
    /// </summary>
    public static IReadOnlyDictionary<string, float> AdditionPercents(PlayerProgress progress, int pid)
    {
        var members = progress.RoleKizunaMembers(pid);
        if (members.Count == 0) return new Dictionary<string, float>();
        var sum = 0f;
        foreach (var member in members)
            sum += AdditionPercent(RoleStats.ScoreWithoutKizuna(progress, member));
        if (sum == 0f) return new Dictionary<string, float>();
        return new Dictionary<string, float>
        {
            ["Str"] = sum,
            ["Def"] = sum,
            ["Ats"] = sum,
            ["Adf"] = sum,
        };
    }

    /// <summary>
    /// The battle skills of every kizuna combo row the character currently completes. The client's
    /// GetActiveKizuna adds the character's own role group to its members' groups and activates a
    /// row when every group the row names is present.
    /// </summary>
    public static IReadOnlyList<int> ActiveSkills(PlayerProgress progress, int pid)
    {
        var roleGroup = AdvanceTables.RoleGroupOf(progress.DesignOf(pid));
        if (roleGroup == 0 || !Table.groups.TryGetValue(roleGroup, out var ids)) return [];
        var present = new HashSet<int> { roleGroup };
        foreach (var member in progress.RoleKizunaMembers(pid))
        {
            var group = AdvanceTables.RoleGroupOf(progress.DesignOf(member));
            if (group != 0) present.Add(group);
        }
        var skills = new List<int>();
        foreach (var id in ids)
        {
            if (!Table.kizuna.TryGetValue(id, out var row) || row.skill == 0 ||
                row.role_groups.Count == 0) continue;
            if (row.role_groups.All(present.Contains)) skills.Add(row.skill);
        }
        return skills.Distinct().ToArray();
    }

    /// <summary>The kizuna row ids a role group can activate, in table order.</summary>
    public static IReadOnlyList<int> ComboIds(int roleGroup) =>
        Table.groups.TryGetValue(roleGroup, out var ids) ? ids : [];

    private static Document Load()
    {
        using var stream = typeof(KizunaTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.kizuna.json")
            ?? throw new InvalidOperationException("kizuna.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("kizuna.json is empty");
    }
}
