using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// 征服 (Conquering): the 3-wave, 9-stage ladder the client draws.
///
/// The base <c>conquering</c> table holds only the contentType-2 config row. The playable rows are
/// in <c>conquering_CNAN</c>, which the client loads as a language override: contentType 1, nine
/// stages per wave, each naming the stage icon and the two reward-box icons. The enemy roster
/// (<c>roles</c>/<c>levels</c>) is not in any design table; it is server-generated, so the sync
/// carries empty enemy rows and the battle is refused until a roster source exists. The ladder
/// itself is enough for the panel's stage list and progress bar.
/// </summary>
public static class ConqueringTables
{
    public sealed class Stage
    {
        public int stage { get; init; }
        public int icon { get; init; }
        public int reward_close_icon { get; init; }
        public int reward_open_icon { get; init; }
        public int mob_type { get; init; }
    }

    public sealed class Config
    {
        public int content_type { get; init; }
        public int id { get; init; }
    }

    private sealed class Document
    {
        public Config config { get; init; } = new();
        public Dictionary<int, List<Stage>> waves { get; init; } = [];
    }

    private static readonly Document Files = Load();

    public static Config Configuration => Files.config;

    public static IReadOnlyList<int> Waves => Files.waves.Keys.Order().ToList();

    public static IReadOnlyList<Stage> StagesOf(int wave) =>
        Files.waves.GetValueOrDefault(wave) ?? [];

    public static int StageCount(int wave) => StagesOf(wave).Count;

    private static Document Load()
    {
        using var stream = typeof(ConqueringTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.conquering.json")
            ?? throw new InvalidOperationException("conquering.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("conquering.json is empty");
    }
}
