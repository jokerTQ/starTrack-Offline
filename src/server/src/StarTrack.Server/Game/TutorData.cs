using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The tutor ladder (Lv 10, 12, 14, 16, 18, 20, 21..50): each rung names the two reward mails --
/// one for the tutor (<c>gTuror</c>) and one for the recruited student (<c>gCruit</c>) -- and the
/// giftboxes those mails carry. Bounded export; regenerate with <c>work/export_tutor_rewards.py</c>.
/// </summary>
/// <remarks>
/// The client only ever sends 343 (claim) from the student's 师徒关系 page. Its state string is the
/// player's level when the previous claim happened (1 while the pair has not claimed yet), and
/// <c>RefereeUtil.GetNextRewardLevel</c> previews the highest rung the current level has reached.
/// The server mirrors that reading: a claim pays every rung the level has reached and the state has
/// not covered yet, then moves the state to the current level.
/// </remarks>
internal static class TutorData
{
    internal sealed record Rung(int Lv, int TutorMail, int TutorGift, int RecruitMail, int RecruitGift);

    private static readonly JsonDocument Document = Load();
    private static readonly List<Rung> Rows = Document.RootElement.GetProperty("rows").EnumerateArray()
        .Select(row => new Rung(
            row.GetProperty("lv").GetInt32(),
            row.GetProperty("tutor_mail").GetInt32(),
            row.GetProperty("tutor_gift").GetInt32(),
            row.GetProperty("recruit_mail").GetInt32(),
            row.GetProperty("recruit_gift").GetInt32()))
        .OrderBy(rung => rung.Lv)
        .ToList();
    private static readonly JsonElement GiftsRoot = Document.RootElement.GetProperty("gifts");

    public static IReadOnlyList<Rung> Ladder => Rows;

    /// <summary>Every rung a claim pays: reached by <paramref name="playerLevel"/> and not yet covered by <paramref name="state"/>.</summary>
    public static IReadOnlyList<Rung> Claimable(int playerLevel, int state) =>
        Rows.Where(rung => rung.Lv <= playerLevel && rung.Lv > state).ToList();

    public static bool HasGift(int id) => GiftsRoot.TryGetProperty(Key(id), out _);

    public static JsonElement Gift(int id) => GiftsRoot.GetProperty(Key(id));

    private static string Key(int id) => id.ToString(CultureInfo.InvariantCulture);

    private static JsonDocument Load()
    {
        var assembly = typeof(TutorData).Assembly;
        using var stream = assembly.GetManifestResourceStream("StarTrack.Server.Game.Data.tutor-rewards.json")
            ?? throw new InvalidOperationException("Tutor reward data is missing.");
        return JsonDocument.Parse(stream);
    }
}