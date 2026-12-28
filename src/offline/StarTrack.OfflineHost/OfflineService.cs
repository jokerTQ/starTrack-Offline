using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;

namespace StarTrack.Offline;

/// <summary>
/// Foreground service that owns the local server for the whole process lifetime, so switching to
/// the game client (another app) never lets Android reclaim the HTTP/Gate listeners. The service
/// is exported so the game client (rebuilt to call it) can bring the server up on its own;
/// <see cref="MainActivity"/> is an invisible router that only starts this service and the game.
/// </summary>
[Service(Name = "com.startrack.offline.server.OfflineService", Exported = true, ForegroundServiceType = ForegroundService.TypeSpecialUse)]
[MetaData("android.app.PROPERTY_SPECIAL_USE_FGS_SUBTYPE", Value = "local offline game server")]
public sealed class OfflineService : Service
{
    public const string ChannelId = "startrack_offline";
    public const int NotificationId = 1001;
    public const string ApkUpdateChannelId = "startrack_apk_update";
    public const int ApkUpdateNotificationId = 1002;

    public static OfflineService? Instance { get; private set; }

    public OfflineServerRuntime? Runtime { get; private set; }

    /// <summary>Coarse service state for the status screen: 启动中 / 运行中 / 失败.</summary>
    public string State { get; private set; } = "启动中…";

    private volatile string _notice = "";

    private PowerManager.WakeLock? _wakeLock;
    private bool _started;

    public override void OnCreate()
    {
        base.OnCreate();
        Instance = this;
        CreateChannel();
        CreateApkUpdateChannel();
        var notification = BuildNotification("星之轨迹", "正在启动本地服务…");
        StartForeground(NotificationId, notification);
        CancelApkUpdateNotification();

        try
        {
            var pm = (PowerManager)GetSystemService(PowerService)!;
            _wakeLock = pm.NewWakeLock(WakeLockFlags.Partial, "StarTrack:OfflineServer");
            _wakeLock?.Acquire();
        }
        catch (Exception ex)
        {
            Log.Warn("StartTrackOffline", "wake lock: " + ex.Message);
        }
    }

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        if (!_started)
        {
            _started = true;
            StartServer();
        }
        return StartCommandResult.Sticky;
    }

    private void StartServer()
    {
        var thread = new Thread(async () =>
        {
            try
            {
                var runtime = new OfflineServerRuntime(this);
                runtime.Notify = text =>
                {
                    _notice = text;
                    UpdateNotification("星之轨迹", text);
                };
                runtime.OnApkUpdateReady = ShowApkUpdateReady;
                Runtime = runtime;
                await runtime.StartAsync().ConfigureAwait(false);
                State = "运行中";
                UpdateNotification("星之轨迹", _notice.Length > 0 ? _notice : "本地服务运行中");
            }
            catch (Exception ex)
            {
                State = "启动失败";
                Log.Error("StartTrackOffline", ex.ToString());
                UpdateNotification("星之轨迹", "本地服务启动失败");
            }
        })
        { IsBackground = true, Name = "startrack-offline-server" };
        thread.Start();
    }

    public override IBinder? OnBind(Intent? intent) => null;

    public override void OnDestroy()
    {
        try { Runtime?.Dispose(); } catch { /* shutting down */ }
        Runtime = null;
        Instance = null;
        try { _wakeLock?.Release(); } catch { /* not held */ }
        _wakeLock = null;
        try { if (OperatingSystem.IsAndroidVersionAtLeast(24)) StopForeground(StopForegroundFlags.Remove); else StopForeground(true); } catch { /* already gone */ }
        base.OnDestroy();
    }

    // ---- notification -------------------------------------------------------------------------

    private void CreateChannel()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;
        var manager = (NotificationManager)GetSystemService(NotificationService)!;
        var channel = new NotificationChannel(ChannelId, "星之轨迹", NotificationImportance.Low)
        {
            Description = "在后台保持本地游戏服务运行",
        };
        channel.SetShowBadge(false);
        manager.CreateNotificationChannel(channel);
    }

    private void CreateApkUpdateChannel()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;
        var manager = (NotificationManager)GetSystemService(NotificationService)!;
        var channel = new NotificationChannel(ApkUpdateChannelId, "版本更新", NotificationImportance.High)
        {
            Description = "第二层 APK 增量更新：新版本合成完成后提示点击安装",
        };
        channel.SetShowBadge(true);
        manager.CreateNotificationChannel(channel);
    }

    /// <summary>Called by OfflineServerRuntime after a patched APK has been written into a PackageInstaller session.</summary>
    public void ShowApkUpdateReady(ApkUpdateReady info)
    {
        try
        {
            var intent = new Intent(this, typeof(UpdateInstallActivity));
            intent.PutExtra(UpdateInstallActivity.ExtraSessionId, info.SessionId);
            var flags = PendingIntentFlags.UpdateCurrent;
            if (OperatingSystem.IsAndroidVersionAtLeast(23)) flags |= PendingIntentFlags.Immutable;
            var contentIntent = PendingIntent.GetActivity(this, 3001, intent, flags);

            var builder = OperatingSystem.IsAndroidVersionAtLeast(26)
                ? new Notification.Builder(this, ApkUpdateChannelId)
                : new Notification.Builder(this);
            builder.SetContentTitle("星之轨迹 新版本已就绪")
                .SetContentText($"增量 {info.PatchBytes / 1048576.0:F1} MB，点击安装（覆盖安装，存档保留）")
                .SetSmallIcon(Android.Resource.Drawable.StatSysDownload)
                .SetContentIntent(contentIntent)
                .SetAutoCancel(false)
                .SetOnlyAlertOnce(true);
            if (!OperatingSystem.IsAndroidVersionAtLeast(26))
                builder.SetPriority((int)NotificationPriority.High);
            var manager = (NotificationManager)GetSystemService(NotificationService)!;
            manager.Notify(ApkUpdateNotificationId, builder.Build());
        }
        catch (Exception ex)
        {
            Log.Warn("StartTrackOffline", "show apk update notification: " + ex.Message);
        }
    }

    public void CancelApkUpdateNotification()
    {
        try
        {
            var manager = (NotificationManager)GetSystemService(NotificationService)!;
            manager.Cancel(ApkUpdateNotificationId);
        }
        catch { /* best effort */ }
    }

    private Notification BuildNotification(string title, string text)
    {
        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23)) flags |= PendingIntentFlags.Immutable;
        var contentIntent = PendingIntent.GetActivity(this, 0, new Intent(this, typeof(MainActivity)), flags);

        var builder = OperatingSystem.IsAndroidVersionAtLeast(26)
            ? new Notification.Builder(this, ChannelId)
            : new Notification.Builder(this);
        builder.SetContentTitle(title)
            .SetContentText(text)
            .SetSmallIcon(Android.Resource.Drawable.StatSysDownload)
            .SetOngoing(true)
            .SetContentIntent(contentIntent);
        return builder.Build();
    }

    private void UpdateNotification(string title, string text)
    {
        try
        {
            var manager = (NotificationManager)GetSystemService(NotificationService)!;
            manager.Notify(NotificationId, BuildNotification(title, text));
        }
        catch (Exception ex)
        {
            Log.Warn("StartTrackOffline", "notify: " + ex.Message);
        }
    }
}