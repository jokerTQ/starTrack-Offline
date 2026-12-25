using Game.Core.Event;

namespace Game.Player.Friend
{
	public sealed class FriendEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public FriendEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
