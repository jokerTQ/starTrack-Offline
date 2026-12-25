namespace Game.Player.Trigger.Action
{
	public sealed class OpenShopAction : ITriggerAction
	{
		public int Id { get; set; }

		public int GetActionId()
		{
			return 8304;
		}
	}
}
