using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Generic
{
	public class UIBridgeGeneric : UICabinTabContent
	{
		[SerializeField]
		private UIBridgeGenericInfo uiInfo;

		public void Init()
		{
			InitBase();
			uiInfo.Init();
		}

		public override void Show()
		{
			if (!base.IsShowing)
			{
				base.Show();
				uiInfo.Show();
				uiInfo.SetContent(null);
			}
		}

		public override void Refresh()
		{
			if (uiInfo.IsShowing)
			{
				uiInfo.SetContent(null);
			}
		}
	}
}
