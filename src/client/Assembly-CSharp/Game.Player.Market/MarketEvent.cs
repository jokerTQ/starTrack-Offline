using Game.Core.Event;

namespace Game.Player.Market
{
	public sealed class MarketEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public MarketEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
