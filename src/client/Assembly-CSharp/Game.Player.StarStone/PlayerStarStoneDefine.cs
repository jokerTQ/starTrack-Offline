namespace Game.Player.StarStone
{
	public class PlayerStarStoneDefine
	{
		public const int STAR_STONE_PANEL_MAX_COUNT = 8;

		public const int STAR_STONE_STRENGTHEN_PANEL_MAX_COUNT = 9;

		public const int STAR_STONE_SACRIFICE_LIST_MAX_COUNT = 5;

		public const int ELEMENT_EMPTY = 0;

		public const int STONE_ITEM_CLASS = 16;

		public static string[] STAR_STONE_ELEMENT_NAME = new string[8] { "empty", "earth", "water", "fire", "wind", "time", "sky", "mirage" };

		public static string STAR_STONE_SPRITE_NAME = "ui_common_icon_starstone";

		public static string STAR_STONE_TEXT_SPRITE_NAME = "ui_dungeon_art_icon";

		public static string GetStoneSpriteName(int elementNum)
		{
			return $"{STAR_STONE_SPRITE_NAME}_{STAR_STONE_ELEMENT_NAME[elementNum]}";
		}

		public static string GetStoneTextSpriteName(int elementNum)
		{
			if (elementNum == 0)
			{
				return string.Empty;
			}
			return $"{STAR_STONE_TEXT_SPRITE_NAME}_{STAR_STONE_ELEMENT_NAME[elementNum]}";
		}

		public static string GetStoneElementName(int elementNum)
		{
			if (elementNum == 0)
			{
				return string.Empty;
			}
			return STAR_STONE_ELEMENT_NAME[elementNum];
		}
	}
}
