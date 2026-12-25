using Game.Player.Quest;

namespace Game.Player.Exploration
{
	public static class ExplorationUtil
	{
		public static bool CheckQuestStartable(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			if (status == QuestStatus.Startable)
			{
				return true;
			}
			return false;
		}

		public static bool CheckQuestBrowsable(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			if (QuestUtil.IsBrowsable(questID) && status != QuestStatus.Completed && status != QuestStatus.Pending && status != QuestStatus.Failed)
			{
				return true;
			}
			return false;
		}
	}
}
