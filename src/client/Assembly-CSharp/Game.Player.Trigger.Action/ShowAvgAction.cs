namespace Game.Player.Trigger.Action
{
	public sealed class ShowAvgAction : ITriggerAction
	{
		public int Id { get; set; }

		public int GetActionId()
		{
			return 61440;
		}
	}
}
