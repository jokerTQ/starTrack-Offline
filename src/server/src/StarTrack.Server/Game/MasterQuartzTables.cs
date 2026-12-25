using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The master quartz (核心回路) rows and the battle-start effects this server implements.
///
/// The client's quartz rows carry no numeric effect columns: a master row names up to three
/// (title, content) text ids and the text is where the original writes "STR+10%，持续1回合". This
/// table keeps the interpreted first slice only -- the battle-start attribute buffs whose status
/// rows the reference server maps (str/def/ats/adf/spd) -- and leaves every other title in the
/// JSON's `deferred_titles` for the later slices (crisis, heavy-wound, on-evade, passive).
///
/// Generate the data with work/export_master_quartz.py.
/// </summary>
public static class MasterQuartzTables
{
    /// <summary>What an effect does.</summary>
    public enum EffectKind
    {
        /// <summary>A status applies to the wearer (or the party, for a 全体 title).</summary>
        Status,
        /// <summary>Instant HP recovery on the wearer.</summary>
        HealHp,
        /// <summary>A chance roll per enemy to put it to sleep.</summary>
        Sleep,
        /// <summary>A percentage heal on every other on-field ally.</summary>
        HealParty,
        /// <summary>Arms a per-attack chance to apply the instant-death ailment.</summary>
        InstantDeath,
        /// <summary>After an evade, a chance for the next attack to be critical.</summary>
        EvadeCrit,
        /// <summary>CP per enemy killed by an attack/craft.</summary>
        KillCp,
        /// <summary>EP per enemy killed by an art.</summary>
        KillEp,
        /// <summary>HP and EP per enemy killed by any attack.</summary>
        KillHpEp,
        /// <summary>A chance the used battle item is not consumed.</summary>
        ItemSave,
        /// <summary>A chance an attack/craft kill adds sepith to every element's drop.</summary>
        KillSepithAttack,
        /// <summary>A chance an art kill adds sepith to every element's drop.</summary>
        KillSepithArt,
        /// <summary>A chance that an art (rather than a physical hit) becomes critical.</summary>
        ArtsCrit,
        /// <summary>Party-wide chance to absorb a share of incoming damage (灵猫).</summary>
        Absorb,
        /// <summary>Damage grows as the wearer's HP falls (白金).</summary>
        LowHpDamage,
    }

    /// <summary>When an effect fires.</summary>
    public enum TriggerKind
    {
        /// <summary>Battle start, the opening frames.</summary>
        Start,
        /// <summary>Crisis: the wearer's HP fell to the title's threshold.</summary>
        Pinch,
        /// <summary>The heavy-wound family (HP below 50%).</summary>
        HpLow,
    }

    /// <summary>
    /// One effect. <see cref="Params"/> is the status case params (`[turns, type, value, 0, 0, 0]`);
    /// <see cref="Amount"/> is the HP healed for <see cref="EffectKind.HealHp"/> and the percent
    /// chance for <see cref="EffectKind.Sleep"/>/<see cref="EffectKind.InstantDeath"/>;
    /// <see cref="Key"/> is the title id, which is what the per-battle limit counts.
    /// </summary>
    public sealed record Effect(
        EffectKind Kind, int StatusId, IReadOnlyList<int> Params, bool Party, int Amount,
        TriggerKind Trigger = TriggerKind.Start, int HpBelow = 0, int Limit = 0, bool OnHit = false,
        int Cp = 0, int Ep = 0, int HealPct = 0, int SelfHeal = 0, int Sepith = 0, int Rate = 0,
        int Key = 0);

    private sealed class EffectRow
    {
        public string kind { get; init; } = "status";
        public string trigger { get; init; } = "start";
        public int status { get; init; }
        public int[] @params { get; init; } = [];
        public bool party { get; init; }
        public int hp { get; init; }
        public int chance { get; init; }
        public int hp_below { get; init; }
        public int limit { get; init; }
        public bool on_hit { get; init; }
        public int cp { get; init; }
        public int ep { get; init; }
        public int pct { get; init; }
        public int self_heal { get; init; }
        public int sepith { get; init; }
        public int key { get; init; }
        public int title { get; init; }
    }

    private sealed class QuartzRow
    {
        public int[] items { get; init; } = [];
        public List<EffectRow> effects { get; init; } = [];
    }

    private sealed class Document
    {
        public Dictionary<string, QuartzRow> quartz { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, IReadOnlyList<Effect>> ByItem = BuildItemIndex();

    /// <summary>The start effects the equipped master quartz item carries; empty for any other item.</summary>
    public static IReadOnlyList<Effect> EffectsForItem(int itemId) =>
        ByItem.TryGetValue(itemId, out var effects) ? effects : [];

    private static Dictionary<int, IReadOnlyList<Effect>> BuildItemIndex()
    {
        var map = new Dictionary<int, IReadOnlyList<Effect>>();
        foreach (var row in Files.quartz.Values)
        {
            if (row.effects.Count == 0) continue;
            var effects = row.effects
                .Select(effect =>
                {
                    var kind = effect.kind switch
                    {
                        "heal" => EffectKind.HealHp,
                        "sleep" => EffectKind.Sleep,
                        "heal_party" => EffectKind.HealParty,
                        "instant_death" => EffectKind.InstantDeath,
                        "evade_crit" => EffectKind.EvadeCrit,
                        "kill_cp" => EffectKind.KillCp,
                        "kill_ep" => EffectKind.KillEp,
                        "kill_hp_ep" => EffectKind.KillHpEp,
                        "item_save" => EffectKind.ItemSave,
                        "kill_sepith_attack" => EffectKind.KillSepithAttack,
                        "kill_sepith_art" => EffectKind.KillSepithArt,
                        "arts_crit" => EffectKind.ArtsCrit,
                        "absorb" => EffectKind.Absorb,
                        "low_hp_damage" => EffectKind.LowHpDamage,
                        _ => EffectKind.Status,
                    };
                    var trigger = effect.trigger switch
                    {
                        "pinch" => TriggerKind.Pinch,
                        "hp_low" => TriggerKind.HpLow,
                        _ => TriggerKind.Start,
                    };
                    var amount = kind switch
                    {
                        EffectKind.HealHp => effect.hp,
                        EffectKind.Sleep or EffectKind.InstantDeath or EffectKind.EvadeCrit or
                            EffectKind.ItemSave or EffectKind.KillSepithAttack or
                            EffectKind.KillSepithArt or EffectKind.ArtsCrit or
                            EffectKind.Absorb => effect.chance,
                        _ => 0,
                    };
                    var selfHeal = kind == EffectKind.KillHpEp ? effect.hp : effect.self_heal;
                    var rate = kind is EffectKind.Absorb or EffectKind.LowHpDamage ? effect.pct : 0;
                    return new Effect(kind, effect.status, effect.@params, effect.party, amount,
                        trigger, effect.hp_below, effect.limit, effect.on_hit, effect.cp, effect.ep,
                        effect.pct, selfHeal, effect.sepith, rate,
                        effect.key != 0 ? effect.key : effect.title);
                })
                .ToArray();
            foreach (var item in row.items) map[item] = effects;
        }
        return map;
    }

    private static Document Load()
    {
        using var stream = typeof(MasterQuartzTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.master-quartz.json")
            ?? throw new InvalidOperationException("Master quartz data is missing.");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("Master quartz data is malformed.");
    }
}
