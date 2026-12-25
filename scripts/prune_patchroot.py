"""Build a slim patchroot for StarTrack-Offline.

The official 1.2.8 client APK already ships most asset bundles inside assets/
(~1.0 GB). The server-side patchroot (1.36 GB, 3774 files) is a *full* resource
tree where 3432 files (999.5 MB) are byte-identical to assets/<same path> in
the client APK. Only the remaining files (delta bundles + holder manifest) are
ever fetched by a fresh client, so the server APK does not need to embed the
duplicates.

Usage:
    python scripts/prune_patchroot.py [--client-apk PATH] [--src PATH] [--dst PATH]

Defaults are resolved relative to the repository root.  The destination is
rebuilt from scratch (safe: only work/ scratch data).
"""
import argparse
import os
import shutil
import sys
import zipfile
import zlib


def repo_root() -> str:
    return os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def main() -> int:
    root = repo_root()
    ap = argparse.ArgumentParser()
    ap.add_argument("--client-apk", default=os.path.join(root, "dist", "StarTrack-Offline-Client-1.2.8.apk"))
    ap.add_argument("--src", default=os.path.join(root, "work", "patchroot", "assets"))
    ap.add_argument("--dst", default=os.path.join(root, "work", "patchroot-lite", "assets"))
    args = ap.parse_args()

    if not os.path.isfile(args.client_apk):
        print("missing client apk:", args.client_apk)
        return 1
    if not os.path.isdir(args.src):
        print("missing patchroot src:", args.src)
        return 1

    with zipfile.ZipFile(args.client_apk) as z:
        apk_assets = {}
        for i in z.infolist():
            if i.is_dir():
                continue
            name = i.filename
            if name.startswith("assets/"):
                apk_assets[name[len("assets/"):]] = (i.file_size, i.CRC)

    if os.path.isdir(args.dst):
        shutil.rmtree(args.dst)
    os.makedirs(args.dst, exist_ok=True)

    kept = kept_bytes = skipped = skipped_bytes = 0
    kept_cats = {}
    for dp, _dn, fn in os.walk(args.src):
        for f in fn:
            p = os.path.join(dp, f)
            rel = os.path.relpath(p, args.src).replace("\\", "/")
            size = os.path.getsize(p)
            ent = apk_assets.get(rel)
            is_dup = False
            # holder/* 是 patch 清单（holderVersion.txt 即使和 APK 同内容也必须保留：
            # 服务端靠它认定补丁树有效，客户端靠 holderVersion 判断是否重新拉清单）
            if ent is not None and ent[0] == size and not rel.startswith("holder/"):
                with open(p, "rb") as fh:
                    crc = zlib.crc32(fh.read()) & 0xFFFFFFFF
                is_dup = (crc == ent[1])
            if is_dup:
                skipped += 1
                skipped_bytes += size
                continue
            out = os.path.join(args.dst, rel.replace("/", os.sep))
            os.makedirs(os.path.dirname(out), exist_ok=True)
            shutil.copyfile(p, out)
            kept += 1
            kept_bytes += size
            cat = rel.split("/")[0]
            kept_cats[cat] = kept_cats.get(cat, 0) + size

    print("pruned patchroot -> %s" % args.dst)
    print("  kept   : %4d files  %7.1f MB" % (kept, kept_bytes / 1048576))
    print("  skipped: %4d files  %7.1f MB  (byte-identical to client APK assets/)" % (skipped, skipped_bytes / 1048576))
    print("  kept by category:")
    for k, v in sorted(kept_cats.items(), key=lambda kv: -kv[1]):
        print("    %-10s %7.1f MB" % (k, v / 1048576))
    return 0


if __name__ == "__main__":
    sys.exit(main())