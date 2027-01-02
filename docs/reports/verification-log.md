# 验证记录

> 从原 README「已验证」与「已知限制 / 待验证」章节迁入。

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
