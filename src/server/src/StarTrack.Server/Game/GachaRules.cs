using System.Text.Json;
using System.Text.Json.Serialization;

namespace StarTrack.Server.Game;

/// <summary>
/// The official ten-pull rules the shipped client tables cannot carry.
///
/// Two of them live in the rows: the 4★ floor is the <c>limited_section_regacha</c> section
/// <see cref="GachaTables.GuaranteeRolesOf"/> reads, and the 3★ letter is keyed by the price row's
/// <c>limited_group_b</c> (set on every BC/券 ten, clear on the 签筒/story/general rows). The third
/// is the per-banner batch gift the notices advertise -- 「十连抽送雪伦·克鲁格角色介绍信*20」,
/// 「十连送兑换纪念币*10」 and so on -- which has no row in gacha_box/gacha_method at 1.2.8. That
/// one, plus a rare override of the letter flag, comes from this small tracked file.
/// </summary>
public static class GachaRules
{
    /// <summary>The GachaGift shape PlayerGacha.HandleGacha deserializes from strargs[1]/[2].</summary>
    public sealed class Gift
    {
        [JsonPropertyName("currency")] public Dictionary<int, int> Currency { get; init; } = [];
        [JsonPropertyName("item")] public Dictionary<int, int> Item { get; init; } = [];
        [JsonPropertyName("role")] public Dictionary<int, int> Role { get; init; } = [];
        [JsonIgnore] public bool IsEmpty => Currency.Count == 0 && Item.Count == 0 && Role.Count == 0;
    }

    /// <summary>
    /// The direct price of one perfect ten-pull. The official CN route buys a 完美招募十连券 from
    /// mall 20102 for 98 RMB and spends that ticket; the local server replaces it with the same
    /// spending in 游击士币 (the 98 RMB pack's base 1960 BC) so no Bili/Mars SDK is involved.
    /// </summary>
    public sealed record PerfectPrice(int Currency, int Amount);

    private sealed class BoxRule
    {
        public bool? three_star_letter { get; init; }
        public Gift? batch_bonus { get; init; }
        public PerfectPrice? perfect_price { get; init; }
        public string? source { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, BoxRule> boxes { get; init; } = [];

        [JsonPropertyName("perfect_price")]
        public PerfectPrice? DefaultPerfectPrice { get; init; }
    }

    private static readonly Document Files = Load();

    /// <summary>
    /// Whether a ten on this box hands one 任意人介绍信 (item 1000) per 3★ drawn. The method flag is
    /// the shipped table's own split; a rules row may override it when a future notice says
    /// otherwise (the 90BOX rows carry the flag but no CN notice spells the letter out).
    /// </summary>
    public static bool ThreeStarLetterFor(int boxId, GachaTables.Method method, int pulls) =>
        pulls == 10 && (Files.boxes.GetValueOrDefault(boxId)?.three_star_letter
                        ?? method.limited_group_b != 0);

    /// <summary>The ten-pull batch gift the notice advertises, or null when the box has none.</summary>
    public static Gift? BatchBonusFor(int boxId) =>
        Files.boxes.GetValueOrDefault(boxId)?.batch_bonus;

    /// <summary>
    /// The direct perfect-ten price, or null to fall back to the box's gacha_method row. Every
    /// pregacha box (10101-10105) is the same 98 RMB ticket locally converted to 游击士币, so the
    /// top-level rule covers all of them unless a box overrides it.
    /// </summary>
    public static PerfectPrice? PerfectPriceFor(int boxId) =>
        Files.boxes.GetValueOrDefault(boxId)?.perfect_price ?? Files.DefaultPerfectPrice;

    private static Document Load()
    {
        using var stream = typeof(GachaRules).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.gacha-rules.json");
        if (stream is null) return new Document();
        return JsonSerializer.Deserialize<Document>(stream) ?? new Document();
    }
}
