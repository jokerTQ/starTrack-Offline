using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace StarTrack.Offline;

public sealed record PatchUpdateOutcome(bool Updated, string Message);

/// <summary>
/// Layer-1 resource hot update: checks the manifest published on the repo's <c>patch</c> branch
/// (a JSON snapshot of patchroot/assets + the assets/data overlays) and downloads only the files
/// whose sha256 differs from the local tree. Changed files live as assets on prerelease
/// <c>patch-r&lt;revision&gt;</c> releases; the manifest carries each changed entry's (tag, asset).
///
/// The client already re-fetches holder/assetbundleHolder.unity3d from the local /patch server on
/// every launch and asks for versioned bundle names from the holder, so updating the host's
/// patchroot tree is all that is needed: on the next game launch the client pulls the new holder
/// and the one or two changed bundles from 127.0.0.1:8090.
///
/// Apply order keeps the old tree usable until the very end: all regular files first (new
/// versioned bundle names are additive), then holder/assetbundleHolder.unity3d, and only then
/// holder/holderVersion.txt (the commit point the host itself uses to tell the tree's vintage).
/// </summary>
public sealed class PatchUpdater
{
    public const string DefaultManifestUrl =
        "https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/patch/manifest.json";

    private static readonly string[] FallbackManifestUrls =
    {
        DefaultManifestUrl,
        "https://github.com/jokerTQ/starTrack-Offline/raw/patch/manifest.json",
    };

    private const int SupportedSchema = 1;
    private const string RevisionFileName = "patch.revision";
    private const string UpdateDirName = ".update";
    private const string SourceOverrideFileName = "patch-source.txt";
    private const int MaxManifestChars = 8 * 1024 * 1024;
    private const long SpaceReserveBytes = 64L * 1024 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly string _filesDir;
    private readonly string _externalDir;
    private readonly Action<string> _log;

    public PatchUpdater(string filesDir, string externalDir, Action<string> log)
    {
        _filesDir = filesDir;
        _externalDir = externalDir;
        _log = log;
    }

    public async Task<PatchUpdateOutcome> RunAsync(
        string assetsDir,
        string dataDir,
        string clientVersion,
        Action<string>? progress,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(assetsDir) || !Directory.Exists(assetsDir))
            return new PatchUpdateOutcome(false, "");

        var root = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(assetsDir)));
        if (string.IsNullOrEmpty(root)) return new PatchUpdateOutcome(false, "bad patch assets dir");

        var applied = ReadAppliedRevision(root);
        var localHolder = ReadHolderVersion(assetsDir);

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
            return new PatchUpdateOutcome(false, $"manifest schema {manifest.Schema} not supported");
        if (!string.IsNullOrEmpty(manifest.ClientVersion) && manifest.ClientVersion != clientVersion)
            return new PatchUpdateOutcome(false,
                $"manifest is for client {manifest.ClientVersion}, this APK is {clientVersion}; skipped");
        if (manifest.Revision <= applied)
            return new PatchUpdateOutcome(false, "");
        // A newer APK (or a newer local hot-update) must never be rolled back by an older manifest.
        if (localHolder > 0 && manifest.HolderVersion > 0 && manifest.HolderVersion < localHolder)
            return new PatchUpdateOutcome(false,
                $"local patch tree holder {localHolder} is newer than manifest {manifest.HolderVersion}; skipped");

        var fileItems = new List<DownloadItem>();
        var overlayItems = new List<DownloadItem>();
        var baselineMissing = new List<string>();

        foreach (var entry in manifest.Files ?? new List<PatchFileEntry>())
        {
            var rel = NormalizeRelativePath(entry.Path);
            if (rel == null) throw new InvalidDataException("manifest file path rejected: " + entry.Path);
            var dest = Path.Combine(assetsDir, rel.Replace('/', Path.DirectorySeparatorChar));
            if (string.IsNullOrEmpty(entry.Tag) || string.IsNullOrEmpty(entry.Asset))
            {
                // Baseline entry: shipped inside the APK's embedded patchroot, no downloadable blob.
                if (!File.Exists(dest)) baselineMissing.Add(rel);
                continue;
            }
            if (await MatchesLocalAsync(dest, entry.Size, entry.Sha256, ct).ConfigureAwait(false)) continue;
            fileItems.Add(new DownloadItem(entry, rel, dest, false));
        }

        foreach (var entry in manifest.Overlays ?? new List<PatchFileEntry>())
        {
            var name = entry.Path;
            if (string.IsNullOrEmpty(name) || name != Path.GetFileName(name) ||
                name.IndexOfAny(new[] { '/', '\\' }) >= 0 || name.Contains("..") ||
                name.StartsWith('.'))
                throw new InvalidDataException("manifest overlay path rejected: " + entry.Path);
            var dest = Path.Combine(dataDir, name);
            if (string.IsNullOrEmpty(entry.Tag) || string.IsNullOrEmpty(entry.Asset))
            {
                if (!File.Exists(dest)) baselineMissing.Add("data/" + name);
                continue;
            }
            if (await MatchesLocalAsync(dest, entry.Size, entry.Sha256, ct).ConfigureAwait(false)) continue;
            overlayItems.Add(new DownloadItem(entry, name, dest, true));
        }

        if (baselineMissing.Count > 0)
        {
            _log($"patch update r{manifest.Revision}: {baselineMissing.Count} baseline file(s) not present locally: " +
                 string.Join(", ", baselineMissing.Take(8)));
            // Missing holder files would leave the tree unusable; never commit an update on top of that.
            if (baselineMissing.Any(p => p.StartsWith("holder/", StringComparison.Ordinal)))
                throw new InvalidDataException("local patch tree is missing holder files: " +
                                               string.Join(", ", baselineMissing.Where(p => p.StartsWith("holder/", StringComparison.Ordinal))));
        }

        var allItems = new List<DownloadItem>(fileItems.Count + overlayItems.Count);
        allItems.AddRange(fileItems);
        allItems.AddRange(overlayItems);
        if (allItems.Count == 0)
        {
            // Nothing to fetch: revision-only bump (metadata) — record it so the next launch stays quiet.
            WriteAppliedRevision(root, manifest.Revision);
            return new PatchUpdateOutcome(false, $"patch manifest r{manifest.Revision} has no changed files");
        }

        var baseUrl = manifest.DownloadBase;
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new InvalidDataException("manifest has downloadable files but no downloadBase");

        var totalBytes = allItems.Sum(i => i.Entry.Size);
        EnsureFreeSpace(root, totalBytes);

        var updateDir = Path.Combine(root, UpdateDirName);
        if (Directory.Exists(updateDir)) Directory.Delete(updateDir, true);
        Directory.CreateDirectory(updateDir);
        Directory.CreateDirectory(dataDir);

        try
        {
            var staged = new List<DownloadItem>(allItems.Count);
            var done = 0;
            var totalMb = totalBytes / 1048576.0;
            foreach (var item in allItems)
            {
                ct.ThrowIfCancellationRequested();
                done++;
                progress?.Invoke($"正在下载资源更新 {done}/{allItems.Count}（共 {totalMb:F1} MB）");
                var sha = item.Entry.Sha256!.ToLowerInvariant();
                // Overlays live under FilesDir/data, which may be a different mount than the external
                // patchroot; stage the temp file in the destination directory so the commit is a
                // same-directory rename (File.Move never has to cross filesystems).
                var tmp = item.IsOverlay
                    ? Path.Combine(dataDir, ".stg-" + sha + ".part")
                    : Path.Combine(updateDir, sha + ".part");
                var url = ResolveBlobUrl(baseUrl, item.Entry.Tag!, item.Entry.Asset!);
                await DownloadVerifiedAsync(http, url, tmp, item.Entry, ct).ConfigureAwait(false);
                item.TempPath = tmp;
                staged.Add(item);
            }

            // Apply: regular files → holder bundle → holderVersion.txt (commit point) → overlays → revision.
            foreach (var item in staged.Where(i => !i.IsOverlay)
                         .OrderBy(i => HolderRank(i.RelativePath)))
            {
                var dir = Path.GetDirectoryName(item.Dest);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.Move(item.TempPath!, item.Dest, overwrite: true);
            }

            foreach (var item in staged.Where(i => i.IsOverlay))
            {
                Directory.CreateDirectory(dataDir);
                File.Move(item.TempPath!, item.Dest, overwrite: true);
            }

            WriteAppliedRevision(root, manifest.Revision);
        }
        finally
        {
            try { if (Directory.Exists(updateDir)) Directory.Delete(updateDir, true); } catch { /* best effort */ }
            try
            {
                foreach (var leftover in Directory.GetFiles(dataDir, ".stg-*.part"))
                    File.Delete(leftover);
            }
            catch { /* best effort */ }
        }

        var summary = $"资源更新 r{manifest.Revision} 已下载（{allItems.Count} 个文件，{totalBytes / 1048576.0:F1} MB），重启游戏后生效";
        return new PatchUpdateOutcome(true, summary);
    }

    private static int HolderRank(string relativePath)
    {
        var p = relativePath.Replace('\\', '/');
        if (p.Equals("holder/holderVersion.txt", StringComparison.OrdinalIgnoreCase)) return 2;
        if (p.StartsWith("holder/", StringComparison.OrdinalIgnoreCase)) return 1;
        return 0;
    }

    private static string? NormalizeRelativePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        if (path.StartsWith('/') || path.StartsWith('\\') || path.Contains(':')) return null;
        var parts = path.Replace('\\', '/').Split('/');
        foreach (var part in parts)
        {
            if (part.Length == 0 || part == "." || part == "..") return null;
        }
        return string.Join('/', parts);
    }

    private static string ResolveBlobUrl(string baseUrl, string tag, string asset)
    {
        var b = baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/";
        return b + Uri.EscapeDataString(tag) + "/" + Uri.EscapeDataString(asset);
    }

    private static async Task<bool> MatchesLocalAsync(string path, long size, string? sha256, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(sha256)) return false;
        try
        {
            var fi = new FileInfo(path);
            if (!fi.Exists) return false;
            if (size > 0 && fi.Length != size) return false;
            await using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 131072, useAsync: true);
            var hash = await SHA256.HashDataAsync(fs, ct).ConfigureAwait(false);
            return Convert.ToHexString(hash).Equals(sha256, StringComparison.OrdinalIgnoreCase);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return false;
        }
    }

    private static void EnsureFreeSpace(string root, long neededBytes)
    {
        long available;
        try { available = new Android.OS.StatFs(root).AvailableBytes; }
        catch { return; /* cannot query: let the write fail loudly if the disk really is full */ }
        var required = neededBytes + SpaceReserveBytes;
        if (available < required)
            throw new IOException(
                $"存储空间不足：本次资源更新需 {neededBytes / 1048576.0:F1} MB（另留 64 MB 余量），可用 {available / 1048576.0:F1} MB");
    }

    private async Task DownloadVerifiedAsync(HttpClient http, string url, string tempPath, PatchFileEntry entry, CancellationToken ct)
    {
        using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        reqCts.CancelAfter(TimeSpan.FromMinutes(15));
        var token = reqCts.Token;

        using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} ({url})", null, resp.StatusCode);
        if (resp.Content.Headers.ContentLength is long declared && entry.Size > 0 && declared != entry.Size)
            throw new InvalidDataException($"size mismatch for {entry.Path}: header {declared}, manifest {entry.Size}");

        using (var src = await resp.Content.ReadAsStreamAsync(token).ConfigureAwait(false))
        using (var dst = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 131072, useAsync: true))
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
            }
            await dst.FlushAsync(token).ConfigureAwait(false);
            var got = Convert.ToHexString(sha.GetHashAndReset()).ToLowerInvariant();
            if (entry.Size > 0 && total != entry.Size)
                throw new InvalidDataException($"size mismatch for {entry.Path}: got {total} bytes, manifest {entry.Size}");
            if (!got.Equals(entry.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"sha256 mismatch for {entry.Path}: got {got}, manifest {entry.Sha256}");
        }
    }

    private async Task<PatchManifest> FetchManifestAsync(HttpClient http, CancellationToken ct)
    {
        var candidates = CandidateManifestUrls();
        Exception? last = null;
        foreach (var candidate in candidates)
        {
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri)) continue;
            try
            {
                using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                reqCts.CancelAfter(TimeSpan.FromSeconds(8));
                using var resp = await http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, reqCts.Token).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    throw new HttpRequestException($"HTTP {(int)resp.StatusCode} ({candidate})", null, resp.StatusCode);
                var text = await resp.Content.ReadAsStringAsync(reqCts.Token).ConfigureAwait(false);
                if (text.Length > MaxManifestChars) throw new InvalidDataException("manifest too large");
                var manifest = JsonSerializer.Deserialize<PatchManifest>(text, JsonOptions);
                if (manifest == null) throw new InvalidDataException("empty manifest");
                return manifest;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                last = ex;
                _log($"patch manifest {candidate} failed: {ex.GetType().Name}: {ex.Message}");
            }
        }
        throw new IOException("无法获取资源更新清单" + (last != null ? "：" + last.Message : ""), last);
    }

    private IEnumerable<string> CandidateManifestUrls()
    {
        // A local override file (one URL per line) lets a mirror or a LAN test server replace GitHub
        // without rebuilding the APK. External files dir first so adb push works without root.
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

    private static int ReadAppliedRevision(string root)
    {
        try
        {
            var path = Path.Combine(root, RevisionFileName);
            if (!File.Exists(path)) return 0;
            return int.TryParse(File.ReadAllText(path).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : 0;
        }
        catch
        {
            return 0;
        }
    }

    private static void WriteAppliedRevision(string root, int revision)
    {
        try { File.WriteAllText(Path.Combine(root, RevisionFileName), revision.ToString(CultureInfo.InvariantCulture)); }
        catch { /* non-fatal: next launch just re-checks */ }
    }

    private static int ReadHolderVersion(string assetsDir)
    {
        try
        {
            var text = File.ReadAllText(Path.Combine(assetsDir, "holder", "holderVersion.txt")).Trim();
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : 0;
        }
        catch
        {
            return 0;
        }
    }

    private sealed class DownloadItem
    {
        public DownloadItem(PatchFileEntry entry, string relativePath, string dest, bool isOverlay)
        {
            Entry = entry;
            RelativePath = relativePath;
            Dest = dest;
            IsOverlay = isOverlay;
        }

        public PatchFileEntry Entry { get; }
        public string RelativePath { get; }
        public string Dest { get; }
        public bool IsOverlay { get; }
        public string? TempPath { get; set; }
    }

    private sealed class PatchManifest
    {
        public int Schema { get; set; }
        public int Revision { get; set; }
        public string? ClientVersion { get; set; }
        public int HolderVersion { get; set; }
        public string? DownloadBase { get; set; }
        public string? GeneratedAt { get; set; }
        public List<PatchFileEntry>? Files { get; set; }
        public List<PatchFileEntry>? Overlays { get; set; }
    }

    private sealed class PatchFileEntry
    {
        public string? Path { get; set; }
        public long Size { get; set; }
        public string? Sha256 { get; set; }
        public string? Tag { get; set; }
        public string? Asset { get; set; }
    }
}