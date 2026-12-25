using Game.Core.Gui.Panel;
using Game.Gui.Component.Colosseum;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelColosseumRanking : PanelBase
	{
		[SerializeField]
		private UIColosseumRank uiColosseumRank;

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
			uiColosseumRank.CbRequestMyRank();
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
			BR.GCorePanelMgr.ClosePanel("panel_colosseum_ranking");
		}
	}
}
