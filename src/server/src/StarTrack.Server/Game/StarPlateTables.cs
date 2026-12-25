using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 星盘's socket groups (LINE) and what opening one costs.
///
/// The client draws the whole plate from its own `star_plate` rows -- sockets, the lines between them,
/// the element each socket wants -- so the server owns only two facts: which lines this role group has,
/// and which of them the account has paid to open. `PlayerStarPlate` keeps the rest per uid and never
/// asks for it (there is no request command), which is why the plate is pushed rather than fetched.
///
/// A line that is not in `star_plate` for the role group cannot be opened: the panel lists only what
/// `RoleGroupStarPlateData` built, and storing an id it never drew would be a line the player cannot see.
/// </summary>
public static class StarPlateTables
{
    /// <summary>
    /// One LINE: what opening it costs, which sockets it sums its elements over, which element each
    /// socket of the plate wants (0 = any), and the stat skills its levels unlock.
    /// `activeSlot` is the whole reason a plate has four LINEs -- the seven-element total only counts
    /// the selected one (see the review report §15.2).
    /// </summary>
    public sealed class Line
    {
        public int cost { get; init; }
        /// <summary>13 entries, socket 1 first; 0 means the socket takes any element.</summary>
        public List<int> elements { get; init; } = [];
        public List<int> active { get; init; } = [];

        /// <summary>
        /// skillGroup -> the star-plate skill and its level ladder. The skill row id is the key
        /// (200001 HP强化, 200021 DEF强化, 200031 ADF强化, ...); the row's add status is the stat
        /// effect and `element_need` says which element sum unlocks each level.
        /// </summary>
        public Dictionary<int, SkillGroup> skills { get; init; } = [];
    }

    public sealed class Effect
    {
        public string attribute { get; init; } = "";
        public float value { get; init; }
        public bool percent { get; init; }
    }

    public sealed class SkillLevel
    {
        public int level { get; init; }
        public int[] element_need { get; init; } = [];
    }

    public sealed class SkillGroup
    {
        public List<Effect> effects { get; init; } = [];
        public List<SkillLevel> levels { get; init; } = [];
    }

    public sealed class Cost
    {
        public List<int[]> currencies { get; init; } = [];
        public List<int[]> items { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<int, Dictionary<int, Line>> groups { get; init; } = [];
        public Dictionary<int, Cost> costs { get; init; } = [];
    }

    private static readonly Document Table = Load();

    /// <summary>The line id -> layout for one role group; empty when the group has no plate.</summary>
    public static IReadOnlyDictionary<int, Line> LinesOf(int roleGroup) =>
        Table.groups.GetValueOrDefault(roleGroup) ?? new Dictionary<int, Line>();

    /// <summary>One LINE of one role group, or null when the design has no such line.</summary>
    public static Line? LineOf(int roleGroup, int line) =>
        LinesOf(roleGroup).GetValueOrDefault(line);

    /// <summary>Which element socket <paramref name="socket"/> wants, 0 when it takes any.</summary>
    public static int SocketElement(Line line, int socket) =>
        socket >= 1 && socket <= line.elements.Count ? line.elements[socket - 1] : 0;

    public static Cost? CostOf(int costId) => Table.costs.GetValueOrDefault(costId);

    /// <summary>
    /// The stat effects the character's plate grants in battle.
    ///
    /// A selected, opened LINE is authoritative: its element sum over `active` sockets selects the
    /// highest `element_need`-satisfied level of each skill. An account whose plate is still untouched
    /// (choose=0) falls back to LINE 1 level 1 -- the same baseline the retired M table applied, and
    /// the reason the old 652/328 HUD calibration survives the migration. A plate with a selected line
    /// but no stones is deliberately not boosted.
    /// </summary>
    public static IReadOnlyList<Effect> EffectsFor(PlayerProgress progress, int pid, int roleGroup)
    {
        var plate = progress.StarPlates.GetValueOrDefault(pid);
        var selected = plate is { ChooseSlot: > 0 } && plate.OpenSlots.Contains(plate.ChooseSlot);
        var line = LineOf(roleGroup, selected ? plate!.ChooseSlot : 1);
        if (line is null) return [];
        int[]? sums = selected ? ElementSums(progress, plate!, line) : null;

        var effects = new List<Effect>();
        foreach (var skill in line.skills.Values)
        {
            var level = sums is null
                ? skill.levels.OrderBy(entry => entry.level).FirstOrDefault()
                : skill.levels
                    .Where(entry => entry.element_need.Length <= 7 &&
                                    entry.element_need.Select((need, index) => need <= sums[index + 1]).All(ok => ok))
                    .OrderByDescending(entry => entry.level)
                    .FirstOrDefault();
            if (level is not null) effects.AddRange(skill.effects);
        }
        return effects;
    }

    /// <summary>The seven-element sum of the selected LINE's active sockets, index 1..7.</summary>
    private static int[] ElementSums(PlayerProgress progress,
        PlayerProgress.StarPlateProgress plate, Line line)
    {
        var sums = new int[8];
        foreach (var socket in line.active)
        {
            if (!plate.Sockets.TryGetValue(socket, out var sid) ||
                !progress.StarStones.TryGetValue(sid, out var stone))
                continue;
            foreach (var pair in StarStoneTables.StoneOf(stone.DesignId)?.elements ?? [])
                if (pair.Length >= 2 && pair[0] is >= 1 and <= 7)
                    sums[pair[0]] += pair[1];
        }
        return sums;
    }

    /// <summary>Apply the plate's effects to a composed battle growth, percent against base growth.</summary>
    public static BattleTiming.Growth Apply(BattleTiming.Growth composed, BattleTiming.Growth baseStats,
        IReadOnlyList<Effect> effects)
    {
        var result = composed;
        foreach (var effect in effects)
        {
            var current = ValueOf(result, effect.attribute);
            var basis = ValueOf(baseStats, effect.attribute);
            var step = effect.percent ? basis * effect.value / 100f : effect.value;
            var next = step >= 0f
                ? (int)MathF.Ceiling(current + step)
                : (int)MathF.Floor(current + step);
            result = WithValue(result, effect.attribute, next);
        }
        return result;
    }

    /// <summary>
    /// The RoleAttribute ids the battle RoleData payload has to carry for this character, so the
    /// client's OnDeserialized resume branch restores the plate-boosted numbers after it rebuilds the
    /// role from its orbment/quartz/equipment arrays.
    /// </summary>
    public static Dictionary<int, float> BattleAttributes(BattleTiming.Growth stats,
        IReadOnlyList<Effect> effects)
    {
        var attributes = new Dictionary<int, float>();
        foreach (var effect in effects)
        {
            switch (effect.attribute)
            {
                case "MaxHp":
                    attributes[2] = stats.MaxHp;
                    attributes[1] = stats.MaxHp;
                    break;
                case "MaxEp":
                    attributes[4] = stats.MaxEp;
                    attributes[3] = stats.MaxEp;
                    break;
                case "Str": attributes[6] = stats.Str; break;
                case "Def": attributes[7] = stats.Def; break;
                case "Ats": attributes[8] = stats.Ats; break;
                case "Adf": attributes[9] = stats.Adf; break;
                case "Spd": attributes[10] = stats.Spd; break;
                case "Mov": attributes[11] = stats.Mov; break;
                case "Dex": attributes[12] = stats.Dex; break;
                case "Agl": attributes[13] = stats.Agl; break;
                case "Rng": attributes[14] = stats.Rng; break;
                case "Hit": attributes[15] = stats.Hit; break;
                case "HitExtraRate": attributes[16] = stats.HitExtraRate; break;
                case "Miss": attributes[17] = stats.Miss; break;
                case "MissExtraRate": attributes[18] = stats.MissExtraRate; break;
            }
        }
        return attributes;
    }

    private static int ValueOf(BattleTiming.Growth growth, string attribute) => attribute switch
    {
        "MaxHp" => growth.MaxHp,
        "MaxEp" => growth.MaxEp,
        "Str" => growth.Str,
        "Def" => growth.Def,
        "Ats" => growth.Ats,
        "Adf" => growth.Adf,
        "Spd" => growth.Spd,
        "Dex" => growth.Dex,
        "Agl" => growth.Agl,
        "Mov" => growth.Mov,
        "Rng" => growth.Rng,
        "Hit" => growth.Hit,
        "Miss" => growth.Miss,
        "HitExtraRate" => growth.HitExtraRate,
        "MissExtraRate" => growth.MissExtraRate,
        _ => 0,
    };

    private static BattleTiming.Growth WithValue(BattleTiming.Growth growth, string attribute, int value) =>
        attribute switch
        {
            "MaxHp" => growth with { MaxHp = value },
            "MaxEp" => growth with { MaxEp = value },
            "Str" => growth with { Str = value },
            "Def" => growth with { Def = value },
            "Ats" => growth with { Ats = value },
            "Adf" => growth with { Adf = value },
            "Spd" => growth with { Spd = value },
            "Dex" => growth with { Dex = value },
            "Agl" => growth with { Agl = value },
            "Mov" => growth with { Mov = value },
            "Rng" => growth with { Rng = value },
            "Hit" => growth with { Hit = value },
            "Miss" => growth with { Miss = value },
            "HitExtraRate" => growth with { HitExtraRate = value },
            "MissExtraRate" => growth with { MissExtraRate = value },
            _ => growth,
        };

    private static Document Load()
    {
        using var stream = typeof(StarPlateTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.star-plate.json")
            ?? throw new InvalidOperationException("star-plate.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("star-plate.json is empty");
    }
}
