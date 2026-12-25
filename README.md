# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **APK 离线单机版**：只要一个 APK，桌面图标和名字就是官方游戏本体，**点开直接进游戏**，不依赖 PC / 云端 / adb / root。

## 交付物（`dist/`，由 `scripts/` 里的脚本构建，不入 git）

| 文件 | 大小 | 说明 |
| --- | --- | --- |
| `StarTrack-Offline-1.2.8.apk` | ≈ 1.46 GB | **唯一需要的文件**。单文件整合包 = 离线服务引擎（隐藏，41 MB）+ 精简 patchroot 资源（356 MB）+ 重打包的官方客户端（`assets/client.apk`，1.06 GB）。 |

**手机上怎么用**（首次 3 步，之后点开即玩）：

1. 安装这个 APK（名字/图标：英雄传说：星之轨迹）。
2. 首次点桌面图标：跳到系统「安装未知应用」页 → 打开「允许来自此来源的应用」开关 → 返回 → 再点一次图标。
3. 系统弹「要安装此应用吗？」→ 点「安装」→ 自动进入游戏（开头仍会看到官服固有的一次性弹窗：5 个权限、开头动画询问、110 MB 更新确认、用户协议、公告）。

装完游戏后，外壳的图标会自动隐藏，桌面上只剩下真正的游戏图标；之后每次点游戏图标直接进游戏（游戏会自动把隐藏的离线服务引擎拉起来）。
首次进游戏时会从本机 `/patch` 下载 110 MB 资源更新（138 个资源包，1~2 分钟），这是官服客户端自身的资源校验流程，之后不再重复下载。

> 为什么首次需要点一次系统「安装」：Android 一个 APK 只能有一个包名，游戏客户端（`com.bilibili.xzgj`，1.06 GB Unity 包，只能做壳/被装）与离线服务端（.NET 8 进程）无法共存于同一包名，所以离线服务引擎作为「隐藏的辅助应用」随同一个 APK 带进来，由系统 PackageInstaller 装上，之后完全隐形（无图标、无界面，只有一个低优先级常驻通知「星之轨迹 · 本地服务运行中」）。
> Android 8+ 安装第二个应用必须由用户打开一次「安装未知应用」开关并在系统弹窗点一次「安装」，绕不过去。

## 架构

```
┌────────────────────────── Android 手机 ──────────────────────────┐
│                                                                  │
│  ★ 桌面图标（首次）：com.startrack.offline.server/.LauncherAlias  │
│     图标/名称 = 官方游戏；MainActivity 无界面（透明主题）路由：    │
│       已装游戏 → 直接拉起游戏并隐藏此图标                        │
│       首次 → 申请包安装会话 → 转发系统确认弹窗 → 装完自动进游戏   │
│                                                                  │
│  com.startrack.offline.server (StarTrack.OfflineHost, net8.0-android)
│    ├─ MainActivity   无界面路由器（无布局、无状态页）
│    └─ OfflineService 前台 Service（foregroundServiceType=specialUse，低优先级通知「星之轨迹」）
│         • HTTP 127.0.0.1:8090  → WebApi 101/103/105… + /patch/* + /pandora/*
│         • Gate TCP 127.0.0.1:9400 → 原 GateService（登录、RpcRouter）
│         • SQLite 存档 {FilesDir}/startrack.db
│         • 资源树：APK assets/patchroot/** 首启释放到
│           {externalFilesDir}/patchroot/assets（343 文件 / 356 MB，约 4~20 秒）
│                                                                  │
│  com.bilibili.xzgj（重打的 1.2.8 客户端 APK，Unity 4.7 / Mono net35）
│    ├─ GameStartInfo.ParseServerParameter() 默认写 --web http://127.0.0.1:8090 --server StarTrack
│    └─ GameStartInfo.TryStartLocalServer() 启动时 startForegroundService(com.startrack.offline.server.OfflineService)
│          每次启动都拉起；再轮询 127.0.0.1:8090 直到端口通（≤10s）
└──────────────────────────────────────────────────────────────────┘
```

### 体积账（为什么是 1.46 GB，不是 2.46 GB）

- 宿主程序本体只有 **~41 MB**（.NET 8 Android 运行时 + 原样编译的服务端代码，含 arm/arm64/x86/x64 四种 ABI）。
- 客户端 APK **1.06 GB** 里本来就自带完整的 `assets/` 初始资源（`art` 456 MB、`ngui` 248 MB、`audio` 149 MB、`opening` 135 MB、`design` 6 MB、`data` 8 MB）。
- 服务端 patchroot 原树 3774 文件 / 1356 MB 与客户端 APK 的 `assets/` **同构**：其中 **3431 个文件 / 999.5 MB 与客户端 APK 内置文件逐字节相同（CRC32 一致）**，全新客户端根本不会来下载（实测全新安装只下载 110 MB / 138 个包）。所以 `scripts/prune_patchroot.py` 把重复部分剔掉，只留客户端 APK 里没有的 343 个文件 / 356 MB（design 139 MB、ngui 86 MB、art 80 MB、audio 48 MB、data 3 MB、holder 清单 0.1 MB）。
- 结果：41 + 356 + 1061 ≈ **1,458 MB**，已小于 2 GB，32 位 Android 也能安装（旧版 2.46 GB 包在 32 位系统上因 zip 偏移溢出装不上，现在这个问题不存在了）。
- patchroot 资源本身是 LZ4/媒体编码，zlib 压缩比 ≈100%，压缩没用，只能靠去重。

### 源码要点

- `src/server/src/` — 主仓库 `starTrack` 在 `ac92ed6` 时的 `server/src` 快照（`StarTrack.Server` + `StarTrack.Proto`，共 244 文件）。见 `src/server/SNAPSHOT.txt`。
- `src/offline/StarTrack.OfflineCore/` — `net8.0` 类库，用 `<Compile Include>` 把快照源码编进来，**只排除** ASP.NET Kestrel 宿主相关文件（`Program.cs`、`WebApiEndpoints.cs`、`Patch/PatchEndpoints.cs`、`Pandora/PandoraEndpoints.cs`、`Tool/**`）。`Compat/` 补了 `global using` 与 `PatchOptions`/`PatchFiles` 两个被排除文件里定义过的类型。游戏数据 JSON 以嵌入资源打包。
- `src/offline/StarTrack.OfflineHost/` — `net8.0-android` 宿主 App（`com.startrack.offline.server`）：
  - `AndroidManifest.xml`：`<application android:label="英雄传说：星之轨迹" android:icon="@drawable/appicon">` + `activity-alias LauncherAlias`（桌面入口，指向 `MainActivity`，`exported=true`）；`<queries><package android:name="com.bilibili.xzgj"/></queries>`（Android 11+ 包可见性，`GetLaunchIntentForPackage` 要用）。
  - `Resources/drawable/appicon.png`：官方客户端 APK 的 `app_icon.png`（xxxhdpi）。
  - `MainActivity.cs`：**无界面**路由器（`Theme.Translucent.NoTitleBar`，无任何 View）。`OnCreate` → 启动 `OfflineService` → `Route()`：
    - 客户端已装（`GetLaunchIntentForPackage("com.bilibili.xzgj") != null`）→ `HideLauncherIcon()`（`SetComponentEnabledSetting(LauncherAlias, Disabled, DontKillApp)`）→ 拉起客户端 → `Finish()`；
    - 首次：无内嵌客户端则 Toast 提示；Android 8+ 未授权「安装未知应用」→ Toast + 跳 `ACTION_MANAGE_UNKNOWN_APP_SOURCES`；否则把 `assets/client.apk` 写入 `PackageInstaller` 会话并 `Commit`，结果广播 `com.startrack.offline.INSTALL_RESULT`（`InstallResultReceiver`，动态注册）。收到 `STATUS_PENDING_USER_ACTION(-1)` 时把 `EXTRA_INTENT` 里的系统确认界面 `StartActivity`（**关键**：不转发的话系统安装弹窗不会出现）；收到 `STATUS_SUCCESS` → 隐藏自己图标 → 拉起客户端 → `Finish()`；失败 Toast 后 `Finish()`。
  - `OfflineService.cs`：前台 Service（`Name = "com.startrack.offline.server.OfflineService"`，固定 Java 类名供客户端显式 Intent 拉起；`Exported=true`），通知渠道 `startrack_offline`（Low）、标题「星之轨迹」、`START_STICKY`、PARTIAL WakeLock；首次 `OnStartCommand` 起后台线程跑 `OfflineServerRuntime`。
  - `OfflineServerRuntime.cs`：构造与服务端 `Program.cs` 相同的配置（`WebApi:Url=http://127.0.0.1:8090`、`ServerName=StarTrack`、`ServePatches=true`、`Version=1.2.8`、`Gate:Bind=127.0.0.1`、`Gate:Port=9400`、`Saves:Provider=sqlite` 等）与静态 overlay 挂接（`{FilesDir}/data/*.json` 存在才生效）。`ResolvePatchRoot`：外部 `{externalFilesDir}/patchroot/assets`（有 `holder/holderVersion.txt` 即认）→ `{FilesDir}/patchroot/assets` → APK 内 `assets/patchroot` 首启释放（先解到 `patchroot.tmp` 再整体改名，带 `.complete` 标记）。
  - `LocalHttpServer.cs`：极简 loopback HTTP 监听（替代 Kestrel）。`/__health`；`/patch/<bundle>` 文件流（支持 Range，校验 `_patchRoot` 前缀防穿越；缺文件记 `patch bundle missing` 警告并回 404）；`/pandora/<doc>`；其余交给原 `WebApiHandler.Handle`。支持 urlencoded 与 multipart/form-data。
  - `FileLoggerProvider.cs`：日志写 `{FilesDir}/logs/server.log`，logcat tag `StartTrackOffline`。
  - `AssemblyInfo.cs`：权限 `INTERNET`、`WAKE_LOCK`、`FOREGROUND_SERVICE`、`FOREGROUND_SERVICE_SPECIAL_USE`、`POST_NOTIFICATIONS`、`REQUEST_INSTALL_PACKAGES`。
- `src/client/Assembly-CSharp/` — 官方 APK 反编译出的客户端源码（4620 文件），在本仓库只改了 `Game.Common/GameStartInfo.cs`：
  - 常量 `OFFLINE_SERVER_PACKAGE` / `OFFLINE_SERVER_SERVICE` / `OFFLINE_DEFAULT_WEB`；
  - 无 `UrlParameter` 文件时默认写 `--web http://127.0.0.1:8090 --server StarTrack`（文件已存在则仍以文件为准，可换服）；
  - `ParseServerParameter()` 开头调用 `TryStartLocalServer()`：显式 Intent `setClassName("com.startrack.offline.server", "com.startrack.offline.server.OfflineService")` → API26+ `startForegroundService` / 否则 `startService` → `TcpClient` 轮询 `127.0.0.1:8090` 直到连通（≤10s）。不做跨包查询（Android 11+ 包可见性）。
- `src/client/keys/startrack.keystore` — 自签 key（storepass/keypass/alias 均为 `startrack`），与主仓库 `starTrack/work/repack/client/startrack.keystore` 同一把，重打包才能 `adb install -r` 覆盖旧客户端。
- `scripts/prune_patchroot.py`、`scripts/build_client_apk.ps1`、`scripts/build_server_apk.ps1`、`scripts/patch_manifest_sdk.py` — 一键构建（见下）。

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

# 2) 精简 patchroot：剔掉与客户端 APK 内置 assets 逐字节相同的文件（3774 → 343 文件，1356 → 356 MB）
python scripts\prune_patchroot.py
#    产物 work\patchroot-lite\assets

# 3) 单文件整合包（默认形态）→ dist\StarTrack-Offline-1.2.8.apk（约 1.46 GB）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1
#    脚本会自动优先用 work\patchroot-lite\assets；想用完整树：-PatchRootDir work\patchroot\assets
#    仍要分体双包（旧形态）：-SplitPackages
```

> ⚠️ 必须用 **Release** 打 APK。Debug 默认 Fast Deployment（程序集不塞进 APK），装上会报 `No assemblies found in .../.__override__` 直接崩。
> Release 下必须 `PublishTrimmed=false` + `AndroidLinkMode=None` + `RunAOTCompilation=false`：服务端大量用反射版 `System.Text.Json`，trim/AOT 会破坏元数据。
> APK 内 `assets/patchroot/**` 与 `assets/client.apk` 都是 **stored（不压缩）**：安装/释放都只是原样拷贝。
> 图标不能写成 `<ApplicationIcon>`（会触发 csc 的 /win32icon 报 `CS7065`）：用 `Resources\drawable\appicon.png` + `<AndroidResource Include>` + manifest `android:icon="@drawable/appicon"`。

## 验证记录（2026-12-25，Android 9 模拟器，均为全新安装）

### 64 位 x86_64 模拟器（`startrack64`）— 最终形态 `dist\StarTrack-Offline-1.2.8.apk`（1,458 MB，sha256 `D5387D87…9290F`）

1. `adb install` 成功（52s）；`cmd package resolve-activity ... LAUNCHER` → `com.startrack.offline.server/.LauncherAlias`；图标/名称 = 官方（`application-label:'英雄传说：星之轨迹'`, `icon:'res/drawable/appicon.png'`）。
2. **首次点图标**（`monkey -p com.startrack.offline.server -c LAUNCHER`）→ 无任何界面，直接跳到系统「Install unknown apps → 英雄传说：星之轨迹」，同时 Toast 提示；此时后台 Service 已启动：`patchroot released: 343 files in 3.7s` → `gate listening on 127.0.0.1:9400` → `http listening on 127.0.0.1:8090` → `offline server ready`。
3. 打开开关（`REQUEST_INSTALL_PACKAGES: allow`）→ 返回 → **再点图标** → 自动写入 1.06 GB 客户端到安装会话 → 系统弹「Do you want to install this application? → INSTALL」→ 点 INSTALL → 约 60s 装完 → **自动拉起游戏**（`GrantPermissionsActivity` 1 of 5）。
4. 按提示过完：5 个权限 Allow → 开头动画「略过」→「此次下载资源容量为 110 MB」确定 → 更新资源 0→100%（138/138）→ 用户协议「接受」→ 公告「无资料」关闭 → 登录页（游戏服务器 StarTrack）。
5. 输入 `test_61` / `titan` 登入 → `saved progress for test_61` → 载入 → 进入游戏。**服务端日志 `patch bundle missing` 计数 = 0**（精简 patchroot 不缺任何被请求的 bundle）。
6. 装完后 `dumpsys package com.startrack.offline.server` 的 `disabledComponents` 含 `com.startrack.offline.server.LauncherAlias`，`resolve-activity ... LAUNCHER com.startrack.offline.server` → `No activity found` → **外壳图标已隐藏，桌面只剩真正的游戏图标**。
7. **冷启动**：`am force-stop` 两个进程 → 只点游戏图标（`monkey -p com.bilibili.xzgj`）→ 客户端自动拉起隐藏服务（`offline server ready` → `web api 103` → `web api 105`）→ 到达登录页，无「获取服务器列表失败」。
8. 另一次完整对局验证（同一精简资源树）：登录 → 开场剧情略过 → 教学战斗 1/4 → 战技「雷光击」→ 确认/确定 → 服务端日志 `battle: battle attack attackers=[2] targets=[4] skill=6051 point={"x":8,"y":10}`。

### 32 位 x86 模拟器（`startrack`）— 额外验证

- `adb install` 1.46 GB 单文件 APK **成功**（88s，旧版 2.46 GB 包在这台机器上是 `INSTALL_PARSE_FAILED_NOT_APK` / zip 偏移溢出）。
- 点图标 → 后台 Service 正常启动并释放资源：`patchroot released: 343 files in 6.5s`（.NET x86 运行时可用）。
- （32 位整条 UI 流程未重复走到战斗；同款 32 位模拟器在旧分体包上全流程通过，资源/客户端二进制与本次相同。）

### 旧记录（分体双包时代，已废弃）

- 分体双包（Server 1.40 GB + Client 1.06 GB）曾在 32 位模拟器上完整跑通：首启释放 3774 文件 14.7s、自动写 `UrlParameter`、110 MB 下载、登录、剧情、战斗、冷启动。
- 单文件 2.46 GB 版（未裁剪）在 64 位模拟器也能装、能跑，但 32 位装不了（zip 偏移 2577920035 > 2³¹）。

## 已知限制

- 仅 x86 / x86_64 模拟器（Android 9 / API 28）验证过；真机 arm / arm64 未实测（APK 内含 `android-arm;android-arm64;android-x86;android-x64`，客户端只支持 armeabi-v7a / x86）。Android 10+ 分区存储、Android 13+ 通知权限等未实测。
- 首次安装仍需：允许「安装未知应用」→ 系统弹窗点「安装」（Android 规定，无法绕过）。
- 隐藏的辅助应用会有一个低优先级常驻通知「星之轨迹 · 本地服务运行中」（前台 Service 必需）；在系统「设置→应用」里能看到「英雄传说：星之轨迹」两个条目（一个是隐藏外壳 41MB+356MB 资源，一个是游戏本体 1.06GB）。
- 设备剩余空间需求：单 APK 安装 1.46 GB + 首启释放 356 MB + 内嵌客户端安装 1.06 GB + 客户端更新 110 MB ≈ **3 GB+**（比旧版 ~4.5 GB 降了）。
- 首次进游戏的一次性弹窗（权限 5 个、开场动画、协议、公告、更新确认）需要手点，未预置跳过。
- 若外壳 App 被用户在「设置→应用」里清除数据，已释放的 patchroot 会在下次启动时重新释放（7 秒左右）。

## 目录

```
src/server/                  服务端源码快照（ac92ed6）
src/offline/StarTrack.OfflineCore/   net8.0 核心库（编译服务端快照，排除 Kestrel 宿主）
src/offline/StarTrack.OfflineHost/   net8.0-android 宿主 App（无界面 MainActivity / OfflineService / …）
src/client/Assembly-CSharp/  客户端反编译源码（只改 GameStartInfo.cs）
src/client/keys/             重打包用自签 keystore
scripts/                     构建脚本（prune_patchroot.py / build_client_apk.ps1 / build_server_apk.ps1 / patch_manifest_sdk.py）
dist/                        构建产物（gitignore）
work/                        本地暂存（patchroot、patchroot-lite、client.apk、截图、log；gitignore）
extract/                     从官方 APK 解出的编译引用 DLL（gitignore，脚本自动生成）
```

## 踩过的坑

- **>2GB APK 在 32 位 Android 上装不了**（zip 读取偏移溢出）→ 通过精简 patchroot 把单包压到 1.46 GB 根治，不需要分体了。
- **PackageInstaller 用 BroadcastReceiver 收结果时必须转发 `EXTRA_INTENT`**：`STATUS_PENDING_USER_ACTION(-1)` 时系统把安装确认界面放在 extras 里，不 `startActivity` 就永远不弹窗（表现为界面一直「安装状态 -1」）。
- **`activity-alias` 必须在 AndroidManifest 源码里手工添加**（`[Activity]` 特性不支持 alias）；`MainActivity` 设为 `Exported=false`、alias 设 `true` 并带 MAIN/LAUNCHER intent-filter；别名不写 `android:icon` 会继承 application 图标。
- **`ApplicationIcon` 属性会触发 csc /win32icon 报错 CS7065**（图标不是 .ico）；改用 `Resources\drawable\appicon.png` + `<AndroidResource Include="Resources\drawable\appicon.png" />` + manifest `android:icon="@drawable/appicon"`。资源文件必须放在 `Resources\<类型>\` 目录里，直接放 `Resources\` 根会报 `APT2144 invalid file path`，未声明 `AndroidResource` 会报 `APT2260 drawable/appicon not found`。
- `<ApplicationTitle>` 会被源码 `AndroidManifest.xml` 里的 `android:label` 覆盖（以清单为准）。
- `PackageManager.SetComponentEnabledSetting` 的第三个参数枚举名是 `ComponentEnableOption.DontKillApp`（不是 ComponentEnabledSettingFlags）。
- **Debug APK 不能直接装**：Fast Deployment 会导致 `No assemblies found in .../.__override__`；必须 Release。
- **`[Service(Name=...)]` 要写死 Java 类名**：.NET Android 默认生成 `crc<哈希>.OfflineService`，哈希随代码变；固定成 `com.startrack.offline.server.OfflineService` 后客户端 `setClassName` 才稳定。
- **`OperatingSystem.IsAndroidXXOrGreater` 不存在**（用 `IsAndroidVersionAtLeast(n)`）；`Assets.Open(path, Access.Stream)` 无此重载（用单参 `Open`）。
- **`adb root` 会清掉 `adb forward`**。
- **模拟器安装大包失败会留下系统进程占用的已删除大文件 / 残留 PackageInstaller 会话**（`/data/app/vmdl*.tmp`）：`adb root` 后删掉再 `adb uninstall` 重装才能释放空间；`/data` 吃紧时升级安装（`install -r`）需要 ~1.5 GB 额外峰值空间，空间不够会 `INSTALL_FAILED_INSUFFICIENT_STORAGE`，先 `uninstall` 再装。
- **模拟器 `adb shell input text` 与游戏内 Unity 输入框**：焦点在游戏自带输入弹窗时先点输入区域再 `input text`，点 OK/DONE 后回填；若末字符丢失重新打开输入框清空后整串输入。
- **`uiautomator dump` 在有每秒刷新 UI 的页面会失败**（旧状态页已删，不再相关）。
- **客户端权限弹窗**（Android 9 首次）：5 个 `GrantPermissionsActivity`（模拟器竖屏 720×1280 时 ALLOW 在 (546,692)）；之后横屏 1280×720：全屏提示 GOT IT (848,402)、开头动画 略过 (723,465)、更新确认 确定 (640,467)、用户协议 接受 (640,622)、公告 关闭 (640,601)、登录页账号框 (235,557) 密码框 (290,608) 登入 (355,661)。
- **原 `work/play.sh` 时代的手工步骤已废弃**（adb push patchroot、改 UrlParameter 文件都不再需要；`externalFilesDir` 里若残留旧 `patchroot/assets` 仍会被优先识别复用——注意旧完整树 3774 文件会被继续使用，想验证精简树需清数据）。
- **冷启动竞态**：客户端比服务端 .NET 运行时先起来 → 首个请求落空；已在客户端加端口轮询（见上）。
- **`getPackageInfo(pkg, 0)` 在 Android 11+ 查不到别的包（包可见性）**：客户端 `TryStartLocalServer` **不做**存在性查询——直接 `startService`（目标未安装时只是静默失败，不抛异常），再轮询端口 ≤10s 后照常继续。服务端 App 的 `AndroidManifest.xml` 里声明了 `<queries><package android:name="com.bilibili.xzgj"/></queries>`，这样 Android 11+ 上 `GetLaunchIntentForPackage` 才能看到游戏客户端是否已安装。**Android 11+ 未实测**。