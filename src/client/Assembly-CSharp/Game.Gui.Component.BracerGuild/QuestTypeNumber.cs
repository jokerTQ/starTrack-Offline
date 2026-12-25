using Game.Player.Quest;

namespace Game.Gui.Component.BracerGuild
{
	public static class QuestTypeNumber
	{
		public const int MAIN_TYAPE = 19986;

		public const int EXTENSION_TYAPE = 19987;

		public const int FETTERS_TYAPE = 19988;

		public const int DAILY_TYAPE = 19989;

		public const int ACTIVITY_TYAPE = 19990;

		public static int GetTypeNumber(QuestType qusetType)
		{
			switch (qusetType)
			{
			case QuestType.Main:
				return 19986;
			case QuestType.Side:
				return 19987;
			case QuestType.Kizuna:
				return 19988;
			case QuestType.Daily:
				return 19989;
			case QuestType.Event:
				return 19990;
			default:
				return -1;
			}
		}
	}
}
