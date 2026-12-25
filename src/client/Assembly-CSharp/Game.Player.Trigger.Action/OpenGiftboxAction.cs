namespace Game.Player.Trigger.Action
{
	public sealed class OpenGiftboxAction : ITriggerAction
	{
		public int Id { get; set; }

		public int GetActionId()
		{
			return 8209;
		}
	}
}
