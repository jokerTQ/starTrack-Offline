using Game.Core.Event;

namespace Game.Player.MonsterBook
{
	public sealed class MonsterBookEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public MonsterBookEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
