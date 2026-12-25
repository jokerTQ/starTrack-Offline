using System.Text;

namespace StarTrack.Server.Pandora;

public static class PandoraEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps the Pandora tree the city map downloads when it builds its 地域活动 notice.
    ///
    /// Unlike the patch tree this answers from <see cref="PandoraTree.Documents"/> alone: nothing is
    /// read off disk, so a crafted path cannot resolve to anything -- the lookup is an equality test
    /// against eight fixed names and every other answer is a 404. The client treats that 404 as the
    /// ordinary case for artwork (<c>PandoraManager.cs:319-325</c> logs and hands the callback a null
    /// texture, which is why no <c>pic/</c> file is hosted), and as a hard stop for the four JSON files
    /// and their versions, whose absence is exactly the hole this endpoint fills.
    /// </summary>
    public static void MapStarTrackPandora(this IEndpointRouteBuilder endpoints, ILogger logger)
    {
        endpoints.MapGet($"{PandoraTree.RequestPath}/{{**document}}", (string document) =>
        {
            var path = document.Replace('\\', '/');
            if (PandoraTree.Find(path) is not { } found)
            {
                logger.LogWarning("pandora document missing: {Path}", document);
                return Results.NotFound();
            }

            return Results.Text(found.Body, found.ContentType, Encoding.UTF8);
        });
    }
}
