using System.Text.Json;

namespace StarTrack.Offline;

/// <summary>
/// Thread-safe snapshot of the Layer-2 APK update pipeline, exposed to the Unity client over
/// <c>GET /apk-update/status</c> so it can render an in-game progress banner and "ready to
/// install" dialog instead of relying only on the Android notification.
/// </summary>
public sealed class ApkUpdateStatus
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly object _gate = new();
    private readonly Snapshot _snapshot = new();

    public void SetChecking(int installedVersionCode, string installedVersionName)
    {
        lock (_gate)
        {
            _snapshot.State = "checking";
            _snapshot.InstalledVersionCode = installedVersionCode;
            _snapshot.InstalledVersionName = installedVersionName ?? "";
            _snapshot.VersionCode = 0;
            _snapshot.VersionName = "";
            _snapshot.Tag = "";
            _snapshot.PatchBytes = 0;
            _snapshot.DownloadedBytes = 0;
            _snapshot.ApkBytes = 0;
            _snapshot.Percent = 0;
            _snapshot.PhasePercent = 0;
            _snapshot.Message = "正在检查更新…";
            _snapshot.SessionId = -1;
            _snapshot.CanInstall = false;
            Touch();
        }
    }

    public void SetDownloading(int percent, long downloadedBytes, long patchBytes,
        int versionCode, string versionName, string tag, long apkBytes, string message)
    {
        lock (_gate)
        {
            _snapshot.State = "downloading";
            _snapshot.VersionCode = versionCode;
            _snapshot.VersionName = versionName ?? "";
            _snapshot.Tag = tag ?? "";
            _snapshot.PatchBytes = patchBytes;
            _snapshot.DownloadedBytes = downloadedBytes;
            _snapshot.ApkBytes = apkBytes;
            _snapshot.Percent = Clamp(percent);
            _snapshot.PhasePercent = Clamp(percent);
            _snapshot.Message = message ?? "";
            _snapshot.CanInstall = false;
            Touch();
        }
    }

    public void SetApplying(int percent, long doneBytes, long totalBytes,
        int versionCode, string versionName, string tag, long patchBytes, long apkBytes, string message)
    {
        lock (_gate)
        {
            _snapshot.State = "applying";
            _snapshot.VersionCode = versionCode;
            _snapshot.VersionName = versionName ?? "";
            _snapshot.Tag = tag ?? "";
            _snapshot.PatchBytes = patchBytes;
            _snapshot.DownloadedBytes = patchBytes;
            _snapshot.ApkBytes = apkBytes;
            _snapshot.Percent = Clamp(percent);
            _snapshot.PhasePercent = Clamp(percent);
            _snapshot.Message = message ?? "";
            _snapshot.CanInstall = false;
            Touch();
        }
    }

    public void SetReady(ApkUpdateReady info, string message)
    {
        lock (_gate)
        {
            _snapshot.State = "ready";
            _snapshot.VersionCode = info.VersionCode;
            _snapshot.VersionName = info.VersionName ?? "";
            _snapshot.PatchBytes = info.PatchBytes;
            _snapshot.DownloadedBytes = info.PatchBytes;
            _snapshot.ApkBytes = info.ApkSize;
            _snapshot.Percent = 100;
            _snapshot.PhasePercent = 100;
            _snapshot.Message = message ?? "";
            _snapshot.SessionId = info.SessionId;
            _snapshot.CanInstall = true;
            Touch();
        }
    }

    public void SetUpToDate()
    {
        lock (_gate)
        {
            _snapshot.State = "up_to_date";
            _snapshot.Percent = 0;
            _snapshot.PhasePercent = 0;
            _snapshot.Message = "";
            _snapshot.SessionId = -1;
            _snapshot.CanInstall = false;
            Touch();
        }
    }

    public void SetError(string message)
    {
        lock (_gate)
        {
            _snapshot.State = "error";
            _snapshot.Message = message ?? "";
            _snapshot.CanInstall = false;
            Touch();
        }
    }

    public string ToJson()
    {
        lock (_gate)
        {
            return JsonSerializer.Serialize(_snapshot, JsonOptions);
        }
    }

    private void Touch() => _snapshot.UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private static int Clamp(int value) => value < 0 ? 0 : value > 100 ? 100 : value;

    private sealed class Snapshot
    {
        public string State { get; set; } = "idle";
        public int InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; } = "";
        public int VersionCode { get; set; }
        public string VersionName { get; set; } = "";
        public string Tag { get; set; } = "";
        public long PatchBytes { get; set; }
        public long DownloadedBytes { get; set; }
        public long ApkBytes { get; set; }
        public int Percent { get; set; }
        public int PhasePercent { get; set; }
        public string Message { get; set; } = "";
        public int SessionId { get; set; } = -1;
        public bool CanInstall { get; set; }
        public long UpdatedAt { get; set; }
    }
}