using System.Text.Json;
using Microsoft.Extensions.Options;
using StarTrack.Server.Gate;
using StarTrack.Server.Pandora;
using StarTrack.Server.Patch;

namespace StarTrack.Server.WebApi;

/// <summary>Mirrors <c>ConfigPatch.RPatchSerInfo</c>, whose JsonProperty names are PascalCase.</summary>
public sealed record PatchServerInfo(
    string Name, int Scheme, string Host, string PatchMiddleNameHost, string PandoraPath);

/// <summary>
/// Answers the boot-time calls the client's <c>Game.WebApi</c> requests make. Every one of them
/// hits the same URL and is routed by the <c>id</c> query parameter, so this stays path-agnostic.
/// </summary>
public sealed class WebApiHandler(
    IOptions<WebApiOptions> options,
    IOptions<GateOptions> gateOptions,
    GateService gate,
    ILogger<WebApiHandler> logger)
{
    private readonly WebApiOptions _options = options.Value;

    // General defaults keep the C# property names, which is what RPatchSerInfo's JsonProperty
    // attributes ask for; the web defaults would camelCase them into unreadability.
    private static readonly JsonSerializerOptions PatchJsonOptions = new(JsonSerializerDefaults.General);

    public const int GetVersion = 101;
    public const int GetLoginServer = 102;
    public const int GetWebServerUrl = 103;
    public const int GetNewApkUrl = 104;
    public const int GetAllLoginServers = 105;
    public const int GetGameHelperUrl = 107;

    /// <summary>
    /// <paramref name="hostName"/> and <paramref name="authority"/> are the request's Host header
    /// without and with port. The client re-points every later call at <c>weburl</c> and the TCP
    /// gate at <c>gates</c>, so echoing the arrival address back is what keeps the whole chain
    /// pointed at this server no matter how the device routes to it.
    /// </summary>
    public IReadOnlyDictionary<string, object?> Handle(
        int apiId, string? dataJson, string hostName, string authority)
    {
        var data = Parse(dataJson);
        var body = apiId switch
        {
            GetVersion => Version(),
            GetLoginServer => LoginServer(hostName, authority),
            GetWebServerUrl => WebServerUrl(data, authority),
            GetNewApkUrl => NewApkUrl(data),
            GetAllLoginServers => AllLoginServers(hostName, authority),
            GetGameHelperUrl => GameHelperUrl(),
            _ => (IReadOnlyDictionary<string, object?>?)null,
        };

        if (body is null)
        {
            logger.LogWarning("unimplemented web api id {ApiId}, request {Data}", apiId, dataJson);
            return Unavailable;
        }

        logger.LogInformation("web api {ApiId} <- {Data}", apiId, dataJson);
        return new Dictionary<string, object?>
        {
            ["errno"] = 0,
            ["data"] = body,
        };
    }

    private static JsonElement Parse(string? dataJson)
    {
        if (string.IsNullOrWhiteSpace(dataJson))
        {
            return default;
        }

        try
        {
            using var doc = JsonDocument.Parse(dataJson);
            return doc.RootElement.Clone();
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static string Text(in JsonElement data, string name, string fallback) =>
        data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            && value.GetString() is { } text
            ? text
            : fallback;

    private static int Integer(in JsonElement data, string name, int fallback) =>
        data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty(name, out var value)
            && value.TryGetInt32(out var parsed)
            ? parsed
            : fallback;

    private Dictionary<string, object?> Version() => new()
    {
        ["versionCheck"] = false,
        ["version"] = _options.Version,
        ["compatibility"] = _options.Version,
    };

    private Dictionary<string, object?> WebServerUrl(in JsonElement data, string authority)
    {
        // Echoing the client's own version as both the server version and the compatibility floor
        // makes ServerCompatibilityVerifier land on OK whatever build is calling.
        var version = Text(data, "version", _options.Version);
        var setId = Integer(data, "set_id", _options.ServerId);
        return new Dictionary<string, object?>
        {
            ["weburl"] = new[] { $"http://{authority}" },
            ["version_check"] = false,
            ["version"] = version,
            ["compatibility"] = version,
            ["set_id"] = setId < 0 ? _options.ServerId : setId,
        };
    }

    private Dictionary<string, object?> LoginServer(string hostName, string authority) => new Dictionary<string, object?>
    {
        ["androidGoogleAdsId"] = _options.AndroidGoogleAdsId,
        ["iosGoogleAdsId"] = _options.IosGoogleAdsId,
        ["patchServer"] = PatchServerJson(authority),
        ["loginServer"] = Server(hostName),
    };

    private Dictionary<string, object?> AllLoginServers(string hostName, string authority) => new Dictionary<string, object?>
    {
        ["patchServer"] = PatchServerJson(authority),
        ["androidGoogleAdsId"] = _options.AndroidGoogleAdsId,
        ["iosGoogleAdsId"] = _options.IosGoogleAdsId,
        ["iosSandBoxKey"] = _options.IosSandBoxKey,
        ["loginServers"] = new Dictionary<string, object?> { [_options.ServerName] = Server(hostName) },
    };

    /// <summary>
    /// ConfigPatch.ParseAndSetPatch deserializes this into <c>List&lt;RPatchSerInfo&gt;</c> and makes
    /// the first entry the new PatchServerDefault, which is how the dead
    /// <c>bropatch.ujj.co.jp</c> CDN baked into ConfigPatch gets replaced. <c>Scheme</c> is
    /// <c>UriScheme.Http</c>, and <c>Host</c> carries no scheme because PatchServer.Uri prepends it
    /// — while still needing the trailing slash, because every bundle URL is a bare concatenation.
    /// An empty PatchMiddleNameHost skips NetworkInitiator.ChangeHostPath.
    ///
    /// <c>PandoraPath</c> follows the same rule through <c>PatchServer.PandoraPathUri</c>
    /// (<c>Game.Conf/PatchServer.cs:121-143</c>): it is prepended verbatim to
    /// <c>action/pandora_action_CNAN.json</c> and friends, and while it is empty
    /// <c>PandoraManager.GetPandoraPath</c> returns null and every 地域活动 page reads a local cache
    /// that no download ever filled (<c>Game.Pandora/PandoraManager.cs:445-450,838-847</c>).
    /// </summary>
    private string PatchServerJson(string authority) => _options.PatchServer is { Length: > 0 } raw
        ? raw
        : _options.ServePatches
            ? JsonSerializer.Serialize(
                new[]
                {
                    new PatchServerInfo(
                        PatchFiles.ServerName,
                        Scheme: 0,
                        Host: $"{authority}{PatchFiles.RequestPath}/",
                        PatchMiddleNameHost: "",
                        PandoraPath: $"{authority}{PandoraTree.RequestPath}/"),
                },
                PatchJsonOptions)
            : "";

    private Dictionary<string, object?> NewApkUrl(in JsonElement data) => new Dictionary<string, object?>
    {
        [Text(data, "BILIUO_CHANEL_ID", "0")] = _options.NewApkUrl,
    };

    private static Dictionary<string, object?> GameHelperUrl() => new()
    {
        ["url"] = "",
    };

    /// <summary>
    /// Where the TCP gate is. The client picks randomly among <c>gates</c>, so one entry is the
    /// honest answer.
    /// </summary>
    private Dictionary<string, object?> Server(string hostName)
    {
        var host = string.IsNullOrWhiteSpace(_options.PublicHost) ? hostName : _options.PublicHost;
        var port = gate.BoundPort != 0 ? gate.BoundPort : gateOptions.Value.Port;
        return new Dictionary<string, object?>
        {
            ["id"] = _options.ServerId,
            ["gates"] = new object?[][] { new object?[] { host, port } },
        };
    }

    /// <summary>
    /// The client requires both <c>errno</c> and <c>data</c> on pain of a "Bad output" abort,
    /// so failures carry an empty object rather than omitting the key.
    /// </summary>
    public static IReadOnlyDictionary<string, object?> Unavailable { get; } =
        new Dictionary<string, object?>
        {
            ["errno"] = 1,
            ["data"] = new Dictionary<string, object?>(),
        };
}
