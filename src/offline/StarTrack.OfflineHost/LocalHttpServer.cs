using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using StarTrack.Server.Pandora;
using StarTrack.Server.Patch;
using StarTrack.Server.WebApi;

namespace StarTrack.Offline;

/// <summary>
/// The client's boot-time HTTP endpoints, served from a loopback <see cref="TcpListener"/> inside
/// the app. It mirrors the routes the original ASP.NET host exposes — the WebApi catch-all,
/// <c>/patch/{**bundle}</c>, <c>/pandora/{**document}</c> and <c>/__health</c> — without dragging
/// Kestrel/ASP.NET Core onto Android.
/// </summary>
public sealed class LocalHttpServer
{
    private static readonly JsonSerializerOptions WebApiJsonOptions = new(JsonSerializerDefaults.General);
    private static readonly byte[] HeaderTerminator = { 13, 10, 13, 10 };

    private readonly WebApiHandler _webApi;
    private readonly ILogger _logger;
    private readonly string _patchRoot; // absolute path, or "" when no tree is staged
    private readonly ApkUpdateStatus _apkUpdateStatus;
    private TcpListener? _listener;

    public int Port { get; private set; }

    public LocalHttpServer(WebApiHandler webApi, ILogger logger, string patchRoot, ApkUpdateStatus apkUpdateStatus)
    {
        _webApi = webApi;
        _logger = logger;
        _patchRoot = string.IsNullOrWhiteSpace(patchRoot) ? "" : Path.GetFullPath(patchRoot);
        _apkUpdateStatus = apkUpdateStatus;
    }

    public void Start(IPAddress address, int port, CancellationToken ct)
    {
        _listener = new TcpListener(address, port);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _logger.LogInformation("http listening on {Address}:{Port}; patch root {Root}", address, Port,
            _patchRoot.Length == 0 ? "(none)" : _patchRoot);
        _ = Task.Run(() => AcceptLoopAsync(ct), ct);
    }

    public void Stop()
    {
        try { _listener?.Stop(); } catch { /* already stopped */ }
    }

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await _listener!.AcceptTcpClientAsync(ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "http accept failed");
                continue;
            }

            _ = Task.Run(() => HandleClientAsync(client, ct), ct);
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        {
            try
            {
                client.NoDelay = true;
                using var stream = client.GetStream();
                await HandleRequestAsync(stream, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { }
            catch (IOException) { /* client hung up first: routine for short-lived requests */ }
            catch (SocketException) { }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "http connection failed");
            }
        }
    }

    private async Task HandleRequestAsync(NetworkStream stream, CancellationToken ct)
    {
        var head = await ReadHeadAsync(stream, ct).ConfigureAwait(false);
        if (head is null) return;

        var (method, target, headers, leftover) = head.Value;
        headers.TryGetValue("content-length", out var contentLengthRaw);
        int.TryParse(contentLengthRaw, out var contentLength);
        var body = await ReadBodyAsync(stream, leftover, contentLength, ct).ConfigureAwait(false);

        var question = target.IndexOf('?');
        var rawPath = question < 0 ? target : target[..question];
        var rawQuery = question < 0 ? "" : target[(question + 1)..];
        var path = Uri.UnescapeDataString(rawPath);
        var host = headers.TryGetValue("host", out var h) && h.Length > 0 ? h : $"127.0.0.1:{Port}";

        if (path == "/__health")
        {
            await WriteAsync(stream, 200, "text/plain", Encoding.UTF8.GetBytes("startrack server\n"), ct)
                .ConfigureAwait(false);
            return;
        }

        if (path == "/apk-update/status")
        {
            await WriteNoCacheAsync(stream, 200, "application/json",
                    Encoding.UTF8.GetBytes(_apkUpdateStatus.ToJson()), ct)
                .ConfigureAwait(false);
            return;
        }

        if (path.StartsWith(PatchFiles.RequestPath + "/", StringComparison.Ordinal))
        {
            var bundle = path[(PatchFiles.RequestPath.Length + 1)..];
            headers.TryGetValue("range", out var range);
            await ServePatchAsync(stream, method, bundle, range, ct).ConfigureAwait(false);
            return;
        }

        if (path.StartsWith(PandoraTree.RequestPath + "/", StringComparison.Ordinal))
        {
            var document = path[(PandoraTree.RequestPath.Length + 1)..];
            await ServePandoraAsync(stream, document, ct).ConfigureAwait(false);
            return;
        }

        // Everything else is the client's boot-time WebApi catch-all, routed by the `id` parameter.
        var fields = ParseQuery(rawQuery);
        if (method == "POST" && body.Length > 0)
        {
            headers.TryGetValue("content-type", out var contentType);
            ParsePostBody(contentType ?? "", body, fields);
        }

        fields.TryGetValue("id", out var idRaw);
        fields.TryGetValue("data", out var dataJson);
        var reply = int.TryParse(idRaw, out var apiId)
            ? _webApi.Handle(apiId, dataJson, HostName(host), host)
            : WebApiHandler.Unavailable;
        var json = JsonSerializer.Serialize(reply, WebApiJsonOptions);
        await WriteAsync(stream, 200, "application/json", Encoding.UTF8.GetBytes(json), ct)
            .ConfigureAwait(false);
    }

    private static string HostName(string host)
    {
        var colon = host.LastIndexOf(':');
        return colon > 0 ? host[..colon] : host;
    }

    // ---- request parsing -------------------------------------------------------------------

    private static async Task<(string Method, string Target, Dictionary<string, string> Headers, byte[] Leftover)?>
        ReadHeadAsync(Stream stream, CancellationToken ct)
    {
        var accumulated = new MemoryStream();
        var buffer = new byte[8192];
        var headerEnd = -1;
        var scanned = 0;
        while (headerEnd < 0)
        {
            var n = await stream.ReadAsync(buffer, ct).ConfigureAwait(false);
            if (n == 0) return null;
            accumulated.Write(buffer, 0, n);
            var len = (int)accumulated.Length;
            headerEnd = IndexOf(accumulated.GetBuffer(), len, Math.Max(0, scanned - HeaderTerminator.Length + 1));
            scanned = len;
            if (len > 64 * 1024) throw new IOException("request header too large");
        }

        var raw = accumulated.GetBuffer();
        var headerText = Encoding.Latin1.GetString(raw, 0, headerEnd);
        var leftover = new byte[accumulated.Length - headerEnd - HeaderTerminator.Length];
        Array.Copy(raw, headerEnd + HeaderTerminator.Length, leftover, 0, leftover.Length);

        var lines = headerText.Split("\r\n");
        if (lines.Length == 0) return null;
        var requestLine = lines[0].Split(' ');
        if (requestLine.Length < 2) return null;
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 1; i < lines.Length; i++)
        {
            var colon = lines[i].IndexOf(':');
            if (colon <= 0) continue;
            headers[lines[i][..colon].Trim()] = lines[i][(colon + 1)..].Trim();
        }

        return (requestLine[0].ToUpperInvariant(), requestLine[1], headers, leftover);
    }

    private static int IndexOf(byte[] haystack, int haystackLength, int start)
    {
        for (var i = start; i <= haystackLength - HeaderTerminator.Length; i++)
        {
            var match = true;
            for (var j = 0; j < HeaderTerminator.Length; j++)
            {
                if (haystack[i + j] != HeaderTerminator[j]) { match = false; break; }
            }
            if (match) return i;
        }
        return -1;
    }

    private static async Task<byte[]> ReadBodyAsync(Stream stream, byte[] leftover, int contentLength, CancellationToken ct)
    {
        if (contentLength <= 0) return Array.Empty<byte>();
        if (leftover.Length >= contentLength) return leftover[..contentLength];
        var body = new byte[contentLength];
        Array.Copy(leftover, body, leftover.Length);
        var filled = leftover.Length;
        while (filled < contentLength)
        {
            var n = await stream.ReadAsync(body.AsMemory(filled, contentLength - filled), ct).ConfigureAwait(false);
            if (n == 0) break;
            filled += n;
        }
        return filled == contentLength ? body : body[..filled];
    }

    private static Dictionary<string, string> ParseQuery(string query)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (query.Length == 0) return fields;
        foreach (var pair in query.Split('&'))
        {
            if (pair.Length == 0) continue;
            var eq = pair.IndexOf('=');
            var key = eq < 0 ? pair : pair[..eq];
            var value = eq < 0 ? "" : pair[(eq + 1)..];
            fields[Decode(key)] = Decode(value);
        }
        return fields;
    }

    private static string Decode(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));

    private static void ParsePostBody(string contentType, byte[] body, Dictionary<string, string> fields)
    {
        if (contentType.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var pair in ParseQuery(Encoding.UTF8.GetString(body))) fields[pair.Key] = pair.Value;
            return;
        }

        if (!contentType.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase)) return;
        var boundary = BoundaryOf(contentType);
        if (boundary.Length == 0) return;

        // The client retries a failed GET list with a WWWForm, which posts multipart/form-data.
        var text = Encoding.UTF8.GetString(body);
        foreach (var part in text.Split("--" + boundary))
        {
            if (part.Length == 0 || part.StartsWith("--", StringComparison.Ordinal)) continue;
            var bodyStart = part.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            if (bodyStart < 0) continue;
            var name = FieldNameOf(part[..bodyStart]);
            if (name.Length == 0) continue;
            var value = part[(bodyStart + 4)..];
            if (value.EndsWith("\r\n", StringComparison.Ordinal)) value = value[..^2];
            fields[name] = value;
        }
    }

    private static string BoundaryOf(string contentType)
    {
        var marker = contentType.IndexOf("boundary=", StringComparison.OrdinalIgnoreCase);
        if (marker < 0) return "";
        var value = contentType[(marker + "boundary=".Length)..].Trim();
        var semi = value.IndexOf(';');
        if (semi >= 0) value = value[..semi].Trim();
        return value.Trim('"');
    }

    private static string FieldNameOf(string headers)
    {
        var marker = headers.IndexOf("name=\"", StringComparison.Ordinal);
        if (marker < 0) return "";
        var start = marker + "name=\"".Length;
        var end = headers.IndexOf('"', start);
        return end < 0 ? "" : headers[start..end];
    }

    // ---- handlers ---------------------------------------------------------------------------

    private async Task ServePatchAsync(Stream stream, string method, string bundle, string? range, CancellationToken ct)
    {
        if (_patchRoot.Length == 0)
        {
            _logger.LogWarning("patch request {Bundle} but no patch tree is staged", bundle);
            await WriteStatusAsync(stream, 404, ct).ConfigureAwait(false);
            return;
        }

        var prefix = Path.TrimEndingDirectorySeparator(_patchRoot) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(Path.Combine(_patchRoot, bundle.Replace('/', Path.DirectorySeparatorChar)));
        if (!full.StartsWith(prefix, StringComparison.Ordinal) || !File.Exists(full))
        {
            // A bundle the client expects but the tree lacks is the usual reason a panel's spinner
            // never stops loading, so keep it loud.
            _logger.LogWarning("patch bundle missing: {Bundle}", bundle);
            await WriteStatusAsync(stream, 404, ct).ConfigureAwait(false);
            return;
        }

        await ServeFileAsync(stream, method, full, range, ct).ConfigureAwait(false);
    }

    private async Task ServePandoraAsync(Stream stream, string document, CancellationToken ct)
    {
        var found = PandoraTree.Find(document.Replace('\\', '/'));
        if (found is null)
        {
            _logger.LogWarning("pandora document missing: {Path}", document);
            await WriteStatusAsync(stream, 404, ct).ConfigureAwait(false);
            return;
        }
        await WriteAsync(stream, 200, found.ContentType, Encoding.UTF8.GetBytes(found.Body), ct)
            .ConfigureAwait(false);
    }

    private static async Task ServeFileAsync(Stream stream, string method, string path, string? range, CancellationToken ct)
    {
        await using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true);
        var total = file.Length;
        long start = 0;
        long end = total - 1;
        var partial = false;

        if (total > 0 && !string.IsNullOrEmpty(range) && range.StartsWith("bytes=", StringComparison.OrdinalIgnoreCase))
        {
            var spec = range["bytes=".Length..].Split(',')[0].Trim();
            var dash = spec.IndexOf('-');
            if (dash >= 0)
            {
                var from = spec[..dash];
                var to = spec[(dash + 1)..];
                if (from.Length == 0 && long.TryParse(to, out var suffix))
                {
                    start = Math.Max(0, total - suffix);
                    partial = true;
                }
                else if (long.TryParse(from, out var parsedFrom))
                {
                    start = Math.Clamp(parsedFrom, 0, total - 1);
                    end = to.Length > 0 && long.TryParse(to, out var parsedTo)
                        ? Math.Min(parsedTo, total - 1)
                        : total - 1;
                    partial = end >= start;
                }
            }
        }

        var length = total == 0 ? 0 : end - start + 1;
        var head = new StringBuilder();
        head.Append(partial ? "HTTP/1.1 206 Partial Content\r\n" : "HTTP/1.1 200 OK\r\n");
        head.Append("Content-Type: application/octet-stream\r\n");
        head.Append("Content-Length: ").Append(length).Append("\r\n");
        head.Append("Accept-Ranges: bytes\r\n");
        if (partial) head.Append("Content-Range: bytes ").Append(start).Append('-').Append(end).Append('/').Append(total).Append("\r\n");
        head.Append("Connection: close\r\n\r\n");
        await stream.WriteAsync(Encoding.ASCII.GetBytes(head.ToString()), ct).ConfigureAwait(false);
        if (method == "HEAD" || length == 0) return;

        file.Seek(start, SeekOrigin.Begin);
        var buffer = new byte[81920];
        var remaining = length;
        while (remaining > 0)
        {
            var want = (int)Math.Min(buffer.Length, remaining);
            var n = await file.ReadAsync(buffer.AsMemory(0, want), ct).ConfigureAwait(false);
            if (n <= 0) break;
            await stream.WriteAsync(buffer.AsMemory(0, n), ct).ConfigureAwait(false);
            remaining -= n;
        }
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }

    private static Task WriteStatusAsync(Stream stream, int status, CancellationToken ct) =>
        WriteAsync(stream, status, "text/plain", Encoding.UTF8.GetBytes(status == 404 ? "Not Found" : "Error"), ct);

    private static async Task WriteAsync(Stream stream, int status, string contentType, byte[] body, CancellationToken ct)
    {
        var reason = status switch { 200 => "OK", 206 => "Partial Content", 404 => "Not Found", _ => "Error" };
        var head = $"HTTP/1.1 {status} {reason}\r\nContent-Type: {contentType}\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(head), ct).ConfigureAwait(false);
        if (body.Length > 0) await stream.WriteAsync(body, ct).ConfigureAwait(false);
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }

    private static async Task WriteNoCacheAsync(Stream stream, int status, string contentType, byte[] body, CancellationToken ct)
    {
        var reason = status switch { 200 => "OK", 404 => "Not Found", _ => "Error" };
        var head = $"HTTP/1.1 {status} {reason}\r\nContent-Type: {contentType}\r\nCache-Control: no-store\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(head), ct).ConfigureAwait(false);
        if (body.Length > 0) await stream.WriteAsync(body, ct).ConfigureAwait(false);
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }
}