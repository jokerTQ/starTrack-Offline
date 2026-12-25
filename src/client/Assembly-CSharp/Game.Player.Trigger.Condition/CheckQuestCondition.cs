using Game.Core.Common;
using Game.Player.Quest;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckQuestCondition : ITriggerCondition
	{
		public QuestTriggerCtype Ctype { get; set; }

		public int Id { get; set; }

		public QuestStatus Status { get; set; }

		public int Step { get; set; }

		public bool Check()
		{
			bool result = false;
			switch (Ctype)
			{
			case QuestTriggerCtype.CheckStatus:
				result = CheckStatus();
				break;
			case QuestTriggerCtype.CheckPendingStep:
				result = CheckPendingStep();
				break;
			case QuestTriggerCtype.CheckCompletedStep:
				result = CheckCompletedStep();
				break;
			case QuestTriggerCtype.CheckEverCompletedStep:
				result = CheckEverCompletedStep();
				break;
			}
			return result;
		}

		public int GetConditionId()
		{
			return 4144;
		}

		private bool CheckStatus()
		{
			switch (Status)
			{
			case QuestStatus.Unstartable:
			case QuestStatus.Startable:
				return Status == QuestUtil.GetStatus(Id);
			case QuestStatus.None:
			case QuestStatus.Pending:
			case QuestStatus.Completed:
			case QuestStatus.Failed:
			{
				QuestStatus status;
				return QuestUtil.GetStatusWithoutTriggerCheck(Id, out status) && Status == status;
			}
			default:
				return false;
			}
		}

		private bool CheckPendingStep()
		{
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(Id))
			{
				Game.Player.Quest.Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(Id);
				if (quest.Status == QuestStatus.Pending && quest.HasPendingStep())
				{
					return Step == quest.PendingStep;
				}
			}
			return false;
		}

		private bool CheckCompletedStep()
		{
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(Id))
			{
				Game.Player.Quest.Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(Id);
				if (!quest.HasPendingStep() && quest.Status == QuestStatus.Pending)
				{
					return Step == quest.CompletedStep;
				}
			}
			return false;
		}

		private bool CheckEverCompletedStep()
		{
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(Id))
			{
				Game.Player.Quest.Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(Id);
				if (quest.Status == QuestStatus.Completed)
				{
					return true;
				}
				if (quest.Status == QuestStatus.Pending)
				{
					return Step <= quest.CompletedStep;
				}
			}
			return false;
		}
	}
}
