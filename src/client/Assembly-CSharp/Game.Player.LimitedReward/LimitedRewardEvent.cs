using Game.Core.Event;

namespace Game.Player.LimitedReward
{
	public sealed class LimitedRewardEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public LimitedRewardEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
