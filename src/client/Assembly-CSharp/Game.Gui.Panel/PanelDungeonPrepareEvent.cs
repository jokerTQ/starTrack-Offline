using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelDungeonPrepareEvent : EventBase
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

		public PanelDungeonPrepareEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
