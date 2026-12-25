namespace Game.Player.Trigger.Action
{
	public sealed class CreateRoleAction : ITriggerAction
	{
		public int ID { get; set; }

		public int Amount { get; set; }

		public int Type { get; set; }

		public int GetActionId()
		{
			return 8352;
		}
	}
}
