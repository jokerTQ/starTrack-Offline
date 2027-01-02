# StarTrack-Offline 工作区规则

《英雄传说：星之轨迹》国服 1.2.8 单 APK 离线单机版（包名 `com.bilibili.xzgj.offline`）。`README.md` 面向用户；架构/构建/热更机制见 `docs/dev/`，版本账本/验证记录/已修 bug 见 `docs/reports/`；这里是必须遵守的硬规则。

## 第二层 APK 增量更新（发布铁律，勿再犯）

1. **每个版本只发一份 STP2 通用补丁**：GitHub Release 资产只允许 `StarTrack-Offline-<versionName>.apk` 和 `StarTrack-Offline-<versionName>-universal-vc<N>.stap` 两个文件（`<versionName>` 取当前发行版本，当前 `1.3.1`）。`apk-update.json` 里只带 `universal`，`patches` 必须为空数组 `[]`。
   - 严禁再按旧版本生成/上传多份 STP1 补丁（vc323→N、vc324→N、vc325→N…），也不要恢复「vc326 过渡版附带旧格式补丁」逻辑。`scripts/publish_apk.py` 已删除 `--legacy`，只生成一份 universal。
   - 不含 STP2 解析器的旧宿主（vc323–vc325 及更早）无法解析通用补丁，说明书写「需手动装一次完整 APK」即可，不要为它们发多份补丁。
2. **发版 versionCode 必须严格大于所有已存在版本，包括本地测试包**：
   - 先看 `scripts/offline-version.txt`、`dist/apk-update.json`（远端最新版本）、`work/release-apks/*.apk` 里的最大 versionCode，再查已连接手机/模拟器：`adb -s <serial> shell dumpsys package com.bilibili.xzgj.offline | grep versionCode=`。
   - 取以上所有值最大者 +1 写入 `scripts/offline-version.txt` 再构建。只要清单 `versionCode <= 手机已装 versionCode`，客户端 `ApkUpdateChecker` 直接当「已是最新」静默结束，不会提示更新（例如手机装着 vc327 测试包时发 vc326 就完全没提示）。
3. **发布前先 dry-run 并验证补丁可还原**：
   - `python scripts/publish_apk.py --version-code <N> --version-name <versionName> --dry-run`（tag 默认就是 `<versionName>`，如 `1.3.1`，不要再用 `v0.0.x`）
   - 检查 `dist/apk-update.dryrun.json`：`universal` 存在、`patches` 为空、`universal` 生成日志 `verified=True`。
   - 用 `python scripts/apk_delta.py apply <旧APK> work/release-apks/StarTrack-Offline-<versionName>-universal-vc<N>.stap <out.apk>` 验证至少能从「手机上当前安装版本的 APK（含 vc326/vc327 等测试包）」还原出 sha256 与 `dist/StarTrack-Offline-<versionName>.apk` 完全一致的新包，再正式发布。
4. **发布渠道唯一**：只用 `scripts/publish_apk.py` 上传 Release 并把 `apk-update.json` + `apk-history.json` 用 git plumbing 推到 `update` 分支；禁止手改 manifest 或手工上传补丁。脚本重跑前先确认没有旧的同名 Release 残留多个资产。
5. **历史 Release 清理与命名**：发行 tag 统一用版本号（如 `1.3.1`）；GitHub Releases 的 APK 发行版只保留当前最新一版，发布新版后删除所有旧发行 Release 和 tag（含历史 `v0.0.x`）。资源热更的 `patch-rN` prerelease 是 `patch` 分支 manifest 引用的下载源，不要删。
6. 本机没有 pwsh 7 时，可把 `scripts/build_merged_apk.ps1` 加 UTF-8 BOM 临时拷贝成 `scripts/_tmp_*.ps1` 用 `powershell.exe` 运行，用完删除临时文件；不要改原脚本编码。

## 国内更新源（测试中）

- 阿里云 ECS 国内更新源（`https://update.sunreal.asia`，实例 `i-2ze26cq60mz6kmpka2yb`）的接入、nginx/证书、暂存清单与待办见 `docs/dev/ecs-update-mirror.md`。
- 现状只到 ECS 暂存测试源：客户端默认清单仍是 GitHub，GitHub 发布流程和第一层 `patch` 尚未切换；是否切换默认源/改客户端必须用户当次批准。Workbench CLI 凭证在 `~/.workbench/config.json`，不要写入仓库。

## 数据 / 修复规则

- 离线版清单权限/特性名单统一维护在 `scripts/offline_permissions.py`（`patch_manifest_sdk.py` 与 `merge_into_client_apk.py` 共用）：不要把电话状态/短信/麦克风/存储/账户/悬浮窗/NFC/蓝牙等官方 SDK 权限加回清单；启动入口保持 `MainActivity`（合并脚本会把 `MAIN/LAUNCHER` 从 `AskPermissionActivity2` 权限页移过去），不要恢复启动权限申请页。
- 能改数据/服务端就不改客户端；客户端改动或 APK 构建/安装需用户当次授权，不自动沿用历史版本的授权。
- 七日签到（`login_bonus_CNAN` group 8）在离线版设计表与 `src/server/.../login-bonus.json` 中同步维护：送角色必须是 5★（1805/4605/2605/4705/1205），`grade` 只能是箱子等级 0/1/2（角色日全部 2）；重拷 patchroot 后必须重跑 `scripts/patch_login_bonus_display.py` 与 `scripts/patch_login_bonus_rewards.py`。主仓库 `work/login-bonus-custom.json` 仍是旧数据（未动主仓库）。
- GM 控制台「存档」页的导出/导入：`save export` 写 `Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves/`，`save import [file]` 取该目录最新 `.json`（先校验 schema + payload sha256 + snapshotFormat，再走与读档相同的 ApplyTo/SeedDerived/指纹重置）。服务端传输目录由 `Saves:TransferDir` 配置，桌面服务端留空即禁用。
- 提交只 `git add` 本次改动文件；不要提交 `work/`、`dist/`、`src/server/.../story-mainline.json.bak` 等临时/未跟踪产物。
