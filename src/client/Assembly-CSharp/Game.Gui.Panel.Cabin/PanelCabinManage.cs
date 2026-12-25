#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Cabin.Manage;
using Game.Gui.Component.Cabin.Manage.EditCrew;
using Game.Gui.Component.Cabin.Manage.Enhance;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Expedition;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Cabin
{
	public class PanelCabinManage : PanelBase
	{
		public enum Tab
		{
			info,
			upgrade,
			production,
			dCraft
		}

		private delegate void CBAfterAssignCrewDone();

		private const string PANEL_LOADING_LOCK_KEY = "PanelCabinManage";

		private CBAfterAssignCrewDone afterAssignCrewDoneCB;

		private UIEditCrewBase.OnAssignMultiMemberCB onAssignCrewCB;

		private UIEditCrewBase.OnClickDismissBtnCB onDismissCrewCB;

		[SerializeField]
		private UICabinManage uiCabinManage;

		private List<EventDelegate> cbOnShowList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnShowFromOutList = new List<EventDelegate.Callback>();

		private List<EventDelegate> cbOnHideList = new List<EventDelegate>();

		private List<EventDelegate.Callback> cbOnHideFromOutList = new List<EventDelegate.Callback>();

		private List<UIEnhanceUpgrade.OnUpgradeSuccessCB> cbUpgradeCabinSuccessList = new List<UIEnhanceUpgrade.OnUpgradeSuccessCB>();

		private R_DesignCabinRecipeRow curRecipeRow;

		private List<string> curRoleUIDsInCabin;

		private CabinDataInfo curCabinDataInfo;

		private int productLineIndex;

		private R_DesignExpeditionRow curStageRow;

		private bool expeditonUseMira;

		private bool expeditonUseItems;

		private AirshipEvent curAirshipEventPara;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private bool haveTriggerSellCabin;

		private bool haveTriggerImproveTech;

		private bool haveTriggerUpgradeCabin;

		private bool haveTriggerAssignCrew;

		private bool haveTriggerHasteAP;

		private bool haveTriggerCollectProduct;

		public bool IsHiding => uiCabinManage.IsHiding;

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(7, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(8, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(22, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(23, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(25, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(32, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(34, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(35, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(52, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(53, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(56, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(65, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(66, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(49, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(50, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(72, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(73, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(1, CbAirshipSync);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(5, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(7, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(8, CbExpeditionFail);
			BR.GPanelMgr.DelPanelAliveRef(this);
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(7, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(8, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(22, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(23, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(25, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(32, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(34, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(35, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(52, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(53, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(56, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(65, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(66, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(49, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(50, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(72, CbAirshipEventSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(73, CbAirshipEventFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(1, CbAirshipSync);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(5, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(7, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(8, CbExpeditionFail);
			uiCabinManage.AddAssignMultiMemberCB(CbAssignMultiMembers);
			uiCabinManage.AddOnClickTechImproveBtnCB(CbOnClickTechImproveConfirmBtn);
			uiCabinManage.AddOnClickCabinUpgradeBtnCB(CbOnClickCabinUpgradeConfirmBtn);
			uiCabinManage.AddOnClickCollectProductBtnCB(CbOnClickCollectProductBtn);
			uiCabinManage.AddOnClickHasteAPBtnCB(CbOnClickHasteAPBtn);
			uiCabinManage.AddOnClickCancleProductBtnCB(CbOnClickCancleProductBtn);
			uiCabinManage.AddOnClickActiveSkillBtn(CbOnClickActiveSkillBtn);
			uiCabinManage.AddOnClickStopSkillBtn(CbOnClickStopSkillBtn);
			uiCabinManage.AddConfirmSellCabinCB(CbOnClickSellCabin);
			uiCabinManage.AddOnStartWaitingExpeditionListCB(CbStartWaitingExpeditionList);
			uiCabinManage.AddOnClickExploreBtnCB(CbOnClickStartExpeditionBtn);
			uiCabinManage.AddOnClickRecallBtnCB(CbCancelExpedition);
			BR.GPanelMgr.AddPanelAliveRef("panel_explore_report", this);
			base.enabled = false;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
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
			uiCabinManage.DoShow();
			EventDelegate.Execute(cbOnShowList);
		}

		public bool DoHide()
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.ArrowBtnEnable(enable: true);
			bool flag = uiCabinManage.DoHide();
			if (flag)
			{
				EventDelegate.Execute(cbOnHideList);
			}
			return flag;
		}

		public bool IsTweenMoving()
		{
			return uiCabinManage.IsTweenMoving;
		}

		public void SwitchTab(Tab tab)
		{
			uiCabinManage.SwitchTab(tab);
		}

		public void AddOnShowCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Add(cbOnShowList, callback);
		}

		public void AddOnHideCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Add(cbOnHideList, callback);
		}

		public void RemoveOnHideCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Remove(cbOnHideList, callback);
		}

		public void AddOnClickCrewAssignBtnCB(UIEditCrewBase.OnAssignMultiMemberCB callback)
		{
			onAssignCrewCB = (UIEditCrewBase.OnAssignMultiMemberCB)Delegate.Combine(onAssignCrewCB, callback);
		}

		public void AddOnClickCrewDismissBtnCB(UIEditCrewBase.OnClickDismissBtnCB callback)
		{
			onDismissCrewCB = (UIEditCrewBase.OnClickDismissBtnCB)Delegate.Combine(onDismissCrewCB, callback);
		}

		public void AddUpgradeCabinSuccessCB(UIEnhanceUpgrade.OnUpgradeSuccessCB callback)
		{
			cbUpgradeCabinSuccessList.Add(callback);
			uiCabinManage.AddUpgradeCabinSuccessCB(callback);
		}

		public void DirectShowUIProduction()
		{
			DoShow();
			SwitchTab(Tab.production);
			uiCabinManage.Refresh();
		}

		public void SetContent(R_DesignCabinRow cabinRow, CabinDataInfo cabinDataInfo)
		{
			uiCabinManage.SetContent(cabinRow, cabinDataInfo);
		}

		public void Refresh()
		{
			uiCabinManage.Refresh();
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
			if (cbUpgradeCabinSuccessList.Count > 0)
			{
				for (int k = 0; k < cbUpgradeCabinSuccessList.Count; k++)
				{
					uiCabinManage.RemoveUpgradeCabinSuccessCB(cbUpgradeCabinSuccessList[k]);
				}
				cbUpgradeCabinSuccessList.Clear();
			}
			onDismissCrewCB = null;
			onAssignCrewCB = null;
			DoHide();
		}

		private void CbOnClickSellCabin(CabinDataInfo cabinDataInfo)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.SaleCabin(cabinDataInfo.SlotID, 0f);
			haveTriggerSellCabin = true;
			isWaitingServerResponse = false;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickTechImproveConfirmBtn(CabinDataInfo cabinDataInfo, R_DesignCabinTechRow techRow)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.UnlockCabinTech(cabinDataInfo.SlotID, techRow.Id, 0f);
			haveTriggerImproveTech = true;
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickCabinUpgradeConfirmBtn(CabinDataInfo cabinDataInfo)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.UpgradeCabin(cabinDataInfo.SlotID, 0f);
			haveTriggerUpgradeCabin = true;
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickActiveSkillBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, List<string> membersUidNeedChange)
		{
			curCabinDataInfo = cabinDataInfo;
			curRecipeRow = recipeRow;
			if (membersUidNeedChange != null)
			{
				CbAssignMultiMembers(cabinDataInfo, membersUidNeedChange);
				afterAssignCrewDoneCB = CbActiveSkill;
			}
			else
			{
				CbActiveSkill();
			}
		}

		private void CbActiveSkill()
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.StartBacking(curCabinDataInfo.SlotID, curRecipeRow.RecipeID[0], 1, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickStopSkillBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, List<string> membersUidNeedChange)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.CancelBacking(cabinDataInfo.SlotID, 1, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbAssignMultiMembers(CabinDataInfo cabinDataInfo, List<string> chaUIDs)
		{
			curRoleUIDsInCabin = chaUIDs;
			curCabinDataInfo = cabinDataInfo;
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.AddMultipleCrew(curCabinDataInfo.SlotID, curRoleUIDsInCabin, 0f);
			haveTriggerAssignCrew = true;
			isWaitingServerResponse = true;
			if (afterAssignCrewDoneCB == null)
			{
				Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
			}
		}

		private void CbOnCrewDismiss()
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.RemoveCabinCrew(curCabinDataInfo.SlotID, 0f);
			isWaitingServerResponse = true;
			if (onDismissCrewCB != null)
			{
				onDismissCrewCB(curCabinDataInfo);
			}
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickCollectProductBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				OpenPanelLoadingMinor();
				curRecipeRow = recipeRow;
				productLineIndex = productLineIndexFromZero + 1;
				SingletonBase<PlayerAirship>.Instance.HarvestProduct(cabinDataInfo.SlotID, productLineIndex, 0f);
				haveTriggerCollectProduct = true;
				isWaitingServerResponse = true;
				Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
			}
		}

		private void CbOnClickHasteAPBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				OpenPanelLoadingMinor();
				curRecipeRow = recipeRow;
				productLineIndex = productLineIndexFromZero + 1;
				SingletonBase<PlayerAirship>.Instance.SkipProduct(cabinDataInfo.SlotID, productLineIndex, 0f);
				haveTriggerHasteAP = true;
				isWaitingServerResponse = true;
				Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
			}
		}

		private void CbOnClickCancleProductBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			OpenPanelLoadingMinor();
			productLineIndex = productLineIndexFromZero + 1;
			SingletonBase<PlayerAirship>.Instance.CancelProduct(cabinDataInfo.SlotID, productLineIndex, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		public void CbCancelExpedition(CabinDataInfo cabinDataInfo)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerExpedition>.Instance.RequestServerCancel((uint)cabinDataInfo.SlotID);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbOnClickStartExpeditionBtn(CabinDataInfo cabinDataInfo, R_DesignExpeditionRow stageRow, bool useMira, bool useItem, List<string> membersUidNeedChange)
		{
			curCabinDataInfo = cabinDataInfo;
			curStageRow = stageRow;
			expeditonUseMira = useMira;
			expeditonUseItems = useItem;
			if (membersUidNeedChange != null)
			{
				CbAssignMultiMembers(cabinDataInfo, membersUidNeedChange);
				afterAssignCrewDoneCB = CbStartExpedition;
			}
			else
			{
				CbStartExpedition();
			}
		}

		private void CbStartExpedition()
		{
			if (!curStageRow.IsAvailable())
			{
				Log.Warn("curStageRow == null");
				return;
			}
			OpenPanelLoadingMinor();
			SingletonBase<PlayerExpedition>.Instance.RequestServerStart((uint)curCabinDataInfo.SlotID, (uint)curStageRow.Id, expeditonUseMira, expeditonUseItems);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse(), GetInstanceID());
		}

		private void CbStartWaitingExpeditionList()
		{
			OpenPanelLoadingMinor();
			Timing.RunCoroutine(WaitingExpeditionList(), GetInstanceID());
		}

		private IEnumerator<float> WaitingExpeditionList()
		{
			while (SingletonBase<PlayerExpedition>.Instance.WaitingList)
			{
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
			uiCabinManage.TriggerExpeditionListReceived();
		}

		private void CbExpeditionSuccesss(ExpeditionEvent e)
		{
			Log.Debug("CbExpeditionSuccesss");
			isWaitingServerResponse = false;
			isServerSayOK = true;
		}

		private void CbExpeditionFail(ExpeditionEvent e)
		{
			Log.Debug("CbExpeditionFail");
			isWaitingServerResponse = false;
			isServerSayOK = false;
			BR.GSceneMgr.ShowConfirmMsg(7101, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void CbAirshipSync(AirshipEvent e)
		{
			CabinDataInfo cabin = uiCabinManage.GetCabin();
			if (cabin != null)
			{
				SetContent(default(R_DesignCabinRow), SingletonBase<PlayerAirship>.Instance.CabinList[cabin.SlotID]);
			}
		}

		private void CbAirshipEventSuccess(AirshipEvent e)
		{
			if (uiCabinManage.IsHiding)
			{
				return;
			}
			curAirshipEventPara = e;
			isWaitingServerResponse = false;
			isServerSayOK = true;
			if (haveTriggerAssignCrew)
			{
				if (afterAssignCrewDoneCB != null)
				{
					afterAssignCrewDoneCB();
					haveTriggerAssignCrew = false;
					afterAssignCrewDoneCB = null;
				}
				if (curRoleUIDsInCabin.Count == 0)
				{
					if (onDismissCrewCB != null)
					{
						onDismissCrewCB(curCabinDataInfo);
					}
				}
				else if (onAssignCrewCB != null)
				{
					onAssignCrewCB(curCabinDataInfo, curRoleUIDsInCabin);
				}
			}
			Log.Debug("CbAirshipEventSuccess");
		}

		private void CbAirshipEventFail(AirshipEvent e)
		{
			if (!uiCabinManage.IsHiding)
			{
				curAirshipEventPara = e;
				isWaitingServerResponse = false;
				isServerSayOK = false;
				Log.Debug("CbAirshipEventFail");
				BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelCabinManage");
		}

		private void OnSerResponseLaunchedPanelCabinModifyDo()
		{
			PanelCabinModify panel = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			panel.ShowUIInventory();
		}

		private IEnumerator<float> WaitForServerResponse()
		{
			yield return Timing.WaitForSeconds(0.7f);
			float waitingTimer = 0f;
			while (isWaitingServerResponse)
			{
				waitingTimer += Time.deltaTime;
				if (waitingTimer > 20f)
				{
					Log.Warn("Wait too long in PanelCabinManage.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelCabinManage");
			if (isServerSayOK)
			{
				if (haveTriggerSellCabin)
				{
					PanelUtil.CheckToLaunchPanel("panel_cabin_modify", PanelAnchor.Center, OnSerResponseLaunchedPanelCabinModifyDo, PanelControlOption.ActivePanel, -1);
					uiCabinManage.TriggerSellCabinDone();
					DoHide();
				}
				if (haveTriggerImproveTech)
				{
					uiCabinManage.TriggerImproveTechDone();
				}
			}
			uiCabinManage.Refresh();
			if (isServerSayOK)
			{
				if (haveTriggerUpgradeCabin)
				{
					uiCabinManage.TriggerUpgradeCabinDone();
				}
				if (haveTriggerHasteAP || haveTriggerCollectProduct)
				{
					UICabinUtil.ShowProductResult(curAirshipEventPara.ProductionList, curRecipeRow, curAirshipEventPara.ProductType);
				}
			}
			haveTriggerSellCabin = false;
			haveTriggerCollectProduct = false;
			haveTriggerImproveTech = false;
			haveTriggerAssignCrew = false;
			haveTriggerUpgradeCabin = false;
			haveTriggerHasteAP = false;
			curRecipeRow = default(R_DesignCabinRecipeRow);
			curCabinDataInfo = null;
			curAirshipEventPara = null;
			curStageRow = default(R_DesignExpeditionRow);
		}
	}
}
