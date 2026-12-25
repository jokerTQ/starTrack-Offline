namespace Game.Player.Trigger.Action
{
	public sealed class SysMsgAction : ITriggerAction
	{
		public int Type { get; set; }

		public int MsgId { get; set; }

		public int ConfirmActId { get; set; }

		public int CancelActId { get; set; }

		public int GetActionId()
		{
			return 61443;
		}
	}
}
