using System.Text.Json;
using StarTrack.Server.Game;

namespace StarTrack.Server.Tool;

/// <summary>
/// <c>/tool/drops</c>: the operator's drop-chance page.
///
/// Every repeatable battle reward list the server can pay -- 战斗训练, 资源探索, 大乱斗/连续接战 --
/// is listed with its items and the chance each one currently rolls at. Saves go through
/// <see cref="DropRates"/> into <c>work/drop-rates.json</c>; the field service never calls this page.
/// </summary>
public static class DropToolEndpoints
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    public sealed class RateRequest
    {
        public string Key { get; set; } = "";
        public int Item { get; set; }
        public int Chance { get; set; }
        public string Source { get; set; } = "tool";
    }

    public sealed class RatesRequest
    {
        public string Key { get; set; } = "";
        public Dictionary<int, int> Rates { get; set; } = new();
        public string Source { get; set; } = "tool";
    }

    public sealed class ItemRequest
    {
        public int Item { get; set; }
        public int Chance { get; set; }
        public string Source { get; set; } = "tool";
    }

    private sealed record EntryView(
        int Type, int Id, string Name, int Amount, int Chance, string Source,
        string Category, double Expected);

    private sealed record StageView(
        string Key, int Id, string Name, string Book, string Chapter, int Difficulty,
        int Ap, int RewardExp, double ExpectedItems, double ExpectedSlots, double ExpectedGear,
        IReadOnlyList<EntryView> Entries);

    private sealed record ModeView(string Id, string Name, IReadOnlyList<StageView> Stages);

    public static IEndpointRouteBuilder MapStarTrackDropTool(
        this IEndpointRouteBuilder endpoints, IConfiguration configuration, string contentRoot,
        ILogger logger)
    {
        var toolRoot = Resolve(configuration["Drops:ToolRoot"], contentRoot);

        endpoints.MapGet("/tool/drops", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return ServeFile(toolRoot, "index.html");
        });

        endpoints.MapGet("/tool/drops/static/{**path}", (string? path) =>
            ServeFile(toolRoot, path ?? "index.html"));

        endpoints.MapGet("/tool/drops/api/state", () => Results.Json(BuildState(), Json));

        endpoints.MapPost("/tool/drops/api/rate", (RateRequest request) =>
        {
            try
            {
                DropRates.Save(request.Key, request.Item, request.Chance, request.Source);
                return Results.Json(new { ok = true }, Json);
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/drops/api/rates", (RatesRequest request) =>
        {
            try
            {
                DropRates.SaveMany(request.Key, request.Rates, request.Source);
                return Results.Json(new { ok = true }, Json);
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/drops/api/item", (ItemRequest request) =>
        {
            try
            {
                DropRates.SaveItem(request.Item, request.Chance, request.Source);
                return Results.Json(new { ok = true }, Json);
            }
            catch (InvalidOperationException error)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapDelete("/tool/drops/api/rate", (string key, int item) =>
            Results.Json(new { ok = true, removed = DropRates.Clear(key, item) }, Json));

        endpoints.MapDelete("/tool/drops/api/item", (int item) =>
            Results.Json(new { ok = true, removed = DropRates.ClearItem(item) }, Json));

        endpoints.MapDelete("/tool/drops/api/key", (string key) =>
            Results.Json(new { ok = true, removed = DropRates.ClearKey(key) }, Json));

        endpoints.MapPost("/tool/drops/api/reset", () =>
        {
            DropRates.Reset();
            return Results.Json(new { ok = true }, Json);
        });

        logger.LogInformation("drop tool at /tool/drops");
        return endpoints;
    }

    internal static object BuildState()
    {
        var modes = new List<ModeView>
        {
            new("training", "战斗训练", BuildTraining()),
            new("exploration", "资源探索", BuildExploration()),
            new("activity", "活动关卡", BuildActivity()),
        };
        return new
        {
            meta = new
            {
                overlay = DropRates.OverlayPath,
                last_error = DropRates.LastError ?? "",
                source = DropRates.OverlaySource,
                updated_at = DropRates.OverlayUpdatedAt,
                default_source = DropRates.DefaultSource,
            },
            items = DropRates.AllItems.Select(item => new
            {
                id = item.Id,
                name = item.Name,
                @class = item.Class,
                subtype = item.Subtype,
                category = item.Category,
                chance = item.Chance,
                source = item.Source,
                default_chance = item.DefaultChance,
                default_source = item.DefaultSource,
            }),
            modes,
        };
    }

    private static IReadOnlyList<StageView> BuildTraining()
    {
        var stages = new List<StageView>();
        foreach (var (stageId, row) in EarlyMainlineData.Training.OrderBy(pair => pair.Key))
        {
            if (!TryGift(row, out var giftId)) continue;
            var key = $"stage:{stageId}";
            var entries = GiftEntries(key, giftId);
            if (entries.Count == 0) continue;
            var name = DropRates.StageName(stageId);
            if (name.Length == 0) name = row.OptionalText("name");
            if (name.Length == 0) name = $"训练 {stageId}";
            stages.Add(Stage(stageId, key, name, row, entries));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildExploration()
    {
        var stages = new List<StageView>();
        foreach (var (stageId, row) in EarlyMainlineData.ExplorationStages.OrderBy(pair => pair.Key))
        {
            if (!TryGift(row, out var giftId)) continue;
            var key = $"stage:{stageId}";
            var entries = GiftEntries(key, giftId);
            if (entries.Count == 0) continue;
            var name = DropRates.StageName(stageId);
            if (name.Length == 0) name = $"探索 {stageId}";
            stages.Add(Stage(stageId, key, name, row, entries));
        }
        return stages;
    }

    private static IReadOnlyList<StageView> BuildActivity()
    {
        var stages = new List<StageView>();
        foreach (var stage in ActivityTables.ById.Values.OrderBy(stage => stage.id))
        {
            var entries = stage.rush_gift
                .Where(entry => entry.type == 2 && entry.amount > 0)
                .Select(entry => Entry($"activity:{stage.id}", entry.id, entry.amount))
                .Where(entry => entry is not null)
                .Select(entry => entry!)
                .ToList();
            if (entries.Count == 0) continue;
            stages.Add(new StageView(
                $"activity:{stage.id}", stage.id, stage.name, ActivityBook(stage),
                stage.chapter > 0 ? stage.chapter.ToString() : "",
                0, stage.ap, stage.reward_exp,
                Round(entries.Sum(entry => entry.Expected)),
                Round(SlotExpectation(entries)),
                Round(entries.Where(entry => entry.Category == "gear_box").Sum(entry => entry.Expected)),
                entries));
        }
        return stages;
    }

    private static StageView Stage(int stageId, string key, string name, JsonElement row,
        IReadOnlyList<EntryView> entries)
    {
        var book = DropRates.BookName(row.Number("book_str"));
        if (book.Length == 0) book = row.OptionalText("chapter_name");
        var chapter = DropRates.ChapterName(row.Number("chapter_str"));
        if (chapter.Length == 0) chapter = row.OptionalText("chapter_name");
        return new StageView(
            key, stageId, name, book, chapter, row.Number("difficulty"),
            row.Number("ap"), row.Number("reward_exp"),
            Round(entries.Sum(entry => entry.Expected)),
            Round(SlotExpectation(entries)),
            Round(entries.Where(entry => entry.Category == "gear_box").Sum(entry => entry.Expected)),
            entries);
    }

    private static bool TryGift(JsonElement row, out int giftId)
    {
        giftId = row.Number("rush_gift");
        return giftId != 0 && EarlyMainlineData.HasGift(giftId);
    }

    private static IReadOnlyList<EntryView> GiftEntries(string key, int giftId)
    {
        var entries = new List<EntryView>();
        foreach (var entry in EarlyMainlineData.Gifts(giftId).EnumerateArray())
        {
            if (entry.Number("type") != 2) continue;
            var amount = entry.Number("amount");
            if (amount <= 0) continue;
            if (Entry(key, entry.Number("id"), amount) is { } view) entries.Add(view);
        }
        return entries;
    }

    private static EntryView? Entry(string key, int itemId, int amount)
    {
        var item = DropRates.Item(itemId);
        var resolution = DropRates.Resolve(key, 2, itemId);
        return new EntryView(2, itemId, item?.Name ?? $"item {itemId}", amount,
            resolution.Chance, resolution.Source, item?.Category ?? "unknown",
            Round(amount * resolution.Chance / 100.0));
    }

    /// <summary>
    /// Expected distinct bag slots this list consumes: identical ids stack, so each id contributes
    /// the probability that at least one of its entries lands.
    /// </summary>
    private static double SlotExpectation(IReadOnlyList<EntryView> entries) =>
        entries.GroupBy(entry => entry.Id)
            .Sum(group => 1.0 - group.Aggregate(1.0,
                (miss, entry) => miss * (1.0 - entry.Chance / 100.0)));

    private static string ActivityBook(ActivityTables.Stage stage) =>
        stage.book == 19004 ? "连续接战" : "大乱斗";

    private static double Round(double value) =>
        Math.Round(value, 3, MidpointRounding.AwayFromZero);

    private static IResult ServeFile(string root, string relative)
    {
        if (string.IsNullOrWhiteSpace(root)) return Results.NotFound();
        var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(prefix, relative.Replace('/', Path.DirectorySeparatorChar)));
        if (!path.StartsWith(prefix, StringComparison.Ordinal) || !File.Exists(path))
            return Results.NotFound();
        return Results.File(path, ContentType(path));
    }

    private static string ContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".html" => "text/html; charset=utf-8",
        ".css" => "text/css; charset=utf-8",
        ".js" => "application/javascript; charset=utf-8",
        ".json" => "application/json; charset=utf-8",
        _ => "application/octet-stream",
    };

    private static string Resolve(string? configured, string contentRoot) =>
        string.IsNullOrWhiteSpace(configured)
            ? ""
            : Path.GetFullPath(Path.Combine(contentRoot, configured));
}
