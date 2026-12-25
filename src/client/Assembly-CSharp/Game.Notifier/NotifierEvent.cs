using Game.Core.Event;

namespace Game.Notifier
{
	public sealed class NotifierEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public NotifierEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
