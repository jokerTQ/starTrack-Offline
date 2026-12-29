"""Fix the 7-day 游击士的考核计划 (group 8) rewards in the design hot-update bundle.

Two problems in the custom group-8 rows:
  * the gifted characters were 3★/4★ (1803 克萝蒂亚, 4604 罗伊德, 2604 尤莉亚, 4704 艾莉)
    instead of 5★ (1805, 4605, 2605, 4705);
  * the login_bonus grade column (chest tier 0/1/2 -> DailyBonus_box1/2/3) was filled with
    the character's rarity (5/3/4/4/4), so the box sprites on those days do not exist.

Days 3 and 7 used the shipped mail rows 100003/100007, whose giftboxes 100003/100007 are also
group 2's rewards. To keep group 2 untouched, this adds group-8-only mail/giftbox rows
70000005/70000006 (same 200 BC + 5★ role) and points the group-8 day rows at them.

For each patchroot tree the newest design_bin_1_* bundle is read, the target rows rewritten in
place / new rows appended, and the result saved as design_bin_1_<old+1>.unity3d; the holder
mapping and holderVersion are bumped the same way patch_quest_intro_avg.py does.

Usage (from the repo root):
    python scripts/patch_login_bonus_rewards.py --check
    python scripts/patch_login_bonus_rewards.py
"""
import argparse
import struct
import sys
import tempfile
from pathlib import Path

import UnityPy

sys.path.insert(0, str(Path(__file__).resolve().parent))
import patch_quest_intro_avg as _quest  # noqa: E402
from patch_quest_intro_avg import bump_holder  # noqa: E402

HOLDER_MAPPING = "design/design_bin_1.unity3d"

LOGIN_TABLE = "login_bonus_CNAN"
MAIL_TABLE = "mail_CNAN"
GIFT_TABLE = "giftbox_CNAN"
DISPLAY_TABLE = "LoginBonusGroupDisplay_CNAN"

# login_bonus_CNAN: group, day, grade, mail, id
LOGIN_FMT = "<iiiii"
LOGIN_LEN = struct.calcsize(LOGIN_FMT)
# mail_CNAN: int32_0, bool sticky, int32_2..int32_7, id
MAIL_FMT = "<i?iiiiiii"
MAIL_LEN = struct.calcsize(MAIL_FMT)
# giftbox_CNAN: 25 types, 25 ids, 25 amounts, id
GIFT_FMT = "<76i"
GIFT_LEN = struct.calcsize(GIFT_FMT)

TARGET_DAYS = {
    # id: (day, grade, mail)
    800000001: (1, 2, 200010001),
    800000002: (2, 2, 70000001),
    800000003: (3, 2, 70000005),
    800000004: (4, 1, 70000002),
    800000005: (5, 2, 70000003),
    800000006: (6, 1, 70000004),
    800000007: (7, 2, 70000006),
}
NEW_MAILS = {70000005: 70000005, 70000006: 70000006}
GIFT_ROLE_FIX = {70000001: (1803, 1805), 70000003: (2604, 2605)}
NEW_GIFTS = {
    70000005: [(1, 1, 200), (3, 4605, 1)],
    70000006: [(1, 1, 200), (3, 4705, 1)],
}


def parse_rows(blob: bytes, fmt: str, length: int):
    ts, count = struct.unpack_from("<ii", blob, 0)
    if 8 + count * length != len(blob):
        raise SystemExit(f"table length mismatch: header {count} x {length} != {len(blob)}")
    rows = [list(struct.unpack_from(fmt, blob, 8 + i * length)) for i in range(count)]
    return ts, rows


def encode_rows(rows, fmt: str) -> bytes:
    return b"".join(struct.pack(fmt, *row) for row in rows)


def rebuild(blob: bytes, rows, fmt: str, length: int) -> bytes:
    ts, _ = struct.unpack_from("<ii", blob, 0)
    return blob[:4] + struct.pack("<i", len(rows)) + encode_rows(rows, fmt)


def read_assets(path: Path) -> dict[str, bytes]:
    out = {}
    for obj in UnityPy.load(str(path)).objects:
        if obj.type.name != "TextAsset":
            continue
        ta = obj.read()
        raw = ta.m_Script
        out[ta.m_Name] = raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
    return out


def display_text(raw: bytes) -> str:
    return bytes(b ^ 0xFF for b in raw[::-1]).decode("utf-8")


def client_display_groups(text: str) -> list[int]:
    groups = []
    for line in text.splitlines():
        cols = [c for c in line.strip().split(" ") if c]
        if len(cols) < 2:
            continue
        try:
            groups.append(int(cols[0]))
        except ValueError:
            pass
    return groups


def gift_entries(row: list[int]):
    return [(row[i], row[25 + i], row[50 + i]) for i in range(25)
            if row[i] or row[25 + i] or row[50 + i]]


def set_gift_entries(row: list[int], entries) -> None:
    if len(entries) > 25:
        raise SystemExit("too many giftbox entries")
    out = [0] * 76
    out[75] = row[75]
    for i, (t, pid, amount) in enumerate(entries):
        out[i], out[25 + i], out[50 + i] = t, pid, amount
    row[:] = out


def patched(lb_rows, mail_rows, gift_rows) -> bool:
    lb = {r[4]: r for r in lb_rows}
    for rid, (day, grade, mail) in TARGET_DAYS.items():
        r = lb.get(rid)
        if r is None or r[0] != 8 or r[1] != day or r[2] != grade or r[3] != mail:
            return False
    mail = {r[8]: r for r in mail_rows}
    gift = {r[75]: r for r in gift_rows}
    for gid, want in NEW_GIFTS.items():
        if gid not in mail or mail[gid][6] != gid or gid not in gift:
            return False
        if sorted(gift_entries(gift[gid])) != sorted(want):
            return False
    for gid, (old_role, new_role) in GIFT_ROLE_FIX.items():
        if gid not in gift:
            return False
        roles = [pid for t, pid, _ in gift_entries(gift[gid]) if t == 3]
        if roles != [new_role]:
            return False
    return True


def patch_tables(raw: dict[str, bytes]) -> dict[str, bytes]:
    lb_ts, lb_rows = parse_rows(raw[LOGIN_TABLE], LOGIN_FMT, LOGIN_LEN)
    if encode_rows(lb_rows, LOGIN_FMT) != raw[LOGIN_TABLE][8:]:
        raise SystemExit("login_bonus_CNAN round-trip mismatch")
    _, mail_rows = parse_rows(raw[MAIL_TABLE], MAIL_FMT, MAIL_LEN)
    if encode_rows(mail_rows, MAIL_FMT) != raw[MAIL_TABLE][8:]:
        raise SystemExit("mail_CNAN round-trip mismatch")
    _, gift_rows = parse_rows(raw[GIFT_TABLE], GIFT_FMT, GIFT_LEN)
    if encode_rows(gift_rows, GIFT_FMT) != raw[GIFT_TABLE][8:]:
        raise SystemExit("giftbox_CNAN round-trip mismatch")

    if patched(lb_rows, mail_rows, gift_rows):
        return {}

    if 8 not in client_display_groups(display_text(raw[DISPLAY_TABLE])):
        raise SystemExit("LoginBonusGroupDisplay_CNAN lacks group 8; run patch_login_bonus_display.py first")

    mail_by_id = {r[8]: r for r in mail_rows}
    if 70000001 not in mail_by_id:
        raise SystemExit("template mail 70000001 missing")
    for new_id, gift_id in NEW_MAILS.items():
        if new_id not in mail_by_id:
            row = list(mail_by_id[70000001])
            row[6] = gift_id
            row[8] = new_id
            mail_rows.append(row)
        elif mail_by_id[new_id][6] != gift_id:
            raise SystemExit(f"mail {new_id} exists with unexpected giftbox")

    gift_by_id = {r[75]: r for r in gift_rows}
    for gid, (old_role, new_role) in GIFT_ROLE_FIX.items():
        if gid not in gift_by_id:
            raise SystemExit(f"giftbox {gid} missing")
        entries = gift_entries(gift_by_id[gid])
        role_slots = [k for k, (t, pid, _) in enumerate(entries) if t == 3]
        if len(role_slots) != 1 or entries[role_slots[0]][1] not in (old_role, new_role):
            raise SystemExit(f"giftbox {gid} has unexpected role entries {entries}")
        t, _, amount = entries[role_slots[0]]
        entries[role_slots[0]] = (t, new_role, amount)
        set_gift_entries(gift_by_id[gid], entries)
    for gid, want in NEW_GIFTS.items():
        if gid not in gift_by_id:
            row = [0] * 76
            row[75] = gid
            set_gift_entries(row, want)
            gift_rows.append(row)

    lb_by_id = {r[4]: r for r in lb_rows}
    for rid, (day, grade, mail) in TARGET_DAYS.items():
        r = lb_by_id.get(rid)
        if r is None or r[0] != 8 or r[1] != day:
            raise SystemExit(f"login_bonus row {rid} missing or not group 8 day {day}")
        r[2] = grade
        r[3] = mail

    out = dict(raw)
    out[LOGIN_TABLE] = rebuild(raw[LOGIN_TABLE], lb_rows, LOGIN_FMT, LOGIN_LEN)
    out[MAIL_TABLE] = rebuild(raw[MAIL_TABLE], mail_rows, MAIL_FMT, MAIL_LEN)
    out[GIFT_TABLE] = rebuild(raw[GIFT_TABLE], gift_rows, GIFT_FMT, GIFT_LEN)
    return {k: out[k] for k in (LOGIN_TABLE, MAIL_TABLE, GIFT_TABLE)}


def write_bundle(base: Path, changed: dict[str, bytes], new_ver: int) -> Path:
    env = UnityPy.load(str(base))
    touched = 0
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        ta = obj.read()
        if ta.m_Name in changed:
            ta.m_Script = changed[ta.m_Name].decode("utf-8", "surrogateescape")
            obj.save_typetree(ta)
            touched += 1
    if touched != len(changed):
        raise SystemExit(f"{base.name}: wrote {touched} TextAssets, expected {len(changed)}")
    tmp = Path(tempfile.mkdtemp(prefix="design_fix_"))
    try:
        env.save(pack="original", out_path=str(tmp))
        produced = list(tmp.glob("*.unity3d"))
        if len(produced) != 1:
            raise SystemExit(f"{base.name}: UnityPy wrote {len(produced)} bundles")
        target = base.parent / f"{base.name.rsplit('_', 1)[0]}_{new_ver}.unity3d"
        target.write_bytes(produced[0].read_bytes())
    finally:
        import shutil
        shutil.rmtree(tmp, ignore_errors=True)
    return target


def holder_version(holder_path: Path, mapping: str) -> int:
    env = UnityPy.load(str(holder_path))
    obj = next(o for o in env.objects if o.type.name == "MonoBehaviour")
    raw = obj.get_raw_data()
    pos = 0x2C
    _, pos = _quest._rsl(raw, pos)
    _, pos = _quest._rsl(raw, pos)
    _, pos = _quest._rsl(raw, pos)
    dep_count = struct.unpack_from("<i", raw, pos)[0]
    pos += 4
    for _ in range(dep_count):
        _, pos = _quest._rsl(raw, pos)
    vk, pos = _quest._rsl(raw, pos)
    count = struct.unpack_from("<i", raw, pos)[0]
    pos += 4
    versions = [struct.unpack_from("<iii", raw, pos + 12 * i) for i in range(count)]
    return versions[vk.index(mapping)][0]


def sync_holder(assets_dir: Path, version: int, size_bytes: int, check: bool) -> None:
    holder = assets_dir / "holder" / "assetbundleHolder.unity3d"
    cur_map = holder_version(holder, HOLDER_MAPPING)
    if cur_map >= version:
        return
    if check:
        print(f"  holder stale: {HOLDER_MAPPING} -> {cur_map}, expected {version}")
        return
    bump_holder(holder, HOLDER_MAPPING, version, -(-size_bytes // 1024))
    hv = assets_dir / "holder" / "holderVersion.txt"
    cur_stamp = int(hv.read_text(encoding="utf-8").strip())
    hv.write_text(str(cur_stamp + 1), encoding="utf-8")
    print(f"  holderVersion.txt: {cur_stamp} -> {cur_stamp + 1}")


def patch_tree(assets_dir: Path, check: bool) -> None:
    design = assets_dir / "design"
    cands = list(design.glob("design_bin_1_*.unity3d"))
    base = max(cands, key=lambda p: int(p.stem.rsplit("_", 1)[1]))
    old_ver = int(base.stem.rsplit("_", 1)[1])
    new_ver = old_ver + 1
    print(f"== {assets_dir}  base={base.name}")
    raw = read_assets(base)
    changed = patch_tables(raw)
    if not changed:
        print("  already patched")
        sync_holder(assets_dir, old_ver, base.stat().st_size, check)
        return
    for name in changed:
        print(f"  {name}: {len(raw[name])} -> {len(changed[name])} bytes")
    if check:
        print("  --check: applicable, nothing written")
        return
    target = write_bundle(base, changed, new_ver)
    after = read_assets(target)
    if set(after) != set(raw):
        raise SystemExit("bundle table set changed")
    diff = sorted(n for n in raw if raw[n] != after[n])
    if diff != sorted(changed):
        raise SystemExit(f"unexpected changed TextAssets: {diff}")
    for name in changed:
        if after[name] != changed[name]:
            raise SystemExit(f"{name} read back differs")
    print(f"  wrote {target.name} ({target.stat().st_size} bytes)")
    sync_holder(assets_dir, new_ver, target.stat().st_size, check)


def main() -> int:
    root = Path(__file__).resolve().parent.parent
    ap = argparse.ArgumentParser()
    ap.add_argument("--check", action="store_true")
    ap.add_argument("--trees", nargs="*", default=None)
    args = ap.parse_args()
    trees = [Path(t) for t in args.trees] if args.trees else [
        root / "work" / "patchroot" / "assets",
        root / "work" / "patchroot-lite" / "assets",
    ]
    for tree in trees:
        if not (tree / "design").is_dir():
            print("skip (missing):", tree)
            continue
        patch_tree(tree, args.check)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
