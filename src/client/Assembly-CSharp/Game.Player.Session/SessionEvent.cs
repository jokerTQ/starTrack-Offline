using Game.Core.Event;

namespace Game.Player.Session
{
	public sealed class SessionEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public SessionEvent()
		{
			EventArgs = null;
		}

		public SessionEvent(object eventArgs)
		{
			EventArgs = eventArgs;
		}
	}
}
