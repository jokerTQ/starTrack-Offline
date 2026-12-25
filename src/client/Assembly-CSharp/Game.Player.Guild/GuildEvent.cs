using Game.Core.Event;

namespace Game.Player.Guild
{
	public sealed class GuildEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public GuildEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
