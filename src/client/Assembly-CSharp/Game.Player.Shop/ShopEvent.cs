using Game.Core.Event;

namespace Game.Player.Shop
{
	public sealed class ShopEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ShopEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
