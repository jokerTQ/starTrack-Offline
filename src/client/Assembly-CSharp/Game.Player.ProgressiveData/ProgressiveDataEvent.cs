using Game.Core.Event;

namespace Game.Player.ProgressiveData
{
	public sealed class ProgressiveDataEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public ProgressiveDataEvent()
		{
		}

		public ProgressiveDataEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
