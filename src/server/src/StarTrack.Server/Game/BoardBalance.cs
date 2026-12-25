namespace StarTrack.Server.Game;

/// <summary>
/// Whether the side an account fields can empty a board before the board empties it.
///
/// The replay has no defeat path -- a fight whose enemy column never falls has no way out of it, and
/// the client sits on the loading panel -- so a training board is judged before its AP is spent. This
/// is the judge. It is a proxy, not the engine: no CP, no EP, no statuses, no chant, and every unit
/// swings its own role row's common attack. That is deliberate. The account's orbment is empty, so an
/// owned character has no art to reach for (<c>TriggerCapabilities</c> keeps a water-art column for
/// the record, but the training replay has no art path), and a proxy that spent CP the script does
/// not spend would open boards the fight then cannot finish.
///
/// What it does keep from the engine is the shape of a round: both sides take their beat in SPD order,
/// a single-target row goes to the first living opponent the way <c>OpeningBattleScript.TargetsOf</c>
/// picks it, and an area row sweeps the side. That is why six small enemies are a different exam from
/// one boss with the same total HP -- the party's beats land one at a time while six common attacks
/// land on whoever is still standing at the front.
/// </summary>
public static class BoardBalance
{
    /// <summary>
    /// How many rounds the prediction runs before it calls the fight stuck. Damage floors at 1
    /// (<see cref="BattleDamage.Of"/>), so a board whose DEF is above the party's swing would empty in
    /// as many beats as it has HP; the budget is what turns that into a refusal instead of a hang.
    /// </summary>
    public static int RoundBudget => BattleRules.Balance.RoundBudget;

    /// <summary>One fighter in the prediction, with the HP its beat left it.</summary>
    private sealed record Fighter(int Order, int RoleId, bool Player, BattleTiming.Growth Stats)
    {
        public int Hp { get; set; } = Stats.MaxHp;
        public BattleTiming.Skill Skill => BattleTiming.SkillOf(Stats.CommonAtk)!;
        public bool Alive => Hp > 0;
    }

    /// <summary>Whether the player side of this board is still standing when the enemy side is empty.</summary>
    public static bool Clearable(OpeningBattleCast.Cast cast,
        IReadOnlyDictionary<int, BattleTiming.Growth>? partyStats = null) =>
        Simulate(cast, partyStats).Won;

    /// <summary>
    /// The prediction and the numbers behind it: who fell, how many rounds it took, and whether the
    /// player side ran the board down before the budget ran out.
    /// </summary>
    public static Result Simulate(OpeningBattleCast.Cast cast,
        IReadOnlyDictionary<int, BattleTiming.Growth>? partyStats = null)
    {
        var units = cast.All.Select(member => new Fighter(member.Order, member.RoleId, member.Player,
            member.Player && partyStats is not null && partyStats.TryGetValue(member.Order, out var owned)
                ? owned
                : BattleTiming.MobGrowth(member.RoleId, member.Level)))
            // SPD decides who acts first, the same column the client's timeline divides its tarry by;
            // board order breaks a tie so the front rank of a side goes first.
            .OrderByDescending(unit => unit.Stats.Spd).ThenBy(unit => unit.Order).ToList();

        var round = 0;
        while (round++ < RoundBudget)
        {
            foreach (var actor in units.Where(unit => unit.Alive))
            {
                var victims = actor.Skill.Area is BattleTiming.AreaSingle or BattleTiming.AreaCircle0
                    ? LivingFoes(units, actor).Take(1).ToList()
                    : LivingFoes(units, actor).ToList();
                foreach (var victim in victims)
                {
                    var sameElement = actor.Player && !victim.Player
                        ? cast.Rules?.SameElement
                        : null;
                    victim.Hp = Math.Max(0, victim.Hp -
                        Swing(actor.Stats, victim.Stats, actor.Skill, victim.RoleId,
                            attackerRoleId: actor.RoleId, sameElement: sameElement));
                }
            }

            var enemiesLeft = units.Any(unit => unit.Player is false && unit.Alive);
            if (!enemiesLeft) return new Result(true, round, Survivors(units, true), Survivors(units, false));
            if (!units.Any(unit => unit.Player && unit.Alive))
                return new Result(false, round, 0, Survivors(units, false));
        }

        return new Result(false, RoundBudget, Survivors(units, true), Survivors(units, false));
    }

    /// <summary>The opponents this fighter can still hit, nearest its own board order first.</summary>
    private static IEnumerable<Fighter> LivingFoes(List<Fighter> units, Fighter actor) =>
        units.Where(unit => unit.Alive && unit.Player != actor.Player).OrderBy(unit => unit.Order);

    private static int Survivors(List<Fighter> units, bool player) =>
        units.Count(unit => unit.Player == player && unit.Alive);

    /// <summary>
    /// One beat, by the row's own atk/def pair and the victim's element row. Public because the status
    /// matrix reports the same number a board's forecast is built from, and two copies of the curve
    /// would be two answers.
    /// </summary>
    public static int Swing(BattleTiming.Growth attack, BattleTiming.Growth victim,
        BattleTiming.Skill skill, int victimRoleId, int attackerRoleId = 0,
        SameElementRule? sameElement = null)
    {
        var attackValue = skill.AtkType == 1 ? attack.Ats : attack.Str;
        var resistValue = skill.DefType == 2 ? victim.Adf : victim.Def;
        var element = BattleTiming.ElementPercent(victimRoleId, skill.Element);
        var dealt = BattleDamage.Of(skill, attackValue, resistValue, element);
        // A normal attack carries the character's own element; an elemental skill is already
        // measured by the victim's element_effect column.
        var matchup = skill.Element == 0
            ? BattleDamage.MatchupPercent(
                BattleTiming.RoleElement(attackerRoleId),
                BattleTiming.RoleElement(victimRoleId))
            : 100;
        if (matchup != 100) dealt = Math.Max(1, (int)MathF.Floor(dealt * matchup / 100f));
        if (sameElement is not null)
        {
            var attackElement = StageRules.AttackElement(skill, attackerRoleId);
            dealt = StageRules.ScaleSameElement(dealt, sameElement, attackElement,
                BattleTiming.RoleElement(victimRoleId));
        }
        return dealt;
    }

    public sealed record Result(bool Won, int Rounds, int PlayerSurvivors, int EnemySurvivors);
}
