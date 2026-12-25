using Game.Core.Event;

namespace Game.Player.BeginnerCarnival
{
	public sealed class BeginnerCarnivalEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public BeginnerCarnivalEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
