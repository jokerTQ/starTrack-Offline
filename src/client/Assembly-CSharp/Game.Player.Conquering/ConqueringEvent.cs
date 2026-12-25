using Game.Core.Event;

namespace Game.Player.Conquering
{
	public sealed class ConqueringEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ConqueringEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
