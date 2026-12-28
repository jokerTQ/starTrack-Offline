using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace StarTrack.Offline;

/// <summary>Parsed STP1 patch header (mirrors scripts/apk_delta.py).</summary>
public sealed record ApkPatchHeader(
    int FromVersionCode,
    int ToVersionCode,
    long FromSize,
    long NewSize,
    string FromSha256,
    string NewSha256);

public sealed record ApkPatchResult(string Sha256, long Size, int FromVersionCode, int ToVersionCode);

/// <summary>
/// Layer-2 APK delta applier. Reads the STP1 patch produced by scripts/apk_delta.py and streams the
/// reconstructed new APK straight into a PackageInstaller session (no intermediate 1.5 GB file on
/// the device). The output is verified against the header's sha256 before returning; the patch is
/// built so unchanged zip entries are copied verbatim from the installed base.apk.
/// </summary>
public static class ApkPatch
{
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("STP1");
    private const int HeaderSize = 4 + 4 + 4 + 8 + 8 + 32 + 32; // 92 bytes
    private const byte OpCopy = 0;
    private const byte OpData = 1;
    private const int IoBufferSize = 1024 * 1024;
    private const int MaxDataStored = 32 * 1024 * 1024;

    public static ApkPatchHeader ReadHeader(Stream patch)
    {
        Span<byte> hdr = stackalloc byte[HeaderSize];
        ReadExact(patch, hdr);
        if (!hdr[..4].SequenceEqual(Magic))
            throw new InvalidDataException("not an STP1 patch");
        var fromVc = BinaryPrimitives.ReadInt32LittleEndian(hdr[4..8]);
        var toVc = BinaryPrimitives.ReadInt32LittleEndian(hdr[8..12]);
        var fromSize = BinaryPrimitives.ReadInt64LittleEndian(hdr[12..20]);
        var newSize = BinaryPrimitives.ReadInt64LittleEndian(hdr[20..28]);
        var fromSha = Convert.ToHexString(hdr[28..60]).ToLowerInvariant();
        var newSha = Convert.ToHexString(hdr[60..92]).ToLowerInvariant();
        return new ApkPatchHeader(fromVc, toVc, fromSize, newSize, fromSha, newSha);
    }

    /// <summary>
    /// Apply <paramref name="patch"/> to <paramref name="oldApk"/> writing the new APK to
    /// <paramref name="output"/>. Synchronous and CPU/IO heavy: call from a worker thread.
    /// </summary>
    public static ApkPatchResult Apply(
        Stream oldApk,
        Stream output,
        Stream patch,
        Action<long, long>? progress,
        CancellationToken ct)
    {
        if (!oldApk.CanSeek) throw new ArgumentException("oldApk must be seekable", nameof(oldApk));
        var header = ReadHeader(patch);
        if (oldApk.Length != header.FromSize)
            throw new InvalidDataException($"old apk size mismatch: {oldApk.Length}, patch expects {header.FromSize}");
        var expectedNewSha = Convert.FromHexString(header.NewSha256);
        var buf = new byte[IoBufferSize];
        Span<byte> copyRec = stackalloc byte[12];
        Span<byte> dataRec = stackalloc byte[9];
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long written = 0;
        long lastReport = -1;

        void Report()
        {
            if (progress == null) return;
            // 1% steps (at most ~100 callbacks) so notification updates stay cheap.
            var pct = header.NewSize > 0 ? written * 100 / header.NewSize : 100;
            if (pct != lastReport)
            {
                lastReport = pct;
                progress(written, header.NewSize);
            }
        }

        void Emit(ReadOnlySpan<byte> data)
        {
            if (data.Length == 0) return;
            output.Write(data);
            sha.AppendData(data);
            written += data.Length;
            Report();
        }

        Report();
        while (written < header.NewSize)
        {
            ct.ThrowIfCancellationRequested();
            var op = patch.ReadByte();
            if (op < 0) throw new InvalidDataException("patch ended early");
            if (op == OpCopy)
            {
                ReadExact(patch, copyRec);
                var offset = BinaryPrimitives.ReadUInt64LittleEndian(copyRec[..8]);
                var length = BinaryPrimitives.ReadUInt32LittleEndian(copyRec[8..12]);
                if (offset + length > (ulong)oldApk.Length)
                    throw new InvalidDataException("COPY out of range");
                if (written + length > header.NewSize)
                    throw new InvalidDataException("COPY exceeds new apk size");
                oldApk.Position = (long)offset;
                var left = (long)length;
                while (left > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    var n = oldApk.Read(buf, 0, (int)Math.Min(buf.Length, left));
                    if (n <= 0) throw new InvalidDataException("old apk EOF during COPY");
                    Emit(buf.AsSpan(0, n));
                    left -= n;
                }
            }
            else if (op == OpData)
            {
                ReadExact(patch, dataRec);
                var rawLen = BinaryPrimitives.ReadUInt32LittleEndian(dataRec[..4]);
                var storedLen = BinaryPrimitives.ReadUInt32LittleEndian(dataRec[4..8]);
                var comp = dataRec[8];
                if (storedLen > MaxDataStored || rawLen > MaxDataStored)
                    throw new InvalidDataException("DATA block too large");
                if (written + rawLen > header.NewSize)
                    throw new InvalidDataException("DATA exceeds new apk size");
                var stored = new byte[storedLen];
                ReadExact(patch, stored);
                if (comp == 0)
                {
                    if (storedLen != rawLen) throw new InvalidDataException("raw DATA length mismatch");
                    Emit(stored);
                }
                else if (comp == 1)
                {
                    using var ms = new MemoryStream(stored, writable: false);
                    using var z = new ZLibStream(ms, CompressionMode.Decompress);
                    var data = new byte[rawLen];
                    var got = 0;
                    while (got < rawLen)
                    {
                        ct.ThrowIfCancellationRequested();
                        var n = z.Read(data, got, data.Length - got);
                        if (n <= 0) throw new InvalidDataException("truncated zlib DATA block");
                        got += n;
                    }
                    if (z.ReadByte() >= 0) throw new InvalidDataException("zlib DATA block longer than declared");
                    Emit(data);
                }
                else
                {
                    throw new InvalidDataException($"unknown DATA compression {comp}");
                }
            }
            else
            {
                throw new InvalidDataException($"unknown op {op}");
            }
        }

        if (patch.ReadByte() >= 0) throw new InvalidDataException("trailing bytes after patch");
        var digest = sha.GetHashAndReset();
        if (!digest.AsSpan().SequenceEqual(expectedNewSha))
            throw new InvalidDataException(
                $"new apk sha256 mismatch: got {Convert.ToHexString(digest).ToLowerInvariant()}, expected {header.NewSha256}");
        output.Flush();
        return new ApkPatchResult(header.NewSha256, written, header.FromVersionCode, header.ToVersionCode);
    }

    private static void ReadExact(Stream s, Span<byte> buffer)
    {
        var got = 0;
        while (got < buffer.Length)
        {
            var n = s.Read(buffer[got..]);
            if (n <= 0) throw new EndOfStreamException("unexpected end of patch");
            got += n;
        }
    }
}