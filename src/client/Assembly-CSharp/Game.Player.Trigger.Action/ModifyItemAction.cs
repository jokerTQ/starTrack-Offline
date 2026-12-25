namespace Game.Player.Trigger.Action
{
	public sealed class ModifyItemAction : ITriggerAction
	{
		public int ItemId { get; set; }

		public int Val { get; set; }

		public int GetActionId()
		{
			return 8208;
		}
	}
}
