namespace StarTrack.Server.Patch;

public sealed class PatchOptions
{
    /// <summary>
    /// Directory holding the asset bundles, addressed relative to the patch URL. Extracting
    /// <c>assets/</c> (minus <c>assets/bin/</c>) from the official APK gives exactly the layout
    /// the client's own bundle holder maps: <c>art/camera/artcamera_batca_&lt;version&gt;.unity3d</c>.
    /// </summary>
    public string Root { get; set; } = "";
}

public static class PatchFiles
{
    /// <summary>URL prefix the client is handed in apiID 105's patchServer. No trailing slash.</summary>
    public const string RequestPath = "/patch";

    /// <summary>Name under which the patch server is registered in ConfigPatch._patchServers.</summary>
    public const string ServerName = "local";
}

public static class PatchEndpointRouteBuilderExtensions
{
    /// <returns>false when nothing was mapped, so the caller can say so loudly.</returns>
    /// <remarks>
    /// Mapped as an endpoint rather than through UseStaticFiles: WebApplication puts UseRouting in
    /// front of every user middleware, and the web API's catch-all matches every path, so
    /// StaticFileMiddleware skips them all ("the request already matched an endpoint"). A literal
    /// /patch segment outranks that catch-all on route precedence.
    /// </remarks>
    public static bool MapStarTrackPatches(this IEndpointRouteBuilder endpoints, string root, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
        {
            return false;
        }

        var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;

        endpoints.MapGet($"{PatchFiles.RequestPath}/{{**bundle}}", (string bundle) =>
        {
            var path = Path.GetFullPath(Path.Combine(prefix, bundle.Replace('/', Path.DirectorySeparatorChar)));

            // GetFullPath collapses any .. that survived routing; the prefix check is what keeps a
            // crafted URL from reading outside the patch tree.
            if (!path.StartsWith(prefix, StringComparison.Ordinal))
            {
                logger.LogWarning("patch traversal refused: {Bundle}", bundle);
                return Results.NotFound();
            }

            if (!File.Exists(path))
            {
                // A bundle the client expects but the tree lacks is the usual reason a panel load
                // never completes and its modal spinner is never released, so this has to be loud.
                logger.LogWarning("patch bundle missing: {Bundle}", bundle);
                return Results.NotFound();
            }

            // Bundles are immutable for a given version, and the holder is re-fetched through a
            // ?v=<epoch> cache buster, so physical-file ETags and ranges are enough here.
            logger.LogInformation("patch fetch {Bundle} ({Bytes} bytes)", bundle, new FileInfo(path).Length);
            return Results.File(path, "application/octet-stream", enableRangeProcessing: true);
        });

        return true;
    }
}
