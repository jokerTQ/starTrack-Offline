using Game.Core.Event;

namespace Game.Player.Redeem
{
	public sealed class RedeemEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public RedeemEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
