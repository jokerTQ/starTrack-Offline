namespace StarTrack.Server.Game;

/// <summary>
/// The roll: rarity first, then the role inside it, both off the weights the panel prints.
///
/// The client's own odds table is the same arithmetic read off the same rows -- R_DesignGachaForm
/// merges the pool rows of a group additively per rarity (GachaData.Add sums TotalRole, TotalRatio and
/// RolesRatio), SetRarityRatio normalizes the box's seven ratio columns over their own total, and
/// GetBoxRoleProbability divides a role's merged weight by its rarity's merged sum
/// (PlayerGacha.cs:765-780). Honouring those two levels is what makes the 角色一览 page and the result
/// page agree about what a 5★ "should" cost the player in luck, which is the only reason the shipped
/// numbers are worth reading off the rows instead of picking a role uniformly.
///
/// A collect-them-all bag empties as it is drawn from: <c>role_number</c> copies per role, and the
/// export proves the copies add up to the box's own <c>box_limited</c>. So a rarity whose copies are all
/// taken drops out of the first level and the remaining rarities are renormalized over what is left --
/// the bag can only ever be emptied, never overspent. A probability box (box_type 1) has no bag: its
/// rolls repeat the same table forever, which is why the client does not even record them
/// (PlayerGacha.HandleGacha leaves IsProbabilityBox rolls out of AddHistory).
///
/// The pity role is deliberately not reachable from here. No live box carries <c>last_one</c> in its own
/// pools, so it comes only from the claim path, exactly as the 支援 book presents it as a separate
/// 「最后一抽奖励」 slot.
/// </summary>
public static class GachaRoll
{
    /// <summary>One drawn role and the rarity its pool row names; the bonus rule counts the 3★s.</summary>
    public readonly record struct Pull(int RoleId, int Rarity);

    /// <summary>
    /// The roles one roll hands over, in draw order, or null when the box cannot supply
    /// <paramref name="number"/> of them. <paramref name="taken"/> is that box's own ledger of copies
    /// already handed out; it is read, never written, so a roll the caller has to refuse cannot leave
    /// a dent in the bag.
    /// </summary>
    public static IReadOnlyList<int>? Draw(
        GachaTables.Box box, int number, IReadOnlyDictionary<int, int> taken, Random rng,
        Func<int, bool>? questCompleted = null) =>
        DrawPulls(box, number, taken, rng, questCompleted)?.Select(pull => pull.RoleId).ToArray();

    /// <summary>
    /// The same walk as <see cref="Draw"/>, but keeping each role's rarity so the caller can apply
    /// the official ten-pull rules without rereading the rows: the 4★ floor redraws the tenth pull
    /// from the pool rows marked <c>limited_section_regacha</c> when the first nine carry no 4★,
    /// and the 3★ letter counts what the final ten actually contain. <paramref name="questCompleted"/>
    /// filters pool rows a chapter-final quest has not unlocked yet (box 20's 2005/2006).
    /// </summary>
    public static IReadOnlyList<Pull>? DrawPulls(
        GachaTables.Box box, int number, IReadOnlyDictionary<int, int> taken, Random rng,
        Func<int, bool>? questCompleted = null)
    {
        var drawn = new List<Pull>(number);
        Dictionary<int, int> used = box.IsLimited ? new Dictionary<int, int>(taken) : [];
        var guarantee = number == 10 && GachaTables.HasFourStarFloor(box, questCompleted)
            ? GachaTables.GuaranteeRolesOf(box, questCompleted)
            : [];
        for (var pull = 0; pull < number; pull++)
        {
            // The floor sits on the last pull: nine pulls below 4★ make the tenth a redraw from the
            // section, exactly as the row's limited_section_regacha name describes. A section that
            // has been emptied (only possible on a bag, which no live floor box is) falls back to
            // the ordinary walk instead of failing the whole ten.
            var last = pull == number - 1;
            var useGuarantee = guarantee.Count > 0 && last && drawn.All(p => p.Rarity < 4);
            Pull? picked = useGuarantee ? PickFrom(guarantee, box, used, rng) : null;
            picked ??= Pick(box, used, rng, questCompleted);
            if (picked is not Pull result) return null;
            drawn.Add(result);
            used[result.RoleId] = used.GetValueOrDefault(result.RoleId) + 1;
        }
        return drawn;
    }

    private static Pull? Pick(
        GachaTables.Box box, Dictionary<int, int> used, Random rng, Func<int, bool>? questCompleted)
    {
        var rarities = GachaTables.RaritiesOf(box)
            .Select(rarity => (Rarity: rarity, Roles: Drawable(box, rarity, used, questCompleted)))
            .Where(pair => pair.Roles.Count > 0)
            .ToList();
        if (rarities.Count == 0) return null;

        var rarityWeights = rarities.Select(pair => box.RarityRatioOf(pair.Rarity)).ToArray();
        var chosen = rarities[Walk(rarityWeights, rng)];
        var role = chosen.Roles[Walk([.. chosen.Roles.Select(role => role.ratio)], rng)];
        return new Pull(role.roleId, chosen.Rarity);
    }

    /// <summary>
    /// The tenth pull of a floored ten: same two-level walk, but the rarity list and the role lists
    /// are restricted to the rows the design table marked as the floor section. The box's own
    /// rarity weights still decide between the section's 4★ and 5★ rows when both are marked.
    /// </summary>
    private static Pull? PickFrom(
        IReadOnlyList<GachaTables.Role> roles, GachaTables.Box box, Dictionary<int, int> used,
        Random rng)
    {
        var drawable = box.IsLimited
            ? roles.Where(role => used.GetValueOrDefault(role.roleId) < role.copies).ToList()
            : [.. roles];
        if (drawable.Count == 0) return null;

        var byRarity = drawable.GroupBy(role => role.Rarity)
            .Select(group => (Rarity: group.Key, Roles: group.ToList()))
            .ToList();
        var weights = byRarity.Select(pair => box.RarityRatioOf(pair.Rarity)).ToArray();
        if (weights.Sum() <= 0)
        {
            var fallback = drawable[Walk([.. drawable.Select(role => role.ratio)], rng)];
            return new Pull(fallback.roleId, fallback.Rarity);
        }
        var chosen = byRarity[Walk(weights, rng)];
        var picked = chosen.Roles[Walk([.. chosen.Roles.Select(role => role.ratio)], rng)];
        return new Pull(picked.roleId, picked.Rarity);
    }

    private static List<GachaTables.Role> Drawable(
        GachaTables.Box box, int rarity, Dictionary<int, int> used, Func<int, bool>? questCompleted)
    {
        var roles = GachaTables.RolesOf(box, rarity, questCompleted);
        return box.IsLimited
            ? [.. roles.Where(role => used.GetValueOrDefault(role.roleId) < role.copies)]
            : [.. roles];
    }

    /// <summary>Index of the bucket a weight-sum walk lands on: roll below the total, subtract forward.</summary>
    private static int Walk(IReadOnlyList<int> weights, Random rng)
    {
        var roll = rng.Next(weights.Sum());
        for (var i = 0; i < weights.Count; i++)
        {
            roll -= weights[i];
            if (roll < 0) return i;
        }
        // Unreachable while the roll is below the sum the same list yields.
        return weights.Count - 1;
    }
}
