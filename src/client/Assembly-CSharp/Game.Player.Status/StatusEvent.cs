using Game.Core.Event;

namespace Game.Player.Status
{
	public sealed class StatusEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public StatusEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
