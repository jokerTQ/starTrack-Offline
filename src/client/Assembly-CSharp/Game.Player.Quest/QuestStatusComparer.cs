using System.Collections.Generic;

namespace Game.Player.Quest
{
	public class QuestStatusComparer : IEqualityComparer<QuestStatus>
	{
		public bool Equals(QuestStatus x, QuestStatus y)
		{
			return x == y;
		}

		public int GetHashCode(QuestStatus x)
		{
			return (int)x;
		}
	}
}
