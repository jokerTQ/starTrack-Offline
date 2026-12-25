using Game.Core.Event;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDistrict : PanelBase
	{
		private bool hasInit;

		public GameObject PanelAnchor;

		private EventDispatcher<PanelDistrictEvent> _event = new EventDispatcher<PanelDistrictEvent>();

		public bool HasInit
		{
			get
			{
				return hasInit;
			}
			set
			{
				hasInit = value;
			}
		}

		public EventDispatcher<PanelDistrictEvent> Event
		{
			get
			{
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
		}
	}
}
