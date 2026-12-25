namespace Game.Player.Trigger.Action
{
	public sealed class ModifyNotificationAction : ITriggerAction
	{
		public int[] Notifications { get; set; }

		public int GetActionId()
		{
			return 8336;
		}
	}
}
