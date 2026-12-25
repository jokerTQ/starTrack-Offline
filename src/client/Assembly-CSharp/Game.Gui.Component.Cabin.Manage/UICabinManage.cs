using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Component.Cabin.Manage.DCraft;
using Game.Gui.Component.Cabin.Manage.EditCrew;
using Game.Gui.Component.Cabin.Manage.Enhance;
using Game.Gui.Component.Cabin.Manage.Explore;
using Game.Gui.Component.Cabin.Manage.Generic;
using Game.Gui.Component.Cabin.Manage.Production;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Expedition;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage
{
	public class UICabinManage : UICabinBase
	{
		private const int REMAINTIME_RED_MIN = 10;

		private const string CHILD_LABEL_NAME = "Label";

		private const int MAX_LIFE_TIME_SEC = 3240000;

		[SerializeField]
		private UICabinSubUIBase uiBG;

		[SerializeField]
		private UICabinSubUIBase uiTab;

		[SerializeField]
		private UITable uiTable;

		[SerializeField]
		private UIToggle infoToggle;

		[SerializeField]
		private UIToggle upgradeToggle;

		[SerializeField]
		private UIToggle productionToggle;

		[SerializeField]
		private UIToggle dCraftToggle;

		[SerializeField]
		private UIToggle autoExploreToggle;

		[SerializeField]
		private UIEditCrewBase uiEditCrew;

		[SerializeField]
		private UICabinGeneric uiGeneric;

		[SerializeField]
		private UICabinDCraft uiDCraft;

		[SerializeField]
		private UICabinEnhance uiEnhance;

		[SerializeField]
		private UICabinProduction uiProduction;

		[SerializeField]
		private UICabinExplore uiExplore;

		[SerializeField]
		private GameObject _addTimeBtn;

		[SerializeField]
		private UILabel _remainingTime;

		private bool lastInfoToggleValue;

		private bool lastUpgradeToggleValue;

		private bool lastProductionToggleValue;

		private bool lastDCraftToggleValue;

		private bool lastAutoExploreToggleValue;

		private GameObject infoToggleObj;

		private GameObject upgradeToggleObj;

		private GameObject productionToggleObj;

		private GameObject dCraftToggleObj;

		private GameObject autoExploreToggleObj;

		private CabinDataInfo curCabinDataInfo;

		private bool _isCanbinLife = true;

		private void Awake()
		{
			UIEventListener.Get(_addTimeBtn).onClick = AddCabinTime;
			infoToggleObj = infoToggle.gameObject;
			infoToggle.startsActive = false;
			EventDelegate.Add(infoToggle.onChange, OnChangeToggle);
			upgradeToggleObj = upgradeToggle.gameObject;
			upgradeToggle.startsActive = false;
			EventDelegate.Add(upgradeToggle.onChange, OnChangeToggle);
			productionToggleObj = productionToggle.gameObject;
			productionToggle.startsActive = false;
			EventDelegate.Add(productionToggle.onChange, OnChangeToggle);
			dCraftToggleObj = dCraftToggle.gameObject;
			dCraftToggle.startsActive = false;
			EventDelegate.Add(dCraftToggle.onChange, OnChangeToggle);
			autoExploreToggleObj = autoExploreToggle.gameObject;
			autoExploreToggle.startsActive = false;
			EventDelegate.Add(autoExploreToggle.onChange, OnChangeToggle);
			uiGeneric.Init();
			uiEnhance.Init();
			uiProduction.Init();
			uiDCraft.Init();
			uiExplore.Init();
			uiBG.InitBase();
			uiTab.InitBase();
			uiEditCrew.Init();
			uiGeneric.AddOnUIInfoShowCB(uiBG.Show);
			uiGeneric.AddOnUIInfoShowCB(uiTab.Show);
			uiGeneric.AddOnClickMemberSlotCB(OnClickMemberSlot);
			uiGeneric.AddOnClickMemberSlotCB(TryLinkMemberSlotToUIEditCrew);
			uiGeneric.AddOnDoubleClickMemberSlotCB(uiEditCrew.Hide);
			uiGeneric.AddOnDragMemberSlotCB(uiEditCrew.Show);
			uiGeneric.AddOnDragMemberSlotCB(LinkMemberSlotToUIEditCrew);
			uiDCraft.AddOnClickMemberSlotCB(OnClickMemberSlot);
			uiDCraft.AddOnClickMemberSlotCB(TryLinkMemberSlotToUIEditCrew);
			uiDCraft.AddOnDragMemberSlotCB(uiEditCrew.Show);
			uiDCraft.AddOnDragMemberSlotCB(LinkMemberSlotToUIEditCrew);
			uiDCraft.AddOnDoubleClickMemberSlotCB(uiEditCrew.Hide);
			uiExplore.AddOnShowCB(uiBG.Show);
			uiExplore.AddOnShowCB(uiTab.Show);
			uiExplore.AddOnClickMemberSlotCB(OnClickMemberSlot);
			uiExplore.AddOnClickMemberSlotCB(TryLinkMemberSlotToUIEditCrew);
			uiExplore.AddOnDragMemberSlotCB(uiEditCrew.Show);
			uiExplore.AddOnDragMemberSlotCB(LinkMemberSlotToUIEditCrew);
			uiExplore.AddOnDoubleClickMemberSlotCB(uiEditCrew.Hide);
			uiExplore.AddOnClickStageBtnCB(uiEditCrew.Hide);
			uiExplore.AddOnClickRewardBtnCB(uiEditCrew.Hide);
			uiExplore.AddOnClickReportBtnCB(CbOnClickExpeditionReport);
			base.enabled = false;
		}

		private void OnEnable()
		{
			Timing.RunCoroutine(ShowRemainingTimeSec(), GetInstanceID(), "ShowRemainingTimeSec");
		}

		private void Update()
		{
			if (uiProduction.IsShowing)
			{
				uiProduction.UpdateProductionProcess();
			}
			if (uiDCraft.IsShowing)
			{
				uiDCraft.UpdateSkillProcessBar();
			}
			if (uiExplore.IsShowing)
			{
				uiExplore.UpdateContent();
			}
			ShowRemainingTimeSec();
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID(), "ShowRemainingTimeSec");
		}

		public override void DoShow()
		{
			CloseAllToggleState();
			infoToggle.Set(state: true);
			uiGeneric.Show();
			uiEnhance.HideAllSubUI();
			base.DoShow();
			base.enabled = true;
			UICabinBase.DisableAirShipCamera();
		}

		public override bool DoHide()
		{
			ResetToggleFlag();
			if (uiEditCrew.IsShowing)
			{
				uiEditCrew.Hide();
				return false;
			}
			if (uiExplore.IsShowing && !uiExplore.Hide())
			{
				return false;
			}
			if (uiGeneric.IsShowing && !uiGeneric.Hide())
			{
				return false;
			}
			if (uiDCraft.IsShowing && !uiDCraft.Hide())
			{
				return false;
			}
			if (uiEnhance.IsShowing && !uiEnhance.Hide())
			{
				return false;
			}
			base.enabled = false;
			return base.DoHide();
		}

		public void SwitchTab(PanelCabinManage.Tab tab)
		{
			CloseAllToggleState();
			switch (tab)
			{
			case PanelCabinManage.Tab.info:
				infoToggle.Set(state: true);
				break;
			case PanelCabinManage.Tab.upgrade:
				upgradeToggle.Set(state: true);
				break;
			case PanelCabinManage.Tab.production:
				productionToggle.Set(state: true);
				break;
			case PanelCabinManage.Tab.dCraft:
				dCraftToggle.Set(state: true);
				break;
			}
		}

		public void SetContent(R_DesignCabinRow cabinRow, CabinDataInfo cabinDataInfo)
		{
			curCabinDataInfo = cabinDataInfo;
			if (cabinRow.IsAvailable() && cabinDataInfo != null)
			{
				uiGeneric.SetContentWithSimpleMode(cabinDataInfo);
				SetSimpleModeToggle();
			}
			else if (cabinDataInfo != null)
			{
				uiGeneric.SetContent(cabinDataInfo);
				uiEnhance.SetContent(cabinDataInfo);
				uiEditCrew.SetContent(cabinDataInfo);
				upgradeToggleObj.SetGoActive(bActive: true);
				cabinRow = cabinDataInfo.Row;
				if (cabinRow.CabinType == 3 || cabinRow.CabinType == 5)
				{
					uiProduction.SetContent(cabinDataInfo);
				}
				if (cabinRow.CabinType == 4 || cabinRow.CabinType == 5)
				{
					uiDCraft.SetContent(cabinDataInfo);
				}
				if (cabinRow.CabinType == 6)
				{
					SingletonBase<PlayerExpedition>.Instance.CheckPermitList();
					uiExplore.SetContent(cabinDataInfo);
				}
				SetToggleByCabinType();
			}
			else if (cabinRow.IsAvailable())
			{
				uiGeneric.SetContentWithSimpleMode(cabinRow);
				SetSimpleModeToggle();
			}
			else
			{
				if (!cabinRow.IsAvailable())
				{
					Log.Warn("cabinRow == null");
				}
				if (cabinDataInfo == null)
				{
					Log.Warn("cabinDataInfo == null");
				}
			}
		}

		public CabinDataInfo GetCabin()
		{
			return curCabinDataInfo;
		}

		public void AddOnStartWaitingExpeditionListCB(Action callback)
		{
			uiExplore.AddOnStartWaitingExpeditionListCB(callback);
		}

		public void AddOnClickExploreBtnCB(UIExploreContent.OnClickStartExpeditionCB callback)
		{
			uiExplore.AddOnClickExploreBtnCB(callback);
		}

		public void AddOnClickRecallBtnCB(Action<CabinDataInfo> callback)
		{
			uiExplore.AddOnClickRecallBtnCB(callback);
		}

		public void AddAssignMultiMemberCB(UIEditCrewBase.OnAssignMultiMemberCB callback)
		{
			uiEditCrew.AddAssignMultiMemberCB(callback);
		}

		public void AddOnClickTechImproveBtnCB(UIEnhanceImprove.OnClickConfirmBtnCB callback)
		{
			uiEnhance.AddOnClickImproveConfirmBtnCB(callback);
		}

		public void AddOnClickCabinUpgradeBtnCB(UIEnhanceUpgrade.OnClickConfirmBtnCB callback)
		{
			uiEnhance.AddOnClickUpgradeConfirmBtnCB(callback);
		}

		public void AddUpgradeCabinSuccessCB(UIEnhanceUpgrade.OnUpgradeSuccessCB callback)
		{
			uiEnhance.AddUpgradeCabinSuccessCB(callback);
		}

		public void RemoveUpgradeCabinSuccessCB(UIEnhanceUpgrade.OnUpgradeSuccessCB callback)
		{
			uiEnhance.RemoveUpgradeCabinSuccessCB(callback);
		}

		public void AddConfirmSellCabinCB(UIGenericInfo.SellCabin callback)
		{
			uiGeneric.AddConfirmSellCabinCB(callback);
		}

		public void AddOnClickCollectProductBtnCB(UICabinProduction.OnClickProductBtnCB callback)
		{
			uiProduction.AddOnClickCollectProductBtnCB(callback);
		}

		public void AddOnClickHasteAPBtnCB(UICabinProduction.OnClickProductBtnCB callback)
		{
			uiProduction.AddOnClickHasteAPBtnCB(callback);
		}

		public void AddOnClickCancleProductBtnCB(UICabinProduction.OnClickProductBtnCB callback)
		{
			uiProduction.AddOnClickCancleBtnCB(callback);
		}

		public void AddOnClickActiveSkillBtn(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			uiDCraft.AddOnClickActiveSkillBtn(callback);
		}

		public void AddOnClickStopSkillBtn(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			uiDCraft.AddOnClickStopSkillBtn(callback);
		}

		public void TriggerExpeditionListReceived()
		{
			uiExplore.TriggerExpeditionListReceived();
		}

		public void TriggerUpgradeCabinDone()
		{
			UICabinUtil.CaculateBonusOfCabin(curCabinDataInfo);
			SetContent(default(R_DesignCabinRow), curCabinDataInfo);
			uiEnhance.TriggerUpgradeDone();
		}

		public void TriggerImproveTechDone()
		{
			UICabinUtil.CaculateBonusOfCabin(curCabinDataInfo);
			uiEnhance.TriggerImproveDone();
		}

		public void TriggerSellCabinDone()
		{
			uiGeneric.TriggerSellCabinDone();
		}

		public void TriggerStartExpeditionDone()
		{
			uiExplore.TriggerStartExpeditionDone();
		}

		public void Refresh()
		{
			if (uiGeneric.IsShowing)
			{
				uiGeneric.Refresh();
			}
			if (uiEnhance.IsShowing)
			{
				uiEnhance.Refresh();
			}
			if (uiProduction.IsShowing)
			{
				uiProduction.Refresh();
			}
			if (uiDCraft.IsShowing)
			{
				uiDCraft.Refresh();
			}
			if (uiEditCrew.IsShowing)
			{
				uiEditCrew.Refresh();
			}
			if (uiExplore.IsShowing)
			{
				uiExplore.Refresh();
			}
			SetToggleByCabinType();
		}

		private void ResetToggleFlag()
		{
			lastInfoToggleValue = false;
			lastUpgradeToggleValue = false;
			lastProductionToggleValue = false;
			lastDCraftToggleValue = false;
			lastAutoExploreToggleValue = false;
		}

		private void CloseAllToggleState()
		{
			infoToggle.Set(state: false);
			upgradeToggle.Set(state: false);
			productionToggle.Set(state: false);
			dCraftToggle.Set(state: false);
			autoExploreToggle.Set(state: false);
		}

		private void OnChangeToggle()
		{
			if (infoToggleObj.activeSelf && infoToggle.value != lastInfoToggleValue)
			{
				lastInfoToggleValue = infoToggle.value;
				if (lastInfoToggleValue)
				{
					uiEditCrew.Hide();
					uiGeneric.Show();
					uiEnhance.ForceHide();
					uiProduction.ForceHide();
					uiDCraft.ForceHide();
					uiExplore.ForceHide();
				}
			}
			if (upgradeToggleObj.activeSelf && upgradeToggle.value != lastUpgradeToggleValue)
			{
				lastUpgradeToggleValue = upgradeToggle.value;
				if (lastUpgradeToggleValue)
				{
					uiEditCrew.Hide();
					uiEnhance.Show();
					uiGeneric.ForceHide();
					uiProduction.ForceHide();
					uiDCraft.ForceHide();
					uiExplore.ForceHide();
				}
			}
			if (productionToggleObj.activeSelf && productionToggle.value != lastProductionToggleValue)
			{
				lastProductionToggleValue = productionToggle.value;
				if (lastProductionToggleValue)
				{
					uiEditCrew.Hide();
					uiProduction.Show();
					uiProduction.CheckToShowPanelProduction();
					uiGeneric.ForceHide();
					uiEnhance.ForceHide();
					uiDCraft.ForceHide();
					uiExplore.ForceHide();
				}
			}
			if (dCraftToggleObj.activeSelf && dCraftToggle.value != lastDCraftToggleValue)
			{
				lastDCraftToggleValue = dCraftToggle.value;
				if (lastDCraftToggleValue)
				{
					uiEditCrew.Hide();
					uiDCraft.Show();
					uiGeneric.ForceHide();
					uiEnhance.ForceHide();
					uiProduction.ForceHide();
					uiExplore.ForceHide();
				}
			}
			if (autoExploreToggleObj.activeSelf && autoExploreToggle.value != lastAutoExploreToggleValue)
			{
				lastAutoExploreToggleValue = autoExploreToggle.value;
				if (lastAutoExploreToggleValue)
				{
					uiEditCrew.Hide();
					uiExplore.Show();
					uiGeneric.ForceHide();
					uiEnhance.ForceHide();
					uiProduction.ForceHide();
					uiDCraft.ForceHide();
				}
			}
		}

		private void SetToggleByCabinType()
		{
			if (curCabinDataInfo != null)
			{
				R_DesignCabinRow row = curCabinDataInfo.Row;
				productionToggleObj.SetGoActive(row.CabinType == 3 || row.CabinType == 5);
				dCraftToggleObj.SetGoActive(row.CabinType == 4 || row.CabinType == 5);
				autoExploreToggleObj.SetGoActive(row.CabinType == 6);
				uiTable.Reposition();
			}
		}

		private void SetSimpleModeToggle()
		{
			upgradeToggleObj.SetGoActive(bActive: false);
			productionToggleObj.SetGoActive(bActive: false);
			dCraftToggleObj.SetGoActive(bActive: false);
			autoExploreToggleObj.SetGoActive(bActive: false);
			uiTable.Reposition();
		}

		private void OnClickMemberSlot(UIMemberSlot memberSlot)
		{
			uiEditCrew.Show();
			if (uiEditCrew.onClickMemberSlot != null)
			{
				uiEditCrew.onClickMemberSlot(memberSlot);
			}
		}

		private void LinkMemberSlotToUIEditCrew()
		{
			if (uiGeneric.IsShowing)
			{
				uiEditCrew.LinkUIMemberSlotControl(uiGeneric.MemberSlotCtrl);
			}
			else if (uiDCraft.IsShowing)
			{
				uiEditCrew.LinkUIMemberSlotControl(uiDCraft.MemberSlotCtrl);
			}
			else if (uiExplore.IsShowing)
			{
				uiEditCrew.LinkUIMemberSlotControl(uiExplore.MemberSlotCtrl);
			}
		}

		private void TryLinkMemberSlotToUIEditCrew(UIMemberSlot memberSlot)
		{
			LinkMemberSlotToUIEditCrew();
		}

		private void CbOnClickExpeditionReport()
		{
			UICabinUtil.DoExpeditionReport(curCabinDataInfo.SlotID, Refresh);
		}

		private IEnumerator<float> ShowRemainingTimeSec()
		{
			while (curCabinDataInfo != null)
			{
				int remainingTimeSec = curCabinDataInfo.GetRemainingTimeSec();
				int sysMsgID = 800173;
				if (remainingTimeSec <= 600)
				{
					sysMsgID = 800174;
				}
				int hour = remainingTimeSec / 3600;
				int min = remainingTimeSec % 3600 / 60;
				_remainingTime.text = string.Format(CommonUtil.GetText(sysMsgID), hour, min);
				bool nowCanbinLife = curCabinDataInfo.IsCabinLife();
				if (_isCanbinLife != nowCanbinLife)
				{
					_isCanbinLife = nowCanbinLife;
					productionToggleObj.GetComponent<UIButton>().isEnabled = nowCanbinLife;
					SetLabelColor(productionToggleObj, nowCanbinLife);
					autoExploreToggleObj.GetComponent<UIButton>().isEnabled = nowCanbinLife;
					SetLabelColor(autoExploreToggleObj, nowCanbinLife);
				}
				R_DesignCabinRow row = curCabinDataInfo.GetOriginIDRow();
				_addTimeBtn.SetGoActive(row.AddTimeMin != 0);
				yield return Timing.WaitForSeconds(1f);
			}
			_addTimeBtn.SetGoActive(bActive: false);
		}

		private void SetLabelColor(GameObject go, bool isCanbinLife)
		{
			Transform transform = go.transform.FindChild("Label");
			if (transform == null)
			{
				Log.Error("labelObj is null");
			}
			else
			{
				transform.GetComponent<UILabel>().color = ((!isCanbinLife) ? Color.gray : Color.white);
			}
		}

		private void AddCabinTime(GameObject go)
		{
			if (curCabinDataInfo.GetRemainingTimeSec() >= 3240000)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(800178, null);
				return;
			}
			int buyPrice = curCabinDataInfo.GetOriginIDRow().BuyPrice;
			if (curCabinDataInfo.IsCabinLife())
			{
				int addTimeMin = curCabinDataInfo.GetOriginIDRow().AddTimeMin;
				int num = addTimeMin / 60;
				int num2 = addTimeMin % 60;
				CommonUtil.ShowCostMsg(buyPrice, 800175, 800177, AddCabinTimeCB, num.ToString(), num2.ToString());
			}
			else
			{
				CommonUtil.ShowCostMsg(buyPrice, 800176, 800177, AddCabinTimeCB);
			}
		}

		private void AddCabinTimeCB(UnitSettingOption[] unitSettingOption = null)
		{
			SingletonBase<PlayerAirship>.Instance.AddCabinTime(curCabinDataInfo.SlotID);
		}
	}
}
