using Game.Core.Common;
using Game.Player.Quest;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckQuestMobCondition : ITriggerCondition
	{
		public int Id { get; set; }

		public int MobId { get; set; }

		public int Count { get; set; }

		public bool Check()
		{
			if (!SingletonBase<PlayerQuest>.Instance.HasQuest(Id))
			{
				return false;
			}
			Game.Player.Quest.Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(Id);
			if (!quest.HasPendingStep())
			{
				return false;
			}
			return quest.PendingStepData.GetKilledMobCount(MobId) >= Count;
		}

		public int GetConditionId()
		{
			return 4146;
		}
	}
}
