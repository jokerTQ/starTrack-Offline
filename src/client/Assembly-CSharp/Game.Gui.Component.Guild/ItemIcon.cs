namespace Game.Gui.Component.Guild
{
	public static class ItemIcon
	{
		private const int _ICON_MIRA = 93;

		private const int _ICON_CASH = 91;

		private const int _ICON_EARTH = 191;

		private const int _ICON_WATER = 192;

		private const int _ICON_FIRE = 193;

		private const int _ICON_WIND = 194;

		private const int _ICON_TIME = 195;

		private const int _ICON_SPACE = 196;

		private const int _ICON_MIRAGE = 197;

		private const int _ICON_MINERAL = 10041;

		public static int GetIconID(int id)
		{
			switch (id)
			{
			case 1:
				return 91;
			case 16:
				return 93;
			case 32:
				return 191;
			case 33:
				return 192;
			case 34:
				return 193;
			case 35:
				return 194;
			case 36:
				return 195;
			case 37:
				return 196;
			case 38:
				return 197;
			default:
				return 10041;
			}
		}
	}
}
