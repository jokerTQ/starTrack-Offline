using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The permanent login bonus groups (2 = 1120-day launch signup, 8 = custom 7-day signup that folds
/// in the launch login and first-recharge gifts) and the giftboxes their daily mails carry.
/// Bounded export; regenerate with <c>work/export_login_bonus.py</c>.
/// </summary>
/// <remarks>
/// A claim itself grants nothing: the reward is the mail the design row names for that day, and the
/// mailbox's receive path pays it. Day rows are contiguous from 1, so <see cref="Day"/> can index
/// the array by the day number the account has reached.
/// </remarks>
internal static class LoginBonusData
{
    private static readonly JsonDocument Document = Load();
    private static readonly JsonElement GroupsRoot = Document.RootElement.GetProperty("groups");

    public static readonly IReadOnlyList<int> Groups = GroupsRoot.EnumerateObject()
        .Select(property => int.Parse(property.Name, CultureInfo.InvariantCulture))
        .Order()
        .ToList();

    public static bool HasGroup(int group) => GroupsRoot.TryGetProperty(Key(group), out _);

    public static int DayCount(int group) =>
        GroupsRoot.GetProperty(Key(group)).GetProperty("days").GetArrayLength();

    public static int CountPerPage(int group) =>
        GroupsRoot.GetProperty(Key(group)).GetProperty("count_per_page").GetInt32();

    /// <summary>One day of the group, 1-based, as exported: day, grade, mail and gift.</summary>
    public static JsonElement Day(int group, int day) =>
        GroupsRoot.GetProperty(Key(group)).GetProperty("days")[day - 1];

    public static bool HasGift(int id) => GiftsRoot.TryGetProperty(Key(id), out _);

    public static JsonElement Gift(int id) => GiftsRoot.GetProperty(Key(id));

    private static JsonElement GiftsRoot => Document.RootElement.GetProperty("gifts");

    private static string Key(int id) => id.ToString(CultureInfo.InvariantCulture);

    private static JsonDocument Load()
    {
        var assembly = typeof(LoginBonusData).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.login-bonus.json")
            ?? throw new InvalidOperationException("Login bonus data is missing.");
        return JsonDocument.Parse(stream);
    }
}
