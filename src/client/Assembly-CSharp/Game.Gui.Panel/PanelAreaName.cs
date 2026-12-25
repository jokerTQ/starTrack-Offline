using Game.Core.Event;
using Game.Core.Gui.Panel;

namespace Game.Gui.Panel
{
	public class PanelAreaName : PanelBase
	{
		public UILabel AreaName;

		private EventDispatcher<PanelAreaNameEvent> _event;

		public EventDispatcher<PanelAreaNameEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelAreaNameEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}
	}
}
