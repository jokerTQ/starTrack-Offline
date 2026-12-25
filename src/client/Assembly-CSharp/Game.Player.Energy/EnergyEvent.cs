using Game.Core.Event;

namespace Game.Player.Energy
{
	public sealed class EnergyEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public EnergyEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
