namespace Game.Gui.Component.BracerJournal
{
	public static class LabelSpriteName
	{
		public const string BTN_MAIM_ITEM = "btn_MainItem";

		public const string BTN_SUB_ITEM = "btn_SubItem";

		public static string GetSpriteName(int titleLevel)
		{
			switch (titleLevel)
			{
			case 1:
				return "btn_MainItem";
			case 2:
			case 3:
				return "btn_SubItem";
			default:
				return null;
			}
		}
	}
}
