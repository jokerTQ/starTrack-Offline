using Game.Core.Event;

namespace Game.Player.Camping
{
	public sealed class CampingEvent : EventBase
	{
		public object EventArgs { get; set; }

		public CampingEvent(object obj = null)
		{
			EventArgs = obj;
		}
	}
}
