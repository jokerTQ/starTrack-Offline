using Android.App;
using Android.Util;
using Android.Widget;
using Android.OS;

namespace StarTrack.Offline;

[Activity(Label = "StarTrack 离线服务", MainLauncher = true, Exported = true)]
public class MainActivity : Activity
{
    private TextView? _status;
    private OfflineServerRuntime? _runtime;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        _status = new TextView(this)
        {
            Text = "StarTrack 离线服务启动中…",
            TextSize = 15,
        };
        _status.SetPadding(24, 24, 24, 24);
        SetContentView(_status);

        var thread = new Thread(async () =>
        {
            try
            {
                var runtime = new OfflineServerRuntime(this);
                _runtime = runtime;
                await runtime.StartAsync();
                RunOnUiThread(() => _status!.Text = runtime.Describe());
            }
            catch (Exception ex)
            {
                Log.Error("StarTrackOffline", ex.ToString());
                RunOnUiThread(() => _status!.Text = "启动失败:\n" + ex);
            }
        })
        { IsBackground = true };
        thread.Start();
    }

    protected override void OnDestroy()
    {
        _runtime?.Dispose();
        _runtime = null;
        base.OnDestroy();
    }
}