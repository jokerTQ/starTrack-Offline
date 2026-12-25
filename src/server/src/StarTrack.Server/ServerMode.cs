using Microsoft.Extensions.Configuration;

namespace StarTrack.Server;

/// <summary>
/// Which endpoint surface this process exposes. Resolved from <c>Server:Mode</c> (env
/// <c>Server__Mode</c>) or, when unset, the ASP.NET startup environment.
/// </summary>
public enum ServerMode
{
    /// <summary>Local development: every debug, orchestration and tool endpoint is open.</summary>
    Development,

    /// <summary>Shared test server: only the client's own-session GM RPC channel stays open.</summary>
    Test,

    /// <summary>Production: all GM, orchestration and tool endpoints are off.</summary>
    Production,
}

public static class ServerModes
{
    public const string ConfigurationKey = "Server:Mode";

    /// <summary>HTTP <c>/debug/*</c> and <c>/tool/*</c> orchestration/tool endpoints.</summary>
    public static bool AllowsHttpOrchestration(this ServerMode mode) =>
        mode == ServerMode.Development;

    /// <summary>The client's own-session GM RPC channel (<c>C2S_PlayerGm</c>).</summary>
    public static bool AllowsClientGmChannel(this ServerMode mode) =>
        mode is ServerMode.Development or ServerMode.Test;

    public static ServerMode Resolve(IConfiguration configuration, string environmentName) =>
        Resolve(configuration[ConfigurationKey], environmentName);

    public static ServerMode Resolve(string? configuredMode, string environmentName) =>
        string.IsNullOrWhiteSpace(configuredMode)
            ? FromEnvironment(environmentName)
            : Parse(configuredMode, ConfigurationKey);

    public static ServerMode Parse(string value, string source) =>
        value.Trim().ToLowerInvariant() switch
        {
            "development" or "dev" => ServerMode.Development,
            "test" or "testing" or "staging" or "stage" => ServerMode.Test,
            "production" or "prod" => ServerMode.Production,
            _ => throw new InvalidOperationException(
                $"{source}='{value}' is not a server mode (use development, test or production)"),
        };

    /// <summary>Unknown environment names fail closed to production.</summary>
    public static ServerMode FromEnvironment(string environmentName) =>
        environmentName.Trim().ToLowerInvariant() switch
        {
            "development" or "dev" => ServerMode.Development,
            "test" or "testing" or "staging" or "stage" => ServerMode.Test,
            _ => ServerMode.Production,
        };
}
