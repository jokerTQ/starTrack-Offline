using Game.Core.Event;

namespace Game.Player.TrainingEvent
{
	public sealed class TrainingEventEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public TrainingEventEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
