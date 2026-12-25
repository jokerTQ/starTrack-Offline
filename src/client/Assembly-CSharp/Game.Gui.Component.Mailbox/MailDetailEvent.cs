using Game.Core.Event;

namespace Game.Gui.Component.Mailbox
{
	public sealed class MailDetailEvent : EventBase
	{
		private object _value;

		public object Value => _value;

		public MailDetailEvent()
		{
		}

		public MailDetailEvent(object value)
		{
			_value = value;
		}
	}
}
