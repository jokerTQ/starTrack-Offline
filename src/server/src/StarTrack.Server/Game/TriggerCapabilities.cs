using System.Text;
using System.Text.Json;
using StarTrack.Server.Channels;
using StarTrack.Server.Pandora;
using static StarTrack.Server.Game.EarlyMainlineData;

namespace StarTrack.Server.Game;

/// <summary>How far this server can express one action or condition group of a design trigger row.</summary>
public enum GroupSupport
{
    /// <summary>The executor changes account state or pushes the frame the group asks for.</summary>
    Implemented,

    /// <summary>The client plays it out of its own copy of the row, so approving the trigger is the whole job.</summary>
    ClientOwned,

    /// <summary>No downlink frame -- or no model to compute one -- carries this yet.</summary>
    MissingRpc,

    /// <summary>The frame exists but the export does not carry what it needs to name its target.</summary>
    MissingData,

    /// <summary>Neither the client code nor CN01 evidence establishes what the group does.</summary>
    Unknown,
}

/// <summary>
/// The capability half of the trigger executor: which design columns the code can express, and which
/// story nodes still run off a constant instead of the export.
///
/// This is the single source of truth for <c>reports/SYSTEM_STATUS.md</c>. <c>work/build_status.py</c>
/// asks for it through <c>dotnet run -- --capabilities</c> rather than keeping its own list, so
/// deleting an entry here is the only way to move a node out of 已实现 -- a stale claim in the report
/// cannot survive a rebuild. TriggerRowTests pins the same property from the other end.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>One design column, what the code proves about it, and for actions how to run it.</summary>
    internal sealed record GroupSpec(
        string Field, GroupSupport Support, string Evidence,
        Action<GameSession, JsonElement, List<SyncChannels.Reply>>? Apply = null)
    {
        public bool Expressible => Support is GroupSupport.Implemented or GroupSupport.ClientOwned;
    }

    /// <summary>A story node that still runs off a C# constant, with the §5 batch that owns the fix.</summary>
    internal sealed record HardcodedNode(string What, string File, string Symbol, string Batch, string Blocks);

    /// <summary>
    /// Every <c>a_*</c> column of the trigger table. ApplyRow walks the entries with an Apply in this
    /// order, so the sequence is load-bearing: ShowLoading makes the client send StartBattle right
    /// away, which is why the battle hand-off sits after the quest the same row opens.
    /// </summary>
    internal static readonly GroupSpec[] ActionGroups =
    [
        new("a_role_enabled", GroupSupport.Implemented,
            "GrantRole → S2C_PlayerRole cmd 561, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyRoles(row, r)),
        new("a_curr_enabled", GroupSupport.Implemented,
            "AddCurrency → S2C_PlayerCurrency, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyCurrency(row.Number("a_curr_type"), row.Number("a_curr_val"), r)),
        new("a_energy_enabled", GroupSupport.Implemented,
            "ApplyEnergy → S2C_PlayerEnergy, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyEnergy(row.Number("a_energy_val"), r)),
        new("a_item_enabled", GroupSupport.Implemented,
            "ApplyItems → S2C_PlayerBackpack cmd 145, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyItems(row, r)),
        new("a_level_xp_enabled", GroupSupport.Implemented,
            "GrantPlayerXp → S2C_PlayerLevel, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyExperience(row, r)),
        new("a_giftbox_enabled", GroupSupport.Implemented,
            "ApplyGiftbox reads giftbox entries of type 1/2/3, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyGiftbox(row.Number("a_giftbox_id"), r)),
        new("a_quest_enabled", GroupSupport.Implemented,
            "ApplyQuestAction → S2C_PlayerQuest 257/258/530, GameSession.TriggerEffects.cs",
            static (s, row, r) => s.ApplyQuestAction(row, r)),
        new("a_battle_enable", GroupSupport.Implemented,
            "ApplyBattle records the board and pushes ShowLoading; PlayerBattle.cs:1425 HandleShowLoading " +
            "→ :1429 StartBattle, and BattleActionParser.OnPostProcess is an empty stub, so this half is " +
            "server-owned. BattleIsStartable refuses a row whose board has no cast",
            static (s, row, r) => s.ApplyBattle(row, r)),
        new("a_avg_enabled", GroupSupport.ClientOwned,
            "SceneExploration.cs:479 AvgPlayCmd from the local data/avg/data/<id> asset " +
            "(AvgPlayerCtrl.cs:303); the trigger reply carries only a success flag and the id"),
        new("a_panel_enabled", GroupSupport.ClientOwned,
            "ShowPanelActionParser.cs:16 → GlobalPanelLauncher.cs:34 / SceneExploration.cs:491"),
        new("a_carousel_enabled", GroupSupport.ClientOwned,
            "AddCarouselActionParser.cs:16 → GlobalCarouselHandler.cs:60"),
        new("a_sysmsg_enabled", GroupSupport.ClientOwned,
            "ShowSysMsgActionParser.cs, TriggerActionId.SysMsgAction = 61443"),
        new("a_notification_enabled", GroupSupport.Implemented,
            "ApplyNotifications → S2C_PlayerNotification cmd 18，a_notification_id 是逗号串，逐个对照 " +
            "notification 表的行 id；端上只有 ModifyNotificationActionParser.cs:14-22 的解析器，" +
            "ModifyNotificationAction 没有执行器，所以这一格归服务端",
            static (s, row, r) => s.ApplyNotifications(row, r)),
        new("a_open_market_enabled", GroupSupport.ClientOwned,
            "OpenMarketActionParser.cs, TriggerActionId.OpenMarket = 8305"),
        new("a_open_shop_enabled", GroupSupport.ClientOwned,
            "OpenShopActionParser.cs, TriggerActionId.OpenShop = 8304"),
        new("a_open_url_enabled", GroupSupport.ClientOwned,
            "OpenUrlActionParser.cs, TriggerActionId.OpenUrl = 8368"),
        new("a_level_lv_enabled", GroupSupport.MissingRpc,
            "战斗面板的成长值由 role/level 行叠加已存 build（RoleStats）合成，账户上的等级与属性" +
            "没有可写的回包，强制升级表达不出来 (§5 批次 3)"),
    ];

    /// <summary>
    /// Every <c>c_*</c> column. The row counts in the evidence are over the full trigger + trigger_CNAN
    /// tables, not over this export, because "no shipped row turns it on" is what separates a group
    /// whose semantics are merely unconfirmed from one the story actually needs.
    /// </summary>
    internal static readonly GroupSpec[] ConditionGroups =
    [
        new("c_quest_enabled", GroupSupport.Implemented,
            "QuestHolds replays CheckQuestCondition: ctype 1 status 2/3/4, ctype 2 pending step, " +
            "ctype 3 live-or-just-finished step, ctype 4 ever-completed step, " +
            "GameSession.TriggerEffects.cs"),
        new("c_curr_enabled", GroupSupport.Implemented,
            "CurrencyHolds compares the account balance exactly as CheckCurrencyCondition does; the " +
            "44 rows that turn it on only name Cash 1 and sepithia 32-35/37, all of which this " +
            "account carries, and an unnamed type is refused instead of read as zero"),
        new("c_energy_enabled", GroupSupport.Unknown,
            "CheckEnergyConditionParser.cs, no row in either table turns it on"),
        new("c_item_enabled", GroupSupport.Implemented,
            "ItemHolds replays CheckItemCondition (Game.Player.Trigger.Condition:16-18): a slot with " +
            "item id 0 is not a condition, and a slot with bag 0 counts the account's item stack. " +
            "The live daily commissions' 255xx hand-in checks all use bag 0; a nonzero bag is refused " +
            "because Items has no bag dimension, exactly as the client reads zero for a mismatched bag"),
        new("c_level_lv_enabled", GroupSupport.Implemented,
            "LevelSlotHolds replays CheckLevelLvCondition: one slot per type>0, cmp 1/>= 2/< 3/== " +
            "4/!=, against PlayerLevel. All 847 rows that turn it on name LevelType Player, the only " +
            "unique level this account owns; the other three types fail closed as HasUniqueLevel does"),
        new("c_level_xp_enabled", GroupSupport.Unknown,
            "Parsed in CheckLevelLvConditionParser.cs and compared by CheckLevelXpCondition against " +
            "the unique level's Xp; no row in either table turns it on, so nothing exercises it here"),
        new("c_trigger_enabled", GroupSupport.Implemented,
            "TriggerConditionsHold replays CheckTriggerConditionParser + CheckTriggerCondition: " +
            "ctype 1/2/3/4 = AllPassed/AllNonePassed/AnyPassed/AnyNonePassed over the non-zero " +
            "c_trigger1..3 ids, each tested with TriggerUtil.CheckAllConditions (no conditions -> true, " +
            "missing row -> false). 30031 (stage 1007's gate) is carried; stage 1013's 30060 sits " +
            "outside the slice, so that gate fails closed and the stage stays locked"),
        new("c_function_active_enabled", GroupSupport.Unknown,
            "CheckFunctionActiveConditionParser.cs; 3 rows turn it on, none in this export"),
        new("c_quest_mob_enabled", GroupSupport.Implemented,
            "CheckQuestConditionParser.cs:21-26 maps the columns onto CheckQuestMobCondition (:30-39), " +
            "which only passes when PendingStepData reports killed_mobs[mobId] >= count " +
            "(CheckQuestMobCondition.cs:25), and that map is server-pushed: QuestPendingStepData has no " +
            "writer of its own, HandleUpdateStepCmd (PlayerQuest.cs:378-397, cmd 529) replaces it whole " +
            "from the JSON the server sends. QuestMobHolds replays the same three slots against the " +
            "ledger CreditKills keeps on the live pending step, which a battle win fills from the " +
            "board's own cast and answers with that 529 push; the ledger is what QuestSyncData now " +
            "hands back as pending_step_data, so a reconnect restores the journal's killed/count line " +
            "(PanelJournalQuest.cs:502-521). 64 of the 12,645 merged trigger+trigger_CNAN rows turn " +
            "this on over 64 distinct quests, 17201 (quest 10501's 柏斯东街 step: mob 100106 x1) among " +
            "them; no board this server can staff contains that mob yet, so completing it on device " +
            "still waits on a roster the package does not carry (the negative result recorded in #34), " +
            "not on this ledger"),
        new("c_platform_enabled", GroupSupport.Unknown,
            "CheckPlatformConditionParser.cs; 3 rows turn it on, none in this export; would gate on " +
            "the client's platform"),
    ];

    /// <summary>Story nodes the executor does not own yet, one entry per constant still in C#.</summary>
    internal static readonly HardcodedNode[] HardcodedNodes =
    [
        new("开场战与考试的演员表在自建内容里：演员名单是原服的线上字段，包里没有",
            "server/src/StarTrack.Server/Game/OpeningBattleCast.cs", "static Cast? For(", "1",
            "a_battle_mob_group 读出开局 CP、战斗态势与胜利面板开关，棋盘、场景、触发号与要结算的任务" +
            "也都在那一行里（ApplyBattle/SettleStoryBattle）；但 SetBattleRole 造敌人只读 BattleInput 的 " +
            "mob_ids/mob_lv/mob_uids（PlayerBattle.cs:35-42,1473-1483），mob_group 行没有成员列，所以名单" +
            "只剩「服务端自己点」这一条路。三条看似能推导的路，两条已证伪：Skin 是城区娃娃的资源名" +
            "（EnemyBuildModel.cs:59-60），拿去 join role_model_info 的角色资源只给得出共用同一皮肤的 " +
            "13–28 个候选行、从不唯一（4451 行里 2476 行能 join 上）；role_id = 100000 + mob_group_id " +
            "只在 136/4451 上成立，序章板 129 会指向 100129（一只史莱姆）而不是录像里的 100096「小丑」" +
            "肯帕雷拉，17 张训练板给出的 105xxx 也没有一个落在该关自己列出的物种里（0/17）。第三条只对" +
            "菜单开的训练有效：training_event.icon 是 sprite 行的 id，它的 key 与 Skin 同一个资源命名空间，" +
            "所以每关都明说了对手物种（序章 17 关是尖刺盾鼠／好战蝙蝠／吸血蚊／幻舞妖精／巨型蝙蝠，" +
            "板行自己的皮肤倒是全填 nm001_05 这个没人用的占位）；剧情战由 trigger 打开，没有这一列。" +
            "自建名单按物种挑：考试三板的 100101／100102／100103 都落在各板 Skin join 出的集合内。" +
            "名单一旦点上，结算面板不必再编：客户端自己按 role 行的 Exp 记 ProvideExp，掉落走同行的 " +
            "drop_group/gift_group。缺的只有 id：CN09 24:31 给出 1504 那板的编成（黑衣人×2 + 橙色犬型魔物，" +
            "共 3 敌），但战斗界面从头到尾没有敌方名牌，role 的名字里也搜不到「黑衣」与「犬」，而场景 207 " +
            "的格子已经刮出（work/bb_scene_b07.json，layout 204/205 的 kind 2 层），所以剩下的只是点谁上场。" +
            "训练 17 关不再由服务端点名单：该关自己的 role 行先定下物种与等级，BattleChannel 的 isTraining " +
            "分支把整列敌人写进 mob_ids/mob_uids/total_mob_ids，mob_lv 取 design_role 的 LevelManual（int32_52），" +
            "那正是 UIMonsterRecord.cs:61-64 交给 GetMobClone 的一列，所以点了物种就连这一档的 HP、攻防、" +
            "经验与普通攻击一起点了；但 mobLv 只有一个整数，客户端把同一个数发给板上的每一只" +
            "（PlayerBattle.cs:1477 的循环），所以一块混种板是在该关自己那一行的等级上派生的，要逐只不同级" +
            "只能把敌方整列改走 enemy_roles；物种由 training_event.icon join sprite.stringbytes_1 → " +
            "role_model_info.stringbytes_6 落到该家族的 role 行，取最低一级（type=0 且 level_manual>0），" +
            "join 在 work/export_early_mainline.py 的 training_casts()。一板一只仍是错的，只数已经逐帧数出来：" +
            "客户端列表里第 N 个 type=1 行就是「战斗(N)」（sort 1..20 单调，三行 type=0 是「有效属性」与" +
            "「状态的增强和削弱」那一类，AP／推荐战力／属性三列在 CN03、CN06、CN08 的详情页上逐一对上），" +
            "于是 CN03 f_0143 的战斗(1)=1002 是两敌（蓝、红爬行），CN08 的战斗(6)=1008 两灰、(7)=1009 两红、" +
            "(8)=1010 三敌（两红一灰）、(9)=1011 五敌（三红两灰）、(10)=1012 六敌（一只黄色长脚大型＋两红三灰，" +
            "即 800255 带着杂兵），f_0143/f_0154/f_0164/f_0173/f_0184 的行动顺序栏各列出 6/6/7/9/10 格；" +
            "mob_group 与 training_event 都没有成员数量列，所以编成仍是服务端自订。关卡自己的推荐战力也定不出" +
            "这一档：把序章 17 关的 battle_score" +
            "（280/840/1120/1400/1680/1960）按客户端战力公式 (hp*4+str*10+ats*10+def*5+adf*5)*spd/200 在" +
            "该关自己列出的物种里反推，单只在任何一行 1–80 级上命中的是 0/17，放开到两只仍有 6 关无解、" +
            "其余各留下 1–38 个候选，所以它是给玩家的建议值而不是敌方的算力（work/probe_training_score.py；" +
            "公式本身由 CN09 的 100096=63305 校准，但那一行的六条 grow 全为 0，故校准只验公式、验不出等级）" +
            "——只数只能实机取证，上面那六个数就是取证的结果，剩下的 11 关没有帧。板子打不打得动换了口径：" +
            "原先是「一个 Lv1 的克洛伊对一只敌」的比拍数（PlayerProgress 只有账号等级，reward_type 3 的 " +
            "GrantRole 是解锁不是升级，所以 17 关里原先只有 6 关打得动），现在由 BoardBalance 逐回合模拟整块板——" +
            "每人一拍打对面最前面还活着的那格，area 行扫全列，回合按 SPD 排，所以六只杂兵与一只同 HP 的 boss" +
            "是两道不同的题。我方也不再恒等于一个人：TrainingParty 就是账号自己拥有的角色，按 id 升序、最多四人" +
            "（客户端 TeamRoles[0] 只有四格，PlayerBattle.cs:1168；胜利面板的 Victory 层同样只有四个锚点），" +
            "CN03 的 战斗(1) 正是纳哈特＋克洛伊两人，CN08 那板是四人（LV30/19/4/15，HP 563–7585、伤害 1625）。" +
            "等级那一档仍由 #31 的喂号线补：每关要练到几级由 trainingBoards 的 winnableAt 逐关给出，打不完的板" +
            "由 forecast 报出敌方只数、总 HP 与我方封顶那一档的上下限。Lv10 的三只 boss（800255 DEF 572/8904 HP、" +
            "800063 DEF 187/2726、800165 DEF 252/4452）把曲线 116 封顶的 str 129 压在伤害下限 1；#32 的取证" +
            "把这一句改窄：换打 ADF 的水艺 100059 就不再压下限（Lv30 出 559/739/1089），但三只 boss 一拍拿掉 " +
            "3562/1235/2262，两人队仍站不住一格，所以还缺的是第三、四个角色与他们的 build（#26 招募、" +
            "#11/#18 回路与装备），以及战技那条路径本身——回放至今只用 role 行的普通攻击。" +
            "现在战斗脚本有败北分支，弱队可以正常开战并失败重试，不再用可通关预演在 ShowLoading 前拒。" +
            "序章 60001–60006 与考试 60098–60100 的名单按录像与设计表自建。剧情战那一侧已经取证到否定结果并" +
            "登记为 #34：导出的 31 行 a_battle_enable 落在 30 块板上，Skin join 给得出候选集的只有 7 行 " +
            "6 块（101/102/103/1501/1621/1628，各 13–28 只，从不唯一），算术 100000+group 给 22 行 22 块唯一" +
            "候选但在最要紧的 129 上被录像否证（100129 是尖刺盾鼠，CN01 站着的是 100096 肯帕雷拉），两头皆空的" +
            "是 119 与 1504；1504/1621/1628 还同用 scene 207，所以 CN09 f_0184 那 3 敌归不到具体板。1501/1504/1628 " +
            "已经不再等名单：60102（罗纳德·格里芬 402 Lv1）、60103（三黑帮枪手＋双黄啮咬巨狼）、60154（三遗迹盗贼）" +
            "三块 overlay 板已落库，玩家侧按账号自己的在场名单、等级、布阵、装备/导力器属性与已学战技/S技编成；" +
            "剩下的 1503/1506/1519/1529/1676/1708–1721 等剧情战仍等名单，没有演员表的板子由触发门禁挡住——" +
            "缺的是「名单从哪来」的口径决策（#34 等的是人拍板，不是又一轮自订）"),
        new("任务 103 的领取没有对应的触发行：导出里没有任何一行 a_quest_atype=2 打开它",
            "server/src/StarTrack.Server/Game/GameSession.EarlyMainline.cs",
            "Quests[id].Number(\"type\") == TrainingQuestType", "1",
            "102 之后 257 与城里那颗 NPC 标记（exploration 32）都已改成按行执行（102 用 110227 那一行，" +
            "开场战的 60007 因为会另开一仗而被挡在领取之外），258 也只按 LastStepIsSettled 与 " +
            "StoryAuthorized 判定；只剩这一处仍由服务端替玩家决定任务起点"),
        new("伤害公式：端上没有伤害公式，威力、攻防类型与属性倍率都是行的，普通/暴击都在这一处算",
            "server/src/StarTrack.Server/Game/BattleRules.cs", "\"attack_scale\"", "2",
            "§5 批次 2 的原服伤害曲线：普通 (2.5×ATK−1.25×DEF)×power×element，暴击攻击×1.5、" +
            "防御×0.5；教程 106/144、训练 93/105/153 已对视频；数值已收进 battle-rules.json 的 " +
            "damage.*，BattleDamage 只读表；敌我两侧共用同一条减法曲线"),
        new("出手与受击各加 10 CP：客户端只有减 CP 的算术，加 CP 全在服务端",
            "server/src/StarTrack.Server/Game/BattleRules.cs", "\"per_action\"", "2",
            "原服的 CP 曲线不在包里；wiki 只写「与被共通 +10/+15」，这里取 +10。数值已收进 " +
            "battle-rules.json 的 cp.*，S BREAK 门槛 sbreak_gate 同表"),
        new("ATボーナス的回合槽里放哪一行仍是自订表",
            "server/src/StarTrack.Server/Game/AtBonusQueue.cs", "DeclaredSlots = ", "4",
            "§5 批次 4 的「bonus 属于回合槽」建模：窗口轮转与 GetTarry 已照客户端算，" +
            "但没有一张表说明原服给哪个回合槽放哪一行，所以这里只声明 case None 的那一行"),
        new("case→RoleStatusFlag 的对应表与「一回合记在谁的头上」的节奏是自订读法",
            "server/src/StarTrack.Server/Game/BattleStatuses.cs", "CaseFlags =", "5",
            "端上 StatusCase 的 handler 只是数据壳，门禁全读 RoleStatusFlag，包里没有任何一处把两者连起来；" +
            "哪些状态会随战斗推进已由 status_context 的 TickOrEventOnBattle 说清，剩下的只是一回合落在谁的回合边界"),
        new("属性状态的算术整个搬到服务端：端上的 IncreaseOrDecreaseAttr/GainOrLoseAttr 没有消费者，" +
            "封顶、下限与逐条取整都由 RoleAttributes 照客户端的 AddAttribute 重放一遍",
            "server/src/StarTrack.Server/Game/RoleAttributes.cs", "public static int? Compose(", "3",
            "§5 批次 3 的属性合成。上限表由导出脚本从 StatusDefine/RoleDefine 刮下来，" +
            "但「哪条 buff 先落」没有任何一张表说，只能按池里的写入顺序；端上只显示帧里写进去的那个数，" +
            "漏一帧就是一次永久错数，所以伤害与面板必须读同一份合成值"),
        new("仓库容量的四个数只写在客户端：base 100、上限 300、每档 5 格、每格 14 游击士币，" +
            "包里没有任何一张表给出它们",
            "server/src/StarTrack.Server/Game/GameSession.RoleWarehouse.cs", "WarehouseSlots = ", "7",
            "§5 批次 7 的抽卡与角色面板一侧（issue #33）。527 那一半（additional_number，原服由运营发的容量" +
            "奖励）没有发送点：恢复出来的服务端不发放容量奖励，GmChannel 只路由「战斗结束」，所以这一列只落盘" +
            "与随登录同步，不主动推，凭空造一个发送方就是自订。录像与端上代码在价上对不上，但差的只有价：CN65 " +
            "f_0358 的「以 40 游击士币将仓库扩充至 136」正是 UIGachaLotteryButton.cs:640-646 那一条弹窗，" +
            "文案的两个参数由客户端自己塞进去（num2=价、MaxNumber+10=目标），136 减掉一档 10 格得到按下前的 " +
            "126，所以 +10 那一格是对得上的；对不上的是 40 与 14 币/格，而这个数字端上是写死的字面量、服务端" +
            "无从下发，可见录像那台客户端与包里的 1.2.8 不是同一档（该账号更早那一段读 59/76，76 也不在 " +
            "100+5k 的格子上）。按包内这一版实装，40 币那一档记为客户端版本差异待验"),
        new("图鉴缺的不是数而是归属：一场打完的仗记进 15 格里的哪一格、以及「编成摆上板」算不算一次已遇，" +
            "包里没有任何一处这样说过",
            "server/src/StarTrack.Server/Game/GameSession.MonsterBook.cs", "CombatSlots = ", "7",
            "§5 批次 7 的图鉴一侧（issue #35）。15 这个长度与逐格的读法是行的：CombatRecordData.cs:73,75-122 " +
            "按 AddData 把 0..13 累加、非 0 才替换 arenaHighRank，所以「一共几格、每格怎么加」端上自己说了；" +
            "对不上的是「哪场战斗算进哪一格」——mob_group 的 MobClass 列在 1.2.8 里一个读者都没有，没有一张表" +
            "说哪场仗是副本、BOSS 或竞技场，而 replay 只有「打完并且赢了」这一个事件（#32 的没有败北分支），" +
            "于是只填总战斗次数（0）与胜利次数（3），其余十三格留 0：奇袭、先制、回避、解除、武斗会那几格等的" +
            "是分类口径这一件人拍板的事，不是又一个常量。已遇存成 1 不算自订（PlayerMonsterBook.cs:291,323 的" +
            "门禁只问 IsMeeted(param, 1)，端上从不写第二级）；自订的是写入时机——SetBattleRole 已经把这几只摆上" +
            "板（PlayerBattle.cs:1473-1483 与 UIMonsterRecord.cs:63-64 走的是同一个 GetMobClone，所以 id 不需要" +
            "翻译），而战斗结算那一路永远看不到中途退出的板，摆板是服务端唯一点得出名的时机"),
        new("归还（274）：星等族的本体返还整单拒，战技族的按 role_group 照付，工房/属性两族已按端上的 id 公式点名",
            "server/src/StarTrack.Server/Game/GameSession.RoleReturn.cs", "ladder.StarHandBacks.Count > 0", "8",
            "§5 批次 8 的角色面板一侧。价与门禁都是行的：cost 行 40000 是 currency_type[0]=1 的 800 游击士币，" +
            "不分角色（PlayerRole.cs:1519-1532 直接读 CurrAmount[0]），端上的过滤再由 NonRegular、Rarity<5、" +
            "ReturnType<0 三条行条件挡掉非正式、非 SSR 与传说（RoleReturnRule.cs:67,100-106）；五族礼盒由 " +
            "work/export_role_return.py 把 giftbox + giftbox_CNAN 整块刮下来，等级/装备/回路三族的 id 公式与九种 " +
            "OrbmentLinkType 的两个基数都是从 UIRoleReturn.cs 自己刮的，所以清单不是猜的。两条 hand-back 现在分开判：" +
            "星等族（预览 id-id%100+5、等级族 +6）的 id 是面板里的代码常量、包里没有一条 giftbox 行带 " +
            "RewardReportItemType.Role，仍整单拒；战技族的是 GetRoleReturnBaseRoleID(id, 1) = role_group，是 role 表的列，" +
            "于是按 100012800+num 付礼盒并补 num 个 role_group 本体（AddRole 已能存重复实例，561 用 gift-box 创建型）。" +
            "工房族（100013000）与属性族（100012000+n / 100012300+n）在战技/潜力两本账落地后不再是空池，已按端上 id 点名。" +
            "拒的时候仍不补任何闩：274 不置 RoleRpcClickFlag，ReturnRoleReceived 读 intargs[0]，为 0 就关 loading、" +
            "ShowFx(false) 播 miss 并复位面板，所以 [0] 这一帧必须到、但只到这一帧。剩下的按序缺口登记在 #36"),
    ];

    /// <summary>
    /// One RPC-facing subsystem and how far this server runs it, judged by the same four labels as a
    /// trigger group but read differently here:
    ///
    ///   已实现  the server holds state that changes with play and pushes the module's downlink from
    ///           real runtime code (never from <c>SyncChannels</c>' static table);
    ///   缺 RPC  the client names its frames and the package has a table to fill them, so the only
    ///           thing missing is server-side handling;
    ///   缺数据  the frames are named but no table in the package produces the content -- almost always
    ///           because the content is another account's data;
    ///   未知    the client side was never found, so nothing establishes what the channel carries.
    ///
    /// <see cref="Frames"/> (a repo-relative client file), <see cref="Tables"/> (design table names)
    /// and <see cref="Server"/> are the evidence, and SubsystemInventoryTests pins them against the
    /// filesystem, so a label cannot be typed in without the file that justifies it.
    /// </summary>
    internal sealed record Subsystem(
        string Module, string Name, string State, GroupSupport Support,
        string Frames, string Tables, string Server, string Symbol);

    /// <summary>
    /// Every channel pair <c>RpcChannels</c> recovered, so the generated matrix has no blank system.
    /// Ordering is the module name, matching <c>RpcChannels</c>' own layout.
    /// </summary>
    internal static readonly Subsystem[] Subsystems =
    [
        new("Achievement", "成就", "任务完成按行的 achv_trigger 解锁并累加点数；每日/每周/每月窗口到期重置，世界探索按头目战三星结算；增量轮询、单领/全领与领取记录落盘",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Achievement/AchievementRpcRequestCmd.cs", "Achievement",
            "server/src/StarTrack.Server/Game/GameSession.Achievement.cs", "HandleAchievementRequest"),
        new("Airship", "飞艇与舱室", "船阶、舱位门禁、舱室买卖/迁移/升级、船员编成、科技解锁、生产队列/收成/加速（含会计室股票投资配方）与舱室加时，活状态 sync；D-Craft 主动技能无有效配方数据，保持拒绝",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Airship/AirshipRpcServerCmd.cs",
            "AirshipUpgrade,Cabin,CabinUnlock,Cost,CrewMod,CabinTech,CabinTechGroup,CabinRecipe",
            "server/src/StarTrack.Server/Game/GameSession.Airship.cs", "HandleAirshipRequest"),
        new("APKNoti", "推送通知", "只有下行：端上收 update_noti_data 写本地推送时间，服务端从不主动发",
            GroupSupport.MissingData,
            "work/decomp/official/Game.Player.APKNotification/NotiRpcClientCmd.cs", "", "", ""),
        new("Arena", "武斗大会", "主线 106「克洛斯贝尔试验班」完成后解锁（未完成时 274 答空 784，其余请求回 4124 提示文本）；周四 06:00 赛季、每日 5 名对手与 5 次免费挑战、BC 续战（10/20/40/60）、胜 +25（战力差 ≥25000 +50、当日第 5 胜 +50）、三败锁定与 BP 刷新（上限 3、每小时 1）、全灭免费换榜、4v4 武斗编队战斗（BattleType.Arena）、排行/战绩/模拟战/奖励页领取与武斗商店（market 2，解锁后随市场同步）；武斗战绩写图鉴战绩 12–14 槽（试合/胜利/最高排名）；成就梯度 3481–3487（arena_battles 10..5000，1000 次奖励核心回路战斧 91600）与每日 9137（当日 2 次）；规则手写于 arena.json，CN 无 SPECIAL/EXTRA 与特攻/限制角色",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Arena/ArenaRpcServerCmd.cs",
            "",
            "server/src/StarTrack.Server/Game/GameSession.Arena.cs", "HandleArenaRequest"),
        new("Backpack", "背包与道具", "格子容量、物品数量与增删，触发器发奖时推 145；穿戴、装备强化、出售与工房 97 升级、99 重铸已有运行期状态与落盘，113 附魔因无属性生成表显式拒绝，115/116 次数已答",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Backpack/BackpackRpcCmd.cs",
            "Item,ItemSetting,Equipment,EqEnchant",
            "server/src/StarTrack.Server/Game/GameSession.TriggerEffects.cs", "private void ApplyItems"),
        new("Battle", "战斗", "回合时间轴、CP/EP、伤害与状态帧，由 OpeningBattleScript 按演员表逐场生成（序章、考试与训练板共用同一台 N 对 N 引擎）",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Battle/BattleRpcServerCmd.cs",
            "BattleRoleProperty,BattleScene,MobGroup,Skill",
            "server/src/StarTrack.Server/Channels/BattleChannel.cs", "RpcChannels.C2S_PlayerBattle"),
        new("BeginnerCarnival", "新人嘉年华", "七天时钟、84 条请求的完成判定与逐条领取、7 个日清礼盒；33 条由账号等级、船阶、任务状态与动作计数判定，51 条没有服务端状态或不在当前导出切片的条件显式记为不支持",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.BeginnerCarnival/BeginnerCarnivalRpcRequestCmd.cs",
            "BeginnerCarnival",
            "server/src/StarTrack.Server/Game/GameSession.Carnival.cs", "HandleBeginnerCarnivalRequest"),
        new("Camping", "露营地", "进城以外的露营场景：对话、赠礼、交易与卡普阿事件八条帧",
            GroupSupport.MissingData,
            "work/decomp/official/Game.Player.Camping/CampingRpcServerCmd.cs", "", "", ""),
        new("Challenge", "挑战关卡（世界讨伐）", "按星期开放的每日 06:00 轮换讨伐：面板同步 784、免费 3 次与游击士币阶梯购买 528→229/117、当日 BOSS 棋盘与伤害记账、" +
            "每战奖励 786（战败/撤退同样结算并释放讨伐状态）、世界/公会每日档位领奖 785 并即时回推 784 刷新按钮、" +
            "玩家/好友/公会三榜 787/788/789 读取多账号社交目录（好友榜按好友关系过滤，公会榜按同公会聚合全服当日伤害，最多 16 行、0 基名次），" +
            "每行带该账号当前出战队伍的真实快照（前 4 主力 + 4 辅助 RoleData，离线账号按存档预览生成）；" +
            "公会成员页签由客户端读取公会名册，名册按共享社交目录聚合同公会 UID 的其他账号（含自己）并带队伍/等级/战力/当日挑战伤害",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Challenge/ChallengeRpcServerCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Challenge.cs", "HandleChallengeRequestAsync"),
        new("ChatRoom", "聊天室", "公共频道轮询/发言与私聊（离线账号的私聊在下次轮询补发）、公会/团队频道；" +
            "公会频道消息写入共享公会记录（保留最近 100 条），在线成员即时收到 770，成员首次同步/入会时回放最近 50 条离线历史；" +
            "电报房（群聊）建房三种类型（公开/密码/申请制）、按标签翻页搜索与按房号搜索、申请/审批/拒绝/取消、加入/退出/踢人/解散、" +
            "改名称/广告/简介、成员与申请名单、房内聊天向在线成员广播；自己的房间在登录后首次轮询随 528 下发",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.ChatRoom/ChatRoomRpcServerCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Social.cs", "HandleChatRoomRequest"),
        new("Conquering", "连续接战", "3 波 × 9 关的 sync/NewRound/推荐队伍已接（关卡表在 conquering_CNAN）；客户端 SystemSwitcher 没有 PlayerConquering，panel_conquering 被 CanPanelOpen 拒绝（系统未开放），战斗/队伍编辑/奖励也因敌方 roles/levels 无设计表来源显式拒绝",
            GroupSupport.MissingData,
            "work/decomp/official/Game.Player.Conquering/ConqueringRpcRequestCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Conquering.cs", "HandleConqueringRequest"),
        new("Currency", "货币", "钱包按账号存：触发器加钱后推 Update，重启后仍在",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Currency/CurrencyRpcServerCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.TriggerEffects.cs", "private void ApplyCurrency"),
        new("Dungeon", "地下空间", "公开列表→选层→进入/退出与楼层内全套交互：26 个 section 按 event_dungeon 的 passLimit 连续切分，每区一套内置楼层（五层攀爬+单间首领；/tool/dungeon 可换层、改节点、改每层敌人等级、改怪组、改木箱掉落池，保存即热生效）；" +
            "怪→229 开战、胜后 514 移除并按怪组结算击杀，采集→515+258 发米拉，木箱→278 按难度池发礼盒，入口→257 下一层 / 末层 259 结算（S–D 评级与米拉，首获 S 记入远征许可）；" +
            "地城内道具回复（8→264+145）、魔法（16→272）、命令·编队重排（23→532）、22/24/33/18/21 已接；战后 HP/EP 按千分比在面板池与战斗池之间带入回写；" +
            "楼层动态锚点默认空置，运营把某层锚点的 kind 改成 1（怪）/2（采集）并填 sid 后随 SectionFloorInfo \"6\" 下发，客户端在该坐标直接生出对应对象；" +
            "扫荡券在 26 个 section 全为空、简易战斗（19）客户端无调用点故不做；破箱伏兵（\"38\"）无原服清单、断线重连（20）未接",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Dungeon/DungeonRpcCmd.cs",
            "DgnInstance,DgnSection,DgnMobAI,DgnResult,DgnTimeSetting,DgnBreakBox,EventDungeon",
            "server/src/StarTrack.Server/Game/GameSession.Dungeon.cs", "HandleDungeonRequest"),
        new("EndlessTower", "无尽之塔", "sync 报出 group 0，客户端才把这一塔画进列表（CheckTowerOpen 只认 IsGroupOpend，其余分支落到 2020 已过期的 cron 日期上返回“不显示”）；" +
            "八格编队与四组站位按账号落盘，改队回包把服务器真正留下的那队原样 echo；" +
            "钥匙是 4096 那行普通体力，缺省 5/上限 15/每 900 秒回一只，累加按客户端 Energy.Refresh 的算法在读取时算；购买按 progressive_data 第 1 行定价（50 魔石/把），钱包不够回 7；" +
            "进层回 0 并推 229，客户端 117 取帧后由 tower:{层} 的编成开战（前 4 人上场，后 4 格是替补位）；" +
            "结算按与探索/训练同一条星级规则发 3 颗星，首通发 quest 礼盒一次、每层另发行内奖励（米拉），任务置 Completed 后端上 browse 链自然开下一层；" +
            "三星可扫荡，发 wipeOutGift（第 80 层起含 type-4 未鉴定武器/防具池，按池均匀抽）" +
            "——层表可热更：内嵌前 100 层，Tower:Data 覆盖文件按时间戳重读，101 层起没有行，端上按上一层未完成自然锁住",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.EndlessTower/EndlessTowerRpcReqCmd.cs",
            "EndlessTower,Energy,ProgressiveData,Trigger,Quest,MobGroup,Achievement,Giftbox,ItemDrop,Cron",
            "server/src/StarTrack.Server/Game/GameSession.EndlessTower.cs", "HandleTowerRequest"),
        new("Energy", "体力", "AP/体力池与上限，触发器与训练扣减后推 Update",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Energy/EnergyRpcServerCmd.cs", "Energy",
            "server/src/StarTrack.Server/Game/GameSession.TriggerEffects.cs", "private void ApplyEnergy"),
        new("EventDungeon", "活动副本", "公开活动列表（16 条 event_dungeon）供 PanelDungeonSelect 建页；私有活动/邀请/解锁/开战/购买次数的请求方法在客户端没有调用点，PlayerEventDungeon.OnClientCmdReceived 只处理 18/40/48，41 也没有 UI 调用，属于本 build 的死协议；公开列表+选层+进入已完成",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.EventDungeon/EventDungeonRpcCmd.cs", "EventDungeon",
            "server/src/StarTrack.Server/Game/GameSession.EventDungeon.cs", "HandleEventDungeonRequest"),
        new("Expedition", "远征", "同步/派遣/取消/收取与许可名单；完成率按队伍战力/推荐战力推导，奖励按确定列表 + itemdrop 单抽，EXP 给队员。许可 = 船阶舱位 + 地城 S 评价：任一非训练地城区域（8/101 除外）在某一难度档（普通/困难/梦魇）拿过 S 才开放该档远征，534 名单即最终口径",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Expedition/ExpeditionRpcServerCmd.cs",
            "Expedition,ItemDrop",
            "server/src/StarTrack.Server/Game/GameSession.Expedition.cs", "HandleExpeditionRequest"),
        new("Exploration", "探索与进城", "已开城市与地图、NPC 标记的领取门禁，进城后按行推 257",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Exploration/ExplorationRpcServerCmd.cs",
            "ExplorationCity,DistrictEvent,WorldEvent",
            "server/src/StarTrack.Server/Game/GameSession.EarlyMainline.cs", "S2C_PlayerExploration"),
        new("Friend", "好友", "跨账号好友世界（work/social.json）：名册/申请/等待三态名单、接受/拒绝/取消/删除/批量删除、" +
            "黑名单（按名拉黑、按 uid 解除）、按行动代号查人（查到即自动发申请）、查玩家资料（武斗大会同款玩家信息）、助战者名单取自好友；" +
            "/tool/accounts/clone 从一份存档复制新账号（新行动代号唯一），/debug/social 可让离线账号发申请/聊天/挂导师，在线账号收到 546 邀请推送",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Friend/FriendRpcServerCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Social.cs", "HandleFriendRequest"),
        new("Gacha", "抽卡", "活卡池按行窗口筛出并有点位的池子才给（5→6 排成端上自己那套 (order,id) 序）；抽那一刀（1→2）按该行自己的 price/number 收费、按 rarity_ratio 与 role_ratio 两级加权发号，保底盒抽满才开 7→8 的兑现，台账进 4/13 并落 save_gacha_*；预告抽与介绍信抽仍按 WrongGachaMethod 拒；" +
            "名册已经超过容量时抽那一刀在扣费与发号之前拒（errno 7，1.2.8 的客户端没有任何一处读它）；" +
            "抽卡成功同时结算支援提示 9004（它的完成行在客户端只接了战斗目标取消），但不开 9010——结果页没有 确认 引导板，9010 一挂起就只有 返回 会被点亮",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Gacha/GachaRpcCmd.cs", "Gacha,GachaBox,GachaMethod",
            "server/src/StarTrack.Server/Game/GameSession.Gacha.cs", "HandleGachaRequest"),
        new("General", "账号元数据与教学", "教学页码由真实推送驱动，一帧一页：开场战斗四页 7/8/32/38 与面板说明书同走 528；" +
            "272 面板教学上报按 story-mainline.json 的 panel_tutorials 查书，首次打开补推后续页（编成 15→30→16 三页 1/3–3/3）" +
            "并回 512 让客户端那份只存在于内存的已读字典记住，已读集合落 save_tutorial；昵称已落库，最后登录等仍是 256 回包里的常量",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.General/GeneralRpcServerCmd.cs", "Tutorial",
            "server/src/StarTrack.Server/Game/GameSession.cs", "TutorialUi"),
        new("GiftPackage", "礼包直购", "端上没有 Game.Player.GiftPackage 这个模块，channel 是从哈希字典里恢复出来的",
            GroupSupport.Unknown, "", "", "", ""),
        new("Gm", "GM 指令", "调试指令当场执行并回执，不写账号状态",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Gm/GmCmdDefine.cs", "",
            "server/src/StarTrack.Server/Channels/GmChannel.cs", "RpcChannels.C2S_PlayerGm"),
        new("Guild", "公会", "公会实体落盘在共享社交存储：设立、退会/解散、公告与募集、六个职位名、公会等级与 13 项车间科技跨账号共享，" +
            "发动数受当行 activeCap 限制、每名成员有独立的本地日捐献次数并按 guild_level 的 currencyToXp 扣钱包；" +
            "成员名册、申请列表（20 人上限、按公会等级 memberCap 控人数）、搜索与公告同步真实多账号，" +
            "支持申请/取消、审批/拒绝、踢人、任命/降职/转让会长、退会/解散；每名成员带真实队伍快照、等级/战力与当日挑战伤害；" +
            "公会日志随 GuildInfo.log 下发并记录创建、审批入会、退会/踢人、职位调整/转让、捐献/科技开关、公告/招募与职位名修改，最多保留 60 条，在线成员收到 580 增量；" +
            "装备工厂那 8 组永远停在 0 级（每行 lockLv 99，而公会封顶 6级）其捐献也一并拒",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Guild/GuildRpcServerCmd.cs", "Guild,GuildBuildEquip",
            "server/src/StarTrack.Server/Game/GameSession.Guild.cs", "HandleGuildRequestAsync"),
        new("Level", "等级与经验", "账号等级与经验条，触发器给经验后推 512 段",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Level/LevelRpcServerCmd.cs", "Level,LevelIval",
            "server/src/StarTrack.Server/Game/GameSession.TriggerEffects.cs", "private void ApplyExperience"),
        new("LimitedReward", "限时奖励", "每日 12:00–14:00 与 18:00–20:00 各领 50 AP，领取时间按行落盘",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.LimitedReward/LimitedRewardRpcRequestCmd.cs", "LimitedReward",
            "server/src/StarTrack.Server/Game/GameSession.LimitedReward.cs", "HandleLimitedRewardRequest"),
        new("LoginBonus", "登录奖励", "group 2 的 1120 天日历：已领天数与每日一次的领取按账号存，奖励经邮件落到收件箱",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.LoginBonus/LoginBonusRpcCmd.cs",
            "LoginBonus,Mail,Giftbox",
            "server/src/StarTrack.Server/Game/GameSession.LoginBonus.cs", "ClaimLoginBonus"),
        new("Mail", "邮件", "收件箱的领取/全部领取/删除/全部删除与未读计数，附件按礼盒发钱物角色并随账号落盘",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Mail/MailRpcCmd.cs", "Mail,Giftbox",
            "server/src/StarTrack.Server/Game/GameSession.LoginBonus.cs", "HandleMailRequest"),
        new("Mall", "商城", "goods_dic 就是货架：MallData.SetData 先清空再只按这一帧重建页面，没进帧的行不是售罄而是看不见；" +
            "42 行里这台服务器能上架的是货币 1（游击士币=Cash）且盒子只含 1/2/3 型的 8 行——货币 0 要 Bili/Mars SDK，" +
            "客户端自己就不发请求；含 4 型掉落没有名单；trigger_id 与 bonus_mail_id 存在 GoodsData 里而端上没有读它们的地方，" +
            "卖了等于收了钱只交付半个盒子；" +
            "时段自己判（yyyyMMddHHmm 配 ServerClock 的 +8 墙钟；客户端只把 EndTime 格式化进倒计时，IsAvailable 在解析时就恒为 true），" +
            "2020 年就关掉的那批因此不再上架；times_limited 的 0 是“不限”而非“零件”（SetAmount 走 else 分支），" +
            "reset_type 端上不读，所以计数按终身累计落盘；" +
            "购买一次一件，第二个 int 是客户端自报的 BuyTimes（RunPay 传的就是它），与服务器记录不符就回 1028 让它重新同步；" +
            "错误帧的第二个 int 会在挑文案之前拿去查 goods_dic 并解引用，所以只有当下仍在架的行才带 rowId，1027/1029 只带 errno；" +
            "登录第 143 步等这一帧、255 又是它的中断码，因此 sync 永不回 65535",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Mall/MallRpcRequestCmd.cs", "MallForm,Giftbox",
            "server/src/StarTrack.Server/Game/GameSession.Mall.cs", "HandleMallRequest"),
        new("Market", "交易所", "特售商店：货架不在任何客户端设计表里，272/273/274 的 MarketShop JSON 就是库存本身；" +
            "四行固定（传说★咪西箱/自动扫荡券/回避2/粗碎岩盐）+ 一A一B两C轮换，首次货架取 CN13 14:47 实拍，" +
            "刷新价取 progressive_price 的 10/20/…/300 BC，09:00/18:00/00:00 自动换货；" +
            "购买按 cost_id 扣币/扣物并递减 buy_limit，售罄后拒绝",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Market/RoleMarketRpcServerCmd.cs",
            "", "server/src/StarTrack.Server/Game/GameSession.Market.cs", "HandleMarketRequest"),
        new("MonsterBook", "图鉴", "已遇台账由战斗编成写入（mob_ids 就是 book_tabs 那侧的 role id），256/257/258 三段照客户端各自的位置读法回；" +
            "1283 张怪物页只有 Param1==1 的 134 张会因一次已遇就展开内容并计入记录数，其余 1149 张要观察而观察在 1.2.8 没有任何写入路径，" +
            "战绩 15 格只填有记录来源的两格",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.MonsterBook/MonsterBookRpcServerCmd.cs", "Booktabs",
            "server/src/StarTrack.Server/Game/GameSession.MonsterBook.cs", "HandleMonsterBookRequest"),
        new("Notification", "通知", "通知队列与已读：Sync/Add/Remove/Read 四帧按账号落盘，Add/Remove/Read 回 " +
            "Update 18，未读位随存档保留；a_notification_enabled 由服务端执行（端上 ModifyNotificationAction " +
            "只有解析器没有执行器），行里的 id 必须是 notification 表的真行，否则整行拒",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Notification/PlayerNotification.cs", "Notification",
            "server/src/StarTrack.Server/Game/GameSession.Notification.cs", "HandleNotificationRequest"),
        new("Orbment", "导力器", "每角色每槽的晶片 sid 与阶级已落 SQLite，五条请求逐项照 TestInsertQuartz 拒",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Orbment/OrbmentRpcServerCmd.cs", "Orbment,Quartz",
            "server/src/StarTrack.Server/Game/GameSession.Orbment.cs", "HandleOrbmentRequest"),
        new("ProgressiveData", "累消累充", "服务端只持有账号真正踩过的那一行：无尽之塔的钥匙购买每买一次把 progressive_data 第 1 行推进一格，" +
            "面板用它当价格档位；sync 与 update 的回包都只有一个字符串、没有错误位，所以 update 即使对没有进度的行也要回一行 0，" +
            "否则塔面板的加载标志会一直挂着；包里其余三行在这个端上没有任何读取方，所以不替它们编进度",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.ProgressiveData/PlayerProgressiveData.cs",
            "ProgressiveData,ProgressivePrice",
            "server/src/StarTrack.Server/Game/GameSession.ProgressiveData.cs", "HandleProgressiveRequest"),
        new("Quest", "任务", "任务状态机：接受/推进/结清按触发行走，257/258/530 都从存档推",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Quest/QuestRpcServerCmd.cs", "Quest,QuestGuide",
            "server/src/StarTrack.Server/Game/GameSession.EarlyMainline.cs", "S2C_PlayerQuest"),
        new("Raid", "联战", "共斗大厅：建房/搜房/加入/离开/踢人/改房/两人编成(职业+前锋/辅助)/准备与开战，" +
            "房间变更向在线成员推 512 sync_roominfo；开战扣全员关卡 AP（10/20/30）并各推 229 进入自己的 BOSS 战，" +
            "胜利按 raid 表 boxWin 发共斗徽章(货币 87，推定)；关卡等级/怪物编成/奖励可用 work/raid-config.json 覆盖",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Raid/RaidRpcRequestCmd.cs", "RaidForm,Text",
            "server/src/StarTrack.Server/Game/GameSession.Raid.cs", "HandleRaidRequestAsync"),
        new("Ranking", "排行榜", "五个榜单（战力 / 游击士等级 / 米拉 / 角色星数 / 角色等级）从共享社交目录现算排名：" +
            "目录覆盖所有有存档的账号（在线会话刷新、登录后从存档补齐、克隆时登记），每榜第 0 条是端上只读分数的榜首行，" +
            "第 1 名起给出 rank+score 与 RankingSyncData（uid/ptype/pid/tbp/updatetime/playername/alv）；" +
            "请求者自己的那一行 uid 回 \"1\"，端上才会把 我的排名/我的分数 点亮；rids 没有数据来源，不下发",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Ranking/RankingRpcRequestCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Social.cs", "HandleRankingRequestAsync"),
        new("Redeem", "兑换码", "一条 Redeem 帧：码与内容表不在包里，由运营后台发",
            GroupSupport.MissingData,
            "work/decomp/official/Game.Player.Redeem/RedeemRpcCmd.cs", "", "", ""),
        new("Referee", "邀请与推荐", "导师/学生关系建模在同一份社交世界：272 回 784 后推 786 学生名单（含待审批申请）与 785 我的导师卡；" +
            "按行动代号申请导师、接受/拒绝申请、移除学生或我的导师、取消申请、领取奖励（按当前账号等级推进 state 并推 1296，" +
            "导师礼包表未导出所以不发道具）；移除导师记 300 秒冷却，冷却中 785 把剩余秒数写进 removeReferralCD，" +
            "申请者在导师接受前显示 \"apply\"",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Referee/RefereeRpcServerCmd.cs", "",
            "server/src/StarTrack.Server/Game/GameSession.Social.cs", "HandleRefereeRequest"),
        new("Role", "角色", "名册、等级、属性与队伍顺序；261 喂号按 role_training 收费并把经验喂给 base，" +
            "可喂的号由 role 行自己的 ConsumeOnTrain 位决定（UIRoleList.cs:336 灰置的就是这一位，context 6 那 " +
            "178 只——51-59、71-79、81-86、92-98 起——能解雇但不能喂），被吃的号连同其回路/装备退回背包；" +
            "等级与经验落盘；阵形编成按队落盘——266 写进 save_deployment（每队八个数），登录同步按 TeamBoards 补齐五行，" +
            "263 选的队记在 save_player.team_select，重登回到同一块板；编队成员本身仍从名册推出来、不落库，561 按行推；" +
            "264 扩容按端上自己那两档收游击士币（角色面板 1 档 5 格 70 币、抽卡面板 2 档 10 格 140 币），" +
            "两档都走同一条 times 规则，容量与 grant 一起落盘，520 回的是加过之后的 base 而不是含 grant 的" +
            "总数（端上自己把 grant 加回去），#33；" +
            "265/272 解雇按 role 行自己的 Disband 列付米拉（面板预览加的就是同一列），门禁是 role_consume_context " +
            "的 ConsumeOnDisband 位，没有该位的号一律整单拒；批量那一刀不受手选的 10 只上限约束（GameSession.RoleDisband.cs）；" +
            "260 锁定存服务端自己的一份 locked：260 是一批边而不是单次意图（三个面板都先改自己那份再 diff 发送），" +
            "516 原样回一个只含本账号有的号的字典（端上 HandleServerSetLocked 直接索引 RolePool，多回一个就抛），" +
            "locked 与等级一起落盘、561/563 整卡刷新时一并带上，261 的喂位与 265/272 都读它（TrainingRule.cs:225、" +
            "DisbandRule.cs:107，被喂的 base 那一只锁不锁都能练）；" +
            "274 归还按端上自己那五族 walk 复算同一条 gift id 换算再付：800 游击士币（cost 行 40000）扣掉、" +
            "号退役、等级/装备/回路三族的 giftbox 行落进钱包与背包（回路族按九种 OrbmentLinkType 分两条阶梯），" +
            "礼盒表由 work/export_role_return.py 导出；付之前把 领取 自己那两道门禁也复算一遍——这一号的回路" +
            "或穿戴要退回的仓库已满（HasAnyQuartz/HasEquipmentItem 与 IsBackpackFull(2)，UIRoleReturn.cs:268-279、" +
            "862-873，msg 7624）或名册已过 MaxNumber（IsRoleOverflow，PlayerRole.cs:1305-1314，msg 83）都整单拒，" +
            "读的就是 BackpackRows.cs 推给端上的那一行（#37）；碰到「按张吐回 Lv1 角色本体」那条阶梯整单拒" +
            "（#33 未决的实例模型），阶梯点不出任何一项时也拒——那是端上自己 Confirm 按钮灰掉的那种情况；工房族与" +
            "属性族读的两个池子本服务端不发同步，端上此刻也是空的，所以两族不点名；拒时只回 566 [0] 一帧，" +
            "274 不置任何闩。剩下的缺口按序登记在 #36；" +
            "268 辅佐编成按 kizuna_unlock/base_addition/kizuna_group 校验并落盘 save_kizuna，524 回 " +
            "KizunaModifyData（score_list 是成员面板战力），登录与 561 整卡都带 kizuna_members/_score/" +
            "_group_id/_assist；被辅佐角色按成员战力表加 STR/DEF/ATS/ADF 百分比，搭出的组合技在开战按被动状态" +
            "落给被辅佐者本人；辅佐官与持有辅佐官的角色按端上规则不能当喂料/觉醒材料/解雇/归还/上队" +
            "（GameSession.Kizuna.cs、KizunaTables.cs、RoleStats.cs；数据由 work/export_kizuna.py 与 " +
            "export_battle_timing.py 导出）",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Role/RoleRpcServerCmd.cs",
            "Role,RoleAttributeBonus,RoleModelInfo,RoleConsumeContext,Kizuna,KizunaGroup,KizunaBaseAddition,KizunaUnlock",
            "server/src/StarTrack.Server/Game/GameSession.Kizuna.cs", "HandleRoleModifyKizuna"),
        new("RoleShop", "角色交换店", "273 按合并后的 role_shop 表（CNAN 覆盖 base，128 行）回可兑换的行 id，" +
            "已持有的角色不再列出；272 按行价先扣该角色的魂道具、缺口用当前页签的兑换券补（页签 0 是 1000、" +
            "页签 1 是 999，SystemDefine 15/16），扣款后把角色连同 561/514/145/522 整套帧推出再回 528 [roleID]；" +
            "兑换数量取 UICharExChangeCount 的 inviteCount（一次可换多只），价格×数量、每个副本各占一个名册位；" +
            "重复角色、名册空位不足与未知角色整单拒，回 65535 [142] 让端上弹 200002911。" +
            "数据由 work/export_role_shop.py 导出",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.RoleShop/RoleShopRpcServerCmd.cs", "RoleShop",
            "server/src/StarTrack.Server/Game/GameSession.RoleShop.cs", "HandleRoleShopRequest"),
        new("Session", "会话", "心跳与断线通知，是登录链路上唯一必须秒回的一帧",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Session/SessionRpcCmd.cs", "",
            "server/src/StarTrack.Server/Channels/SessionChannel.cs", "RpcChannels.C2S_PlayerSession"),
        new("Shop", "商店", "按店出货、库存计数与落盘，购买/卖耀石都走同一张 Shop 表；263 UseApItem 按 " +
            "ap-items.json（行动力回复 19995..19998，trigger 995..998 的 +5/+10/+25/+50 与自消耗）补 AP、" +
            "扣道具，超 cap_max 9999 只用到够为止并回 Message 1（端上弹 75）；264 回今日已购次数 + 1，" +
            "262 按 CN progressive_price 阶梯（50/150/200/250/300/350/400/500/600/700/800，之后 800）扣游击士币、" +
            "+100 AP 并推新次数（每日 06:00 重置，落盘 save_player.ap_buy），满 AP 回 Message 1（端上弹 76）；" +
            "注意这里的 264 与角色通道的 264 扩容同号不同事（见「角色」一行）。" +
            "QuickShop 无发送点，Store 只影响客户端入口",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Shop/ShopRpcServerCmd.cs", "Shop",
            "server/src/StarTrack.Server/Game/GameSession.Shop.cs", "HandleShopRequest"),
        new("StarPlate", "星盘", "角色详情里的星盘：盘面按 uid 下发，开 LINE 扣 star_plate.openSlotCostId（654 条里 554 条是 item 3067 ×1，其余 100 条是空 cost 行＝免费），换 LINE 只认已开的组；星石槽位/属性合计与 LINE 技能的战斗属性已接（选中线按 activeSlot 元素合计选等级，未选线走 LINE1 Lv1 基线）",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.StarPlate/StarPlateServerRpcCmd.cs", "StarPlate",
            "server/src/StarTrack.Server/Game/GameSession.StarPlate.cs", "HandleStarPlateRequest"),
        new("StarStone", "星石", "星石是 class16 实例道具（bag 16 + attr.star_stone），镶嵌/取下/强化（cmd3）已接，插槽按槽元素与 insertGroup 校验；词条按 rank 阶梯掷一次存下来",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.StarStone/StarStoneServerRpcCmd.cs", "StarStone",
            "server/src/StarTrack.Server/Game/GameSession.StarStone.cs", "HandleStarStoneRequest"),
        new("Status", "状态异常", "状态池按回合走：513 落池、515 推进、514 到期、517 结清，属性类状态同时改面板",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Status/StatusRpcServerCmd.cs", "StatusContext,StatusGroup",
            "server/src/StarTrack.Server/Game/BattleStatuses.cs", "S2C_PlayerStatus"),
        new("TrainingEvent", "训练", "阶段解锁与 AP 花费，对手物种与等级取该关自己的 role 行（LevelManual），" +
            "Execute 之后回 21 结清战斗；扫荡按 ap×次数 + 道具 98×次数收费，按次数发 rush_gift；" +
            "17 关战斗板按角色练到几级决定开不开（每关的 winnableAt 由清单给出），号还练不到那一档时在扣 AP 前拒；" +
            "另 8 关（1012、1014–1020）练到曲线封顶也开不了，但缺口不在输出那一刀：水艺 100059 打的是 " +
            "ADF（800255 87／800063 27／800165 57，都远低于 DEF 572／187／252），Lv30 的 ATS 88 也能出 " +
            "559／739／1089，只是要 16／4／5 次施法，而三只 boss 都一拍拿掉 3562／1235／2262，把封顶那档 " +
            "1190 HP 的我方直接清空——录像里的同类板（战斗(10)＝1012，CN08 f_0184）是四人队打的" +
            "（HP 563–7585、伤害 1625），" +
            "缺的是队伍人数与 build（#26 招募、#11/#18 回路与装备），#32 按此结案；" +
            "每板只送一只，而录像数出来是 2–6 只混种（#13）",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.TrainingEvent/TrainingEventRpcRequestCmd.cs",
            "TrainingEvent,RoleTraining",
            "server/src/StarTrack.Server/Channels/TrainingEventChannel.cs", "RpcChannels.C2S_PlayerTrainingEvent"),
        new("Trigger", "触发器", "剧情行的执行：按行改账号状态并推对应 channel，跑不了的行拒",
            GroupSupport.Implemented,
            "work/decomp/official/Game.Player.Trigger/TriggerRpcServerCmd.cs", "Trigger",
            "server/src/StarTrack.Server/Channels/TriggerChannel.cs", "RpcChannels.S2C_PlayerTrigger"),
    ];

    /// <summary>The channels the gate actually routes, and the subset answered from the static table.</summary>
    internal static ISet<int> RoutedChannels() =>
        ChannelRegistry.Build(Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance,
                StarTrack.Server.ServerMode.Development)
            .Select(channel => channel.Index).ToHashSet();

    internal static ISet<int> StaticSyncChannels() =>
        SyncChannels.Bind().Select(channel => channel.Index).ToHashSet();

    /// <summary>Why this row is not expressible; empty means every group it turns on has a verdict.</summary>
    internal static IReadOnlyList<string> RowRefusals(JsonElement row)
    {
        var refusals = new List<string>();
        foreach (var field in EnabledGroups(row))
        {
            var spec = ActionGroups.Concat(ConditionGroups).FirstOrDefault(group => group.Field == field);
            // A column the tables do not list is refused rather than played as a no-op: that is what
            // makes the next export widen the matrix instead of quietly losing a story beat.
            if (spec is null) refusals.Add($"{field}:未登记");
            else if (!spec.Expressible) refusals.Add($"{field}:{spec.Support}");
        }

        // status 1 is Unstartable. The client derives it from the quest's own qualify row; this server
        // does not model qualify state, so the row is expressible but reads false (see QuestHolds).
        // The one shipped row that uses it (90783, quest 9078's qualify) has no action of its own.
        if (row.Flag("c_quest_enabled") &&
            (row.Number("c_quest_ctype") is not (1 or 2 or 3 or 4) ||
             row.Number("c_quest_status") is not (1 or 2 or 3 or 4)))
            refusals.Add("c_quest_enabled:未支持的 ctype/status");
        if (row.Flag("a_level_xp_enabled") && row.Numbers("a_level_xp_types").Any(type => type is not (0 or 1)))
            refusals.Add("a_level_xp_enabled:未支持的 xp type");
        if (row.Flag("a_role_enabled") && row.Numbers("a_role_type").Any(type => type is not (0 or 3)))
            refusals.Add("a_role_enabled:未支持的 role type");
        if (row.Flag("a_giftbox_enabled") && !GiftIsModelled(row.Number("a_giftbox_id")))
            refusals.Add("a_giftbox_enabled:礼盒内容未建模");
        // An enabled notification group with no id, or an id the client's own notification table
        // cannot draw, would run as a silent no-op on a panel the player never sees.
        if (row.Flag("a_notification_enabled") &&
            (NotificationIds(row) is not { Length: > 0 } ids || !ids.All(NotificationTables.HasRow)))
            refusals.Add("a_notification_enabled:通知 id 不在表内");
        return refusals;
    }

    /// <summary>The group columns this row turns on, whether or not the capability tables know them.</summary>
    private static IEnumerable<string> EnabledGroups(JsonElement row) =>
        row.EnumerateObject()
            .Where(property => (property.Name.StartsWith("a_") || property.Name.StartsWith("c_")) &&
                               (property.Name.EndsWith("_enabled") || property.Name.EndsWith("_enable")) &&
                               property.Value.ValueKind == JsonValueKind.True)
            .Select(property => property.Name);

    /// <summary>
    /// Pure data, no account state: whether the executor could express this row at all. A row naming a
    /// group this file does not list is refused too, which is what keeps a future export column from
    /// being played as a no-op.
    /// </summary>
    internal static bool RowIsExpressible(JsonElement row) => RowRefusals(row).Count == 0;

    /// <summary>What <c>work/build_status.py</c> reads. Sorted by id so two runs are byte-identical.</summary>
    public static string CapabilitiesJson() => JsonSerializer.Serialize(new
    {
        actionGroups = ActionGroups.Select(G),
        conditionGroups = ConditionGroups.Select(G),
        subsystems = Subsystems.Select(G),
        hardcodedNodes = HardcodedNodes.Select(node => new
        {
            what = node.What, file = node.File, symbol = node.Symbol, batch = node.Batch,
            blocks = node.Blocks,
        }),
        triggerRows = Triggers.Values.Select(row => new
        {
            id = row.Number("id"),
            refusals = RowRefusals(row),
        }).OrderBy(r => r.id),
        // Not a refusal: the executor expresses an a_battle_enable row, and BattleIsStartable is what
        // keeps the client off a loading screen. The matrix needs the same fact to name the boards it
        // cannot staff, so the list travels here rather than being re-typed in Python.
        battleCasts = OpeningBattleCast.StaffedBoards(),
        // A training board is staffed by its own rows now, but "staffed" and "the only build the account
        // has can finish it" are two facts, and the matrix needs both to tell a missing cast from a board
        // the missing character level line keeps shut.
        trainingBoards = TrainingBoards(),
        // Neither of the two registries can describe Pandora: it has no channel, so Subsystems would
        // report a phantom uplink, and its pages are HTTP documents rather than exported rows, so
        // triggerRows cannot name them. What the matrix needs is the tree the client is sent.
        pandora = PandoraFacts(),
    });

    /// <summary>
    /// The static HTTP tree behind the 地域活动 panel. Because every page is empty, the only claims left
    /// to make are about the transport: the eight URLs the client concatenates have to resolve, each
    /// body has to be a single line its reader can see, and no version file may be empty.
    /// </summary>
    private static object PandoraFacts()
    {
        var documents = PandoraTree.Documents.Select(document => new
        {
            path = $"{PandoraTree.RequestPath}/{document.Path}",
            contentType = document.ContentType,
            // The client reads the data files with File.ReadAllLines(path)[0], so a body that wraps is
            // a body the panel cannot see. Bytes served is the fact the report can check that against.
            bytes = Encoding.UTF8.GetByteCount(document.Body),
            singleLine = !document.Body.Contains('\n'),
            // Rows is the content claim, and it is the one the matrix must show as zero: a banner here
            // would be authored, not extracted, and CN03 f_0161 turned out to be quick-bar UI.
            rows = document.Path.EndsWith(".json")
                ? JsonDocument.Parse(document.Body).RootElement.GetProperty("rows").GetArrayLength()
                : (int?)null,
        }).OrderBy(document => document.path).ToList();

        return new
        {
            prefix = $"{PandoraTree.RequestPath}/",
            edition = PandoraTree.EditionSuffix,
            evidence =
                "PandoraManager.cs:202-205,267-281 主城一加载就发这 8 个 GET（PanelQuickBar.cs:498-502 " +
                "的 Init 只挂事件不发请求），地址由 PatchServerInfo.PandoraPath 直接拼接，空版本号是硬" +
                "错误（PandoraManager.cs:470，代价 20 次重试）；四页一律空表：APK 里没有 pandora 内容，" +
                "CN03 f_0161 的「限时领取行动力／领取」是 PanelQuickBar 内嵌的 UIApRecharge 部件" +
                "（按钮按 LimitedRewardUtil.IsRewardReceiveable 切换，UIApRecharge.cs:58-81；CN08 f_0038 " +
                "同一块文字没有按钮），不是 pandora_action 行",
            documents,
        };
    }

    /// <summary>
    /// The party the matrix judges a board with: the two characters the prologue leaves the account
    /// owning, which is exactly the 纳哈特 + 克洛伊 pair CN03 films on 战斗(1). A one-character scan
    /// would grade every board against a party no record shows (#13, #32).
    /// </summary>
    private static readonly int[] ScanParty = [StarterData.StarterRoleId, StarterData.PrologueRoleId];

    /// <summary>The scan party composed at one level, keyed by board order the way the script reads it.</summary>
    private static IReadOnlyDictionary<int, BattleTiming.Growth> ScanStats(int level)
    {
        var progress = new PlayerProgress();
        return ScanParty.Select((roleId, order) => (order, roleId))
            .ToDictionary(entry => entry.order,
                entry => RoleStats.Compose(progress, entry.roleId, level));
    }

    /// <summary>The board a stage runs for the scan: its row-derived roster and the two-character party.</summary>
    private static OpeningBattleCast.Cast ScanCast(int stageId,
        EarlyMainlineData.TrainingBoard board)
    {
        var row = Triggers[Training[stageId].Number("trigger")];
        var group = row.Number("a_battle_mob_group");
        var scene = row.Number("a_battle_scene");
        var level = BattleTiming.CurveOfRole(StarterData.PrologueRoleId).LvMin;
        var partyLevels = ScanParty.ToDictionary(roleId => roleId, _ => level);
        // The scan grades the shipped default board -- the embedded library (the filmed 1002-1006
        // overrides and the exported seeds are one record shape now), or the stage's own single
        // icon-named anchor when the library has no row for it. Caps reports shipped content, not a
        // runtime customization, so it reads the library directly rather than the live operator overlay.
        if (BoardLibrary.For($"training:{stageId}") is { } roster)
            return BoardLibrary.BuildCast(roster with { MobGroup = group, Scene = scene },
                ScanParty, partyLevels, reward: "");
        return TrainingBattleCast.BuildBoard(group, scene, [board.RoleId], board.Level,
            ScanParty, partyLevels, reward: "");
    }

    /// <summary>
    /// Each battle stage's board -- the enemy column its own row plus the frames name -- and the
    /// character level that empties it.
    /// </summary>
    private static IReadOnlyList<object> TrainingBoards()
    {
        // The ceiling the report names when a board stays shut: the party's own curve row, not a number
        // typed into the generator. Both prologue characters share level group 116, so one walk serves
        // the pair.
        var curve = BattleTiming.CurveOfRole(StarterData.PrologueRoleId);
        return Training.Values
            .Select(stage => (stage: stage.Number("id"), trigger: stage.Number("trigger"),
                              board: TrainingBoardOf(stage.Number("id"))))
            // Chapter 1's boards live in the operator overlay, not the embedded library. The caps
            // report grades shipped content -- the library default -- so a stage the library does
            // not seed is not scanned even though its row now names an icon anchor.
            .Where(entry => entry.board is not null
                && BoardLibrary.For($"training:{entry.stage}") is not null)
            .OrderBy(entry => entry.stage)
            .Select(entry =>
            {
                var cast = ScanCast(entry.stage, entry.board!);
                return new
                {
                    stage = entry.stage,
                    trigger = entry.trigger,
                    group = Triggers[entry.trigger].Number("a_battle_mob_group"),
                    scene = Triggers[entry.trigger].Number("a_battle_scene"),
                    role = entry.board!.RoleId,
                    level = entry.board.Level,
                    enemies = cast.Enemies.Select(member => member.RoleId).ToList(),
                    // Whether the board fields more than its own row's single anchor: the calibrated
                    // prologue boards and the seeded multi-enemy boards do, the rest stay one-strong.
                    filmed = cast.Enemies.Count() > 1,
                    winnable = BoardBalance.Clearable(cast, ScanStats(curve.LvMin)),
                    winnableAt = LevelThatClears(cast, curve),
                    levelCap = curve.LvMax,
                    forecast = BoardForecast(cast, curve.LvMax),
                };
            }).ToList();
    }

    /// <summary>
    /// What the party at its own curve ceiling does to this board, and what the board does back --
    /// counted against the front of each side, the two units the engine's focus fire actually pairs up.
    /// A board that no level opens needs a reason with numbers in it, because the naive one -- "the
    /// swing is floored" -- is testable and false: the free water art 100059 reaches the enemy's ADF,
    /// which is a fifth of its DEF. What stays missing on the boards CN08 filmed is the party build:
    /// the record shows a four-strong team at 2521-7585 HP, and an account with two characters and an
    /// empty orbment fields neither the number nor the art (#32).
    ///
    /// The art column is evidence, not a promise: the training replay has no art path, so nothing here
    /// claims the server can cast it.
    /// </summary>
    private static object BoardForecast(OpeningBattleCast.Cast cast, int ceiling)
    {
        var stats = ScanStats(ceiling);
        var playerMember = cast.All.First(member => member.Player);
        var player = stats[playerMember.Order];
        var front = cast.Enemies.First();
        var mob = BattleTiming.MobGrowth(front.RoleId, front.Level);
        var common = BattleTiming.SkillOf(player.CommonAtk)!;
        var art = BattleTiming.SkillOf(WaterArt)!;
        var incoming = BattleTiming.SkillOf(mob.CommonAtk)!;
        var enemies = cast.Enemies
            .Select(member => BattleTiming.MobGrowth(member.RoleId, member.Level)).ToList();
        return new
        {
            level = ceiling,
            partyCount = cast.All.Count(member => member.Player),
            playerHp = player.MaxHp,
            playerStr = player.Str,
            playerAts = player.Ats,
            enemyCount = enemies.Count,
            enemyTotalHp = enemies.Sum(enemy => enemy.MaxHp),
            mobHp = mob.MaxHp,
            mobDef = mob.Def,
            mobAdf = mob.Adf,
            beat = Beats(mob.MaxHp, BoardBalance.Swing(player, mob, common, front.RoleId,
                attackerRoleId: playerMember.RoleId)),
            artBeats = Beats(mob.MaxHp, BoardBalance.Swing(player, mob, art, front.RoleId,
                attackerRoleId: playerMember.RoleId)),
            mobBeat = BoardBalance.Swing(mob, player, incoming, StarterData.PrologueRoleId,
                attackerRoleId: front.RoleId),
            hitsTaken = Beats(player.MaxHp,
                BoardBalance.Swing(mob, player, incoming, StarterData.PrologueRoleId,
                    attackerRoleId: front.RoleId)),
        };
    }

    /// <summary>The exam's kit row: the one art the client orders for every battle, so it has a director.</summary>
    private const int WaterArt = 100059;

    /// <summary>How many beats a pool takes; the floored swing floors this at the pool.</summary>
    private static int Beats(int pool, int damage) => (int)Math.Ceiling(pool / (double)damage);

    /// <summary>
    /// The lowest level the scan party has to be fed to before this board empties, walked along the
    /// curve its characters share; null when even that curve's ceiling loses. This is the number #31
    /// turns into a progress bar: a board is not shut because its cast is unreadable, only because
    /// nobody has trained yet, so the report can say which level buys it back instead of naming the
    /// whole line as missing. The enemy column stays at its row's own level -- one mob_lv serves the
    /// board, and training the party does not train it.
    /// </summary>
    private static int? LevelThatClears(OpeningBattleCast.Cast cast, BattleTiming.LevelCurve curve)
    {
        for (var lv = curve.LvMin; lv <= curve.LvMax; lv++)
            if (BoardBalance.Clearable(cast, ScanStats(lv))) return lv;
        return null;
    }

    private static object G(GroupSpec spec) => new
    {
        field = spec.Field,
        support = spec.Support.ToString(),
        evidence = spec.Evidence,
        expressible = spec.Expressible,
        applied = spec.Apply is not null,
    };

    /// <summary>
    /// The routing half of a subsystem row is read off the registry rather than written by hand: a
    /// channel the gate does not bind cannot be claimed to answer anything, and one bound from
    /// <c>SyncChannels</c> is reported as the static reply it is.
    /// </summary>
    private static object G(Subsystem system)
    {
        var (routed, staticSync) = (RoutedChannels(), StaticSyncChannels());
        var uplink = ChannelValue("C2S", system.Module);
        return new
        {
            module = system.Module,
            name = system.Name,
            state = system.State,
            support = system.Support.ToString(),
            tables = system.Tables,
            frames = system.Frames,
            server = system.Server,
            symbol = system.Symbol,
            uplink = ChannelName("C2S", system.Module),
            downlink = ChannelName("S2C", system.Module),
            routed = uplink is not null && routed.Contains(uplink.Value),
            staticReply = uplink is not null && staticSync.Contains(uplink.Value),
        };
    }

    private static int? ChannelValue(string direction, string module) =>
        typeof(RpcChannels)
            .GetField($"{direction}_Player{module}", System.Reflection.BindingFlags.Public |
                                                        System.Reflection.BindingFlags.Static)?
            .GetValue(null) is int value ? value : null;

    private static string? ChannelName(string direction, string module) =>
        ChannelValue(direction, module) is null ? null : $"{direction}_Player{module}";
}
