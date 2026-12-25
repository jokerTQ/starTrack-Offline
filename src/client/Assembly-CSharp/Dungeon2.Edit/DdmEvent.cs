using Game.Core.Event;

namespace Dungeon2.Edit
{
	public sealed class DdmEvent : EventBase
	{
		public object[] Value { get; private set; }

		public DdmEvent(params object[] args)
		{
			Value = args;
		}
	}
}
