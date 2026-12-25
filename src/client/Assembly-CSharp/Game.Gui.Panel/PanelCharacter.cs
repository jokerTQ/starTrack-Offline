using Game.Core.Event;
using Game.Core.Gui.Panel;

namespace Game.Gui.Panel
{
	public class PanelCharacter : PanelBase
	{
		private EventDispatcher<PanelCharacterEvent> _event;

		public EventDispatcher<PanelCharacterEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelCharacterEvent>();
				}
				return _event;
			}
			set
			{
				_event = value;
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
