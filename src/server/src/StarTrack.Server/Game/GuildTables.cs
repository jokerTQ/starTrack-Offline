using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 公会 build tables. The client ships its own copy of both forms and renders every number off
/// it, but the guild's levels, xp and unlocked techs are server state it only ever reads from the
/// sync frame -- so the server has to know the same ladder to seed a new guild, to price a donation
/// and to decide which tech a given guild level lets the player raise.
///
/// Two shapes, one class: <c>guild_level</c> rows are the guild itself (group 1) plus the 13 车间
/// techs, and <c>guild_build_equip</c> rows are the 武器/防具/回路 factory tabs. A skill row prices
/// itself in currencies and an equip row in bag items, which is why both dictionaries are carried
/// even though a row only ever fills one of them.
/// </summary>
public static class GuildTables
{
    public sealed class Row
    {
        public int id { get; init; }
        public int group { get; init; }
        public int level { get; init; }
        public int sort { get; init; }

        /// <summary>Guild level a tech opens at; the guild's own rows use 0 and the equip rows 99.</summary>
        public int lockLv { get; init; }

        /// <summary>Xp that ends this rung. 0 on a group's top level, which is what hides 升级.</summary>
        public int needXp { get; init; }

        public int nameId { get; init; }

        /// <summary>On group 1 the 队员数 cap; on a tech row the skill whose note the card prints.</summary>
        public int skillId { get; init; }

        public int memberCap { get; init; }
        public int activeCap { get; init; }
        public Dictionary<int, int[]> currencyToXp { get; init; } = [];
        public Dictionary<int, int[]> itemToXp { get; init; } = [];

        /// <summary>One donation batch: what it consumes and what it pays, straight from the row.</summary>
        public int[]? Material(int id) =>
            currencyToXp.GetValueOrDefault(id) ?? itemToXp.GetValueOrDefault(id);
    }

    private sealed class Document
    {
        public int maxGuildLevel { get; init; }
        public List<string> rankLabels { get; init; } = [];
        public List<int> skillKeys { get; init; } = [];
        public Dictionary<string, List<int>> equipKeys { get; init; } = [];
        public List<Row> skills { get; init; } = [];
        public List<Row> equip { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<int, Dictionary<int, Row>> SkillMap = Map(Files.skills);
    private static readonly Dictionary<int, Dictionary<int, Row>> EquipMap = Map(Files.equip);

    /// <summary>Which of GuildInfo's three equipment dictionaries a group is written into.</summary>
    private static readonly Dictionary<int, string> EquipFields = Files.equipKeys
        .SelectMany(pair => pair.Value.Select(group => (group, pair.Key)))
        .ToDictionary(entry => entry.group, entry => entry.Item2);

    /// <summary>The cap the 队员数 line prints, and the number of techs that may run at once.</summary>
    public static int MaxGuildLevel => Files.maxGuildLevel;

    /// <summary>rank_label 1..6 as the client's own default titles, in rank order.</summary>
    public static IReadOnlyList<string> RankLabels => Files.rankLabels;

    /// <summary>Every 车间 tech group except the guild itself, in the order the tech list pages them.</summary>
    public static IReadOnlyList<int> SkillKeys => Files.skillKeys;

    /// <summary>The guild itself plus every tech, which is the whole of GuildInfo's build dictionary.</summary>
    public static IReadOnlyList<int> BuildGroups => SkillKeys.Prepend(1).ToList();

    /// <summary>Every 装备 factory group, which GuildInfo holds in three separate dictionaries.</summary>
    public static IReadOnlyList<int> EquipGroups => EquipFields.Keys.ToList();

    /// <summary>
    /// The GuildInfo dictionary one equipment group is synced into -- and the field name the client
    /// reads back for its tab, because <c>equipKeys</c> is exported under those names.
    /// </summary>
    public static string EquipField(int group) => EquipFields[group];

    public static Row GuildLevel(int level) => SkillMap[1][level];

    /// <summary>
    /// The xp a build group has received over its lifetime: every rung below the current level
    /// ended by paying its own needXp, and <paramref name="xp"/> is what sits in the current rung.
    /// 活动成就 463 公会开发贡献 reads this instead of a separate counter because in this
    /// single-member guild every point of guild xp came from the account's own donations.
    /// </summary>
    public static long LifetimeXp(int group, int level, int xp)
    {
        long total = Math.Max(0, xp);
        for (var rung = 1; rung < level; rung++)
            total += Skill(group, rung)?.needXp ?? 0;
        return total;
    }

    public static Row? Skill(int group, int level) =>
        SkillMap.GetValueOrDefault(group)?.GetValueOrDefault(level);

    public static Row? Equip(int group, int level) =>
        EquipMap.GetValueOrDefault(group)?.GetValueOrDefault(level);

    /// <summary>
    /// Whether one group's first rung is reachable at a given guild level. The guild's own group is
    /// always open; an equip group never is, because its lockLv sits past the guild's ceiling -- which
    /// is why the server can refuse an equip donation instead of levelling a tech no UI can open.
    /// </summary>
    public static bool IsOpenAt(int group, int guildLevel) =>
        SkillMap.GetValueOrDefault(group)?[1].lockLv <= guildLevel;

    private static Dictionary<int, Dictionary<int, Row>> Map(List<Row> rows) =>
        rows.GroupBy(row => row.group)
            .ToDictionary(group => group.Key, group => group.ToDictionary(row => row.level));

    private static Document Load()
    {
        using var stream = typeof(GuildTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.guild.json")
            ?? throw new InvalidOperationException("guild.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("guild.json is empty");
    }
}
