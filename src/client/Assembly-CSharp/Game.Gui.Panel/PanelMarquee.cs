using Game.Core.Gui.Panel;
using Game.Gui.Component.Marquee;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMarquee : PanelBase
	{
		[SerializeField]
		private UIMarquee _marquee;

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

		public void AddMsg(string txt)
		{
			_marquee.SendMsg(txt);
		}

		public bool Isbusy()
		{
			return _marquee.IsBusy;
		}
	}
}
