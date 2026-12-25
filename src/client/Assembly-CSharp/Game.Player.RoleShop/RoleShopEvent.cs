using Game.Core.Event;

namespace Game.Player.RoleShop
{
	public sealed class RoleShopEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public RoleShopEvent()
		{
			EventArgs = null;
		}

		public RoleShopEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
