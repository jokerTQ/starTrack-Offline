using System.Collections.Generic;

namespace Game.Player.Quest
{
	public class QuestQualificationConditionChangedEventArgs
	{
		public int ConditionId { get; set; }

		public IEnumerable<int> QuestIds { get; set; }
	}
}
