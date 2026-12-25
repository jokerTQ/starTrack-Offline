using Game.Player.Quest;

namespace Game.Player.Trigger.Action
{
	public sealed class ModifyQuestAction : ITriggerAction
	{
		public QuestTriggerAtype Atype { get; set; }

		public int Id { get; set; }

		public int Step { get; set; }

		public int GetActionId()
		{
			return 8224;
		}
	}
}
