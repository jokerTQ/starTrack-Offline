using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelBridgeEvent : EventBase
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

		public PanelBridgeEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
