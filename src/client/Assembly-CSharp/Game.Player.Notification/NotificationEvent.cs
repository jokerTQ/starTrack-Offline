using Game.Core.Event;

namespace Game.Player.Notification
{
	public sealed class NotificationEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public NotificationEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
