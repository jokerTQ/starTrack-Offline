using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelGameSettingEvent : EventBase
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

		public PanelGameSettingEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}
	}
}
