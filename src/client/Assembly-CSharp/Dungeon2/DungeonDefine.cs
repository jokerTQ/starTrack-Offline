using UnityEngine;

namespace Dungeon2
{
	public class DungeonDefine
	{
		public const float HURT_ANIMATION_DELAY = 0.5f;

		public const float INTERACT_ANIMATION_DELAY = 0f;

		public const float INTERACT_RECOVER_DELAY = 0.3f;

		public const float LOCK_INPUT_RECOVER_DELAY = 2f;

		public const float CLICK_DISTANCE_RANGE = 1f;

		public const float PLAYER_INTERACT_DISTANCE_RANGE = 1f;

		public const float MOVE_SPEED = 5f;

		public const float DOLL_SPAN = 0.8f;

		public const float DOLL_SCALE = 0.8f;

		public const string RES_ROOT = "Res_Root";

		public const string INTERACT_ANIM_STATUS = "Status";

		public const string INTERACT_ANIM_TRIGGER = "PlayAnime";

		public const string INTERACT_INPUT_LOCK_KEY = "PlayerInteractLock";

		public const string PREFS_ENEMY_LAST_POS_KEY = "EnemysLastPos";

		public const string TOKEN_PREFIX = "obj";

		public const string PROP_NAME = "Prop";

		public const string TOKEN_NAME = "Tokens";

		public const string PREFAB_EXTENSION = "prefab";

		public static readonly Vector3[] VEC_3_3_MAP = new Vector3[9]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(1f, 0f, 1f),
			new Vector3(-1f, 0f, 1f),
			new Vector3(-1f, 0f, -1f),
			new Vector3(1f, 0f, -1f)
		};

		public static readonly Vector3 MAP_OFFSET = new Vector3(0.5f, 0f, 0.5f);

		public static readonly string ROOT_PATH = "Assets/Game";

		public static readonly string ROOM_SOURCE = "dungeon/combine";

		public static readonly string ROOT_ROOM_SOURCE = "Assets/Game/art/" + ROOM_SOURCE;

		public static readonly string DATA_ROOM_PATH = string.Format("{0}/{1}", "dungeon", "room");

		public static readonly string ROOT_DATA_ROOM_PATH = string.Format("{0}/{1}/{2}", ROOT_PATH, "data", DATA_ROOM_PATH);

		public static readonly string DATA_FLOOR_PATH = string.Format("{0}/{1}", "dungeon", "floor");

		public static readonly string ROOT_DATA_FLOOR_PATH = string.Format("{0}/{1}/{2}", ROOT_PATH, "data", DATA_FLOOR_PATH);

		public static readonly string ART_ROOM_PREFAB_PATH = string.Format("{0}/dungeon/combine", "art");

		public static readonly string ROOT_ART_ROOM_PREFAB_PATH = string.Format("{0}/{1}", "Assets/Game", ART_ROOM_PREFAB_PATH);

		public static readonly string SERVER_FLOOR_INTERACTS_PATH = "Server/Data/dungeon/interact";

		public static readonly string SERVER_DATA_PATH = "Server/Data/dungeon";

		public static readonly string SERVER_FLOOR_LIST_FILE_NAME = "floor_list.json";

		public static readonly string SERVER_STAGE_MAP_NAME = "floor_map.json";

		public static readonly string[] PANEL_LIST = new string[1] { "panel_dungeon_collection" };

		public static readonly string ART_TOKEN_PATH = string.Format("{0}/item", "art");

		public static readonly string ART_CHARACTER_PATH = string.Format("{0}/character", "art");

		public static readonly string ART_DUNGEON_PATH = string.Format("{0}/dungeon/source", "art");

		public static readonly string ART_DECO_PATH = $"{ART_DUNGEON_PATH}/deco";

		public static readonly string ART_TILE_PATH = $"{ART_DUNGEON_PATH}/set";

		public static readonly string DUNGEON_JSON_DATA = "dungeon/json";

		public static readonly string DUNGEON_JSON_DATA_ROOT = string.Format("{0}/{1}/{2}", ROOT_PATH, "data", DUNGEON_JSON_DATA);

		public static readonly string DATA_ROOM_MENU_PATH = string.Format("{0}/{1}", "dungeon", "room_menu_list");

		public static readonly string ROOT_DATA_ROOM_MENU_PATH = string.Format("{0}/{1}/{2}", ROOT_PATH, "data", DATA_ROOM_MENU_PATH);
	}
}
