using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelTelegramEvent : EventBase
	{
		private object _arg;

		public object Arg
		{
			get
			{
				return _arg;
			}
			set
			{
				_arg = value;
			}
		}

		public PanelTelegramEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
