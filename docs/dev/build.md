# 获取官方 APK 与构建（开发文档）

> 面向维护者；面向用户的说明见 [README.md](../../README.md)。

## 获取官方 1.2.8 APK

- 官方原链接：https://pkg.biligame.com/games/yxcsxzgj_1.2.8_20200423_102210_da04d.apk
- 夸克网盘补档：https://pan.quark.cn/s/aa0b3fee8f24?pwd=gmUk （提取码：`gmUk`）

重新构建客户端时，把 APK 放到主仓库的 `raw/yxcsxzgj_1.2.8_20200423.apk`（`scripts/build_client_apk.ps1` 的 `$StarTrackRoot` 下）。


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
