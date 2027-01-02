# 架构与运行时（开发文档）

> 面向维护者；面向用户的说明见 [README.md](../../README.md)。

> **与联机版的区分（可同时安装，互不冲突）**：包名改成 `com.bilibili.xzgj.offline`（`merge_into_client_apk.py` 的 `patch_manifest(..., new_package=)`：`<manifest package>`、自定义 permission / authorities 里的包名前缀、注入的 `MonoRuntimeProvider` authority 都跟着换；组件 `android:name` 原本就是 `com.bilibili.xzgj.*` 绝对类名不动），和联机版 `com.bilibili.xzgj` 是两个独立 App，两个图标并存、各自一份数据。应用名（桌标/应用列表）加后缀「离线版」（`OFFLINE_LABEL` 在 AXML 里把 `android:label` 改成字面量，不改 `resources.arsc` 原资源）；签名换成离线版专用 `src/client/keys/startrack-offline.keystore`（alias/storepass/keypass=`startrack-offline`，证书 SHA-256 `BA:03:31:9E:…:85:83:73`），不再与联机版共用签名（联机版签名密钥不随本仓库分发）。`build_merged_apk.ps1 -PackageName ''` 可保留原包名（仅调试用，一般不用）。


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
   - 启动后后台并行检查两层更新：`PatchUpdater`（第一层资源热更）+ `ApkUpdateManager`（第二层 APK 增量更新：先弹「暂不更新 / 立即更新」选择框，同意后才下载并在合成完成后拉起系统安装确认；选「暂不更新」按版本记住，不再打扰）。

### 体积账（为什么是 1.46 GB）

- 客户端 APK 1.06 GB 自带完整 `assets/`（art / ngui / audio / opening / design / data）。
- 官方 patchroot（3774 文件 / 1356 MB）与客户端 APK 的内置 `assets/` 同构，其中 3431 个文件 / 999.5 MB 与 APK 内置逐字节相同（CRC32 一致），全新客户端不会下载它们 → `scripts/prune_patchroot.py` 只留客户端 APK 里没有的 **344 个文件 / 357 MB**。
- .NET 宿主运行时本体 + 程序集（只带 armeabi-v7a、x86 两份）≈ 40 MB。
- 356 + 1061 + 40 ≈ 1455 MB。patchroot 是 LZ4/媒体编码，zlib 压缩比≈100%，不压缩只能靠去重；低于 2 GB 所以 32 位 Android 也不会踩 zip 偏移溢出。
