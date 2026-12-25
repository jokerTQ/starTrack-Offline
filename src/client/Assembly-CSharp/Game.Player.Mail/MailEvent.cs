using Game.Core.Event;

namespace Game.Player.Mail
{
	public sealed class MailEvent : EventBase
	{
		private object _value;

		public object Value => _value;

		public MailEvent()
		{
		}

		public MailEvent(object value)
		{
			_value = value;
		}
	}
}
