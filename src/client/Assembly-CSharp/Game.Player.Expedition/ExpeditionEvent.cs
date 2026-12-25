using Game.Core.Event;

namespace Game.Player.Expedition
{
	public sealed class ExpeditionEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ExpeditionEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
