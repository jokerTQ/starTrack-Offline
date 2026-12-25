#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Production.Summery;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Expedition;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Production
{
	public class PanelProductionSummery : PanelBase
	{
		private const string PANEL_LOADING_LOCK_KEY = "PanelProductionSummery";

		[SerializeField]
		private UIProductionSummery uiProductionSummery;

		private bool haveTriggerCollectProduct;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private R_DesignCabinRecipeRow recipeRow;

		private AirshipEvent airshipEventPara;

		protected override void OnPanelAwake()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(52, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(53, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(56, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(65, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(66, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(49, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(50, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(72, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(73, CbFail);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(5, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(7, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.AddNotExistListener(8, CbExpeditionFail);
		}

		protected override void OnPanelStart()
		{
			uiProductionSummery.AddOnClickProductCollectBtnCB(CbOnClickCollectProductBtn);
			uiProductionSummery.AddOnClickProductHasteAPBtnCB(CbOnClickHasteAPBtn);
			uiProductionSummery.AddOnClickProductCancleBtnCB(CbOnClickCancleProductBtn);
			uiProductionSummery.AddOnClickActiveSkillBtnCB(CbOnClickActiveSkillBtn);
			uiProductionSummery.AddOnClickStopSkillBtnCB(CbOnClickStopSkillBtn);
			uiProductionSummery.AddOnClickExploreBtnCB(CbOnClickStartExpeditionBtn);
			uiProductionSummery.AddOnClickCancelExploreBtnCB(CbOnClickCancelExploreBtn);
			BR.GPanelMgr.AddPanelAliveRef("panel_explore_report", this);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(52, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(53, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(56, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(65, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(66, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(49, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(50, CbFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(72, CbSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(73, CbFail);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(5, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(7, CbExpeditionSuccesss);
			SingletonBase<PlayerExpedition>.Instance.Event.RemoveExistListener(8, CbExpeditionFail);
			BR.GPanelMgr.DelPanelAliveRef(this);
		}

		public void Show()
		{
			BR.GPanelMgr.PushReturnEvent(CbOnClickBackBtn);
			uiProductionSummery.Show();
		}

		public void Show(ProductionSummeryTab tab)
		{
			uiProductionSummery.Show(tab);
		}

		public void Hide()
		{
			uiProductionSummery.Hide();
		}

		public void Refresh()
		{
			if (!uiProductionSummery.IsHiding)
			{
				uiProductionSummery.Refresh();
			}
		}

		private void CbOnClickBackBtn()
		{
			Hide();
			PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>();
			if (panel != null)
			{
				panel.OnReturn();
			}
			else
			{
				PanelUtil.CheckToLaunchPanel("panel_bridge", PanelAnchor.Center, ClickBackBtnCallBack, PanelControlOption.ActivePanel, -1);
			}
		}

		private void ClickBackBtnCallBack()
		{
			PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>();
			panel.OnReturn();
		}

		private void CbOnClickStartExpeditionBtn(CabinDataInfo cabinDataInfo, R_DesignExpeditionRow stageRow, bool useMira, bool useItem)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerExpedition>.Instance.RequestServerStart((uint)cabinDataInfo.SlotID, (uint)stageRow.Id, useMira, useItem);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbOnClickCancelExploreBtn(CabinDataInfo cabinDataInfo)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerExpedition>.Instance.RequestServerCancel((uint)cabinDataInfo.SlotID);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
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

		private void CbOnClickActiveSkillBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, List<string> membersUidNeedChange)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.StartBacking(cabinDataInfo.SlotID, recipeRow.RecipeID[0], 1, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbOnClickStopSkillBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, List<string> membersUidNeedChange)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.CancelBacking(cabinDataInfo.SlotID, 1, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbOnClickCollectProductBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				this.recipeRow = recipeRow;
				OpenPanelLoadingMinor();
				SingletonBase<PlayerAirship>.Instance.HarvestProduct(cabinDataInfo.SlotID, productLineIndexFromZero + 1, 0f);
				haveTriggerCollectProduct = true;
				isWaitingServerResponse = true;
				Timing.RunCoroutine(WaitForServerResponse());
			}
		}

		private void CbOnClickHasteAPBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				this.recipeRow = recipeRow;
				OpenPanelLoadingMinor();
				SingletonBase<PlayerAirship>.Instance.SkipProduct(cabinDataInfo.SlotID, productLineIndexFromZero + 1, 0f);
				haveTriggerCollectProduct = true;
				isWaitingServerResponse = true;
				Timing.RunCoroutine(WaitForServerResponse());
			}
		}

		private void CbOnClickCancleProductBtn(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.CancelProduct(cabinDataInfo.SlotID, productLineIndexFromZero + 1, 0f);
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbSuccess(AirshipEvent e)
		{
			if (!uiProductionSummery.IsHiding)
			{
				airshipEventPara = e;
				isServerSayOK = true;
				isWaitingServerResponse = false;
				Log.Debug("CbSuccess");
			}
		}

		private void CbFail(AirshipEvent e)
		{
			if (!uiProductionSummery.IsHiding)
			{
				airshipEventPara = e;
				isServerSayOK = false;
				isWaitingServerResponse = false;
				Log.Debug("CbFail");
				BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelProductionSummery");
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
					Log.Warn("Wait too long in PanelProductionSummery.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelProductionSummery");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("PanelProductionSummery");
			if (isServerSayOK && haveTriggerCollectProduct)
			{
				UICabinUtil.ShowProductResult(airshipEventPara.ProductionList, recipeRow, airshipEventPara.ProductType);
			}
			Refresh();
			recipeRow = default(R_DesignCabinRecipeRow);
			haveTriggerCollectProduct = false;
			airshipEventPara = null;
		}
	}
}
