namespace Game.Player.Trigger.Action
{
	public sealed class ShowPanelAction : ITriggerAction
	{
		public string Name { get; set; }

		public object[] Params { get; set; }

		public int GetActionId()
		{
			return 61441;
		}
	}
}
