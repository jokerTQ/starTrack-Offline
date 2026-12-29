using System.Diagnostics;
using System.Globalization;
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
///
/// The 1.3 GB patch resource tree is embedded in the APK as <c>assets/patchroot/**</c> (see the
/// csproj); on first start it is released to the app's external files dir, which mirrors the tree
/// an adb push used to stage. Later starts reuse the extracted tree.
/// </summary>
public sealed class OfflineServerRuntime : IDisposable
{
    private const string PatchAssetDir = "patchroot";
    private const string PatchCompleteMarker = ".complete";
    private const string ClientVersion = "1.2.8";

    private readonly Context _context;
    private readonly CancellationTokenSource _cts = new();
    private ServiceProvider? _provider;
    private GateService? _gate;
    private LocalHttpServer? _http;
    private string _patchRoot = "";
    private string _logPath = "";
    private string _externalDir = "";
    private readonly ApkUpdateStatus _apkUpdateStatus = new();

    public ApkUpdateStatus ApkUpdateState => _apkUpdateStatus;

    /// <summary>Human-readable phase, shown on the host's status screen.</summary>
    public string Status { get; private set; } = "正在启动…";

    public string PatchRoot => _patchRoot;

    /// <summary>Optional UI hook (the foreground service's notification) for background update text.</summary>
    public Action<string>? Notify { get; set; }

    /// <summary>Called when a layer-2 APK update has been prepared and is waiting for the user to install.</summary>
    public Action<ApkUpdateReady>? OnApkUpdateReady { get; set; }

    public OfflineServerRuntime(Context context) => _context = context;

    public async Task StartAsync()
    {
        var filesDir = _context.FilesDir!.AbsolutePath;
        _externalDir = _context.GetExternalFilesDir(null)?.AbsolutePath ?? filesDir;
        var dataDir = Path.Combine(filesDir, "data");
        Directory.CreateDirectory(filesDir);
        Directory.CreateDirectory(dataDir);
        Directory.CreateDirectory(Path.Combine(filesDir, "logs"));
        try { Directory.CreateDirectory(Path.Combine(_externalDir, "StartTrackSaves")); }
        catch { /* export creates it on demand */ }
        _logPath = Path.Combine(filesDir, "logs", "server.log");

        ReleaseDataOverlays(dataDir);

        Status = "准备资源…";
        _patchRoot = await Task.Run(() => ResolvePatchRoot(filesDir)).ConfigureAwait(false);
        Status = "启动服务…";

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Server:Mode"] = "development",
            ["WebApi:Url"] = "http://127.0.0.1:8090",
            ["WebApi:PublicHost"] = "",
            ["WebApi:ServerName"] = "StarTrack",
            ["WebApi:ServerId"] = "1",
            ["WebApi:ServePatches"] = "true",
            ["WebApi:Version"] = ClientVersion,
            ["Patch:Root"] = _patchRoot,
            ["Gate:Bind"] = "127.0.0.1",
            ["Gate:Port"] = "9400",
            ["Gate:RandomAtBonus"] = "true",
            ["Saves:Provider"] = "sqlite",
            ["Saves:Database"] = Path.Combine(filesDir, "startrack.db"),
            ["Saves:TransferDir"] = Path.Combine(_externalDir, "StartTrackSaves"),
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
            _patchRoot,
            _apkUpdateStatus);
        _http.Start(IPAddress.Loopback, 8090, _cts.Token);

        Status = "运行中";
        logger.LogInformation("offline server ready: http {Http}, gate {Gate}, patch {Patch}",
            _http.Port, _gate.BoundPort, _patchRoot.Length == 0 ? "(none)" : _patchRoot);

        // A cold app start spawns a fresh :offline process, so the design tables would otherwise be
        // parsed only when the player taps 登入. Warm them on this thread's background task while the
        // client is still on its loading/login screens; HandleLogin joins the warm-up if it is not
        // done yet.
        OfflineWarmup.Start(_provider.GetRequiredService<PlayerProgressStore>(), logger);

        // Layer-1 hot update: check the published patch manifest in the background (never blocks
        // startup, never touches the network on the game's critical path). On success the new tree
        // is committed in place; the client picks up the new holder/bundles on its next launch.
        StartPatchUpdateChecker(dataDir, logger);
        // Layer-2 APK incremental update: check the update branch manifest, download the STP1 delta
        // for this versionCode, stream the reconstructed APK into a PackageInstaller session and
        // post a tap-to-install notification. Independent of the resource patch check above.
        StartApkUpdateChecker(logger);
    }

    private void StartApkUpdateChecker(ILogger logger)
    {
        var token = _cts.Token;
        var filesDir = _context.FilesDir!.AbsolutePath;
        _ = Task.Run(async () =>
        {
            try
            {
                var pm = _context.PackageManager!;
                var pi = pm.GetPackageInfo(_context.PackageName!, 0);
                int versionCode;
                if (OperatingSystem.IsAndroidVersionAtLeast(28))
                    versionCode = (int)pi.LongVersionCode;
                else
                    versionCode = pi.VersionCode;
                var versionName = pi.VersionName ?? "";
                logger.LogInformation("apk update check: installed vc={VersionCode} ({VersionName})",
                    versionCode, versionName);
                _apkUpdateStatus.SetChecking(versionCode, versionName);

                var manager = new ApkUpdateManager(_context, filesDir, _externalDir,
                    msg => logger.LogInformation("apk-update: {Message}", msg));
                var outcome = await manager.RunAsync(versionCode, versionName,
                    msg => Notify?.Invoke(msg), _apkUpdateStatus, token).ConfigureAwait(false);
                if (outcome.Ready && outcome.ReadyInfo != null)
                {
                    logger.LogInformation("apk update ready: {Message}", outcome.Message);
                    OnApkUpdateReady?.Invoke(outcome.ReadyInfo);
                }
                else if (outcome.Message.Length > 0)
                {
                    logger.LogInformation("apk update: {Message}", outcome.Message);
                    _apkUpdateStatus.SetError(outcome.Message);
                }
                else
                {
                    _apkUpdateStatus.SetUpToDate();
                }
            }
            catch (OperationCanceledException)
            {
                // process is going away mid-check/download
            }
            catch (Exception ex)
            {
                logger.LogWarning("apk update check failed: {Message}", ex.Message);
                _apkUpdateStatus.SetError(ex.Message);
            }
        });
    }

    private void StartPatchUpdateChecker(string dataDir, ILogger logger)
    {
        if (_patchRoot.Length == 0) return;
        var token = _cts.Token;
        var assetsDir = _patchRoot;
        _ = Task.Run(async () =>
        {
            try
            {
                var updater = new PatchUpdater(_context.FilesDir!.AbsolutePath, _externalDir,
                    msg => logger.LogInformation("patch: {Message}", msg));
                var outcome = await updater.RunAsync(assetsDir, dataDir, ClientVersion,
                    msg => Notify?.Invoke(msg), token).ConfigureAwait(false);
                if (outcome.Updated)
                {
                    logger.LogInformation("patch update applied: {Message}", outcome.Message);
                    Notify?.Invoke(outcome.Message);
                }
                else if (outcome.Message.Length > 0)
                {
                    logger.LogInformation("patch check: {Message}", outcome.Message);
                }
            }
            catch (OperationCanceledException)
            {
                // process is going away mid-download
            }
            catch (Exception ex)
            {
                logger.LogWarning("patch update check failed: {Message}", ex.Message);
            }
        });
    }

    // ---- patch tree: staged dirs first, then the tree embedded in the APK ---------------------

    private string ResolvePatchRoot(string filesDir)
    {
        var externalRoot = Path.Combine(_externalDir, "patchroot");
        var externalAssets = Path.Combine(externalRoot, "assets");

        // Already released (or staged by an older adb push without the marker), and still the tree
        // this APK ships. A reinstall keeps the external files dir, so a tree extracted by an older
        // build would keep answering /patch with the old holder and old hot-fix bundles; in that
        // case fall through and extract the embedded tree again.
        if (IsPatchTree(externalAssets) && PatchTreeIsCurrent(externalAssets)) return externalAssets;

        var internalAssets = Path.Combine(filesDir, "patchroot", "assets");
        if (IsPatchTree(internalAssets) && PatchTreeIsCurrent(internalAssets)) return internalAssets;

        string[]? embedded;
        try { embedded = _context.Assets?.List(PatchAssetDir); }
        catch (Exception ex) { AppendLog("assets.List(patchroot) failed: " + ex.Message); embedded = null; }
        if (embedded == null || embedded.Length == 0)
        {
            AppendLog("no embedded patchroot in APK and no staged tree; /patch will answer 404");
            return "";
        }

        var extracted = ExtractEmbeddedPatchRoot(externalRoot);
        if (extracted.Length > 0) return extracted;

        // External storage unavailable: fall back to the internal files dir.
        return ExtractEmbeddedPatchRoot(Path.Combine(filesDir, "patchroot"));
    }

    private static bool IsPatchTree(string assetsDir) =>
        File.Exists(Path.Combine(assetsDir, "holder", "holderVersion.txt"));

    /// <summary>
    /// True when the staged tree is at least as new as the API's embedded one. Both sides carry a
    /// numeric holder/holderVersion.txt (bumped whenever the embedded patchroot changes, see
    /// scripts/patch_quest_intro_avg.py); a tree hot-updated by PatchUpdater has a higher stamp,
    /// so it must be kept (>=) rather than compared for equality — otherwise every launch would
    /// wipe the hot-updated tree and re-extract the older embedded baseline. A reinstall whose
    /// embedded tree is newer than the staged one still wins. No embedded stamp to compare against
    /// keeps the old reuse behaviour.
    /// </summary>
    private bool PatchTreeIsCurrent(string assetsDir)
    {
        int staged;
        try
        {
            var stagedText = File.ReadAllText(Path.Combine(assetsDir, "holder", "holderVersion.txt")).Trim();
            if (!int.TryParse(stagedText, NumberStyles.Integer, CultureInfo.InvariantCulture, out staged))
                return false;
        }
        catch
        {
            return false; // unreadable staged stamp: re-extract rather than trust it
        }

        try
        {
            var assets = _context.Assets;
            if (assets == null) return true;
            string embeddedText;
            using (var stream = assets.Open("patchroot/holder/holderVersion.txt"))
            {
                if (stream == null) return true;
                using var reader = new StreamReader(stream);
                embeddedText = reader.ReadToEnd().Trim();
            }
            if (!int.TryParse(embeddedText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var embedded))
                return true;
            return staged >= embedded;
        }
        catch
        {
            return true; // a missing/unreadable embedded stamp must never block startup
        }
    }

    private string ExtractEmbeddedPatchRoot(string targetRoot)
    {
        var watch = Stopwatch.StartNew();
        var tmp = targetRoot + ".tmp";
        var files = 0;
        try
        {
            Status = "首次启动：释放资源 0%";
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            var assetsOut = Path.Combine(tmp, "assets");
            Directory.CreateDirectory(assetsOut);
            ExtractAssetDir(PatchAssetDir, assetsOut, ref files);
            File.WriteAllText(Path.Combine(tmp, PatchCompleteMarker), DateTime.UtcNow.ToString("o"));
            if (Directory.Exists(targetRoot)) Directory.Delete(targetRoot, true);
            Directory.Move(tmp, targetRoot);
            AppendLog($"patchroot released: {files} files in {watch.Elapsed.TotalSeconds:F1}s -> {Path.Combine(targetRoot, "assets")}");
            return Path.Combine(targetRoot, "assets");
        }
        catch (Exception ex)
        {
            Status = "资源释放失败";
            Android.Util.Log.Error("StartTrackOffline", ex.ToString());
            AppendLog("patchroot release failed: " + ex);
            try { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); } catch { /* best effort */ }
            return "";
        }
    }

    // Read-only server overlays embedded as assets/data/** (see csproj). Released to FilesDir/data
    // on first start; an already-released file wins so a reinstall never wipes seeded rosters.
    // Missing overlays fall back to the embedded defaults wired in OfflineCore; this only fills
    // the external-layer tables the offline core has no seed for (story/tower battle rosters,
    // the social roster seed).
    private void ReleaseDataOverlays(string dataDir)
    {
        try
        {
            var names = _context.Assets?.List("data");
            if (names == null || names.Length == 0) return;
            var released = 0;
            foreach (var name in names)
            {
                var child = "data/" + name;
                var dest = Path.Combine(dataDir, name);
                if (File.Exists(dest)) continue;
                try
                {
                    // The merged single-app package also ships the Unity client's own
                    // assets/data/<dirs> (battle_asset/ etc.). Only release plain overlay files;
                    // a directory would make Assets.Open throw and block the remaining overlays.
                    var children = _context.Assets!.List(child);
                    if (children != null && children.Length > 0) continue;
                    using var input = _context.Assets!.Open(child);
                    using var output = new FileStream(dest, FileMode.Create, FileAccess.Write,
                        FileShare.None, 65536);
                    input.CopyTo(output, 65536);
                    released++;
                }
                catch (Exception ex)
                {
                    AppendLog($"data overlay {name} release failed: " + ex.Message);
                }
            }
            if (released > 0) AppendLog($"released {released} data overlay(s) -> {dataDir}");
        }
        catch (Exception ex)
        {
            AppendLog("data overlay release failed: " + ex);
        }
    }

    private void ExtractAssetDir(string assetPath, string destDir, ref int files)
    {
        var assets = _context.Assets!;
        var names = assets.List(assetPath);
        if (names == null) return;
        foreach (var name in names)
        {
            var childAsset = assetPath + "/" + name;
            var children = assets.List(childAsset);
            if (children != null && children.Length > 0)
            {
                var sub = Path.Combine(destDir, name);
                Directory.CreateDirectory(sub);
                ExtractAssetDir(childAsset, sub, ref files);
            }
            else
            {
                using (var input = assets.Open(childAsset))
                using (var output = new FileStream(Path.Combine(destDir, name), FileMode.Create, FileAccess.Write,
                           FileShare.None, 65536))
                {
                    input.CopyTo(output, 65536);
                }
                files++;
                if (files % 250 == 0) Status = $"首次启动：释放资源 {files} 个文件";
            }
        }
    }

    private void AppendLog(string message)
    {
        try
        {
            if (_logPath.Length > 0)
                File.AppendAllText(_logPath, $"{DateTime.Now:HH:mm:ss.fff} [INF]OfflineHost: {message}\n");
        }
        catch { /* logging must never take the server down */ }
        Android.Util.Log.Info("StartTrackOffline", message);
    }

    public string Describe()
    {
        var patch = _patchRoot.Length == 0
            ? "未就绪"
            : _patchRoot;
        var http = _http?.Port ?? 0;
        var gate = _gate?.BoundPort ?? 0;
        return $"状态：{Status}\n" +
               $"HTTP  http://127.0.0.1:{http}\n" +
               $"Gate  127.0.0.1:{gate}\n" +
               $"资源  {patch}\n" +
               $"日志  {_logPath}";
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