# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **APK 离线单机版**（PoC 阶段）。

目标：手机只装 APK，不依赖 PC 或云端，游戏服务端跑在手机本地进程里，客户端连 `127.0.0.1`。

## 架构

```
┌────────────────────────── Android 手机 ──────────────────────────┐
│                                                                  │
│  com.startrack.offline.server (StarTrack.OfflineHost, net8.0-android)
│    └─ 进程内起服务：
│         • HTTP 127.0.0.1:8090  → WebApi 101/103/105… + /patch/* + /pandora/*
│         • Gate TCP 127.0.0.1:9400 → 原 GateService（登录、RpcRouter）
│         • SQLite 存档 {FilesDir}/startrack.db
│         • 资源树 patchroot（1.3 GB，当前 adb push 到外部 files 目录）
│                                                                  │
│  com.bilibili.xzgj（官方 1.2.8 客户端 APK，Unity 4.7 / Mono net35）
│    └─ UrlParameter 改写为 --web http://127.0.0.1:8090 --server StarTrack
│           │                                                     │
│           └─ HTTP 8090 ──┐      ┌── TCP 9400                    │
│                          ▼      ▼                               │
│                  [ com.startrack.offline.server ]               │
└──────────────────────────────────────────────────────────────────┘
```

核心思路：**服务端代码原样编译，不动一行逻辑**。

- `src/server/src/` — 主仓库 `starTrack` 在 `ac92ed6` 时的 `server/src` 快照（`StarTrack.Server` + `StarTrack.Proto`，共 244 文件）。见 `src/server/SNAPSHOT.txt`。
- `src/offline/StarTrack.OfflineCore/` — `net8.0` 类库，用 `<Compile Include>` 直接把上面快照的源码编进来，**只排除** ASP.NET Kestrel 宿主相关文件（`Program.cs`、`WebApiEndpoints.cs`、`Patch/PatchEndpoints.cs`、`Pandora/PandoraEndpoints.cs`、`Tool/**`）。`Compat/` 里补了 `global using` 与 `PatchOptions`/`PatchFiles` 两个被排除文件里定义过的类型。服务端游戏数据 JSON 以嵌入资源打包（`StarTrack.Server.Game.Data.*`）。
- `src/offline/StarTrack.OfflineHost/` — `net8.0-android` 宿主 App（`com.startrack.offline.server`）：
  - `MainActivity.cs`：唯一界面，一个 TextView 显示状态，创建时后台线程启动服务。
  - `OfflineServerRuntime.cs`：构造与服务端 `Program.cs` 相同的配置（`Server:Mode=development`、`WebApi:Url=http://127.0.0.1:8090`、`ServerName=StarTrack`、`ServePatches=true`、`Version=1.2.8`、`Gate:Bind=127.0.0.1`、`Gate:Port=9400`、`Saves:Provider=sqlite` 等），并执行与 `Program.cs` 相同的静态 overlay 挂接（`BattleRosters/DropRates/EndlessTowerTables/DungeonConfig/SocialStore/RaidTables/RaidStore.Configure`，路径全指到 `{FilesDir}/data/*.json`）。overlay 文件不存在时各模块自动回落内嵌表。
  - `LocalHttpServer.cs`：极简 loopback HTTP 监听（替代 Kestrel）。`/__health` 存活探测；`/patch/<bundle>` 文件流（支持 Range，校验 `_patchRoot` 前缀防穿越）；`/pandora/<doc>`；其余全部交给原 `WebApiHandler.Handle`。支持 urlencoded 与 multipart/form-data（`WWWForm`）。
  - `FileLoggerProvider.cs`：日志写 `{FilesDir}/logs/server.log`（logcat 中带 `DOTNET` / `STARTrack` 前缀）。
  - `ResolvePatchRoot`：依次找 `{externalFilesDir}/patchroot/assets`、`{FilesDir}/patchroot/assets`。

## 构建

前置（本机已具备）：

- .NET SDK 8.0 + `android` workload（34.0.154 / 8.0.100）。装 workload 时如需修复 manifest 见 git 历史/本 README 末尾「踩过的坑」。
- Android SDK：`platforms;android-34`、`build-tools;34.0.0`、`platform-tools`、`emulator`、`system-images;android-28;google_apis;x86`。
- JDK 21。

```powershell
$env:ANDROID_HOME = "E:\android-sdk"; $env:ANDROID_SDK_ROOT = "E:\android-sdk"; $env:JAVA_HOME = "D:\devTools\jdk-21"
D:\dotnet\dotnet.exe publish src\offline\StarTrack.OfflineHost\StarTrack.OfflineHost.csproj -c Release -f net8.0-android -p:AndroidSdkDirectory=E:\android-sdk
# 产物：src\offline\StarTrack.OfflineHost\bin\Release\net8.0-android\publish\com.startrack.offline.server-Signed.apk（约 41 MB，含 arm/arm64/x86/x64）
```

> ⚠️ 必须用 **Release** 打 APK。Debug 默认 Fast Deployment（程序集不塞进 APK），装上会报 `No assemblies found in .../.__override__` 直接崩。
> Release 下必须 `PublishTrimmed=false` + `AndroidLinkMode=None` + `RunAOTCompilation=false`：服务端大量使用反射版 `System.Text.Json`，trim/AOT 会破坏元数据（AOT 与不 trim 同时开会 XA1030 直接报错）。

## 当前形态（PoC，仍是双 APK + 手动步骤）

| 组件 | 状态 |
| --- | --- |
| 服务端 APK `com.startrack.offline.server` | ✅ 构建成功，模拟器运行正常 |
| 资源树 patchroot（1.3 GB） | ⚠️ 需 `adb push` 到 `/storage/emulated/0/Android/data/com.startrack.offline.server/files/patchroot/`（尚未内嵌进 APK） |
| 客户端 `com.bilibili.xzgj` | ⚠️ 用官方原包，需把 `/storage/emulated/0/Android/data/com.bilibili.xzgj/files/UrlParameter` 改成 `--web http://127.0.0.1:8090 --server StarTrack`（需 root 或改包预置） |
| 服务端保活 | ❌ 只有 MainActivity，没有前台 Service / 通知，切到客户端后进程可能被系统回收 |
| 单 APK / 免配置安装 | ❌ 未做 |

## 模拟器验证记录（2026-12-25，Android 9 x86 模拟器）

环境：AVD `startrack`（`D:\Android\avd`），`adb` = `D:\Android\sdk\platform-tools\adb.exe`，分辨率 1280×720 横屏。

```powershell
# 装服务端
adb -s emulator-5554 install -r com.startrack.offline.server-Signed.apk
# 推资源（1.3 GB，约 11 秒）
adb -s emulator-5554 push E:\workbuddyWorkspace_master\starTrack\work\patchroot\assets /storage/emulated/0/Android/data/com.startrack.offline.server/files/patchroot/
# 启动服务端（重启后 patch root 才会挂上）
adb -s emulator-5554 shell am force-stop com.startrack.offline.server
adb -s emulator-5554 shell monkey -p com.startrack.offline.server -c android.intent.category.LAUNCHER 1
# 改客户端指向本地
adb -s emulator-5554 shell "echo '--web http://127.0.0.1:8090 --server StarTrack' > /storage/emulated/0/Android/data/com.bilibili.xzgj/files/UrlParameter"
# 启动客户端
adb -s emulator-5554 shell am force-stop com.bilibili.xzgj
adb -s emulator-5554 shell monkey -p com.bilibili.xzgj -c android.intent.category.LAUNCHER 1
```

实测链路：

1. 服务端日志：`gate listening on 127.0.0.1:9400`、`http listening on 127.0.0.1:8090; patch root .../patchroot/assets`、`saves database at .../files/startrack.db`、`offline server ready`。
2. 客户端启动 → 101/103/105 正常返回（105 给出 `patchServer=127.0.0.1:8090/patch/`、`PandoraPath=127.0.0.1:8090/pandora/`、`gates=[["127.0.0.1",9400]]`）。
3. 更新清单弹窗「此次下载资源容量为 6 MB」→ 点「确定」→ 客户端通过 `/patch` 从本地服务端拉取资源。
4. 进入登录页（横屏坐标：账号框 (230,557)、密码框 (290,608)、登入 (355,661)）→ 输入 `test_61` / `titan` → 登入。
5. 服务端日志：`client connected: 127.0.0.1:xxxxx` → `account test_61 claimed at first sign-in` → `login from user test_61` → `PlayerSession cmd=16` / `PlayerAchievement cmd=21` / `PlayerAirship` … 客户端 `SceneLogin:OnSessionLoggedInEvent: Game session established`。
6. `SwitchComplete: exploration` → 开场剧情（可点右上「略过」）→ 进入教学战斗 `SubSceneSwitcher::SwitchComplete: battle` → 跳过教学页 → 战斗操作面板完整显示（移动/魔法/撤退/攻击/道具/战技 + 4 人 HP/EP/CP）。
7. 点「攻击」→ 选目标「小丑」肯帕雷拉 → 确定 → 服务端 `battle: battle attack attackers=[2] targets=[4] skill=8021 point={"x":8,"y":8}`，教学推进到「下一步：魔法」，战斗数值正常变化（HP 2223→1478 等）。

**结论：APK 内跑本地服务端 + 客户端连 127.0.0.1 的完整链路（引导更新 → 登录 → 主城 → 战斗）在模拟器上已跑通。**

## 下一步 / 未完成

1. **资源内嵌**：把 1.3 GB patchroot 以 zip/obb/资产形式随 APK 或首启释放（放 `{FilesDir}` 或 external files），去掉 `adb push`。候选：APK 内 assets 压缩包（首启解压到 external files）；或单独资源包。
2. **客户端配置免改**：`UrlParameter` 写入需要 root 或重打客户端包。方向：重打客户端 APK 预置默认本地地址，或做一个引导器 app 调起客户端前写入（受 Scoped Storage 限制，Android 9 以下/或者给客户端加 `requestLegacyExternalStorage`）。
3. **服务端保活**：改前台 Service + 常驻通知 + WakeLock；监听进程是否被回收并在客户端连接失败时拉起。
4. **单 APK 形态**：把服务端做成前台 Service 并入重打后的客户端 APK（或一个 Launcher 壳包，内嵌两套 dex/so 并用 `DexClassLoader`/多进程启动服务端进程），做到「装一个包、点开即玩」。
5. 真机（arm64）验证；模拟器 x86 只验证过 x86 ABI。
6. 存档管理：备份/重置 `startrack.db` 的入口。

## 踩过的坑

- **Debug APK 不能直接装**：`dotnet workload install android` 首次失败留下 0 字节 manifest（aspire / mono.toolchain / emscripten）导致 `dotnet workload list` 崩溃，需从 nuget flatcontainer 下对应 nupkg 解压覆盖 `D:\dotnet\sdk-manifests\8.0.100\`。
- **`adb root` 会清掉 `adb forward`**，之后要重建 `adb forward tcp:18090 tcp:8090`、`tcp:19400 tcp:9400`。
- **服务端资源路径必须在重启后生效**：patch root 在服务启动时探测一次，push 完资源要 `force-stop` 重启服务端 App。
- **`android:exported` / INTERNET / WAKE_LOCK 权限**在 `AssemblyInfo.cs` 里用 `[assembly: UsesPermission]` 声明；`AndroidManifest.xml` 最小化。
- **客户端在模拟器上旧 bundle 残留**：`com.bilibili.xzgj/files` 原有 375 MB 旧资源，客户端会拿它和 `holderVersion.txt` 比对，只补差量（6 MB）。