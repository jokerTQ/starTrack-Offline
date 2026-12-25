using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin;
using Game.Player.Airship;
using Game.Scene;
using UnityEngine;

namespace Game.Gui.Panel.Cabin
{
	public class PanelCabin : PanelBase
	{
		public delegate void NotifyCancleEditCabinModeCB();

		public delegate void BackToMainMenuCB();

		private NotifyCancleEditCabinModeCB notifyCancleEditCabinModeCB;

		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UICabinMenu uiCabinMenu;

		[SerializeField]
		private UICabinBackButton uiCabinBackButton;

		private List<EventDelegate.Callback> cbRemoveCabinBtnFromOutList = new List<EventDelegate.Callback>();

		private List<EventDelegate.Callback> cbOnClickBridgeBtnFromOutList = new List<EventDelegate.Callback>();

		private PanelCabinManage panelCabinManage;

		private PanelCabinModify panelCabinModify;

		private PanelCabinBridge panelCabinBridge;

		private bool isInRemoveCabinMode;

		public void Hide()
		{
			BR.GCorePanelMgr.ClosePanel("panel_cabin");
			BR.GCorePanelMgr.LaunchPanel("panel_bridge", PanelAnchor.Center, PanelControlOption.ActivePanel, 14);
			BR.GCorePanelMgr.LaunchPanel("panel_main_titlelist", PanelAnchor.Top, PanelControlOption.ActivePanel, 16);
		}

		public void Show()
		{
			PlayFadeIn();
		}

		public void AddBridgeButtonOnClickCallback(EventDelegate.Callback callback)
		{
			if (!cbOnClickBridgeBtnFromOutList.Contains(callback))
			{
				cbOnClickBridgeBtnFromOutList.Add(callback);
			}
			uiCabinMenu.AddBridgeButtonOnClickCallback(callback);
		}

		public void AddRemoveCabinBtnCB(EventDelegate.Callback callback)
		{
			if (!cbRemoveCabinBtnFromOutList.Contains(callback))
			{
				cbRemoveCabinBtnFromOutList.Add(callback);
			}
			uiCabinMenu.AddOnClickRemoveButtonCB(callback);
		}

		public void AddBackFromRemoveCabinModeCB(NotifyCancleEditCabinModeCB callback)
		{
			notifyCancleEditCabinModeCB = (NotifyCancleEditCabinModeCB)Delegate.Combine(notifyCancleEditCabinModeCB, callback);
		}

		public void UseBackButton()
		{
			panelCabinBridge = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
			if ((bool)panelCabinBridge && !panelCabinBridge.DoHide())
			{
				BR.GPanelMgr.PushReturnEvent(OnClickBackButton);
				return;
			}
			panelCabinManage = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			if ((bool)panelCabinManage && !panelCabinManage.DoHide())
			{
				BR.GPanelMgr.PushReturnEvent(OnClickBackButton);
				return;
			}
			panelCabinModify = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			if ((bool)panelCabinModify && !panelCabinModify.DoHide())
			{
				BR.GPanelMgr.PushReturnEvent(OnClickBackButton);
			}
			else if (isInRemoveCabinMode || uiCabinMenu.IsHiding)
			{
				if (notifyCancleEditCabinModeCB != null)
				{
					notifyCancleEditCabinModeCB();
				}
				uiCabinMenu.DoShow();
				PlayFadeIn();
				isInRemoveCabinMode = false;
				BR.GPanelMgr.PushReturnEvent(OnClickBackButton);
			}
			else
			{
				SubSceneAirship subScene = SceneExploration.Instance.GetSubScene<SubSceneAirship>();
				subScene.isBackToCabin = false;
				TriggerRelease();
			}
		}

		public void Reset()
		{
			notifyCancleEditCabinModeCB = null;
			if (cbRemoveCabinBtnFromOutList.Count > 0)
			{
				for (int i = 0; i < cbRemoveCabinBtnFromOutList.Count; i++)
				{
					uiCabinMenu.RemoveOnClickRemoveButtonCB(cbRemoveCabinBtnFromOutList[i]);
				}
				cbRemoveCabinBtnFromOutList.Clear();
			}
			if (cbOnClickBridgeBtnFromOutList.Count > 0)
			{
				for (int j = 0; j < cbOnClickBridgeBtnFromOutList.Count; j++)
				{
					uiCabinMenu.RemoveBridgeButtonOnClickCallback(cbOnClickBridgeBtnFromOutList[j]);
				}
				cbOnClickBridgeBtnFromOutList.Clear();
			}
			LinkCallbackWithOtherPanel();
			uiCabinMenu.DoShow();
			PlayFadeIn();
		}

		public void TriggerRelease()
		{
			if (SingletonBase<PlayerAirship>.Instance.currentAirship != null)
			{
				SingletonBase<PlayerAirship>.Instance.currentAirship.gameObject.SetGoActive(bActive: false);
			}
			Hide();
		}

		private void OnClickBackButton()
		{
			UseBackButton();
		}

		protected override void OnPanelAwake()
		{
			BR.GPanelMgr.AddPanelAliveRef("panel_cabin_bridge", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_cabin_modify", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_cabin_manage", this);
		}

		private void OnStartLaunchedPanelCabinManageDo()
		{
			panelCabinManage = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
		}

		private void OnStartLaunchedPanelCabinModifyDo()
		{
			panelCabinModify = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			uiCabinMenu.AddOnClickPurchaseButtonCB(panelCabinModify.ShowUIPurchase);
			uiCabinMenu.AddOnClickInventoryButtonCB(panelCabinModify.ShowUIInventory);
		}

		private void OnStartLaunchedPanelCabinBridgeDo()
		{
			panelCabinBridge = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
		}

		protected override void OnPanelStart()
		{
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, OnStartLaunchedPanelCabinManageDo, PanelControlOption.ActivePanel, -1);
			PanelUtil.CheckToLaunchPanel("panel_cabin_modify", PanelAnchor.Center, OnStartLaunchedPanelCabinModifyDo, PanelControlOption.ActivePanel, -1);
			PanelUtil.CheckToLaunchPanel("panel_cabin_bridge", PanelAnchor.Center, OnStartLaunchedPanelCabinBridgeDo, PanelControlOption.ActivePanel, -1);
			uiCabinMenu.AddOnClickRemoveButtonCB(CbOnClickBackBtn);
			LinkCallbackWithOtherPanel();
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnClickBackButton);
			if (BR.GCorePanelMgr.HasPanel("panel_cabin_manage"))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_manage", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
			if (BR.GCorePanelMgr.HasPanel("panel_cabin_modify"))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_modify", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
			if (BR.GCorePanelMgr.HasPanel("panel_cabin_bridge"))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_bridge", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void PlayFadeIn()
		{
			_FadeIn.Play(forward: true);
		}

		private void OnOtherPanelLinkCallLaunchedPanelCabinModifyDo()
		{
			panelCabinModify = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			panelCabinModify.AddOnShowCallback(uiCabinMenu.Hide);
		}

		private void OnOtherPanelLinkCallLaunchedPanelCabinManageDo()
		{
			panelCabinManage = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			panelCabinManage.AddOnShowCallback(uiCabinMenu.Hide);
		}

		private void OnOtherPanelLinkCallLaunchedPanelCabinBridgeDo()
		{
			panelCabinBridge = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
			panelCabinBridge.AddOnShowCallback(uiCabinMenu.Hide);
		}

		private void LinkCallbackWithOtherPanel()
		{
			PanelUtil.CheckToLaunchPanel("panel_cabin_modify", PanelAnchor.Center, OnOtherPanelLinkCallLaunchedPanelCabinModifyDo, PanelControlOption.ActivePanel, -1);
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, OnOtherPanelLinkCallLaunchedPanelCabinManageDo, PanelControlOption.ActivePanel, -1);
			PanelUtil.CheckToLaunchPanel("panel_cabin_bridge", PanelAnchor.Center, OnOtherPanelLinkCallLaunchedPanelCabinBridgeDo, PanelControlOption.ActivePanel, -1);
		}

		private void CbOnClickBackBtn()
		{
			isInRemoveCabinMode = true;
			uiCabinMenu.DoHide();
			panelCabinModify.ShowModifyBG();
		}
	}
}
