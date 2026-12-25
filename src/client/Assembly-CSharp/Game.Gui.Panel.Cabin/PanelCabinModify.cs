using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin.Modify;
using Game.Gui.Component.Cabin.Modify.Inventory;
using Game.Gui.Component.Cabin.Modify.Purchase;
using Game.Player.Airship;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Cabin
{
	public class PanelCabinModify : PanelBase
	{
		public enum Tab
		{
			None,
			purchase,
			inventory
		}

		public delegate void NotifyCancleEditCabinModeCB();

		private const string PANEL_LOADING_LOCK_KEY = "PanelCabinManage";

		private NotifyCancleEditCabinModeCB notifyCancelEditCabinModeCB;

		[SerializeField]
		private UICabinModify uiCabinModify;

		[SerializeField]
		private GameObject modifyBGObj;

		private List<EventDelegate> cbOnShowList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnShowFromOutList = new List<EventDelegate.Callback>();

		private List<EventDelegate> cbOnHideList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnHideFromOutList = new List<EventDelegate.Callback>();

		private List<UIInventoryPageItem.OnClickPageItemCB> cbOnClickInventoryPageItemFromOutList = new List<UIInventoryPageItem.OnClickPageItemCB>();

		private List<UIPurchasePageItem.OnClickPageItemCB> cbOnClickPurchasePageItemFromOutList = new List<UIPurchasePageItem.OnClickPageItemCB>();

		private bool haveReciveServerResponse;

		public CabinModleType CabinTypeNeedToShow
		{
			get
			{
				return uiCabinModify.CabinTypeNeedToShow;
			}
			set
			{
				uiCabinModify.CabinTypeNeedToShow = value;
			}
		}

		protected override void OnPanelAwake()
		{
			HideModifyBG();
		}

		protected override void OnPanelStart()
		{
			base.enabled = false;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		public bool DoHide()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: true);
			if (uiCabinModify.SomeUITriggerByUIInventory)
			{
				PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
				panel.DoHide();
				ShowUIInventory();
				return false;
			}
			if (uiCabinModify.SomeUITriggerByUIPurchase)
			{
				PanelCabinManage panel2 = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
				panel2.DoHide();
				ShowUIPurchase();
				return false;
			}
			RemoveOnClickInventoryPageItemCBFromOut();
			RemoveOnClickPurchasePageItemCBFromOut();
			uiCabinModify.DoHide();
			EventDelegate.Execute(cbOnHideList);
			HideModifyBG();
			return true;
		}

		public void ShowModifyBG()
		{
			modifyBGObj.SetGoActive(bActive: true);
			BR.GCorePanelMgr.LaunchPanel("panel_cabin", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		public void HideModifyBG()
		{
			modifyBGObj.SetGoActive(bActive: false);
		}

		public void ShowUIPurchase()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: false);
			uiCabinModify.DoShow();
			EventDelegate.Execute(cbOnShowList);
			ShowModifyBG();
			uiCabinModify.SomeUITriggerByUIPurchase = false;
		}

		public void ShowUIInventory()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: false);
			uiCabinModify.DoShow();
			uiCabinModify.SwitchTab(Tab.inventory);
			EventDelegate.Execute(cbOnShowList);
			ShowModifyBG();
			uiCabinModify.SomeUITriggerByUIInventory = false;
		}

		public bool IsTweenMoving()
		{
			return uiCabinModify.IsTweenMoving;
		}

		public void AddOnShowCallback(EventDelegate.Callback callback)
		{
			cbOnShowFromOutList.Add(callback);
			EventDelegate.Add(cbOnShowList, callback);
		}

		public void AddOnHideCallback(EventDelegate.Callback callback)
		{
			cbOnHideFromOutList.Add(callback);
			EventDelegate.Add(cbOnHideList, callback);
		}

		public void RemoveOnHideCallback(EventDelegate.Callback callback)
		{
			cbOnHideFromOutList.Remove(callback);
			EventDelegate.Remove(cbOnHideList, callback);
		}

		public void AddCancelEditCabinModeCB(NotifyCancleEditCabinModeCB callback)
		{
			notifyCancelEditCabinModeCB = (NotifyCancleEditCabinModeCB)Delegate.Combine(notifyCancelEditCabinModeCB, callback);
		}

		public void AddOnClickInventoryPageItemCB(UIInventoryPageItem.OnClickPageItemCB callback)
		{
			cbOnClickInventoryPageItemFromOutList.Add(callback);
			uiCabinModify.AddOnClickInventoryPageItemCB(callback);
		}

		public void AddOnClickPurchasePageItemCB(UIPurchasePageItem.OnClickPageItemCB callback)
		{
			cbOnClickPurchasePageItemFromOutList.Add(callback);
			uiCabinModify.AddOnClickPurchasePageItemCB(callback);
		}

		public void Reset()
		{
			Timing.KillCoroutines(GetInstanceID());
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
			if (cbOnShowFromOutList.Count > 0)
			{
				for (int i = 0; i < cbOnShowFromOutList.Count; i++)
				{
					EventDelegate.Remove(cbOnShowList, cbOnShowFromOutList[i]);
				}
				cbOnShowFromOutList.Clear();
			}
			if (cbOnHideFromOutList.Count > 0)
			{
				for (int j = 0; j < cbOnHideFromOutList.Count; j++)
				{
					EventDelegate.Remove(cbOnHideList, cbOnHideFromOutList[j]);
				}
				cbOnHideFromOutList.Clear();
			}
			RemoveOnClickInventoryPageItemCBFromOut();
			RemoveOnClickPurchasePageItemCBFromOut();
			notifyCancelEditCabinModeCB = null;
			DoHide();
		}

		private void RemoveOnClickInventoryPageItemCBFromOut()
		{
			if (cbOnClickInventoryPageItemFromOutList.Count > 0)
			{
				for (int i = 0; i < cbOnClickInventoryPageItemFromOutList.Count; i++)
				{
					uiCabinModify.RemoveOnClickInventoryPageItemCB(cbOnClickInventoryPageItemFromOutList[i]);
				}
				cbOnClickInventoryPageItemFromOutList.Clear();
			}
		}

		private void RemoveOnClickPurchasePageItemCBFromOut()
		{
			if (cbOnClickPurchasePageItemFromOutList.Count > 0)
			{
				for (int i = 0; i < cbOnClickPurchasePageItemFromOutList.Count; i++)
				{
					uiCabinModify.RemoveOnClickPurchasePageItemCB(cbOnClickPurchasePageItemFromOutList[i]);
				}
				cbOnClickPurchasePageItemFromOutList.Clear();
			}
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelCabinManage");
		}

		private IEnumerator<float> WaitForServerResponse()
		{
			yield return Timing.WaitForSeconds(0.7f);
			float waitingTimer = 0f;
			while (!haveReciveServerResponse)
			{
				waitingTimer += Time.deltaTime;
				if (waitingTimer > 20f)
				{
					Log.Warn("Wait too long in PanelCabinModify.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
		}
	}
}
