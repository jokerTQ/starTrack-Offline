using System.Net;
using Android.Content;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StarTrack.Server;
using StarTrack.Server.Game;
using StarTrack.Server.Gate;
using StarTrack.Server.WebApi;

namespace StarTrack.Offline;

/// <summary>
/// Hosts the original server core (StarTrack.OfflineCore) inside the Android app: the same
/// configuration keys, the same static overlay wiring Program.cs does, a MessagePack-free loopback
/// HTTP server for the boot-time WebApi/patch/pandora routes and the original TCP gate on 9400.
/// </summary>
public sealed class OfflineServerRuntime : IDisposable
{
    private readonly Context _context;
    private readonly CancellationTokenSource _cts = new();
    private ServiceProvider? _provider;
    private GateService? _gate;
    private LocalHttpServer? _http;
    private string _patchRoot = "";
    private string _logPath = "";
    private string _externalDir = "";

    public OfflineServerRuntime(Context context) => _context = context;

    public async Task StartAsync()
    {
        var filesDir = _context.FilesDir!.AbsolutePath;
        _externalDir = _context.GetExternalFilesDir(null)?.AbsolutePath ?? filesDir;
        var dataDir = Path.Combine(filesDir, "data");
        Directory.CreateDirectory(filesDir);
        Directory.CreateDirectory(dataDir);
        Directory.CreateDirectory(Path.Combine(filesDir, "logs"));
        _logPath = Path.Combine(filesDir, "logs", "server.log");

        _patchRoot = ResolvePatchRoot(filesDir);

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Server:Mode"] = "development",
            ["WebApi:Url"] = "http://127.0.0.1:8090",
            ["WebApi:PublicHost"] = "",
            ["WebApi:ServerName"] = "StarTrack",
            ["WebApi:ServerId"] = "1",
            ["WebApi:ServePatches"] = "true",
            ["WebApi:Version"] = "1.2.8",
            ["Patch:Root"] = _patchRoot,
            ["Gate:Bind"] = "127.0.0.1",
            ["Gate:Port"] = "9400",
            ["Gate:RandomAtBonus"] = "true",
            ["Saves:Provider"] = "sqlite",
            ["Saves:Database"] = Path.Combine(filesDir, "startrack.db"),
            ["Battle:Rosters"] = Path.Combine(dataDir, "battle-rosters.json"),
            ["Battle:ToolRoot"] = "",
            ["Battle:Images"] = "",
            ["Battle:Catalog"] = "",
            ["Drops:Rates"] = Path.Combine(dataDir, "drop-rates.json"),
            ["Tower:Data"] = Path.Combine(dataDir, "endless-tower.json"),
            ["Dungeon:Config"] = Path.Combine(dataDir, "dungeon-config.json"),
            ["Dungeon:ToolRoot"] = "",
            ["Social:Store"] = Path.Combine(dataDir, "social.json"),
            ["Raid:Config"] = Path.Combine(dataDir, "raid-config.json"),
            ["Raid:Store"] = Path.Combine(dataDir, "raid-store.json"),
        }).Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddLogging(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Information);
            builder.AddProvider(new FileLoggerProvider(_logPath));
        });
        services.AddStarTrackGate(config);
        services.AddStarTrackWebApi(config.GetSection("WebApi"));
        services.AddStarTrackPatches(config.GetSection("Patch"));
        _provider = services.BuildServiceProvider();

        var loggerFactory = _provider.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("OfflineHost");

        // The exact static overlay wiring Program.cs performs at boot, pointed at FilesDir instead
        // of the repo's work/ directory.
        BattleRosters.Configure(config["Battle:Rosters"], logger);
        DropRates.Configure(config["Drops:Rates"], logger);
        EndlessTowerTables.Configure(config["Tower:Data"], logger);
        DungeonConfig.Configure(config["Dungeon:Config"], logger);
        SocialStore.Configure(config["Social:Store"], logger);
        RaidTables.Configure(config["Raid:Config"], logger);
        RaidStore.Configure(config["Raid:Store"]);

        _gate = _provider.GetRequiredService<GateService>();
        await _gate.StartAsync(_cts.Token).ConfigureAwait(false);
        await _gate.StartedAsync(_cts.Token).ConfigureAwait(false);

        _http = new LocalHttpServer(
            _provider.GetRequiredService<WebApiHandler>(),
            loggerFactory.CreateLogger("LocalHttp"),
            _patchRoot);
        _http.Start(IPAddress.Loopback, 8090, _cts.Token);

        logger.LogInformation("offline server ready: http {Http}, gate {Gate}, patch {Patch}",
            _http.Port, _gate.BoundPort, _patchRoot.Length == 0 ? "(none)" : _patchRoot);
    }

    private string ResolvePatchRoot(string filesDir)
    {
        // Stage 1: an adb-pushed tree under the app's own external files dir (no permission needed).
        foreach (var candidate in new[]
                 {
                     Path.Combine(_externalDir, "patchroot", "assets"),
                     Path.Combine(filesDir, "patchroot", "assets"),
                 })
        {
            if (Directory.Exists(candidate)) return candidate;
        }
        return "";
    }

    public string Describe()
    {
        var patch = _patchRoot.Length == 0
            ? "未就绪（adb push 到 " + Path.Combine(_externalDir, "patchroot", "assets") + "）"
            : _patchRoot;
        return $"StarTrack 离线服务运行中\n\n" +
               $"HTTP  http://127.0.0.1:{(_http?.Port ?? 0)}\n" +
               $"Gate  127.0.0.1:{(_gate?.BoundPort ?? 0)}\n" +
               $"资源  {patch}\n" +
               $"日志  {_logPath}\n\n" +
               "客户端 UrlParameter：\n--web http://127.0.0.1:8090 --server StarTrack";
    }

    public void Dispose()
    {
        try { _cts.Cancel(); } catch { /* already disposed */ }
        try { _http?.Stop(); } catch { /* already stopped */ }
        try { _gate?.StopAsync(CancellationToken.None).Wait(TimeSpan.FromSeconds(2)); } catch { /* process is going away */ }
        _provider?.Dispose();
        _cts.Dispose();
    }
}