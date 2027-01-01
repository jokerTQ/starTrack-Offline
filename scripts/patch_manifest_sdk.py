#!/usr/bin/env python3
"""Raise targetSdkVersion 26 -> 28 and allow cleartext traffic in the rebuilt APK.

Android 16 shows the one-time "built for an older version of Android" compatibility warning for
targetSdkVersion 24..27; 28 (Android 9) clears it while staying on the legacy storage path this
2020 Unity client uses. Android 9 also blocks cleartext HTTP by default once targetSdk >= 28, so
`<application android:usesCleartextTraffic="true">` is added in the same binary XML edit.

The shipped manifest also asks for `android.permission.RECEIVE_SMS` plus a pile of permissions
the offline single-player build never uses (phone state, microphone, storage, accounts, NFC,
Bluetooth, overlay/settings/...). Android 16 leaves restricted permissions ungranted for apps
installed through the phone's package installer, and the launcher's permission gate can stall
Unity on a pure black screen. Drop every permission/feature listed in offline_permissions.py
from the rebuilt manifest (the same list is applied again when merging the host APK).

Usage: python scripts/patch_manifest_sdk.py <apk> <out-manifest-path>
The caller replaces AndroidManifest.xml in the APK (e.g. with 7z) before zipalign/signing.
"""
from __future__ import annotations

import os
import struct
import sys
import zipfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from offline_permissions import UNNEEDED_FEATURES, UNNEEDED_PERMISSIONS  # noqa: E402

ATTR_TARGET_SDK = 0x01010270
ATTR_USES_CLEARTEXT = 0x010104EC
TARGET_SDK = 28
ANDROID_NS = "http://schemas.android.com/apk/res/android"

# ResXMLTree chunk types
CHUNK_XML = 0x0003
CHUNK_STRING_POOL = 0x0001
CHUNK_RESOURCE_MAP = 0x0180
CHUNK_START_ELEMENT = 0x0102
CHUNK_END_ELEMENT = 0x0103
CHUNK_START_NAMESPACE = 0x0100


def parse_strings(chunk: bytes) -> tuple[int, list[str]]:
    _, hs, size = struct.unpack_from("<HHI", chunk, 0)
    count, style_count, flags, strings_start, styles_start = struct.unpack_from("<IIIII", chunk, 8)
    if flags & 0x100:
        raise SystemExit("UTF-8 string pools are not supported by this manifest patcher")
    if style_count != 0:
        raise SystemExit("styled string pools are not supported by this manifest patcher")
    offsets = struct.unpack_from(f"<{count}I", chunk, hs)
    data_start = strings_start
    out = []
    for off in offsets:
        p = data_start + off
        length = struct.unpack_from("<H", chunk, p)[0]
        p += 2
        if length & 0x8000:
            length = ((length & 0x7FFF) << 16) | struct.unpack_from("<H", chunk, p)[0]
            p += 2
        out.append(chunk[p:p + length * 2].decode("utf-16le"))
    return flags, out


def build_string_pool(strings: list[str], flags: int) -> bytes:
    data = bytearray()
    offsets = []
    for s in strings:
        offsets.append(len(data))
        raw = s.encode("utf-16le")
        units = len(raw) // 2
        if units < 0x8000:
            data += struct.pack("<H", units)
        else:
            data += struct.pack("<HH", 0x8000 | (units >> 16), units & 0xFFFF)
        data += raw + b"\x00\x00"
    while len(data) % 4:
        data += b"\x00"
    strings_start = 28 + 4 * len(strings)  # style_count is 0
    chunk_size = strings_start + len(data)
    header = struct.pack("<HHIIIIII", CHUNK_STRING_POOL, 28, chunk_size, len(strings), 0, flags, strings_start, 0)
    return header + struct.pack(f"<{len(strings)}I", *offsets) + bytes(data)


def build_resource_map(ids: list[int]) -> bytes:
    return struct.pack("<HHI", CHUNK_RESOURCE_MAP, 8, 8 + 4 * len(ids)) + struct.pack(f"<{len(ids)}I", *ids)


def patch_manifest(data: bytes) -> tuple[bytes, bool]:
    xtype, xhs, xsize = struct.unpack_from("<HHI", data, 0)
    if xtype != CHUNK_XML or xhs != 8 or xsize != len(data):
        raise SystemExit("unexpected AndroidManifest.xml header")
    chunks = []
    off = 8
    while off < len(data):
        t, hs, size = struct.unpack_from("<HHI", data, off)
        chunks.append((t, data[off:off + size]))
        off += size

    pool_index = next(i for i, (t, _) in enumerate(chunks) if t == CHUNK_STRING_POOL)
    map_index = next(i for i, (t, _) in enumerate(chunks) if t == CHUNK_RESOURCE_MAP)
    flags, strings = parse_strings(chunks[pool_index][1])
    map_chunk = chunks[map_index][1]
    map_hs, map_size = struct.unpack_from("<HI", map_chunk, 2)
    res_ids = list(struct.unpack_from(f"<{(map_size - map_hs) // 4}I", map_chunk, map_hs))

    # Locate the android namespace prefix index, uses-sdk, application.
    ns_android = None
    changed = False
    for _, chunk in chunks:
        t, hs, size = struct.unpack_from("<HHI", chunk, 0)
        if t == CHUNK_START_NAMESPACE:
            pfx, uri = struct.unpack_from("<II", chunk, hs)
            if strings[uri] == ANDROID_NS:
                ns_android = uri
    if ns_android is None:
        raise SystemExit("android namespace declaration not found in manifest")

    def attrs_of(chunk: bytes):
        astart, asize, acount = struct.unpack_from("<HHH", chunk, 24)
        base = 16 + astart
        return base, asize, acount

    # 1) targetSdkVersion 26 -> 28 (in place).
    for idx, (t, chunk) in enumerate(chunks):
        if t != CHUNK_START_ELEMENT:
            continue
        _, name_idx = struct.unpack_from("<II", chunk, 16)
        if strings[name_idx] != "uses-sdk":
            continue
        base, asize, acount = attrs_of(chunk)
        buf = bytearray(chunk)
        for j in range(acount):
            p = base + j * asize
            _, aname, _, _, _, dtype, value = struct.unpack_from("<IIIHBBI", buf, p)
            res_id = res_ids[aname] if aname < len(res_ids) else 0
            if res_id == ATTR_TARGET_SDK or (aname < len(strings) and strings[aname] == "targetSdkVersion"):
                if dtype != 0x10:
                    raise SystemExit("targetSdkVersion is not an int")
                if value != TARGET_SDK:
                    struct.pack_into("<I", buf, p + 16, TARGET_SDK)
                    changed = True
                chunks[idx] = (t, bytes(buf))
        break
    else:
        raise SystemExit("uses-sdk element not found")

    # 2) <application android:usesCleartextTraffic="true">
    app_idx = None
    for idx, (t, chunk) in enumerate(chunks):
        if t != CHUNK_START_ELEMENT:
            continue
        _, name_idx = struct.unpack_from("<II", chunk, 16)
        if strings[name_idx] == "application":
            app_idx = idx
            break
    if app_idx is None:
        raise SystemExit("application element not found")
    t, chunk = chunks[app_idx]
    base, asize, acount = attrs_of(chunk)
    has_cleartext = False
    for j in range(acount):
        p = base + j * asize
        _, aname, _, _, _, _, _ = struct.unpack_from("<IIIHBBI", chunk, p)
        res_id = res_ids[aname] if aname < len(res_ids) else 0
        if res_id == ATTR_USES_CLEARTEXT or (aname < len(strings) and strings[aname] == "usesCleartextTraffic"):
            has_cleartext = True
    if not has_cleartext:
        if "usesCleartextTraffic" not in strings:
            strings.append("usesCleartextTraffic")
        new_name_idx = strings.index("usesCleartextTraffic")
        if new_name_idx >= len(res_ids):
            res_ids.extend([0] * (new_name_idx + 1 - len(res_ids)))
        res_ids[new_name_idx] = ATTR_USES_CLEARTEXT
        chunks[pool_index] = (CHUNK_STRING_POOL, build_string_pool(strings, flags))
        chunks[map_index] = (CHUNK_RESOURCE_MAP, build_resource_map(res_ids))

        buf = bytearray(chunk)
        insert_at = base + acount * asize
        attr = struct.pack("<IIIHBBI", ns_android, new_name_idx, 0xFFFFFFFF, 8, 0, 0x12, 0xFFFFFFFF)
        buf[insert_at:insert_at] = attr
        struct.pack_into("<H", buf, 28, acount + 1)      # attributeCount
        struct.pack_into("<I", buf, 4, len(buf))         # element chunk size
        chunks[app_idx] = (t, bytes(buf))
        changed = True

    # 3) drop permissions/features the offline build never uses (offline_permissions.py):
    #    RECEIVE_SMS (Android 16 restricted) and the phone/mic/storage/account/NFC/Bluetooth/...
    #    pile the official SDK asks for. Keeps the startup permission gate from stalling Unity.
    remove = set()
    for idx, (t, chunk) in enumerate(chunks):
        if t != CHUNK_START_ELEMENT:
            continue
        _, name_idx = struct.unpack_from("<II", chunk, 16)
        tag = strings[name_idx]
        if tag in ("uses-permission", "uses-permission-sdk-23"):
            unwanted = UNNEEDED_PERMISSIONS
        elif tag == "uses-feature":
            unwanted = UNNEEDED_FEATURES
        else:
            continue
        base, asize, acount = attrs_of(chunk)
        for j in range(acount):
            p = base + j * asize
            _, aname, _, _, _, dtype, value = struct.unpack_from("<IIIHBBI", chunk, p)
            res_id = res_ids[aname] if aname < len(res_ids) else 0
            if ((res_id == 0x01010003 or (aname < len(strings) and strings[aname] == "name"))
                    and dtype == 0x03 and value < len(strings)
                    and strings[value] in unwanted):
                remove.add(idx)
                if idx + 1 < len(chunks) and chunks[idx + 1][0] == CHUNK_END_ELEMENT:
                    remove.add(idx + 1)
                changed = True
                break
    if remove:
        chunks = [item for idx, item in enumerate(chunks) if idx not in remove]

    body = b"".join(chunk for _, chunk in chunks)
    out = struct.pack("<HHI", CHUNK_XML, 8, 8 + len(body)) + body
    return out, changed


def main() -> int:
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    apk, out_path = sys.argv[1], sys.argv[2]
    with zipfile.ZipFile(apk) as z:
        manifest = z.read("AndroidManifest.xml")
    patched, changed = patch_manifest(manifest)
    with open(out_path, "wb") as f:
        f.write(patched)
    print(f"manifest: {len(manifest)} -> {len(patched)} bytes; changed={changed} "
          f"(targetSdk={TARGET_SDK}, usesCleartextTraffic=true, unneeded permissions/features removed)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
