namespace Game.Player.Trigger.Action
{
	public sealed class EnterDungeonAction : ITriggerAction
	{
		public int InstanceId { get; set; }

		public int SectionId { get; set; }

		public int GetActionId()
		{
			return 8272;
		}
	}
}
