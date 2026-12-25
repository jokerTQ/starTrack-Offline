using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRewardMission : PanelBase
	{
		[SerializeField]
		private UIButton _btnMission;

		[SerializeField]
		private UIButton _btnPowerUp;

		[SerializeField]
		private UIButton _btnEvent;

		[SerializeField]
		private UIButton _btnExit;

		private int TimeOutCount;

		protected override void OnPanelAwake()
		{
			_btnMission.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnButtonMissionClick;
			_btnPowerUp.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnButtonPowerUpClick;
			_btnEvent.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnButtonEventClick;
			_btnExit.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnButtonExitClick;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (BR.GPanelMgr.HasReturnEvent())
			{
				TimeOutCount = 0;
				TryCallReturnEvent();
			}
		}

		private void TryCallReturnEvent()
		{
			TimeOutCount++;
			BR.GPanelMgr.DoReturnFunc();
			if (BR.GPanelMgr.HasReturnEvent() && TimeOutCount < 8)
			{
				TryCallReturnEvent();
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnButtonMissionClick(GameObject go)
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_main_chardemo");
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_main_menubtn");
			PanelDelegation.PreOpenPage = 1;
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_district_map", PanelAnchor.Center, PanelControlOption.ActivePanel, 15);
			OnButtonExitClick(null);
		}

		private void OnButtonPowerUpClick(GameObject go)
		{
			object[] args = new object[1] { UIRolePageType.Training };
			BR.GCorePanelMgr.LaunchPanel("panel_role", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
			OnButtonExitClick(null);
		}

		private void OnButtonEventClick(GameObject go)
		{
			PanelQuickBar panel = BR.GCorePanelMgr.GetPanel<PanelQuickBar>("panel_main_quickbar");
			if (panel != null)
			{
				panel.EventGroupButtonClick();
			}
			OnButtonExitClick(null);
		}

		private void OnButtonExitClick(GameObject go)
		{
			BR.GCorePanelMgr.ClosePanel("panel_rewardmission");
		}
	}
}
