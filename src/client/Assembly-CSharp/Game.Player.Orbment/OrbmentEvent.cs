using Game.Core.Event;

namespace Game.Player.Orbment
{
	public sealed class OrbmentEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public OrbmentEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
