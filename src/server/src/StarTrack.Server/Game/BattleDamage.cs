namespace StarTrack.Server.Game;

/// <summary>
/// The damage number the server owes the client, because the client has none.
///
/// SkillInfo reads a row's power, atk_type and def_type and stops there: every hit it draws arrives
/// in a BattleAttackInfo, so neither the shape nor the magnitude of the original server's curve is
/// in the build. The design tables give the shape -- attacker's STR or ATS times power/100, less the
/// victim's DEF or ADF -- and the victim's element_effect row gives the per-element percentage.
///
/// The curve is the one the CN video data reproduces, and it is the same one for both sides:
/// <code>
/// normal = (2.5 * ATK - 1.25 * DEF) * power/100 * element%
/// crit   = (2.5 * (ATK * 1.5) - 1.25 * (DEF * 0.5)) * power/100 * element%
/// </code>
/// The critical is not a 1.5x multiplier on the finished number: it multiplies the attack before
/// the subtraction and halves the target's defence. The tutorial axe (STR49 vs DEF17, power105)
/// lands 106, the fire art (ATS30 vs ADF5, fire 200%) lands 144, and the Lv3 axe crit on a DEF74
/// rat lands 156 instead of the 73 a final x1.5 would produce.
///
/// Enemy and player hits share this subtraction: the JP single-player reference, the JP wiki's
/// 検証調査メモ and the CN launch guide all describe one attack-minus-defence curve, and the video's
/// training rats hit for 2-3 because their authored STR sits near the party's DEF, not because the
/// enemy side had its own mitigation.
/// </summary>
public static class BattleDamage
{
    /// <summary>
    /// One hit. <paramref name="attack"/> and <paramref name="resist"/> are the composed values the
    /// client is holding (statuses included); <paramref name="elementPercent"/> is the victim's
    /// element_effect entry for the skill's element, or 100 for an elementless cast.
    /// </summary>
    public static int Of(BattleTiming.Skill skill, int attack, int resist, int elementPercent,
        bool critical = false, float variance = 1f)
    {
        var rules = BattleRules.Damage;
        var attackTerm = critical ? attack * rules.CritAttackScale : attack;
        var resistTerm = critical ? resist * rules.CritDefScale : resist;
        var raw = rules.AttackScale * attackTerm - rules.DefScale * resistTerm;
        return Math.Max(1, (int)MathF.Floor(
            raw * skill.Power / 100f * (elementPercent / 100f) * variance));
    }

    /// <summary>
    /// The element matchup ring: Earth&gt;Water&gt;Fire&gt;Wind&gt;Earth and
    /// Time&gt;Space&gt;Mirage&gt;Time. A normal attack with no skill element uses the attacker's
    /// own role element; the video's cyan water rat hits fire Chloe for WEAK (3/2) while the red
    /// fire rat hits her for a neutral 2, and Chloe's fire normal is cut to 105/102 against that
    /// water rat (154 neutral x 0.66). Element 0 and equal elements are neutral.
    /// </summary>
    public static int MatchupPercent(int attackerElement, int victimElement)
    {
        if (attackerElement <= 0 || victimElement <= 0 || attackerElement == victimElement)
            return 100;
        if (Beats(attackerElement, victimElement)) return BattleRules.Damage.OvercomingPercent;
        if (Beats(victimElement, attackerElement)) return BattleRules.Damage.WeakPercent;
        return 100;
    }

    private static bool Beats(int attacker, int victim) => (attacker, victim) switch
    {
        (1, 2) or (2, 3) or (3, 4) or (4, 1) => true,
        (5, 6) or (6, 7) or (7, 5) => true,
        _ => false,
    };
}
