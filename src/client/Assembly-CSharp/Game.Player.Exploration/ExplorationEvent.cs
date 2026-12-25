using Game.Core.Event;

namespace Game.Player.Exploration
{
	public sealed class ExplorationEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ExplorationEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
