using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;

namespace StarTrack.Offline;

/// <summary>
/// Status screen / launcher for the single-file offline package. The server itself lives in
/// <see cref="OfflineService"/>; this activity only shows state and offers the two helper actions:
/// install the game client embedded in the APK (assets/client.apk, rebuilt to default to
/// 127.0.0.1:8090) and start it.
/// </summary>
[Activity(Name = "com.startrack.offline.server.MainActivity", Label = "StarTrack 离线版", MainLauncher = true, Exported = true, LaunchMode = LaunchMode.SingleTask)]
public class MainActivity : Activity
{
    private const string ClientPackage = "com.bilibili.xzgj";
    private const string InstallResultAction = "com.startrack.offline.INSTALL_RESULT";
    private const int NotificationPermissionRequest = 1001;

    private TextView? _status;
    private TextView? _hint;
    private Button? _installButton;
    private Button? _launchButton;
    private Handler? _handler;
    private InstallResultReceiver? _receiver;

    private volatile bool _installing;
    private volatile string _installMessage = "";

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var layout = new LinearLayout(this) { Orientation = Orientation.Vertical };
        layout.SetPadding(48, 64, 48, 48);

        layout.AddView(new TextView(this) { Text = "StarTrack 离线版", TextSize = 24 });

        _status = new TextView(this) { Text = "正在启动…", TextSize = 14 };
        layout.AddView(_status, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = 32, BottomMargin = 32 });

        _hint = new TextView(this) { Text = "", TextSize = 14 };
        layout.AddView(_hint, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { BottomMargin = 32 });

        _installButton = new Button(this) { Text = "安装游戏客户端" };
        _installButton.Click += (_, _) => OnInstallClicked();
        layout.AddView(_installButton);

        _launchButton = new Button(this) { Text = "启动游戏" };
        _launchButton.Click += (_, _) => OnLaunchClicked();
        layout.AddView(_launchButton);

        SetContentView(layout);

        // Android 13+: the foreground notification is only visible once this is granted.
        if (OperatingSystem.IsAndroidVersionAtLeast(33) &&
            CheckSelfPermission("android.permission.POST_NOTIFICATIONS") != Permission.Granted)
        {
            RequestPermissions(new[] { "android.permission.POST_NOTIFICATIONS" }, NotificationPermissionRequest);
        }

        _receiver = new InstallResultReceiver(this);
        RegisterReceiver(_receiver, new IntentFilter(InstallResultAction));

        StartServerService();

        _handler = new Handler(Looper.MainLooper!);
        _handler.Post(Tick);
    }

    protected override void OnDestroy()
    {
        _handler?.RemoveCallbacksAndMessages(null);
        _handler = null;
        if (_receiver != null)
        {
            try { UnregisterReceiver(_receiver); } catch { /* not registered */ }
            _receiver = null;
        }
        base.OnDestroy();
    }

    private void StartServerService()
    {
        var intent = new Intent(this, typeof(OfflineService));
        if (OperatingSystem.IsAndroidVersionAtLeast(26)) StartForegroundService(intent);
        else StartService(intent);
    }

    private void Tick()
    {
        try { RefreshUi(); }
        catch (Exception ex) { Log.Warn("StartTrackOffline", "tick: " + ex.Message); }
        _handler?.PostDelayed(Tick, 1000);
    }

    private void RefreshUi()
    {
        if (_status == null) return;
        var sb = new System.Text.StringBuilder();
        var svc = OfflineService.Instance;
        sb.AppendLine(svc == null ? "服务：未启动" : $"服务：{svc.State}");
        if (svc?.Runtime != null) sb.AppendLine(svc.Runtime.Describe());
        if (_installMessage.Length > 0) sb.AppendLine(_installMessage);
        _status!.Text = sb.ToString();

        var installed = IsClientInstalled();
        var embedded = HasEmbeddedClient();
        if (_hint != null)
        {
            // 分体包（服务端 APK 不含 client.apk：单包会超过 Android 的 2GB APK 读取上限）时给安装指引。
            _hint!.Text = (!installed && !embedded)
                ? "下一步：用文件管理器点开同目录下的 StarTrack-Offline-Client-1.2.8.apk 安装游戏客户端（本页的「安装游戏客户端」按钮只在单文件整合包里出现）。装好后本页会出现「启动游戏」；点桌面上的游戏图标也能直接玩（会自动拉起本服务）。"
                : "";
        }
        _installButton!.Visibility = embedded && !installed ? ViewStates.Visible : ViewStates.Gone;
        _installButton.Enabled = !_installing;
        _installButton.Text = _installing ? "正在准备安装…" : "安装游戏客户端";
        _launchButton!.Visibility = installed ? ViewStates.Visible : ViewStates.Gone;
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

    private void OnInstallClicked()
    {
        if (_installing) return;
        if (OperatingSystem.IsAndroidVersionAtLeast(26) && PackageManager?.CanRequestPackageInstalls() != true)
        {
            _installMessage = "请先在系统设置里允许本应用「安装未知应用」，返回后再点安装";
            try
            {
                var settings = new Intent("android.settings.MANAGE_UNKNOWN_APP_SOURCES",
                    Android.Net.Uri.Parse("package:" + PackageName));
                settings.AddFlags(ActivityFlags.NewTask);
                StartActivity(settings);
            }
            catch (Exception ex)
            {
                _installMessage = "无法打开设置: " + ex.Message;
            }
            return;
        }

        _installing = true;
        _installMessage = "正在把客户端 APK 交给系统安装器…";
        new Thread(InstallEmbeddedClient) { IsBackground = true }.Start();
    }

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
            _installMessage = "已交给系统安装器：请在系统弹窗里点「安装」";
        }
        catch (Exception ex)
        {
            Log.Error("StartTrackOffline", ex.ToString());
            _installMessage = "安装失败：" + ex.Message;
        }
        finally
        {
            _installing = false;
        }
    }

    private void OnInstallResult(int status, string message)
    {
        _installMessage = status == 0 ? "客户端安装成功" : $"安装状态 {status} {message}";
    }

    // ---- start the installed client -----------------------------------------------------------

    private void OnLaunchClicked()
    {
        var launch = PackageManager?.GetLaunchIntentForPackage(ClientPackage);
        if (launch == null)
        {
            _installMessage = "还没有安装游戏客户端";
            return;
        }
        launch.AddFlags(ActivityFlags.NewTask);
        StartActivity(launch);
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
            _owner.OnInstallResult(status, message);
        }
    }
}