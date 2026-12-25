using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The ids of the shipped notification table. The client renders a queued notification by looking
/// its id up in R_DesignNotificationRow and logs "Unknown notification ID" otherwise, so an id the
/// server accepts has to be one the client can draw -- which is also the whole reason a trigger's
/// <c>a_notification_id</c> is checked against this set before the row is approved.
/// </summary>
public static class NotificationTables
{
    private sealed class Document
    {
        public List<int> ids { get; init; } = [];
    }

    private static readonly HashSet<int> Ids = Load();

    public static bool HasRow(int id) => Ids.Contains(id);

    public static IReadOnlyCollection<int> Rows => Ids;

    private static HashSet<int> Load()
    {
        using var stream = typeof(NotificationTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.notification.json")
            ?? throw new InvalidOperationException("notification.json is not embedded");
        var document = JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("notification.json is empty");
        return document.ids.ToHashSet();
    }
}
