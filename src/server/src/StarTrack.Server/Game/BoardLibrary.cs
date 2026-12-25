using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The embedded, read-only board library: every board this server can field, expressed in the ONE
/// overlay superset schema (<see cref="BattleRosters.Entry"/>). It was materialized from the four legacy
/// sources -- the static <c>battle-boards.json</c> boards, the story template, the training seeds and the
/// filmed 1002-1006 overrides -- which Phase 3 retires; this committed file is now the single default
/// source. A battle's formation is source-agnostic: the same record shape whether it was authored by a
/// person on <c>/tool/battle</c>, by an agent, or filmed off a CN video. Production fights and the tool
/// read it through <see cref="Resolve"/>/<see cref="For"/>; the external operator overlay stays the
/// editable layer on top of this default, and only a roster's <c>source</c> label tells edits apart.
///
/// The activity (大乱斗/连续接战) generated boards are deliberately NOT here: their enemy level is
/// scaled to the account's own party at fight time (ActivityCast), which is server-only design debt
/// the charter retires once the official fixed levels are known (缺数据). Fixing them now would invent
/// numbers the export does not carry.
/// </summary>
public static class BoardLibrary
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
    };

    private static readonly IReadOnlyDictionary<string, BattleRosters.Roster> Boards = Load();

    /// <summary>The embedded default board for a key such as <c>training:1004</c> or <c>board:opening</c>.</summary>
    public static BattleRosters.Roster? For(string key) => Boards.GetValueOrDefault(key);

    public static IReadOnlyList<BattleRosters.Roster> All =>
        Boards.Values.OrderBy(roster => roster.Key, StringComparer.Ordinal).ToArray();

    /// <summary>
    /// The one source a battle's formation resolves from: the external operator overlay first
    /// (<see cref="BattleRosters.For"/>), then this embedded read-only library default. Null means
    /// neither layer names the key, so the caller falls back to its own generated board (the activity
    /// descent) or refuses the fight (a training stage with no roster). Every fight path reads this
    /// resolver, so an agent edit and a tool edit land on the same record shape -- only the roster's
    /// <c>source</c> label tells them apart, and a battle never carries two competing configurations.
    /// </summary>
    public static BattleRosters.Roster? Resolve(string key) => BattleRosters.For(key) ?? For(key);

    /// <summary>
    /// Field a library board as the runtime cast the script and BattleChannel share. A STATIC board
    /// (one whose array carries a <c>player</c> member) authors both sides, so every member is emitted
    /// in array order with its own stats/seat/kit and the board's reward -- no account party is composed,
    /// exactly as <see cref="OpeningBattleCast"/>'s static builder does. A DYNAMIC board (enemy-only)
    /// fields the account's own party on the deployment side and the authored enemy column opposite it,
    /// through <see cref="TrainingBattleCast.BuildAuthored"/> with the board's party delays/kits; the
    /// reward is the caller's because a dynamic board's payout is computed at fight time. This is the
    /// adapter Phase 3 switches resolution onto; until then production still reads the legacy builders,
    /// and the equivalence locks pin this against them board for board.
    /// </summary>
    public static OpeningBattleCast.Cast BuildCast(
        BattleRosters.Roster roster, IReadOnlyList<int> party, IReadOnlyDictionary<int, int> levels,
        string reward, Func<int, int[]>? kitOf = null, Func<int, int>? designOf = null)
    {
        if (roster.Enemies.Any(enemy => enemy.Player))
        {
            var members = roster.Enemies.Select((enemy, index) => new OpeningBattleCast.Member(
                index, enemy.Role, enemy.Level, enemy.X, enemy.Y, enemy.Direction,
                enemy.Player, enemy.Owned, enemy.Kit, enemy.StartDelay, enemy.Beats,
                enemy.Stats, enemy.OpeningStatus, enemy.SpellTarry, enemy.Pid, enemy.Seat,
                enemy.KnockbackImmune)).ToArray();
            return new OpeningBattleCast.Cast(roster.MobGroup, roster.Scene, roster.Reward, members,
                roster.Levels ?? new Dictionary<int, int>(), roster.Scrafts ?? new Dictionary<int, int>(),
                roster.Crafts ?? new Dictionary<int, int[]>(), roster.AtBonus, roster.AtBonusPool,
                roster.Rules);
        }
        return TrainingBattleCast.BuildAuthored(roster.MobGroup, roster.Scene, roster.Enemies, roster.Level,
            party, levels, reward, kitOf, designOf, roster.PartyDelays, roster.PartyKits,
            roster.AtBonus, roster.AtBonusPool, roster.Rules);
    }

    private static IReadOnlyDictionary<string, BattleRosters.Roster> Load()
    {
        using var stream = typeof(BoardLibrary).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-board-library.json");
        // A missing embedded file leaves the library empty rather than throwing at type init; the
        // committed battle-board-library.json is always present in a normal build, so this only guards
        // a stripped deployment (every default board would then refuse, which is visible, not silent).
        if (stream is null) return new Dictionary<string, BattleRosters.Roster>(StringComparer.Ordinal);
        var document = JsonSerializer.Deserialize<BattleRosters.Document>(stream, Json)
            ?? new BattleRosters.Document();
        var boards = new Dictionary<string, BattleRosters.Roster>(StringComparer.Ordinal);
        foreach (var (key, entry) in document.Boards)
            boards[key] = BattleRosters.Validate(key, entry);
        return boards;
    }
}