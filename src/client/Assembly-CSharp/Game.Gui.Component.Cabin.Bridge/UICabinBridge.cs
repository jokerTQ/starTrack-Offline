using System;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Bridge.Generic;
using Game.Gui.Component.Cabin.Bridge.Upgrade;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge
{
	public class UICabinBridge : UICabinBase
	{
		[SerializeField]
		private UIToggle infoToggle;

		[SerializeField]
		private UIToggle upgradeToggle;

		[SerializeField]
		private UIBridgeGeneric uiBridgeGeneric;

		[SerializeField]
		private UIBridgeUpgrade uiBridgeUpgrade;

		private bool lastInfoToggleValue;

		private bool lastUpgradeToggleValue;

		private void Awake()
		{
			infoToggle.startsActive = false;
			EventDelegate.Add(infoToggle.onChange, OnChangeToggle);
			upgradeToggle.startsActive = false;
			EventDelegate.Add(upgradeToggle.onChange, OnChangeToggle);
			uiBridgeGeneric.Init();
			uiBridgeUpgrade.Init();
		}

		public override void DoShow()
		{
			upgradeToggle.Set(state: false);
			infoToggle.Set(state: true);
			OnChangeToggle();
			int key = SingletonBase<PlayerAirship>.Instance.ShipRank + 1;
			upgradeToggle.gameObject.SetGoActive(RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(key));
			uiBridgeUpgrade.HideAllSubUI();
			base.DoShow();
			base.enabled = true;
			UICabinBase.DisableAirShipCamera();
		}

		public override bool DoHide()
		{
			lastInfoToggleValue = false;
			lastUpgradeToggleValue = false;
			if (uiBridgeGeneric.IsShowing && !uiBridgeGeneric.Hide())
			{
				return false;
			}
			if (uiBridgeUpgrade.IsShowing && !uiBridgeUpgrade.Hide())
			{
				return false;
			}
			infoToggle.Set(state: false);
			upgradeToggle.Set(state: false);
			return base.DoHide();
		}

		public void ShowUpgrade()
		{
			upgradeToggle.Set(state: true);
			infoToggle.Set(state: false);
			OnChangeToggle();
			int key = SingletonBase<PlayerAirship>.Instance.ShipRank + 1;
			upgradeToggle.gameObject.SetGoActive(RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(key));
			uiBridgeUpgrade.Show();
			if (!(hideTweener == null))
			{
				if (isHideing)
				{
					showTweener.PlayForward();
					isHideing = false;
				}
				base.enabled = true;
				UICabinBase.DisableAirShipCamera();
			}
		}

		public void HideAll()
		{
			uiBridgeGeneric.Hide();
			uiBridgeUpgrade.HideAllSubUI();
			base.DoHide();
		}

		public void AddOnClickUpgradeShipBtnCB(Action callback)
		{
			uiBridgeUpgrade.AddOnClickUpgradeShipBtnCB(callback);
		}

		public void Refresh()
		{
			uiBridgeGeneric.Refresh();
			uiBridgeUpgrade.Refresh();
		}

		private void OnChangeToggle()
		{
			if (infoToggle.value != lastInfoToggleValue)
			{
				lastInfoToggleValue = infoToggle.value;
				if (lastInfoToggleValue)
				{
					uiBridgeGeneric.Show();
					uiBridgeUpgrade.ForceHide();
				}
			}
			if (upgradeToggle.value != lastUpgradeToggleValue)
			{
				lastUpgradeToggleValue = upgradeToggle.value;
				if (lastUpgradeToggleValue)
				{
					uiBridgeUpgrade.Show();
					uiBridgeGeneric.ForceHide();
				}
			}
		}
	}
}
