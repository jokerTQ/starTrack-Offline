using System.Text.Json;
using Microsoft.Extensions.Primitives;
using StarTrack.Server.WebApi;

namespace StarTrack.Server;

public static class WebApiEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Keys are emitted literally: <c>Game.WebApi.WebApiRequest</c> looks them up by exact name,
    /// and <c>json/weburl/set_id/version_check/BILIUO_CHANEL_ID</c> are not camelCase-able.
    /// </summary>
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.General);

    /// <summary>
    /// Serves every Game-module web API on one catch-all route. The client builds its URLs as
    /// <c>{webUrl}/{modulePath}</c> from a baked module path we do not control and routes by the
    /// <c>id</c> query parameter, so the path is deliberately ignored.
    /// </summary>
    public static IEndpointRouteBuilder MapStarTrackWebApi(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapMethods("{*path}", ["GET", "POST"], HandleAsync);
        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        HttpContext context, WebApiHandler handler, CancellationToken ct)
    {
        var request = context.Request;
        var query = request.Query;
        IFormCollection? form = null;

        // The client retries with a WWWForm when the GET list is exhausted.
        if (string.Equals(request.Method, "POST", StringComparison.OrdinalIgnoreCase))
        {
            form = await request.ReadFormAsync(ct);
        }

        var idRaw = Pick(query, form, "id");
        if (!int.TryParse(idRaw, out var apiId))
        {
            return Json(WebApiHandler.Unavailable);
        }

        var reply = handler.Handle(apiId, Pick(query, form, "data"), request.Host.Host, request.Host.Value);
        return Json(reply);
    }

    private static string? Pick(IQueryCollection query, IFormCollection? form, string key)
    {
        var value = query[key];
        if (!StringValues.IsNullOrEmpty(value))
        {
            return value.ToString();
        }

        if (form is not null)
        {
            value = form[key];
            if (!StringValues.IsNullOrEmpty(value))
            {
                return value.ToString();
            }
        }

        return null;
    }

    private static IResult Json(object payload) =>
        Results.Text(JsonSerializer.Serialize(payload, SerializerOptions), "application/json");
}
