"""APK 增量更新补丁（第二层）：zip 级按条目复制，生成逐字节可还原的新 APK。

背景：离线版是单 APK（约 1.5 GB），客户端代码/DEX/so/资源全在包里；改一行宿主或客户端代码也要换 APK，
但整包重下 1.5 GB 太浪费。规范做法是「下载 delta -> 用本机旧 APK 合成完整新 APK -> 校验签名/hash ->
调系统 PackageInstaller 覆盖安装（同签名，存档保留）」。本脚本负责 diff/apply；设备端 apply 在
src/offline/StarTrack.OfflineHost/ApkPatch.cs（同格式 STP1，流式写入 PackageInstaller session）。

为什么不用 bsdiff：Android APK 本质是 zip；新旧包 99% 条目的压缩字节一模一样，只是改了少数条目后后面
条目的偏移整体平移。按 zip 条目做「同 CRC/大小 -> 从旧包 COPY 原始压缩字节；变了 -> DATA（zlib 压缩）」
即可，零二进制后缀匹配复杂度、结果逐字节等于新包（由 sha256 保证），补丁里只有变化条目 + 少量头/中央目录。

补丁格式（全部小端）：
  magic           4s  = b"STP1"
  fromVersionCode u32
  toVersionCode   u32
  fromSize        u64
  newSize         u64
  fromSha256      32s
  newSha256       32s
  然后是一串操作记录，直到累计输出 bytes == newSize：
    op=0 COPY: u64 oldOffset, u32 length
    op=1 DATA: u32 rawLen, u32 storedLen, u8 comp(0=raw,1=zlib), storedLen bytes

用法：
  python scripts/apk_delta.py diff old.apk new.apk out.stap --from-version 322 --to-version 323
  python scripts/apk_delta.py apply old.apk patch.stap out.apk
"""
from __future__ import annotations

import argparse
import hashlib
import struct
import sys
import zipfile
import zlib
from pathlib import Path

MAGIC = b"STP1"
HEADER_STRUCT = struct.Struct("<4sIIQQ32s32s")
OP_COPY = 0
OP_DATA = 1
DIFF_CHUNK = 4 * 1024 * 1024
COPY_CHUNK_MAX = 64 * 1024 * 1024
IO_CHUNK = 1024 * 1024


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        while True:
            b = f.read(IO_CHUNK)
            if not b:
                break
            h.update(b)
    return h.hexdigest()


class ZipEntry:
    __slots__ = ("name", "header_offset", "data_start", "data_end", "header_len",
                 "compress_type", "crc", "compress_size", "file_size", "flag_bits")

    def __init__(self, **kw):
        for k, v in kw.items():
            setattr(self, k, v)


def read_zip_entries(path: Path) -> tuple[list[ZipEntry], int]:
    """按本地文件头顺序返回所有条目（含 payload 起止偏移）与最后一个条目之后的 tail 起点。"""
    entries: list[ZipEntry] = []
    with zipfile.ZipFile(path) as z, path.open("rb") as f:
        size = path.stat().st_size
        for info in z.infolist():
            ho = info.header_offset
            f.seek(ho)
            hdr = f.read(30)
            if len(hdr) != 30:
                raise RuntimeError(f"truncated local header at {ho}: {info.filename}")
            (sig, _ver, flags, method, _mt, _md, _crc, _cs, _us, nl, el) = struct.unpack("<IHHHHHIIIHH", hdr)
            if sig != 0x04034B50:
                raise RuntimeError(f"bad local header sig {sig:#x} at {ho}: {info.filename}")
            data_start = ho + 30 + nl + el
            csize = info.compress_size
            entries.append(ZipEntry(
                name=info.filename,
                header_offset=ho,
                data_start=data_start,
                data_end=data_start + csize,
                header_len=data_start - ho,
                compress_type=info.compress_type,
                crc=info.CRC,
                compress_size=csize,
                file_size=info.file_size,
                flag_bits=info.flag_bits,
            ))
        entries.sort(key=lambda e: e.header_offset)
        # 最后一个条目可能带有 data descriptor（bit 3）：PK\x07\x08 + crc + csize + usize (16B) 或 12B
        tail_start = entries[-1].data_end if entries else 0
        if entries and (entries[-1].flag_bits & 0x08):
            f.seek(tail_start)
            sig4 = f.read(4)
            tail_start += 16 if sig4 == b"PK\x07\x08" else 12
        tail_start = min(tail_start, size)
    return entries, tail_start


class PatchWriter:
    def __init__(self, fh):
        self.fh = fh
        self.ops = 0
        self.copy_bytes = 0
        self.data_bytes = 0
        self.data_raw_bytes = 0

    def write_header(self, from_vc: int, to_vc: int, from_size: int, new_size: int,
                     from_sha: bytes, new_sha: bytes):
        self.fh.write(HEADER_STRUCT.pack(MAGIC, from_vc, to_vc, from_size, new_size, from_sha, new_sha))

    def copy(self, offset: int, length: int):
        while length > 0:
            n = min(length, COPY_CHUNK_MAX)
            self.fh.write(struct.pack("<BQI", OP_COPY, offset, n))
            self.ops += 1
            self.copy_bytes += n
            offset += n
            length -= n

    def data(self, blob: bytes):
        pos = 0
        while pos < len(blob):
            chunk = blob[pos:pos + DIFF_CHUNK]
            pos += len(chunk)
            comp = zlib.compress(chunk, 6)
            if len(comp) >= len(chunk):
                self.fh.write(struct.pack("<BIIB", OP_DATA, len(chunk), len(chunk), 0))
                self.fh.write(chunk)
            else:
                self.fh.write(struct.pack("<BIIB", OP_DATA, len(chunk), len(comp), 1))
                self.fh.write(comp)
            self.ops += 1
            self.data_bytes += len(chunk)
            self.data_raw_bytes += len(chunk)


def same_payload(old: ZipEntry | None, new: ZipEntry) -> bool:
    return bool(
        old is not None
        and old.compress_type == new.compress_type
        and old.crc == new.crc
        and old.compress_size == new.compress_size
        and old.file_size == new.file_size
    )


def build_patch(old_path: Path, new_path: Path, out_path: Path,
                from_vc: int, to_vc: int, verify: bool = True) -> dict:
    old_entries, old_tail = read_zip_entries(old_path)
    new_entries, new_tail = read_zip_entries(new_path)
    old_size = old_path.stat().st_size
    new_size = new_path.stat().st_size
    from_sha = sha256_file(old_path)
    new_sha = sha256_file(new_path)

    old_by_name: dict[str, ZipEntry] = {}
    for e in old_entries:
        old_by_name.setdefault(e.name, e)

    tmp_out = out_path.with_suffix(out_path.suffix + ".tmp")
    stats = {"copy": 0, "data": 0, "changed_entries": 0, "added_entries": 0,
             "removed_entries": 0, "unchanged_entries": 0}
    new_names = {e.name for e in new_entries}
    old_names = {e.name for e in old_entries}
    stats["removed_entries"] = len(old_names - new_names)

    with old_path.open("rb") as fold, new_path.open("rb") as fnew, tmp_out.open("wb") as fout:
        pw = PatchWriter(fout)
        pw.write_header(from_vc, to_vc, old_size, new_size, bytes.fromhex(from_sha), bytes.fromhex(new_sha))
        pos = 0

        def emit_gap(start: int, end: int, old_start: int):
            nonlocal pos
            if end <= start:
                return
            fnew.seek(start)
            data = fnew.read(end - start)
            if len(data) != end - start:
                raise RuntimeError("short read in new apk gap")
            # 小间隙直接 DATA；若与旧包同位置相同则 COPY
            fold.seek(old_start)
            if fold.read(len(data)) == data:
                pw.copy(old_start, len(data))
            else:
                pw.data(data)
            pos = end

        for idx, ne in enumerate(new_entries):
            if ne.header_offset > pos:
                emit_gap(pos, ne.header_offset, pos)
            if ne.header_offset < pos:
                raise RuntimeError(f"overlapping zip entry {ne.name} at {ne.header_offset} < {pos}")
            oe = old_by_name.get(ne.name)

            # local header
            fnew.seek(ne.header_offset)
            header = fnew.read(ne.header_len)
            if oe is not None and oe.header_len == ne.header_len:
                fold.seek(oe.header_offset)
                if fold.read(ne.header_len) == header:
                    pw.copy(oe.header_offset, ne.header_len)
                else:
                    pw.data(header)
            else:
                pw.data(header)
            pos = ne.data_start

            # payload
            if same_payload(oe, ne):
                pw.copy(oe.data_start, ne.compress_size)
                stats["unchanged_entries"] += 1
            else:
                fnew.seek(ne.data_start)
                left = ne.compress_size
                while left > 0:
                    chunk = fnew.read(min(DIFF_CHUNK, left))
                    if not chunk:
                        raise RuntimeError(f"short read payload {ne.name}")
                    pw.data(chunk)
                    left -= len(chunk)
                if oe is None:
                    stats["added_entries"] += 1
                else:
                    stats["changed_entries"] += 1
            pos = ne.data_end

            # trailing descriptor/gap up to next entry (normally 0)
            next_off = new_entries[idx + 1].header_offset if idx + 1 < len(new_entries) else new_tail
            if next_off > pos:
                fnew.seek(pos)
                trailing = fnew.read(next_off - pos)
                if len(trailing) != next_off - pos:
                    raise RuntimeError("short read trailing")
                if oe is not None:
                    old_trailing_start = oe.data_end
                    fold.seek(old_trailing_start)
                    if fold.read(len(trailing)) == trailing:
                        pw.copy(old_trailing_start, len(trailing))
                    else:
                        pw.data(trailing)
                else:
                    pw.data(trailing)
                pos = next_off

        # tail: APK Signing Block + Central Directory + EOCD
        if pos < new_size:
            fnew.seek(pos)
            data = fnew.read(new_size - pos)
            pw.data(data)
            pos = new_size
        if pos != new_size:
            raise RuntimeError(f"patch does not cover new apk: covered {pos}, size {new_size}")
        fout.flush()

    stats["copy"] = pw.copy_bytes
    stats["data"] = pw.data_bytes
    stats["ops"] = pw.ops
    stats["patch_size"] = tmp_out.stat().st_size
    if verify:
        got = _apply_to_hash(old_path, tmp_out)
        if got[0] != new_sha or got[1] != new_size:
            tmp_out.unlink(missing_ok=True)
            raise RuntimeError(
                f"patch verification failed: reconstructed sha={got[0]}, expected {new_sha} (size {got[1]}/{new_size})")
        stats["verified"] = True
    if out_path.exists():
        out_path.unlink()
    tmp_out.replace(out_path)
    return stats


def _apply_stream(old_path: Path, patch_path: Path, out_fh=None):
    """核心 apply：把 old + patch 还原成新 APK，写到 out_fh（None 时只计算 hash/大小）。"""
    h = hashlib.sha256()
    total = 0
    with old_path.open("rb") as fold, patch_path.open("rb") as fp:
        hdr = fp.read(HEADER_STRUCT.size)
        if len(hdr) != HEADER_STRUCT.size:
            raise RuntimeError("patch too short")
        magic, from_vc, to_vc, from_size, new_size, from_sha, new_sha = HEADER_STRUCT.unpack(hdr)
        if magic != MAGIC:
            raise RuntimeError(f"bad patch magic {magic!r}")
        old_size = old_path.stat().st_size
        if old_size != from_size:
            raise RuntimeError(f"old apk size mismatch: {old_size} != {from_size}")
        buf = bytearray(IO_CHUNK)
        while total < new_size:
            opb = fp.read(1)
            if not opb:
                raise RuntimeError("patch ended early")
            op = opb[0]
            if op == OP_COPY:
                raw = fp.read(12)
                if len(raw) != 12:
                    raise RuntimeError("truncated COPY")
                offset, length = struct.unpack("<QI", raw)
                if offset + length > old_size:
                    raise RuntimeError("COPY out of range")
                fold.seek(offset)
                left = length
                while left > 0:
                    n = fold.read(min(IO_CHUNK, left))
                    if not n:
                        raise RuntimeError("old apk EOF during COPY")
                    h.update(n)
                    if out_fh is not None:
                        out_fh.write(n)
                    left -= len(n)
                    total += len(n)
            elif op == OP_DATA:
                raw = fp.read(9)
                if len(raw) != 9:
                    raise RuntimeError("truncated DATA header")
                raw_len, stored_len, comp = struct.unpack("<IIB", raw)
                stored = fp.read(stored_len)
                if len(stored) != stored_len:
                    raise RuntimeError("truncated DATA body")
                if comp == 0:
                    data = stored
                elif comp == 1:
                    data = zlib.decompress(stored)
                else:
                    raise RuntimeError(f"unknown compression {comp}")
                if len(data) != raw_len:
                    raise RuntimeError("DATA length mismatch")
                h.update(data)
                if out_fh is not None:
                    out_fh.write(data)
                total += len(data)
            else:
                raise RuntimeError(f"unknown op {op}")
            if total > new_size:
                raise RuntimeError("patch output exceeds newSize")
        if fp.read(1):
            raise RuntimeError("trailing bytes after patch")
    digest = h.hexdigest()
    if digest != new_sha.hex():
        raise RuntimeError(f"sha256 mismatch: got {digest}, expected {new_sha.hex()}")
    return digest, total


def _apply_to_hash(old_path: Path, patch_path: Path):
    return _apply_stream(old_path, patch_path, None)


def apply_patch(old_path: Path, patch_path: Path, out_path: Path) -> tuple[str, int]:
    tmp = out_path.with_suffix(out_path.suffix + ".tmp")
    with tmp.open("wb") as fout:
        res = _apply_stream(old_path, patch_path, fout)
    if out_path.exists():
        out_path.unlink()
    tmp.replace(out_path)
    return res


def cmd_diff(args) -> int:
    old_path, new_path, out_path = Path(args.old), Path(args.new), Path(args.out)
    stats = build_patch(old_path, new_path, out_path, args.from_version, args.to_version,
                        verify=not args.no_verify)
    print(f"old      : {old_path} ({old_path.stat().st_size} bytes, vc={args.from_version})")
    print(f"new      : {new_path} ({new_path.stat().st_size} bytes, vc={args.to_version})")
    print(f"patch    : {out_path} ({stats['patch_size']} bytes / {stats['patch_size'] / 1048576:.2f} MB)")
    print(f"stats    : ops={stats['ops']} copy={stats['copy']} data={stats['data']} "
          f"unchanged={stats['unchanged_entries']} changed={stats['changed_entries']} "
          f"added={stats['added_entries']} removed={stats['removed_entries']} verified={stats.get('verified', False)}")
    return 0


def cmd_apply(args) -> int:
    sha, size = apply_patch(Path(args.old), Path(args.patch), Path(args.out))
    print(f"applied  : {args.out} ({size} bytes) sha256={sha}")
    return 0


def main() -> int:
    ap = argparse.ArgumentParser(description="APK 增量更新补丁 diff/apply（STP1）")
    sub = ap.add_subparsers(dest="cmd", required=True)
    d = sub.add_parser("diff", help="生成 old -> new 的 delta")
    d.add_argument("old")
    d.add_argument("new")
    d.add_argument("out")
    d.add_argument("--from-version", type=int, default=0)
    d.add_argument("--to-version", type=int, default=0)
    d.add_argument("--no-verify", action="store_true")
    d.set_defaults(func=cmd_diff)
    a = sub.add_parser("apply", help="本地验证：old + patch -> out")
    a.add_argument("old")
    a.add_argument("patch")
    a.add_argument("out")
    a.set_defaults(func=cmd_apply)
    args = ap.parse_args()
    return args.func(args)


if __name__ == "__main__":
    sys.exit(main())