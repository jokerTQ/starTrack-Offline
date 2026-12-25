using Game.Core.Event;

namespace Game.Gui.Component.Common
{
	public sealed class UIPanelInputEvent : EventBase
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

		public UIPanelInputEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
