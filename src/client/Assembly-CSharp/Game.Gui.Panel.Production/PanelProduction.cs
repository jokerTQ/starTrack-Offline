#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Production;
using Game.Gui.Component.Production.Detail;
using Game.Player.Airship;
using Game.Player.Backpack;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Production
{
	public class PanelProduction : PanelBase
	{
		public delegate void BackToCallback();

		private const string PANEL_LOADING_LOCK_KEY = "PanelProduction";

		private BackToCallback backToCallback;

		private BackToCallback serverResponseCB;

		[SerializeField]
		private UIProductionList uiProductionList;

		[SerializeField]
		private UIProductionDetail uiProductionDetail;

		[SerializeField]
		private UIProductionBackButton uiProductionBackButton;

		[SerializeField]
		private GameObject bgObj;

		private R_DesignCabinRecipeRow designCabinRecipeRow;

		private CabinDataInfo cabinDataInfo;

		private int cabinProductLineIndex;

		private AirshipEvent curAirshipEventPara;

		private bool haveTriggerHasetAP;

		private bool haveReciveServerResponse;

		private bool isServerSayOK;

		private bool isShowing;

		public bool IsShowing => isShowing;

		protected override void OnPanelAwake()
		{
			BR.GPanelMgr.AddPanelAliveRef("panel_production_summery", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_production_result", this);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(40, CbCreateRecipeFromCabinSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(41, CbCreateRecipeFromCabinFail);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(68, CbCreateRecipeFromCabinSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(69, CbCreateRecipeFromCabinFail);
			bgObj.SetGoActive(bActive: false);
		}

		protected override void OnPanelStart()
		{
			uiProductionBackButton.AddOnClickCallback(CbHide);
			uiProductionList.AddOnClickRecipeItemCB(uiProductionDetail.SetContent);
			uiProductionDetail.AddOnClickCreateBtnCB(CbOnCreateRecipe);
			uiProductionDetail.AddOnClickCreateByHasteAPBtnCB(CbOnCreateRecipeByHasetAP);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(40, CbCreateRecipeFromCabinSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(41, CbCreateRecipeFromCabinFail);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(68, CbCreateRecipeFromCabinSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(69, CbCreateRecipeFromCabinFail);
		}

		public void Show()
		{
			uiProductionList.Show();
			uiProductionBackButton.Show();
			bgObj.SetGoActive(bActive: true);
			isShowing = true;
		}

		public void CbHide()
		{
			if (!uiProductionList.IsTweenMoving && !uiProductionDetail.IsTweenMoving && !uiProductionBackButton.IsTweenMoving)
			{
				uiProductionList.Hide();
				uiProductionBackButton.Hide();
				uiProductionDetail.Hide();
				bgObj.SetGoActive(bActive: false);
				isShowing = false;
				if (backToCallback != null)
				{
					backToCallback();
				}
				backToCallback = null;
				serverResponseCB = null;
			}
		}

		public void SetContent(List<R_DesignCabinRecipeRow> recipeList)
		{
			uiProductionList.SetContent(recipeList);
		}

		public void SetCabinInfo(CabinDataInfo cabinDataInfo, int productLineIndex)
		{
			this.cabinDataInfo = cabinDataInfo;
			cabinProductLineIndex = productLineIndex;
		}

		public void AddBackToCB(BackToCallback callback)
		{
			backToCallback = (BackToCallback)Delegate.Combine(backToCallback, callback);
		}

		public void AddServerResponseCB(BackToCallback callback)
		{
			serverResponseCB = (BackToCallback)Delegate.Combine(serverResponseCB, callback);
		}

		private void CbOnCreateRecipe(R_DesignCabinRecipeRow designCabinRecipeRow, int count)
		{
			if (cabinDataInfo != null)
			{
				if (!cabinDataInfo.HavingCrew())
				{
					BR.GSceneMgr.ShowConfirmMsg(800042, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				SingletonBase<PlayerAirship>.Instance.StartProduce(cabinDataInfo.SlotID, cabinProductLineIndex, designCabinRecipeRow.RecipeGroup, designCabinRecipeRow.Id, count, 0f);
			}
			OpenPanelLoadingMinor();
			haveReciveServerResponse = false;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbOnCreateRecipeByHasetAP(R_DesignCabinRecipeRow designCabinRecipeRow, int count)
		{
			if (SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				return;
			}
			if (cabinDataInfo != null)
			{
				if (!cabinDataInfo.HavingCrew())
				{
					BR.GSceneMgr.ShowConfirmMsg(800042, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				this.designCabinRecipeRow = designCabinRecipeRow;
				SingletonBase<PlayerAirship>.Instance.QuickProduct(cabinDataInfo.SlotID, cabinProductLineIndex, designCabinRecipeRow.Id, count, 0f);
			}
			OpenPanelLoadingMinor();
			haveTriggerHasetAP = true;
			haveReciveServerResponse = false;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbCreateRecipeFromCabinSuccess(AirshipEvent e)
		{
			Log.Debug("CbCreateRecipeFromCabinSuccess");
			curAirshipEventPara = e;
			haveReciveServerResponse = true;
			isServerSayOK = true;
		}

		private void CbCreateRecipeFromCabinFail(AirshipEvent e)
		{
			Log.Debug("CbCreateRecipeFromCabinFail");
			curAirshipEventPara = e;
			haveReciveServerResponse = true;
			isServerSayOK = false;
			BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelProduction");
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
					Log.Warn("Wait too long in PanelProduction.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelProduction");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			if (isServerSayOK && haveTriggerHasetAP)
			{
				UICabinUtil.ShowProductResult(curAirshipEventPara.ProductionList, designCabinRecipeRow, curAirshipEventPara.ProductType);
			}
			if (serverResponseCB != null)
			{
				serverResponseCB();
			}
			haveTriggerHasetAP = false;
			designCabinRecipeRow = default(R_DesignCabinRecipeRow);
			cabinDataInfo = null;
			curAirshipEventPara = null;
			serverResponseCB = null;
			backToCallback = null;
			BR.GPanelMgr.UnRegPureNeedShow("PanelProduction");
			CbHide();
		}
	}
}
