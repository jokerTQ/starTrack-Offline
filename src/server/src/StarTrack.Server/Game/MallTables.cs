using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 商城 goods table -- and the reason this server, not the client, decides what is for sale.
///
/// <c>MallData.SetData</c> clears its page dictionary and refills it only from the <c>goods_dic</c>
/// the sync frame carries (Game.Mall/MallData.cs:16-45), so a row the frame leaves out is not sold
/// out or greyed: it is nowhere. Every other panel in this game draws its own catalogue from the
/// client's design tables and argues with the server about counts; the mall argues about existence.
/// That is also what makes the frame's first string load-bearing for login -- <c>SyncUtil</c> step
/// 143 blocks on it, and a payload the deserialiser rejects leaves the waiter hanging with no event
/// 1 to wake it (Game.Player.Mall/PlayerMall.cs:230-237).
///
/// The row's own columns still matter, because the client renders them off <c>RTDesignUtil.MallForm</c>
/// after looking the id up: the price label, the stock number and the deadline all come from the
/// design row, while the count is the only stock figure the server gets to state. So the two halves
/// have to agree or the panel lies about what a click will cost.
///
/// <see cref="Goods.BlockedOn"/> is the honest half of the export. Four things stop a row from being
/// sellable here and none is a judgement call: real money needs the Bili/Mars SDK the client gates the
/// request on, a type-4 giftbox entry is a drop table nothing here models, and <c>trigger_id</c> /
/// <c>bonus_mail_id</c> are effects the original server ran that have no counterpart -- selling those
/// rows would take the coin and deliver only the box.
/// </summary>
public static class MallTables
{
    /// <summary>One purchasable row, columns named as the design table names them.</summary>
    public sealed class Goods
    {
        public int id { get; init; }
        public int tab { get; init; }
        public int sort { get; init; }
        public int timesLimited { get; init; }
        public int resetType { get; init; }
        public int currencyType { get; init; }
        public int price { get; init; }
        public int goodsBox { get; init; }
        public int bonusMailId { get; init; }
        public string registrationId { get; init; } = "";
        public int triggerId { get; init; }
        public int? start { get; init; }
        public int? end { get; init; }
        public List<Entry> contents { get; init; } = [];
        public List<string> blockedOn { get; init; } = [];

        public int Id => id;

        /// <summary>The <c>MallPageType</c> the client files the row under.</summary>
        public int Tab => tab;

        /// <summary>Order within the tab; <c>GoodsData</c> sorts its own list off it.</summary>
        public int Sort => sort;

        /// <summary>The wallet the client names beside this price -- BC is 游击士币, which is Cash.</summary>
        public int CurrencyType => currencyType;

        /// <summary>What one click costs, read by the client off its own row as well as off this frame.</summary>
        public int Price => price;

        /// <summary>
        /// The purchase cap, and the reason 0 is not a zero stock: <c>UIMallItem.SetAmount</c> takes
        /// the non-zero branch for a countdown of remaining buys and the other branch for its 不限
        /// label, so 0 means uncapped and only a positive number caps.
        /// </summary>
        public int TimesLimited => timesLimited;

        /// <summary>The box one purchase pays out of.</summary>
        public int GoodsBox => goodsBox;

        /// <summary>Wall-clock epoch the row starts selling, or null when the row has no start.</summary>
        public int? Start => start;

        /// <summary>Wall-clock epoch the row stops selling, or null when it never closes.</summary>
        public int? End => end;

        public IReadOnlyList<Entry> Contents => contents;

        /// <summary>Why this server cannot sell the row; empty means it can.</summary>
        public bool IsSellable => blockedOn.Count == 0;

        /// <summary>
        /// The row's own window, against the server's wall clock -- the same +8 frame the
        /// <c>yyyyMMddHHmm</c> columns were read in. Nothing on the client tests this:
        /// <c>IsAvailable</c> is set once at parse time, so the deadline label is the only thing the
        /// stale date does, and keeping the row out of the sync is what actually stops the sale.
        /// </summary>
        public bool IsOpen(int epoch) =>
            (start is null || start <= epoch) && (end is null || epoch < end);

        /// <summary>Whether one more purchase fits, which is where 0-as-uncapped does its work.</summary>
        public bool HasStock(int bought) => timesLimited == 0 || bought < timesLimited;
    }

    /// <summary>One giftbox entry the purchase delivers: 1 currency, 2 item, 3 role.</summary>
    public sealed class Entry
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }

        public int Type => type;
        public int Id => id;
        public int Amount => amount;
    }

    private sealed class Document
    {
        public List<string> sources { get; init; } = [];
        public List<Goods> rows { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<int, Goods> ById =
        Files.rows.ToDictionary(row => row.Id);

    public static IReadOnlyList<Goods> Rows => Files.rows;

    public static Goods? RowFor(int id) => ById.GetValueOrDefault(id);

    /// <summary>
    /// Everything the sync frame may name: sellable and inside its window. Both halves are the
    /// server's own test, so a row cannot reach the panel by a route the server would then refuse.
    /// </summary>
    public static IReadOnlyList<Goods> Listed(int epoch) =>
        Files.rows.Where(row => row.IsSellable && row.IsOpen(epoch)).OrderBy(row => row.Tab)
            .ThenBy(row => row.Sort).ThenBy(row => row.Id).ToList();

    private static Document Load()
    {
        using var stream = typeof(MallTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.mall.json")
            ?? throw new InvalidOperationException("mall.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("mall.json is empty");
    }
}
