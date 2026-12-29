using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace StarTrack.Offline;

/// <summary>State saved once a patched APK has been streamed into a PackageInstaller session.</summary>
public sealed record ApkUpdateReady(
    int VersionCode,
    string VersionName,
    int SessionId,
    long PatchBytes,
    long ApkSize);

public sealed record ApkUpdateOutcome(bool Ready, string Message, ApkUpdateReady? ReadyInfo = null);

/// <summary>
/// Layer-2 APK incremental update: checks the <c>apk-update.json</c> manifest on the repo's
/// <c>update</c> branch. When a newer versionCode exists, prefers the STP2 universal patch
/// (<c>universal</c>, works from any historical version via entry fingerprints) and falls back to
/// a per-version STP1 delta in <c>patches</c>. Downloads the patch, applies it to the installed
/// base.apk straight into a PackageInstaller full-install session (verified by sha256), then lets
/// <see cref="OfflineService"/> post a tap-to-install notification. Tapping it opens
/// <see cref="UpdateInstallActivity"/>, which commits the session to the system installer; the user
/// confirms once and the app is replaced in place, keeping data/saves (same package + signature).
/// </summary>
public sealed class ApkUpdateManager
{
    public const string DefaultManifestUrl =
        "https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/update/apk-update.json";

    private static readonly string[] FallbackManifestUrls =
    {
        DefaultManifestUrl,
        "https://github.com/jokerTQ/starTrack-Offline/raw/update/apk-update.json",
    };

    public const string UpdateDirName = "apk-update";
    private const string ReadyFileName = "ready.json";
    private const string InProgressFileName = "inprogress.txt";
    private const string SourceOverrideFileName = "update-source.txt";
    private const int SupportedSchema = 1;
    private const int MaxManifestChars = 2 * 1024 * 1024;
    private const long SpaceReserveBytes = 256L * 1024 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly Context _context;
    private readonly string _filesDir;
    private readonly string _externalDir;
    private readonly Action<string> _log;

    public ApkUpdateManager(Context context, string filesDir, string externalDir, Action<string> log)
    {
        _context = context;
        _filesDir = filesDir;
        _externalDir = externalDir;
        _log = log;
    }

    public static string UpdateDir(Context ctx) => Path.Combine(ctx.FilesDir!.AbsolutePath, UpdateDirName);

    public static string ReadyFilePath(Context ctx) => Path.Combine(UpdateDir(ctx), ReadyFileName);

    public static ApkUpdateReady? ReadReady(Context ctx)
    {
        try
        {
            var path = ReadyFilePath(ctx);
            if (!File.Exists(path)) return null;
            return JsonSerializer.Deserialize<ApkUpdateReady>(File.ReadAllText(path), JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public static void ClearReady(Context ctx)
    {
        try { File.Delete(ReadyFilePath(ctx)); } catch { /* best effort */ }
    }

    public async Task<ApkUpdateOutcome> RunAsync(
        int currentVersionCode,
        string currentVersionName,
        Action<string>? progress,
        ApkUpdateStatus? status,
        CancellationToken ct)
    {
        Directory.CreateDirectory(_filesDir);
        var dir = Path.Combine(_filesDir, UpdateDirName);
        Directory.CreateDirectory(dir);

        var installer = _context.PackageManager?.PackageInstaller;
        if (installer == null) return new ApkUpdateOutcome(false, "PackageInstaller unavailable");

        // 1. A previously prepared session? Re-announce it (e.g. process restarted while waiting for
        //    the user to tap the notification) unless the app already moved past that version.
        var existingReady = ReadReadyFile(dir);
        if (existingReady != null)
        {
            if (existingReady.VersionCode > currentVersionCode && SessionExists(installer, existingReady.SessionId))
            {
                status?.SetReady(existingReady,
                    $"新版本 {existingReady.VersionName}（{existingReady.VersionCode}）已就绪（增量 {FormatMb(existingReady.PatchBytes)}）");
                return new ApkUpdateOutcome(true,
                    $"新版本 {existingReady.VersionName}（{existingReady.VersionCode}）已就绪（增量 {FormatMb(existingReady.PatchBytes)}）",
                    existingReady);
            }
            AbandonQuietly(installer, existingReady.SessionId);
            TryDelete(Path.Combine(dir, ReadyFileName));
        }

        // 2. Clean up a session left half-written by a killed process and stale temp patches.
        var inProgressPath = Path.Combine(dir, InProgressFileName);
        if (File.Exists(inProgressPath))
        {
            try
            {
                if (int.TryParse(File.ReadAllText(inProgressPath).Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out var staleSession))
                    AbandonQuietly(installer, staleSession);
            }
            catch { /* ignore */ }
            TryDelete(inProgressPath);
        }
        try
        {
            foreach (var leftover in Directory.GetFiles(dir, "*.part")) TryDelete(leftover);
            foreach (var leftover in Directory.GetFiles(dir, "*.stap")) TryDelete(leftover);
        }
        catch { /* best effort */ }

        using var http = new HttpClient(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            AllowAutoRedirect = true,
        })
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };

        var manifest = await FetchManifestAsync(http, ct).ConfigureAwait(false);
        if (manifest.Schema != SupportedSchema)
            return new ApkUpdateOutcome(false, $"apk-update schema {manifest.Schema} not supported");
        if (!string.IsNullOrEmpty(manifest.Package) &&
            !string.Equals(manifest.Package, _context.PackageName, StringComparison.Ordinal))
            return new ApkUpdateOutcome(false, $"apk-update is for {manifest.Package}, this app is {_context.PackageName}");
        if (manifest.VersionCode <= currentVersionCode)
            return new ApkUpdateOutcome(false, "");
        if (manifest.Apk == null || string.IsNullOrWhiteSpace(manifest.Apk.Url) ||
            string.IsNullOrWhiteSpace(manifest.Apk.Sha256) || manifest.Apk.Size <= 0)
            return new ApkUpdateOutcome(false, $"apk-update v{manifest.VersionCode}: missing apk descriptor");

        var sourceApk = _context.ApplicationInfo?.SourceDir;
        if (string.IsNullOrEmpty(sourceApk) || !File.Exists(sourceApk))
            return new ApkUpdateOutcome(false, "cannot locate installed base.apk");

        // Prefer the single STP2 universal patch (works from any historical version); fall back
        // to a per-version STP1 delta for older manifests.
        var universal = manifest.Universal != null &&
                        !string.IsNullOrWhiteSpace(manifest.Universal.Url) &&
                        !string.IsNullOrWhiteSpace(manifest.Universal.Sha256) &&
                        manifest.Universal.Size > 0;
        string patchUrl;
        string patchSha;
        long patchSize;
        int patchFromCode;
        if (universal)
        {
            patchUrl = manifest.Universal!.Url!;
            patchSha = manifest.Universal!.Sha256!;
            patchSize = manifest.Universal!.Size;
            patchFromCode = 0;
        }
        else
        {
            var legacyPatch = manifest.Patches?.FirstOrDefault(p =>
                p.FromVersionCode == currentVersionCode && !string.IsNullOrWhiteSpace(p.Url) &&
                !string.IsNullOrWhiteSpace(p.Sha256) && p.Size > 0);
            if (legacyPatch == null)
                return new ApkUpdateOutcome(false,
                    $"发现新版本 {manifest.VersionCode}，但没有当前版本 {currentVersionCode} 的增量补丁（需手动下载完整 APK）");

            if (legacyPatch.FromSize > 0 && new FileInfo(sourceApk).Length != legacyPatch.FromSize)
                return new ApkUpdateOutcome(false,
                    $"已安装 APK 大小 {new FileInfo(sourceApk).Length} 与补丁基线 {legacyPatch.FromSize} 不一致，跳过增量更新");
            patchUrl = legacyPatch.Url!;
            patchSha = legacyPatch.Sha256!;
            patchSize = legacyPatch.Size;
            patchFromCode = legacyPatch.FromVersionCode;
        }

        var patchPath = Path.Combine(dir,
            $"apk-{(universal ? "any" : patchFromCode.ToString(CultureInfo.InvariantCulture))}-to-{manifest.VersionCode}.stap");
        var partPath = patchPath + ".part";
        try
        {
            EnsureFreeSpace(_filesDir, manifest.Apk.Size + patchSize + SpaceReserveBytes);

            status?.SetDownloading(0, 0, patchSize, manifest.VersionCode, manifest.VersionName ?? "",
                manifest.Tag ?? "", manifest.Apk.Size, "正在下载增量更新 0%");
            await DownloadVerifiedAsync(http, patchUrl, partPath, patchSize, patchSha, progress, status,
                    manifest.VersionCode, manifest.VersionName ?? "", manifest.Tag ?? "", manifest.Apk.Size, ct)
                .ConfigureAwait(false);
            File.Move(partPath, patchPath, overwrite: true);

            ApkPatchHeader header;
            using (var ps = new FileStream(patchPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536))
                header = ApkPatch.ReadHeader(ps);
            if (header.IsUniversal != universal ||
                (!header.IsUniversal && header.FromVersionCode != currentVersionCode) ||
                header.ToVersionCode != manifest.VersionCode ||
                header.NewSize != manifest.Apk.Size ||
                !header.NewSha256.Equals(manifest.Apk.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("补丁头部与更新清单不一致");

            progress?.Invoke($"正在合成新版本 {manifest.VersionName}…");
            status?.SetApplying(0, 0, manifest.Apk.Size, manifest.VersionCode, manifest.VersionName ?? "",
                manifest.Tag ?? "", patchSize, manifest.Apk.Size, "正在合成新版本 APK 0%");
            var sessionParams = new PackageInstaller.SessionParams(PackageInstallMode.FullInstall);
            var sessionId = installer.CreateSession(sessionParams);
            var sessionMarkerPath = Path.Combine(dir, InProgressFileName);
            File.WriteAllText(sessionMarkerPath, sessionId.ToString(CultureInfo.InvariantCulture));

            try
            {
                using (var session = installer.OpenSession(sessionId) ??
                                     throw new InvalidOperationException("无法打开安装会话"))
                using (var output = session.OpenWrite("base.apk", 0, manifest.Apk.Size))
                using (var oldApk = new FileStream(sourceApk, FileMode.Open, FileAccess.Read, FileShare.Read,
                           1024 * 1024, FileOptions.SequentialScan))
                using (var patchStream = new FileStream(patchPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                           1024 * 1024, FileOptions.SequentialScan))
                {
                    var result = await Task.Run(() => ApkPatch.Apply(
                        oldApk, output, patchStream,
                        (done, total) =>
                        {
                            var pct = total > 0 ? (int)(done * 100 / total) : 0;
                            progress?.Invoke($"正在合成新版本 APK {pct}%");
                            status?.SetApplying(pct, done, total, manifest.VersionCode,
                                manifest.VersionName ?? "", manifest.Tag ?? "", patchSize, manifest.Apk.Size,
                                $"正在合成新版本 APK {pct}%");
                        }, ct), ct).ConfigureAwait(false);
                    session.Fsync(output);
                    if (!result.Sha256.Equals(manifest.Apk.Sha256, StringComparison.OrdinalIgnoreCase) ||
                        result.Size != manifest.Apk.Size)
                        throw new InvalidDataException("合成后的 APK 校验失败");
                }

                TryDelete(sessionMarkerPath);
                var ready = new ApkUpdateReady(
                    manifest.VersionCode,
                    manifest.VersionName ?? "",
                    sessionId,
                    patchSize,
                    manifest.Apk.Size);
                File.WriteAllText(Path.Combine(dir, ReadyFileName), JsonSerializer.Serialize(ready, JsonOptions));
                _log($"apk update prepared: vc={ready.VersionCode} session={ready.SessionId} " +
                     $"patch={patchSize} bytes apk={manifest.Apk.Size} bytes");
                status?.SetReady(ready,
                    $"新版本 {ready.VersionName}（{ready.VersionCode}）已就绪（增量 {FormatMb(patchSize)}）");
                return new ApkUpdateOutcome(true,
                    $"新版本 {ready.VersionName}（{ready.VersionCode}）已就绪（增量 {FormatMb(patchSize)}），点击通知安装",
                    ready);
            }
            catch
            {
                AbandonQuietly(installer, sessionId);
                TryDelete(sessionMarkerPath);
                throw;
            }
        }
        finally
        {
            TryDelete(partPath);
            TryDelete(patchPath);
        }
    }

    private ApkUpdateReady? ReadReadyFile(string dir)
    {
        try
        {
            var path = Path.Combine(dir, ReadyFileName);
            if (!File.Exists(path)) return null;
            return JsonSerializer.Deserialize<ApkUpdateReady>(File.ReadAllText(path), JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static bool SessionExists(PackageInstaller installer, int sessionId)
    {
        try
        {
            using var info = installer.GetSessionInfo(sessionId);
            return info != null;
        }
        catch
        {
            return false;
        }
    }

    private void AbandonQuietly(PackageInstaller installer, int sessionId)
    {
        try { installer.AbandonSession(sessionId); }
        catch { /* already gone */ }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { /* best effort */ }
    }

    private static string FormatMb(long bytes) => $"{bytes / 1048576.0:F1} MB";

    private static void EnsureFreeSpace(string path, long neededBytes)
    {
        long available;
        try { available = new StatFs(path).AvailableBytes; }
        catch { return; /* cannot query: let the write fail loudly if the disk really is full */ }
        if (available < neededBytes)
            throw new IOException(
                $"存储空间不足：增量更新需要约 {neededBytes / 1048576.0:F1} MB（含 256 MB 余量），可用 {available / 1048576.0:F1} MB");
    }

    private async Task DownloadVerifiedAsync(
        HttpClient http, string url, string destPath, long expectedSize, string expectedSha256,
        Action<string>? progress, ApkUpdateStatus? status, int versionCode, string versionName, string tag,
        long apkSize, CancellationToken ct)
    {
        using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        reqCts.CancelAfter(TimeSpan.FromMinutes(10));
        var token = reqCts.Token;

        using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} ({url})", null, resp.StatusCode);
        if (resp.Content.Headers.ContentLength is long declared && declared != expectedSize)
            throw new InvalidDataException($"补丁大小不一致：HTTP {declared}，清单 {expectedSize}");

        var lastPct = -1;
        await using (var src = await resp.Content.ReadAsStreamAsync(token).ConfigureAwait(false))
        await using (var dst = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None,
                         131072, useAsync: true))
        using (var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
        {
            var buffer = new byte[131072];
            long total = 0;
            int n;
            while ((n = await src.ReadAsync(buffer.AsMemory(0, buffer.Length), token).ConfigureAwait(false)) > 0)
            {
                await dst.WriteAsync(buffer.AsMemory(0, n), token).ConfigureAwait(false);
                sha.AppendData(buffer, 0, n);
                total += n;
                if (total > expectedSize)
                    throw new InvalidDataException("补丁下载超出清单大小");
                var pct = expectedSize > 0 ? (int)(total * 100 / expectedSize) : 0;
                if (pct != lastPct)
                {
                    lastPct = pct;
                    progress?.Invoke($"正在下载增量更新 {pct}%");
                    status?.SetDownloading(pct, total, expectedSize, versionCode, versionName, tag, apkSize,
                        $"正在下载增量更新 {pct}%");
                }
            }
            await dst.FlushAsync(token).ConfigureAwait(false);
            var got = Convert.ToHexString(sha.GetHashAndReset()).ToLowerInvariant();
            if (total != expectedSize)
                throw new InvalidDataException($"补丁大小不一致：收到 {total}，清单 {expectedSize}");
            if (!got.Equals(expectedSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"补丁 sha256 不一致：收到 {got}，清单 {expectedSha256}");
        }
    }

    private async Task<ApkUpdateManifest> FetchManifestAsync(HttpClient http, CancellationToken ct)
    {
        Exception? last = null;
        foreach (var candidate in CandidateManifestUrls())
        {
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri)) continue;
            try
            {
                using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                reqCts.CancelAfter(TimeSpan.FromSeconds(8));
                using var resp = await http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, reqCts.Token)
                    .ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    throw new HttpRequestException($"HTTP {(int)resp.StatusCode} ({candidate})", null, resp.StatusCode);
                var text = await resp.Content.ReadAsStringAsync(reqCts.Token).ConfigureAwait(false);
                if (text.Length > MaxManifestChars) throw new InvalidDataException("apk-update manifest too large");
                var manifest = JsonSerializer.Deserialize<ApkUpdateManifest>(text, JsonOptions);
                if (manifest == null) throw new InvalidDataException("empty apk-update manifest");
                return manifest;
            }
            catch (System.OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                last = ex;
                _log($"apk-update manifest {candidate} failed: {ex.GetType().Name}: {ex.Message}");
            }
        }
        throw new IOException("无法获取版本更新清单" + (last != null ? "：" + last.Message : ""), last);
    }

    private IEnumerable<string> CandidateManifestUrls()
    {
        foreach (var dir in new[] { _externalDir, _filesDir })
        {
            try
            {
                var path = Path.Combine(dir, SourceOverrideFileName);
                if (!File.Exists(path)) continue;
                var urls = File.ReadAllLines(path)
                    .Select(l => l.Trim())
                    .Where(l => l.Length > 0 && !l.StartsWith('#'))
                    .ToList();
                if (urls.Count > 0) return urls;
            }
            catch { /* ignore unreadable override */ }
        }
        return FallbackManifestUrls;
    }

    private sealed class ApkUpdateManifest
    {
        public int Schema { get; set; }
        public string? Package { get; set; }
        public int VersionCode { get; set; }
        public string? VersionName { get; set; }
        public string? Tag { get; set; }
        public ApkAsset? Apk { get; set; }
        public ApkAsset? Universal { get; set; }
        public List<ApkPatchEntry>? Patches { get; set; }
    }

    private sealed class ApkAsset
    {
        public string? Url { get; set; }
        public long Size { get; set; }
        public string? Sha256 { get; set; }
    }

    private sealed class ApkPatchEntry
    {
        public int FromVersionCode { get; set; }
        public long FromSize { get; set; }
        public string? FromSha256 { get; set; }
        public string? Url { get; set; }
        public long Size { get; set; }
        public string? Sha256 { get; set; }
    }
}