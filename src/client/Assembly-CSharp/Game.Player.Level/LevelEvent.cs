using Game.Core.Event;

namespace Game.Player.Level
{
	public sealed class LevelEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public LevelEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
