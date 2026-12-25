using Game.Core.Event;

namespace Game.Player.Quest
{
	public sealed class QuestEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public QuestEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
