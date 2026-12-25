using System.Text.Json;
using StarTrack.Server.Game;

namespace StarTrack.Server.Tool;

/// <summary>
/// <c>/tool/dungeon</c>: the operator's dungeon page. The 26 sections are listed with their floor
/// list (order = play order, last = boss room), per-floor enemy levels, mob/salvage/box counts; the
/// 143 shipped layouts and their nodes; the mob-group rosters; the break-box catalog and the three
/// difficulty pools. Saves go through <see cref="DungeonConfig"/> into <c>work/dungeon-config.json</c>
/// (hot, no rebuild); the field service never calls this page.
/// </summary>
public static class DungeonToolEndpoints
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    public sealed class SectionRequest
    {
        public int Section { get; set; }
        public List<string>? Floors { get; set; }
        public List<int>? Levels { get; set; }
    }

    public sealed class FloorNodeRequest
    {
        public string Uid { get; set; } = "";
        public int Sid { get; set; }
        public int Kind { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Dir { get; set; }
        public string Param { get; set; } = "";
    }

    public sealed class FloorRequest
    {
        public string Name { get; set; } = "";
        public string Born { get; set; } = "";
        public List<FloorNodeRequest> Nodes { get; set; } = [];
    }

    public sealed class RosterRequest
    {
        public int Sid { get; set; }
        public List<int> Roles { get; set; } = [];
    }

    public sealed class BreakBoxRequest
    {
        public int Difficulty { get; set; }
        public List<DungeonConfig.BreakBoxEntry> Entries { get; set; } = [];
    }

    public sealed class NameRequest
    {
        public string Name { get; set; } = "";
    }

    public sealed class DifficultyRequest
    {
        public int Difficulty { get; set; }
    }

    public static IEndpointRouteBuilder MapStarTrackDungeonTool(
        this IEndpointRouteBuilder endpoints, IConfiguration configuration, string contentRoot,
        ILogger logger)
    {
        var toolRoot = Resolve(configuration["Dungeon:ToolRoot"], contentRoot);

        endpoints.MapGet("/tool/dungeon", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return ServeFile(toolRoot, "index.html");
        });

        endpoints.MapGet("/tool/dungeon/static/{**path}", (string? path) =>
            ServeFile(toolRoot, path ?? "index.html"));

        endpoints.MapGet("/tool/dungeon/api/state", () => Results.Json(BuildState(), Json));

        endpoints.MapPost("/tool/dungeon/api/section", (SectionRequest request) =>
        {
            try
            {
                DungeonConfig.SaveSection(request.Section, request.Floors, request.Levels);
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/floor", (FloorRequest request) =>
        {
            try
            {
                DungeonConfig.SaveFloor(request.Name, request.Born ?? "",
                    request.Nodes.Select(node => new DungeonConfig.NodeOverride
                    {
                        uid = node.Uid,
                        sid = node.Sid,
                        kind = node.Kind,
                        x = node.X,
                        y = node.Y,
                        dir = node.Dir,
                        param = node.Param ?? "",
                    }).ToList());
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/floor/reset", (NameRequest request) =>
        {
            try
            {
                DungeonConfig.ResetFloor(request.Name);
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/roster", (RosterRequest request) =>
        {
            try
            {
                DungeonConfig.SaveRoster(request.Sid, request.Roles);
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/breakbox", (BreakBoxRequest request) =>
        {
            try
            {
                DungeonConfig.SaveBreakBoxes(request.Difficulty, request.Entries);
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/breakbox/reset", (DifficultyRequest request) =>
        {
            try
            {
                DungeonConfig.SaveBreakBoxes(request.Difficulty, []);
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        endpoints.MapPost("/tool/dungeon/api/reset", () =>
        {
            try
            {
                DungeonConfig.ResetAll();
                return Results.Json(new { ok = true }, Json);
            }
            catch (Exception error) when (error is InvalidOperationException or IOException)
            {
                return Results.BadRequest(new { error = error.Message });
            }
        });

        logger.LogInformation("dungeon tool at /tool/dungeon");
        return endpoints;
    }

    internal static object BuildState()
    {
        var sections = DungeonTables.Sections.Select(section =>
        {
            var difficulty = Math.Max(1, section.difficulty);
            var floors = DungeonFloors.OfSection(section.id);
            var embedded = DungeonFloors.EmbeddedFloorsOfSection(section.id);
            return new
            {
                id = section.id,
                name = section.name,
                difficulty,
                ap = section.ap,
                floors = floors.Select((floor, index) => new
                {
                    name = floor.Name,
                    level = DungeonConfig.LevelOf(section.id, index, floors.Count, difficulty),
                    formula_level = DungeonConfig.FormulaLevel(index, floors.Count, difficulty),
                    mobs = floor.OfKind(1).Count(),
                    salvage = floor.OfKind(2).Count(),
                    boxes = floor.OfKind(6).Count(),
                    anchors = floor.OfKind(DungeonFloors.DynamicAnchorKind).Count(),
                }),
                embedded_floors = embedded.Select(floor => floor.Name),
                floors_overridden = DungeonConfig.FloorsOfSection(section.id) is not null,
                levels = DungeonConfig.LevelsOfSection(section.id),
                levels_overridden = DungeonConfig.LevelsOfSection(section.id) is not null,
            };
        }).ToList();

        var floors = DungeonFloors.EmbeddedFloorNames.Select(name =>
        {
            var current = DungeonFloors.ByName(name)!;
            var embedded = DungeonFloors.EmbeddedFloor(name)!;
            return new
            {
                name,
                overridden = DungeonConfig.FloorOf(name) is not null,
                born = current.Born,
                embedded_born = embedded.Born,
                nodes = current.Nodes.Select(NodeView),
                embedded_nodes = embedded.Nodes.Select(NodeView),
            };
        }).ToList();

        var rosterIds = DungeonFloors.EmbeddedRosterIds
            .Concat(DungeonConfig.OverlayRosterIds)
            .Distinct()
            .OrderBy(id => id)
            .ToList();
        var rosters = rosterIds.Select(sid => new
        {
            sid,
            roles = DungeonFloors.RosterOf(sid),
            embedded_roles = DungeonFloors.EmbeddedRoster(sid),
            overridden = DungeonConfig.RosterOf(sid) is not null,
        }).ToList();

        var boxes = DungeonConfig.Boxes.Select(box => new
        {
            id = box.id,
            name = box.name,
            break_type = box.breakType,
            slots = box.slots.Select(slot => new
            {
                type = slot.type,
                id = slot.id,
                name = SlotName(slot.type, slot.id),
                amount = slot.amount,
            }),
        }).ToList();

        var difficulties = new SortedSet<int> { 1, 2, 3 };
        foreach (var key in DungeonConfig.BreakBoxPoolDifficulties) difficulties.Add(key);
        var breakBoxes = difficulties.Select(difficulty => new
        {
            difficulty,
            overridden = DungeonConfig.BreakBoxOverride(difficulty) is not null,
            entries = DungeonConfig.BreakBoxPool(difficulty).Select(entry => new
            {
                gift = entry.gift,
                weight = entry.weight,
                label = entry.gift == 0
                    ? "空箱（无掉落，无飘字）"
                    : DungeonConfig.BoxOf(entry.gift)?.name ?? $"未知礼盒 {entry.gift}",
            }),
            default_entries = DungeonConfig.DefaultPool(difficulty).Select(entry => new
            {
                gift = entry.gift,
                weight = entry.weight,
                label = entry.gift == 0
                    ? "空箱（无掉落，无飘字）"
                    : DungeonConfig.BoxOf(entry.gift)?.name ?? $"未知礼盒 {entry.gift}",
            }),
        }).ToList();

        return new
        {
            meta = new
            {
                overlay = DungeonConfig.OverlayPath,
                last_error = DungeonConfig.LastError ?? "",
                source = DungeonConfig.OverlaySource,
                updated_at = DungeonConfig.OverlayUpdatedAt,
            },
            sections,
            floors,
            rosters,
            boxes,
            break_boxes = breakBoxes,
            floor_names = DungeonFloors.EmbeddedFloorNames,
        };
    }

    private static object NodeView(DungeonFloors.FloorNode node) => new
    {
        uid = node.Uid,
        sid = node.Sid,
        kind = node.Kind,
        x = node.X,
        y = node.Y,
        dir = node.Dir,
        param = node.Param,
    };

    private static string SlotName(int type, int id) => type switch
    {
        1 when id == 16 => "米拉",
        2 => DropRates.Item(id)?.Name ?? $"道具 {id}",
        3 => $"角色 {id}",
        _ => $"货币 {id}",
    };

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