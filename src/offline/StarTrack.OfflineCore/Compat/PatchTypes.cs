namespace StarTrack.Server.Patch;

/// <summary>
/// Copy of the two Patch types from <c>Patch/PatchEndpoints.cs</c> that the offline core keeps.
/// The original file also contains the ASP.NET endpoint mapper, which the Android host replaces
/// with its own asset-backed <c>/patch</c> handler (see OfflineServices.cs there). Keep in sync
/// with the original file (only these two declarations are duplicated).
/// </summary>
public sealed class PatchOptions
{
    public string Root { get; set; } = "";
}

public static class PatchFiles
{
    /// <summary>URL prefix the client is handed in apiID 105's patchServer. No trailing slash.</summary>
    public const string RequestPath = "/patch";

    /// <summary>Name under which the patch server is registered in ConfigPatch._patchServers.</summary>
    public const string ServerName = "local";
}