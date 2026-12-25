using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// Reference data shared by every battle board: the grid extent (board_size), the named skill ids
/// (ids) and the client-side tutorial anchors (tutorial_anchors). The boards themselves -- who stands
/// where, at what level, with which kit/stats/beats and what a win pays -- now live in the one embedded
/// <see cref="BoardLibrary"/> (battle-board-library.json), in the same overlay superset schema the
/// operator page writes. Phase 3 retired the board/story readers that used to parse them here, so this
/// file no longer fields a fight; it only supplies the grid size, the id lookups and the exam anchor.
/// </summary>
public static class BattleBoards
{
    public sealed record TutorialAnchor(int Quest, int X, int Y, string Why);

    private static readonly JsonDocument Document = Load();
    private static readonly int BoardWidth = Document.RootElement.GetProperty("board_size")
        .GetProperty("width").GetInt32();
    private static readonly int BoardHeight = Document.RootElement.GetProperty("board_size")
        .GetProperty("height").GetInt32();

    /// <summary>The authored board extent, shared by every battle grid/path helper.</summary>
    public static int Width => BoardWidth;
    public static int Height => BoardHeight;

    private static readonly IReadOnlyDictionary<int, TutorialAnchor> Anchors = ReadAnchors();
    private static readonly IReadOnlyDictionary<string, int> Ids = Document.RootElement
        .GetProperty("ids").EnumerateObject()
        .ToDictionary(entry => entry.Name, entry => entry.Value.GetInt32());

    public static int Id(string name) =>
        Ids.TryGetValue(name, out var value)
            ? value
            : throw new InvalidOperationException($"battle-boards.json has no id '{name}'");

    public static TutorialAnchor? TutorialAnchorFor(int quest) =>
        Anchors.TryGetValue(quest, out var anchor) ? anchor : null;

    private static IReadOnlyDictionary<int, TutorialAnchor> ReadAnchors()
    {
        var anchors = Document.RootElement.GetProperty("tutorial_anchors").EnumerateArray()
            .Select(row => new TutorialAnchor(row.GetProperty("quest").GetInt32(),
                row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32(),
                row.TryGetProperty("why", out var why) ? why.GetString() ?? "" : ""))
            .ToDictionary(anchor => anchor.Quest);
        foreach (var (quest, anchor) in anchors)
            if (anchor.X < 0 || anchor.X >= BoardWidth || anchor.Y < 0 || anchor.Y >= BoardHeight)
                throw new InvalidOperationException(
                    $"tutorial anchor {quest} tile ({anchor.X},{anchor.Y}) is outside {BoardWidth}x{BoardHeight}");
        return anchors;
    }

    private static JsonDocument Load()
    {
        var assembly = typeof(BattleBoards).Assembly;
        using var stream = assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.battle-boards.json")
            ?? throw new InvalidOperationException("Battle board data is missing.");
        return JsonDocument.Parse(stream);
    }
}
