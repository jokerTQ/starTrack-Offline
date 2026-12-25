using Game.Core.Event;

namespace Game.Player.Raid
{
	public sealed class RaidEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public RaidEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
