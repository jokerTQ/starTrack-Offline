using Game.Player.StarStone;

namespace Game.Player.StarPlate
{
	public class PlayerStarPlateDefine
	{
		public const int ELEMENT_MAX = 7;

		public const int MAX_SOCKET_NUM = 13;

		public const int SOCKET_NO_STONE = -1;

		public const int SLOT_SKILL_GROUP_OPEN = 1;

		public const int DEFAULT_SLOT_SKILL_GROUP = 0;

		public const string SWITCHER_NAME = "PlayerStarPlate";

		public const int CREATE_SLOT_SKILL_GROUP_NUM = 10;

		public const int CREATE_SKILL_GROUP_NUM = 12;

		public const int CREATE_EXTRA_SKILL_NUM = 8;

		public const int SET_SLOT_SKILL_GROUP_TEXT_ID = 2002001;

		public const int OPEN_SLOT_SKILL_GROUP_TEXT_ID = 2002002;

		public const int SLOT_SKILL_GROUP_ID_ZERO = 2002032;

		public static string STAR_SOCKET_SPRITE_NAME = "ui_orbment_star_socket";

		public static string CONNECT_SPRITE_NAME = "Sprite_Connection";

		public static string SUM_ELEMENT_SPRITE_NAME = "ui_common_icon_star_attributes";

		public static string GetSocketSpriteName(int elementNum)
		{
			return $"{STAR_SOCKET_SPRITE_NAME}_{PlayerStarStoneDefine.STAR_STONE_ELEMENT_NAME[elementNum]}";
		}

		public static string GetElementTypeSpriteName(int elementType)
		{
			return $"{SUM_ELEMENT_SPRITE_NAME}_{PlayerStarStoneDefine.STAR_STONE_ELEMENT_NAME[elementType]}";
		}
	}
}
