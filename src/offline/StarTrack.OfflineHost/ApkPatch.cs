using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace StarTrack.Offline;

/// <summary>Parsed STP1/STP2 patch header (mirrors scripts/apk_delta.py).</summary>
public sealed record ApkPatchHeader(
    int FromVersionCode,
    int ToVersionCode,
    long FromSize,
    long NewSize,
    string FromSha256,
    string NewSha256,
    bool IsUniversal = false);

public sealed record ApkPatchResult(string Sha256, long Size, int FromVersionCode, int ToVersionCode);

/// <summary>
/// Layer-2 APK delta applier. Reads the STP1 (single-base) or STP2 (universal, entry-keyed)
/// patch produced by scripts/apk_delta.py and streams the reconstructed new APK straight into a
/// PackageInstaller session (no intermediate 1.5 GB file on the device). STP1 copies unchanged
/// entries from fixed offsets of the installed base.apk; STP2 references unchanged entries by
/// name + (crc, compressed size, uncompressed size) and looks them up in the installed base.apk's
/// zip central directory, so one STP2 patch applies to any historical version of the same app.
/// The output is verified against the header's sha256 before returning.
/// </summary>
public static class ApkPatch
{
    private static readonly byte[] MagicStp1 = Encoding.ASCII.GetBytes("STP1");
    private static readonly byte[] MagicStp2 = Encoding.ASCII.GetBytes("STP2");
    private const int HeaderSize = 4 + 4 + 4 + 8 + 8 + 32 + 32; // 92 bytes
    private const byte OpCopy = 0;
    private const byte OpData = 1;
    private const byte OpRef = 2;
    private const int IoBufferSize = 1024 * 1024;
    private const int MaxDataStored = 32 * 1024 * 1024;
    private const uint LocalHeaderSig = 0x04034b50;
    private const uint CentralDirSig = 0x02014b50;
    private const uint EocdSig = 0x06054b50;

    public static ApkPatchHeader ReadHeader(Stream patch)
    {
        Span<byte> hdr = stackalloc byte[HeaderSize];
        ReadExact(patch, hdr);
        var universal = hdr[..4].SequenceEqual(MagicStp2);
        if (!universal && !hdr[..4].SequenceEqual(MagicStp1))
            throw new InvalidDataException("not an STP1/STP2 patch");
        var fromVc = BinaryPrimitives.ReadInt32LittleEndian(hdr[4..8]);
        var toVc = BinaryPrimitives.ReadInt32LittleEndian(hdr[8..12]);
        var fromSize = BinaryPrimitives.ReadInt64LittleEndian(hdr[12..20]);
        var newSize = BinaryPrimitives.ReadInt64LittleEndian(hdr[20..28]);
        var fromSha = Convert.ToHexString(hdr[28..60]).ToLowerInvariant();
        var newSha = Convert.ToHexString(hdr[60..92]).ToLowerInvariant();
        return new ApkPatchHeader(fromVc, toVc, fromSize, newSize, fromSha, newSha, universal);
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
        if (!header.IsUniversal && oldApk.Length != header.FromSize)
            throw new InvalidDataException($"old apk size mismatch: {oldApk.Length}, patch expects {header.FromSize}");
        var expectedNewSha = Convert.FromHexString(header.NewSha256);
        var buf = new byte[IoBufferSize];
        Span<byte> copyRec = stackalloc byte[12];
        Span<byte> dataRec = stackalloc byte[9];
        Span<byte> refTail = stackalloc byte[12];
        Span<byte> nameLenBytes = stackalloc byte[2];
        Span<byte> localHdr = stackalloc byte[30];
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Dictionary<string, OldZipEntry>? oldIndex = null;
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
                if (header.IsUniversal)
                    throw new InvalidDataException("COPY op is not allowed in an STP2 patch");
                ReadExact(patch, copyRec);
                var offset = BinaryPrimitives.ReadUInt64LittleEndian(copyRec[..8]);
                var length = BinaryPrimitives.ReadUInt32LittleEndian(copyRec[8..12]);
                if (offset + length > (ulong)oldApk.Length)
                    throw new InvalidDataException("COPY out of range");
                if (written + length > header.NewSize)
                    throw new InvalidDataException("COPY exceeds new apk size");
                CopyOldRange(oldApk, (long)offset, length, buf, (b, o, n) => Emit(b.AsSpan(o, n)), ct);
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
            else if (op == OpRef)
            {
                if (!header.IsUniversal)
                    throw new InvalidDataException("REF op is only allowed in an STP2 patch");
                ReadExact(patch, nameLenBytes);
                var nameLen = BinaryPrimitives.ReadUInt16LittleEndian(nameLenBytes);
                var nameBytes = new byte[nameLen];
                ReadExact(patch, nameBytes);
                ReadExact(patch, refTail);
                var name = Encoding.UTF8.GetString(nameBytes);
                var crc = BinaryPrimitives.ReadUInt32LittleEndian(refTail[..4]);
                var csize = BinaryPrimitives.ReadUInt32LittleEndian(refTail[4..8]);
                var usize = BinaryPrimitives.ReadUInt32LittleEndian(refTail[8..12]);
                if (written + csize > header.NewSize)
                    throw new InvalidDataException("REF exceeds new apk size");
                oldIndex ??= ReadZipDirectory(oldApk);
                if (!oldIndex.TryGetValue(name, out var oe))
                    throw new InvalidDataException(
                        $"REF entry not found in installed apk: {name} (需手动安装完整 APK)");
                if (oe.Crc != crc || oe.CompressSize != csize || oe.FileSize != usize)
                    throw new InvalidDataException(
                        $"REF entry fingerprint mismatch: {name} (已装旧包内容不符，需手动安装完整 APK)");
                var dataStart = ReadLocalDataOffset(oldApk, oe.LocalHeaderOffset, localHdr);
                if (dataStart + csize > oldApk.Length)
                    throw new InvalidDataException($"REF entry data out of range: {name}");
                CopyOldRange(oldApk, dataStart, csize, buf, (b, o, n) => Emit(b.AsSpan(o, n)), ct);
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

    private static void CopyOldRange(Stream oldApk, long offset, long length, byte[] buf,
        Action<byte[], int, int> emit, CancellationToken ct)
    {
        oldApk.Position = offset;
        var left = length;
        while (left > 0)
        {
            ct.ThrowIfCancellationRequested();
            var n = oldApk.Read(buf, 0, (int)Math.Min(buf.Length, left));
            if (n <= 0) throw new InvalidDataException("old apk EOF during copy");
            emit(buf, 0, n);
            left -= n;
        }
    }

    private sealed record OldZipEntry(uint Crc, uint CompressSize, uint FileSize, uint LocalHeaderOffset);

    private static Dictionary<string, OldZipEntry> ReadZipDirectory(Stream apk)
    {
        var len = apk.Length;
        if (len < 22) throw new InvalidDataException("installed apk too small to be a zip");
        var tailSize = (int)Math.Min(len, 22 + 65535);
        var tail = new byte[tailSize];
        apk.Position = len - tailSize;
        ReadExact(apk, tail);
        var eocd = -1;
        for (var i = tailSize - 22; i >= 0; i--)
        {
            if (BinaryPrimitives.ReadUInt32LittleEndian(tail.AsSpan(i, 4)) == EocdSig)
            {
                eocd = i;
                break;
            }
        }
        if (eocd < 0) throw new InvalidDataException("installed apk zip EOCD not found");
        var entries = BinaryPrimitives.ReadUInt16LittleEndian(tail.AsSpan(eocd + 10, 2));
        var cdSize = BinaryPrimitives.ReadUInt32LittleEndian(tail.AsSpan(eocd + 12, 4));
        var cdOffset = BinaryPrimitives.ReadUInt32LittleEndian(tail.AsSpan(eocd + 16, 4));
        if (entries == 0xFFFF || cdSize == 0xFFFFFFFF || cdOffset == 0xFFFFFFFF)
            throw new InvalidDataException("zip64 installed apk is not supported");
        if ((long)cdOffset + cdSize > len || cdSize > MaxDataStored)
            throw new InvalidDataException("installed apk central directory out of range");
        var cd = new byte[cdSize];
        apk.Position = cdOffset;
        ReadExact(apk, cd);
        var result = new Dictionary<string, OldZipEntry>(entries, StringComparer.Ordinal);
        var pos = 0;
        for (var i = 0; i < entries; i++)
        {
            if (pos + 46 > cd.Length ||
                BinaryPrimitives.ReadUInt32LittleEndian(cd.AsSpan(pos, 4)) != CentralDirSig)
                throw new InvalidDataException("installed apk central directory is corrupt");
            var crc = BinaryPrimitives.ReadUInt32LittleEndian(cd.AsSpan(pos + 16, 4));
            var csize = BinaryPrimitives.ReadUInt32LittleEndian(cd.AsSpan(pos + 20, 4));
            var usize = BinaryPrimitives.ReadUInt32LittleEndian(cd.AsSpan(pos + 24, 4));
            var nameLen = BinaryPrimitives.ReadUInt16LittleEndian(cd.AsSpan(pos + 28, 2));
            var extraLen = BinaryPrimitives.ReadUInt16LittleEndian(cd.AsSpan(pos + 30, 2));
            var commentLen = BinaryPrimitives.ReadUInt16LittleEndian(cd.AsSpan(pos + 32, 2));
            var localOff = BinaryPrimitives.ReadUInt32LittleEndian(cd.AsSpan(pos + 42, 4));
            if (pos + 46 + nameLen > cd.Length)
                throw new InvalidDataException("installed apk central directory name out of range");
            var name = Encoding.UTF8.GetString(cd, pos + 46, nameLen);
            result.TryAdd(name, new OldZipEntry(crc, csize, usize, localOff));
            pos += 46 + nameLen + extraLen + commentLen;
        }
        return result;
    }

    private static long ReadLocalDataOffset(Stream apk, uint localHeaderOffset, Span<byte> hdr)
    {
        if ((long)localHeaderOffset + 30 > apk.Length)
            throw new InvalidDataException("local header offset out of range");
        apk.Position = localHeaderOffset;
        ReadExact(apk, hdr);
        if (BinaryPrimitives.ReadUInt32LittleEndian(hdr[..4]) != LocalHeaderSig)
            throw new InvalidDataException("bad local header signature in installed apk");
        var nameLen = BinaryPrimitives.ReadUInt16LittleEndian(hdr[26..28]);
        var extraLen = BinaryPrimitives.ReadUInt16LittleEndian(hdr[28..30]);
        return (long)localHeaderOffset + 30 + nameLen + extraLen;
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
