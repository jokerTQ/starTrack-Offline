using System.Text.Json;

namespace StarTrack.Server.Game;

/// <summary>
/// The 远征准备室 catalogue: the 228 duration rows, the section map the time popup walks, and the
/// itemdrop pools the report's "possible" row draws from.
///
/// The client keeps only the rows the server permits: <c>PlayerExpedition.PermitList</c> is replaced
/// wholesale by <c>allList</c>, and the stage page draws one row per section. The permit gate is
/// this project's own rule -- an S rank in any non-training dungeon section of a difficulty tier
/// unlocks that tier's expedition sections (see <c>GameSession.ExpeditionTierPermitted</c>); the
/// caller passes it into <see cref="PermittedRowsByWorld"/>.
/// </summary>
public static class ExpeditionTables
{
    public sealed class GuaranteedItem
    {
        public int id { get; init; }
        public int count { get; init; }
        public int limit { get; init; }
    }

    public sealed class ExpeditionRow
    {
        public int id { get; init; }
        public int worldId { get; init; }
        public int sectionId { get; init; }
        public int nameId { get; init; }
        public int sectionLv { get; init; }
        public int lockCabinLv { get; init; }
        public int costTime { get; init; }
        public int costMira { get; init; }
        public int miraLuck { get; init; }
        public int costItem { get; init; }
        public int itemCount { get; init; }
        public int itemLuck { get; init; }
        public int lockMode { get; init; }
        public int exp { get; init; }
        public List<GuaranteedItem> guaranteed { get; init; } = [];
        public int dropId { get; init; }

        public int Id => id;
        public int DurationSeconds => costTime * 60;
    }

    public sealed class DropSlot
    {
        public int type { get; init; }
        public int id { get; init; }
        public int amount { get; init; }
    }

    public sealed class DropPool
    {
        public List<DropSlot> slots { get; init; } = [];
    }

    private sealed class Document
    {
        public List<ExpeditionRow> expeditions { get; init; } = [];
        public Dictionary<string, List<int>> sections { get; init; } = [];
        public Dictionary<string, DropPool> itemDrops { get; init; } = [];
    }

    private static readonly Document Files = Load();

    private static readonly Dictionary<int, ExpeditionRow> RowsById =
        Files.expeditions.ToDictionary(row => row.Id);

    private static readonly Dictionary<int, List<int>> SectionRows =
        Files.sections.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);

    private static readonly Dictionary<int, DropPool> PoolsById =
        Files.itemDrops.ToDictionary(pair => int.Parse(pair.Key), pair => pair.Value);

    public static ExpeditionRow? RowFor(int id) => RowsById.GetValueOrDefault(id);

    public static IEnumerable<ExpeditionRow> Rows => Files.expeditions;

    /// <summary>
    /// Difficulty tier of an expedition section (1 普通 / 2 困難 / 3 悪夢). The export has no tier
    /// column, but the 57 sections, sorted by id, come in 普通/困難/悪夢 triples (19 areas × 3), so
    /// position % 3 + 1 is the tier. See <see cref="GameSession.Expedition"/> for how the tier gates
    /// the permit list.
    /// </summary>
    public static int TierOf(int sectionId) => TierBySection.GetValueOrDefault(sectionId);

    private static readonly Dictionary<int, int> TierBySection = SectionRows.Keys
        .Order()
        .Select((id, index) => (id, tier: index % 3 + 1))
        .ToDictionary(pair => pair.id, pair => pair.tier);

    /// <summary>
    /// One row per section, grouped by world, filtered by the ship rank the stage panel itself
    /// checks and — when <paramref name="tierAllowed"/> is given — by the caller's difficulty-tier
    /// gate (the 远征 permit's dungeon S-rank rule). The row is the section's first duration, the
    /// same one <c>PlayerExpedition.UpdatePermitData</c> adds to its permit list.
    /// </summary>
    public static Dictionary<int, List<int>> PermittedRowsByWorld(
        int shipRank, Func<int, bool>? tierAllowed = null)
    {
        var result = new Dictionary<int, List<int>>();
        foreach (var (sectionId, ids) in SectionRows.OrderBy(pair => pair.Key))
        {
            if (tierAllowed is not null && !tierAllowed(TierOf(sectionId))) continue;
            var row = ids.Select(RowFor).FirstOrDefault(candidate =>
                candidate is not null && candidate.lockCabinLv <= shipRank);
            if (row is null) continue;
            if (!result.TryGetValue(row.worldId, out var rows))
                result[row.worldId] = rows = [];
            rows.Add(row.Id);
        }
        return result;
    }

    /// <summary>
    /// The expedition report's "possible" list. Each item slot is an independent chance at
    /// <paramref name="ratePercent"/>; a 大成功 doubles every amount. The reference's
    /// <c>airship_exped._drop_entries</c> filters type 2 and ignores section-4 references here, unlike
    /// the identify draw which picks one uniform slot.
    /// </summary>
    public static IReadOnlyList<(int Id, int Amount)> RollDrops(
        int dropId, int ratePercent, int multiplier, Random random)
    {
        if (ratePercent <= 0 || !PoolsById.TryGetValue(dropId, out var pool))
            return [];
        var result = new List<(int, int)>();
        foreach (var slot in pool.slots)
        {
            if (slot.type != 2 || slot.id <= 0 || slot.amount <= 0) continue;
            if (ratePercent < 100 && random.NextDouble() * 100 >= ratePercent) continue;
            result.Add((slot.id, slot.amount * Math.Max(1, multiplier)));
        }
        return result;
    }

    private static Document Load()
    {
        using var stream = typeof(ExpeditionTables).Assembly.GetManifestResourceStream(
            "StarTrack.Server.Game.Data.expedition.json")
            ?? throw new InvalidOperationException("expedition.json is not embedded");
        return JsonSerializer.Deserialize<Document>(stream)
            ?? throw new InvalidOperationException("expedition.json is empty");
    }
}
