namespace StarTrack.Server.Game;

/// <summary>
/// The server-side mirror of Game.Battle.Map.BattleMovableCtrl / AStarAlgorithm.
///
/// The client's target UI runs A* over the scene's movable nodes; the server has no scene graph,
/// so the old code approximated the whole thing with Euclidean distance and never moved the
/// caster. That is why a select-map craft such as Nahat's 斧枪冲击 could be aimed at a tile, hit a
/// circle around it, and still animate from the caster's original body position.
///
/// This helper keeps the part the server can know: board bounds, eight-way traversal, occupied
/// tiles, and a reachable set bounded by MOV. A destination must be both reachable and inside the
/// skill's attack range; if no such tile exists the action is refused rather than played from an
/// illegal tile. Terrain/walls can be added through the same `blocked` callback when the scene
/// layouts are exported.
/// </summary>
public static class BattleGrid
{
    // BattleMovableCtrl.GetAdjacentPoints order: column by column, then the two side cells.
    private static readonly (int Dx, int Dy)[] Neighbours =
    [
        (-1, -1), (-1, 0), (-1, 1),
        (0, -1), (0, 1),
        (1, -1), (1, 0), (1, 1),
    ];

    public static bool InBounds(int x, int y) =>
        x >= 0 && y >= 0 && x < BattleBoards.Width && y < BattleBoards.Height;

    public static double Distance(int ax, int ay, int bx, int by)
    {
        var dx = ax - bx;
        var dy = ay - by;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>
    /// MapUtil.AttackRange: a design range of 1 also reaches the diagonal neighbours (Point.Distance
    /// is √2 there). The client's GetNearestAttackablePoint wraps the skill's range with this, so a
    /// server that kept 1 refused every diagonal melee pick the client offered.
    /// </summary>
    public static float AttackRange(float range) => range == 1f ? MathF.Sqrt(2f) : range;

    /// <summary>
    /// The client's range check is Point.Distance (a float Mathf.Sqrt) compared against the float
    /// MapUtil.AttackRange. The server measures in double, and MathF.Sqrt(2f) rounds below true √2,
    /// so a tile exactly one diagonal step away compares "greater than range" and was refused even
    /// though the client's own indicator offered it -- training 4: Chloe picked a bat whose only
    /// in-range tiles were diagonal, confirmed the shown-as-reachable target, and the beat walked
    /// one tile instead of attacking. A millionth of a tile is far under any real boundary.
    /// </summary>
    private const double RangeTolerance = 1e-6;

    /// <summary>Point.Distance &lt;= attackRange, in the client's float comparison.</summary>
    public static bool WithinRange(double distance, float range) =>
        distance <= range + RangeTolerance;

    /// <summary>
    /// The tile the unit stands on after it commits to this action. Null means no reachable tile
    /// can satisfy the skill's range, so the caller must reject the action.
    ///
    /// <paramref name="distanceToTarget"/> overrides the centre-to-centre distance. A body-Three
    /// enemy (巨型蝙蝠, size 1) occupies a 3x3 footprint, and the client measures range with
    /// RoleDeployment.GetDistance -- the minimum distance between any attacker cell and any body
    /// cell. Measuring to the centre made every melee tile around it "occupied", so a range-1 craft
    /// could never reach it while a ranged skill could (the CN08 training-5 report).
    ///
    /// The destination order is the client's GetNearestAttackablePoint: fewest BFS steps, then the
    /// shortest distance from the caster, then the smaller coordinate. There is no close-in
    /// preference: if the caster's own tile is attackable the client casts from there.
    /// </summary>
    public static (int X, int Y)? AttackDestination(
        int startX, int startY, int targetX, int targetY,
        int moveRange, float attackRange, Func<int, int, bool> blocked,
        Func<int, int, double>? distanceToTarget = null)
    {
        if (!InBounds(startX, startY) || !InBounds(targetX, targetY)) return null;
        var range = AttackRange(attackRange);
        double TargetDistance(int x, int y) =>
            distanceToTarget?.Invoke(x, y) ?? Distance(x, y, targetX, targetY);
        if (WithinRange(TargetDistance(startX, startY), range)) return (startX, startY);

        (int X, int Y)? best = null;
        var bestSteps = int.MaxValue;
        var bestFrom = double.MaxValue;
        foreach (var (x, y, steps) in ReachablePoints(startX, startY, moveRange, blocked))
        {
            if (!WithinRange(TargetDistance(x, y), range)) continue;
            var from = Distance(startX, startY, x, y);
            var better = steps < bestSteps ||
                steps == bestSteps && (from < bestFrom ||
                    from == bestFrom && (best is null ||
                        x < best.Value.X || x == best.Value.X && y < best.Value.Y));
            if (!better) continue;
            best = (x, y);
            bestSteps = steps;
            bestFrom = from;
        }
        return best;
    }

    /// <summary>
    /// The reachable tile closest to a point. A select-map skill anchors its area on the clicked
    /// tile, and the click is a legal selection even when that tile is occupied by the victim or
    /// lies just past the client's movement overlay. Returning the closest reachable tile keeps
    /// the committed craft moving and casting instead of silently becoming a plain walk.
    /// </summary>
    public static (int X, int Y)? NearestReachable(
        int startX, int startY, int targetX, int targetY,
        int moveRange, Func<int, int, bool> blocked)
    {
        if (!InBounds(startX, startY) || !InBounds(targetX, targetY)) return null;
        (int X, int Y)? best = null;
        var bestDistance = double.MaxValue;
        var bestSteps = int.MaxValue;
        foreach (var (x, y, steps) in ReachablePoints(startX, startY, moveRange, blocked))
        {
            var distance = Distance(x, y, targetX, targetY);
            var better = distance < bestDistance - 1e-9 ||
                Math.Abs(distance - bestDistance) <= 1e-9 && (steps < bestSteps ||
                    steps == bestSteps && (best is null ||
                        x < best.Value.X || x == best.Value.X && y < best.Value.Y));
            if (!better) continue;
            best = (x, y);
            bestDistance = distance;
            bestSteps = steps;
        }
        return best;
    }

    /// <summary>Every free tile reachable in at most <paramref name="range"/> eight-way steps.</summary>
    public static IEnumerable<(int X, int Y)> Reachable(
        int startX, int startY, int range, Func<int, int, bool> blocked) =>
        ReachablePoints(startX, startY, range, blocked).Select(tile => (tile.X, tile.Y));

    /// <summary>
    /// BattleMovableCtrl.GetMovablePoints: eight-way BFS, Euclidean distance from the start capped at
    /// MOV, and a diagonal only when at least one of its two side cells is passable. The step count is
    /// the client's iteration, which AttackDestination uses as its first tie-break.
    /// </summary>
    public static IEnumerable<(int X, int Y, int Steps)> ReachablePoints(
        int startX, int startY, int range, Func<int, int, bool> blocked)
    {
        if (!InBounds(startX, startY) || range < 0) yield break;
        var seen = new HashSet<(int X, int Y)> { (startX, startY) };
        var queue = new Queue<(int X, int Y, int Steps)>();
        queue.Enqueue((startX, startY, 0));
        while (queue.Count > 0)
        {
            var (x, y, steps) = queue.Dequeue();
            yield return (x, y, steps);
            if (steps >= range) continue;
            foreach (var (dx, dy) in Neighbours)
            {
                var nx = x + dx;
                var ny = y + dy;
                if (!InBounds(nx, ny) || blocked(nx, ny) || !seen.Add((nx, ny))) continue;
                if (Distance(startX, startY, nx, ny) > range) continue;
                // MapUtil.BevelThrough OneSideBlockedCantThrough: a diagonal needs one open side.
                if (dx != 0 && dy != 0 && blocked(x + dx, y) && blocked(x, y + dy)) continue;
                queue.Enqueue((nx, ny, steps + 1));
            }
        }
    }

    /// <summary>A move action's target must itself be free and inside MOV's reachable set.</summary>
    public static bool CanMove(int startX, int startY, int targetX, int targetY, int moveRange,
        Func<int, int, bool> blocked) =>
        InBounds(targetX, targetY) && !blocked(targetX, targetY) &&
        Reachable(startX, startY, moveRange, blocked).Any(tile => tile.X == targetX && tile.Y == targetY);

    /// <summary>
    /// Game.Battle.Skill.SkillAreaData.Size. A circle's size is its radius; a rectangle's is its
    /// width. Single is the 0.5 circle that only holds its own tile, FullMap is the open-ended
    /// circle, and None is a zero circle that contains nothing.
    /// </summary>
    public static float AreaSize(int area) => area switch
    {
        1 => 0.5f,
        >= 2 and <= 8 => area,
        9 => 1f,
        10 => 2f,
        11 => 3f,
        12 => 4f,
        13 => 5f,
        14 => 6f,
        15 => 12f,
        16 => 17f,
        0 => float.MaxValue,
        _ => 0f,
    };

    /// <summary>EnArea.Rectangle1..8; every other id is a circle.</summary>
    public static bool IsRectangle(int area) => area is >= 9 and <= 16;

    /// <summary>
    /// Game.Battle.Skill.KnockbackDirection + R_DesignSkillRow's kb_distance, as the tile a
    /// knocked-back victim lands on. A positive distance pushes, a negative one pulls toward the
    /// origin; direction 5 is likewise a pull, and direction 4 with a distance of 5+ runs to the
    /// board edge (the reference server's 百烈撃 rule). The origin is the caster for a self-centred
    /// row and the selected tile for a select-map circle (暗物质/紫電一閃): the client's area and
    /// the pull then share one centre instead of dragging victims to the caster from across the
    /// board. A rectangle is a beam that pivots on the caster, so it is not covered by this.
    /// The client only plays the new_position it receives (AttackPerformCmd -> MapManager.MoveUnit),
    /// so this computation lives on the server.
    /// A destination that leaves the board or runs into another unit stops on the last free tile.
    /// </summary>
    public static (int X, int Y)? KnockbackDestination(
        int originX, int originY, int targetX, int targetY, int direction, int distance,
        Func<int, int, bool> blocked, Random? rng = null)
    {
        if (distance == 0) return null;
        int dx;
        int dy;
        switch (direction)
        {
            case 0: dx = 1; dy = 0; break;
            case 1: dx = -1; dy = 0; break;
            case 2: dx = 0; dy = 1; break;
            case 3: dx = 0; dy = -1; break;
            case 4:
                dx = Math.Sign(targetX - originX);
                dy = Math.Sign(targetY - originY);
                break;
            case 5:
                dx = Math.Sign(originX - targetX);
                dy = Math.Sign(originY - targetY);
                break;
            case 6:
                (int Dx, int Dy)[] dirs =
                [
                    (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1),
                ];
                (dx, dy) = dirs[(rng ?? Random.Shared).Next(dirs.Length)];
                break;
            default:
                return null;
        }
        if (dx == 0 && dy == 0) return null;

        var pull = distance < 0 || direction == 5;
        var sign = distance < 0 ? -1 : 1;
        if (direction == 5) sign = 1;
        var steps = Math.Abs(distance);
        if (direction == 4 && !pull && steps >= 5)
            steps = Math.Max(BattleBoards.Width, BattleBoards.Height);

        var nx = targetX;
        var ny = targetY;
        for (var step = 0; step < steps; step++)
        {
            var cx = nx + sign * dx;
            var cy = ny + sign * dy;
            if (!InBounds(cx, cy)) break;
            if (cx == originX && cy == originY) break;
            if (blocked(cx, cy)) break;
            nx = cx;
            ny = cy;
            // A pull stops once it is adjacent to the origin instead of standing on top of it.
            if (pull && Math.Max(Math.Abs(nx - originX), Math.Abs(ny - originY)) <= 1) break;
        }
        return nx == targetX && ny == targetY ? null : (nx, ny);
    }

    /// <summary>
    /// Game.Battle.Map.Area.MapCircleArea.Contains / MapRectangleArea.Contains, on one point.
    /// Circles test <c>distance &lt; radius + HALF_TILE_SIZE</c>; rectangles are the half-open beam
    /// that starts at the caster's centre, runs through the selected point and is
    /// <c>width / 2 + HALF_TILE_SIZE</c> to either side. The client measures a unit by any of its
    /// body cells (MapAreaBase.Contains(BattleUnit)); the caller supplies those cells.
    /// </summary>
    /// <param name="pivotX">The caster's tile; only a rectangle uses it.</param>
    /// <param name="anchorX">The selected tile, or the picked unit's own tile.</param>
    public static bool AreaContains(int area, int pivotX, int pivotY, int anchorX, int anchorY,
        int x, int y)
    {
        const float halfTile = 0.5f;
        if (area == 0) return true;
        if (area == 1) return x == anchorX && y == anchorY;
        var size = AreaSize(area);
        if (size <= 0f) return false;
        if (!IsRectangle(area))
            return Distance(anchorX, anchorY, x, y) < size + halfTile;

        var fx = anchorX - pivotX;
        var fy = anchorY - pivotY;
        var length = MathF.Sqrt(fx * fx + fy * fy);
        // Forward == zero: the client's rectangle contains nothing when the cursor sits on the caster.
        if (length == 0f) return false;
        var ux = fx / length;
        var uy = fy / length;
        var vx = x - pivotX;
        var vy = y - pivotY;
        var forward = vx * ux + vy * uy;
        if (forward <= 0f) return false;
        // PerpendicularForward = (Forward.y, -Forward.x).
        var perpendicular = vx * uy - vy * ux;
        return MathF.Abs(perpendicular) < size / 2f + halfTile;
    }
}
