# 已修的关键 bug（合并版）

> 从原 README「已修的关键 bug（合并版）」章节迁入。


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
