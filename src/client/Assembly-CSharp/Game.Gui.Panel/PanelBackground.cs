using Game.Core.Event;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBackground : PanelBase
	{
		private EventDispatcher<PanelBackgroundEvent> _event;

		public UISprite MainBackground;

		public GameObject Mask;

		public EventDispatcher<PanelBackgroundEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelBackgroundEvent>();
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
			MainBackground = null;
			Mask = null;
		}
	}
}
