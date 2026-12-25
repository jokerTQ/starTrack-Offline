namespace Game.Player.Trigger.Action
{
	public sealed class ModifyEnergyAction : ITriggerAction
	{
		public int Val { get; set; }

		public int GetActionId()
		{
			return 8193;
		}
	}
}
