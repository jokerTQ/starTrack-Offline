#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin.Bridge;
using Game.Player.Airship;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Cabin
{
	public class PanelCabinBridge : PanelBase
	{
		private const string PANEL_LOADING_LOCK_KEY = "PanelCabinBridge";

		[SerializeField]
		private UICabinBridge uiCabinBridge;

		private List<EventDelegate> cbOnShowList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnShowFromOutList = new List<EventDelegate.Callback>();

		private List<EventDelegate> cbOnHideList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnHideFromOutList = new List<EventDelegate.Callback>();

		private GameObject myGameObj;

		private bool isServerSayOK;

		private bool isWaitingServerResponse;

		public bool isAirShipPlaying;

		protected override void OnPanelAwake()
		{
			myGameObj = base.gameObject;
		}

		protected override void OnPanelStart()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(37, CbUpgradeSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(38, CbUpgradeFail);
			uiCabinBridge.AddOnClickUpgradeShipBtnCB(CbOnClickUpgradeShip);
			base.enabled = false;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(37, CbUpgradeSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(38, CbUpgradeFail);
		}

		public void Show(float delayTime = 0f)
		{
			if (delayTime > 0f)
			{
				Timing.RunCoroutine(DelayShow(delayTime), GetInstanceID());
			}
			else
			{
				DoShow();
			}
		}

		private IEnumerator<float> DelayShow(float delayTime)
		{
			yield return Timing.WaitForSeconds(delayTime);
			DoShow();
		}

		public void DoShow()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: false);
			if (!myGameObj.activeSelf)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_manage", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
			uiCabinBridge.DoShow();
			EventDelegate.Execute(cbOnShowList);
		}

		public bool DoHide()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: true);
			if (isAirShipPlaying)
			{
				return false;
			}
			bool flag = uiCabinBridge.DoHide();
			if (flag)
			{
				EventDelegate.Execute(cbOnHideList);
			}
			return flag;
		}

		public bool IsTweenMoving()
		{
			return uiCabinBridge.IsTweenMoving;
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

		public void Reset()
		{
			Timing.KillCoroutines(GetInstanceID());
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinBridge");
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
			uiCabinBridge.HideAll();
		}

		private void CbOnClickUpgradeShip()
		{
			Log.Debug("CbOnClickUpgradeShip");
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.UpgradeShip(0f);
			isWaitingServerResponse = false;
			uiCabinBridge.HideAll();
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbUpgradeSuccess(AirshipEvent e)
		{
			Log.Debug("CbUpgradeSuccess");
			isWaitingServerResponse = true;
			isServerSayOK = true;
		}

		private void CbUpgradeFail(AirshipEvent e)
		{
			Log.Debug("CbUpgradeFail");
			isWaitingServerResponse = true;
			isServerSayOK = false;
			BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelCabinBridge");
		}

		private IEnumerator<float> WaitForServerResponse()
		{
			yield return Timing.WaitForSeconds(0.7f);
			float waitingTimer = 0f;
			while (!isWaitingServerResponse)
			{
				waitingTimer += Time.deltaTime;
				if (waitingTimer > 20f)
				{
					Log.Warn("Wait too long in PanelCabinBridge.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelCabinBridge");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinBridge");
			uiCabinBridge.ShowUpgrade();
			if (isServerSayOK)
			{
				BR.GSceneMgr.ShowConfirmMsg(800091, null, UnitSettingOption.TextFormatParam(" " + SingletonBase<PlayerAirship>.Instance.ShipRank));
			}
		}
	}
}
