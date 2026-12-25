using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelTransmuteEvent : EventBase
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

		public PanelTransmuteEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
