namespace StarTrack.Server.WebApi;

public sealed class WebApiOptions
{
    /// <summary>
    /// Host the client should come back to for later calls. Empty means "whatever Host header
    /// the request arrived with", which keeps the chain consistent whether the device reaches
    /// this server over a LAN address, an emulator alias, or a tunnel.
    /// </summary>
    public string PublicHost { get; set; } = "";

    /// <summary>Server name shown in the client's server-selection list.</summary>
    public string ServerName { get; set; } = "StarTrack";

    public int ServerId { get; set; } = 1;

    /// <summary>
    /// Patch server description handed back from apiID 102/105. NetworkInitiator only calls
    /// ConfigPatch.ParseAndSetPatch when this differs from <c>string.Empty</c>, and an empty
    /// BundleHost later deadlocks CommUIIntitator, so leaving this unset is not an option for a
    /// real boot. An explicit value here is used verbatim; otherwise one is derived from
    /// <see cref="ServePatches"/>.
    /// </summary>
    public string PatchServer { get; set; } = "";

    /// <summary>Hand the client this server's own /patch/ tree as its asset bundle CDN.</summary>
    public bool ServePatches { get; set; } = true;

    public string NewApkUrl { get; set; } = "";

    public string AndroidGoogleAdsId { get; set; } = "";

    public string IosGoogleAdsId { get; set; } = "";

    public string IosSandBoxKey { get; set; } = "";

    /// <summary>Handed back for apiID 101, which carries no client version of its own.</summary>
    public string Version { get; set; } = "1.2.8";
}
