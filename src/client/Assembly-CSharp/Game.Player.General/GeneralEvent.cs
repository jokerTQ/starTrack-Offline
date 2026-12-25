using Game.Core.Event;

namespace Game.Player.General
{
	public sealed class GeneralEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public GeneralEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
