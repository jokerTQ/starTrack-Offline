using Game.Core.Gui.Panel;
using Game.Gui.Component.Colosseum;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelColosseumReward : PanelBase
	{
		[SerializeField]
		private UIColosseumReward uiColosseumReward;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			uiColosseumReward.RequestReward();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_colosseum_reward");
		}
	}
}
