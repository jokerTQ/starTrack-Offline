using System;
using Game.AirshipSimulation;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Production
{
	public class UICabinProduction : UICabinTabContent
	{
		public delegate void OnClickProductBtnCB(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndex);

		private OnClickProductBtnCB onClickCollectProductBtnCB;

		private OnClickProductBtnCB onClickHasteAPBtnCB;

		private OnClickProductBtnCB onClickCancleBtnCB;

		[SerializeField]
		private ProductionSubUI uiSelect;

		private CabinDataInfo cabinDataInfo;

		public void Init()
		{
			InitBase();
			uiSelect.Init();
			uiSelect.AddOnClickCollectBtnCB(CbOnClickCollectBtn);
			uiSelect.AddOnClickHasteAPBtnCB(CbOnClickHasteAPBtn);
			uiSelect.AddOnClickCancleBtnCB(CbOnClickCancleBtn);
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			this.cabinDataInfo = cabinDataInfo;
			uiSelect.SetContent(cabinDataInfo);
		}

		public override void Show()
		{
			base.Show();
			uiSelect.Show();
		}

		public override void Refresh()
		{
			uiSelect.Refresh();
		}

		public void UpdateProductionProcess()
		{
			uiSelect.UpdateProductionProcess();
		}

		public void CheckToShowPanelProduction()
		{
			uiSelect.CheckToShowPanelProduction();
		}

		public void AddOnClickCollectProductBtnCB(OnClickProductBtnCB callback)
		{
			onClickCollectProductBtnCB = (OnClickProductBtnCB)Delegate.Combine(onClickCollectProductBtnCB, callback);
		}

		public void AddOnClickHasteAPBtnCB(OnClickProductBtnCB callback)
		{
			onClickHasteAPBtnCB = (OnClickProductBtnCB)Delegate.Combine(onClickHasteAPBtnCB, callback);
		}

		public void AddOnClickCancleBtnCB(OnClickProductBtnCB callback)
		{
			onClickCancleBtnCB = (OnClickProductBtnCB)Delegate.Combine(onClickCancleBtnCB, callback);
		}

		private void CbOnClickCollectBtn(R_DesignCabinRecipeRow recipeRow, int productLineIndex)
		{
			if (onClickCollectProductBtnCB != null)
			{
				onClickCollectProductBtnCB(cabinDataInfo, recipeRow, productLineIndex);
			}
		}

		private void CbOnClickHasteAPBtn(R_DesignCabinRecipeRow recipeRow, int productLineIndex)
		{
			if (onClickHasteAPBtnCB != null)
			{
				onClickHasteAPBtnCB(cabinDataInfo, recipeRow, productLineIndex);
			}
		}

		private void CbOnClickCancleBtn(R_DesignCabinRecipeRow recipeRow, int productLineIndex)
		{
			if (onClickCancleBtnCB != null)
			{
				onClickCancleBtnCB(cabinDataInfo, recipeRow, productLineIndex);
			}
		}
	}
}
