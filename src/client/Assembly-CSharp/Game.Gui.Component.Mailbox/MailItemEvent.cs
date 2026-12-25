using Game.Core.Event;

namespace Game.Gui.Component.Mailbox
{
	public sealed class MailItemEvent : EventBase
	{
		private object _value;

		public object Value => _value;

		public MailItemEvent()
		{
		}

		public MailItemEvent(object value)
		{
			_value = value;
		}
	}
}
