using StarTrack.Server.Game;

namespace StarTrack.Server.Tool;

/// <summary>
/// <c>/tool/gacha</c>: the operator's read-only view of the official replay schedule.
///
/// It answers two questions before a replay is switched on: which phase the virtual clock is in,
/// and which box rows that phase would list once the quest gate, the box's own window and the
/// staffed-group rule are applied. The page never writes; enabling replay is still a one-line edit
/// of <c>gacha-schedule.json</c> (replay.enabled + anchor_utc), because a write endpoint would need
/// an account and a persistence story this tool does not have.
/// </summary>
public static class GachaToolEndpoints
{
    public static IEndpointRouteBuilder MapStarTrackGachaTool(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/tool/gacha", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return Results.Text(GachaToolPage.Html, "text/html; charset=utf-8");
        });

        endpoints.MapGet("/tool/gacha.json", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            var schedule = GachaSchedule.Current;
            var now = DateTime.UtcNow;
            var active = schedule.ActivePhase(now);
            var boxes = GachaTables.Boxes
                .Select(box => BoxView(box, now))
                .ToArray();

            return Results.Json(new
            {
                now,
                scheduleNow = schedule.ScheduleNow(now),
                enabled = schedule.Enabled,
                anchorUtc = schedule.Settings.AnchorUtc,
                start = schedule.Settings.Start,
                active = active?.Id,
                activeName = active?.Name,
                activeBoxes = active is null
                    ? []
                    : active.Boxes
                        .Select(GachaTables.BoxFor)
                        .Where(box => box is not null)
                        .Select(box => BoxView(box!, now))
                        .ToArray(),
                phases = schedule.Phases.Select(phase => new
                {
                    id = phase.Id,
                    name = phase.Name,
                    start = phase.Start,
                    end = phase.End,
                    boxes = phase.Boxes,
                    active = phase.Id == active?.Id,
                }).ToArray(),
                boxes,
            });
        });

        return endpoints;
    }

    private static object BoxView(GachaTables.Box box, DateTime now)
    {
        var method = GachaTables.MethodFor(box.gacha_method)
                     ?? GachaTables.MethodFor(box.gacha_method2);
        var daily = GachaTables.MethodFor(box.daily_gacha_method);
        var batch = GachaRules.BatchBonusFor(box.id);
        var floor = GachaTables.GuaranteeRolesOf(box);
        return new
        {
            id = box.id,
            order = box.order,
            gachaType = box.gacha_type,
            start = box.start_time,
            end = box.end_time,
            dateTz = box.date_tz,
            limited = box.IsLimited,
            boxLimited = box.box_limited,
            lastOne = box.last_one,
            unlockQuest = box.unlock_quest,
            clientOpen = box.IsOpenAt(now),
            serverOpen = GachaTables.IsOpen(box, now),
            floor = floor.Count > 0,
            floorRarities = floor.Select(role => role.Rarity).Distinct().OrderBy(rarity => rarity).ToArray(),
            threeStarLetter = method is not null &&
                               GachaRules.ThreeStarLetterFor(box.id, method, 10),
            methodB = method?.limited_group_b ?? 0,
            daily = daily is null
                ? null
                : new
                {
                    method = daily.id,
                    priceType = daily.price_type,
                    price = daily.price_a,
                    number = daily.number_a,
                },
            dailyBlockedByProgress = daily is not null && box.progress_price != 0,
            batchBonus = batch is null
                ? null
                : new { item = batch.Item, currency = batch.Currency, role = batch.Role },
        };
    }
}
