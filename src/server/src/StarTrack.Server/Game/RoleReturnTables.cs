using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The shipped `giftbox` block, the `cost` row and the role columns 归还 walks over, CN layer merged.
///
/// 归还 is the role panel's one cut whose price the client computes entirely locally: it walks five giftbox
/// families off the character it is about to lose and then sends 274 with a single uid and no numbers at all
/// (UIRoleReturn.cs:790-797), because 566 only carries a success int (PlayerRole.cs:695-704). So the server
/// has to reproduce the same ladder or it would pay a list the panel never showed. The walks themselves are
/// in GameSession.RoleReturn.cs; this class is the tables and the panel's own code constants underneath them.
///
/// Absence from `roles` is the refusal, and it is the panel's own two data gates folded into one set:
/// RoleReturnRule.cs:67-107 filters NonRegular, then Rarity under 5, then a negative ReturnType -- the last
/// being the 传说 characters the panel turns away with msg 100020038. Everything else the filter reads is
/// either the lock this server keeps (260) or a `behavior` it never syncs.
///
/// A giftbox id with no entry here is a row the table has but that pays nothing, and the client's own
/// AddDictGiftItem drops it with a LogError; both paths leave nothing in the reward list, so the export keeps
/// only the non-empty rows of the block (2567 of 19592) and the server reads absence as "adds no entry".
/// </summary>
public static class RoleReturnTables
{
    /// <summary>RewardReportItemType as the giftbox rows encode it (R_DesignGiftboxRow.cs:369-389).</summary>
    public const int CurrencyEntry = 1;
    public const int ItemEntry = 2;
    public const int RoleEntry = 3;

    public sealed class Row
    {
        public int rarity { get; init; }
        public int element { get; init; }
        public int orbment { get; init; }
        public int return_type { get; init; }

        /// <summary>`id % 100` -- the star ladder the level walk reads, kept so the id arithmetic stays here.</summary>
        public int star { get; init; }
    }

    private sealed class Cost
    {
        public int id { get; init; }

        /// <summary>[CurrType, CurrAmount] pairs, in the order CostHandler reads its eight slots.</summary>
        public int[][] currency { get; init; } = [];
    }

    private sealed class Document
    {
        public Cost cost { get; init; } = new();
        public Dictionary<string, int> weapon_gift_base { get; init; } = [];
        public Dictionary<string, int> armor_gift_base { get; init; } = [];
        public Dictionary<string, int[]> orbment_gift_base { get; init; } = [];
        public Dictionary<int, Row> roles { get; init; } = [];
        public Dictionary<int, int[][]> giftboxes { get; init; } = [];
    }

    private static readonly Document Table = Load();

    /// <summary>The character's design half of the walk, or null when the panel would not offer it.</summary>
    public static Row? RowFor(int roleId) => Table.roles.GetValueOrDefault(roleId);

    public static bool HasRow(int roleId) => Table.roles.ContainsKey(roleId);

    /// <summary>The [type, amount] pairs the panel prices the whole cut with (PlayerRole.cs:1519-1532).</summary>
    public static IReadOnlyList<int[]> CostOf => Table.cost.currency;

    /// <summary>ElementType as the panel's own dictionary holds it; 0 means the element has no gear family.</summary>
    public static int WeaponGiftBase(int element) =>
        Table.weapon_gift_base.GetValueOrDefault(element.ToString(), 0);

    public static int ArmorGiftBase(int element) =>
        Table.armor_gift_base.GetValueOrDefault(element.ToString(), 0);

    /// <summary>The [unlock, upgrade] bases of one 回路 link shape; null for a shape the switch does not know.</summary>
    public static int[]? OrbmentGiftBase(string? shape) =>
        shape is null ? null : Table.orbment_gift_base.GetValueOrDefault(shape);

    /// <summary>What one giftbox row pays -- already folded by (type, id) the way RewardUtil expands it.</summary>
    public static IReadOnlyList<int[]> EntriesOf(int giftId) =>
        Table.giftboxes.GetValueOrDefault(giftId, []);

    private static Document Load()
    {
        using var stream = typeof(RoleReturnTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.role-return.json")
            ?? throw new InvalidOperationException("role-return.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("role-return.json is empty");
    }
}
