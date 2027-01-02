# StarTrack-Offline

《英雄传说：星之轨迹》国服 1.2.8 的 **单 APK 离线单机版**：一个包名 / 一个图标 / 一个名字（包名 `com.bilibili.xzgj.offline`、应用名 `英雄传说：星之轨迹 离线版`），装完点桌面图标就直接进游戏——没有第二个包、没有二次安装、没有状态页。游戏服务端已内嵌在 APK 里随客户端在本机启动，不需要联网账号。

与联机版（`com.bilibili.xzgj`）可以**同时安装、互不冲突**：两者包名、签名、数据目录各自独立，桌面图标名带「离线版」后缀方便区分。

## 下载与安装

- 最新发行版：[GitHub Releases](https://github.com/jokerTQ/starTrack-Offline/releases/latest)（当前 `1.3.1` / vc333，资产 `StarTrack-Offline-1.3.1.apk`，1,478 MB，sha256 `6f76d351b15014095e7bb8626ab9b5e2a503a78cdffbf9fc497038490e7343ef`）。
- 把 APK 传到手机安装即可（首次安装需在系统设置里允许「安装未知应用」）。覆盖安装同包同签名的新版本会保留存档。
- 之后的新版本可以走游戏内增量更新（见「更新」），不必每次重新下载完整 1.5 GB 包；手机请预留约 2 GB 可用空间。

## 手机上怎么用

装这个 APK → 点桌面「英雄传说：星之轨迹 离线版」图标 → 过一遍官服固有的一次性弹窗（开头动画、110 MB 更新确认、用户协议、公告；启动权限申请页已去掉，Android 13+ 可能只弹一次通知权限，可拒绝、不影响游戏）→ 登录页（首次安装预填本地账号 `player` / `player`）→ 自己点「登入」进游戏。

- **换账号 / 建新号**：点一下账号框或密码框，会弹 Android 系统原生输入对话框，输入后点「确定」写回；改个新账号名 + 密码点「登入」，首次登录自动建号，每个号独立存档；密码输错会弹「无效的ID或者密码。」并留在登录页。
- **记住账号**：勾选「记住账号」会把最后一次登录的账号密码带到下次启动的登录页，仍需手点「登入」。
- 首次点图标若弹「获取服务器列表失败」，是首启释放资源 + 运行时初始化还没完成：点「确定」重试即可（新版已把等待时间加到 90 秒，正常不会再出现）。

## 存档导出 / 导入

游戏内 GM 控制台（左上角 `>>` 或 Esc 打开）的「存档」页可管理当前账号存档：不限档位的新建/读档/覆盖/删除，以及整份存档的导出、导入。

- **导出存档**：把当前账号完整进度写到 `Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/StarTrack-save-<账号>-<时间>.json`，界面会显示完整路径。电脑连接后可用 `adb pull /sdcard/Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/` 拷出。
- **导入存档**：把 `.json` 放回该目录（Android 11+ 第三方文件管理器看不到 `Android/data`，请用 `adb push` 拷入），点「导入存档」自动取该目录里最新修改的 `.json` 覆盖当前账号，成功后回到登录页。目录里有多份文件时请只保留要导入的那份，或先删掉更新的。
- 导入支持跨账号（只校验存档内容，不迁移账号密码）；存档文件带格式、sha256 校验，损坏或版本不匹配会被拒绝。

## 更新

离线版有两层更新，启动后在后台自动检查，不会打扰游戏：

- **资源更新（热更）**：只更新游戏资源/数值/数据表，几 MB 到几十 MB，下载完成后重启游戏生效。
- **APK 增量更新**：改了程序代码时使用。发现新版本会先弹窗询问「发现新版本 · 暂不更新 / 立即更新」，可选「跳过此版本（不再提示）」；选「立即更新」后只下载约 25 MB 的差异补丁，本机合成新包后拉起系统安装器覆盖安装，存档保留。Android 13+ 建议允许通知、首次更新需允许「安装未知应用」，否则收不到/装不了更新提示。

**较老的版本**（vc325 及更早）没有通用补丁解析能力，需要先手动装一次当前完整 APK，之后才能使用增量更新。

## 常见问题 / 已知限制

- **首次启动的「下载更新资源 110 MB」是什么**：那是官服客户端自身流程，实际是从本机释放 APK 内嵌的资源，不联网；只在新装/清数据后的第一次启动出现，之后不再出现。
- **空间要求**：APK 约 1.44 GB；增量更新合成并安装期间需要额外约 1.5 GB 空闲空间，建议预留 2 GB 以上。
- **`adb install -r` 报 `INSTALL_FAILED_INSUFFICIENT_STORAGE`**：升级需要额外的峰值空间，空间不够时先卸载旧版再装（卸载会丢存档，请先导出存档）。
- **新手活动海报的 X 按钮点了没反应**：按右上角红色「返回」可以关掉它。
- **兼容性**：完整流程在 Android 9 x86_64 模拟器上验证过，部分 Android 16 真机也跑通登录进游戏；APK 只带 `armeabi-v7a`、`x86` 两种架构，32 位 ARM 真机理论上可装可跑，但尚未全面实测。

## 开发文档

面向维护者的文档在 `docs/` 目录（原 README 的开发内容已迁出）：

- [docs/dev/architecture.md](docs/dev/architecture.md) — 包结构、运行时流程、体积账
- [docs/dev/build.md](docs/dev/build.md) — 获取官方 APK、源码与脚本清单、构建步骤
- [docs/dev/hot-update.md](docs/dev/hot-update.md) — 资源热更（第一层）与 APK 增量更新（第二层）机制及发布纪律
- [docs/dev/ecs-update-mirror.md](docs/dev/ecs-update-mirror.md) — 国内更新源（阿里云 ECS + update.sunreal.asia）：Workbench CLI 接入、nginx/证书、暂存清单与模拟器测试
- [docs/reports/versions.md](docs/reports/versions.md) — 各版本交付物 sha256 账本
- [docs/reports/verification-log.md](docs/reports/verification-log.md) — 验证记录与待验证事项
- [docs/reports/fixed-bugs.md](docs/reports/fixed-bugs.md) — 已修的关键 bug 与根因
- [AGENTS.md](AGENTS.md) — 维护硬规则与发布铁律
