using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelShopEvent : EventBase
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

		public PanelShopEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
