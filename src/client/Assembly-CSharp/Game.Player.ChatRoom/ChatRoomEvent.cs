using Game.Core.Event;

namespace Game.Player.ChatRoom
{
	public sealed class ChatRoomEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ChatRoomEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
