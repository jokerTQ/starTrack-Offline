using Game.Core.Event;

namespace Game.Player.Gm
{
	public sealed class GmEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public GmEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
