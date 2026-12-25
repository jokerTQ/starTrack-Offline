using Game.Core.Event;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public BscRuntimeEvent(object eventArgs = null)
		{
			EventArgs = eventArgs;
		}
	}
}
