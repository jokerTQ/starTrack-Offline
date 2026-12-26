"""Clear quest 103's client-side AvgOnIntro in the design hot-update bundle.

Why: the journal's quest list (UIGuildQuestLabelsCtrl, the `else` branch at
  if (!questReadList.Contains(num) && startableQuests.Contains(num)) TriggerAvg(num);
) plays `R_DesignQuestRow.AvgOnIntro` the first time a startable quest row is
tapped -- before 接受 is pressed. That row comes from the client's own
design table (design_bin_1_*.unity3d -> TextAsset "quest"), not from the
server export story-mainline.json, so zeroing avg_on_intro on the server side
never stopped this. AVG 10005 is instead pushed by the server after accept
(`quest_start_story` {quest:103, trigger:100001} in story-mainline.json).

What this does, per patchroot tree (work/patchroot/assets and
work/patchroot-lite/assets):
  * reads the newest design_bin_1_*.unity3d, walks the "quest" table,
    checks every record re-encodes byte-identically to the shipped blob;
  * sets row id 103 avg_on_intro 10005 -> 0, re-encodes that one record
    (fixed layout, same length) and asserts only that row's bytes changed;
  * saves it as design_bin_1_<old+1>.unity3d next to the base (the old file
    stays; the holder is what tells the client which version to load);
  * updates holder/assetbundleHolder.unity3d record for
    design/design_bin_1.unity3d -> new version, same checksum, new size KB;
  * bumps holder/holderVersion.txt by 1 so the offline host notices the
    embedded tree is newer than whatever it extracted earlier
    (OfflineServerRuntime.PatchTreeIsCurrent compares that file).

Usage (from the repo root):
    python scripts/patch_quest_intro_avg.py --check
    python scripts/patch_quest_intro_avg.py
"""
import argparse
import gc
import os
import shutil
import struct
import sys
import tempfile
from pathlib import Path

import UnityPy

QUEST_ID = 103
OLD_INTRO = 10005
NEW_INTRO = 0

I32, I64, BOOL, STR, F32 = "i32", "i64", "bool", "str", "f32"
FMT = {"i32": "<i", "i64": "<q", "i16": "<h", "u16": "<H", "u8": "<B", "f32": "<f", "f64": "<d"}

# R_DesignQuestRow.cs:132 -- identical to work/design_dump.py SCHEMAS["quest"] in the main repo.
QUEST_SCHEMA = [
    ("type", I32), ("repeatable", BOOL), ("expirable", BOOL), ("date_time_zone", I32),
    ("date_start", STR), ("date_end", STR), ("date_cycle", I32), ("name", I32),
    ("client", I32), ("recommended_lv", I32), ("avg_on_intro", I32),
    ("desc_on_qualify", I32), ("desc_on_pending", I32), ("desc_on_complete", I32),
    ("desc_on_fail", I32), ("trigger_on_browse", I32), ("trigger_on_qualify", I32),
    ("trigger_on_reward", I32), ("notify_on_complete", STR),
    ("notify_remove_on_finish", I32), ("step_count", I32),
    ("step_descs_on_pending", (I32, 20)), ("step_descs_on_complete", (I32, 20)),
    ("step_triggers_on_check", (I32, 20)), ("step_notify_on_complete", (I32, 20)),
    ("id", I32),
]


def _rstr(data: bytes, pos: int):
    (size,) = struct.unpack_from("<H", data, pos)
    raw = data[pos + 2:pos + 2 + size]
    return raw.decode("utf-8", "replace"), pos + 2 + size


def _wstr(text: str) -> bytes:
    raw = text.encode("utf-8", "surrogateescape")
    if len(raw) > 0xFFFF:
        raise ValueError("string does not fit the uint16 length prefix")
    return struct.pack("<H", len(raw)) + raw


def read_record(data: bytes, pos: int):
    row = {}
    for name, kind in QUEST_SCHEMA:
        if isinstance(kind, tuple):
            base, n = kind
            if base == "str":
                vals = []
                for _ in range(n):
                    v, pos = _rstr(data, pos)
                    vals.append(v)
                row[name] = vals
            elif base == "bool":
                row[name] = [b != 0 for b in data[pos:pos + n]]
                pos += n
            else:
                fmt = FMT[base]
                w = struct.calcsize(fmt)
                row[name] = [struct.unpack_from(fmt, data, pos + w * i)[0] for i in range(n)]
                pos += w * n
        elif kind == "bool":
            row[name] = data[pos] != 0
            pos += 1
        elif kind == "str":
            row[name], pos = _rstr(data, pos)
        else:
            fmt = FMT[kind]
            row[name] = struct.unpack_from(fmt, data, pos)[0]
            pos += struct.calcsize(fmt)
    return row, pos


def encode_record(row: dict) -> bytes:
    out = bytearray()
    for name, kind in QUEST_SCHEMA:
        v = row[name]
        if isinstance(kind, tuple):
            base, n = kind
            if len(v) != n:
                raise ValueError(f"column {name}: {len(v)} values, layout wants {n}")
            if base == "str":
                for item in v:
                    out += _wstr(item)
            elif base == "bool":
                out += bytes(1 if item else 0 for item in v)
            else:
                fmt = FMT[base]
                out += struct.pack("<" + fmt[1] * n, *v)
        elif kind == "bool":
            out += bytes([1 if v else 0])
        elif kind == "str":
            out += _wstr(v)
        else:
            out += struct.pack(FMT[kind], v)
    return bytes(out)


def walk(blob: bytes):
    ts, count = struct.unpack_from("<ii", blob, 0)
    pos, rows = 8, []
    for _ in range(count):
        begin = pos
        row, pos = read_record(blob, pos)
        rows.append((begin, pos, row))
    return ts, count, rows


def read_quest_blob(bundle: Path) -> bytes:
    for o in UnityPy.load(str(bundle)).objects:
        if o.type.name != "TextAsset":
            continue
        d = o.read()
        if d.m_Name == "quest":
            s = d.m_Script
            return s.encode("utf-8", "surrogateescape") if isinstance(s, str) else bytes(s)
    raise SystemExit(f"{bundle.name}: no TextAsset 'quest'")


def patch_blob(blob: bytes):
    ts, count, rows = walk(blob)
    if count != len(rows) or rows[-1][1] != len(blob):
        raise SystemExit("quest 表走查不到表尾")
    for begin, end, row in rows:
        if encode_record(row) != blob[begin:end]:
            raise SystemExit(f"quest {row['id']}: 重编码与原始字节漂移，schema 不对")
    hits = [(b, e, r) for b, e, r in rows if r["id"] == QUEST_ID]
    if len(hits) != 1:
        raise SystemExit(f"quest 表里 id={QUEST_ID} 的行数 = {len(hits)}")
    begin, end, row = hits[0]
    if row["avg_on_intro"] == NEW_INTRO:
        return None  # already patched
    if row["avg_on_intro"] != OLD_INTRO:
        raise SystemExit(f"quest {QUEST_ID}: avg_on_intro={row['avg_on_intro']}，预期 {OLD_INTRO}")
    fixed = dict(row)
    fixed["avg_on_intro"] = NEW_INTRO
    enc = encode_record(fixed)
    if len(enc) != end - begin:
        raise SystemExit("改后的记录长度变了")
    out = bytearray(blob)
    out[begin:end] = enc
    merged = bytes(out)
    mts, mcount, mrows = walk(merged)
    if mts != ts or mcount != count or mrows[-1][1] != len(merged):
        raise SystemExit("改后的 quest 表走查失败")
    changed = [r["id"] for (b, e, r), (b2, e2, _) in zip(rows, mrows) if merged[b2:e2] != blob[b:e]]
    if changed != [QUEST_ID]:
        raise SystemExit(f"改动行不是预期的一行：{changed}")
    print(f"  quest {QUEST_ID}: avg_on_intro {OLD_INTRO} -> {NEW_INTRO}")
    return merged


def write_new_bundle(base: Path, new_blob: bytes, new_ver: int) -> Path:
    env = UnityPy.load(str(base))
    touched = 0
    for o in env.objects:
        if o.type.name != "TextAsset":
            continue
        ta = o.read()
        if ta.m_Name == "quest":
            ta.m_Script = new_blob.decode("utf-8", "surrogateescape")
            o.save_typetree(ta)
            touched += 1
    if touched != 1:
        raise SystemExit(f"{base.name}: wrote {touched} TextAssets, expected 1")
    tmp = Path(tempfile.mkdtemp(prefix="design_fix_"))
    try:
        env.save(pack="original", out_path=str(tmp))
        produced = list(tmp.glob("*.unity3d"))
        if len(produced) != 1:
            raise SystemExit(f"{base.name}: UnityPy wrote {len(produced)} bundles")
        target = base.parent / f"{base.name.rsplit('_', 1)[0]}_{new_ver}.unity3d"
        shutil.copyfile(produced[0], target)
    finally:
        shutil.rmtree(tmp, ignore_errors=True)
    return target


def verify_target(base: Path, target: Path, new_ver: int) -> None:
    """Re-read from disk: every TextAsset identical to the base except 'quest'."""
    def assets(p: Path):
        out = {}
        for o in UnityPy.load(str(p)).objects:
            if o.type.name != "TextAsset":
                continue
            d = o.read()
            s = d.m_Script
            out[d.m_Name] = s.encode("utf-8", "surrogateescape") if isinstance(s, str) else bytes(s)
        return out

    a, b = assets(base), assets(target)
    if set(a) != set(b):
        raise SystemExit("bundle 表名变了")
    diff = [n for n in a if a[n] != b[n]]
    if diff != ["quest"]:
        raise SystemExit(f"变化的 TextAsset 不是只有 quest：{diff}")
    _, _, rows = walk(b["quest"])
    row = next(r for _, _, r in rows if r["id"] == QUEST_ID)
    if row["avg_on_intro"] != NEW_INTRO:
        raise SystemExit("落盘后 quest 103 avg_on_intro 不是 0")
    print(f"  {target.name}  {target.stat().st_size} 字节  自检通过（仅 quest 表变，{new_ver} > {base.stem.rsplit('_', 1)[1]}）")


# ---------------------------------------------------------------- holder codec
# Same hand-rolled MonoBehaviour parse as starTrack work/import_supplemental_art.py (Holder).
def _rs(buf, pos):
    size = struct.unpack_from("<i", buf, pos)[0]
    pos += 4
    text = buf[pos:pos + size].decode("utf-8")
    pos = (pos + size + 3) & ~3
    return text, pos


def _rsl(buf, pos):
    count = struct.unpack_from("<i", buf, pos)[0]
    pos += 4
    out = []
    for _ in range(count):
        text, pos = _rs(buf, pos)
        out.append(text)
    return out, pos


def _wsl(keys):
    out = bytearray(struct.pack("<i", len(keys)))
    for text in keys:
        raw = text.encode("utf-8")
        out += struct.pack("<i", len(raw)) + raw
        out += b"\x00" * (-len(raw) & 3)
    return bytes(out)


def bump_holder(holder_path: Path, mapping: str, new_version: int, size_kb: int) -> None:
    env = UnityPy.load(str(holder_path))
    obj = next(o for o in env.objects if o.type.name == "MonoBehaviour")
    raw = obj.get_raw_data()
    pos = 0x2C
    head = raw[:pos]
    mk, pos = _rsl(raw, pos)
    mv, pos = _rsl(raw, pos)
    dep_start = pos
    _, pos = _rsl(raw, pos)
    dep_count = struct.unpack_from("<i", raw, pos)[0]
    pos += 4
    for _ in range(dep_count):
        _, pos = _rsl(raw, pos)
    dep_bytes = raw[dep_start:pos]
    vk, pos = _rsl(raw, pos)
    count = struct.unpack_from("<i", raw, pos)[0]
    pos += 4
    versions = [struct.unpack_from("<iii", raw, pos + 12 * i) for i in range(count)]
    pos += 12 * count
    if pos != len(raw):
        raise SystemExit("holder 解析没走到末尾")
    if mapping not in vk:
        raise SystemExit(f"holder 里没有 {mapping}")
    i = vk.index(mapping)
    old = versions[i]
    versions[i] = (new_version, old[1], size_kb)
    out = bytearray(head) + _wsl(mk) + _wsl(mv) + dep_bytes + _wsl(vk)
    out += struct.pack("<i", len(versions))
    for rec in versions:
        out += struct.pack("<iii", *rec)
    obj.set_raw_data(bytes(out))
    holder_path.write_bytes(env.file.save())
    print(f"  holder {mapping}: {old} -> {versions[i]}")


def patch_tree(assets_dir: Path, check: bool) -> None:
    design = assets_dir / "design"
    base = max(design.glob("design_bin_1_*.unity3d"), key=lambda p: int(p.stem.rsplit("_", 1)[1]))
    old_ver = int(base.stem.rsplit("_", 1)[1])
    new_ver = old_ver + 1
    print(f"== {assets_dir}  base={base.name}")
    blob = read_quest_blob(base)
    merged = patch_blob(blob)
    if merged is None:
        print("  已经修过（avg_on_intro 已是 0）")
        return
    if check:
        print("  --check：可应用，未落盘")
        return
    target = write_new_bundle(base, merged, new_ver)
    verify_target(base, target, new_ver)
    size_kb = -(-target.stat().st_size // 1024)
    bump_holder(assets_dir / "holder" / "assetbundleHolder.unity3d",
                "design/design_bin_1.unity3d", new_ver, size_kb)
    hv = assets_dir / "holder" / "holderVersion.txt"
    cur = int(hv.read_text(encoding="utf-8").strip())
    if cur < new_ver:  # never let the stamp go backwards
        hv.write_text(str(cur + 1), encoding="utf-8")
        print(f"  holderVersion.txt: {cur} -> {cur + 1}")
    gc.collect()


def main() -> int:
    root = Path(__file__).resolve().parent.parent
    ap = argparse.ArgumentParser()
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--trees", nargs="*", default=None,
                    help="patchroot assets dirs (default: work/patchroot/assets + work/patchroot-lite/assets)")
    args = ap.parse_args()
    trees = [Path(t) for t in args.trees] if args.trees else [
        root / "work" / "patchroot" / "assets",
        root / "work" / "patchroot-lite" / "assets",
    ]
    for t in trees:
        if not (t / "design").is_dir():
            print("skip (missing):", t)
            continue
        patch_tree(t, args.check)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())