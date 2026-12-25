using Game.Core.Event;

namespace Game.Player.Referee
{
	public sealed class RefereeEvent : EventBase
	{
		public object EventArgs { get; set; }
	}
}
