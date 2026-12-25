using Game.Core.Event;

namespace Game.Player.Currency
{
	public sealed class CurrencyEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public CurrencyEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
