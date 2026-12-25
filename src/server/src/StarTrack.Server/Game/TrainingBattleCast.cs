namespace StarTrack.Server.Game;

/// <summary>
/// The shared builders and layout cells behind the training/story/activity boards. The roster itself
/// -- who stands on each board, at which level, on which tile -- lives in the one embedded
/// <see cref="BoardLibrary"/> (the operator overlay edits the same schema on top of it); this class no
/// longer holds a second copy. The official rows name no enemy column: <c>training_event</c> carries a
/// quest, an AP cost and one icon, and <c>mob_group</c> carries CP, camera and a layout slot -- neither
/// has a member list (issue #13). The formation is therefore authored data, resolved through
/// <see cref="BoardLibrary.Resolve"/> and fielded by <see cref="BuildAuthored"/>; <see cref="BuildBoard"/>
/// remains for the activity generated side, which lays a role column out on these same cells.
///
/// Every member of a single-level board derives at ONE level: BattleInput carries <c>mob_lv</c> as a
/// single int and SetBattleRole hands that same number to every mob id it loops over
/// (PlayerBattle.cs:1477 <c>GetMobClone(mobIds[k], battleInput.mobLv, mobUids[k])</c>). A board that
/// wants per-member levels ships the enemy side through <c>enemy_roles</c> as full RoleData; the
/// filmed calibrations in the library do, the plain seed boards do not.
/// </summary>
public static class TrainingBattleCast
{
    /// <summary>
    /// The client's own cap on the side the account fields: HandleResume puts the first four
    /// player-faction units in TeamRoles[0] and the rest in the substitute row
    /// (PlayerBattle.cs:1168), and layout 201's Victory layer holds exactly four anchors, one per
    /// survivor (GameWinState.cs:33).
    /// </summary>
    public const int PartyCap = 4;

    /// <summary>
    /// The party a board is fielded with: every character the account can build, ids ascending -- the
    /// order the role payload and the team rows sort by -- up to <see cref="PartyCap"/>. Board order is
    /// this list's index, so the team payload and the script's per-order stats cannot disagree.
    ///
    /// A 非正规 row is skipped rather than fielded, because owning one is not the same as being able to
    /// put it on a board: the story hands out 咪西 (67, 21, 91 ...) and EditTeamRule refuses them a team
    /// slot ahead of every other gate, so the side the account fields is the team the 编成 panel can hold.
    /// Fielding one would also put a fixed-LV30 pet where CN03 films a LV1 纳哈特.
    /// </summary>
    /// <param name="owned">Instance pids the account holds.</param>
    /// <param name="designOf">Resolves a pid to its design row; pids that are design ids fall through.</param>
    public static IReadOnlyList<int> PartyOf(IEnumerable<int> owned, Func<int, int>? designOf = null)
    {
        var design = designOf ?? (pid => pid);
        // One card per role family: EditTeamRule.HasSameGroupInTeam refuses a second costume/star
        // rung of one character, so a board that fielded both could not be mirrored by the stored team.
        return owned.Distinct()
            .Where(pid => !BattleTiming.NonRegular(design(pid)))
            // A design row the battle tables do not carry cannot be composed at all: RoleStats would
            // throw on it. The export covers every ownable role (gacha, 角色商店, 鉴定), so this only
            // catches a stale save or a row the client itself cannot build.
            .Where(pid => BattleTiming.HasRole(design(pid)))
            .GroupBy(pid => AdvanceTables.FamilyOf(design(pid)))
            .OrderBy(group => group.Key)
            .Select(group => group.Min())
            .Take(PartyCap)
            .ToList();
    }

    /// <summary>
    /// layout 201's Enemies cells, in the board asset's own order: layer 131's eight rects, then 132's,
    /// then 201's, each rect's center with the footprint it names. Both boards the training stages use
    /// (bb_scene_b05 for 205, bb_scene_b21 for 221) hold this layout identically, which is why one
    /// table serves every stage. A body-Three unit takes a THREE cell; nothing else needs one.
    /// </summary>
    internal static readonly (int X, int Y, bool Three)[] EnemyCells =
    [
        (8, 7, true), (5, 5, true), (11, 6, true), (7, 3, false), (12, 4, false), (3, 5, false),
        (11, 2, false), (4, 1, false), (9, 7, true), (12, 5, true), (6, 6, true), (4, 4, false),
        (6, 3, false), (12, 2, false), (2, 2, false), (14, 3, false), (8, 5, true), (4, 7, true),
        (12, 7, true), (3, 4, true), (13, 4, true), (8, 2, false), (10, 3, false),
    ];

    /// <summary>
    /// layout 201's Deployment zone is one 7x6 rect at x5..11/y10..15 facing 6, so the party has a
    /// field of cells rather than eight named ones. The first three are the tiles CN01's party is
    /// staged on; the fourth stands one row behind the middle because no filmed frame shows a
    /// four-strong formation's tiles.
    /// </summary>
    internal static readonly (int X, int Y)[] PartyCells = [(6, 10), (8, 10), (10, 10), (8, 12)];

    /// <summary>
    /// The same board with the enemy column handed in rather than read off a stage: a story fight runs
    /// on the account's own party too, but its trigger row names the group and the scene without a
    /// training_event row to pull a species and a level from. The tiles are layout 201's, the layout
    /// every board this server staffs on scenes 205/221 shares.
    ///
    /// <paramref name="kitOf"/> names what each owned card may reach for beyond its common attack. A
    /// training board leaves it out because the AP is spent on the level the stage's row sets and the
    /// forecast the matrix prints is the plain swing; a story boss stands above that swing, so its
    /// board has to carry the arts the client itself offers.
    /// </summary>
    public static OpeningBattleCast.Cast BuildBoard(
        int mobGroupId, int sceneId, IReadOnlyList<int> roster, int level,
        IReadOnlyList<int> party, IReadOnlyDictionary<int, int> levels, string reward,
        Func<int, int[]>? kitOf = null, Func<int, int>? designOf = null)
    {
        var design = designOf ?? (pid => pid);
        var members = new List<OpeningBattleCast.Member>();
        for (var index = 0; index < party.Count; index++)
        {
            var (x, y) = PartyCells[index];
            var pid = party[index];
            var kit = kitOf?.Invoke(pid);
            members.Add(new OpeningBattleCast.Member(index, design(pid), levels[pid],
                x, y, 6, Player: true, Owned: true,
                Kit: kit is { Length: > 0 } ? kit : null, Pid: pid));
        }

        var cells = CellsFor(roster);
        for (var index = 0; index < roster.Count; index++)
            members.Add(new OpeningBattleCast.Member(members.Count, roster[index], level,
                cells[index].X, cells[index].Y, 1));

        return new OpeningBattleCast.Cast(mobGroupId, sceneId, reward,
            members.ToArray(), levels, new Dictionary<int, int>(), new Dictionary<int, int[]>());
    }

    /// <summary>
    /// The same board with the enemy side authored by <c>/tool/battle</c>: each enemy brings its
    /// own role, level, tile, direction and optional kit. The party is still the account's roster,
    /// because a board belongs to the side the client fields, not to the operator's formation.
    ///
    /// Per-member levels travel to the client through <c>enemy_roles</c> (BattleChannel chooses that
    /// column when the levels differ); the server script already reads each Member.Level, so the
    /// board that is simulated and the board that is drawn agree whichever column is used.
    ///
    /// <paramref name="partyDelays"/>/<paramref name="partyKits"/> let a board shape the account's own
    /// party by design id -- the filmed overrides author an opening delay per member and the story
    /// template authors the arts each card casts. Both are optional: without them the party keeps the
    /// caller's <paramref name="kitOf"/> and a zero delay, so existing callers are unchanged.
    /// </summary>
    public static OpeningBattleCast.Cast BuildAuthored(
        int mobGroupId, int sceneId, IReadOnlyList<BattleRosters.Enemy> enemies, int defaultLevel,
        IReadOnlyList<int> party, IReadOnlyDictionary<int, int> levels, string reward,
        Func<int, int[]>? kitOf = null, Func<int, int>? designOf = null,
        IReadOnlyDictionary<int, int>? partyDelays = null,
        IReadOnlyDictionary<int, int[]>? partyKits = null,
        bool atBonus = true, IReadOnlyList<int>? atBonusPool = null,
        StageRules? rules = null)
    {
        var design = designOf ?? (pid => pid);
        var members = new List<OpeningBattleCast.Member>();
        for (var index = 0; index < party.Count; index++)
        {
            var (x, y) = PartyCells[index];
            var pid = party[index];
            var kit = partyKits is not null && partyKits.TryGetValue(design(pid), out var authoredKit)
                ? authoredKit
                : kitOf?.Invoke(pid);
            var delay = partyDelays is not null && partyDelays.TryGetValue(design(pid), out var authoredDelay)
                ? authoredDelay
                : 0;
            members.Add(new OpeningBattleCast.Member(index, design(pid), levels[pid],
                x, y, 6, Player: true, Owned: true,
                Kit: kit is { Length: > 0 } ? kit : null, Pid: pid, StartDelay: delay));
        }

        var tiles = new HashSet<(int X, int Y)>();
        foreach (var enemy in enemies)
        {
            if (!BattleTiming.FootprintInside(enemy.Role, enemy.X, enemy.Y,
                    BattleBoards.Width, BattleBoards.Height))
                throw new InvalidOperationException(
                    $"board {mobGroupId}/{sceneId} puts role {enemy.Role} outside the board");
            foreach (var (cellX, cellY) in BattleTiming.Footprint(enemy.Role, enemy.X, enemy.Y))
                if (!tiles.Add((cellX, cellY)))
                    throw new InvalidOperationException(
                        $"board {mobGroupId}/{sceneId} puts two enemies on tile ({cellX},{cellY})");
            var level = enemy.Level > 0 ? enemy.Level : defaultLevel;
            members.Add(new OpeningBattleCast.Member(members.Count, enemy.Role, level,
                enemy.X, enemy.Y, enemy.Direction,
                Kit: enemy.Kit is { Length: > 0 } ? enemy.Kit : null,
                StartDelay: enemy.StartDelay,
                Beats: enemy.Beats is { Length: > 0 } ? enemy.Beats : null,
                Stats: enemy.Stats is { Count: > 0 } ? enemy.Stats : null,
                OpeningStatus: enemy.OpeningStatus is { Length: > 0 } ? enemy.OpeningStatus : null,
                SpellTarry: enemy.SpellTarry is { Count: > 0 } ? enemy.SpellTarry : null,
                Seat: enemy.Seat,
                KnockbackImmune: enemy.KnockbackImmune));
        }

        return new OpeningBattleCast.Cast(mobGroupId, sceneId, reward,
            members.ToArray(), levels, new Dictionary<int, int>(), new Dictionary<int, int[]>(),
            atBonus, atBonusPool, rules);
    }

    /// <summary>
    /// The tiles a column of enemies takes on layout 201, in board order. The builders and the
    /// tool preview share this so the page draws exactly the tiles the fight fields.
    /// </summary>
    internal static (int X, int Y)[] CellsFor(IReadOnlyList<int> roles)
    {
        var taken = new bool[EnemyCells.Length];
        var cells = new (int X, int Y)[roles.Count];
        for (var index = 0; index < roles.Count; index++)
        {
            var cell = NextCell(taken, BattleTiming.FootprintSide(roles[index]) == 3);
            taken[cell] = true;
            cells[index] = (EnemyCells[cell].X, EnemyCells[cell].Y);
        }
        return cells;
    }

    /// <summary>
    /// The next free cell a unit of this footprint can stand on: a body-Three unit takes a 3x3 center,
    /// a small one takes a 1x1, and a board that has used up its own footprint falls back to any free
    /// cell rather than failing the fight.
    /// </summary>
    private static int NextCell(bool[] taken, bool three)
    {
        for (var index = 0; index < EnemyCells.Length; index++)
            if (!taken[index] && EnemyCells[index].Three == three) return index;
        for (var index = 0; index < EnemyCells.Length; index++)
            if (!taken[index]) return index;
        throw new InvalidOperationException(
            $"a training board wants more enemies than layout 201 holds cells ({EnemyCells.Length})");
    }
}
