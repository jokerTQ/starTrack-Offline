# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **APK 离线单机版**：手机上装两个 APK，不依赖 PC / 云端 / adb / root，服务端跑在手机本地进程里，客户端自动连 `127.0.0.1`。

## 交付物（`dist/`，由 `scripts/` 里的脚本构建，不入 git）

| 文件 | 大小 | 说明 |
| --- | --- | --- |
| `StarTrack-Offline-Server-1.2.8.apk` | ≈ 1.40 GB | 服务端宿主（`com.startrack.offline.server`）+ **内嵌 3774 个 patchroot 资源文件**（1.4 GB）。首次启动自动释放到应用外部 files 目录（模拟器实测 14.7 秒）。带前台 Service + 常驻通知保活。 |
| `StarTrack-Offline-Client-1.2.8.apk` | ≈ 1.06 GB | 官方 1.2.8 客户端重打包：`GameStartInfo` 默认写 `--web http://127.0.0.1:8090 --server StarTrack`；启动时自动 `startForegroundService` 拉起服务端 App 的前台 Service 并等 8090 端口就绪（≤10s）；targetSdk 28 + `usesCleartextTraffic`。 |
| `StarTrack-Offline-1.2.8.apk`（`-SingleFile`，实验性，未验证） | ≈ 2.46 GB | 上两者合体的单文件包（内嵌 `assets/client.apk`）。**在 32 位 Android 上装不了**，见下「2GB 限制」。 |

**手机上的使用步骤**（无需 adb / root）：

1. 安装 `StarTrack-Offline-Server-1.2.8.apk`（系统会提示允许安装未知应用）。
2. 打开桌面上的「StarTrack 离线版」→ 首次启动自动释放资源（进度显示在页面上，约 15 秒~1 分钟），页面上有「下一步」指引。
3. 安装 `StarTrack-Offline-Client-1.2.8.apk`（用文件管理器点开即可；装好后服务端页面会出现「启动游戏」按钮）。
4. 之后每次：点「启动游戏」，或者**直接点桌面上的游戏图标**（客户端会自动拉起离线服务端）。
   首次进游戏会有系统权限弹窗（5 个）、开头动画询问、用户协议、公告板、更新确认等一次性弹窗，按提示点即可。

> 客户端启动时若已装离线服务端，会自动拉起并等端口就绪（最多 10 秒）；若此时服务端 App 正在被系统升级/异常崩溃，10 秒后客户端仍会照常尝试连接，偶发「获取服务器列表失败」点「确定」重试即可。

## 架构

```
┌────────────────────────── Android 手机 ──────────────────────────┐
│                                                                  │
│  com.startrack.offline.server (StarTrack.OfflineHost, net8.0-android)
│    ├─ MainActivity  状态页：服务状态 / 资源释放进度 / 启动游戏 /（单文件包）安装客户端
│    └─ OfflineService 前台 Service（foregroundServiceType=specialUse）
│         • HTTP 127.0.0.1:8090  → WebApi 101/103/105… + /patch/* + /pandora/*
│         • Gate TCP 127.0.0.1:9400 → 原 GateService（登录、RpcRouter）
│         • SQLite 存档 {FilesDir}/startrack.db
│         • 资源树：APK assets/patchroot/** 首次启动释放到
│           {externalFilesDir}/patchroot/assets（回退 {FilesDir}/patchroot/assets）
│                                                                  │
│  com.bilibili.xzgj（重打的 1.2.8 客户端 APK，Unity 4.7 / Mono net35）
│    ├─ GameStartInfo.ParseServerParameter() 默认写 --web http://127.0.0.1:8090 --server StarTrack
│    └─ GameStartInfo.TryStartLocalServer() 启动时 startForegroundService(com.startrack.offline.server.OfflineService)
│           │  每次启动都拉起；再轮询 127.0.0.1:8090 直到端口通（≤10s）
│           └─ HTTP 8090 ──┐      ┌── TCP 9400
│                          ▼      ▼
│                  [ com.startrack.offline.server ]
└──────────────────────────────────────────────────────────────────┘
```

核心思路：**服务端代码原样编译，不动一行逻辑**。

- `src/server/src/` — 主仓库 `starTrack` 在 `ac92ed6` 时的 `server/src` 快照（`StarTrack.Server` + `StarTrack.Proto`，共 244 文件）。见 `src/server/SNAPSHOT.txt`。
- `src/offline/StarTrack.OfflineCore/` — `net8.0` 类库，用 `<Compile Include>` 把快照源码编进来，**只排除** ASP.NET Kestrel 宿主相关文件（`Program.cs`、`WebApiEndpoints.cs`、`Patch/PatchEndpoints.cs`、`Pandora/PandoraEndpoints.cs`、`Tool/**`）。`Compat/` 补了 `global using` 与 `PatchOptions`/`PatchFiles` 两个被排除文件里定义过的类型。游戏数据 JSON 以嵌入资源打包。
- `src/offline/StarTrack.OfflineHost/` — `net8.0-android` 宿主 App（`com.startrack.offline.server`）：
  - `MainActivity.cs`：状态页（每秒刷新 `OfflineService.State` + `Runtime.Describe()`），`启动游戏` 按钮（客户端已装才显示），`安装游戏客户端` 按钮（仅单文件整合包内嵌 `assets/client.apk` 时显示，走 `PackageInstaller` 会话安装）。
  - `OfflineService.cs`：前台 Service（`Name = "com.startrack.offline.server.OfflineService"`，固定 Java 类名供客户端显式 Intent 拉起），通知渠道 `startrack_offline`、`START_STICKY`、PARTIAL WakeLock；首次 `OnStartCommand` 起后台线程跑 `OfflineServerRuntime`。
  - `OfflineServerRuntime.cs`：构造与服务端 `Program.cs` 相同的配置（`WebApi:Url=http://127.0.0.1:8090`、`ServerName=StarTrack`、`ServePatches=true`、`Version=1.2.8`、`Gate:Bind=127.0.0.1`、`Gate:Port=9400`、`Saves:Provider=sqlite` 等）与静态 overlay 挂接（`{FilesDir}/data/*.json` 存在才生效）。`ResolvePatchRoot`：外部 `{externalFilesDir}/patchroot/assets`（有 `holder/holderVersion.txt` 即认）→ `{FilesDir}/patchroot/assets` → APK 内 `assets/patchroot` 首启释放（先解到 `patchroot.tmp` 再整体改名，带 `.complete` 标记）。
  - `LocalHttpServer.cs`：极简 loopback HTTP 监听（替代 Kestrel）。`/__health`；`/patch/<bundle>` 文件流（支持 Range，校验 `_patchRoot` 前缀防穿越）；`/pandora/<doc>`；其余交给原 `WebApiHandler.Handle`。支持 urlencoded 与 multipart/form-data（`WWWForm`）。
  - `FileLoggerProvider.cs`：日志写 `{FilesDir}/logs/server.log`，logcat tag `StartTrackOffline`。
  - `AssemblyInfo.cs`：权限 `INTERNET`、`WAKE_LOCK`、`FOREGROUND_SERVICE`、`FOREGROUND_SERVICE_SPECIAL_USE`、`POST_NOTIFICATIONS`、`REQUEST_INSTALL_PACKAGES`。
- `src/client/Assembly-CSharp/` — 官方 APK 反编译出的客户端源码（4620 文件），在本仓库只改了 `Game.Common/GameStartInfo.cs`：
  - 常量 `OFFLINE_SERVER_PACKAGE` / `OFFLINE_SERVER_SERVICE` / `OFFLINE_DEFAULT_WEB`；
  - 无 `UrlParameter` 文件时默认写 `--web http://127.0.0.1:8090 --server StarTrack`（文件已存在则仍以文件为准，可换服）；
  - `ParseServerParameter()` 开头调用 `TryStartLocalServer()`：显式 Intent `setClassName("com.startrack.offline.server", "com.startrack.offline.server.OfflineService")` → API26+ `startForegroundService` / 否则 `startService` → `TcpClient` 轮询 `127.0.0.1:8090` 直到连通（≤10s）。不做跨包查询（Android 11+ 包可见性）。
- `src/client/keys/startrack.keystore` — 自签 key（storepass/keypass/alias 均为 `startrack`），与主仓库 `starTrack/work/repack/client/startrack.keystore` 同一把，重打包才能 `adb install -r` 覆盖旧客户端。
- `scripts/build_client_apk.ps1`、`scripts/build_server_apk.ps1`、`scripts/patch_manifest_sdk.py` — 一键构建（见下）。

## 构建

前置（本机已具备）：

- .NET SDK 8.0 + `android` workload（34.0.154 / 8.0.100）。
- Android SDK：`E:\android-sdk`（`platforms;android-34`、`build-tools;34.0.0`）。
- JDK 21（`D:\devTools\jdk-21`）；7-Zip（`C:\Program Files\7-Zip\7z.exe`）；python。
- 主仓库 `starTrack` 在 `E:\workbuddyWorkspace_master\starTrack`（官方 APK `raw\yxcsxzgj_1.2.8_20200423.apk`、`work\patchroot\assets`）。

```powershell
# 1) 客户端重打包（解引用 DLL → dotnet build → 7z 替换 DLL/Manifest → zipalign → apksigner）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_client_apk.ps1
#    产物 work\client\client.apk

# 2) 服务端 APK + 分体包输出到 dist/（默认不内嵌客户端；EmbedClientApk=false）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1
#    产物 dist\StarTrack-Offline-Server-1.2.8.apk + dist\StarTrack-Offline-Client-1.2.8.apk

# 可选：单文件整合包（>2GB，仅 64 位设备实验用，未验证）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1 -SingleFile
```

> ⚠️ 必须用 **Release** 打 APK。Debug 默认 Fast Deployment（程序集不塞进 APK），装上会报 `No assemblies found in .../.__override__` 直接崩。
> Release 下必须 `PublishTrimmed=false` + `AndroidLinkMode=None` + `RunAOTCompilation=false`：服务端大量用反射版 `System.Text.Json`，trim/AOT 会破坏元数据。
> APK 内 `assets/patchroot/**` 与 `assets/client.apk` 都是 **stored（不压缩）**：安装/释放都只是原样拷贝，不会二次解压 1.4 GB。

### 为什么是「两个 APK」而不是一个（2GB 限制）

- 合体单文件 = 宿主 41 MB + patchroot 1.4 GB + client.apk 1.06 GB ≈ **2.46 GB**。
- 在 Android 9 x86（32 位）模拟器上 `adb install` 报 `INSTALL_PARSE_FAILED_NOT_APK`，logcat：
  `E/ziparchive( 1879): Zip: failed to read at offset 2577920035` → `Failed to open APK ... I/O error`。
  偏移量 2577920035 > 2³¹，32 位 Android 的 zip 读取把 `off_t` 截断了 —— **>2GB 的 APK 在 32 位系统上读不了**（而这个游戏客户端本身只有 armeabi-v7a / x86 32 位 ABI，目标设备里 32 位系统并不少见）。
- 分体后服务端包 1.40 GB、客户端包 1.06 GB，都在 2GB 以内；`MainActivity` 在未内嵌客户端时显示文字指引；两个包都装好后体验与单文件一致（客户端还会自动拉起服务端）。
- `-p:EmbedClientApk=true`（`-SingleFile`）的整合逻辑保留在 csproj 里，64 位真机上有机会能装，但**尚未验证**。

## 模拟器验证记录（2026-12-25，Android 9 x86 模拟器，全程未用 adb 改 UrlParameter / 未 push 资源）

环境：AVD `startrack`（`D:\Android\avd`），`adb` = `D:\Android\sdk\platform-tools\adb.exe`，分辨率 1280×720 横屏。

```powershell
adb install -r dist\StarTrack-Offline-Server-1.2.8.apk      # 38s
adb shell am start -n com.startrack.offline.server/com.startrack.offline.server.MainActivity
# …… 首启释放 3774 文件 14.7s，状态页显示「服务：运行中 HTTP 127.0.0.1:8090 / Gate 127.0.0.1:9400」
adb install -r dist\StarTrack-Offline-Client-1.2.8.apk      # 33s（客户端数据目录全新，无 UrlParameter）
# 状态页出现「启动游戏」按钮 → 点击（或直接点桌面游戏图标）
```

实测链路：

1. 服务端安装 38 秒成功；启动 MainActivity → 前台 Service（`isForeground=true foregroundId=1001`）→ 首启释放 `assets/patchroot/**` 到 `/storage/emulated/0/Android/data/com.startrack.offline.server/files/patchroot/assets`（3774 文件，14.7 秒）→ `server.log`：`patchroot released: 3774 files in 14.7s`、`gate listening on 127.0.0.1:9400`、`http listening on 127.0.0.1:8090`、`offline server ready`。状态页显示「服务：运行中 / HTTP 127.0.0.1:8090 / Gate 127.0.0.1:9400 / 资源 …/patchroot/assets」。
2. 客户端安装 33 秒（`versionName=1.2.8 versionCode=322 targetSdk=28`）。确认 `/storage/emulated/0/Android/data/com.bilibili.xzgj/` 不存在（无任何手工配置）。
3. 点状态页「启动游戏」→ 客户端启动，**自动写入** `UrlParameter` = `--web http://127.0.0.1:8090 --server StarTrack`（服务端日志出现 `web api 103` / `web api 105`）。
4. 一次性弹窗依次通过：系统权限（5 个）→ 是否播放开头动画（略过）→ 更新确认「此次下载资源容量为 110 MB」（确定）→ 从本地 `/patch` 下载到 100% → 用户协议（接受）→ 公告「无资料」（关闭）→ 登录页（游戏服务器 `StarTrack`）。
5. 输入 `test_61` / `titan` → 登入 → 服务端日志 `saved progress for test_61`、PlayerSession/PlayerAchievement/… 一系列 RPC → `MainSceneSwitcher:SwitchComplete: exploration`（开场剧情「七耀历204年某月…」）→ 略过剧情（确定）→ `SubSceneSwitcher::SwitchComplete: battle`（教学 1/4）。
6. 战斗：略过教学 → 点「战技」→ 选「雷光击」→ 确认 → 点「确定」→ 服务端日志 `battle: battle attack attackers=[2] targets=[4] skill=6051 point={"x":8,"y":10}`。
7. **冷启动路径**：`am force-stop` 客户端与服务端两个 App（`ps` 确认无进程）→ 从桌面启动游戏（`monkey -p com.bilibili.xzgj`）→ 服务端进程被客户端自动拉起、前台 Service `isForeground=true`，`server.log` 出现新的 `offline server ready` → 客户端到达登录页（`SwitchComplete: login`）。
   - 第一次实测时客户端首个请求早于服务端监听（.NET 运行时启动要 ~4 秒），弹了「获取服务器列表失败，请检查网络状态后再重试」。随后在 `TryStartLocalServer` 加了「拉起后轮询 127.0.0.1:8090 直到连通（≤10s）」并重打客户端；复测日志：`23:50:39.361 offline server ready` → `23:50:39.654 web api 103` → `23:50:39.990 web api 105` → `SwitchComplete: login`，一次通过。

**结论：装两个 APK（无需 adb/root/PC）→ 首启自动释放资源 → 启动游戏 / 点桌面图标 → 自动连本地服务端 → 登录 → 剧情 → 战斗，完整链路在模拟器上跑通。**

已知限制：

- 仅 x86 模拟器验证过；真机（arm / arm64）未验证。服务端宿主 APK 同时打包了 `android-arm;android-arm64;android-x86;android-x64`，客户端只支持 armeabi-v7a / x86。
- 设备剩余空间需求：服务端 APK 安装 1.4 GB + 首启释放 1.4 GB + 客户端 APK 1.06 GB + 客户端下载资源 ~0.4 GB ≈ **4.5 GB+**。
- 首次进入游戏的一次性弹窗（权限 5 个、开场动画、协议、公告、更新确认）需要手点，未做预置跳过。
- 模拟器为 Android 9（API 28）；Android 10+ 的分区存储、Android 13+ 通知权限（已在代码里运行时请求）等未实测。

## 目录

```
src/server/                  服务端源码快照（ac92ed6）
src/offline/StarTrack.OfflineCore/   net8.0 核心库（编译服务端快照，排除 Kestrel 宿主）
src/offline/StarTrack.OfflineHost/   net8.0-android 宿主 App（MainActivity / OfflineService / …）
src/client/Assembly-CSharp/  客户端反编译源码（只改 GameStartInfo.cs）
src/client/keys/             重打包用自签 keystore
scripts/                     构建脚本
dist/                        构建产物（gitignore）
work/                        本地暂存（patchroot、client.apk、截图、log；gitignore）
extract/                     从官方 APK 解出的编译引用 DLL（gitignore，脚本自动生成）
```

## 踩过的坑

- **>2GB APK 在 32 位 Android 上装不了**（zip 读取偏移溢出），见上；分体包绕开。
- **Debug APK 不能直接装**：Fast Deployment 会导致 `No assemblies found in .../.__override__`；必须 Release。
- **`[Service(Name=...)]` 要写死 Java 类名**：.NET Android 默认生成 `crc<哈希>.OfflineService`，哈希随代码变；固定成 `com.startrack.offline.server.OfflineService` 后客户端 `setClassName` 才稳定。
- **`OperatingSystem.IsAndroidXXOrGreater` 不存在**（用 `IsAndroidVersionAtLeast(n)`）；`Assets.Open(path, Access.Stream)` 无此重载（用单参 `Open`）。
- **`adb root` 会清掉 `adb forward`**。
- **服务端日志**：设备 `/data/user/0/com.startrack.offline.server/files/logs/server.log`（需 `adb root`）；客户端 Unity 日志 `adb logcat -v brief --pid=<pid>`，场景标志 `SwitchComplete: exploration` / `SubSceneSwitcher::SwitchComplete: battle`。
- **模拟器安装 >2GB 包失败会留下系统进程占用的已删除大文件**：`/data` 空间不会立即归还，`adb reboot` 才释放（`ls -l /proc/*/fd | grep deleted` 可见）。
- **原 `work/play.sh` 时代的手工步骤已废弃**（adb push patchroot、改 UrlParameter 文件都不再需要；`externalFilesDir` 里若残留旧 `patchroot/assets` 仍会被优先识别复用）。
- **冷启动竞态**：客户端比服务端 .NET 运行时先起来 → 首个请求落空；已在客户端加端口轮询（见上）。
- **`getPackageInfo(pkg, 0)` 在 Android 11+ 查不到别的包（包可见性）**：客户端 `TryStartLocalServer` **不做**存在性查询——直接 `startService`（目标未安装时只是静默失败，不抛异常），再轮询端口 ≤10s 后照常继续。服务端 App 的 `AndroidManifest.xml` 里声明了 `<queries><package android:name="com.bilibili.xzgj"/></queries>`，这样 Android 11+ 上 `GetLaunchIntentForPackage` 才能看到游戏客户端是否已安装。**Android 11+ 未实测**。
- **`<queries>` 已进服务端清单**：`aapt2 dump xmltree` 可见 `E: queries` + `package com.bilibili.xzgj`（见「验证记录」）。