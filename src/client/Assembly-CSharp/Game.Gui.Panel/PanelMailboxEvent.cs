using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelMailboxEvent : EventBase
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

		public PanelMailboxEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
