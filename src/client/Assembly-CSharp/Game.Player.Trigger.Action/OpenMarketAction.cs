namespace Game.Player.Trigger.Action
{
	public sealed class OpenMarketAction : ITriggerAction
	{
		public int Id { get; set; }

		public int GetActionId()
		{
			return 8305;
		}
	}
}
