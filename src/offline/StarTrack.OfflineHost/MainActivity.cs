using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Widget;

namespace StarTrack.Offline;

/// <summary>
/// Invisible entry point of the single-file offline package. There is no window and no UI: the
/// launcher icon (activity-alias "LauncherAlias", game icon + game name) starts this activity,
/// which
///   1. makes sure the embedded server service (<see cref="OfflineService"/>) is running,
///   2. if the game client is already installed → launches it and gets out of the way,
///   3. on first run → hands the embedded client (assets/client.apk, rebuilt to default to
///      127.0.0.1:8090) to the system PackageInstaller, forwards the system confirmation dialog,
///      and once installed disables its own launcher icon and launches the game.
/// After step 3 the only launcher icon left is the real game (com.bilibili.xzgj); tapping it starts
/// the game directly, and the game itself brings this hidden app's service up when needed.
/// </summary>
[Activity(Name = "com.startrack.offline.server.MainActivity", Exported = false, LaunchMode = LaunchMode.SingleTask,
    Theme = "@android:style/Theme.Translucent.NoTitleBar")]
public class MainActivity : Activity
{
    private const string ClientPackage = "com.bilibili.xzgj";
    private const string InstallResultAction = "com.startrack.offline.INSTALL_RESULT";
    private const string LauncherAlias = "com.startrack.offline.server.LauncherAlias";

    private InstallResultReceiver? _receiver;
    private volatile bool _installing;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        _receiver = new InstallResultReceiver(this);
        RegisterReceiver(_receiver, new IntentFilter(InstallResultAction));

        StartServerService();
        Route();
    }

    protected override void OnDestroy()
    {
        if (_receiver != null)
        {
            try { UnregisterReceiver(_receiver); } catch { /* not registered */ }
            _receiver = null;
        }
        base.OnDestroy();
    }

    private void StartServerService()
    {
        try
        {
            var intent = new Intent(this, typeof(OfflineService));
            if (OperatingSystem.IsAndroidVersionAtLeast(26)) StartForegroundService(intent);
            else StartService(intent);
        }
        catch (Exception ex)
        {
            Log.Warn("StartTrackOffline", "start service: " + ex.Message);
        }
    }

    /// <summary>Decides what a tap on the icon means right now.</summary>
    private void Route()
    {
        if (IsClientInstalled())
        {
            HideLauncherIcon();
            LaunchClient();
            return;
        }

        if (!HasEmbeddedClient())
        {
            Toast.MakeText(this, "安装包不完整（缺少内嵌游戏客户端），请使用单文件整合版 APK", ToastLength.Long)?.Show();
            Finish();
            return;
        }

        if (OperatingSystem.IsAndroidVersionAtLeast(26) && PackageManager?.CanRequestPackageInstalls() != true)
        {
            // Android 8+: installing a second app needs the per-source "install unknown apps" toggle.
            // One trip to Settings; after toggling, tapping the game icon again continues here.
            Toast.MakeText(this, "请打开「允许来自此来源的应用」，返回后再点一次游戏图标", ToastLength.Long)?.Show();
            try
            {
                var settings = new Intent("android.settings.MANAGE_UNKNOWN_APP_SOURCES",
                    Android.Net.Uri.Parse("package:" + PackageName));
                settings.AddFlags(ActivityFlags.NewTask);
                StartActivity(settings);
            }
            catch (Exception ex)
            {
                Log.Error("StartTrackOffline", "open unknown-sources settings: " + ex);
            }
            Finish();
            return;
        }

        if (_installing) return;
        _installing = true;
        Toast.MakeText(this, "首次运行：正在安装游戏，稍候自动进入…", ToastLength.Long)?.Show();
        new Thread(InstallEmbeddedClient) { IsBackground = true }.Start();
    }

    private bool IsClientInstalled() => PackageManager?.GetLaunchIntentForPackage(ClientPackage) != null;

    private bool HasEmbeddedClient()
    {
        try
        {
            using var s = Assets?.Open("client.apk");
            return s != null;
        }
        catch
        {
            return false;
        }
    }

    // ---- install the embedded client ----------------------------------------------------------

    private void InstallEmbeddedClient()
    {
        try
        {
            var installer = PackageManager!.PackageInstaller!;
            var sessionParams = new PackageInstaller.SessionParams(PackageInstallMode.FullInstall);
            var sessionId = installer.CreateSession(sessionParams);
            using (var session = installer.OpenSession(sessionId)!)
            {
                using (var input = Assets!.Open("client.apk")!)
                using (var output = session.OpenWrite("base.apk", 0, -1))
                {
                    input.CopyTo(output, 262144);
                    session.Fsync(output);
                }
                var resultIntent = new Intent(InstallResultAction).SetPackage(PackageName);
                var flags = PendingIntentFlags.UpdateCurrent;
                if (OperatingSystem.IsAndroidVersionAtLeast(31)) flags |= PendingIntentFlags.Mutable;
                var pending = PendingIntent.GetBroadcast(this, 0, resultIntent, flags)!;
                session.Commit(pending.IntentSender!);
            }
        }
        catch (Exception ex)
        {
            Log.Error("StartTrackOffline", ex.ToString());
            _installing = false;
            RunOnUiThread(() =>
            {
                Toast.MakeText(this, "安装失败：" + ex.Message, ToastLength.Long)?.Show();
                Finish();
            });
        }
    }

    private void OnInstallResult(int status)
    {
        Log.Info("StartTrackOffline", "install status " + status);
        if (status == 0)
        {
            _installing = false;
            HideLauncherIcon();
            LaunchClient();
            return;
        }
        if (status == (int)PackageInstallStatus.PendingUserAction)
        {
            // User is looking at the system confirmation dialog right now.
            return;
        }
        _installing = false;
        Toast.MakeText(this, "安装未完成，请再点一次游戏图标重试", ToastLength.Long)?.Show();
        Finish();
    }

    // ---- launching the game / hiding our own icon ----------------------------------------------

    private void LaunchClient()
    {
        var launch = PackageManager?.GetLaunchIntentForPackage(ClientPackage);
        if (launch == null)
        {
            Finish();
            return;
        }
        launch.AddFlags(ActivityFlags.NewTask);
        StartActivity(launch);
        Finish();
    }

    /// <summary>
    /// Removes our launcher icon (the activity-alias) once the real game is installed, so the home
    /// screen / app drawer only shows the game itself, exactly like the official build.
    /// </summary>
    private void HideLauncherIcon()
    {
        try
        {
            var component = new ComponentName(PackageName!, LauncherAlias);
            // DontKillApp: 隐藏图标时不要连带杀进程
            var flags = OperatingSystem.IsAndroidVersionAtLeast(24)
                ? ComponentEnableOption.DontKillApp
                : 0;
            PackageManager?.SetComponentEnabledSetting(component, ComponentEnabledState.Disabled, flags);
        }
        catch (Exception ex)
        {
            Log.Warn("StartTrackOffline", "hide launcher icon: " + ex.Message);
        }
    }

    private sealed class InstallResultReceiver : BroadcastReceiver
    {
        private readonly MainActivity _owner;

        public InstallResultReceiver(MainActivity owner) => _owner = owner;

        public override void OnReceive(Context? context, Intent? intent)
        {
            if (intent == null) return;
            var status = intent.GetIntExtra(PackageInstaller.ExtraStatus, -1);
            var message = intent.GetStringExtra(PackageInstaller.ExtraStatusMessage) ?? "";
            if (status == (int)PackageInstallStatus.PendingUserAction)
            {
                // STATUS_PENDING_USER_ACTION: the system hands us the confirmation dialog Intent in
                // EXTRA_INTENT.  A manifest-less BroadcastReceiver cannot show UI, so forward it.
                var confirm = OperatingSystem.IsAndroidVersionAtLeast(33)
                    ? intent.GetParcelableExtra(Intent.ExtraIntent, Java.Lang.Class.FromType(typeof(Intent))) as Intent
                    : intent.GetParcelableExtra(Intent.ExtraIntent) as Intent;
                if (confirm != null)
                {
                    confirm.AddFlags(ActivityFlags.NewTask);
                    try { context?.StartActivity(confirm); }
                    catch (Exception ex) { Log.Error("StartTrackOffline", "start installer confirm: " + ex); }
                }
            }
            else if (status != 0 && message.Length > 0)
            {
                Log.Warn("StartTrackOffline", "install status " + status + ": " + message);
            }
            _owner.OnInstallResult(status);
        }
    }
}