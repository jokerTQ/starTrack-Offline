using Game.Core.Event;

namespace Game.Player.Role
{
	public sealed class RoleEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public RoleEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
