using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Gui.Panel.Production;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Production
{
	public class ProductionSubUI : UICabinSubUIBase
	{
		[SerializeField]
		private UIProductLineInCabin[] items;

		private bool isBackFromPanelProduction;

		private Dictionary<BonusType, int> bonusDataDic;

		public void Init()
		{
			InitBase();
			for (int i = 0; i < items.Length; i++)
			{
				items[i].Init(i);
				items[i].AddOnClickIdleBtnCB(CbOnClickIdleBtn);
				items[i].ChangeMode(UIProductLineMode.Idle);
			}
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			if (!base.IsShowing)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < items.Length; i++)
			{
				num = i + 1;
				if (num > cabinDataInfo.ProduceLineCount)
				{
					items[i].ChangeMode(UIProductLineMode.Locked);
				}
				else if (cabinDataInfo.ProduceLine.ContainsKey(num))
				{
					List<int> list = cabinDataInfo.ProduceLine[num];
					if (list.Count >= 4)
					{
						items[i].SetBusyModeValue(list);
						items[i].ChangeMode(UIProductLineMode.Busy);
					}
					else if (list.Count == 0)
					{
						items[i].ChangeMode(UIProductLineMode.Idle);
					}
					else
					{
						Log.Warn("productLineParams.Count not correct. Count : " + list.Count);
					}
				}
				else
				{
					items[i].ChangeMode(UIProductLineMode.Idle);
				}
			}
			CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
			cabinFinalBonusCalculator.Calculate(cabinDataInfo);
			bonusDataDic = cabinFinalBonusCalculator.GetBonusList();
		}

		public override void Refresh()
		{
			base.Refresh();
			UpdateProduction(0);
		}

		public void CheckToShowPanelProduction()
		{
			if (isBackFromPanelProduction)
			{
				isBackFromPanelProduction = false;
				return;
			}
			bool flag = false;
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i].CurMode == UIProductLineMode.Busy)
				{
					flag = true;
					break;
				}
			}
			if (!flag && items[0].CurMode == UIProductLineMode.Idle)
			{
				CbOnClickIdleBtn(default(R_DesignCabinRecipeRow), 0);
			}
		}

		public void UpdateProductionProcess()
		{
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i].CurMode == UIProductLineMode.Busy)
				{
					items[i].UpdateBusyMode();
				}
			}
		}

		public void AddOnClickCollectBtnCB(UIProductLineInCabin.OnClickBtnCB callback)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i].AddOnClickCollectBtnCB(callback);
			}
		}

		public void AddOnClickHasteAPBtnCB(UIProductLineInCabin.OnClickBtnCB callback)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i].AddOnClickHasteAPBtnCB(callback);
			}
		}

		public void AddOnClickCancleBtnCB(UIProductLineInCabin.OnClickBtnCB callback)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i].AddOnClickCancleBtnCB(callback);
			}
		}

		private void CbOnClickIdleBtn(R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_production", PanelAnchor.Center, delegate
			{
				PanelProduction panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProduction>("panel_production");
				panel.Show();
				UpdateProduction(productLineIndexFromZero);
				panel.AddBackToCB(CbBackFromPanelProduction);
				panel.AddServerResponseCB(CbBackFromPanelProduction);
			}, PanelControlOption.ActivePanel);
		}

		private void UpdateProduction(int productLineIndexFromZero)
		{
			PanelUtil.CheckToLaunchPanel("panel_production", PanelAnchor.Center, delegate
			{
				PanelProduction panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProduction>("panel_production");
				if (panel.IsShowing)
				{
					List<R_DesignCabinRecipeRow> totalRecipeOfCabin = UICabinUtil.GetTotalRecipeOfCabin(cabinDataInfo, bonusDataDic);
					panel.SetContent(totalRecipeOfCabin);
					panel.SetCabinInfo(cabinDataInfo, productLineIndexFromZero + 1);
				}
			}, PanelControlOption.ActivePanel, -1);
		}

		private void CbBackFromPanelProduction()
		{
			PanelCabinManage panelCabinManage = SingletonBase<PanelManager>.Instance.GetPanel<PanelCabinManage>("panel_cabin_manage");
			if (panelCabinManage != null)
			{
				isBackFromPanelProduction = true;
				panelCabinManage.DirectShowUIProduction();
				return;
			}
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, delegate
			{
				isBackFromPanelProduction = true;
				panelCabinManage = SingletonBase<PanelManager>.Instance.GetPanel<PanelCabinManage>("panel_cabin_manage");
				panelCabinManage.DirectShowUIProduction();
			}, PanelControlOption.ActivePanel, -1);
		}
	}
}
