namespace Game.Common
{
	public static class SysMsgID
	{
		public const int FATAL_ERROR = 1;

		public const int FATAL_ERROR_DETAIL = 2;

		public const int NORMAL_ERROR = 3;

		public const int NORMAL_ERROR_DETAIL = 4;

		public const int ASK_LOGOUT = 7;

		public const int DOWNLOAD_ALL_PATCH = 10;

		public const int SURE = 13;

		public const int CANCEL = 14;

		public const int USE = 15;

		public const int OUT_OF_EP = 16;

		public const int GET_SOMETHING = 20;

		public const int GET_NOTHING = 21;

		public const int SALVAGE_FAIL = 22;

		public const int SALVAGE_INFO_FMT = 23;

		public const int PREPAY_MSG = 50;

		public const int PREPAY_CONFIRM = 51;

		public const int PREPAY_CANCEL = 52;

		public const int USE_AP_MSG = 55;

		public const int SPEND_BC_BUY_AP_MSG = 56;

		public const int AP_OVER_MSG = 57;

		public const int NOTIFIER_REWARD_ROLE_NAME_TITILE_INFOMATION = 59;

		public const int LOAD_RES_FAIL = 124;

		public const int SYSTEM_HAS_NOT_BEEN_OPENED_YET = 1046;

		public const int ENTER_CONTENT = 149;

		public const int TRY_LATER = 7101;

		public const int ASK_QUIT_GAME = 107;

		public const int TEMP_LOADING_TOO_LONG = 5504;

		public const int TRAINING_EVENT_NOT_ENOUGH_MSG = 1082;

		public const int LOGIN_SERVER_OVERLOADED = 89;

		public const int LOGIN_SERVER_MAINTAINED = 95;

		public const int LOGIN_SDK_ACC_VERIFY_FAIL = 96;

		public const int LOGIN_CREATE_ACC_FAIL = 97;

		public const int LOGIN_ASK_TITAN_TOKEN_ERROR = 98;

		public const int LOGIN_ACC_OTHER_ERROR = 99;

		public const int LOGIN_RESTART_GAME = 100;

		public const int LOGIN_UNKNOWN_ERROR = 101;

		public const int LOGIN_TIMEOUT = 102;

		public const int LOGIN_LIMIT_REACHED = 103;

		public const int LOGIN_AUTH_ERROR = 104;

		public const int LOGIN_SERVER_NOT_FOUND = 105;

		public const int LOGIN_CB_SDK_ACC_NOT_ACTIVE = 108;

		public const int LOGIN_SWITCH_USER_SUCCESS = 109;

		public const int LOGOUT_UNKNOWN_REASON = 111;

		public const int LOGOUT_SINCE_SERVER_NOT_BOOTED_YET = 112;

		public const int LOGOUT_SINCE_SERVER_IN_SHUTDOWN = 113;

		public const int LOGOUT_SINCE_ACC_NOT_YET_ENABLED = 114;

		public const int LOGOUT_SESSION_IDLE_TIMEOUT = 115;

		public const int LOGOUT_SINCE_GM_KICKED = 116;

		public const int LOGOUT_SINCE_GM_BANNED = 117;

		public const int REGISTRANT_ACC_QUOTA_FULL = 244;

		public const int SESSION_DISCONNECTED = 121;

		public const int SESSION_CONCURRENT = 122;

		public const int SESSION_TOO_MANY_HEARTBEATS_LOST = 123;

		public const int LOGIN_QQ_NOT_INSTALL = 193;

		public const int LOGIN_QQ_IS_OUTDATE = 194;

		public const int LOGIN_WX_NOT_INSTALL = 195;

		public const int LOGIN_WX_IS_OUTDATE = 196;

		public const int LOGIN_ACCOUNT_NOT_REALNAME = 197;

		public const int LOGIN_AUTH_FAIL = 198;

		public const int LOGIN_FAIL = 199;

		public const int SYSTEM_NOT_OPEN = 250;

		public const int QUEUING_WAITING_TIME = 1159;

		public const int QUEUING_WAITING_INDEX = 1160;

		public const int QUEUING_LOG_IN = 1174;

		public const int SESSION_QUEUE_CLIENT_CHANGED = 1172;

		public const int SESSION_QUEUE_ERROR = 1173;

		public const int MSG_SESSION_ASYNC_OP_TIMEOUT = 100020001;

		public const int MSG_SESSION_ASYNC_OP_ERROR = 100020002;

		public const int MSG_ALREADY_ESTABLISHING = 100020003;

		public const int MSG_ALREADY_ESTABLISHED = 100020004;

		public const int MSG_ALREADY_DISCONNECTED = 100020005;

		public const int MSG_ALREADY_CONNECTING = 100020006;

		public const int MSG_ALREADY_CONNECTED = 100020007;

		public const int MSG_CONNECT_TIMEOUT = 100020008;

		public const int MSG_CONNECT_ERROR = 100020009;

		public const int MSG_NOT_YET_CONNECTED = 100020010;

		public const int MSG_ALREADY_LOGGING_IN = 100020011;

		public const int MSG_ALREADY_LOGGED_IN = 100020012;

		public const int MSG_LOGIN_TIMEOUT = 100020013;

		public const int MSG_LOGIN_LIMIT_REACHED = 100020014;

		public const int MSG_LOGIN_AUTH_FAILED = 100020015;

		public const int MSG_LOGIN_ERROR = 100020016;

		public const int MSG_QUEUE_INVALID_STATUS = 100020017;

		public const int MSG_QUEUE_ERROR = 100020018;

		public const int MSG_MAINTAIN = 95;

		public const int MSG_MAINTAIN_NOT_ALLOW_ACC = 100020033;

		public const int MSG_YYB_ASK_CHANGE_ACC = 200004627;

		public const int OPEN_URL = 157;

		public const int CASH = 1000;

		public const int CASH_REAL = 200010707;

		public const int MIRA = 1001;

		public const int SEPITH_EARTH = 1002;

		public const int SEPITH_FIRE = 1003;

		public const int SEPITH_WATER = 1004;

		public const int SEPITH_WIND = 1005;

		public const int SEPITH_TIME = 1006;

		public const int SEPITH_SPACE = 1007;

		public const int SEPITH_MIRAGE = 1008;

		public const int FRIENDSHIP = 1009;

		public const int GUILDPOINTS = 1381;

		public const int COLOSSEUMPOINTS = 1384;

		public const int CASH_NOT_ENOUGH = 1017;

		public const int OVER_MAX_FRIENDSHIP = 1147;

		public const int OVER_MAX_SEPITH = 1148;

		public const int OVER_MAX_CASH = 1149;

		public const int OVER_MAX_MIRA = 1150;

		public const int CURRENCY_WILL_OVERFLOW_MSG_FMT_ID = 1146;

		public const int MIRA_HOLD = 1382;

		public const int GUILDPOINTS_HOLD = 1383;

		public const int COLOSSEUMPOINTS_HOLD = 1385;

		public const int ENERGY_NAME_ACTION = 996;

		public const int ENERGY_NAME_ARENA = 997;

		public const int ENERGY_NAME_EVENT_AP = 998;

		public const int EVENT_AP = 1171;

		public const int ENERGY_ITEM_MORE_RETURN = 75;

		public const int ENERGY_BUY_MORE_RETURN = 76;

		public const int ANY_BACKPACK_OVERFLOW_ID = 80;

		public const int DUNGEON_BACKPACK_OVERFLOW_ID = 81;

		public const int ROLE_ON_SHIP_FULL_ID = 82;

		public const int ROLE_STORAGE_FULL_ID = 83;

		public const int UPGRADE_MSG_ID = 1025;

		public const int UPGRADE_CURRENCY_ERROR_ID = 1026;

		public const int UPGRADE_ITEM_ERROR_ID = 1027;

		public const int SHOP_TAB_ALL_ID = 1029;

		public const int SHOP_TAB_ITEM_ID = 1030;

		public const int SHOP_TAB_ACCESSORY_ID = 1031;

		public const int SHOP_TAB_MASTER_QUARTZ_ID = 1032;

		public const int SHOP_TAB_QUARTZ_ID = 1033;

		public const int SHOP_TAB_MATERIALS_ID = 1034;

		public const int SHOP_TAB_FOOD_IMGREDIENTS_ID = 1035;

		public const int SHOP_TAB_OTHERS_ID = 1036;

		public const int SHOP_TAB_POWEDER_ID = 1063;

		public const int SHOP_TAB_ACT_ID = 1064;

		public const int SELL_ITEM_MSG_ID = 1040;

		public const int TRAINING_EVENT_CONSUM_MSG = 1081;

		public const int SELL_ITEM_COST_ID_MSG_ID = 1251;

		public const int BUY_ITEM_TIP_MSG_ID = 100020035;

		public const int SELL_ITEM_TIP_MSG_ID = 100020036;

		public const int MULTI_SELL_CONFIRM = 200008426;

		public const int SELL_FAIL = 200008427;

		public const int GACHA_ROLE_BONUS_MSG_ID = 24;

		public const int GACHA_BATCH_BONUS_MSG_ID = 25;

		public const int STORAGE_DEFAULT_MSG_ID = 7601;

		public const int BUY_BACKPACK_CAPACITY_MSG_ID = 7602;

		public const int BUY_STORAGE_CAPACITY_MSG_ID = 7603;

		public const int STORAGE_CAPACITY_FULL_MSG_ID = 7604;

		public const int REMAINS_OVERFLOW_MSG_ID = 7605;

		public const int BUY_CAPACITY_FULL_MSG_ID = 7606;

		public const int DUNGEON_PREPARE_BACKPACK_SPACE_ALARM_ID = 7607;

		public const int BACKPACK_CAPACITY_FULL_MSG_ID = 7611;

		public const int EQ_TYPE_TEXT_START = 2001100;

		public const int ITEM_NOT_ENOUGH = 2001303;

		public const int RECREATE_KEEP_ATTR = 2001126;

		public const int RECREATE_MINUS_EQUIPPED_TIMES = 2000915;

		public const int ENCHANT_NOT_ENOUGH_GUILD_BUILDING_LV = 2001641;

		public const int ENCHANT_CONFIRM = 2001642;

		public const int ENCHANT_OVERTIMES_NEED_PAY_BC = 2001643;

		public const int ENCHANT_ENABLED = 2001644;

		public const int ENCHANT_ENABLED_AGAIN = 2001645;

		public const int ENCHANT_DENY = 2001646;

		public const int ENCHANT_NOT_ENOUGH_RESOURCE = 2001647;

		public const int ENCHANT_EX_PART_NOT_ENCHANTED = 2001648;

		public const int ENCHANT_NEED_GUILD_BUILDING_LV = 2001649;

		public const int AUTO_TRANSMUTE = 200003341;

		public const int TRANSMUTE = 200008256;

		public const int DROP_INFO_TAB_LV_1_TITAL = 9550;

		public const int DROP_INFO_START = 9550;

		public const int TEAM_CHANGED = 1023;

		public const int TEAM_COMPILED = 1024;

		public const int TEAM_SLOT_FILLED = 1153;

		public const int DISBAND_RARITY_MISHI_PROMPT = 7621;

		public const int DISBAND_COMPLETE = 7622;

		public const int QUICK_BATTLE_COMPLETE = 2801;

		public const int QUICK_BATTLE_NORMAL = 2802;

		public const int QUICK_BATTLE_HARD = 2803;

		public const int QUICK_BATTLE_NIGHTMARE = 2804;

		public const int QUICK_BATTLE_COUNT = 2805;

		public const int QUICK_BATTLE_SCORE = 2806;

		public const int QUICK_BATTLE_CHALLENGE = 2807;

		public const int QUICK_BATTLE_GO = 2808;

		public const int QUICK_BATTLE_SCORE_SIMPLE = 2809;

		public const int QUICK_BATTLE_COUNT_PURCHASE_BY_BC_WITHOUT_COUNTING = 2993;

		public const int QUICK_BATTLE_COUNT_PURCHASE_BY_BC = 2994;

		public const int QUICK_BATTLE_COUNT_NOT_ENOUGH = 2995;

		public const int QUICK_BATTLE_REWARD_RECEIVED = 2832;

		public const int QUICK_BATTLE_COUNT_PURCHASE_BY_ITEM = 2833;

		public const int QUICK_BATTLE_PURCHASE_ITEM_NOT_ENOUGH = 2834;

		public const int QUICK_BATTLE_RUSH_PROMPT = 2001302;

		public const int QUICK_BATTLE_RUSH_ITEM_NOT_ENOUGH = 2001303;

		public const int QUICK_BATTLE_RUSH_CHECK_AND_ITEM = 2001304;

		public const int QUICK_BATTLE_RUSH_EXECUTTION = 2001314;

		public const int CRAFT_GOT_NEW = 7641;

		public const int CRAFT_UPGRADED = 7642;

		public const int MINUTE_BEFORE = 8501;

		public const int HOUR_BEFORE = 8502;

		public const int DAY_BEFORE = 8503;

		public const int MAIL_UNREAD = 8504;

		public const int MAIL_READ = 8505;

		public const int HAS_ATTACHMENT = 8506;

		public const int SENDER_NAME = 8507;

		public const int MAIL_DELETE_CONFIRM = 8508;

		public const int MAIL_DELETE_HAS_ATTACHMENT = 8509;

		public const int MAIL_DELETE_ALL_CONFIRM = 8510;

		public const int MAIL_RECEIVE_ALL_CONFIRM = 8511;

		public const int MAILBOX_WILL_FULL_SOON = 8512;

		public const int MAILBOX_ALREADY_FULL = 8513;

		public const int MAIL_RECEIVE_BACKPACK_FULL = 8514;

		public const int MAIL_RECEIVE_ALL_BACKPACK_FULL = 8515;

		public const int MAIL_EXPIRED = 8516;

		public const int SOME_MAIL_EXPIRED = 8517;

		public const int MAIL_RECEIVE_ERROR = 8518;

		public const int MAIL_DELETE_ERROR = 8519;

		public const int NO_MAILS = 8520;

		public const int MAIL_ATTACHMENT_RECEIVED = 8521;

		public const int MAIL_FROM_GM = 8522;

		public const int MAIL_WITH_EXPIRE = 200004737;

		public const int MAIL_WITHOUT_EXPIRE = 200004738;

		public const int CAMPAIGN_UNLOCK_CONFIRM = 8601;

		public const int CAMPAIGN_UNLOCK_SUCCESS = 8602;

		public const int CAMPAIGN_ALREADY_UNLOCK = 8603;

		public const int CAMPAIGN_AP_NOT_ENOUGH = 8604;

		public const int CAMPAIGN_CREATE_SUCCESS = 8605;

		public const int CAMPAIGN_JOIN_SUCCESS = 8606;

		public const int CAMPAIGN_ALREADY_JOIN = 8607;

		public const int CAMPAIGN_DOESNT_EXIST = 8608;

		public const int CAMPAIGN_START_BONUS_CONFIRM = 8609;

		public const int CAMPAIGN_ONLY_MASTER = 8610;

		public const int CAMPAIGN_ALREADT_CREATE = 8611;

		public const int CAMPAIGN_WATER_NOT_FULL = 8612;

		public const int CAMPAIGN_COUNTDOWN = 8613;

		public const int CAMPAIGN_SELECT_ITEM = 8614;

		public const int CAMPAIGN_REST_DAYS = 8615;

		public const int CAMPAIGN_REST_HOURS = 8616;

		public const int CAMPAIGN_REST_MINUTES = 8617;

		public const int CAMPAIGN_DAY = 8618;

		public const int CAMPAIGN_HOUR = 8619;

		public const int CAMPAIGN_MINUTE = 8620;

		public const int CAMPAIGN_CREATE_CONFIRM = 8621;

		public const int CAMPAIGN_AP_CONFIRM = 8622;

		public const int CAMPAIGN_BUY_AP_CHECK_CONFIRM = 8623;

		public const int CAMPAIGN_BUY_EVT_AP_CONFIRM = 8624;

		public const int CAMPAIGN_PASS_LIMIT_ATTEND = 8625;

		public const int LEVEL_EXP = 19977;

		public const int LEVEL_BP = 19978;

		public const int BATTLE_CANCEL_CHANGE = 9604;

		public const int BATTLE_RPC_ERROR = 2000107;

		public const int BATTLE_RETURN_INIT = 2000132;

		public const int BATTLE_ERR_RELOGIN_FAIL = 2000133;

		public const int QUEST_STATUS_DAILY = 19995;

		public const int QUEST_STATUS_RETURNABLE = 19997;

		public const int QUEST_STATUS_COMPLETED = 19998;

		public const int QUEST_STATUS_FAILED = 19999;

		public const int QUEST_NORMAL_TITLE = 228;

		public const int QUEST_DAILY_TITLE = 229;

		public const int SHARE_ACHIEVEMENT_TEXT_ID = 182;

		public const int ACHV_REWARD_RECEIVED_ROLE = 993;

		public const int ACHV_LATEST_ACHIEVED = 99991;

		public const int ACHV_PERCENTAGE_REACHED = 99992;

		public const int ACHV_REWARD_RECEIVED = 99993;

		public const int ACHV_ALL_REWARD_RECEIVED_FAILED = 2000104;

		public const int ACHV_GET_REWARD = 74;

		public const int ACHV_SHARE = 73;

		public const int SHARE_TILE_TEXT = 36;

		public const int SHARE_TILE_URL_ANDROID = 26;

		public const int SHARE_TILE_URL_IPHONE = 27;

		public const int DGN_USE = 7691;

		public const int DGN_DROP = 7692;

		public const int DGN_EQUIP = 7693;

		public const int DGN_QUEST_FAIL_CONDITION = 650007;

		public const int ASK_LEAVE_DUNGEON = 655001;

		public const int ASK_RETREAT = 655002;

		public const int ASK_SALVAGE_USE_TOOL = 655003;

		public const int ENERY_NOT_ENOUGH = 655004;

		public const int ENERGY_DOWN_FAIL = 655005;

		public const int LOG_SALVAGE_SUCCESS = 680001;

		public const int LOG_MINING_FAIL = 680002;

		public const int LOG_GET_ITEM = 680009;

		public const int LOG_LOSS_ITEM = 680010;

		public const int LOG_EQUIP_ITEM = 680011;

		public const int LOG_DROP_ITEM = 680012;

		public const int LOG_GET_STATUS = 680013;

		public const int LOG_LOSS_STATUS = 680014;

		public const int LOG_ITEM_EXHAUSTED = 680015;

		public const int LOG_DEMORALIZED = 680016;

		public const int LOG_VERY_DEMORALIZED = 680017;

		public const int LOG_NO_MORALE = 680018;

		public const int LOG_BACKPACK_FULL = 680019;

		public const int LOG_VICTORY = 680020;

		public const int LOG_RETREAT = 680021;

		public const int LOG_LEVEL_UP = 680022;

		public const int LOG_MISSION_PROGRESS = 680023;

		public const int LOG_EVENT_PROGRESS = 680024;

		public const int LOG_NO_BULLET = 680025;

		public const int EQUIP_BULLET_NOTICE = 680026;

		public const int DUNGEON_INSTANCE_ENABLED = 691000;

		public const int DUNGEON_UNKNOWN_INSTANCE_ID = 691001;

		public const int DUNGEON_ENABLE_SECTION_CONFIRM = 691002;

		public const int DUNGEON_ENABLE_SECTION_CANCEL = 691003;

		public const int DUNGEON_RUNTIME_ERROR = 691111;

		public const int DUNGEON_PERMISSION_DENIED = 691112;

		public const int DUNGEON_USE_ITEM_ERR = 691113;

		public const int DUNGEON_SALVAGE_ERROR = 691114;

		public const int DUNGEON_USE_TOOL_SALVAGE_ERROR = 691115;

		public const int DUNGEON_SHOOT_NOT_MOB = 691116;

		public const int DUNGEON_BAN_ITEM = 691117;

		public const int DUNGEON_BAN_ART = 691118;

		public const int DUNGEON_QUEST_RECEIVE = 691100;

		public const int DUNGEON_QUEST_PROGRESS = 691101;

		public const int DUNGEON_QUEST_COMPLETE = 691102;

		public const int DGN_RESULT_PRIZE_EVT_LV_BUF_FMT = 699995;

		public const int DUNGEON_WIPE_OUT_MSG = 2001312;

		public const int GACHA_RESERVE_ROLE_NOT_ENOUGH_MSG_ID = 174;

		public const int GACHA_AUTO_BUY_ITEM_MSG_ID = 176;

		public const int GACHA_ITEM_NOT_ENOUGH_TO_PREPAID_MSG_ID = 177;

		public const int GACHA_ITEM_NOT_ENOUGH_MSG_ID = 178;

		public const int NOT_ENOUGH_FRIENDSHIP = 1018;

		public const int ASK_RESET_BOX = 1177;

		public const int RESET_BOX_COMPLETE = 1178;

		public const int GACHA_COUNTTITLE_PROBABILITYSTR = 200002716;

		public const int GACHA_COUNTTITLE_RESERVE = 200002721;

		public const int GACHA_EXPAND_ROLE = 200009609;

		public const int GACHA_DISBAND = 200002756;

		public const int GACHA_DISBAND_COMPLETE = 200002757;

		public const int SP_TICKET_STAR_4 = 200002758;

		public const int SP_TICKET_STAR_5 = 200002759;

		public const int SP_TICKET_STAR_6 = 200002760;

		public const int GACHA_ERROR_MSG = 200002765;

		public const int BUY_PREGACHA_MSG = 200002769;

		public const int BUY_PREGACHA_COMPLETE_MSG = 200002770;

		public const int BUY_PREGACHA_WRONG_PLATFORM_MSG = 200002771;

		public const int BUY_PREGACHA_TOKEN_INSUFFICIENT_MSG = 200002772;

		public const int LIMITED_FULL_CAN_NOT_RESET_BOX = 200002773;

		public const int GACHA_DAILY_LIMITED = 200002775;

		public const int GACHA_UI_DAILY_LIMITED_MSG = 200002776;

		public const int CLASS_TYPE_DEFENCE_PHYSICAL = 9511;

		public const int CLASS_TYPE_ATTACK_PHYSICAL = 9512;

		public const int CLASS_TYPE_SUPPORT_PHYSICAL = 9513;

		public const int CLASS_TYPE_DEFENCE_MAGICAL = 9516;

		public const int CLASS_TYPE_ATTACK_MAGICAL = 9517;

		public const int CLASS_TYPE_SUPPORT_MAGICAL = 9518;

		public const int ROLE_LOCK_MSG = 200003340;

		public const int RAID_SEARCH_CD = 200010901;

		public const int RAID_EASY = 200010902;

		public const int RAID_HARD = 200010903;

		public const int RAID_HELL = 200010904;

		public const int RAID_ROOM_MEMBER_READY = 200009605;

		public const int RAID_ROOM_MEMBER_NOT_READY = 200009606;

		public const int AVG_NOT_LOAD_ERROR = 5;

		public const int ICONSUMABLE_ON_DISBAND = 1201;

		public const int ICONSUMABLE_ON_TRAINING = 1202;

		public const int ICONSUMABLE_ON_ADVANCING = 1203;

		public const int INCONSUMABLE_VIP_ON_DISBAND = 1211;

		public const int INCONSUMABLE_VIP_ON_TRAINING = 1212;

		public const int INCONSUMABLE_VIP_ON_ADVANCING = 1213;

		public const int NONREGULAR_ON_STAR_PLATE = 1215;

		public const int ROLE_IN_TEAM = 1221;

		public const int ROLE_IS_LOCKED = 1222;

		public const int ROLE_ON_EXPEDITION = 1223;

		public const int ROLE_ON_KIZUNA_LINKING = 1224;

		public const int ROLE_ON_PRODUCTION = 1225;

		public const int NONREGULAR_ON_TEAM_EDITING = 1205;

		public const int NONREGULAR_ON_ORBMENT = 1206;

		public const int NONREGULAR_ON_CABIN = 1207;

		public const int NONREGULAR_ON_EQUIPMENT = 1208;

		public const int NONREGULAR_ON_KIZUNA = 1209;

		public const int NONREGULAR_ON_TRAINING = 1210;

		public const int NONREGULAR_ON_ADVANCING = 1231;

		public const int NONREGULAR_ON_RETURNTYPE_DIFF = 100020037;

		public const int NONREGULAR_ON_LEGEND = 100020038;

		public const int OTHER_CHARACTER_COUNT = 7623;

		public const int STORAGE_BACKPACK_OVERFLOW = 7624;

		public const int CHAR_EXCHANGE = 7211;

		public const int ROLE_BE_CONSUMED_HAS_AVATAR_PROMPT = 2001341;

		public const int ROLE_BE_CONSUMED_HAS_ATTR_BONUS_PROMPT = 2000845;

		public const int ROLE_ATTR_BONUS_REACHED_MAX_PROMPT = 2000846;

		public const int ROLE_ALL_DISBAND = 200003454;

		public const int ROLE_NO_DISBANDED = 200003464;

		public const int ROLE_SHOP_NOT_VALID_TIME = 200002911;

		public const int NONLEGENDCATALYST_ON_TRAINING = 1066;

		public const int NONLEGENDCATALYST_ON_ACVANCING = 1065;

		public const int ROLE_NOT_FIT_RULE = 200011716;

		public const int EXPAND_NOTICE = 1151;

		public const int EXPAND_CAPACITY_MAX = 1152;

		public const int KIZUNA_TARGET_HAS_USED = 161;

		public const int KIZUNA_TARGET_IS_MASTER = 162;

		public const int KIZUNA_TARGET_IS_SELF = 163;

		public const int KIZUNA_RARITY = 164;

		public const int KIZUNA_HAS_CHANGE_MSG = 165;

		public const int KIZUNA_RPC_SUCCESS = 166;

		public const int KIZUNA_RPC_FAIL = 167;

		public const int KIZUNA_ADDITION = 168;

		public const int KIZUNA_TARGET_IS_IN_TEAM = 169;

		public const int KIZUNA_BAR_MENU_TITLE = 170;

		public const int KIZUNA_MEMBER_MENU_TITLE = 171;

		public const int KIZUNA_LOCK_MSG = 172;

		public const int KIZUNA_NONREGULAR = 1209;

		public const int ROLE_FORMATION_MANUAL_TITLE = 200002313;

		public const int ROLE_FORMATION_MANUAL_DESC = 4739;

		public const int TRAINING_RARITY_PROMPT = 1055;

		public const int TRAINING_HAS_REDUNDANT_PROMPT = 1061;

		public const int TRAINING_CRAFT_UPGRADE_ONLY_PROMPT = 1062;

		public const int TRAINING_CANT_UPGRADE_AURA_PROMPT = 100020034;

		public const int TRAINING_MATERIAL_TIP = 200003251;

		public const int FOUR_STAR_MATERIAL = 200003252;

		public const int RED_MISHI_MATERIAL = 200003254;

		public const int MATERIAL_INSUFFICIENT = 200003256;

		public const int MIRA_INSUFFICIENT = 200003257;

		public const int ATTR_BONUS_MATERIAL_TIP = 200003339;

		public const int TRAINING_BTN_CONFIRM = 200003324;

		public const int TRAINING_BTN_AUTO_ADD = 200003341;

		public const int TRAINING_AUTO_ADD_LV_RESULT = 200003342;

		public const int TRAINING_AUTO_ADD_COST_MIRA = 200003343;

		public const int TRAINING_AUTO_ADD_COMMAND_OPEN = 200003344;

		public const int TRAINING_AUTO_ADD_COMMAND_CLOSE = 200003345;

		public const int ADVANCING_RARITY_PROMPT = 1055;

		public const int ADVANCING_LV_MAX_UP = 2001342;

		public const int ADVANCING_LV_MAX_UP_AND_AVATAR_UNLOCK = 2001343;

		public const int ADVANCING_LV_MAX_UP_AND_AVATAR_LV_UP = 2001344;

		public const int ADVANCING_LV_REACHED_LIMIT = 2001345;

		public const int ADVANCING_AVATAR_REACHED_LIMIT = 2001346;

		public const int RAINBOW_MISHI_MATERIAL = 200003253;

		public const int BLACK_MISHI_MATERIAL = 200003255;

		public const int MAX_LEVEL_CONDITION = 200003258;

		public const int SIX_STAR_ADVENCING = 200003259;

		public const int NO_ROLE_CONSUM_CLICK_NORMAL = 200003261;

		public const int NO_ROLE_CONSUM_CLICK_SPECIAL = 200003260;

		public const int TUTORIAL_ACHIEVEMENT_ALL_COMPLETE = 99994;

		public const int CAMPING_ENTER_PROMPT = 7918;

		public const int CAMPING_AP_NOT_ENOUGH = 7919;

		public const int ENDLESS_TOWER_ENERGY_NOT_ENOUGH = 9615;

		public const int ENDLESS_TOWER_FAIL = 9616;

		public const int ENDLESS_TOWER_ACHV_NOT_ENOUGH = 9618;

		public const int ENDLESS_TOWER_CAN_NOT_WIPE_OUT = 9619;

		public const int ENDLESS_TOWER_BACKPACK_FULL = 9620;

		public const int ENDLESS_TOWER_GROUP_NOT_OPEN = 200011717;

		public const int ENDLESS_TOWER_BUY_TIMES_MAX = 200011718;

		public const int ENDLESS_TOWER_BUY_TIMES_CHECK = 200011719;

		public const int ENDLESS_TOWER_WIPE_OUT_MSG = 9621;

		public const int ENDLESS_TOWER_WEEK_SUNDAY = 200011709;

		public const int ENDLESS_TOWER_WEEK_MONDAY = 200011710;

		public const int ENDLESS_TOWER_WEEK_TUESDAY = 200011711;

		public const int ENDLESS_TOWER_WEEK_WEDNESDAY = 200011712;

		public const int ENDLESS_TOWER_WEEK_THURSSDAY = 200011713;

		public const int ENDLESS_TOWER_WEEK_FRIDAY = 200011714;

		public const int ENDLESS_TOWER_WEEK_SATURDAY = 200011715;

		public const int REFEREE_REWARD_SUCCESS = 2001401;

		public const int REMOVE_REFERRAL_MSG = 2001402;

		public const int REMOVE_REFEREE_MSG = 2001403;

		public const int WAIT_FOR_COOLDOWN_MSG = 2001405;

		public const int CONQUERING_TEAM_NOT_READY_PROMPT = 2001386;

		public const int CONQUERING_BATTLE_START_PROMPT = 2001389;

		public const int CONQUERING_RESTART_PROMPT = 2001390;

		public const int CONQUERING_FIRST_BATTLE_PROMPT = 2001400;

		public const int CONQUERING_BC_REFRESH = 200010007;

		public const int CONQUERING_BC_REFRESH_NOT_ENOUGH = 200010008;

		public const int CONQUERING_NO_RECOMMEND_TEAM_DATA = 200010171;

		public const int OPEN_SLOT_SKILL_GROUP = 2002003;

		public const int OPEN_SLOT_SKILL_GROUP_ITEM_NO_ENOUGH = 2002029;

		public const int PLAYER_LAST_LOGIN = 140;

		public const int ROLE_GACHA_SHARING = 179;

		public const int ROLE_NORMAL_SHARING = 180;

		public const int ROLE_SHARING_SUCCESS = 183;

		public const int NOTI_NORMAL_TITLE = 6300;

		public const int NOTI_ENERGY_FILL_UP = 6301;

		public const int NOTI_AIR_PRODUCE_FINISH = 6302;

		public const int NOTI_LOGIN = 6304;

		public const int NOTI_MARKET_REFRESH = 6305;

		public const int COS_UPLOAD_ERROR = 119;

		public const int RECEIVE_ERROR = 118;

		public const int HAS_NO_PERMISSION = 120;

		public const int AVG_PASS = 35;

		public const int REMAINING_TIME_GREEN = 800173;

		public const int REMAINING_TIME_RED = 800174;

		public const int REMAINING_TIME_ADD = 800175;

		public const int REMAINING_TIME_RESTART = 800176;

		public const int REMAINING_TIME_NOT_ENOUGH = 800177;

		public const int CABIN_FLIE_TIME_IS_MAX = 800178;

		public const int CABIN_SPEND_AP = 800108;

		public const int CABIN_SPEND_BC = 800109;

		public const int SAME_ROLE_IN_OTHER = 800006;

		public const int GUILD_TITTLE_SAVED = 18;

		public const int GUILD_WAIT_TO_JOIN = 599;

		public const int GUILD_ERROR_CODE = 600;

		public const int GUILD_NAME_USED = 601;

		public const int GUILD_WAIT_TO_CREATE = 602;

		public const int GUILD_FULL_MEMBER = 603;

		public const int GUILD_FULL_LIST = 604;

		public const int GUILD_DISBANDED = 605;

		public const int GUILD_NOT_MEET_CONDITION = 606;

		public const int GUILD_NAME_COUNT_INVAILD = 607;

		public const int GUILD_NAME_INVAILD = 608;

		public const int GUILD_ALREADY_APPLIED = 609;

		public const int GUILD_TOO_MANY_TEXT = 610;

		public const int GUILD_GAIN_EXP = 621;

		public const int GUILD_FACTORY_GAIN_EXP = 622;

		public const int GUILD_LEVEL_UP = 623;

		public const int GUILD_FACTORY_LEVEL_UP = 624;

		public const int GUILD_INVAILD_CONTENT = 930;

		public const int GUILD_INVAILD_QQ_CONTENT = 931;

		public const int GUILD_LEVEL = 2001203;

		public const int GUILD_REQUIRE_LEVEL = 2001208;

		public const int GUILD_DONATE_RATIO = 2001211;

		public const int GUILD_HOUR_AGO = 2001215;

		public const int GUILD_DAY_AGO = 2001216;

		public const int GUILD_MONTH_AGO = 2001217;

		public const int GUILD_ONLINE = 2001218;

		public const int GUILD = 2001222;

		public const int GUILD_LEVEL_DEVEL = 2001223;

		public const int GUILD_SKILL_ON = 2001224;

		public const int GUILD_SKILL_OFF = 2001225;

		public const int GUILD_SKILL_ON_FULL = 2001226;

		public const int GUILD_SEARCH_NOT_FOUND = 2001227;

		public const int GUILD_MASTER = 2001229;

		public const int GUILD_CONFIRM_CREATE_GUILD = 2001250;

		public const int GUILD_CREATE_NOT_MEET = 2001251;

		public const int GUILD_CONFIRM_SEND_JOIN = 2001252;

		public const int GUILD_CONFIRM_CANCEL_JOIN = 2001253;

		public const int GUILD_QUIT_AND_DISBAND = 2001255;

		public const int GUILD_QUIT_GUILD = 2001256;

		public const int GUILD_CANT_MODIFY_LEVEL = 2001257;

		public const int GUILD_CONFIRM_MODIFY_LEVEL = 2001258;

		public const int GUILD_CONFIRM_REMOVE_MEMBER = 2001259;

		public const int GUILD_CONFIRM_JOIN_MEMBER = 2001260;

		public const int GUILD_CONFIRM_REFUSE_MEMBER = 2001261;

		public const int GUILD_MODIFY_LEVEL_LIMIT = 2001263;

		public const int GUILD_SEND_JOIN = 2001264;

		public const int GUILD_APPLY_CANCELED = 2001265;

		public const int GUILD_NO_DONATE_COUNT = 2001266;

		public const int GUILD_NO_SUBMIT_DATA = 2001267;

		public const int GUILD_COUNT_OVER_LIMIT = 2001268;

		public const int GUILD_COUNT_NOT_ENOUGH = 2001269;

		public const int SHARE_DONE = 5501;

		public const int SHARE_FAIL = 5502;

		public const int SHARE_CANCEL = 5503;

		public const int SHARE_NO_APP = 193;

		public const int SDK_PREPAY_WAITING = 301;

		public const int SDK_PREPAY_FAIL = 302;

		public const int SDK_PREPAY_CANCEL = 303;

		public const int SDK_PREPAY_SUCCESS = 304;

		public const int SDK_PREPAY_CLOSED = 305;

		public const int SDK_PREPAY_NET_ERROR = 306;

		public const int SYMBOL_IS_BANED = 7015;

		public const int CUSTOMER_SERVICE_CLOSE = 250;

		public const int BROADCAST_CAMERA_ENABLE = 200000603;

		public const int BROADCAST_CAMERA_DISABLE = 200000604;

		public const int BROADCAST_MICROPHONE_ENABLE = 200000605;

		public const int BROADCAST_MICROPHONE_DISABLE = 200000606;

		public const int SCREENRECORDER_START = 200000607;

		public const int SCREENRECORDER_STOP = 200000608;

		public const int BROADCAST_ALREADY = 200000609;

		public const int BROADCAST_START = 200000610;

		public const int BROADCAST_STOP = 200000611;

		public const int BROADCAST_PAUSE = 200000612;

		public const int BROADCAST_RESUME = 200000613;

		public const int BROADCAST_ERROR = 200000614;

		public const int BROADCAST_MICROPHONE_DENIED = 200000615;

		public const int BROADCAST_CAMERA_DENIED = 200000616;

		public const int BC_ADEQUATE_TIP = 200001063;

		public const int BC_INADEQUATE_TIP = 200001014;

		public const int BC_TARGET_TIP = 200001017;

		public const int FIRST_GACHA_NOT_PASS = 100020024;

		public const int COLOSSEUM_WARN_TEAM_NUM = 2651;

		public const int COLOSSEUM_PLUS_GROUP_TITLE = 200007920;

		public const int COLOSSEUM_BAN_GROUP_TITLE = 200007921;

		public const int ACTIVITY_SUBTITLE = 100060018;

		public const int CHARINFO_OPEN_EQUIUMENT_INFO = 200009901;

		public const int CHARINFO_CLOSE_EQUIUMENT_INFO = 200009902;

		public const int CHARINFO_OPENE_LEVEL_INFO = 200001248;

		public const int CHARINFO_CLOSEE_LEVEL_INFO = 200001246;

		public const int PERMISSION_PHOTO_USAGE = 100020022;

		public const int PERMISSION_PHOTO_ADD_USAGE = 100020026;

		public const int PERMISSION_MICROPHONE_USAGE = 100020027;

		public const int PERMISSION_CAMERA_USAGE = 100020028;

		public const int PERMISSION_LOCATION_USAGE = 100020032;

		public const int QUILITY_MODIFICATION_AFTER_THE_BATTLE = 200020350;

		public const int DEVICE_NOT_SUPPORT_HIGH_MODEL = 200020351;

		public const int ASK_FOR_DOWNLOAD_HIGH_MODEL = 200020352;

		public const int UNABLE_TO_DOWNLOAD_IN_BATTLE = 200020353;

		public const int DOWNLOAD_COMPLETED = 200020354;

		public const int DOWNLOAD_FAILED = 200020355;
	}
}
