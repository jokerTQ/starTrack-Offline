using System.Collections.Generic;
using UnityEngine;

namespace Game.Camping
{
	public static class CampingDefine
	{
		public const string CHAR_MAIN = "oc001_01";

		public const string CHAR_TRADE = "sc012_01";

		public const string CHAR_CAPUA = "sc011_01";

		public const string CHAR_FAKE = "nm001_01";

		public const string ANIM_IDLE = "Idle";

		public const string ANIM_IDLE_STATE = "Base Layer.nrm_idle1";

		public const string ANIM_WALK = "Walk";

		public const string ANIM_BATTLE = "Battle";

		public const string ANIM_BATTLE_STATE = "Base Layer.bat_ready";

		public const string ANIM_REST = "Rest";

		public const string ANIM_REST_STATE = "Base Layer.nrm_rest";

		public const string ANIM_CAMP = "Camp";

		public const string ANIM_CAMP_STATE = "Base Layer.nrm_camp";

		public const int TYPE_TEAM = 0;

		public const int TYPE_TENT = 1;

		public const int TYPE_FIRE = 2;

		public const int TYPE_CONN = 3;

		public const int TYPE_FISH = 4;

		public const int TYPE_TRADE = 5;

		public const int TYPE_CAPUA = 6;

		public const string STR_PLAYER = "player";

		public const string STR_TEAM = "team";

		public const string STR_TRADE = "trade";

		public const string STR_CAPUA = "capua";

		public const string STR_TENT = "tent";

		public const string STR_FIRE = "fire";

		public const string STR_CONN = "conn";

		public const string STR_FISH = "fish";

		public const string LAYER_CLICKABLE_NAME = "MapTile";

		public const string HP_TOP = "hp_top";

		public const string HP_HEAD = "hp_eff_head";

		public const string CAMPING_NPC_DATA = "camping_npc_data";

		public const string FullCampingDataPath = "Assets/Game/data/camping/camping_npc_data.asset";

		public const string CampingDataPath = "data/camping";

		public static readonly string[] npctype;

		public static readonly string[] alltype;

		public static readonly int LAYER_CLICKABLE;

		public static readonly int LAYER_CLICKABLE_MASK;

		private static Dictionary<string, bool> _TBL_LEGIT_NPC;

		static CampingDefine()
		{
			npctype = new string[4] { "player", "team", "trade", "capua" };
			alltype = new string[8] { "player", "team", "trade", "capua", "tent", "fire", "conn", "fish" };
			LAYER_CLICKABLE = 0;
			LAYER_CLICKABLE_MASK = 0;
			_TBL_LEGIT_NPC = new Dictionary<string, bool>
			{
				{ "player", false },
				{ "team", true },
				{ "trade", true },
				{ "capua", true },
				{ "tent", true },
				{ "fire", false },
				{ "conn", false },
				{ "fish", false }
			};
			LAYER_CLICKABLE = LayerMask.NameToLayer("MapTile");
			LAYER_CLICKABLE_MASK = 1 << LAYER_CLICKABLE;
		}

		public static bool IsNPClegit(string key)
		{
			bool value = false;
			string key2 = key.Split('_')[0];
			if (_TBL_LEGIT_NPC.TryGetValue(key2, out value))
			{
				return value;
			}
			return false;
		}
	}
}
