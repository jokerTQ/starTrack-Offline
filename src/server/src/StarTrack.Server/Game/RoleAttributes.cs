namespace StarTrack.Server.Game;

/// <summary>
/// The limits the client keeps as code rather than in a table: how far one status may move one
/// attribute, what the number may not fall below, and which attributes it can hold at all.
///
/// work/export_battle_timing.py scrapes these off StatusDefine and RoleDefine, so a cap the shipped
/// build does not have cannot be invented here. The wiki's numbers (STR/ATS +100%, AGL +60%) are not
/// in this build: every point cap is ATTR_CAP_INFINITE, and the percent caps are 50 for
/// Str/Def/Ats/Adf/Spd/Dex/Agl, 100 for Hp/Ep/MaxEp/Cp, 75 for Critical, 0 for Mov/Rng/Luck/Friendship
/// and the seven element adds, and -1 for the rest.
/// </summary>
/// <param name="CapPoint">StatusDefine.ATTR_CAP_POINT, the ceiling on a ValueType.Point parameter.</param>
/// <param name="CapPercent">StatusDefine.ATTR_CAP_PERCENT, the ceiling on a ValueType.Percent one.</param>
/// <param name="Min">RoleDefine.ATTRIBUTE_MIN; an attribute absent from it floors at 0.</param>
/// <param name="Default">RoleDefine.ATTRIBUTE_DEFAULT, whose keys are the attributes RoleData._attribute
/// actually holds. AddAttribute returns before it writes for anything missing, so an attribute absent
/// here has no number the client could be told -- Critical is the case: a cap row, no default row.</param>
public sealed record AttributeLimits(
    IReadOnlyDictionary<string, int> CapPoint,
    IReadOnlyDictionary<string, int> CapPercent,
    IReadOnlyDictionary<string, int> Min,
    IReadOnlyDictionary<string, int> Default)
{
    /// <summary>StatusDefine.ATTR_CAP_INFINITE: the cap value that leaves a parameter alone.</summary>
    public int Infinite { get; init; } = -1;

    /// <summary>What the attribute is worth when the role table derives nothing for it.</summary>
    public int? DefaultOf(string attribute) =>
        Default.TryGetValue(attribute, out var value) ? value : null;

    /// <summary>RoleDefine.ATTRIBUTE_MIN for the attribute, or 0 when it is not named.</summary>
    public int MinOf(string attribute) => Min.TryGetValue(attribute, out var value) ? value : 0;

    /// <summary>
    /// The cap read the way StatusUtil does: an attribute the table does not name reads as 0, not as
    /// uncapped, so it clamps its parameter to nothing.
    /// </summary>
    public int CapOf(string attribute, int valueType) => valueType switch
    {
        AttrValueType.Point => Look(CapPoint, attribute),
        AttrValueType.Percent => Look(CapPercent, attribute),
        // ToPoint and ToPercent have no branch in CapAttr, which returns 0 for them.
        _ => 0,
    };

    private int Look(IReadOnlyDictionary<string, int> caps, string attribute) =>
        caps.TryGetValue(attribute, out var cap) ? cap : 0;
}

/// <summary>Game.Player.Common.ValueType, the four kinds a status parameter may claim to be.</summary>
public static class AttrValueType
{
    public const int Point = 1;
    public const int Percent = 2;
    public const int ToPoint = 3;
    public const int ToPercent = 4;
}

/// <summary>
/// RoleData.AddAttribute (:958) replayed: what an attribute is worth once a pool of statuses has had
/// its say, one status at a time.
///
/// The order and the rounding are the client's, and they are not the same as summing:
/// <list type="bullet">
/// <item>StatusUtil.CapAttr clamps each status's own parameter, so two +40% STR buffs each land in full
/// while one +80% buff is cut to +50% -- the cap is per source, not on the total.</item>
/// <item>A percent is measured against the base the role row derived, never against what the running
/// number has become, which is what makes the fixed track and the percentage track independent.</item>
/// <item>Each step rounds on its own -- up for a gain, down for a loss -- before the next one reads the
/// result, and ATTRIBUTE_MIN is applied per step, not once at the end.</item>
/// </list>
///
/// Hp/Ep/Cp do not come through here: the exporter drops the GainOrLose cases because those three
/// resources travel in role_update, and with no shipped row able to write MaxHp/MaxEp, the propagation
/// AddAttribute does at :999 has nothing to move. Should a row ever name one, the resource has to rise
/// with the ceiling rather than be recomposed from it.
/// </summary>
public static class RoleAttributes
{
    /// <summary>
    /// StatusUtil.CapAttr: the parameter a status may actually use. -1 leaves it alone, anything else
    /// clamps it into [0, cap] -- which is why a percent on Mov, capped at 0, moves nothing.
    /// </summary>
    public static int CapAttr(string attribute, int valueType, int value)
    {
        var cap = BattleTiming.Limits.CapOf(attribute, valueType);
        return cap == BattleTiming.Limits.Infinite ? value : Math.Clamp(value, 0, cap);
    }

    /// <summary>
    /// The attribute's own number before the pool touches it: what SetMobGrow derived for it, or the
    /// client's default for the dimensions the role table leaves to the formula. Null is the client's
    /// early return -- the attribute is not one RoleData can hold.
    /// </summary>
    public static int? BaseOf(BattleTiming.Growth stats, string attribute) =>
        stats.AttributeOf(attribute) ?? BattleTiming.Limits.DefaultOf(attribute);

    /// <summary>
    /// The value with the statuses replayed over it in pool order, or null when there is no attribute
    /// to hold it. The caller cannot tell a composed base from an untouched one; that is what
    /// OpeningBattleScript's written-value record is for.
    /// </summary>
    public static int? Compose(BattleTiming.Growth stats, string attribute,
        IEnumerable<BattleStatuses.Entry> effects)
    {
        if (BaseOf(stats, attribute) is not int baseValue) return null;
        var current = (float)baseValue;
        var minimum = BattleTiming.Limits.MinOf(attribute);
        foreach (var entry in effects.Where(candidate => candidate.Attr!.Attribute == attribute))
        {
            if (entry.Attr!.DeltaOf(entry.CaseParams, baseValue) is not float step) continue;
            // Mathf.Ceil for a gain, Mathf.Floor for a loss -- on the running number, so a status
            // cannot be paid for with the fraction its predecessor left behind.
            current = step > 0f ? MathF.Ceiling(current + step) : MathF.Floor(current + step);
            if (current < minimum) current = minimum;
        }
        return (int)current;
    }

    /// <summary>AddAttribute's step: a point is the row's own number, a percent a share of the base.</summary>
    public static float Step(int valueType, int value, int baseValue) => valueType switch
    {
        AttrValueType.Point => value,
        AttrValueType.Percent => baseValue * value / 100f,
        _ => 0f,
    };

    /// <summary>
    /// RoleData.GetRoleScore (:1034) over the composed numbers. Every operand is an int property on
    /// the client too, so this is integer arithmetic end to end: the division truncates and
    /// Mathf.FloorToInt has nothing left to round. The panel prints whatever this says because
    /// UpdateRoleByStatus writes our values into the same RoleData the formula reads.
    /// </summary>
    public static int Score(Func<string, int?> composed)
    {
        int Value(string attribute) => composed(attribute) ?? 0;
        return (Value("MaxHp") * 4 + Value("Str") * 10 + Value("Ats") * 10 + Value("Def") * 5
            + Value("Adf") * 5) * Value("Spd") / 200;
    }
}
