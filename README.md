# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **单 APK 离线单机版**：一个包名 `/ 一个图标 / 一个名字（包名 `com.bilibili.xzgj.offline`、应用名 `英雄传说：星之轨迹 离线版`），装完点桌面图标就直接进游戏——没有第二个包、没有二次安装、没有状态页。

> **与联机版的区分（可同时安装，互不冲突）**：包名改成 `com.bilibili.xzgj.offline`（`merge_into_client_apk.py` 的 `patch_manifest(..., new_package=)`：`<manifest package>`、自定义 permission / authorities 里的包名前缀、注入的 `MonoRuntimeProvider` authority 都跟着换；组件 `android:name` 原本就是 `com.bilibili.xzgj.*` 绝对类名不动），和联机版 `com.bilibili.xzgj` 是两个独立 App，两个图标并存、各自一份数据。应用名（桌标/应用列表）加后缀「离线版」（`OFFLINE_LABEL` 在 AXML 里把 `android:label` 改成字面量，不改 `resources.arsc` 原资源）；签名换成离线版专用 `src/client/keys/startrack-offline.keystore`（alias/storepass/keypass=`startrack-offline`，证书 SHA-256 `BA:03:31:9E:…:85:83:73`），不再与联机版共用签名（联机版签名密钥不随本仓库分发）。`build_merged_apk.ps1 -PackageName ''` 可保留原包名（仅调试用，一般不用）。

## 交付物（`dist/`，构建产物不入 git）

| 文件 | 大小 | 说明 |
| --- | --- | --- |
| `StarTrack-Offline-1.2.8.apk` | 1478.0 MB | **唯一需要的文件**。官方重打包客户端 + 内嵌 .NET 离线服务运行时（同包 `:offline` 进程）+ 精简 patchroot（358 文件 / 377.5 MB）+ `assets/data` overlay。 |

sha256（2026-12-26，v0.0.1：移除 `RECEIVE_SMS` 权限，其余同改包名 `com.bilibili.xzgj.offline` + 原生输入对话框/多账号 + 登录提示挂到登录结束）：`70FFF7282ACA30E6D6F10271D5DDA60F127327F6FBD9C32CBC3656892E5B618D`

sha256（2026-12-26，自动战斗偏好改为按账号隔离的离线专属 key `{uid}_{acc}_OfflineBattleAiMode`，每个新账号默认手动、互不沿用；客户端重打、宿主未变）：`FDDB1C30BEC1FE4EB33C536E9FD4DA10B286C36B33E56A7807080F4AFF0028A5`

sha256（2026-12-26，**v0.0.2**：同步联机版完美招募修复——未购预抽结果落存档、普通进入页面回放上次十个、仅「重新招募」重抽；10101–10105 全系列完美箱统一按 1960 游击士币扣费；并包含此前的冷启动登录预热与按账号隔离自动战斗偏好）：`CCCC459B334022F74192B65D3F9ED3BD6432C69AF5CBAADDAD35D7B3B129396C`

sha256（2026-12-27，**v0.0.3 ⚠️ 已作废，勿用**：误用 `build_server_apk.ps1` 打成了隐藏宿主壳 `com.startrack.offline.server`（debug keystore 签名）+ 内嵌 `com.bilibili.xzgj` 客户端，包名/签名都变，不能覆盖旧版、存档沙盒隔离；请用下方 v0.0.4）：`0F829EED88055C5C503B812DD411F5B0D3371D24615492EB9EB95C3D779D3D53`（1,530,264,295 字节 / 1459.4 MB）

sha256（2026-12-27，**v0.0.4**：回到单 App `com.bilibili.xzgj.offline` + 离线专用 keystore（与 v0.0.1/v0.0.2 同包同签名，可覆盖安装、旧存档续用）。功能同 v0.0.3：`assets/data` overlay（`battle-rosters.json`、`social.json`，`merge_into_client_apk.py` 现会合并进单包，`OfflineServerRuntime.ReleaseDataOverlays` 首启释放并跳过客户端自带的 `assets/data/battle_asset/` 目录）；支线 160 剧情战板修复；主线 103 点行不预播 AVG（design `design_bin_1_1700000191` + holderVersion 1586316135 + `PatchTreeIsCurrent` 过期重释放）；GM 通道 `save list|put|load|del`（控制台第 8 页签内容区仍空白，待修））：`0313C0E795DAF6ABFE72721A0DD359C446862291AE4B0B7933C03961D921BDE4`（1,528,672,365 字节 / 1457.9 MB；`package com.bilibili.xzgj.offline` / label `英雄传说：星之轨迹 离线版` / 证书 SHA-256 `ba03319e…858373`；zip 4425 条目含 344 个 `assets/patchroot/*` 与 `assets/data/{battle-rosters,social}.json`）

sha256（2026-12-28，**第二层 APK 增量更新（vc323，待打 tag）**：宿主新增 `ApkUpdateManager` + `ApkPatch`（STP1 流式补丁写入 PackageInstaller session）+ `UpdateInstallActivity`（:offline 进程内提交安装会话）＋通知栏「新版本已就绪」点击安装；启动后台读 `update` 分支 `apk-update.json`，下载旧→新增量 `.stap`（vc322→323 为 17.72 MB），用本机 base.apk 合成完整新 APK 并 sha256 校验，覆盖安装同包同签名保存档；`merge_into_client_apk.py` 新增 `REQUEST_INSTALL_PACKAGES` 与 `UpdateInstallActivity` 节点、支持 `--version-code`；`build_merged_apk.ps1` 从 `scripts/offline-version.txt` 读 versionCode（当前 323）；新增 `scripts/apk_delta.py`（diff/apply 校验）与 `scripts/publish_apk.py`）：`7C52C4C6FD7A7BBB4F18A76F372F85B5AC5788CD3569D8FC70F79BD75B35F066`（1,545,336,082 字节 / 1473.7 MB；`package com.bilibili.xzgj.offline` / versionCode **323** versionName 1.2.8；离线 keystore 签名；内嵌 `lib/x86/libxamarin-app.so` md5 随宿主构建变化，合并脚本已同步）

sha256（2026-12-28，**第一层资源热更（待发版，未打 tag）**：宿主新增 `PatchUpdater`，启动后台检查 GitHub `patch` 分支 manifest 并按文件热更 `patchroot` 与 `filesDir/data` overlay；`PatchTreeIsCurrent` 改为数值比较支持本地树高于内置树；新增 `scripts/publish_patch.py` 维护 manifest / prerelease 资产；已向 `origin/patch` 推送基线 revision 0；模拟器实测 r1 增/改 4 文件 + 1 overlay 后客户端弹「此次下载资源容量为 2 MB」确认框、确认后加载新 design bundle 正常。资源变动只需 `publish_patch.py`，不再重装整包；宿主/客户端代码改动仍需新 APK）：`D62C3E2F10984514F21D52971A221C47B8577CDACD566307639497301B6EA33B`（1,545,319,698 字节 / 1473.7 MB，与 v0.0.5 同体积；`package com.bilibili.xzgj.offline` / versionCode 322 / versionName 1.2.8；离线 keystore 签名；内嵌 `lib/x86/libxamarin-app.so` md5 `18315d2d48283c1a8b49a061b3016d5b`）

sha256（2026-12-28，**v0.0.5**：同步联机版活动卡池改动——1.2.3 官方 APK 原生 `ui_gacha_banner` 封面（`design_bin_1_1700000195` / `nguiatlases_gacha_3_1700000195`，`gacha_2` 保持 194）、holder 更新、`holderVersion=1586316136` 触发已装设备重新释放 patchroot；同时同步离线服务端 `gacha.json` / `gacha-schedule.json` / `role-shop.json`（剔除 8 名原皮假五星、修复重复玲池与排期，离线池表与联机版 `720505c` 一致）；精简 patchroot 355 文件 / 373.3 MB）：`A9008FDD18475E722041E5624092CDB9D8C0898B75425C1BFD772581BB64C709`（1,545,303,314 字节 / 1473.7 MB；`package com.bilibili.xzgj.offline` / label `英雄传说：星之轨迹 离线版` / versionCode 322 versionName 1.2.8；zip 4436 条目含 355 个 `assets/patchroot/*`；内嵌 `StarTrack.OfflineCore.dll` 的 gacha/schedule/role-shop SHA-256 与主仓库一致）

sha256（2026-12-29，**v0.0.7**：修正开服固定招募链——删除错误合成池 20001，恢复 1.2.3 官方 20004 神速杜巴莉 / 20009 米蕾优 / 20010 缇欧 / 20011 莉丝；同步主仓库 `gacha.json` / `gacha-schedule.json`、`design_bin_1_1700000196`、`nguiatlases_gacha_3_1700000196`（四张固定封面中 20004/20009/20011 用 1.2.3 原生，20010 暂用官方 7/22 缇欧宣传图裁切兜底）、holder 更新、`holderVersion=1586316137`；第一层热更 `patch` r1 已发 4 个文件，已装 v0.0.6 可直接热更资源，但新池表需装本 vc324 包；精简 patchroot 357 文件 / 376.3 MB）：`968F4D17D116DD8F7BEAD547271CCA3FF33D58639097BF1AF2805A77C48E7F05`（1,548,477,929 字节 / 1476.7 MB；`package com.bilibili.xzgj.offline` / label `英雄传说：星之轨迹 离线版` / versionCode 324 versionName 1.2.8；zip 含 `assets/patchroot/design/design_bin_1_1700000196.unity3d` 与 `nguiatlases_gacha_3_1700000196.unity3d`）

sha256（2026-12-29，**v0.0.9 / vc328**：游击士的考核计划七日签到——第 2/3/5/7 天赠送角色改为 5★（1805 克萝蒂亚 / 4605 罗伊德 / 2605 尤莉亚 / 4705 艾莉，第 2/3/5/7 天新增 group 8 专用邮件/礼盒 70000005/6，不动 group 2）；箱子等级从误填的星级改为合法 0/1/2（角色日全部 grade=2 高箱），修「送角色那几天不显示箱子」；design 新包 `design_bin_1_1700000197` + `holderVersion=1586316138`，第一层热更 `patch` r2 已发 3 个文件。GM 控制台「存档」页新增「导出存档 / 导入存档」：导出当前账号整份进度到 `Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/StarTrack-save-<账号>-<时间>.json`，导入自动取该目录最新 `.json`（校验 schema + sha256 + snapshot format）覆盖当前账号并回登录页；GM 命令 `save export`、`save import [file]`（`Saves:TransferDir`）。版本号 **vc328**（跳过已装在手机上的 vc326/vc327 测试包，否则更新检查判 `versionCode <= 当前` 不提示）；发布只带**一份 STP2 通用补丁** `StarTrack-Offline-1.2.8-universal-vc328.stap`（24.59 MB，sha256 `136686EA2E43BD4B6E14162DFB8DD3B5638690AA0CC0D7E38D94C715D1FF5CC1`，4425 REF / 14 DATA，实测可从测试 vc326/vc327 还原出逐字节一致 vc328；旧的 vc323–vc325 无 STP2 解析器需手动装完整 APK 一次）。**未上模拟器/真机复测**）：`9BFF2E8EDE6F2781C18C19085F2BC7C751DA0696849F061A7106FB4736244518`（1,549,751,886 字节 / 1478.0 MB；`package com.bilibili.xzgj.offline` / label `英雄传说：星之轨迹 离线版` / versionCode **328** versionName 1.2.8；zip 含 `assets/patchroot/design/design_bin_1_1700000197.unity3d`、`holderVersion 1586316138`；精简 patchroot 358 文件）

**手机上怎么用**：装这个 APK → 点桌面「英雄传说：星之轨迹 离线版」图标 → 过一遍官服固有的一次性弹窗（开头动画、110 MB 更新确认、用户协议、公告；启动权限页已去掉，Android 13+ 可能只弹一次通知权限，可拒绝、不影响游戏）→ 登录页（首次安装预填本地账号 `player` / `player`）→ 自己点「登入」进游戏。

- **换账号 / 建新号**：点一下账号框或密码框，会弹 Android 系统原生输入对话框（系统 AlertDialog + 输入框），打完点「确定」写回；改个新账号名 + 密码点「登入」，离线服务端首次登录自动建号（日志 `account <名字> claimed at first sign-in`），每个号独立存档；密码输错弹「无效的ID或者密码。」留在登录页。
- 「记住账号」勾着时会把最后一次点的账号密码记下来，下次启动登录页直接带出来，仍需手点「登入」（不再写死自动登录）。

> 首次点图标如果弹「获取服务器列表失败」，是首启释放 patchroot + .NET 运行时初始化还没完成：点「确定」重试即可（新版已把等待从 10s 加到 90s，新装应不再出现，但该修复还没在全新安装上复测）。

## 发布纪律（APK 增量更新，必读；同步见 `AGENTS.md`）

- **每次发版只发一份 STP2 通用补丁**：Release 资产只有 `StarTrack-Offline-1.2.8.apk` + `StarTrack-Offline-1.2.8-universal-vc<N>.stap`；`update` 分支 `apk-update.json` 只带 `universal`，`patches` 恒为 `[]`。禁止再按旧版本生成多份 STP1 补丁，也不要恢复任何「过渡版附带旧格式补丁」逻辑。
- **versionCode 必须大于所有已存在版本（含本地测试包）**：发版前取 `scripts/offline-version.txt`、`dist/apk-update.json`、`work/release-apks/*.apk` 和历史最大 versionCode，以及 `adb -s <手机序列号> shell dumpsys package com.bilibili.xzgj.offline | grep versionCode=` 的最大值，取最大 +1。清单 `versionCode <= 已装版本` 时客户端会静默判为已是最新、不提示更新（例如手机装着 vc327 测试包时发 vc326 就不会弹更新）。
- **发布前必须 dry-run + 还原校验**：`python scripts\publish_apk.py --tag vX.Y.Z --version-code <N> --version-name 1.2.8 --dry-run` 检查 `dist/apk-update.dryrun.json` 只有 `universal` 且日志 `verified=True`；再用 `python scripts\apk_delta.py apply <当前手机安装版本APK> work/release-apks/StarTrack-Offline-1.2.8-universal-vc<N>.stap <out.apk>` 确认输出 sha256 与 `dist/StarTrack-Offline-1.2.8.apk` 一致。
- **官方 Releases 只保留最新 APK 发行版**：发布新版后删除旧 `v0.0.x` Release 与 tag；资源热更 `patch-rN` prerelease 是 `patch` 分支 manifest 的下载源，不要删。
- 发布只用 `scripts/publish_apk.py`，不要手改 `update` 分支清单或手工上传补丁。

## 获取官方 1.2.8 APK

- 官方原链接：https://pkg.biligame.com/games/yxcsxzgj_1.2.8_20200423_102210_da04d.apk
- 夸克网盘补档：https://pan.quark.cn/s/aa0b3fee8f24?pwd=gmUk （提取码：`gmUk`）

重新构建客户端时，把 APK 放到主仓库的 `raw/yxcsxzgj_1.2.8_20200423.apk`（`scripts/build_client_apk.ps1` 的 `$StarTrackRoot` 下）。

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
  2. 下载 `.stap` 到 `files/apk-update/`（sha256 + 大小校验，进度走前台通知「正在下载增量更新 x%」）；检查可用空间 ≥ 新 APK 大小 + 补丁 + 256 MB。
  3. 创建 `PackageInstaller` `FullInstall` 会话，把 `ApkPatch.Apply(旧 base.apk, 输出流, .stap)` 流式写进会话（不落第二份临时 APK）；写完 `Fsync`，校验结果 sha256/大小与清单一致；写 `files/apk-update/ready.json`（versionCode、sessionId、补丁大小）。
  4. `OfflineService.ShowApkUpdateReady` 发高优先级通知「星之轨迹 新版本已就绪 · 增量 X MB，点击安装（覆盖安装，存档保留）」（通知 id 1002，独立渠道 `startrack_apk_update`）。
  5. 用户点通知 → `UpdateInstallActivity`（`android:process=":offline"` 的透明 Activity，和 `MonoRuntimeProvider` 同进程；manifest 由 `merge_into_client_apk.py` 注入；需要 `REQUEST_INSTALL_PACKAGES`，Android 8+ 首次会引导打开「允许来自此来源的应用」）→ `OpenSession(sessionId).Commit(...)` → 系统确认弹窗 → 覆盖安装。失败/取消会清理 ready，下次启动重新下载合成。
  6. 已就绪但进程重启/重开游戏：`ready.json` + 会话仍有效时直接重发通知，不重复下载。安装成功后新版本启动时 `ready.json` 的 versionCode 不大于当前版本，自动清理。
- **发布新版本（改了代码/要发新 APK 时）**：
  1. 把 `scripts/offline-version.txt` 改成更大的数字（每次发版 +1；官方客户端基线是 322，当前 328，下一版 329；`build_merged_apk.ps1` 会写进 `android:versionCode`）。`work/release-apks/` 只留最近 3 个完整 APK 即可（文件名带 `-vc<code>.apk`，或 publish 脚本用 aapt2 读取）——通用补丁只对比新 APK 和历史指纹账本，不再需要所有历史完整包。
  2. 构建新 APK：`pwsh -File scripts\build_server_apk.ps1 -TemplateOnly -SkipPatchrootCopy -SkipClientBuild`（只改宿主时）→ `pwsh -File scripts\build_merged_apk.ps1`。
  3. 预览/发布：`python scripts\publish_apk.py --tag v0.0.9 --version-code 328 --version-name 1.2.8 --dry-run` 确认补丁大小和 `dist/apk-update.dryrun.json`；去掉 `--dry-run` 会上传完整 APK + 补丁到 GitHub Release（tag 如 `v0.0.9`，会更新 Latest），并把 `apk-update.json` + `apk-history.json` 用 git plumbing 推到 `update` 分支（不碰 main 工作区），本地副本 `dist/apk-update.json`、`dist/apk-history.json`。`--from` 可显式指定旧 APK（默认自动扫 `work/release-apks/*.apk`，排除同 sha 的新包）；`--regen-delta` 强制重算；`--universal auto|always|never` 控制这一份 STP2 通用补丁（默认每次都发）。
- **注意**：每个版本只发**一份 STP2 通用补丁**（任意历史版本可增量更新）。v0.0.5 / 之前版本（vc322）还没有内置第二层更新器，**要先手动装一次完整 APK**；**vc323–vc325** 只认 STP1、不会解析 STP2，也需要手动装一次完整 APK（vc328 或更新）才能进入通用补丁更新。首启如果未给「通知」权限（Android 13+）或「允许安装未知应用」，会看不到/装不了更新通知：先给权限。仅靠系统签名/设备所有者以外，普通应用无法静默安装，用户至少要点一次系统「更新」确认；合成+安装期间 `PackageInstaller` 需要存放新 APK 的空闲空间（约 1.5 GB，建议留 2 GB+）。
- 测试/自建清单源：与第一层一样，设备外部文件目录放 `update-source.txt`（每行一个 manifest URL，优先 `http://`），如本地 `http://127.0.0.1:8766/apk-update.json` + `adb reverse tcp:8766 tcp:8766`；日志 `server.log` 里 `apk-update:` 前缀记录检查/下载/合成结果。

## 架构

```
com.bilibili.xzgj.offline（唯一 APK，合并后）
├─ 官方客户端资产（Unity 4.7 / Mono，classes.dex 保留；重编译的 Assembly-CSharp.dll）
│   包名 com.bilibili.xzgj.offline（可改）；versionCode 322 / versionName 1.2.8；应用名「英雄传说：星之轨迹 离线版」；离线版专用签名 startrack-offline.keystore
├─ lib/<abi>/*.so + assemblies/*          ← .NET 8 for Android 运行时（只保留客户端已有的 ABI：armeabi-v7a、x86）
├─ classes2.dex                           ← .NET 宿主（StarTrack.OfflineHost）的 dex
├─ assets/patchroot/**                    ← 精简 patchroot（355 文件 / 373.3 MB，stored 不压缩）
├─ assets/data/{battle-rosters,social}.json ← 服务端只读 overlay，首启释放到 FilesDir/data
└─ AndroidManifest.xml（与宿主合并）
     • <service android:name="com.startrack.offline.server.OfflineService"
                android:exported="false" android:process=":offline"
                android:foregroundServiceType="specialUse">   → 同包独立进程，进程名 com.bilibili.xzgj.offline:offline
     • <provider authorities="com.bilibili.xzgj.offline.mono.MonoRuntimeProvider.__mono_init__">（.NET Mono 运行时）
     • android:extractNativeLibs="true"
```

运行时流程：
1. 点桌面图标 → 客户端 `MainActivity` → `GameStartInfo.ParseServerParameter()`：
   - `RequestStartLocalServer()` 以 `getPackageName()` + `com.startrack.offline.server.OfflineService` 显式 Intent `startForegroundService`，**只发起不等待**（不阻塞 Unity 主线程）；
   - `NetworkInitiator.OnExecute` 协程里逐帧 `GameStartInfo.PollLocalServer()`：探测 `127.0.0.1:8090`，没通就每 2 秒重发一次启动请求（锁屏/弹窗盖住应用时系统会拒绝启动前台 Service，回到前台那次重试就补上），最多等 90 秒；
   - 写默认参数 `--web http://127.0.0.1:8090 --server StarTrack`。
2. 登录页：`GameStartInfo.LoginAutoEnabled = false`（不再自动点 START 登录）。`PanelLogin.InitStatus()` 在没有任何记住的账号 / 预置账号时（全新安装）预填 `player` / `player` 并勾「记住账号」，之后由玩家自己点「登入」/ START。点账号或密码框 → `UIInput.Update()` Android 分支改走 `Game.Common/OfflineNativeInput.cs`（系统 `AlertDialog$Builder` + `EditText`，`runOnUiThread` 弹出、主线程轮询 `isShowing()` 关闭后 `getText().toString()` 写回 `UIInput.value` 再 `Submit()`），不再用 Unity 旧式 `TouchScreenKeyboard`（Android 14+/16 不弹输入法）。点登入后 `LoginUtil.EstablishSession` 弹「登入游戏中……请稍等。」（1174，原版 10 秒，现 120 秒）；拿到结果后 `SceneLogin.OnEstablishFinished` 先 `CloseSysMsg()`：成功切场景；失败（如 Errno 16→37 账号或密码不符）弹「无效的ID或者密码。」并恢复 START。
3. `:offline` 进程启动 `OfflineServerRuntime`：
   - 资源树：`{externalFilesDir}/patchroot/assets` 已存在（有 `holder/holderVersion.txt`）且与 APK 内嵌版本一致 → 直接用；否则从 APK `assets/patchroot/**` 重新释放（解到 `patchroot.tmp` 再改名，带 `.complete` 标记；344 文件约 4 秒）；`assets/data/*.json` 释放到 `{FilesDir}/data`（已存在不覆盖，目录项跳过）；
   - `LocalHttpServer` 监听 `127.0.0.1:8090`（WebApi + `/patch/*` + `/pandora/*`），Gate 监听 `127.0.0.1:9400`；
   - SQLite 存档 `{FilesDir}/startrack.db`，日志 `{FilesDir}/logs/server.log`；
   - 启动后后台并行检查两层更新：`PatchUpdater`（第一层资源热更）+ `ApkUpdateManager`（第二层 APK 增量更新，就绪后发点击安装通知）。

### 体积账（为什么是 1.46 GB）

- 客户端 APK 1.06 GB 自带完整 `assets/`（art / ngui / audio / opening / design / data）。
- 官方 patchroot（3774 文件 / 1356 MB）与客户端 APK 的内置 `assets/` 同构，其中 3431 个文件 / 999.5 MB 与 APK 内置逐字节相同（CRC32 一致），全新客户端不会下载它们 → `scripts/prune_patchroot.py` 只留客户端 APK 里没有的 **344 个文件 / 357 MB**。
- .NET 宿主运行时本体 + 程序集（只带 armeabi-v7a、x86 两份）≈ 40 MB。
- 356 + 1061 + 40 ≈ 1455 MB。patchroot 是 LZ4/媒体编码，zlib 压缩比≈100%，不压缩只能靠去重；低于 2 GB 所以 32 位 Android 也不会踩 zip 偏移溢出。

## 源码与脚本

- `src/server/` — 主仓库 `starTrack` 的 `server/src` 快照（见 `src/server/SNAPSHOT.txt`）及离线期对服务端代码/数据的小改。
- `src/offline/StarTrack.OfflineCore/` — `net8.0` 类库，编译服务端快照（排除 Kestrel 宿主）。
- `src/offline/StarTrack.OfflineHost/` — `net8.0-android` 宿主（OfflineService / OfflineServerRuntime / LocalHttpServer / PatchUpdater（第一层）/ ApkUpdateManager + ApkPatch + UpdateInstallActivity（第二层）…）。合并后它不再单独安装，只提供上面的运行时部件与 manifest 模板。
- `src/client/Assembly-CSharp/` — 反编译客户端源码；改动见「已修的关键 bug」各条的「修复（`src/client/Assembly-CSharp`）」：`GameStartInfo.cs`、`NetworkInitiator.cs`、`PanelLogin.cs`、`SceneLogin.cs`、`LoginUtil.cs`、`GetVersionRequest.cs`、`PanelDelegation.cs`、`PanelAvg.cs`、`CGamePanelManager.cs`、`UIInput.cs`、`Game.Common/OfflineNativeInput.cs`（新增）。
- `scripts/`：
  - `build_client_apk.ps1` — 重编译客户端 DLL 并重打包 → `work/client/client.apk`（1060.7 MB）
  - `build_server_apk.ps1` — dotnet publish 宿主（net8.0-android Release，**只产合并模板**，不带 client.apk/patchroot，不往 dist 写）→ `...\publish\com.startrack.offline.server-Signed.apk`
  - `prune_patchroot.py` — 从主仓库 `work/patchroot/assets` 剔掉与客户端 APK 相同的文件 → `work/patchroot-lite/assets`
  - `patch_login_bonus_display.py` — 修 design 热更包里 `LoginBonusGroupDisplay_CNAN` 的自造 group 8 行分隔符（见下）
  - `patch_login_bonus_rewards.py` — 修 design 热更包里 group 8 七日签到的角色（4 个 5★ 角色 1805/4605/2605/4705 + 新邮件/礼盒 70000005/70000006）与箱子等级（角色日 grade=2），产出新 `design_bin_1_*` 并同步 holder / holderVersion（幂等，重拷 patchroot 后要重跑）
  - `publish_patch.py` — 资源热更发布：扫描 `work/patchroot-lite/assets` + `work/data/*.json` 与 `origin/patch:manifest.json` diff，把变更文件作为 prerelease 资产上传并用 git plumbing 推 `patch` 分支 manifest（详见「资源热更」）
  - `apk_delta.py` — 第二层 APK 增量补丁 diff/apply：STP1 单基线 `COPY/DATA`、STP2 通用补丁 `REF/DATA`（按条目指纹从旧包取），重建逐字节一致新包并自校验 sha256
  - `publish_apk.py` — 第二层发布：生成**一份** STP2 通用补丁（历史指纹账本 `apk-history.json`），上传完整 APK + 通用补丁到 GitHub Release，推 `update` 分支 `apk-update.json` + `apk-history.json`（详见「APK 增量更新」）
  - `offline-version.txt` — 离线版 APK 的 `android:versionCode`（当前 328，下一版 329；每次发版 +1，`build_merged_apk.ps1` 读取写入 manifest）
  - `merge_into_client_apk.py` + `axml.py` — 把宿主 `lib/ assemblies/ classes2.dex / assets/data/** overlay / manifest 节点（含 `REQUEST_INSTALL_PACKAGES`、`UpdateInstallActivity`、`--version-code`）/ assets/patchroot` 合并进客户端 APK（含自写 AXML 解析/回写与 manifest 属性按资源 id 排序）
  - `build_merged_apk.ps1` — 合并 → zipalign → apksigner → verify / aapt2 badging → `dist/StarTrack-Offline-1.2.8.apk`
  - `patch_manifest_sdk.py` — 旧分体时代给宿主 manifest 打补丁的脚本（合并版沿用其产出，仍保留）
  - `launch_offline.bat` — PC 一键启动单机版：探测 adb/emulator/AVD 路径，`startrack64` 模拟器没开就起（已开则复用），等开机完成后用 monkey 的 LAUNCHER 入口打开 `com.bilibili.xzgj.offline`（`MainActivity` 未导出，不能用 `am start -n`）；启动前用 aapt2 读取已装 versionCode 与可用包（`dist\StarTrack-Offline-*.apk`、`work\test-*.apk`）里最高的 versionCode，有更新就先 `adb install -r` 自动安装再启动（同包同签名保留存档，1.5 GB 可能装几分钟）——所以桌面一键启动总能进到最新构建（含当天 `work\test-*.apk` 测试包）；只复用 AVD 名为 `startrack64` 的设备，不碰联机版模拟器；文件必须保持 CRLF（cmd 对 LF-only 的 .bat 会报找不到标签）；`check` 参数只打印探测结果不启动
  - `make_desktop_shortcut.ps1` — 生成/刷新桌面快捷方式「StarTrack 单机版」→ `scripts\launch_offline.bat`（PowerShell 5.1 可直接跑，中文字符串用码点构造避免 cp936 乱码）

## 构建

```powershell
# 顺序：客户端重打包 → 宿主 publish（仅合并模板）→（首次或 patchroot 更新时）精简 patchroot → 合并打包
# 正式交付物只由 build_merged_apk.ps1 产出；不要拿 build_server_apk.ps1 的宿主 APK 当成品发。
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_client_apk.ps1   # ~34s → work\client\client.apk
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1   # 宿主 publish apk（仅合并模板）
python scripts\prune_patchroot.py --client-apk work\client\client.apk && python scripts\patch_login_bonus_display.py && python scripts\patch_login_bonus_rewards.py   # → work\patchroot-lite\assets（已修好显示表与七日奖励表）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_merged_apk.ps1   # 合并+zipalign+签名，~80s → dist\StarTrack-Offline-1.2.8.apk
```

注意：
- 必须用 **pwsh 7** 跑 `.ps1`（Windows PowerShell 5.1 解析 UTF-8 中文脚本报错）。
- 宿主必须 **Release**、`PublishTrimmed=false`、`AndroidLinkMode=None`、`RunAOTCompilation=false`（服务端大量用反射版 System.Text.Json）。
- 合并脚本只加客户端已有 ABI（`armeabi-v7a`、`x86`）的 `.so`/`assembly blob`（映射 `armeabi_v7a→armeabi-v7a`、`arm64_v8a→arm64-v8a`），**不能**引入 arm64/x86_64 的 so，否则 64 位设备会被系统判定成 arm64 而加载不到对应库直接崩。
- 如果重新从主仓库拷贝 patchroot 覆盖了 `work/patchroot-lite`，必须再跑一次 `patch_login_bonus_display.py` 和 `patch_login_bonus_rewards.py`（否则秒签到弹窗 / 3★角色 / 不显示箱子 bug 会回来）。主仓库 `work/login-bonus-custom.json` 仍是旧 3★/4★ + 旧 grade 数据（未动主仓库），以后要从主仓库重导 `login-bonus.json` 时需同步本次改动。
- 每次要发新 APK（供第二层增量更新）时，先把 `scripts\offline-version.txt` 改成比上一个大 1 的数字；`build_merged_apk.ps1` 会把它写进 `android:versionCode`。`work\release-apks\` 只留最近 3 个完整包即可：STP2 通用补丁靠 `update` 分支的 `apk-history.json` 判定哪些条目全历史未变，不需要保留所有老 APK。

## 已验证（2026-12-25，Android 9 x86_64 模拟器 `startrack64`）

- `aapt2 dump badging`：`package com.bilibili.xzgj versionCode 322 versionName 1.2.8`、label `英雄传说：星之轨迹 离线版`、native-code `armeabi-v7a x86`；`apksigner verify --print-certs` 证书 SHA-256 = 离线版新 keystore `ba03319e…058373`（与联机版不同）。
- 合并版安装后点图标：自动拉起 `:offline` 服务，日志 `patchroot released: 343 files in 3.6s` → `gate listening on 127.0.0.1:9400` → `http listening on 127.0.0.1:8090` → `offline server ready`；`ps` 看到 `com.bilibili.xzgj` 与 `com.bilibili.xzgj:offline` 两个进程。
- 走过一遍官服客户端固有流程（5 个权限 → 开头动画 → 110 MB 更新 → 同意书 → 公告 → 登录 `test_61` → 开场剧情 → 主界面 → 探索 → 主线对话）。
- 修复后登录奖励：回城自动弹「累计登入奖励」（group 2）→ 关闭 → 第 2 页「游击士的考核计划」（group 8，7 天）自动签到并寄奖励邮件（DB `save_login_bonus` 出现 `test_61|8|1|2026-12-25`，服务端日志 `PlayerLoginBonus cmd=17`）→ 关闭 → 明日礼包 → 新手活动海报；之后从探索返回城镇不再弹任何面板（`PlayerLoginBonus` 只有同步 `cmd=1`）。
- 旧包（等待 10s 版）曾实测到登录→主界面→主线。
- 2026-12-26 换离线版专用 keystore + 应用名「…离线版」后重打（sha256 `DD23E81F…0239E1`）：模拟器先卸旧签名包再全新安装 → patchroot 释放 343 文件 → gate 9400 / http 8090 `offline server ready` → `SwitchComplete: login` → `Auto Click` → `EstablishSession username: player` → `SwitchComplete: exploration` → 教学战斗（`work/emu_new2.jpg`）；`apksigner verify --print-certs` 确认签名指纹与联机版不同。
- 2026-12-26 改包名 `com.bilibili.xzgj.offline` + 原生输入对话框 + 多账号（sha256 `5E1344D2…D3E4A6`，模拟器 `emulator-5554` Android 9 x86_64，`work/emu_*.jpg` 留档）：
  - `aapt2 badging`：`package: name='com.bilibili.xzgj.offline' versionCode='322' versionName='1.2.8'`、label `英雄传说：星之轨迹 离线版`、`native-code: 'armeabi-v7a' 'x86'`；旧联机版 `com.bilibili.xzgj` 仍在机上 → `adb install -r` 直接 Success，两包并存（进程 `com.bilibili.xzgj.offline` + `com.bilibili.xzgj.offline:offline`），日志 `gate listening on 127.0.0.1:9400` / `http listening on 127.0.0.1:8090`。
  - `pm clear` 模拟全新安装：5 个权限 → 开头动画 → 「下载更新资源 9%…」（本机 loopback 释放 patchroot，约 1 分钟）→ 用户协议 → 公告（无资料）→ 登录页（账号 `player` 预填、密码 6 个点），**不再自动登录**。
  - 二次启动（force-stop 后重开）：直接停登录页，记住的账号 `test_a` 带出来，无 `Auto Click` / `EstablishSession`。
  - 点账号框 → 系统原生对话框「输入」+ `EditText` 带出 `player`，键盘输入 `test_a` → 确定 → 账号框变 `test_a`；点密码框 → 「输入密码」+ 掩码 6 个字 → 改成 `abc123` → 点「登入」→ `EstablishSession … username: test_a` → 服务端日志 `account test_a claimed at first sign-in`、`login from user test_a` → `SwitchComplete: exploration` → 新号开场剧情（「七耀历204年某月…」）。
  - 密码改错（`wrong1`）点登入：约 5.5 秒后 `SessionException: (0x0025) 登录验证失败` → 「登入游戏中」提示立即被关掉、弹「无效的ID或者密码。」→ 点确定回登录页；改回 `abc123` 点登入 → `OnSessionLoggedInEvent` → `SwitchComplete: exploration`，登录恢复正常。
  - 服务端日志 `PlayerProgressStore`：`player`、`test_a` 两个账号各自 `claimed at first sign-in` / `saved progress`，互不干扰。
- 2026-12-26 移除 `RECEIVE_SMS` 权限后重打（sha256 `70FFF728…5B618D`，1,525,591,926 字节）：`aapt2 dump permissions` 已无 `RECEIVE_SMS`（其余权限不变）；`aapt2 dump badging` 为 `package com.bilibili.xzgj.offline` / `versionCode 322` / `versionName 1.2.8` / `targetSdkVersion 28` / label `英雄传说：星之轨迹 离线版` / `native-code armeabi-v7a x86`；`apksigner verify --print-certs` 证书 SHA-256 `ba03319e…058373`；zip 4422 条目（含 343 个 `assets/patchroot/*`、`classes2.dex`、`Assembly-CSharp.dll`）。**未上模拟器/真机复测**（仅清单级验证）。
- 2026-12-26 冷启动登录提速后重打（sha256 `A4437500…92AF9`，1,525,591,926 字节，`emulator-5554` Android 9 x86_64，`test_a` 账号，force-stop 后点图标冷启动）：优化前点「登入」→ 进入探索场景 **49.5 s**（服务端 `HandleLogin` 33.0 s + 同步 11.4 s + 切场景）；优化后 **18.3 s**（服务端登录 5.0 s `00:43:16.903`→`00:43:21.906`，同步 RPC 4.9 s `00:43:22.507`→`00:43:27.364`，其余 7.5 s 是客户端切场景）。服务端日志 `warmup: login path loaded in 38.4s` → `warmup: done in 44.8s`，预热在点「登入」前 4 秒完成；`save_player` / `save_credential` 仍只有 `player`、`test_a`，预热账号不写库；进游戏到开场剧情正常。注：复测时旧包 `com.bilibili.xzgj` 的 `:offline` 进程开机自启占着 8090/9400，新包服务端起不来（`Address already in use`）却仍能登录到旧服务端——测离线版前先 `am force-stop com.bilibili.xzgj`。
- 2026-12-29 第二层 **STP2 通用补丁**模拟器实测（Android 9 x86_64 `startrack64`，独立端口 `emulator-5556`，用当前源码单独构建 vc326/vc327 测试包，本地 HTTP 清单，`adb reverse`）：
  - **vc326 → vc327（STP2，只给通用补丁）**：`update-327.json` 只有 `universal`、不含 `patches`；启动日志 `apk update check: installed vc=326` → 下载 `universal-vc327.stap` 24,524,259 字节（4425 `REF` / 13 `DATA`）→ `apk update prepared: vc=327 session=736865319 patch=24524259 bytes` → 游戏内自动弹就绪窗「新版本 v1.2.8（vc327）已下载并校验完成。增量包 23.4 MB 覆盖安装不会清除存档。」→ 点「立即安装」→ 系统确认“更新现有应用、数据不会丢失” → INSTALL 后 2s 内 `versionCode=327`；新版本启动后 `ready.json` 自动清理、`startrack.db` 保留、不再重复下载（`installed vc=327`）。
  - **vc325 → vc326（过渡版 STP1）**：`update-326.json` 只带 `patches[fromVersionCode=325]`（STP1 18,505,512 字节）；`apk update prepared: vc=326 session=1453349460 patch=18505512 bytes` → 同样就绪弹窗/系统确认 → 覆盖安装成功 `versionCode=325→326`。
  - 测试注意：模拟器本地 `adb reverse` 快速下发 ~20MB 补丁时连接尾部易被截断，客户端报 `unexpected end of stream` 并安全放弃；测试服务端发完数据后保持连接数秒即可（真实 GitHub 下载无此问题）。`/data` 要留足空间（旧 `vmdl*.tmp` 会话目录每个 1.4GB，空间不足时系统确认点 INSTALL 会静默失败并清掉会话，重启游戏会重新下载）。
- 2027-01-01 权限精简后重打测试包 `work/test-perms-vc335.apk`（基于当时工作区 client.apk/host apk，versionCode 335 / versionName 1.3.1，sha256 `EB36CDD0C0AE62372661BF1EB677C5F05C1189580DEBE3DF5A23325A37D22EC8`）：`aapt2 dump permissions` 只剩 8 项（`WAKE_LOCK`、`FOREGROUND_SERVICE`、`FOREGROUND_SERVICE_SPECIAL_USE`、`POST_NOTIFICATIONS`、`REQUEST_INSTALL_PACKAGES`、`INTERNET`、`ACCESS_NETWORK_STATE`、`ACCESS_WIFI_STATE`）；`aapt2 dump badging` 的 `launchable-activity` 为 `com.bilibili.xzgj.MainActivity`（不再经 `AskPermissionActivity2` 权限页），`nfc.hce`/蓝牙/麦克风等隐含特性消失；`apksigner verify` 通过、证书仍为离线版 `ba03319e…858373`。**未上模拟器/真机复测**（仅清单级+签名验证）。

## 已修的关键 bug（合并版）

1. **`:offline` 进程没生效**：Android 要求 `<service>`/`<provider>` 的属性按资源 id 升序排列（`Resources.obtainAttributes` 二分查找），原来 service 属性顺序为 name/exported/foregroundServiceType/process，`android:process=":offline"` 被静默忽略，.NET 运行时和 Unity Mono 挤在同一进程→崩溃。`merge_into_client_apk.py` 的 `patch_manifest` 里 `sort_attrs()` 修复。
2. **首启弹「获取服务器列表失败」**：首次释放 patchroot + .NET 初始化约 12s，客户端原来只等 10s；`GameStartInfo.cs` 改成 900×100ms=90s。
3. **每天每次回城都弹每日签到 + 活动（本次修）**：
   - 现象：离线服务端自造的 group 8（7 天登录礼包）客户端从不签到，`PlayerLoginBonus.AllLoginBonusGroupChecked` 永远为 false → `SubSceneDistrict.ShowPanelBulletin` 每次回城都自动打开签到面板，关闭后 `LoginBonusCloseOnClick` 又自动打开新手活动海报。
   - 根因：客户端 `TextDesign_UILoginBonus.HandleReadTextBody` 按**空格**切分 `LoginBonusGroupDisplay_CNAN` 每行（如 `2   13      N        Y`），而主仓库 `gacha_patch.py` 追加的 group 8 行是 **Tab** 分隔（`8\t29\tN\tY\n`）→ 字段数不足被跳过 → group 8 不在 `_displayMethods` 里 → 永不签到。
   - 修复：`scripts/patch_login_bonus_display.py` 把该行改成空格分隔（`8   29      N        Y\r\n`），只改这一张表（其余 253 张表逐字节不变）。修后每天首次回城弹一次签到（2 页都签到后当天不再弹），与官服一致。
   - 注：主仓库 `work/login-bonus-custom.json` 的 `display_line` 仍是 Tab 版（未动主仓库），以后从主仓库重新导出 patchroot 需重跑本脚本。
4. **协会报道 AVG 播完回到地区地图，返回要点两次（源码级修复，本次修）**：
   - 现象：序章 102 考试到第 7 步 → 探索 → 主线标记 → 选择地点「前往游击士协会」▶ → 报道 AVG 10004 播完停在地区地图（画面偏暗、9018「手册功能已开启」引导在场）→ 第一次点右上「返回」只是把画面点亮（关掉一张看不见的 Paper），第二次才回城。
   - 根因：地区地图底下 `panel_delegation` 的任务详情 Paper 在 `TweenOpen.onFinished → OnShowQuestSubPanel` 里 `PushReturnEvent(HideSubPanel)`，只在 `TweenClose.onFinished → RemoveHideSub` 里移除；AVG 顶上来后 `panel_delegation` 没有 disable（实测 `OnPanelDisable` 不触发），Paper 的关闭 tween 不结束，这条返回事件就永远留在栈顶。主仓库 2026-11-02 的报告里 P1/P2/P3 只做过 IL 级补丁，从未进源码。
   - 修复（`src/client/Assembly-CSharp`，3 个文件）：
     - `Game.Gui.Panel/PanelDelegation.cs`：新增 `public void DropReturnEvent()`（内部调 `RemoveHideSub()`），`OnPanelDisable` 补一句 `RemoveHideSub()` 兜底。
     - `Game.Gui.Panel/PanelAvg.cs`：`OnPanelDisable` 开头若 `BR.GCorePanelMgr.GetPanel("panel_delegation") as PanelDelegation` 非空则调 `DropReturnEvent()`。
     - `CGamePanelManager.cs` `fixReturnBtnDepth`：`HasPanel("panel_district_map")` 为真时返回键 depth `+100`。只摘事件的话返回键 depth 会回落到地图 depth+1、落到引导遮罩下面，第一次点击被遮罩吞掉；AVG 激活期间 `doSwitchReturnBtn → IsAvgPanelShowing()` 会隐藏返回键，不会压住 AVG 的「略过」。
   - 实机验证（模拟器，`test_61` 存档置于「102 第 7 步 / 协会报道前」，并删掉 9003、9018 让服务端在报道时像新号一样重新开出 9018 引导）：报道 AVG 10004 播完后停在地区地图 + 9018 引导在场（`work/v9.png`）→ 点**一次**「返回」直接回城（`work/v10.png`）；之后正常「探索 → 地区地图（无 AVG）→ 返回」也是一次回城，无回归。
5. **真机（vivo V2217A，Android 16）「打不开黑屏」+「登录框输入不了账号密码」（源码级修复，本次修）**：
   - 黑屏根因：手机锁屏 / 权限弹窗盖住应用时启动，`startForegroundService()` 被 Android 12+ 的后台启动限制拒绝抛异常，旧代码 catch 吞掉后还在 **Unity 主线程上 `Thread.Sleep` 轮询 90 秒**等 8090 端口 → 主线程卡死，UnityMain 约 30 秒后在 `libunity.so+0x3eb000` 空指针崩掉（dropbox `data_app_native_crash` 多次留痕）。修复：`GameStartInfo.RequestStartLocalServer()` 只发启动 Intent 不等待；`NetworkInitiator.OnExecute` 协程里 `yield` 逐帧 `PollLocalServer()`（每 2 秒重发一次，最长 90 秒）——锁屏/弹窗期间被拒的那次，等回到前台重试就补上。
   - 输入框根因：客户端是 Unity 4.7，登录页账号/密码走旧式 `TouchScreenKeyboard`（屏幕底部一条无边框白条 + 「确定」，在 Android 16 上不自动弹输入法，几乎没法打字）。修复（不打字）：`GameStartInfo.LoginAutoEnabled => true`；`PanelLogin.InitStatus()` 没记住账号/没预置账号时预填 `player` / `player` 并勾「记住账号」；走 `SceneLogin.PreLoginProcess()` 现成的自动点 START 路径登录。连带修 `LoginAutoEnabled` 短路后 `SingletonBase<PlayerAcc>.FInstanced` 为 null 的 `NullReferenceException`（`SceneLogin.PreLoginProcess` 先经 `Instance` 取一次；`LoginUtil.EstablishSession`、`GetVersionRequest` 的 `FInstanced` 改 `Instance`）。
   - 真机验证（`adb install -r` 覆盖安装，保留数据）：解锁状态下启动 → `SwitchComplete: login` → 日志 `Auto Click` → `Game session establishing (host:127.0.0.1, port:9400, username: player)` → 服务端自动建号 `player` 并同步 → 进入开场剧情（`work/phone19.jpg`）。
6. **登录页写死自动登录 `player/player` + 输入框弹不出键盘（本次改，源码级）**：
   - 现象：用户反馈「弹出登入游戏中 请稍后，但是没自动登录啊，或者账号密码就不该写死，允许人家玩多个号」；第 5 条里「自动点 START」只是绕过了打不了字的输入框。
   - 修复：
     - 新增 `src/client/Assembly-CSharp/Game.Common/OfflineNativeInput.cs`：Android 上用 `android.app.AlertDialog$Builder` + `android.widget.EditText` 弹原生单行输入对话框（`runOnUiThread` 弹出、`setSoftInputMode(5)` 自动弹输入法、`setCancelable(false)` 只有「确定」）；Unity 主线程每帧 `Poll()` `isShowing()`，关闭后 `getText().toString()` 取回文本。不挂 `DialogInterface.OnClickListener`（避开 `AndroidJavaProxy` 签名问题）。
     - `UIInput.cs`：`Update()` 开头轮询 `OfflineNativeInput.Poll(this, …)`，拿到结果 `value = text; Submit(); isSelected = false;`；平台分支里 Android 改调 `OfflineNativeInput.Open(this, 标题, mValue, 密码)` 并 return（iPhone 等原 `TouchScreenKeyboard` 路径不动）。所有 UIInput（含 9009 取名输入框）都走原生对话框。
     - `GameStartInfo.cs`：`LoginAutoEnabled => false`（不再自动点 START）；`OFFLINE_DEFAULT_ACCOUNT/PASSWORD` 仍为 `player/player`，只当「首次安装没有任何记录」时的默认预填（`PanelLogin.InitStatus`，注释已改）。
     - `LoginUtil.cs`：`ShowAutoCloseMsg(1174, 10f → 120f)`——本地离线服首次登录建号+全量同步要 20~40 秒，10 秒提示先消失会让人以为卡死。
     - `SceneLogin.cs` `OnEstablishFinished`：`e != null` 时先 `CloseSysMsg()` 再走原错误分支（否则错误提示会排进 `SysMsgHandler` 的 `_msgQueue`，要等 120 秒提示超时才弹出来）。
   - 验证见上「已验证」2026-12-26 第二条。

7. **Android 16 手机安装器装完打开纯黑屏（本次修，v0.0.1）**：
   - 根因：官方客户端清单声明了 `android.permission.RECEIVE_SMS`。Android 16 对手机安装器安装的应用不授予该受限短信权限，Unity 4.7 启动时的权限 Fragment 永远等不到回调，引擎不 resume → 纯黑屏（adb 安装时权限是授予状态，所以不出现）。
   - 修复：`scripts/patch_manifest_sdk.py`（与主仓库 `work/patch_manifest_sdk.py` 同步）在二进制清单补丁里删除 `<uses-permission android:name="android.permission.RECEIVE_SMS"/>` 的 START/END 元素；游戏本身不读短信，不需要该权限。

8. **冷启动后第一次登录要等近 50 秒（本次优化）**：
   - 现象：用户反馈「单机版登录要好久」。模拟器实测冷启动点「登入」→ 探索场景 49.5 s，其中本地服务端 `HandleLogin` 就占 33.0 s。
   - 为什么 PC 单跑服务端感觉很快：冷进程首次登录桌面也要 2.4~3.8 s（`EarlyMainlineData` 把 26 MB 的 `story-mainline.json` 走 `JsonNode` 解析→`ToJsonString()`→再 `JsonDocument.Parse()`，单这一步 1.0~1.7 s；`EquipmentTables` `JsonSerializer.Deserialize` 0.6~0.8 s；之后每次登录毫秒级）。PC 服务端是常驻进程，只付一次；手机版每次冷启动都是全新的 `:offline` 进程，同一套代码跑在 Mono 32 位 ARM JIT 上放大十倍以上，而且表是等玩家点「登入」才惰性加载。
   - 改动：
     - `src/server/src/StarTrack.Server/Game/EarlyMainlineData.cs`：`LoadStory()` 改为 UTF-8 字节拼接（mainline 去掉结尾 `}`、content 去掉外层大括号、逗号相连）+ 单次 `JsonDocument.Parse`；顶层 section 重名契约检查改用 `Utf8JsonReader` 流式扫 mainline 顶层属性名（不建 DOM）。桌面 1.0~1.24 s → 0.36~0.45 s，产物与原 JsonNode 合并逐键等价。
     - 新增 `src/offline/StarTrack.OfflineCore/Compat/OfflineWarmup.cs`：`OfflineServerRuntime.StartAsync` 在 `offline server ready` 后立即后台跑一遍登录路径（只存在于 `_players` 的 `__offline_warmup__` 内存账号：`GetOrCreate`→`AttachProgress`→`SettleExpiredBattleOnLogin`→`EnsureDailyQuestsOnLogin`→`OpenStoryFrontier`，不写凭证、不落库），然后把 `StarTrack.Server.Game` 里其余静态表强制跑一遍静态构造（跳过和登录/同步无关的 `AvgGraph`、`BattleTiming`）。
     - `src/server/src/StarTrack.Server/Gate/ClientConnection.cs`：新增 `internal static Func<CancellationToken, Task>? LoginPrewarm`，`HandleLogin` 开头 await（只有离线宿主通过 `OfflineWarmup.Start` 装上；桌面服务端为 null 不生效）——玩家点得早时登录直接等预热收尾，不会和预热重复加载。
   - 实测效果见上「已验证」最后一条：49.5 s → 18.3 s（服务端 33.0 s → 5.0 s，同步 11.4 s → 4.9 s，剩下 7.5 s 是客户端 Unity 切场景，模拟器上占大头）。

9. **新装 / 换号后开场战斗自动开打（本次修，源码级）**：
   - 现象：用户反馈刚装的离线版里「新账号的开场战斗全自动了」，怀疑是之前版本开过自动战斗、覆盖安装带过来的。
   - 根因：自动 / 半自动 / 手动是客户端 `PlayerBattle.AiMode` 存在 Unity PlayerPrefs 的 `{uid}_BattleAiMode` 里；离线服务端所有账号下发的 `uid` 都是 `"1"`（`SyncChannels.GeneralUid`），且覆盖安装（同包名同签名）不清 `shared_prefs` —— 之前安装/别的账号开过自动战斗，同一台设备上的新账号也会沿用；开场战斗的怪组 129 `close_ai_mode=false` 允许托管，于是进战斗就自动打。与第 8 条登录提速无关（那次没动客户端和战斗代码）。
   - 修复（`src/client/Assembly-CSharp/Game.Player.Battle/PlayerBattle.cs`）：战斗模式偏好换成**按账号隔离**的离线专属 key `{uid}_{acc}_OfflineBattleAiMode`（`AiModePrefKey()` 取 `SingletonBase<PlayerGeneral>.Instance.Acc`，即登录同步里服务端下发的账号名；读写共用），不再读旧的 `BattleAiMode` 键。每个账号各记各的：新账号没有该键 → `GetIntPrefData(..., 0)` → `BattleAiMode.None`（手动），所以无论新装、覆盖安装还是同机换新号（此时还没解锁模式按钮）都不会一进开场战斗就自动打；在一个号里手动切过自动/半自动只影响那个号。
   - 验证：`scripts/build_client_apk.ps1` + `scripts/build_merged_apk.ps1` 重打通过（`apksigner verify`；`Assembly-CSharp.dll` 已含新 key 字符串）；**未上模拟器/真机复测**。

10. **完美招募进入页面看不到上次结果 / 游击士币足够却提示去商城购买（v0.0.2 同步联机版）**：
   - 现象：完美招募每次进去都要重新抽，付费时明明游击士币足够仍弹「去商城购买」。
   - 根因与联机版相同：预抽结果只在 `GameSession._gachaPreview` 会话内存且服务端忽略请求第 6 个参数 `retryPregacha`，每次 cmd 1 都重抽；`gacha-rules.json` 只给 10102 配了 `perfect_price`，当前开放的 10101 回退到旧 `gacha_method 10101`（要 1 张 `200000104` 十连券）→ 服务端回 `NotEnoughMoney`。
   - 修复（与主仓库 `15ace35`/`7bc5d85` 同步到 `src/server/`）：`PlayerProgress.GachaPreview` 持久化到新表 `save_gacha_preview`（schema 51 / snapshot format 31，旧档自动升级）；cmd 1 普通进入回放上次十个、只有 retry 标志重抽；cmd 23 用存档预览扣费并清空；`gacha-rules.json` 顶层默认 `perfect_price={-1,1960}` 覆盖 10101–10105。客户端补丁树（design 190）已含 `gacha_method 10101 = -1/1960`，无需改客户端。
   - 验证：`StarTrack.OfflineCore` Release 编译通过；重新 publish 宿主并合并签名（`apksigner verify`、badging `com.bilibili.xzgj.offline` / label 离线版 / ABI `armeabi-v7a x86`，AndroidManifest 4422 条目含 343 个 patchroot 与 `design_bin_1_1700000190`）；sha256 `CCCC459B…B129396C`。**未上模拟器/真机复测**。

11. **主线 103「调查诈骗案件(1)」点任务行、未点接受就播 AVG 10005（本次修，设计表级）**：
   - 根因：客户端 `UIGuildQuestLabelsCtrl.cs:551-590` 点可接任务行时 `TriggerAvg(num)` 直接读 `RTDesignUtil.QuestForm.GetRow(id).AvgOnIntro`（客户端自己的 design 热更包 `design/design_bin_1_*.unity3d` → TextAsset `quest`），不读服务端 `story-mainline.json` 的 `avg_on_intro`；全表仅 103 配了 10005。
   - 修复：`scripts/patch_quest_intro_avg.py` 只把 quest 103 的 avg_on_intro 10005→0，产出新版本 `design_bin_1_1700000191.unity3d`，同步更新 `holder/assetbundleHolder.unity3d` 的 `design/design_bin_1.unity3d` 记录与 `holder/holderVersion.txt`（+1）；`work/patchroot/assets` 与 `work/patchroot-lite/assets` 两棵树都跑。
   - `OfflineServerRuntime.ResolvePatchRoot` 新增 `PatchTreeIsCurrent`：外置 patchroot 的 holderVersion.txt 与 APK 内嵌不一致 → 重新释放（否则覆盖安装后仍服务旧 holder/旧 design 包）。
   - 接受后的播片仍走服务端 `quest_start_story {quest:103, trigger:100001}`（`story-mainline.json` 的 avg_on_intro 保持 0）。**从主仓库重拷 patchroot 覆盖后必须重跑 `patch_quest_intro_avg.py`**。
   - 联机版（主仓库 `work/repack/patch/design` 头版本 192 的 design 包）尚未打同样补丁。

12. **GM 控制台加「存档 / 读档」页（本次新功能）**：
   - 服务端：`PlayerProgressStore` 新增 `PutMarkUnderGateAsync / LoadMarkUnderGateAsync / ListMarksAsync / DeleteMarkAsync`（复用 `save_snapshot` 表和 `PlayerProgressSnapshot`，与在线 `/tool/accounts` 的 marks 同一套数据）；`GameSession.Gm.cs` 的 `HandleGmSaveRequestAsync` 实现 GM 命令 `save list | save put <label> | save load <label|#id> | save del <label|#id>`；`GmChannel.Handle` 把 `save ...` 分流转 async 处理。因为 GM 请求本来就在连接批处理的 account gate 内跑，所以 store 给的是 *UnderGate 版本，不能再等 gate（会自锁）。
   - 客户端：`Game.Console.Save.UISaveConsole` 是 GM 控制台（Esc / 左上角 `>>` 打开，gm_enabled 账号可见）的第 8 个页签「存档」，运行时用现有 prefab 控件拼出来（背景拷 `7 ServerConsole/Sprite_bg`、按钮/文字拷 `1 TitanConsole/Console/enter_btn`），三个固定槽位「槽位1..3」：点「存档N」= `save put 槽位N`（同槽位覆盖），点「读档N」= `save load 槽位N`，读档成功 1.5 秒后 `CommonUtil.RestartGame()` 回登录页重新进入（服务端 aggregate 已被原地回滚，客户端旧数据只能用重新登录丢弃）。`ConsoleManager` 新增 `InstallSaveConsole()` / `AddRuntimeConsole(go, "存档")`，页签文字写「存档」。
   - **修复第 8 页签空白**：官方每页根节点（`7 ServerConsole` 等）都自带一个 `UIPanel` 且 layer=9（UI）；运行时新建的 `8 SaveConsole` 之前没挂 `UIPanel`、layer 也是 0，NGUI 控件 `UIWidget.CreatePanel()` 走到 `UIPanel.Find(createIfMissing:true)` 去 UI Root 下另抓/另建了不相干的 panel，结果页签在、控件全画不出来。现 `UISaveConsole.Create` 给页根补 `UIPanel`（layer 取模板=9，`depth/clipping/alpha/sortingOrder` 拷 `7 ServerConsole` 的 panel）；同时给克隆出来的控件显式设 `pivot` / 尺寸 / 位置（按钮 100×34 并 `UpdateWidgetCollider`，槽位文字左对齐 x=-340 宽 420，按钮 x=180/305），避免沿用 `enter_btn` 的偏移和宽按钮互相重叠。**注意**：`8 SaveConsole` 建好后是 `SetActive(false)` 的，克隆控件也在 inactive 层级下，老版 Unity 的 `GetComponentInChildren<UILabel>()` 对 inactive 对象返回 null（且没有 `includeInactive` 重载），直接 `label.pivot = ...` 会抛 `NullReferenceException` 让 `InstallSaveConsole` 中断、第 8 页签整个消失；现统一用递归的 `FindLabel()` 查标签，并且 `ConsoleManager.InstallSaveConsole` 加了 try/catch，存档页拼装失败只跳过这一页、不影响其它页签。**文字漂移**：模板 `enter_btn/Label` 的 `overflowMethod` 是 `ResizeFreely`——此时 `UILabel.isAnchoredHorizontally/Vertically` 为 true，设 `width/height` 会走 `NGUIMath.AdjustWidget` 顺手把 transform 挪走，赋 `text` 又把宽度缩回文字实际宽度，导致标题/说明/槽位/按钮文字整片漂到面板外。`MakeText/MakeButton` 里先设 `overflowMethod = Overflow.ClampContent`（固定尺寸框）再设 pivot/位置/尺寸，排版即按坐标对齐。桌面模拟器 `/data` 还装过作废的 v0.0.3 宿主包 `com.startrack.offline.server`（约 1.5 GB），卸载它后 `adb install -r` 才有空间覆盖安装。
   - 线上格式：`#id|label|createdAt|level|quests|roles|readable`；控制台文本页同样能敲 `/save put 槽位1`、`/save list` 等。
   - 2027-01-01：存档页改为滚动列表、档位不再局限 3 个：「新建存档」自动取下一个空着的 `槽位N`（数量不限），每行「读档 / 覆盖 / 删除」（删除需 3 秒内再点一次确认）；服务端 `save list/put/load/del` 原本就按任意 label 存储，无需改服务端。存档页与卡池页字号整体放大（标题 30、按钮 21、行文字 20/18），卡池行改两行（卡池名/状态 + 时间范围）并支持滚动；已在模拟器 vc336 实测（7 个存档滚动、覆盖、删除、读档回登录页、卡池页显示）。
   - **存档导出 / 导入（v0.0.9 新增）**：存档页底部新增「导出存档」「导入存档」两个按钮。导出 = GM 命令 `save export`：把当前账号整份 aggregate 的快照 JSON 包成 `SaveTransferFile`（`schema=1, game, account, exportedAt, snapshotFormat, level/quests/roles, sha256, payload`），写到 `Saves:TransferDir`（离线宿主配 `Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/`）下的 `StarTrack-save-<账号>-<时间>.json`，界面显示完整路径；可用 adb pull 或文件管理器拷走。导入 = `save import [file]`：不带文件名取该目录里最新修改的 `.json`，校验 schema、payload 的 sha256、snapshot format（旧格式走 `UpgradePayload`），通过后与 `save load` 走同一条 `ApplyTo → SeedDerived → SaveAsync → 重置指纹` 路径覆盖当前账号，成功后 1.5 秒回登录页。`PlayerProgressStore` 新增 `ExportTransferUnderGateAsync` / `ImportTransferUnderGateAsync`（同样要求调用方已持有 account gate），`ProgressRepository` 暴露 `TransferDirectory` 与 `SerializeSnapshotPayload` / `ParseSnapshotPayload`，`SavesOptions` 新增 `TransferDir`（桌面服务端留空则命令报未配置）。跨账号可用（导入不校验账号名，只校验存档内容），不迁移账号密码。
   - 模拟器 /data 只剩 ~1.2 GB，`adb install -r work\client\client.apk` 报 `INSTALL_FAILED_INSUFFICIENT_STORAGE`：客户端更新用 root 原地覆写 `/data/app/com.bilibili.xzgj-*/base.apk`（先 push 到 `/data/local/tmp` 再 `cat > base.apk`，签名/manifest/dex 未变，仅 assets 里 Assembly-CSharp.dll 变了）；服务器宿主 APK `adb install -r` 不需要额外峰值空间可正常装。**注意 `MainActivity.Route()` 只在客户端未安装时才装内嵌 client.apk，已装客户端时不会自动升级内嵌客户端**——换客户端版本时要么 `adb install -r client.apk`，要么用上面的原地覆写。

13. **v0.0.3 包体退回为“宿主外壳+内嵌客户端”，导致装不上覆盖、旧存档不可见（v0.0.4 已修）**：
   - 原因：v0.0.3 为把 `assets/data` overlay 打进包，直接跑了遗留脚本 `build_server_apk.ps1`（输出同名 `dist\StarTrack-Offline-1.2.8.apk`，实为 `com.startrack.offline.server` + debug keystore 签名 + 内嵌 `com.bilibili.xzgj`），而不是给 `merge_into_client_apk.py` 补 `assets/data/**` 合并后跑 `build_merged_apk.ps1`。包名/签名都变 → 不能覆盖旧版 `com.bilibili.xzgj.offline`，新包存档在 `com.startrack.offline.server` 沙盒里看不到旧档。
   - 修复：`merge_into_client_apk.py` 现合并宿主 `assets/data/*` 到单包；`OfflineServerRuntime.ReleaseDataOverlays` 跳过客户端自带的 `assets/data/battle_asset/` 目录（并对单文件容错），避免 `Assets.Open` 抛异常挡住后续 overlay；`build_server_apk.ps1` 改为只产合并模板（不内嵌 client/patchroot、不写 dist）；`build_merged_apk.ps1` 重打 v0.0.4（sh `0313C0E7…21BDE4`）。

14. **权限精简 + 启动不再经过 AskPermissionActivity2 权限页（2027-01-01）**：
   - 现象/风险：官方包声明了 20 多项权限；启动页 `AskPermissionActivity2` 对 `Permission.ALL`（37 个权限字符串，含大量未声明权限/受限权限）一次性 `requestPermissions`，第一次启动要连点 5 个危险权限（手机状态/电话、麦克风、存储×2、账户）。其中 `READ_PHONE_STATE`/`RECORD_AUDIO`/`GET_ACCOUNTS`/存储等离线版实际都不用；Android 16 受限权限（此前 `RECEIVE_SMS`）或部分 OEM 对全量权限请求的回调异常会让 Unity 起不来 → 黑屏。
   - 修复：
     - 新增 `scripts/offline_permissions.py` 统一维护「离线版用不到的权限/特性」名单：`READ_PHONE_STATE`、`RECEIVE_SMS`、`RECORD_AUDIO`、`READ/WRITE_EXTERNAL_STORAGE`、`GET/MANAGE_ACCOUNTS`、`SYSTEM_ALERT_WINDOW`、`WRITE_SETTINGS`、`READ_LOGS`、`GET_TASKS`、`CHANGE_CONFIGURATION`、`CHANGE_NETWORK_STATE`、`CHANGE_WIFI_STATE`、`NFC`、`SMARTCARD`、`BLUETOOTH(_ADMIN)` 以及 `uses-feature android.hardware.nfc.hce`。
     - `patch_manifest_sdk.py`（客户端清单阶段）与 `merge_into_client_apk.py`（合并清单阶段）都按这份名单删除；`merge_into_client_apk.py` 还把 `MAIN/LAUNCHER` intent-filter 从 `AskPermissionActivity2` 移到 Unity 的 `MainActivity`，启动直接进游戏，不再弹权限页（`AskPermissionActivity2` 保留为无入口死组件）。
     - 保留 8 项：`INTERNET`（本机 127.0.0.1 回环服务端）、`ACCESS_NETWORK_STATE`/`ACCESS_WIFI_STATE`（启动网络状态检测）、`WAKE_LOCK`、`FOREGROUND_SERVICE`/`FOREGROUND_SERVICE_SPECIAL_USE`（`:offline` 前台服务）、`POST_NOTIFICATIONS`（更新通知）、`REQUEST_INSTALL_PACKAGES`（APK 增量更新安装）。
   - 依据：SDK 里 `getDeviceId`/`getLine1Number`/wifi 等都有 try/catch；账号/蓝牙/NFC 没有任何业务调用；离线版只写应用专属目录 `Android/data/com.bilibili.xzgj.offline/files`（API 19+ 免存储权限）；语音聊天只在 `Game.Talk` 用到且离线不用。
   - 验证：`work/test-perms-vc335.apk`（基于当时工作区产物）`aapt2 dump permissions` 只剩上述 8 项、`launchable-activity` 为 `MainActivity`、`apksigner verify` 通过；**未上模拟器/真机复测**。

## 已知限制 / 待验证

- **真机 Android 16 未复测**（用户要求只在模拟器操作、不动手机）：原生输入对话框、120 秒登录提示、改包名后的安装共存，目前只在模拟器（Android 9 x86_64）验证过；真机上原生 AlertDialog 弹输入法属系统标准控件，风险低但未实测。2026-12-26 的冷启动登录预热同样只在模拟器验证，真机耗时应更短（模拟器是虚拟化 CPU，且真机多核时后台预热不和 Unity 启动抢核）。
- 全新安装首启已在模拟器 `pm clear` 下复测通过（90s 等待、patchroot 释放、资源更新、协议、公告、登录页全流程）。
- 仅 x86/x86_64 模拟器验证过；ARM 真机未测（APK 只带 armeabi-v7a、x86，理论上 32 位 ARM 真机可装可跑）。
- `adb install -r` 升级需要 ~1.5 GB 额外峰值空间（模拟器 /data 不够会 `INSTALL_FAILED_INSUFFICIENT_STORAGE`），先 `uninstall` 再装。
- 首次资源更新 110 MB（138 包，1~2 分钟）与开头一次性弹窗仍是官服客户端自身流程——「下载更新资源 xx%」不是联网更新，是客户端向本机 `127.0.0.1:8090/patch/` 拉补丁清单、把 APK 里内嵌的 patchroot 释放到 App 数据目录；只在新装/清数据后第一次启动出现，之后不再出现。
- 新手活动海报的 X 按钮在当前客户端上点了没反应（`UIPlayTween` 的 `_btnClickable` 依赖 tween 回调，未修）；按右上角红色「返回」可以关掉它。
- 旧的分体双包/隐形壳脚本与描述已废弃，仅 `scripts/build_server_apk.ps1`、`patch_manifest_sdk.py` 仍在构建链里被引用。
- `scripts/prune_patchroot.py` 默认 `--client-apk` 指向已删除的旧分体 Client APK，需显式传 `--client-apk work\client\client.apk`。
- 存档导出文件放在应用外部文件目录 `Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/`：Android 11+ 的第三方文件管理器看不到 `Android/data`，请用 `adb pull /sdcard/Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/` 拷出、`adb push` 拷入后用游戏内「导入存档」；导入取该目录最新修改的 `.json`，多份文件时请只保留要导入的那份或先删掉更新的。