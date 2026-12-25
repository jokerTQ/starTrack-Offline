using Game.Core.Event;

namespace Game.Player.Mall
{
	public sealed class MallEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public MallEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
