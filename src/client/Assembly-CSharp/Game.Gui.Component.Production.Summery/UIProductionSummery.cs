using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Gui.Component.Cabin.Manage.DCraft;
using Game.Gui.Component.Common;
using Game.Gui.Component.Production.Summery.Components;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel.Production;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery
{
	public class UIProductionSummery : UIProductionBase
	{
		[SerializeField]
		private UIToggle productToggle;

		[SerializeField]
		private UIToggle dCraftToggle;

		[SerializeField]
		private UIToggle autoExploreToggle;

		[SerializeField]
		private UIPageSwitcher uiPageSwitcher;

		[SerializeField]
		private SummeryProductPageContent uiSummeryProductContent;

		[SerializeField]
		private SummeryDCraftPageContent uiSummeryDCraft;

		[SerializeField]
		private SummeryExpedPageContent uiSummeryExplore;

		[SerializeField]
		private UILabel noDataLabel;

		[SerializeField]
		private UIButton _quickCollectBtn;

		private bool lastProductToggleValue;

		private bool lastDCraftToggleValue;

		private bool lastAutoExploreToggleValue;

		protected override void Awake()
		{
			base.Awake();
			productToggle.startsActive = false;
			dCraftToggle.startsActive = false;
			autoExploreToggle.startsActive = false;
			EventDelegate.Add(productToggle.onChange, CbOnToggleChange);
			EventDelegate.Add(dCraftToggle.onChange, CbOnToggleChange);
			EventDelegate.Add(autoExploreToggle.onChange, CbOnToggleChange);
			autoExploreToggle.Set(state: false);
			dCraftToggle.Set(state: false);
			productToggle.Set(state: true);
			uiSummeryProductContent.Init();
			uiSummeryDCraft.Init();
			uiSummeryExplore.Init();
			uiSummeryExplore.AddOnClickReportBtnCB(Refresh);
			EventDelegate.Add(_quickCollectBtn.onClick, OnQuickCollect);
			_quickCollectBtn.gameObject.SetGoActive(bActive: false);
		}

		private void Update()
		{
			if (productToggle.value)
			{
				uiSummeryProductContent.UpdateProductLine();
			}
			else if (dCraftToggle.value)
			{
				uiSummeryDCraft.UpdateBakingLine();
			}
			else if (autoExploreToggle.value)
			{
				uiSummeryExplore.UpdateExploerState();
			}
			if (_quickCollectBtn.gameObject.activeInHierarchy != productToggle.value)
			{
				_quickCollectBtn.gameObject.SetGoActive(productToggle.value);
			}
			if (_quickCollectBtn.gameObject.activeInHierarchy)
			{
				_quickCollectBtn.isEnabled = SingletonBase<PlayerAirship>.Instance.IsAnyProductDone();
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, uiPageSwitcher.DoBackwardPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, uiPageSwitcher.DoForwardPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		public override void Show()
		{
			base.Show();
			dCraftToggle.Set(state: false);
			productToggle.Set(state: false);
			productToggle.Set(state: true);
		}

		public void Show(ProductionSummeryTab tab)
		{
			base.Show();
			productToggle.Set(state: false);
			dCraftToggle.Set(state: false);
			if (tab == ProductionSummeryTab.Product)
			{
				productToggle.Set(state: true);
			}
			else
			{
				dCraftToggle.Set(state: true);
			}
		}

		public override void Hide()
		{
			base.Hide();
			lastProductToggleValue = false;
			lastDCraftToggleValue = false;
		}

		public void Refresh()
		{
			if (!productToggle.value && !dCraftToggle.value && !autoExploreToggle.value)
			{
				productToggle.Set(state: true);
			}
			if (productToggle.value)
			{
				uiSummeryProductContent.SetContent(uiSummeryProductContent.CurPageIndex);
				uiPageSwitcher.SetPageInfo(uiSummeryProductContent.CurPageIndex, uiSummeryProductContent.MaxPages);
				noDataLabel.enabled = uiSummeryProductContent.DataCount == 0;
			}
			else if (dCraftToggle.value)
			{
				uiSummeryDCraft.SetContent();
				uiPageSwitcher.SetPageInfo(1, uiSummeryDCraft.MaxPages);
				noDataLabel.enabled = uiSummeryDCraft.DataCount == 0;
			}
			else if (autoExploreToggle.value)
			{
				uiSummeryExplore.SetContent();
				uiPageSwitcher.SetPageInfo(1, uiSummeryExplore.MaxPages);
				noDataLabel.enabled = uiSummeryExplore.DataCount == 0;
			}
		}

		public void AddOnClickProductCollectBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			uiSummeryProductContent.AddOnClickCollectBtnCB(callback);
		}

		public void AddOnClickProductHasteAPBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			uiSummeryProductContent.AddOnClickHasteAPBtnCB(callback);
		}

		public void AddOnClickProductCancleBtnCB(SummeryProductPageItem.OnClickBtnCB callback)
		{
			uiSummeryProductContent.AddOnClickCancleBtnCB(callback);
		}

		public void AddOnClickActiveSkillBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			uiSummeryDCraft.AddOnClickActiveBtnCB(callback);
		}

		public void AddOnClickStopSkillBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			uiSummeryDCraft.AddOnClickStopBtnCB(callback);
		}

		public void AddOnClickExploreBtnCB(SummeryExpedPageItem.OnClickStartExpeditionCB callback)
		{
			uiSummeryExplore.AddOnClickExploreBtnCB(callback);
		}

		public void AddOnClickCancelExploreBtnCB(Action<CabinDataInfo> callback)
		{
			uiSummeryExplore.AddOnClickCancelExploreBtnCB(callback);
		}

		private void CbOnToggleChange()
		{
			if (productToggle.value != lastProductToggleValue)
			{
				lastProductToggleValue = productToggle.value;
				if (lastProductToggleValue)
				{
					uiPageSwitcher.ClearPageClickCallback();
					uiSummeryProductContent.SetContent(uiSummeryProductContent.CurPageIndex);
					uiPageSwitcher.SetPageInfo(uiSummeryProductContent.CurPageIndex, uiSummeryProductContent.MaxPages);
					uiPageSwitcher.AddPageClickCallback(uiSummeryProductContent.CbForwardPage, uiSummeryProductContent.CbBackWardPage);
					noDataLabel.enabled = uiSummeryProductContent.DataCount == 0;
				}
			}
			else if (dCraftToggle.value != lastDCraftToggleValue)
			{
				lastDCraftToggleValue = dCraftToggle.value;
				if (lastDCraftToggleValue)
				{
					uiPageSwitcher.ClearPageClickCallback();
					uiSummeryDCraft.SetContent();
					uiPageSwitcher.SetPageInfo(1, uiSummeryDCraft.MaxPages);
					uiPageSwitcher.AddPageClickCallback(uiSummeryDCraft.CbForwardPage, uiSummeryDCraft.CbBackWardPage);
					noDataLabel.enabled = uiSummeryDCraft.DataCount == 0;
				}
			}
			else if (autoExploreToggle.value != lastAutoExploreToggleValue)
			{
				lastAutoExploreToggleValue = autoExploreToggle.value;
				if (lastAutoExploreToggleValue)
				{
					uiPageSwitcher.ClearPageClickCallback();
					uiSummeryExplore.SetContent();
					uiPageSwitcher.SetPageInfo(1, uiSummeryExplore.MaxPages);
					uiPageSwitcher.AddPageClickCallback(uiSummeryExplore.CbForwardPage, uiSummeryExplore.CbBackWardPage);
					noDataLabel.enabled = uiSummeryExplore.DataCount == 0;
				}
			}
		}

		private void OnQuickCollect()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(82, OnSendQuickCollectRPCSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(83, OnSendQuickCollectRPCFail);
			SingletonBase<PlayerAirship>.Instance.HarvestAllProduct(0f);
		}

		private void OnSendQuickCollectRPCSuccess(AirshipEvent e)
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(82, OnSendQuickCollectRPCSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(83, OnSendQuickCollectRPCFail);
			Refresh();
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.ProductAllReceive;
			using (Dictionary<int, int>.Enumerator enumerator = e.resultList[1].GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cReportData.ItemList.Add(new RRewardReport(RewardReportItemType.Currency, enumerator.Current.Key, enumerator.Current.Value));
				}
			}
			using (Dictionary<int, int>.Enumerator enumerator2 = e.resultList[2].GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					cReportData.ItemList.Add(new RRewardReport(RewardReportItemType.Item, enumerator2.Current.Key, enumerator2.Current.Value));
				}
			}
			RewardUtil.ShowRewardReport(cReportData);
		}

		private void OnSendQuickCollectRPCFail(AirshipEvent e)
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(82, OnSendQuickCollectRPCSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(83, OnSendQuickCollectRPCFail);
			BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}
	}
}
