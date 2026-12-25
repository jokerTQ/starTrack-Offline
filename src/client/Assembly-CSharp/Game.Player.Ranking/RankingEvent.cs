using Game.Core.Event;

namespace Game.Player.Ranking
{
	public sealed class RankingEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public RankingEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
