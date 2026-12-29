using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;

namespace StarTrack.Offline;

/// <summary>
/// Invisible activity launched when the user taps the "新版本已就绪" notification. It commits the
/// already-written PackageInstaller session (see <see cref="ApkUpdateManager"/>) to the system
/// installer and forwards the system confirmation dialog. Declared with android:process=":offline"
/// in the merged manifest so Mono is initialised by the host's MonoRuntimeProvider.
/// </summary>
[Activity(Name = "com.startrack.offline.server.UpdateInstallActivity", Exported = false,
    LaunchMode = LaunchMode.SingleTop, Theme = "@android:style/Theme.Translucent.NoTitleBar")]
public class UpdateInstallActivity : Activity
{
    public const string ExtraSessionId = "session_id";
    /// <summary>When true, show an in-app ready dialog first instead of committing immediately.</summary>
    public const string ExtraPrompt = "prompt";
    private const string ResultAction = "com.startrack.offline.APK_UPDATE_RESULT";

    private ResultReceiver? _receiver;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var sessionId = Intent?.GetIntExtra(ExtraSessionId, -1) ?? -1;
        if (sessionId < 0)
        {
            var ready = ApkUpdateManager.ReadReady(this);
            if (ready != null) sessionId = ready.SessionId;
        }
        if (sessionId < 0)
        {
            Toast.MakeText(this, "更新信息已失效，请重新打开游戏后再试", ToastLength.Long)?.Show();
            Finish();
            return;
        }

        if (Intent?.GetBooleanExtra(ExtraPrompt, false) == true)
        {
            ShowReadyPrompt(sessionId);
            return;
        }

        CommitSession(sessionId);
    }

    private void ShowReadyPrompt(int sessionId)
    {
        var ready = ApkUpdateManager.ReadReady(this);
        var versionName = ready?.VersionName ?? "";
        var versionCode = ready?.VersionCode ?? 0;
        var patchMb = ready != null ? ready.PatchBytes / 1048576.0 : 0;

        var root = new FrameLayout(this);
        root.SetBackgroundColor(Color.Argb(150, 0, 0, 0));
        root.LayoutParameters = new ViewGroup.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent);

        var card = new LinearLayout(this) { Orientation = Orientation.Vertical };
        var bg = new GradientDrawable();
        bg.SetColor(Color.Argb(255, 24, 29, 40));
        bg.SetCornerRadius(Dp(14));
        bg.SetStroke(Dp(1), Color.Argb(120, 111, 156, 255));
        card.Background = bg;
        card.SetPadding(Dp(22), Dp(18), Dp(22), Dp(14));
        var cardLp = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
        {
            Gravity = GravityFlags.Center,
            LeftMargin = Dp(24),
            RightMargin = Dp(24),
        };
        root.AddView(card, cardLp);

        var title = new TextView(this);
        title.Text = "星之轨迹 新版本已就绪";
        title.SetTextColor(Color.White);
        title.SetTextSize(ComplexUnitType.Sp, 18f);
        title.SetTypeface(title.Typeface, TypefaceStyle.Bold);
        card.AddView(title, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));

        var body = new TextView(this);
        var versionLabel = string.IsNullOrEmpty(versionName) ? "" : $" v{versionName}";
        body.Text = $"新版本{versionLabel}（vc{versionCode}）已下载并校验完成。\n" +
                    $"增量包 {patchMb:F1} MB\n" +
                    "覆盖安装不会清除存档。";
        body.SetTextColor(Color.Argb(255, 210, 218, 232));
        body.SetTextSize(ComplexUnitType.Sp, 14f);
        body.SetLineSpacing(Dp(4), 1f);
        var bodyLp = new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
        {
            TopMargin = Dp(10),
        };
        card.AddView(body, bodyLp);

        var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        var rowLp = new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        {
            TopMargin = Dp(16),
        };
        card.AddView(row, rowLp);

        var later = new Button(this) { Text = "稍后" };
        var laterLp = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
        {
            RightMargin = Dp(6),
        };
        row.AddView(later, laterLp);

        var install = new Button(this) { Text = "立即安装" };
        var installLp = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
        {
            LeftMargin = Dp(6),
        };
        row.AddView(install, installLp);

        later.Click += (_, _) => Finish();
        install.Click += (_, _) =>
        {
            install.Enabled = false;
            later.Enabled = false;
            CommitSession(sessionId);
        };

        SetContentView(root);
    }

    private int Dp(int value) =>
        (int)(value * (Resources?.DisplayMetrics?.Density ?? 1f) + 0.5f);

    private void CommitSession(int sessionId)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(26) && PackageManager?.CanRequestPackageInstalls() != true)
        {
            // Android 8+: self-update needs the per-source "install unknown apps" toggle. The
            // PackageInstaller session stays open; tapping the notification again continues here.
            Toast.MakeText(this, "请打开「允许来自此来源的应用」，返回后再点一次更新通知", ToastLength.Long)?.Show();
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

        _receiver = new ResultReceiver(this);
        var filter = new IntentFilter(ResultAction);
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
            RegisterReceiver(_receiver, filter, ReceiverFlags.NotExported);
        else
            RegisterReceiver(_receiver, filter);
        new Thread(() => Commit(sessionId)) { IsBackground = true, Name = "apk-update-install" }.Start();
    }

    private void Commit(int sessionId)
    {
        try
        {
            var installer = PackageManager!.PackageInstaller!;
            using (var session = installer.OpenSession(sessionId) ??
                                 throw new InvalidOperationException("安装会话不存在或已失效"))
            {
                var resultIntent = new Intent(ResultAction).SetPackage(PackageName);
                var flags = PendingIntentFlags.UpdateCurrent;
                if (OperatingSystem.IsAndroidVersionAtLeast(31)) flags |= PendingIntentFlags.Mutable;
                var pending = PendingIntent.GetBroadcast(this, 2002, resultIntent, flags) ??
                              throw new InvalidOperationException("无法创建安装结果回调");
                session.Commit(pending.IntentSender!);
            }
            CancelUpdateNotification();
            // Safety net: if the system never calls back, do not keep an invisible activity around.
            _ = Task.Delay(TimeSpan.FromMinutes(2)).ContinueWith(_ =>
                RunOnUiThread(() => { if (!IsFinishing) Finish(); }));
        }
        catch (Exception ex)
        {
            Log.Error("StartTrackOffline", "apk update commit: " + ex);
            RunOnUiThread(() =>
            {
                Toast.MakeText(this, "无法启动安装，请重新打开游戏后再试", ToastLength.Long)?.Show();
                ApkUpdateManager.ClearReady(this);
                Finish();
            });
        }
    }

    private void CancelUpdateNotification()
    {
        try
        {
            var manager = (NotificationManager)GetSystemService(NotificationService)!;
            manager.Cancel(OfflineService.ApkUpdateNotificationId);
        }
        catch { /* best effort */ }
    }

    private void OnInstallResult(int status, Intent? intent)
    {
        if (status == (int)PackageInstallStatus.PendingUserAction)
        {
            // System hands us the confirmation dialog Intent; forward it from this foreground activity.
            var confirm = OperatingSystem.IsAndroidVersionAtLeast(33)
                ? intent?.GetParcelableExtra(Intent.ExtraIntent, Java.Lang.Class.FromType(typeof(Intent))) as Intent
                : intent?.GetParcelableExtra(Intent.ExtraIntent) as Intent;
            if (confirm != null)
            {
                confirm.AddFlags(ActivityFlags.NewTask);
                try { StartActivity(confirm); }
                catch (Exception ex) { Log.Error("StartTrackOffline", "start update confirm: " + ex); }
            }
            Finish();
            return;
        }

        if (status == 0)
        {
            ApkUpdateManager.ClearReady(this);
            Finish();
            return;
        }

        var message = intent?.GetStringExtra(PackageInstaller.ExtraStatusMessage) ?? "";
        Log.Warn("StartTrackOffline", $"apk update install status {status}: {message}");
        if (status == (int)PackageInstallStatus.FailureConflict ||
            status == (int)PackageInstallStatus.FailureInvalid ||
            status == (int)PackageInstallStatus.FailureAborted ||
            status == (int)PackageInstallStatus.FailureBlocked)
        {
            // Session is dead after a failure/cancel; clear it so the next launch downloads again.
            ApkUpdateManager.ClearReady(this);
        }
        RunOnUiThread(() =>
        {
            Toast.MakeText(this, status == (int)PackageInstallStatus.FailureAborted
                ? "已取消更新" : "更新未完成，请重新打开游戏后再试", ToastLength.Long)?.Show();
            Finish();
        });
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

    private sealed class ResultReceiver : BroadcastReceiver
    {
        private readonly UpdateInstallActivity _owner;

        public ResultReceiver(UpdateInstallActivity owner) => _owner = owner;

        public override void OnReceive(Context? context, Intent? intent)
        {
            if (intent == null) return;
            var status = intent.GetIntExtra(PackageInstaller.ExtraStatus, -1);
            _owner.OnInstallResult(status, intent);
        }
    }
}