"""发布第二层 APK 增量更新：完整新 APK + 各旧版本 -> 新版本的 STP1 增量补丁 + update 分支清单。

设备端（ApkUpdateManager）启动后后台拉取：
  https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/update/apk-update.json
（可在设备外部文件目录放 update-source.txt 覆盖为镜像/局域网地址，每行一个 manifest URL）

清单里给出最新 versionCode / 完整 APK（兜底）；patches 里列出对每个已知旧 versionCode 的
增量补丁（stap，体积只有变化条目 + 头/中央目录，通常几 MB~几十 MB）。设备下载 delta 后用本机
base.apk 合成完整新 APK（sha256 校验），写入 PackageInstaller session，通知用户点一次安装。

前置：新 APK 的 versionCode 必须大于旧包（scripts/offline-version.txt / build_merged_apk.ps1），
旧包基线放在 work/release-apks/（文件名带 -vc<versionCode>.apk，或用 aapt2 读取）。

用法（仓库根目录）：
    # 1) 把本次要作为旧版本的 APK 放进 work/release-apks/（至少当前线上版本）
    # 2) 先 dry-run 看补丁大小和清单
    python scripts/publish_apk.py --tag v0.0.6 --version-code 323 --version-name 1.2.8 --dry-run
    # 3) 正式发布：上传完整 APK + delta 到 GitHub Release，推 update 分支 apk-update.json
    python scripts/publish_apk.py --tag v0.0.6 --version-code 323 --version-name 1.2.8
"""
from __future__ import annotations

import argparse
import datetime
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import apk_delta  # noqa: E402

DEFAULT_REPO = "jokerTQ/starTrack-Offline"
DEFAULT_BRANCH = "update"
PACKAGE = "com.bilibili.xzgj.offline"
SCHEMA = 1
RAW_URL = "https://raw.githubusercontent.com/{repo}/{branch}/apk-update.json"
RELEASE_DOWNLOAD = "https://github.com/{repo}/releases/download/{tag}/{asset}"


def run(cmd: list[str], cwd: Path, input_bytes: bytes | None = None, check: bool = True) -> subprocess.CompletedProcess:
    p = subprocess.run(cmd, cwd=str(cwd), input=input_bytes, capture_output=True)
    if check and p.returncode != 0:
        out = (p.stdout + p.stderr).decode("utf-8", "replace")
        raise SystemExit(f"command failed ({p.returncode}): {' '.join(cmd)}\n{out}")
    return p


def sha256_file(path: Path) -> str:
    return apk_delta.sha256_file(path)


def find_aapt2() -> str | None:
    candidates = [
        os.environ.get("AAPT2", ""),
        "aapt2",
        r"E:\android-sdk\build-tools\34.0.0\aapt2.exe",
    ]
    for c in candidates:
        if not c:
            continue
        p = shutil.which(c) if os.sep not in c and "/" not in c else (c if Path(c).is_file() else None)
        if p:
            return p
    return None


def detect_version_code(apk: Path) -> int:
    m = re.search(r"-vc(\d+)\.apk$", apk.name)
    if m:
        return int(m.group(1))
    aapt = find_aapt2()
    if aapt:
        p = subprocess.run([aapt, "dump", "badging", str(apk)], capture_output=True)
        text = (p.stdout + p.stderr).decode("utf-8", "replace")
        m = re.search(r"versionCode='(\d+)'", text)
        if m:
            return int(m.group(1))
    raise SystemExit(f"无法识别 {apk} 的 versionCode：文件名请带 -vc<code>.apk，或安装 aapt2 / 设置 AAPT2")


def detect_apk_version_code(apk: Path) -> int:
    aapt = find_aapt2()
    if aapt:
        p = subprocess.run([aapt, "dump", "badging", str(apk)], capture_output=True)
        text = (p.stdout + p.stderr).decode("utf-8", "replace")
        m = re.search(r"versionCode='(\d+)'", text)
        if m:
            return int(m.group(1))
    raise SystemExit(f"无法读取 {apk} 的 versionCode（需要 aapt2，可用 --aapt2 指定或设置 AAPT2）")


def load_previous_commit(repo: Path, remote: str, branch: str) -> str | None:
    ls = run(["git", "ls-remote", "--heads", remote, branch], cwd=repo, check=False)
    refs = ls.stdout.decode("utf-8", "replace").strip()
    if not refs:
        return None
    run(["git", "fetch", remote, f"{branch}:refs/remotes/{remote}/{branch}"], cwd=repo)
    return run(["git", "rev-parse", f"refs/remotes/{remote}/{branch}"], cwd=repo).stdout.decode().strip()


def git_publish_file(repo: Path, remote: str, branch: str, parent: str | None,
                     file_name: str, content: bytes, message: str) -> str:
    blob = run(["git", "hash-object", "-w", "--stdin"], cwd=repo, input_bytes=content).stdout.decode().strip()
    tree_in = f"100644 blob {blob}\t{file_name}\n".encode("utf-8")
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
    ap = argparse.ArgumentParser(description="发布第二层 APK 增量更新（Release + update 分支 apk-update.json）")
    ap.add_argument("--repo-slug", default=DEFAULT_REPO, help="GitHub 仓库 owner/name")
    ap.add_argument("--remote", default="origin")
    ap.add_argument("--branch", default=DEFAULT_BRANCH, help="apk-update.json 所在分支（默认 update）")
    ap.add_argument("--apk", default=None, help="新 APK（默认 dist/StarTrack-Offline-<version-name>.apk）")
    ap.add_argument("--tag", required=True, help="GitHub Release tag，如 v0.0.6")
    ap.add_argument("--version-code", type=int, default=None, help="新 APK versionCode（默认读 scripts/offline-version.txt 并用 aapt2 校验）")
    ap.add_argument("--version-name", default="1.2.8")
    ap.add_argument("--from", dest="from_apks", action="append", default=[], help="旧版 APK 基线（可重复；默认扫描 work/release-apks/*.apk）")
    ap.add_argument("--no-auto-from", action="store_true", help="不自动扫描 work/release-apks")
    ap.add_argument("--dry-run", action="store_true", help="只生成 delta 与清单预览，不上传、不推送")
    ap.add_argument("--regen-delta", action="store_true", help="即使已有同名 .stap 也重新生成")
    args = ap.parse_args()

    repo = Path(__file__).resolve().parent.parent
    apk = Path(args.apk) if args.apk else repo / "dist" / f"StarTrack-Offline-{args.version_name}.apk"
    if not apk.is_absolute():
        apk = (repo / apk).resolve()
    if not apk.is_file():
        raise SystemExit(f"新 APK 不存在：{apk}")

    actual_code = detect_apk_version_code(apk)
    version_code = args.version_code
    if version_code is None:
        vf = repo / "scripts" / "offline-version.txt"
        if not vf.is_file():
            raise SystemExit("缺少 --version-code，且 scripts/offline-version.txt 不存在")
        version_code = int(vf.read_text(encoding="utf-8").strip())
    if version_code != actual_code:
        raise SystemExit(f"versionCode 不一致：参数/offline-version.txt={version_code}，APK 实际={actual_code}")
    if version_code <= 322:
        raise SystemExit(f"离线版 versionCode 必须 > 322 官方基线才能覆盖安装，当前 {version_code}")

    new_size = apk.stat().st_size
    new_sha = sha256_file(apk)
    print(f"new apk      : {apk} ({new_size} bytes / {new_size / 1048576:.1f} MB)")
    print(f"version      : code={version_code} name={args.version_name} sha256={new_sha}")

    # 旧版本基线列表
    from_paths: list[Path] = []
    for s in args.from_apks:
        p = Path(s)
        if not p.is_absolute():
            p = (repo / p).resolve()
        if not p.is_file():
            raise SystemExit(f"--from 指定的旧 APK 不存在：{p}")
        from_paths.append(p)
    if not args.no_auto_from:
        release_dir = repo / "work" / "release-apks"
        if release_dir.is_dir():
            for p in sorted(release_dir.glob("*.apk")):
                if p.resolve() not in [q.resolve() for q in from_paths] and p.stat().st_size != new_size:
                    from_paths.append(p)
    from_paths = [p for p in from_paths if sha256_file(p) != new_sha]

    release_dir = repo / "work" / "release-apks"
    release_dir.mkdir(parents=True, exist_ok=True)
    patch_entries: list[dict] = []
    asset_paths: dict[str, Path] = {}
    for old in sorted(from_paths, key=lambda p: detect_version_code(p)):
        old_code = detect_version_code(old)
        old_size = old.stat().st_size
        old_sha = sha256_file(old)
        if old_code >= version_code:
            print(f"skip old {old.name}: vc {old_code} >= {version_code}")
            continue
        delta_name = f"StarTrack-Offline-{args.version_name}-vc{old_code}-to-{version_code}.stap"
        delta_path = release_dir / delta_name
        stats = None
        if args.regen_delta or not delta_path.is_file():
            stats = apk_delta.build_patch(old, apk, delta_path, old_code, version_code, verify=True)
            print(f"delta vc{old_code}->vc{version_code}: {delta_name} ({stats['patch_size'] / 1048576:.2f} MB) "
                  f"changed={stats['changed_entries']} added={stats['added_entries']} removed={stats['removed_entries']}")
        else:
            print(f"delta vc{old_code}->vc{version_code}: reuse {delta_name} ({delta_path.stat().st_size / 1048576:.2f} MB)")
        patch_entries.append({
            "fromVersionCode": old_code,
            "fromSize": old_size,
            "fromSha256": old_sha,
            "asset": delta_name,
            "size": delta_path.stat().st_size,
            "sha256": sha256_file(delta_path),
        })
        asset_paths[delta_name] = delta_path

    if not patch_entries:
        print("[warn] 没有任何旧版基线 -> 清单将不含增量补丁（只能手动装完整 APK）")

    apk_asset = f"StarTrack-Offline-{args.version_name}.apk"
    asset_paths[apk_asset] = apk
    manifest = {
        "schema": SCHEMA,
        "package": PACKAGE,
        "versionCode": version_code,
        "versionName": args.version_name,
        "tag": args.tag,
        "generatedAt": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "apk": {
            "url": RELEASE_DOWNLOAD.format(repo=args.repo_slug, tag=args.tag, asset=apk_asset),
            "size": new_size,
            "sha256": new_sha,
        },
        "patches": [],
    }
    for e in patch_entries:
        manifest["patches"].append({
            "fromVersionCode": e["fromVersionCode"],
            "fromSize": e["fromSize"],
            "fromSha256": e["fromSha256"],
            "url": RELEASE_DOWNLOAD.format(repo=args.repo_slug, tag=args.tag, asset=e["asset"]),
            "size": e["size"],
            "sha256": e["sha256"],
        })
    manifest_bytes = (json.dumps(manifest, ensure_ascii=False, indent=2) + "\n").encode("utf-8")
    out_copy = repo / "dist" / "apk-update.json"

    if args.dry_run:
        dry = repo / "dist" / "apk-update.dryrun.json"
        dry.write_bytes(manifest_bytes)
        print(f"dry-run: 未上传、未推送；清单预览写到 {dry}")
        print(f"assets    : {', '.join(asset_paths.keys())}")
        return 0

    # 上传 Release（完整 APK + 所有 delta）
    release_title = f"{args.tag} — StarTrack-Offline 离线单机版（vc{version_code}）"
    notes = [f"离线版 APK vc{version_code}（versionName {args.version_name}）", "",
             f"- 完整包：`{apk_asset}`（{new_size} bytes，sha256 `{new_sha}`）"]
    for e in patch_entries:
        notes.append(f"- 增量补丁 vc{e['fromVersionCode']} → vc{version_code}：`{e['asset']}` ({e['size'] / 1048576:.2f} MB，sha256 `{e['sha256']}`)")
    notes.append("")
    notes.append("已装 vc322 或更早版本（还没有内置第二层自更新）需手动装一次完整 APK；vc323 及以上启动后会自动检查更新："
                 "游戏底部显示下载/合成进度，完成后在游戏内弹出「新版本已就绪」窗口，点「立即安装」进入系统确认（覆盖安装，存档保留）；系统通知仍作为兜底入口。")
    notes_file = release_dir / f"release-notes-{args.tag}.md"
    notes_file.write_text("\n".join(notes) + "\n", encoding="utf-8")

    if gh_release_exists(args.repo_slug, args.tag):
        print(f"release {args.tag} 已存在，追加/覆盖资产")
        cmds = [["gh", "release", "upload", args.tag, "--repo", args.repo_slug, "--clobber", str(p)]
                for p in asset_paths.values()]
    else:
        first = ["gh", "release", "create", args.tag, "--repo", args.repo_slug, "--latest",
                 "--title", release_title, "--notes-file", str(notes_file)]
        cmds = [first]
        # 一次上传完整 APK（1.5 GB），然后逐个上传 delta
        cmds.append(["gh", "release", "upload", args.tag, "--repo", args.repo_slug, "--clobber", str(apk)] +
                    [str(p) for n, p in asset_paths.items() if n != apk_asset])
    for cmd in cmds:
        print(">", " ".join(cmd))
        run(cmd, cwd=repo)

    prev_commit = load_previous_commit(repo, args.remote, args.branch)
    commit = git_publish_file(repo, args.remote, args.branch, prev_commit, "apk-update.json",
                              manifest_bytes, f"apk update manifest vc{version_code} ({args.tag})")
    out_copy.write_bytes(manifest_bytes)
    print(f"manifest pushed: {args.branch}@{commit[:12]} -> {RAW_URL.format(repo=args.repo_slug, branch=args.branch)}")
    print(f"local copy     : {out_copy}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())