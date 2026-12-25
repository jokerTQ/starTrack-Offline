using System.Globalization;
using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The exchange shop's design rows. The panel draws its tabs from the client's own copy of
/// R_DesignRoleShopRow, but it only draws the row ids the server returns from getValidIds, and it
/// asks the server to charge the exchange -- so the server has to price the same rows.
///
/// One row is one character: `item` x `count` buys one copy. When the soul item does not cover the
/// price, the tab's coupon item pays the rest (FreeCoupon.cs:45-74: tab 0 is SystemDefine 16, tab 1
/// is 15, and there is no coupon on tab 2). Both the rows and that mapping come from the export,
/// which takes the CNAN overlay over the base table and refuses a row the overlay dropped.
/// </summary>
public static class RoleShopTables
{
    public sealed class Row
    {
        public int id { get; init; }
        public int role { get; init; }
        public int item { get; init; }
        public int count { get; init; }
        public string available_from { get; init; } = "";
        public string available_to { get; init; } = "";
    }

    private sealed class Document
    {
        public Dictionary<int, int> coupons { get; init; } = [];
        public List<Row> rows { get; init; } = [];
    }

    private static readonly Document Files = Load();
    private static readonly Dictionary<int, Row> ByRole =
        Files.rows.ToDictionary(row => row.role);

    public static IReadOnlyList<Row> Rows => Files.rows;

    public static Row? RowForRole(int roleId) => ByRole.GetValueOrDefault(roleId);

    /// <summary>The server wall clock as yyyyMMddHHmm, the same form as the gacha box windows.</summary>
    public static string LocalNowKey() =>
        ServerClock.Now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);

    /// <summary>Start inclusive, end exclusive -- the same window test the client's gacha books use.</summary>
    public static bool IsAvailable(Row row, string nowKey) =>
        (string.IsNullOrEmpty(row.available_from) || string.CompareOrdinal(row.available_from, nowKey) <= 0) &&
        (string.IsNullOrEmpty(row.available_to) || string.CompareOrdinal(nowKey, row.available_to) < 0);

    /// <summary>The item that covers a shortfall on this tab, or 0 when the tab has no coupon.</summary>
    public static int CouponFor(int tab) => Files.coupons.GetValueOrDefault(tab);

    private static Document Load()
    {
        using var stream = typeof(RoleShopTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.role-shop.json")
            ?? throw new InvalidOperationException("role-shop.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("role-shop.json is empty");
    }
}
