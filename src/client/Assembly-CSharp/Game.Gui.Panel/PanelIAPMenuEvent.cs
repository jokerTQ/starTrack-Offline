using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelIAPMenuEvent : EventBase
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

		public PanelIAPMenuEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
