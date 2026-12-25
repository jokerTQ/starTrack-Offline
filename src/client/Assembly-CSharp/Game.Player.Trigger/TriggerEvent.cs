using Game.Core.Event;

namespace Game.Player.Trigger
{
	public sealed class TriggerEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public TriggerEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
