using Game.Core.Event;

namespace Game.Player.EventDungeon
{
	public sealed class EventDungeonEvent : EventBase
	{
		private object _value;

		public object Value => _value;

		public EventDungeonEvent()
		{
		}

		public EventDungeonEvent(object value)
		{
			_value = value;
		}
	}
}
