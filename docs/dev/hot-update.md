# 资源热更与 APK 增量更新（开发文档）

> 发布规则以 [AGENTS.md](../../AGENTS.md) 为准；下文为机制详解与操作说明。用户向的更新说明见 [README.md](../../README.md)。

## 发布纪律（APK 增量更新，必读；同步见 `AGENTS.md`）

- **每次发版只发一份 STP2 通用补丁**：Release 资产只有 `StarTrack-Offline-1.2.8.apk` + `StarTrack-Offline-1.2.8-universal-vc<N>.stap`；`update` 分支 `apk-update.json` 只带 `universal`，`patches` 恒为 `[]`。禁止再按旧版本生成多份 STP1 补丁，也不要恢复任何「过渡版附带旧格式补丁」逻辑。
- **versionCode 必须大于所有已存在版本（含本地测试包）**：发版前取 `scripts/offline-version.txt`、`dist/apk-update.json`、`work/release-apks/*.apk` 和历史最大 versionCode，以及 `adb -s <手机序列号> shell dumpsys package com.bilibili.xzgj.offline | grep versionCode=` 的最大值，取最大 +1。清单 `versionCode <= 已装版本` 时客户端会静默判为已是最新、不提示更新（例如手机装着 vc327 测试包时发 vc326 就不会弹更新）。
- **发布前必须 dry-run + 还原校验**：`python scripts\publish_apk.py --tag vX.Y.Z --version-code <N> --version-name 1.2.8 --dry-run` 检查 `dist/apk-update.dryrun.json` 只有 `universal` 且日志 `verified=True`；再用 `python scripts\apk_delta.py apply <当前手机安装版本APK> work/release-apks/StarTrack-Offline-1.2.8-universal-vc<N>.stap <out.apk>` 确认输出 sha256 与 `dist/StarTrack-Offline-1.2.8.apk` 一致。
- **官方 Releases 只保留最新 APK 发行版**：发布新版后删除旧 `v0.0.x` Release 与 tag；资源热更 `patch-rN` prerelease 是 `patch` 分支 manifest 的下载源，不要删。
- 发布只用 `scripts/publish_apk.py`，不要手改 `update` 分支清单或手工上传补丁。


## 资源热更（第一层：按文件更新 patchroot + overlay，不重装 APK）

适用于只改了资源（`design` / `ngui` / `art` / `audio` / `data` bundle、`holder`、`holderVersion`）或服务端 `work/data/*.json` overlay 的发版；**宿主机/客户端代码（.dll/.dex/.so）改动仍需打新 APK**。不需要额外权限：宿主进程已有网络权限，检查在 `:offline` 进程后台做，失败静默不影响进游戏。

- **源**：GitHub 仓库 `patch` 分支根目录的 `manifest.json`（默认依次尝试 `https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/patch/manifest.json`、`https://github.com/jokerTQ/starTrack-Offline/raw/patch/manifest.json`，各 15s 超时；用 `patch-source.txt` 可覆盖，见下）。发布机需 `gh auth login`（或 `GH_TOKEN`）。
- **manifest（schema=1）**：`{schema, revision, clientVersion, holderVersion, generatedAt, downloadBase, files:[{path,size,sha256,tag?,asset?}], overlays:[{path,size,sha256,tag?,asset?}]}`。`clientVersion` 固定 `1.2.8`；`path` 相对 `patchroot/assets`（如 `design/design_bin_1_1700000196.unity3d`），overlay `path` 是 `filesDir/data/` 下的文件名（如 `social.json`）。基线（首建 rev 0）所有条目无 `tag/asset` 表示「APK 内置即该版本，不下载」。
- **发布（改了资源/overlay 后）**：
  ```powershell
  python scripts\publish_patch.py --dry-run   # 先看 diff：revision、变更/新增文件列表、大小
  python scripts\publish_patch.py             # 上传变更文件到 Release 资产 + 推新 manifest 到 origin/patch
  ```
  - 对比 `work/patchroot-lite/assets` + `work/data/*.json` 与远端 `origin/patch:manifest.json`，只上传新增/内容变化的文件（未变条目沿用原 `tag/asset`）；无变化直接退出；`-<rev>` Release 为 prerelease `patch-r<rev>`，资产名把路径 `/` 换成 `__`，overlay 加 `data__` 前缀，下载走到 `releases/download/patch-r<rev>/<asset>`。
  - 首建基线：`python scripts\publish_patch.py --baseline`（不上传文件，只写 manifest；仓库已存在 rev0 基线）。其它参数：`--tree`/`--data`/`--revision`/`--client-version`。
  - manifest 用 git plumbing 推 `patch` 分支（`hash-object`/`mktree`/`commit-tree`/`update-ref` + `push`），不碰 main 工作区；同时写本地副本 `dist/patch-manifest.json`。
- **客户端更新流程（`PatchUpdater`，`OfflineServerRuntime.StartPatchUpdateChecker` 启动后后台执行）**：
  1. 读 manifest，校验 `schema=1`、`clientVersion`、`revision >` 本地 `patchroot/patch.revision`（缺失当 0）、`manifest.holderVersion >=` 本地 `holderVersion.txt`（纯数字比较）。
  2. 按 `sha256` 挑出与本地不一致/缺失的条目；基线无 `tag/asset` 的条目只检查文件是否存在。检查可用空间（需求 + 64 MB 余量）。
  3. 文件下到 `<patchroot>/.update/`（overlay 先下到 `filesDir/data/.stg-<sha>.part` 同目录 rename），逐个校验 size+sha256，再按「普通资源 → `holder/assetbundleHolder.unity3d` → `holder/holderVersion.txt` → overlays → `patch.revision`」顺序原子替换（`File.Replace`/`Move`）。任何一步失败/取消都清理临时文件，旧树不受影响。
  4. 成功后发通知栏「资源更新 rN 已下载（k 个文件，X MB），重启游戏后生效」，日志 `patch update applied: …`；重启后客户端照常从本地 `127.0.0.1:8090/patch/holder/...` 拉 holder，现有 `DownloadPatchInitiator.DownloadAllAndSave` 发现 holder 里 bundle 版本更新，自动弹「此次下载资源容量为 X MB，请按确认后继续」，确认后只下变化 bundle 到 `persistentDataPath`。
  5. 启动时若本地树 `holderVersion >=` APK 内置，`PatchTreeIsCurrent` 保留本地树（不再被过期判定清掉重新解压旧树）；新 APK 内置版本更高时照旧覆盖本地树。
- **`patch-source.txt`（调试/自建源）**：放 `{externalFilesDir}/patch-source.txt` 或 `{FilesDir}/patch-source.txt`，每行一个 manifest URL（优先 `http://`，其次 `https`），必须存在且可读才启用；不写时用上面的默认 GitHub 地址。测热更时可指向本地 `http://127.0.0.1:8765/manifest.json` + `adb reverse tcp:8765 tcp:8765`。
- **日志**（`server.log`，均经 ILogger 单线程写，不会乱码）：`patch manifest <url> failed: …`（某个候选源不通，继续下一个）、`patch update check failed: …`（全部失败/校验失败，静默放弃）、`patch update applied: 资源更新 rN 已下载（…）`。


## APK 增量更新（第二层：delta 下载 + 系统覆盖安装）

第一层只换 `patchroot` 资源和 overlay；**改了宿主/客户端代码（DLL/DEX/so）** 时用第二层：完整新 APK 仍在 PC 上构建并签名，但手机只下载差异补丁（`.stap`，约 20 MB），用本机旧 `base.apk` 合成逐字节一致的新 APK，再交给系统安装器覆盖安装（同包名同签名 → 存档保留）。**每个新版本只发一份 STP2 通用补丁，可套在任意历史版本同模式 APK 上**，不再按旧版本数量增加补丁；发布机只留最近 3 个完整 APK 供手动下载/兜底。

- **清单**：`update` 分支的 `apk-update.json`（`https://raw.githubusercontent.com/jokerTQ/starTrack-Offline/update/apk-update.json`，回退 `https://github.com/jokerTQ/starTrack-Offline/raw/update/apk-update.json`；设备端可用 `update-source.txt` 覆盖，每行一个 URL）：
  ```json
  {
    "schema": 1, "package": "com.bilibili.xzgj.offline",
    "versionCode": 325, "versionName": "1.2.8", "tag": "v0.0.8",
    "apk": {"url": ".../StarTrack-Offline-1.2.8.apk", "size": 1548490217, "sha256": "698d18c8..."},
    "universal": {"url": ".../StarTrack-Offline-1.2.8-universal-vc325.stap", "size": 24522797, "sha256": "2b3036e0..."},
    "patches": [{"fromVersionCode": 324, "fromSize": 1548477929, "fromSha256": "...",
                 "url": ".../StarTrack-Offline-1.2.8-vc324-to-325.stap", "size": 20589996, "sha256": "..."}]
  }
  ```
  示例数字为实测 vc325 通用补丁（23.39 MB：4425 个条目 `REF` + 13 个条目 `DATA`，用 vc322/323/324 任一旧包都能还原出 vc325 的 sha256）；正式清单只带 `universal` 这一份 STP2 通用补丁，`patches` 恒为空（仅为兼容旧清单形状保留字段）；不再按旧版本生成多份 STP1 补丁。
- **补丁格式**（`scripts/apk_delta.py` 生成 + PC 端自校验；`src/offline/StarTrack.OfflineHost/ApkPatch.cs` 设备端 apply，同一格式）：
  - 92 字节头：`magic`（`STP1`/`STP2`）、from/to versionCode、from/new size、from/new sha256（小端）。STP2 的 from 字段全为 0（通配任意旧版本）。
  - STP1（旧格式，单基线）：`COPY(oldOffset,length)` 从旧 APK 固定偏移复制 + `DATA(...)` 写变化条目/本地文件头/尾部的 APK Signing Block + Central Directory + EOCD（zlib 压缩，4 MB 分块）。
  - STP2（通用补丁）：`REF(name,crc,csize,usize)` 让设备按名字在已装 APK 的 zip 中央目录里查条目，指纹一致就复制其原始压缩字节；`DATA(...)` 写新增/变化条目、本地文件头和尾块。变化条目（约 13 个）才自带内容，其余 ~4425 个条目（1.45 GB）都从旧包复制，所以一份补丁适用于任何历史版本；若旧包某条目指纹对不上会明确报“需手动安装完整 APK”，最终仍用 newSha256 校验。
  - 历史指纹账本 `apk-history.json`（随清单推 `update` 分支，本地 `dist/apk-history.json`）：记录每个 zip 条目是否从最早发行版至今出现过且指纹一直没变——只有一直没变的条目才能写成 `REF`，变过/新增的条目永久自带 `DATA`（补丁随历史缓慢变大，但每版只发一份）。
  - 本地 diff/apply：`python scripts\apk_delta.py diff old.apk new.apk out.stap --from-version 322 --to-version 323`、`python scripts\apk_delta.py universal new.apk out.stap --to-version 326 --from old1.apk --from old2.apk`、`python scripts\apk_delta.py apply old.apk out.stap out.apk`。
- **设备端流程（`ApkUpdateManager`，`OfflineServerRuntime.StartApkUpdateChecker` 启动后后台执行）**：
  1. 用 `PackageManager.GetPackageInfo` 取当前 versionCode；读 `apk-update.json`，若 `versionCode <= 当前` 直接结束；优先用 `universal`（STP2，任意旧版本），没有才按 `fromVersionCode == 当前` 选旧格式 `patches`（同时校验旧 `base.apk` 大小），都没有则日志提示需手动装完整 APK。
  2. **更新是可选的**：发现新版本先不下载，只把状态置为 `available` 并由 `OfflineService.ShowApkUpdateAvailable` 弹原生选择框「发现新版本 vX（vcN）· 暂不更新 / 立即更新」，下方有「跳过此版本（不再提示）」勾选框（默认不勾，同时发通知兜底，点通知也打开同一选择框）。选「暂不更新」时：勾选则写 `files/apk-update/skipped-version.txt` 记录该 versionCode，之后不再自动下载/弹窗，直到出现更高 versionCode；不勾选则本次不下载，下次进入游戏仍会提醒。选「立即更新」才进入下载合成流程。
  3. 下载 `.stap` 到 `files/apk-update/`（sha256 + 大小校验，进度走客户端轮询 `/apk-update/status` 的底部进度条）；检查可用空间 ≥ 新 APK 大小 + 补丁 + 256 MB。
  4. 创建 `PackageInstaller` `FullInstall` 会话，把 `ApkPatch.Apply(旧 base.apk, 输出流, .stap)` 流式写进会话（不落第二份临时 APK）；写完 `Fsync`，校验结果 sha256/大小与清单一致；写 `files/apk-update/ready.json`（versionCode、sessionId、补丁大小）。
  5. 用户已同意更新，下载合成完成后直接由 `AcceptApkUpdate` 拉起 `UpdateInstallActivity`（`android:process=":offline"` 的透明 Activity，manifest 由 `merge_into_client_apk.py` 注入；需要 `REQUEST_INSTALL_PACKAGES`，Android 8+ 首次会引导打开「允许来自此来源的应用」）→ `OpenSession(sessionId).Commit(...)` → 系统确认弹窗 → 覆盖安装；同时 `OfflineService.ShowApkUpdateReady` 发通知「星之轨迹 新版本已就绪 · 增量 X MB，点击安装」兜底（通知 id 1002，独立渠道 `startrack_apk_update`）。失败/取消会清理 ready 并把状态退回可选更新，下次启动重新询问/下载。
  6. 已就绪但进程重启/重开游戏：`ready.json` + 会话仍有效时仍按就绪提示安装，不重复下载。安装成功后新版本启动时 `ready.json` 的 versionCode 不大于当前版本，自动清理。
- **发布新版本（改了代码/要发新 APK 时）**：
  1. 把 `scripts/offline-version.txt` 改成更大的数字（每次发版 +1；官方客户端基线是 322，当前 328，下一版 329；`build_merged_apk.ps1` 会写进 `android:versionCode`）。`work/release-apks/` 只留最近 3 个完整 APK 即可（文件名带 `-vc<code>.apk`，或 publish 脚本用 aapt2 读取）——通用补丁只对比新 APK 和历史指纹账本，不再需要所有历史完整包。
  2. 构建新 APK：`pwsh -File scripts\build_server_apk.ps1 -TemplateOnly -SkipPatchrootCopy -SkipClientBuild`（只改宿主时）→ `pwsh -File scripts\build_merged_apk.ps1`。
  3. 预览/发布：`python scripts\publish_apk.py --tag v0.0.9 --version-code 328 --version-name 1.2.8 --dry-run` 确认补丁大小和 `dist/apk-update.dryrun.json`；去掉 `--dry-run` 会上传完整 APK + 补丁到 GitHub Release（tag 如 `v0.0.9`，会更新 Latest），并把 `apk-update.json` + `apk-history.json` 用 git plumbing 推到 `update` 分支（不碰 main 工作区），本地副本 `dist/apk-update.json`、`dist/apk-history.json`。`--from` 可显式指定旧 APK（默认自动扫 `work/release-apks/*.apk`，排除同 sha 的新包）；`--regen-delta` 强制重算；`--universal auto|always|never` 控制这一份 STP2 通用补丁（默认每次都发）。
- **注意**：每个版本只发**一份 STP2 通用补丁**（任意历史版本可增量更新）。v0.0.5 / 之前版本（vc322）还没有内置第二层更新器，**要先手动装一次完整 APK**；**vc323–vc325** 只认 STP1、不会解析 STP2，也需要手动装一次完整 APK（vc328 或更新）才能进入通用补丁更新。首启如果未给「通知」权限（Android 13+）或「允许安装未知应用」，会看不到/装不了更新通知：先给权限。仅靠系统签名/设备所有者以外，普通应用无法静默安装，用户至少要点一次系统「更新」确认；合成+安装期间 `PackageInstaller` 需要存放新 APK 的空闲空间（约 1.5 GB，建议留 2 GB+）。
- 测试/自建清单源：与第一层一样，设备外部文件目录放 `update-source.txt`（每行一个 manifest URL，优先 `http://`），如本地 `http://127.0.0.1:8766/apk-update.json` + `adb reverse tcp:8766 tcp:8766`；日志 `server.log` 里 `apk-update:` 前缀记录检查/下载/合成结果。
