"""发布第一层资源热更：patchroot 按文件增量更新。

做什么：
  1. 扫描 work/patchroot-lite/assets（patchroot 树）和 work/data/*.json（服务端 overlay）；
  2. 与 patch 分支上现有的 manifest.json 比对 sha256：
       - 内容没变的文件沿用旧条目的 (tag, asset)（不需要重新上传、也不需要下载）；
       - 新增/变化的文件上传为 GitHub Release 资产（tag = patch-r<revision>，prerelease，
         不会抢走「Latest」APK 发布位）；
       - 与 APK 内嵌基线一致、从未变更的文件不带 tag/asset（baseline 条目，设备上已有）；
  3. 新 manifest.json 用 git plumbing 推到仓库的 patch 分支（不碰当前工作区的 main）；
  4. 首次运行（远端还没有 patch 分支）只发布 revision=0 的基线清单，不上传任何文件。

设备端（PatchUpdater）启动后后台拉取：
  https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/patch/manifest.json
（可在设备外部文件目录放 patch-source.txt 覆盖为镜像/局域网地址，每行一个 manifest URL）

用法（仓库根目录）：
    python scripts/publish_patch.py --dry-run      # 只看会改什么、要传哪些文件
    python scripts/publish_patch.py                # 基线首次初始化 / 发布新 revision

发布资源变更的流程：
    # 1) 改资源树或 overlay（跑对应的 patch_*.py / 拷文件；改了 bundle 记得同步 holder 与 holderVersion）
    # 2) python scripts/publish_patch.py --dry-run  确认 changed 列表就是预期的那几个文件
    # 3) python scripts/publish_patch.py            上传增量文件 + 更新 patch 分支 manifest
    # 4) 已装设备下次启动自动下载（或强杀重开触发），通知栏提示完成后重启游戏
"""
from __future__ import annotations

import argparse
import datetime
import hashlib
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

DEFAULT_REPO = "jokerTQ/starTrack-Offline"
DEFAULT_BRANCH = "patch"
DEFAULT_CLIENT_VERSION = "1.2.8"
DOWNLOAD_BASE = "https://github.com/{repo}/releases/download/"
RAW_MANIFEST_URL = "https://raw.githubusercontent.com/{repo}/{branch}/manifest.json"
SCHEMA = 1
CHUNK = 1024 * 1024


def run(cmd: list[str], cwd: Path, input_bytes: bytes | None = None, check: bool = True) -> subprocess.CompletedProcess:
    p = subprocess.run(cmd, cwd=str(cwd), input=input_bytes, capture_output=True)
    if check and p.returncode != 0:
        out = (p.stdout + p.stderr).decode("utf-8", "replace")
        raise SystemExit(f"command failed ({p.returncode}): {' '.join(cmd)}\n{out}")
    return p


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        while True:
            chunk = f.read(CHUNK)
            if not chunk:
                break
            h.update(chunk)
    return h.hexdigest()


def scan_tree(root: Path) -> dict[str, tuple[int, str]]:
    out: dict[str, tuple[int, str]] = {}
    for p in sorted(root.rglob("*")):
        if not p.is_file():
            continue
        rel = p.relative_to(root).as_posix()
        out[rel] = (p.stat().st_size, sha256_file(p))
    return out


def scan_overlays(data_dir: Path) -> dict[str, tuple[int, str]]:
    out: dict[str, tuple[int, str]] = {}
    if not data_dir.is_dir():
        return out
    for p in sorted(data_dir.glob("*.json")):
        if p.is_file():
            out[p.name] = (p.stat().st_size, sha256_file(p))
    return out


def flatten_asset_name(kind: str, rel_path: str) -> str:
    """GitHub Release 资产名不允许 /，把逻辑路径压平成唯一名字。"""
    base = rel_path.replace("/", "__")
    return base if kind == "files" else "data__" + base


def run_git(repo: Path, *args: str, input_bytes: bytes | None = None) -> str:
    p = run(["git", *args], cwd=repo, input_bytes=input_bytes)
    return p.stdout.decode("utf-8", "replace").strip()


def load_previous_manifest(repo: Path, remote: str, branch: str) -> tuple[dict | None, str | None]:
    """返回 (manifest, commit)。远端没有该分支时返回 (None, None)。"""
    ls = run(["git", "ls-remote", "--heads", remote, branch], cwd=repo, check=False)
    refs = ls.stdout.decode("utf-8", "replace").strip()
    if not refs:
        return None, None
    run(["git", "fetch", remote, f"{branch}:refs/remotes/{remote}/{branch}"], cwd=repo)
    commit = run_git(repo, "rev-parse", f"refs/remotes/{remote}/{branch}")
    raw = run_git(repo, "show", f"refs/remotes/{remote}/{branch}:manifest.json")
    try:
        manifest = json.loads(raw)
    except json.JSONDecodeError as ex:
        raise SystemExit(f"远端 {branch}:manifest.json 不是合法 JSON：{ex}")
    return manifest, commit


def build_entries(snapshot: dict[str, tuple[int, str]], prev_entries: dict[str, dict],
                  kind: str, baseline: bool) -> tuple[list[dict], list[tuple[str, str, int, str]]]:
    """返回 (新条目列表, 需上传的 (kind, path, size, sha) 列表)。"""
    entries: list[dict] = []
    changed: list[tuple[str, str, int, str]] = []
    for rel, (size, sha) in snapshot.items():
        prev = prev_entries.get(rel)
        if baseline:
            entries.append({"path": rel, "size": size, "sha256": sha})
            continue
        if prev and prev.get("sha256") == sha and prev.get("size") == size:
            entry = {"path": rel, "size": size, "sha256": sha}
            if prev.get("tag") and prev.get("asset"):
                entry["tag"] = prev["tag"]
                entry["asset"] = prev["asset"]
            entries.append(entry)
        else:
            changed.append((kind, rel, size, sha))
            entries.append({"path": rel, "size": size, "sha256": sha})
    return entries, changed


def git_publish_manifest(repo: Path, remote: str, branch: str, parent: str | None,
                         manifest_bytes: bytes, message: str) -> str:
    blob = run(["git", "hash-object", "-w", "--stdin"], cwd=repo, input_bytes=manifest_bytes).stdout.decode().strip()
    tree_in = f"100644 blob {blob}\tmanifest.json\n".encode("utf-8")
    tree = run(["git", "mktree"], cwd=repo, input_bytes=tree_in).stdout.decode().strip()
    cmd = ["git", "commit-tree", tree, "-m", message]
    if parent:
        cmd += ["-p", parent]
    commit = run(cmd, cwd=repo).stdout.decode().strip()
    run(["git", "update-ref", f"refs/heads/{branch}", commit], cwd=repo)
    run(["git", "push", remote, f"refs/heads/{branch}:refs/heads/{branch}"], cwd=repo)
    return commit


def gh_release_exists(repo_slug: str, tag: str) -> bool:
    p = run(["gh", "release", "view", tag, "--repo", repo_slug], cwd=Path.cwd(), check=False)
    return p.returncode == 0


def main() -> int:
    ap = argparse.ArgumentParser(description="发布 patchroot 资源热更清单（patch 分支）+ 增量 blob（prerelease）")
    ap.add_argument("--repo-slug", default=DEFAULT_REPO, help="GitHub 仓库 owner/name")
    ap.add_argument("--remote", default="origin")
    ap.add_argument("--branch", default=DEFAULT_BRANCH)
    ap.add_argument("--tree", default=None, help="patchroot assets 目录（默认 work/patchroot-lite/assets）")
    ap.add_argument("--data", default=None, help="overlay 目录（默认 work/data）")
    ap.add_argument("--revision", type=int, default=None, help="指定 revision（默认上一个 +1）")
    ap.add_argument("--client-version", default=DEFAULT_CLIENT_VERSION)
    ap.add_argument("--baseline", action="store_true", help="强制发布 revision=0 全量基线清单（不上传文件）")
    ap.add_argument("--dry-run", action="store_true", help="只比对并打印，不上传、不推送")
    args = ap.parse_args()

    repo = Path(__file__).resolve().parent.parent
    tree = Path(args.tree) if args.tree else repo / "work" / "patchroot-lite" / "assets"
    data_dir = Path(args.data) if args.data else repo / "work" / "data"
    if not (tree / "holder" / "holderVersion.txt").is_file():
        raise SystemExit(f"patchroot 树不完整（缺 holder/holderVersion.txt）：{tree}")
    holder_version = int((tree / "holder" / "holderVersion.txt").read_text(encoding="utf-8").strip())

    prev, prev_commit = load_previous_manifest(repo, args.remote, args.branch)
    baseline = args.baseline or prev is None

    prev_files = {e["path"]: e for e in (prev or {}).get("files", [])}
    prev_overlays = {e["path"]: e for e in (prev or {}).get("overlays", [])}

    files_snap = scan_tree(tree)
    overlays_snap = scan_overlays(data_dir)

    files_entries, files_changed = build_entries(files_snap, prev_files, "files", baseline)
    overlay_entries, overlay_changed = build_entries(overlays_snap, prev_overlays, "overlays", baseline)
    changed = files_changed + overlay_changed

    print(f"tree            : {tree}")
    print(f"data overlays   : {data_dir} ({len(overlays_snap)} files)")
    print(f"holderVersion   : {holder_version}")
    print(f"prev manifest   : {'none (baseline)' if prev is None else 'revision ' + str(prev.get('revision'))}")
    print(f"snapshot        : {len(files_entries)} patch files + {len(overlay_entries)} overlays")
    if baseline:
        print("baseline mode   : 只发布 revision=0 的基线清单，不上传任何文件")
    else:
        print(f"changed files   : {len(changed)}  ({sum(c[2] for c in changed) / 1048576:.1f} MB)")
        for kind, rel, size, _sha in changed:
            print(f"  [{kind}] {rel}  ({size / 1024:.1f} KB)")
        if not changed:
            print("没有内容变化，无需发布。")
            return 0

    if baseline:
        revision = 0
    else:
        revision = args.revision if args.revision is not None else int(prev.get("revision", 0)) + 1
        if revision <= int(prev.get("revision", 0)):
            raise SystemExit(f"--revision {revision} 必须大于上一个 revision {prev.get('revision')}")

    tag = f"patch-r{revision}"
    if not baseline:
        # 给 changed 条目分配资产名（保证唯一）
        used: set[str] = set()
        assets: dict[tuple[str, str], str] = {}
        for kind, rel, _size, sha in changed:
            name = flatten_asset_name(kind, rel)
            if name in used:
                name = name + "__" + sha[:8]
            used.add(name)
            assets[(kind, rel)] = name
        for entry in files_entries:
            key = ("files", entry["path"])
            if key in assets and "tag" not in entry:
                entry["tag"] = tag
                entry["asset"] = assets[key]
        for entry in overlay_entries:
            key = ("overlays", entry["path"])
            if key in assets and "tag" not in entry:
                entry["tag"] = tag
                entry["asset"] = assets[key]
    else:
        assets = {}

    manifest = {
        "schema": SCHEMA,
        "revision": revision,
        "clientVersion": args.client_version,
        "holderVersion": holder_version,
        "generatedAt": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "downloadBase": DOWNLOAD_BASE.format(repo=args.repo_slug),
        "files": files_entries,
        "overlays": overlay_entries,
    }
    manifest_bytes = (json.dumps(manifest, ensure_ascii=False, indent=2) + "\n").encode("utf-8")

    out_copy = repo / "dist" / "patch-manifest.json"
    out_copy.parent.mkdir(parents=True, exist_ok=True)

    if args.dry_run:
        dry = repo / "dist" / "patch-manifest.dryrun.json"
        dry.write_bytes(manifest_bytes)
        print(f"dry-run: 未上传、未推送；清单预览写到 {dry}")
        return 0

    if not baseline:
        stage_root = repo / "work" / "patch-upload"
        stage = stage_root / tag
        if stage.exists():
            shutil.rmtree(stage)
        stage.mkdir(parents=True)

        src_of = {
            "files": lambda rel: tree / rel,
            "overlays": lambda rel: data_dir / rel,
        }
        staged: list[Path] = []
        for kind, rel, _size, _sha in changed:
            src = src_of[kind](rel)
            dst = stage / assets[(kind, rel)]
            try:
                os.link(src, dst)
            except OSError:
                shutil.copyfile(src, dst)
            staged.append(dst)

        notes = [f"patchroot 资源热更 r{revision}（holderVersion {holder_version}）", ""]
        notes += [f"- `{kind}/{rel}` ({size} bytes)" for kind, rel, size, _sha in changed]
        notes_file = stage / "_notes.md"
        notes_file.write_text("\n".join(notes) + "\n", encoding="utf-8")

        if gh_release_exists(args.repo_slug, tag):
            raise SystemExit(f"Release {tag} 已存在；如需重发请用 --revision 指定新的 revision")
        title = f"资源热更 r{revision}（holderVersion {holder_version}）"
        run(["gh", "release", "create", tag, "--repo", args.repo_slug, "--prerelease",
             "--title", title, "--notes-file", str(notes_file)], cwd=repo)
        for i in range(0, len(staged), 40):
            batch = staged[i:i + 40]
            cmd = ["gh", "release", "upload", tag, "--repo", args.repo_slug, "--clobber"]
            cmd += [str(p) for p in batch]
            run(cmd, cwd=repo)
        print(f"uploaded {len(staged)} asset(s) -> release {tag} (prerelease)")

    msg = f"patch manifest r{revision} (holderVersion {holder_version})"
    if prev_commit:
        msg += f"\n\nprev: {prev_commit[:12]}"
    commit = git_publish_manifest(repo, args.remote, args.branch, prev_commit, manifest_bytes, msg)
    out_copy.write_bytes(manifest_bytes)
    print(f"manifest pushed: {args.branch}@{commit[:12]} -> {RAW_MANIFEST_URL.format(repo=args.repo_slug, branch=args.branch)}")
    print(f"local copy     : {out_copy}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())