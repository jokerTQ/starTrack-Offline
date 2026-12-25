using StarTrack.Server.Gate;
using StarTrack.Server.Patch;
using StarTrack.Server.Persistence;
using StarTrack.Server.WebApi;

namespace StarTrack.Server;

public static class StarTrackServerServiceCollectionExtensions
{
    /// <summary>Registers the TCP gate and every recovered channel this server answers.</summary>
    public static IServiceCollection AddStarTrackGate(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GateOptions>(configuration.GetSection("Gate"));
        services.Configure<SavesOptions>(configuration.GetSection("Saves"));
        services.AddSingleton<ProgressRepository>();
        services.AddSingleton(sp => ChannelRegistry.Build(
            sp.GetRequiredService<ILoggerFactory>(),
            ServerModes.Resolve(
                configuration,
                // Bare ServiceCollection test hosts have no IHostEnvironment; fail closed there.
                sp.GetService<Microsoft.Extensions.Hosting.IHostEnvironment>()?.EnvironmentName
                    ?? "Production")));
        services.AddSingleton<Game.PlayerProgressStore>();
        services.AddSingleton<IRpcRouter, RpcRouter>();
        // A plain AddHostedService registers GateService transiently, but the web API needs the
        // one instance that actually holds the bound socket in order to advertise its port.
        services.AddSingleton<GateService>();
        services.AddHostedService(sp => sp.GetRequiredService<GateService>());
        return services;
    }

    /// <summary>Registers the HTTP web API the client calls before it opens the gate.</summary>
    public static IServiceCollection AddStarTrackWebApi(this IServiceCollection services, IConfiguration webApiSection)
    {
        services.Configure<WebApiOptions>(webApiSection);
        services.AddSingleton<WebApiHandler>();
        return services;
    }

    /// <summary>Registers the local asset bundle tree that replaces the dead patch CDN.</summary>
    public static IServiceCollection AddStarTrackPatches(this IServiceCollection services, IConfiguration patchSection)
    {
        services.Configure<PatchOptions>(patchSection);
        return services;
    }
}
