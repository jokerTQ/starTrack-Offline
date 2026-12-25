using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The two daily free-AP windows from the limited_reward table.
///
/// The client owns the window arithmetic as well (LimitedRewardUtil.IsRewardReceiveable formats
/// today's date with the row's HHmmss strings and compares against real time), so the server only
/// has to agree on the window and remember which row was claimed in it. Hours are wall-clock hours
/// in ServerClock's frame: the row's 120000 means 12:00 in Beijing, not 12:00 UTC.
/// </summary>
public static class LimitedRewardTables
{
    public sealed class Row
    {
        public int id { get; init; }
        public string start { get; init; } = "";
        public string end { get; init; } = "";
        public int energy { get; init; }

        public TimeSpan Start => Parse(start);
        public TimeSpan End => Parse(end);

        private static TimeSpan Parse(string value) =>
            TimeSpan.ParseExact(value, "hhmmss", CultureInfo.InvariantCulture);
    }

    private sealed class Document
    {
        public List<Row> rows { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, Row> ById = Files.rows.ToDictionary(row => row.id);

    public static bool HasRow(int id) => ById.ContainsKey(id);

    public static Row? RowFor(int id) => ById.GetValueOrDefault(id);

    /// <summary>Today's local window for a row, both ends inclusive as the client treats them.</summary>
    public static (DateTime Start, DateTime End) WindowOn(Row row, DateTime day) =>
        (day.Date + row.Start, day.Date + row.End);

    public static bool IsOpen(Row row, DateTime now)
    {
        var (start, end) = WindowOn(row, now);
        return now >= start && now <= end;
    }

    private static Document Load()
    {
        using var stream = typeof(LimitedRewardTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.limited-reward.json")
            ?? throw new InvalidOperationException("limited-reward.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("limited-reward.json is empty");
    }
}
