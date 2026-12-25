using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The shipped `role` table's consume context, CN layer merged over the base one, plus the one column
/// 解雇 pays out of.
///
/// Four RPCs ask the same question of a row -- may this character be spent here? -- and the client greys
/// each list out through RoleData.IsConsumable (RoleData.cs:1117-1120), which reads the four
/// RoleConsumeContextFlag bits folded from `role_consume_context` by the row's consumeContext column. So
/// this file answers all four: 解雇 checks disband (DisbandRule.cs:127) and the 训练 feed list checks
/// train (UIRoleList.cs:336). The export keeps one entry per row carrying any context at all, which in
/// this build is exactly the disband-flagged set (2838 of 7830 rows: contexts 1, 6 and 7, every other
/// context having no role rows) and asserts that equality -- so absence here means no flags anywhere, and
/// the refusal is absence rather than a price of zero: a character with no entry is one the client would
/// not let the player select in any of the four panels either.
///
/// The payout is the other column, and it is the same int EditDisband sums for its preview
/// (EditDisband.cs:299-308) through RoleData.cs:258. Both numbers reach the client before the answer does
/// because the panel's total and the 米拉 the reply reports are read from the design rows the account
/// already has -- a server that invented a price would have the label promise one sum and msg 7622 announce
/// another.
/// </summary>
public static class RoleConsumeTables
{
    /// <summary>RoleConsumeContextFlag names, in the bit order the export writes them.</summary>
    public const string Disband = "disband";
    public const string Advance = "advance";
    public const string Train = "train";
    public const string Instruct = "instruct";

    public sealed class Row
    {
        public int mira { get; init; }
        public int consume_context { get; init; }
    }

    private sealed class Document
    {
        public Dictionary<int, List<string>> contexts { get; init; } = [];
        public Dictionary<int, Row> roles { get; init; } = [];
    }

    private static readonly Document Table = Load();

    private static Dictionary<int, List<string>> Contexts => Table.contexts;

    private static Dictionary<int, Row> ByRole => Table.roles;

    /// <summary>The row if this character carries any consume context, otherwise null.</summary>
    public static Row? RowFor(int roleId) => ByRole.GetValueOrDefault(roleId);

    /// <summary>What the panel's own preview line adds for this character; 0 if it would not offer one.</summary>
    public static int MiraOf(int roleId) => RowFor(roleId)?.mira ?? 0;

    /// <summary>The one gate the 训练 feed list and 解雇 both read off the row: is this bit set.</summary>
    public static bool Consumable(int roleId, string flag) =>
        RowFor(roleId) is { } row && Contexts.GetValueOrDefault(row.consume_context, []).Contains(flag);

    /// <summary>
    /// The export's own floor. Every row the shipped tables flag dismissable carries a payout, so a
    /// character the panel offers for nothing would be retired for free -- the export refuses to write
    /// one and this refuses to read it.
    /// </summary>
    public static bool WorthDismissing(Row? row) => row is { mira: > 0 };

    private static Document Load()
    {
        using var stream = typeof(RoleConsumeTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.role-consume.json")
            ?? throw new InvalidOperationException("role-consume.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("role-consume.json is empty");
    }
}
