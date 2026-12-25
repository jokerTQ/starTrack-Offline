using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The shipped `energy` table, CN layer merged over the base one, one row per energy id.
///
/// PlayerEnergy replaces its whole energy map from the server sync, so the row is the only thing
/// deciding how much a client may hold: `energy_cap` is what the panel shows and what the client
/// autofills toward, while the value it stores is clamped to `cap_max` when the row says the cap is
/// exceedable and to `energy_cap` when it does not (Game.Player.Energy.Energy.cs:64-69). Action
/// points are exceedable, so an award larger than the display cap has to survive rather than be
/// truncated -- the CN layer's 5001-5004 are the non-exceedable counterexample.
///
/// The level-dependent display cap is not in the client package: `Energy._energyCap` is only ever
/// written by the sync and no design table maps a level to it. The rule is evidenced by the series
/// recorded in <see cref="ActionCapFor"/> instead, and the server sends the result in every sync
/// and update frame.
/// </summary>
public static class EnergyTables
{
    /// <summary>Action points, the only energy the server gives out through triggers and claims.</summary>
    public const int Action = 1;

    public sealed class Row
    {
        public int energy_default { get; init; }
        public int cap_default { get; init; }
        public int cap_max { get; init; }
        public bool exceedable { get; init; }
        public string autofill_start_time { get; init; } = "";
        public int autofill_timezone { get; init; }
        public int autofill_type { get; init; }
        public string autofill_param { get; init; } = "";
        public int autofill_amount { get; init; }
        public int id { get; init; }

        public int Id => id;
        public int EnergyDefault => energy_default;
        public int CapDefault => cap_default;

        /// <summary>The ceiling a stored value is clamped to, mirroring Energy.SetEnergy.</summary>
        public int ClampMax => exceedable ? cap_max : cap_default;
    }

    private sealed class Document
    {
        public List<Row> rows { get; init; } = [];
    }

    private static readonly Dictionary<int, Row> ById =
        (JsonSerializer.Deserialize<Document>(Read()) ?? throw new InvalidOperationException(
            "energy.json is empty")).rows.ToDictionary(row => row.Id);

    public static Row ActionRow => RowFor(Action);

    /// <summary>
    /// Action points' display cap at a player level. The design row only carries the level's base
    /// (`cap_default` 40); the shipped builds scale it, and the video frames pin the sequence:
    /// LV3 49, LV4 52, LV5 58, LV6 61, LV7 64, LV8 67 (CN06/CN08), LV13 85, LV14 88, LV15 94,
    /// LV16 97, LV17 100, LV18 103, LV19 106, LV20 112, LV21 115, LV22 118, LV23 121, LV24 124,
    /// LV25 130, LV27 136, LV31 151 (CN19/CN22/CN25/CN32/CN42/CN44/CN51/CN53/CN59/CN67).
    /// Every point sits on 40 + 3*level + 3*(level/5): a flat +3 a level plus an extra +3 every
    /// fifth. A pool already above the cap keeps its value; the cap only stops the clock.
    /// </summary>
    public static int ActionCapFor(int level)
    {
        if (level <= 0) return ActionRow.CapDefault;
        return ActionRow.CapDefault + 3 * level + 3 * (level / 5);
    }

    public static Row RowFor(int id) =>
        ById.GetValueOrDefault(id) ?? throw new InvalidOperationException($"energy {id} is not exported");

    private static Stream Read() =>
        typeof(EnergyTables).Assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.energy.json")
        ?? throw new InvalidOperationException("energy.json is not embedded");
}
