using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The regular quartz (普通回路) battle effects. The quartz row carries only the attribute slots;
/// the effect is printed on the item row's note1, so work/export_regular_quartz.py parses the 28
/// special families into this file. Attribute-only quartz have no entry: RoleStats already applies
/// the quartz row's attrs.
///
/// Effects are keyed by item id, which is what the account's orbment cell holds.
/// </summary>
public static class RegularQuartzTables
{
    public enum EffectKind
    {
        /// <summary>A status lands on the victim (之刃, 之牙, 缚魔's two stat-downs).</summary>
        Status,
        /// <summary>A chance to clear the victim's chant (妨害).</summary>
        Interrupt,
        /// <summary>A chance a kill adds sepith to every element (耀脉).</summary>
        KillSepith,
        /// <summary>Spell/chant time reduction (驱动).</summary>
        SpellDelay,
        /// <summary>EP cost reduction (省EP).</summary>
        EpCost,
        /// <summary>Action delay after an element art (铃).</summary>
        ElementDelay,
        /// <summary>Battle-start chance to debuff every enemy (缚魔).</summary>
        StartDebuff,
        /// <summary>Retreat success percentage (脱兔).</summary>
        Retreat,
    }

    /// <summary>
    /// One parsed effect. <see cref="StatusId"/> is the canonical battle status row;
    /// <see cref="Params"/> overrides its case params when the quartz prints a value the row's
    /// default does not carry (the 之牙 percent). <see cref="Percent"/> is the spell/EP/delay/
    /// retreat percentage, <see cref="Element"/> the 1..7 ElementType of a 铃, and
    /// <see cref="Spd"/>/<see cref="Mov"/> the 缚魔 stat-downs.
    /// </summary>
    public sealed record Effect(
        EffectKind Kind, int StatusId = 0, int Chance = 0, IReadOnlyList<int>? Params = null,
        int Amount = 0, int Percent = 0, int Element = 0, int Spd = 0, int Mov = 0);

    private sealed class EffectRow
    {
        public string kind { get; init; } = "";
        public int status { get; init; }
        public int chance { get; init; }
        public int[]? @params { get; init; }
        public int amount { get; init; }
        public int percent { get; init; }
        public int element { get; init; }
        public int spd { get; init; }
        public int mov { get; init; }
    }

    private sealed class ItemRow
    {
        public int quartz { get; init; }
        public string name { get; init; } = "";
        public List<EffectRow> effects { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<string, ItemRow> items { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, IReadOnlyList<Effect>> ByItem = BuildItemIndex();

    /// <summary>The regular quartz effects the equipped item carries; empty for attr-only quartz.</summary>
    public static IReadOnlyList<Effect> EffectsForItem(int itemId) =>
        ByItem.TryGetValue(itemId, out var effects) ? effects : [];

    private static Dictionary<int, IReadOnlyList<Effect>> BuildItemIndex()
    {
        var map = new Dictionary<int, IReadOnlyList<Effect>>();
        foreach (var (key, row) in Files.items)
        {
            if (row.effects.Count == 0) continue;
            map[int.Parse(key)] = row.effects.Select(effect => effect.kind switch
            {
                "status" => new Effect(EffectKind.Status, effect.status, effect.chance,
                    effect.@params, Amount: effect.amount),
                "interrupt" => new Effect(EffectKind.Interrupt, Chance: effect.chance),
                "kill_sepith" => new Effect(EffectKind.KillSepith, Chance: effect.chance,
                    Amount: effect.amount),
                "spell_delay" => new Effect(EffectKind.SpellDelay, Percent: effect.percent),
                "ep_cost" => new Effect(EffectKind.EpCost, Percent: effect.percent),
                "element_delay" => new Effect(EffectKind.ElementDelay, Percent: effect.percent,
                    Element: effect.element),
                "start_debuff" => new Effect(EffectKind.StartDebuff, Chance: effect.chance,
                    Spd: effect.spd, Mov: effect.mov),
                "retreat" => new Effect(EffectKind.Retreat, Percent: effect.percent),
                _ => throw new InvalidDataException(
                    $"regular quartz item {key}: unknown effect kind {effect.kind}"),
            }).ToArray();
        }
        return map;
    }

    private static Document Load()
    {
        using var stream = typeof(RegularQuartzTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.regular-quartz.json")
            ?? throw new InvalidOperationException("Regular quartz data is missing.");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Regular quartz data is malformed.");
    }
}
