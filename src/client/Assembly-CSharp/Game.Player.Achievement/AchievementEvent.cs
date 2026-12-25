using Game.Core.Event;

namespace Game.Player.Achievement
{
	public sealed class AchievementEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public AchievementEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
