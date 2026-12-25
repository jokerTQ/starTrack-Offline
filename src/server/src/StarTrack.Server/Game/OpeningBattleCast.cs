namespace StarTrack.Server.Game;

/// <summary>
/// The authored battle boards this server can staff. The static boards (opening/exam) come from the
/// one embedded <see cref="BoardLibrary"/> -- the same superset schema every fight path and the
/// operator overlay resolve through -- and <see cref="BoardLibrary.BuildCast"/> is the adapter that
/// fields them. This type keeps the old public surface (Opening/Guests/Boss/For and the derived
/// orders/ids) so callers do not need to know whether a board came from the library or the account's
/// live roster. <see cref="BattleBoards"/> now supplies only reference data (ids/anchors/board_size).
///
/// Every story battle past the opening is assembled from the account's own party, exactly like a
/// training board: an overlay/library roster supplies the enemies, and the player side (levels,
/// deployment, build stats, owned crafts/S) comes from the account. Only the opening and exam boards
/// author a player side.
/// </summary>
public static class OpeningBattleCast
{
    /// <summary>Board order is what BattleDataInitializer assigns: role index j becomes order j.</summary>
    public static int Estelle { get; }
    public static int Joshua { get; }
    public static int Ren { get; }
    public static int Campanella { get; }

    public static int MobGroupId { get; }
    public static int SceneId { get; }
    public static int BossLevel { get; }

    /// <summary>The two exam characters' one art each; their 魔法 tab is rebuilt by the client.</summary>
    public static int NahatArt { get; }
    public static int ChloeArt { get; }

    /// <summary>The axe craft the exam tutorial points at (role 202's craft group 201).</summary>
    public static int NahatAxe { get; }

    public static int ExamSceneId { get; }

    public static Member[] Guests { get; }
    public static Member Boss { get; }
    public static IReadOnlyDictionary<int, int> Levels { get; }
    public static IReadOnlyDictionary<int, int> Scrafts { get; }
    public static IReadOnlyDictionary<int, int[]> Crafts { get; }
    public static Cast Opening { get; }

    private static readonly Cast[] Casts;

    private static readonly IReadOnlyDictionary<string, int> EmptyStats =
        new Dictionary<string, int>();

    private static readonly IReadOnlyDictionary<int, int> EmptyIntStats =
        new Dictionary<int, int>();

    static OpeningBattleCast()
    {
        // The static boards now come from the one embedded library every fight path resolves through.
        // BuildCast's static branch reproduces the old BattleBoards.Build field for field; the golden
        // cast snapshots pin that, so the opening/exam fights and every constant derived below are
        // unchanged. BattleBoards keeps only reference data (ids/anchors/board_size) after Phase 3.
        Opening = StaticLibraryCast(BoardLibrary.For("board:opening")!);
        Guests = Opening.Members.Where(member => member.Player).OrderBy(member => member.Order).ToArray();
        Boss = Opening.Members.Single(member => !member.Player);
        Levels = Opening.Levels;
        Scrafts = Opening.Scrafts;
        Crafts = Opening.Crafts;

        // The static library boards are exactly those carrying a player member: the story template and
        // the training/activity boards are enemy-only, their party composed at fight time.
        Casts = BoardLibrary.All.Where(roster => roster.Enemies.Any(enemy => enemy.Player))
            .Select(StaticLibraryCast).ToArray();
        MobGroupId = Opening.MobGroupId;
        SceneId = Opening.SceneId;
        BossLevel = Boss.Level;
        Estelle = OrderOf(StarterData.OpeningEstelleRoleId);
        Joshua = OrderOf(StarterData.OpeningJoshuaRoleId);
        Ren = OrderOf(StarterData.OpeningRenRoleId);
        Campanella = Boss.Order;

        NahatAxe = BattleBoards.Id("nahat_axe");
        NahatArt = BattleBoards.Id("nahat_art");
        ChloeArt = BattleBoards.Id("chloe_art");
        ExamSceneId = BoardLibrary.For("board:exam_101")!.Scene;
    }

    /// <summary>
    /// A unit on the board. <paramref name="Player"/> is which side it fights on; <paramref name="Owned"/>
    /// says whether the server composes its stats from the account's own build. A story guest is a
    /// player-side unit that is not owned, so its stats come off the design role row like a mob's.
    /// </summary>
    public sealed record Member(
        int Order, int RoleId, int Level, int X, int Y, int Direction,
        bool Player = false, bool Owned = false, int[]? Kit = null, int StartDelay = 0,
        int[]? Beats = null, IReadOnlyDictionary<string, int>? Stats = null, int[]? OpeningStatus = null,
        IReadOnlyDictionary<int, int>? SpellTarry = null, int Pid = 0, int Seat = -1,
        bool KnockbackImmune = false, int[]? Passives = null, int[]? Auras = null,
        IReadOnlyList<MasterQuartzTables.Effect>? MasterQuartz = null,
        IReadOnlyList<RegularQuartzTables.Effect>? RegularQuartz = null,
        int HpPermille = -1, int EpPermille = -1)
    {
        /// <summary>
        /// The authored opening seat. TimeLineCtrl sorts by (delay, id), so equal start delays are
        /// ordered by the ids the server hands out; that enumeration is this seat, not the board
        /// order (which every frame keeps naming the unit by).
        /// </summary>
        public int StartSeat => Seat >= 0 ? Seat : Order;

        // PlayerStatus keys its pools by the uid the client gave the unit. An owned unit is named by
        // its instance pid, the uid its RoleData was synced under; a guest has no instance and keeps
        // the design row, while mob_uids may repeat a role id on one board, so the order keeps the
        // exam's four identical rotors apart.
        public string Uid => Player
            ? (Pid != 0 ? Pid : RoleId).ToString()
            : $"{RoleId}-{Order}";

        /// <summary>
        /// The stats the board authors instead of deriving from the role row. Empty for every board
        /// that lets the row decide.
        /// </summary>
        public IReadOnlyDictionary<string, int> AuthoredStats => Stats ?? EmptyStats;

        /// <summary>The statuses the video shows over this unit's head when the fight opens.</summary>
        public IReadOnlyList<int> OpeningStatuses => OpeningStatus ?? [];

        /// <summary>
        /// The design skill rows this member may reach for. A story guest's plan lives in the beat
        /// table; an owned character has no arts in the client build (the account's orbment is empty),
        /// so the board names the rows the server scripts for it.
        /// </summary>
        public IReadOnlyList<int> Skills => Kit ?? [];

        /// <summary>The story beat plan for a guest/boss; empty for a board whose kit is chosen by damage.</summary>
        public IReadOnlyList<int> Script => Beats ?? [];

        /// <summary>The learned craft_learning passives (EnType 3) this member brings into battle.</summary>
        public IReadOnlyList<int> PassiveSkills => Passives ?? [];

        /// <summary>
        /// The battle-start effects the equipped master quartz adds. Guests have no orbment and an
        /// empty central socket adds none, so this is empty for both.
        /// </summary>
        public IReadOnlyList<MasterQuartzTables.Effect> MasterQuartzEffects => MasterQuartz ?? [];

        /// <summary>
        /// The effects of the six regular quartz sockets. Attribute-only quartz resolve to nothing;
        /// the special-effect families are parsed by work/export_regular_quartz.py.
        /// </summary>
        public IReadOnlyList<RegularQuartzTables.Effect> RegularQuartzEffects =>
            RegularQuartz ?? [];

        /// <summary>
        /// The learned command/aura (EnType 4) this on-field member projects. Every top-row character
        /// carries its own; the bottom-row support slots and reserves never project a command.
        /// </summary>
        public IReadOnlyList<int> AuraSkills => Auras ?? [];

        /// <summary>Fire/wind/… spelling-tarry percent overrides, as the client's RoleData map.</summary>
        public IReadOnlyDictionary<int, int> SpellTarryChange => SpellTarry ?? EmptyIntStats;
    }

    /// <summary>One board: the group and scene it belongs to, its actors and what a win pays.</summary>
    public sealed record Cast(
        int MobGroupId, int SceneId, string Reward, Member[] Members,
        IReadOnlyDictionary<int, int> Levels, IReadOnlyDictionary<int, int> Scrafts,
        IReadOnlyDictionary<int, int[]> Crafts, bool AtBonus = true,
        IReadOnlyList<int>? AtBonusPool = null, StageRules? Rules = null)
    {
        public IEnumerable<Member> All => Members.OrderBy(member => member.Order);
        public IEnumerable<Member> Enemies => All.Where(member => !member.Player);
        public Member At(int order) => Members.First(member => member.Order == order);

        /// <summary>
        /// non_player_team is what skips PlayerBattle.SaveOriginalRole; leaving it set for an owned
        /// party makes the result panel's level-up cut-in read a null OriginalRoles.
        /// </summary>
        public bool NonPlayerTeam => Members.Where(member => member.Player).Any(member => !member.Owned);

        /// <summary>
        /// Training boards are the 5000-series mob groups; the replay's gate and the authored rosters
        /// key off them. Damage itself is the same subtraction on every board and on both sides.
        /// </summary>
        public bool Training => MobGroupId >= 5000;
    }

    // A static library board authors both sides and its own reward/levels; BuildCast's static branch
    // ignores the party/levels/reward args, so they are empty here.
    private static Cast StaticLibraryCast(BattleRosters.Roster roster) =>
        BoardLibrary.BuildCast(roster, [], EmptyIntStats, "");

    private static int OrderOf(int roleId) =>
        Opening.Members.Single(member => member.RoleId == roleId).Order;

    /// <summary>The client-side tutorial anchor the exam's CraftState forces, if this quest has one.</summary>
    public static BattleBoards.TutorialAnchor? TutorialAnchor(int quest) =>
        BattleBoards.TutorialAnchorFor(quest);

    /// <summary>A battle only starts if this table can name who stands on its board.</summary>
    public static bool HasCast(int mobGroupId, int sceneId) => For(mobGroupId, sceneId) is not null;

    /// <summary>The boards this file can staff, as [mob_group, scene] pairs.</summary>
    public static IEnumerable<int[]> StaffedBoards() =>
        Casts.Select(cast => new[] { cast.MobGroupId, cast.SceneId })
            .Distinct().OrderBy(pair => pair[0]);

    /// <summary>The board this group names, or null when no cast is authored for it.</summary>
    public static Cast? For(int mobGroupId, int sceneId) =>
        Casts.FirstOrDefault(cast => cast.MobGroupId == mobGroupId && cast.SceneId == sceneId);

    public static Member At(int order) => Opening.At(order);

    /// <summary>BattleInput's map_deployment object for the prologue board, keyed by board order.</summary>
    public static string MapDeployment() => MapDeployment(Opening);

    /// <summary>BattleInput's map_deployment object, keyed by board order.</summary>
    public static string MapDeployment(Cast cast) =>
        "{" + string.Join(",", cast.All.Select(member =>
            $"\"{member.Order}\":{{\"position\":{{\"x\":{member.X},\"y\":{member.Y}}},\"direction\":{member.Direction}}}"))
        + "}";

    /// <summary>
    /// The board with its player side standing on the account's 布阵 row instead of the authored
    /// tiles. Slot i of the row belongs to the player member with board order i, and the mapping is
    /// the deployment rect every layout shares -- x 5..11, y 10..15, facing 6 (layout 201's
    /// Deployment zone, the same rect <see cref="TrainingBattleCast.PartyCells"/> sits in). The
    /// reference server spells it `(5 + gx, 10 + gy)` with direction 6; this is the same arithmetic.
    ///
    /// The walk stops at the first pair that is short or off the 7x6 grid, leaving that member and
    /// the ones behind it on their authored tiles: the client's own EditDeployment refuses such a
    /// row, so it can only come from an older save or a hand-written test.
    /// </summary>
    public static Cast WithDeployment(Cast cast, IReadOnlyList<int>? deployment)
    {
        if (deployment is null || deployment.Count < 2) return cast;
        var members = cast.Members.ToArray();
        var slot = 0;
        for (var index = 0; index < members.Length; index++)
        {
            if (!members[index].Player) continue;
            if (slot * 2 + 1 >= deployment.Count) break;
            var gx = deployment[slot * 2];
            var gy = deployment[slot * 2 + 1];
            slot++;
            if (gx is < 0 or > 6 || gy is < 0 or > 5) break;
            members[index] = members[index] with { X = 5 + gx, Y = 10 + gy, Direction = 6 };
        }
        return cast with { Members = members };
    }

    /// <summary>
    /// Applies the account's 布阵 row, then an overlay's fixed party if the board carries one. A
    /// board-level formation wins over the saved row; boards without it field the account exactly
    /// as before.
    /// </summary>
    public static Cast WithDeploymentAndParty(Cast cast, IReadOnlyList<int>? deployment,
        IReadOnlyList<BattleRosters.PartyPlacement>? party)
    {
        var deployed = WithDeployment(cast, deployment);
        return party is { Count: > 0 } ? WithPartyPlacement(deployed, party) : deployed;
    }

    /// <summary>
    /// Moves the player side to the overlay's fixed tiles. Unlike <see cref="WithDeployment"/> this
    /// is a per-board scripted formation: a story beat may put the party back-to-back even when the
    /// account's own 布阵 row is a line. Missing orders keep the tile they already had.
    /// </summary>
    public static Cast WithPartyPlacement(Cast cast, IReadOnlyList<BattleRosters.PartyPlacement> party)
    {
        if (party.Count == 0) return cast;
        var members = cast.Members.ToArray();
        var players = members.Select((member, index) => (member, index))
            .Where(pair => pair.member.Player).ToList();
        foreach (var placement in party)
        {
            if (placement.Order < 0 || placement.Order >= players.Count) continue;
            var index = players[placement.Order].index;
            members[index] = members[index] with
            {
                X = placement.X, Y = placement.Y, Direction = placement.Direction,
            };
        }
        return cast with { Members = members };
    }

    /// <summary>
    /// A hand-authored board with its enemy side replaced by the operator's roster. The player side
    /// is the tutorial's own (stats, opening statuses, kits and orders), because those are the lesson
    /// the video records; only who stands opposite them is the overlay's to change. Orders are
    /// re-numbered after the party so map_deployment and the script's order-keyed lookup agree.
    /// </summary>
    public static Cast WithEnemies(Cast cast, IReadOnlyList<BattleRosters.Enemy> enemies)
    {
        var players = cast.All.Where(member => member.Player).ToList();
        if (players.Count == 0)
            throw new InvalidOperationException(
                $"board {cast.MobGroupId}/{cast.SceneId} has no player side to keep");
        // The board's own enemy rows, matched by role. An operator overlay that only moves a unit
        // must keep the authored HP/SPD/start delay/seat/beats: the formation page does not edit
        // those, and rebuilding the Member from scratch silently reset the CN01 clown to the design
        // row (Spd 110, start 0, beats [240003]) the moment its tile was dragged.
        var authored = cast.All.Where(member => !member.Player).ToList();
        var consumed = new HashSet<int>();
        var members = players.ToList();
        var nextOrder = players.Max(member => member.Order) + 1;
        foreach (var enemy in enemies)
        {
            var baseMember = authored.FirstOrDefault(member =>
                member.RoleId == enemy.Role && !consumed.Contains(member.Order));
            if (baseMember is not null) consumed.Add(baseMember.Order);
            // The page writes 0 / -1 / empty for the fields it has no editor for; those mean "keep
            // the board's value", not "set to zero". A field the overlay actually authored wins.
            var member = (baseMember ?? new Member(nextOrder, enemy.Role, enemy.Level,
                enemy.X, enemy.Y, enemy.Direction)) with
            {
                Order = nextOrder,
                Level = enemy.Level > 0 ? enemy.Level : baseMember?.Level ?? 1,
                X = enemy.X,
                Y = enemy.Y,
                Direction = enemy.Direction,
                Kit = enemy.Kit is { Length: > 0 } ? enemy.Kit : baseMember?.Kit,
                Beats = enemy.Beats is { Length: > 0 } ? enemy.Beats : baseMember?.Beats,
                StartDelay = enemy.StartDelay != 0 ? enemy.StartDelay : baseMember?.StartDelay ?? 0,
                Stats = enemy.Stats is { Count: > 0 } ? enemy.Stats : baseMember?.Stats,
                OpeningStatus = enemy.OpeningStatus is { Length: > 0 }
                    ? enemy.OpeningStatus
                    : baseMember?.OpeningStatus,
                SpellTarry = enemy.SpellTarry is { Count: > 0 } ? enemy.SpellTarry : baseMember?.SpellTarry,
                Seat = enemy.Seat >= 0 ? enemy.Seat : baseMember?.Seat ?? -1,
                KnockbackImmune = enemy.KnockbackImmune || (baseMember?.KnockbackImmune ?? false),
            };
            members.Add(member);
            nextOrder++;
        }
        return cast with { Members = members.ToArray() };
    }

    /// <summary>
    /// Opens the player side at a share (per mille, 0..1000) of its composed pools instead of full.
    /// The dungeon run keeps its own HP/EP ledger between fights: the battle it starts is fought at
    /// that share, so wounds and spent EP carry in, and the win scales the leftover share back out
    /// (see GameSession.Dungeon.DungeonSyncLedgerFromBattle). -1 keeps a full pool.
    /// </summary>
    public static Cast WithPartyPools(Cast cast, IReadOnlyList<int> hpPermille, IReadOnlyList<int> epPermille)
    {
        if (hpPermille.Count == 0 && epPermille.Count == 0) return cast;
        var members = cast.Members.ToArray();
        var slot = 0;
        foreach (var member in cast.All)
        {
            if (!member.Player) continue;
            var hp = slot < hpPermille.Count ? Math.Clamp(hpPermille[slot], -1, 1000) : -1;
            var ep = slot < epPermille.Count ? Math.Clamp(epPermille[slot], -1, 1000) : -1;
            slot++;
            var index = Array.FindIndex(members, candidate => candidate.Order == member.Order);
            if (index >= 0) members[index] = members[index] with { HpPermille = hp, EpPermille = ep };
        }
        return cast with { Members = members };
    }

    public static IEnumerable<Member> All() => Opening.All;
}
