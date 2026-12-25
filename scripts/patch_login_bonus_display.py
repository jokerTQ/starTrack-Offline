"""Fix the LoginBonusGroupDisplay_CNAN group-8 line in a design hot-update bundle.

Why: the client's TextDesign_UILoginBonus.HandleReadTextBody splits every line on a single
space (" ") -- the shipped lines look like "2   13      N        Y\\r\\n". The main repo's
gacha patch appended the custom group-8 entry with TABs ("8\\t29\\tN\\tY\\n"), so the client
parsed it as a one-field line, warned and skipped it. Group 8 therefore never entered
UILoginBonus._displayMethods:

  * the panel never showed (or claimed) group 8;
  * PlayerLoginBonus.AllLoginBonusGroupChecked scans every group the server sends, so it
    stayed false forever -> every return to town re-opened the daily sign-in panel and,
    after closing it, the beginner reward ("活动") panel.

The server data (login_bonus_CNAN rows 800000001..7, mails 70000001..4, giftboxes) is already
in the bundle; only the separators of that one text line are wrong.

Usage:
    python scripts/patch_login_bonus_display.py                 # default: work/patchroot-lite + work/patchroot
    python scripts/patch_login_bonus_display.py <bundle.unity3d> [...]
"""
import os
import shutil
import sys
import tempfile
from pathlib import Path

import UnityPy

ASSET_NAME = "LoginBonusGroupDisplay_CNAN"
# Same columns as the shipped "7   29      N        Y" line: group sprite_id show_duration visible.
FIXED_LINE = "8   29      N        Y\r\n"
BROKEN_LINE = "8\t29\tN\tY\n"


def decode(raw: bytes) -> str:
    return bytes(b ^ 0xFF for b in raw[::-1]).decode("utf-8")


def encode(text: str) -> bytes:
    return bytes(b ^ 0xFF for b in text.encode("utf-8"))[::-1]


def client_parse(text: str) -> list[tuple[int, int, bool, bool]]:
    """Replica of TextDesign_UILoginBonus.HandleReadTextBody (space-split, Y/N flags)."""
    out = []
    for line in text.splitlines():
        cols = [c for c in line.strip().split(" ") if c]
        if len(cols) < 2:
            continue
        try:
            group, sprite = int(cols[0]), int(cols[1])
        except ValueError:
            continue
        show = len(cols) >= 3 and cols[2].upper() == "Y"
        vis = len(cols) >= 4 and cols[3].upper() == "Y"
        out.append((group, sprite, show, vis))
    return out


def fix_text(text: str) -> str:
    if BROKEN_LINE in text:
        return text.replace(BROKEN_LINE, FIXED_LINE, 1)
    if "8\t" in text or "\t8\t" in text:
        raise SystemExit("unexpected tab-separated group-8 line; inspect the asset first")
    return text  # already fixed (or not ours to touch)


def patch_bundle(path: Path) -> bool:
    env = UnityPy.load(str(path))
    target = None
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        ta = obj.read()
        if ta.m_Name == ASSET_NAME:
            target = (obj, ta)
            break
    if target is None:
        return False
    obj, ta = target
    raw = ta.m_Script
    raw = raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
    before = decode(raw)
    if 8 in [g for g, *_ in client_parse(before)] and BROKEN_LINE not in before:
        print(f"{path.name}: already fixed (groups {[g for g, *_ in client_parse(before)]})")
        return True
    after = fix_text(before)
    if after == before:
        print(f"{path.name}: no group-8 line found; skipped")
        return False
    groups = [g for g, *_ in client_parse(after)]
    if 8 not in groups or not (groups == [2, 3, 4, 5, 6, 7, 8]):
        raise SystemExit(f"{path.name}: client parser sees {groups}, expected 2..8")

    ta.m_Script = encode(after).decode("utf-8", "surrogateescape")
    obj.save_typetree(ta)
    tmp = Path(tempfile.mkdtemp(prefix="design_fix_"))
    new_path = str(path) + ".new"
    try:
        env.save(pack="original", out_path=str(tmp))
        produced = list(tmp.glob("*.unity3d"))
        if len(produced) != 1:
            raise SystemExit(f"{path.name}: UnityPy wrote {len(produced)} bundles")
        # UnityPy keeps the source bundle open on Windows until the env is released.
        target = None
        del obj, ta, env
        import gc
        gc.collect()
        shutil.copyfile(produced[0], new_path)
        try:
            os.replace(new_path, str(path))
        except PermissionError:
            os.remove(new_path)
            raise SystemExit(f"{path.name}: still open by another process; close it and retry")
    finally:
        shutil.rmtree(tmp, ignore_errors=True)
        if os.path.exists(new_path):
            os.remove(new_path)

    # Re-open from disk and make sure the client would now parse all seven groups.
    env2 = UnityPy.load(str(path))
    for obj2 in env2.objects:
        if obj2.type.name != "TextAsset":
            continue
        ta2 = obj2.read()
        if ta2.m_Name == ASSET_NAME:
            raw2 = ta2.m_Script
            raw2 = raw2.encode("utf-8", "surrogateescape") if isinstance(raw2, str) else bytes(raw2)
            text2 = decode(raw2)
            assert FIXED_LINE in text2, "fixed line missing after save"
            assert [g for g, *_ in client_parse(text2)] == [2, 3, 4, 5, 6, 7, 8]
            print(f"{path.name}: patched; line={FIXED_LINE!r}; client groups={[g for g, *_ in client_parse(text2)]}")
            return True
    raise SystemExit(f"{path.name}: asset vanished after save")


def default_bundles(repo: Path) -> list[Path]:
    """Newest cumulative design_bin_1 bundle of each patchroot tree (the client loads the highest version)."""
    out = []
    for sub in ("work/patchroot-lite/assets/design", "work/patchroot/assets/design"):
        d = repo / sub
        if not d.is_dir():
            continue
        cands = []
        for p in d.glob("design_bin_1_*.unity3d"):
            try:
                cands.append((int(p.stem.rsplit("_", 1)[1]), p))
            except ValueError:
                pass
        if cands:
            out.append(max(cands)[1])
    return out


def main() -> int:
    repo = Path(__file__).resolve().parent.parent
    if len(sys.argv) > 1:
        targets = [Path(a) for a in sys.argv[1:]]
    else:
        targets = default_bundles(repo)
    touched = 0
    for t in targets:
        if not t.is_file():
            print("missing:", t)
            continue
        if patch_bundle(t):
            touched += 1
    print("done:", touched, "bundle(s)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())