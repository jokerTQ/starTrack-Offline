# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **单 APK 离线单机版**：一个包名 `/ 一个图标 / 一个名字（官方 `com.bilibili.xzgj`、`英雄传说：星之轨迹 离线版`），装完点桌面图标就直接进游戏——没有第二个包、没有二次安装、没有状态页。

> **与联机版的区分**：应用名（桌标/应用列表）加后缀「离线版」（`merge_into_client_apk.py` 的 `OFFLINE_LABEL` 在 AXML 里把 `android:label` 改成字面量，不改 `resources.arsc` 原资源）；签名换成离线版专用 `src/client/keys/startrack-offline.keystore`（alias/storepass/keypass=`startrack-offline`，证书 SHA-256 `BA:03:31:9E:…:85:83:73`），不再和联机版/主仓库的 `startrack.keystore`（`EE:8C:3F:79:…:6A:0E:93`）共用。同包名不同签名互相装不上（`INSTALL_FAILED_UPDATE_INCOMPATIBLE`），不会覆盖；从旧签名包换装需先卸载旧包（清数据，`player` 账号由离线服自动重建）。

## 交付物（`dist/`，构建产物不入 git）

| 文件 | 大小 | 说明 |
| --- | --- | --- |
| `StarTrack-Offline-1.2.8.apk` | 1454.9 MB | **唯一需要的文件**。官方重打包客户端 + 内嵌 .NET 离线服务运行时（同包 `:offline` 进程）+ 精简 patchroot（343 文件 / 356 MB）。 |

sha256（2026-12-26，含自动登录 player/player、非阻塞拉起本地服务、返回键修复、应用名加「离线版」后缀 + 离线版专用新签名）：`DD23E81F45731860DAC6B9F509F507C376D2BAC984743D1530ABDA6D130239E1`

**手机上怎么用**：装这个 APK → 点桌面「英雄传说：星之轨迹 离线版」图标 → 过一遍官服固有的一次性弹窗（5 个权限 Allow、开头动画、110 MB 更新确认、用户协议、公告）→ 自动用本地账号 `player` / `player` 登录即玩（不用手打账号密码；离线服务端首次登录自动建号）。

> 首次点图标如果弹「获取服务器列表失败」，是首启释放 patchroot + .NET 运行时初始化还没完成：点「确定」重试即可（新版已把等待从 10s 加到 90s，新装应不再出现，但该修复还没在全新安装上复测）。

## 架构

```
com.bilibili.xzgj（唯一 APK，合并后）
├─ 官方客户端资产（Unity 4.7 / Mono，classes.dex 保留；重编译的 Assembly-CSharp.dll）
│   包名/图标/版本沿用官方：versionCode 322 / versionName 1.2.8；应用名「英雄传说：星之轨迹 离线版」；离线版专用签名 startrack-offline.keystore
├─ lib/<abi>/*.so + assemblies/*          ← .NET 8 for Android 运行时（只保留客户端已有的 ABI：armeabi-v7a、x86）
├─ classes2.dex                           ← .NET 宿主（StarTrack.OfflineHost）的 dex
├─ assets/patchroot/**                    ← 精简 patchroot（343 文件 / 356 MB，stored 不压缩）
└─ AndroidManifest.xml（与宿主合并）
     • <service android:name="com.startrack.offline.server.OfflineService"
                android:exported="false" android:process=":offline"
                android:foregroundServiceType="specialUse">   → 同包独立进程，进程名 com.bilibili.xzgj:offline
     • <provider authorities="com.bilibili.xzgj.mono.MonoRuntimeProvider.__mono_init__">（.NET Mono 运行时）
     • android:extractNativeLibs="true"
```

运行时流程：
1. 点桌面图标 → 客户端 `MainActivity` → `GameStartInfo.ParseServerParameter()`：
   - `RequestStartLocalServer()` 以 `getPackageName()` + `com.startrack.offline.server.OfflineService` 显式 Intent `startForegroundService`，**只发起不等待**（不阻塞 Unity 主线程）；
   - `NetworkInitiator.OnExecute` 协程里逐帧 `GameStartInfo.PollLocalServer()`：探测 `127.0.0.1:8090`，没通就每 2 秒重发一次启动请求（锁屏/弹窗盖住应用时系统会拒绝启动前台 Service，回到前台那次重试就补上），最多等 90 秒；
   - 写默认参数 `--web http://127.0.0.1:8090 --server StarTrack`。
2. 登录页：`PanelLogin.InitStatus()` 在没有记住的账号 / 预置账号时预填 `player` / `player` 并勾「记住账号」，`GameStartInfo.LoginAutoEnabled = true` 让 `SceneLogin.PreLoginProcess()` 自动点 START 登录（不依赖 Unity 旧式输入弹窗）。
3. `:offline` 进程启动 `OfflineServerRuntime`：
   - 资源树：`{externalFilesDir}/patchroot/assets` 已存在（有 `holder/holderVersion.txt`）→ 直接用；否则从 APK `assets/patchroot/**` 首启释放（解到 `patchroot.tmp` 再改名，带 `.complete` 标记；343 文件约 4 秒）；
   - `LocalHttpServer` 监听 `127.0.0.1:8090`（WebApi + `/patch/*` + `/pandora/*`），Gate 监听 `127.0.0.1:9400`；
   - SQLite 存档 `{FilesDir}/startrack.db`，日志 `{FilesDir}/logs/server.log`。

### 体积账（为什么是 1.46 GB）

- 客户端 APK 1.06 GB 自带完整 `assets/`（art / ngui / audio / opening / design / data）。
- 官方 patchroot（3774 文件 / 1356 MB）与客户端 APK 的内置 `assets/` 同构，其中 3431 个文件 / 999.5 MB 与 APK 内置逐字节相同（CRC32 一致），全新客户端不会下载它们 → `scripts/prune_patchroot.py` 只留客户端 APK 里没有的 **343 个文件 / 356 MB**。
- .NET 宿主运行时本体 + 程序集（只带 armeabi-v7a、x86 两份）≈ 40 MB。
- 356 + 1061 + 40 ≈ 1455 MB。patchroot 是 LZ4/媒体编码，zlib 压缩比≈100%，不压缩只能靠去重；低于 2 GB 所以 32 位 Android 也不会踩 zip 偏移溢出。

## 源码与脚本

- `src/server/` — 主仓库 `starTrack` 的 `server/src` 快照（见 `src/server/SNAPSHOT.txt`）及离线期对服务端代码/数据的小改。
- `src/offline/StarTrack.OfflineCore/` — `net8.0` 类库，编译服务端快照（排除 Kestrel 宿主）。
- `src/offline/StarTrack.OfflineHost/` — `net8.0-android` 宿主（OfflineService / OfflineServerRuntime / LocalHttpServer…）。合并后它不再单独安装，只提供上面的运行时部件与 manifest 模板。
- `src/client/Assembly-CSharp/` — 反编译客户端源码；改动见「已修的关键 bug」各条的「修复（`src/client/Assembly-CSharp`）」：`GameStartInfo.cs`、`NetworkInitiator.cs`、`PanelLogin.cs`、`SceneLogin.cs`、`LoginUtil.cs`、`GetVersionRequest.cs`、`PanelDelegation.cs`、`PanelAvg.cs`、`CGamePanelManager.cs`。
- `scripts/`：
  - `build_client_apk.ps1` — 重编译客户端 DLL 并重打包 → `work/client/client.apk`（1060.7 MB）
  - `build_server_apk.ps1` — dotnet publish 宿主（net8.0-android Release，单文件）→ `...\publish\com.startrack.offline.server-Signed.apk`（合并模板）
  - `prune_patchroot.py` — 从主仓库 `work/patchroot/assets` 剔掉与客户端 APK 相同的文件 → `work/patchroot-lite/assets`
  - `patch_login_bonus_display.py` — 修 design 热更包里 `LoginBonusGroupDisplay_CNAN` 的自造 group 8 行分隔符（见下）
  - `merge_into_client_apk.py` + `axml.py` — 把宿主 `lib/ assemblies/ classes2.dex / manifest 节点 / assets/patchroot` 合并进客户端 APK（含自写 AXML 解析/回写与 manifest 属性按资源 id 排序）
  - `build_merged_apk.ps1` — 合并 → zipalign → apksigner → verify / aapt2 badging → `dist/StarTrack-Offline-1.2.8.apk`
  - `patch_manifest_sdk.py` — 旧分体时代给宿主 manifest 打补丁的脚本（合并版沿用其产出，仍保留）

## 构建

```powershell
# 顺序：客户端重打包 → 宿主 publish →（首次或 patchroot 更新时）精简 patchroot → 合并打包
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_client_apk.ps1   # ~34s → work\client\client.apk
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_server_apk.ps1   # 宿主 publish apk（合并模板）
python scripts\prune_patchroot.py --client-apk work\client\client.apk && python scripts\patch_login_bonus_display.py   # → work\patchroot-lite\assets（已修好显示表）
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts\build_merged_apk.ps1   # 合并+zipalign+签名，~80s → dist\StarTrack-Offline-1.2.8.apk
```

注意：
- 必须用 **pwsh 7** 跑 `.ps1`（Windows PowerShell 5.1 解析 UTF-8 中文脚本报错）。
- 宿主必须 **Release**、`PublishTrimmed=false`、`AndroidLinkMode=None`、`RunAOTCompilation=false`（服务端大量用反射版 System.Text.Json）。
- 合并脚本只加客户端已有 ABI（`armeabi-v7a`、`x86`）的 `.so`/`assembly blob`（映射 `armeabi_v7a→armeabi-v7a`、`arm64_v8a→arm64-v8a`），**不能**引入 arm64/x86_64 的 so，否则 64 位设备会被系统判定成 arm64 而加载不到对应库直接崩。
- 如果重新从主仓库拷贝 patchroot 覆盖了 `work/patchroot-lite`，必须再跑一次 `patch_login_bonus_display.py`（否则秒签到弹窗 bug 会回来）。

## 已验证（2026-12-25，Android 9 x86_64 模拟器 `startrack64`）

- `aapt2 dump badging`：`package com.bilibili.xzgj versionCode 322 versionName 1.2.8`、label `英雄传说：星之轨迹 离线版`、native-code `armeabi-v7a x86`；`apksigner verify --print-certs` 证书 SHA-256 = 离线版新 keystore `ba03319e…058373`（与联机版不同）。
- 合并版安装后点图标：自动拉起 `:offline` 服务，日志 `patchroot released: 343 files in 3.6s` → `gate listening on 127.0.0.1:9400` → `http listening on 127.0.0.1:8090` → `offline server ready`；`ps` 看到 `com.bilibili.xzgj` 与 `com.bilibili.xzgj:offline` 两个进程。
- 走过一遍官服客户端固有流程（5 个权限 → 开头动画 → 110 MB 更新 → 同意书 → 公告 → 登录 `test_61` → 开场剧情 → 主界面 → 探索 → 主线对话）。
- 修复后登录奖励：回城自动弹「累计登入奖励」（group 2）→ 关闭 → 第 2 页「游击士的考核计划」（group 8，7 天）自动签到并寄奖励邮件（DB `save_login_bonus` 出现 `test_61|8|1|2026-12-25`，服务端日志 `PlayerLoginBonus cmd=17`）→ 关闭 → 明日礼包 → 新手活动海报；之后从探索返回城镇不再弹任何面板（`PlayerLoginBonus` 只有同步 `cmd=1`）。
- 旧包（等待 10s 版）曾实测到登录→主界面→主线。
- 2026-12-26 换离线版专用 keystore + 应用名「…离线版」后重打（sha256 `DD23E81F…0239E1`）：模拟器先卸旧签名包再全新安装 → patchroot 释放 343 文件 → gate 9400 / http 8090 `offline server ready` → `SwitchComplete: login` → `Auto Click` → `EstablishSession username: player` → `SwitchComplete: exploration` → 教学战斗（`work/emu_new2.jpg`）；`apksigner verify --print-certs` 确认签名指纹与联机版不同。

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

## 已知限制 / 待验证

- **全新安装首启未复测**：90s 等待的包还没在清数据/全新安装下走过（模拟器里有玩家存档与已释放 patchroot，`adb install -r` 因 /data 空间不足失败；验证需卸载重装，会清进度）。当前正在用的设备上是旧 10s 等待版 + 手工替换修好的 design 包。
- 仅 x86/x86_64 模拟器验证过；ARM 真机未测（APK 只带 armeabi-v7a、x86，理论上 32 位 ARM 真机可装可跑）。
- `adb install -r` 升级需要 ~1.5 GB 额外峰值空间（模拟器 /data 不够会 `INSTALL_FAILED_INSUFFICIENT_STORAGE`），先 `uninstall` 再装。
- 首次资源更新 110 MB（138 包，1~2 分钟）与开头一次性弹窗仍是官服客户端自身流程。
- 新手活动海报的 X 按钮在当前客户端上点了没反应（`UIPlayTween` 的 `_btnClickable` 依赖 tween 回调，未修）；按右上角红色「返回」可以关掉它。
- 旧的分体双包/隐形壳脚本与描述已废弃，仅 `scripts/build_server_apk.ps1`、`patch_manifest_sdk.py` 仍在构建链里被引用。
- `scripts/prune_patchroot.py` 默认 `--client-apk` 指向已删除的旧分体 Client APK，需显式传 `--client-apk work\client\client.apk`。