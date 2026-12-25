using Game.Core.Event;

namespace Game.Player.Challenge
{
	public sealed class ChallengeEvent : EventBase
	{
		public object EventArgs { get; set; }
	}
}
