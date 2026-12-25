using Game.Player.Currency;

namespace Game.Player.Trigger.Action
{
	public sealed class ModifyCurrencyAction : ITriggerAction
	{
		public CurrencyType Type { get; set; }

		public long Val { get; set; }

		public int GetActionId()
		{
			return 8192;
		}
	}
}
