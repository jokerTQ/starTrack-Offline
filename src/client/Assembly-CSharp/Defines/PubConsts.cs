using System.Collections.Generic;

namespace Defines
{
	public static class PubConsts
	{
		public const int C_Comm_UnUseNum = -1;

		public const string C_CommentKey = "//";

		public const string C_RELAT_SPL = "/";

		public const float C_Comm_ReleaseDelay = 0.7f;

		public const float C_Comm_InvokeDelay = 0.7f;

		public const float C_NGUIFnt_ScaleDefault = 1.5f;

		public const int C_SizeOf_byte = 1;

		public const int C_SizeOf_bool = 1;

		public const int C_SizeOf_short = 2;

		public const int C_SizeOf_ushort = 2;

		public const int C_SizeOf_int = 4;

		public const int C_SizeOf_uint = 4;

		public const int C_SizeOf_long = 8;

		public const int C_SizeOf_ulong = 8;

		public const int C_SizeOf_float = 4;

		public const int C_SizeOf_double = 8;

		public const int C_SizeOf_decimal = 16;

		public const int C_SafeLoopMax_20 = 20;

		public const int C_UNDEFINED_SERVER_ID = -1;

		public const int C_PNL_SYS_MSG_DEPTH = 1100;

		public const int C_PNL_LOADING_DEPTH = 999;

		public const float C_KNOWED_LOADING_BUSY_PROGRESS = 0.98f;

		public const float C_NETWORK_CHECK_INTERVAL = 1.5f;

		public const float HD_ASPECT = 1.7778f;

		public const float IPHONEX_ASPECT = 2.1653f;

		public const float IPHONEX_SAFE_AREA_RATIO = 0.891626f;

		public const string C_MOBILE_COMM_ATLAS_PATH = "ui_commons";

		public const string C_MOBILE_COMM_ATLAS_BASE2 = "main_base2";

		public const string C_MOBILE_COMM_ATLAS_BASE3 = "main_base3";

		public const string C_MOBILE_COMM_ATLAS_TEXT = "main_text";

		public const string C_UJJ_SUPPORT_URL_FMT = "https://akatukim.ujj.co.jp/faq/getsupport.html?player={0}";

		public const string C_UJJ_PRIVACY_URL = "https://akatukim.ujj.co.jp/faq/privacy.html";

		public const string C_ATLAS_REF_DATA_DIR = "atlas_refs";

		public const string C_ATLAS_REF_DATA_URI_BASE = "data/atlas_refs";

		public const string C_ATLAS_IDX_FILE = "all_atlas_mapping";

		public const string C_ATLAS_REC_SPL_KEY = ";;";

		public const string C_NO_REF_ATLAS_KEY = "deleted";

		public const string C_BEFORE_FIRST_PATCH_ATLAS_PATH = "PreAtlas/";

		public const string C_DUNGEON_HIDE_ENEMY_START_UID = "4";

		public const string C_BATTLE_SKILL_NAME_DEATH = "battle_dth";

		public const string C_BATTLE_SKILL_NAME_AT = "battle_at";

		public const string C_BATTLE_SKILL_NAME_OST = "battle_ost";

		public const string C_BATTLE_SKILL_NAME_DOWN = "battle_dwn";

		public const string C_BATTLE_SKILL_TAIL_DEATH = "_dth";

		public const string C_BATTLE_SKILL_TAIL_ATTACK = "_atk";

		public const string C_BATTLE_SKILL_TAIL_CATTACK = "_ctk";

		public const float C_BATTLE_SPELL_READY_INTERVAL = 1.5f;

		public const float C_DUNGEON_INSTANT_LOG_CLOSE_TIME = 5f;

		public const float C_DUNGEON_FLOAT_TEXT_INTERVAL = 0.3f;

		public const int C_DUNGEON_BREAK_BOX_FX_ID = 0;

		public const int C_DUNGEON_ITEM_FX_ID = 183;

		public const int C_DUNGEON_MOB_FX_ID = 182;

		public const int C_DUNGEON_SEPITH_FX_ID = 8;

		public const int C_SHOP_OBJ_TYPE_MONEY = 1;

		public const int C_SHOP_OBJ_TYPE_ITEM = 2;

		public const int C_SHOP_OBJ_TYPE_ROLE = 3;

		public const int C_CRON_ACTION_COLOSSEUM = 1;

		public const int C_CRON_ACTION_ANNOUNCE = 2;

		public const int C_CRON_ACTION_DUNGEON_START = 3;

		public const int C_CRON_ACTION_ENDLESS_TOWER_START = 4;

		public const int C_CRON_ACTION_ENDLESS_TOWER_CLOSE = 5;

		public const int C_ENDLESS_TOWER_LIMIT_TYPE_LV = 1;

		public const int C_ENDLESS_TOWER_LIMIT_TYPE_JOB = 2;

		public const int C_ENDLESS_TOWER_LIMIT_TYPE_ELEMENT = 3;

		public static List<string> C_SLOW_LOADING_PANELS = new List<string>(6) { "panel_sub_orbment", "panel_sub_orbment_inventory", "panel_sub_orbment_slots", "panel_bracer_journal", "panel_bracer_journal_quest", "panel_gacha" };

		public static List<int> C_DEPLOYMENT_POSITION = new List<int> { 4, 2, 0, 6 };

		public static List<int> C_DEPLOYMENT_POSITION_WITH_Y = new List<int> { 4, 0, 2, 0, 0, 0, 6, 0 };
	}
}
