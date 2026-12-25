namespace StarTrack.Server.Game;

/// <summary>
/// The cabin bonus pipeline from <c>Game.AirshipSimulation.Bonus</c>: five addition slots, each
/// fed by the cabin row's base values, the cabin's unlocked techs and its assigned crew, then run
/// through the per-type final formula and clamped by the row's own limit.
///
/// The client computes the same numbers for its panels, but the server owns the two values the
/// panels then act on: how many produce lines a cabin has and which recipe group its investment
/// level opens. Both are read straight out of this dictionary instead of being copied as another
/// rule, so a crew/tech change and the panel's own display cannot disagree.
/// </summary>
internal static class AirshipBonus
{
    public const int Production = 7;
    public const int Repice = 12;
    public const int ProductionTimeDown = 13;

    private const int BonusSlots = 5;
    private const int ValueSlots = 3;

    /// <summary>The final value for every <c>BonusType</c> one cabin contributes.</summary>
    public static Dictionary<int, int> Values(PlayerProgress progress, PlayerProgress.AirshipCabin cabin)
    {
        var result = new Dictionary<int, int>();
        if (AirshipTables.CabinFor(cabin.CabinId) is not { } row) return result;

        for (var slot = 0; slot < BonusSlots; slot++)
        {
            var type = At(row.additionType, slot);
            if (type == 0) continue;

            var values = new float[ValueSlots];
            for (var index = 0; index < ValueSlots; index++)
            {
                values[index] = At(row.additionV1, slot * ValueSlots + index);
                values[index] += TechBonus(cabin, row, slot, index);
                values[index] += CrewBonus(progress, cabin, row, slot, index);
            }

            var value = Final(type, values);
            var limit = At(row.additionLimit, slot);
            if (value > limit) value = limit;

            result[type] = result.GetValueOrDefault(type) + value;
        }

        return result;
    }

    /// <summary>
    /// <c>CabinFinalBonusCalculator.CalculateAll</c> starts every cabin at one line and adds each
    /// production slot's clamped value, so a tech that advertises +1 line is one extra line here.
    /// </summary>
    public static int ProduceLines(PlayerProgress progress, PlayerProgress.AirshipCabin cabin) =>
        1 + Values(progress, cabin).GetValueOrDefault(Production);

    /// <summary>
    /// The investment recipe group, when the summed bonus names one the recipe table actually has.
    /// The client asks <c>GetRecipeByGroup</c> unconditionally; a group id that has no rows is simply
    /// absent from its menu, so the server treats it as no extra recipes rather than a broken cabin.
    /// </summary>
    public static int RecipeGroup(PlayerProgress progress, PlayerProgress.AirshipCabin cabin)
    {
        var group = Values(progress, cabin).GetValueOrDefault(Repice);
        return AirshipTables.CabinRecipesForGroup(group).Count > 0 ? group : 0;
    }

    public static int TimeDownPercent(PlayerProgress progress, PlayerProgress.AirshipCabin cabin) =>
        Values(progress, cabin).GetValueOrDefault(ProductionTimeDown);

    /// <summary>
    /// The whole ship's sum of one bonus type, over the cabins that are actually mounted. The
    /// reference server uses this for 生产时间缩短 (its ship_totals skips Exploration only); the
    /// per-cabin values are already clamped by each row's own addition limit.
    /// </summary>
    public static int ShipTotal(PlayerProgress progress, int type) =>
        progress.Airship.ShipCabins.Values.Sum(cabin => Values(progress, cabin).GetValueOrDefault(type));

    private static float TechBonus(
        PlayerProgress.AirshipCabin cabin, AirshipTables.CabinRow row, int slot, int index)
    {
        var type = At(row.additionType, slot);
        var total = 0f;
        foreach (var techId in cabin.Techs.Order())
        {
            if (AirshipTables.CabinTechFor(techId) is not { } tech || tech.AdditionType != type)
                continue;
            var method = At(tech.techMeth, index);
            var value = At(tech.techMod, index);
            total = method switch
            {
                1 => total + value,
                2 => total * value,
                3 => value,
                _ => 0f,
            };
        }
        return total;
    }

    /// <summary>
    /// One crew member's contribution. The client's <c>CabinCrewBonusCalculator</c> sums this over
    /// every assigned role, so the order of <see cref="PlayerProgress.AirshipCabin.Crew"/> is not
    /// observable and the server can walk it in pid order.
    /// </summary>
    private static float CrewBonus(
        PlayerProgress progress, PlayerProgress.AirshipCabin cabin,
        AirshipTables.CabinRow row, int slot, int index)
    {
        var modId = At(row.additionCrewMod, slot);
        if (modId == 0 || AirshipTables.CrewModFor(modId) is not { } mod ||
            index >= mod.Enabled.Count || !mod.Enabled[index])
            return 0f;

        var para1 = At(mod.Para1, index);
        var para2 = At(mod.Para2, index);
        var alt1 = Alt(mod.Alt1, index);
        var alt2 = Alt(mod.Alt2, index);
        var method = At(mod.Modifiers, index);
        var total = 0f;
        foreach (var pid in cabin.Crew.Order())
        {
            var (first, second) = RoleValues(progress, pid, para1, para2);
            total += method switch
            {
                1 => Ratio(first, alt1),
                2 => Ratio(first, alt1) + Ratio(second, alt2),
                3 => first / 100f * alt1,
                _ => 0f,
            };
        }
        return total;
    }

    /// <summary><c>CabinCrewBonusCalculator.GetRoleParaValue</c>, over the composed role stats.</summary>
    private static (float First, float Second) RoleValues(
        PlayerProgress progress, int pid, int para1, int para2)
    {
        var growth = RoleStats.Compose(progress, pid, progress.RoleLevel(pid));
        var design = progress.DesignOf(pid);
        var role = AdvanceTables.RoleOf(design);

        float Value(int para)
        {
            if (para == 0) return 0f;
            var score = Math.Floor((growth.MaxHp * 4 + growth.Str * 10 + growth.Ats * 10 +
                growth.Def * 5 + growth.Adf * 5) * growth.Spd / 200f);
            return para switch
            {
                1 => progress.RoleLevel(pid),
                2 => role?.rank ?? 0,
                3 => role?.rarity ?? 0,
                4 => growth.MaxHp,
                5 => growth.MaxEp,
                6 => growth.Str,
                7 => growth.Def,
                8 => growth.Ats,
                9 => growth.Adf,
                10 => growth.Spd,
                11 => growth.Dex,
                12 => growth.Agl,
                13 => growth.Mov,
                14 => growth.Rng,
                // RoleData.luck is a server-synced counter (0 in every shipped starter), not a role
                // design column, and the server never raises it.
                15 => 0,
                16 => (float)score,
                _ => 0f,
            };
        }

        return (Value(para1), Value(para2));
    }

    /// <summary><c>CabinFormulaSelector.GetFinalModFormula</c>; only 14/15 read a different index.</summary>
    private static int Final(int type, IReadOnlyList<float> values) => type switch
    {
        1 => (int)values[0],
        2 => (int)values[0],
        3 => (int)values[0],
        4 => (int)values[0],
        5 => (int)values[0],
        6 => (int)values[0],
        7 => (int)values[0],
        8 => 0,
        9 => (int)values[0],
        10 => (int)values[0],
        11 => (int)values[0],
        12 => (int)values[0],
        13 => (int)values[0],
        14 => (int)values[1],
        15 => (int)values[1],
        16 => (int)values[0],
        _ => 0,
    };

    private static float Ratio(float numerator, float denominator) =>
        denominator == 0f ? 0f : numerator / denominator;

    private static int At(IReadOnlyList<int>? values, int index) =>
        values is not null && index >= 0 && index < values.Count ? values[index] : 0;

    private static float Alt(IReadOnlyList<float>? values, int index) =>
        values is not null && index >= 0 && index < values.Count ? values[index] : 0f;
}
