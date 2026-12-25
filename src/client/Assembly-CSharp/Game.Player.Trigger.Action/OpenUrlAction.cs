namespace Game.Player.Trigger.Action
{
	public sealed class OpenUrlAction : ITriggerAction
	{
		public string Name { get; set; }

		public int GetActionId()
		{
			return 8368;
		}
	}
}
