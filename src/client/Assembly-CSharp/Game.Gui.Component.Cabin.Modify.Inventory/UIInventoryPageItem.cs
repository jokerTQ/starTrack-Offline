using System;
using Game.AirshipSimulation;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Modify.Inventory
{
	public class UIInventoryPageItem : UIPageItemBase
	{
		public delegate void OnClickPageItemCB(CabinDataInfo cabinDataInfo);

		protected OnClickPageItemCB onClickPageItemCB;

		[SerializeField]
		private UIButton uiButton;

		[SerializeField]
		private UIButton infoBtn;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UISprite[] rankSprites;

		private CabinDataInfo curCabinDataInfo;

		public void Init()
		{
			EventDelegate.Add(uiButton.onClick, CbOnClickPageItemButton);
			AddOnClickInfoBtnCB(CbOnClickInfoBtn);
			isHiding = false;
		}

		public void SetValue(CabinDataInfo cabinDataInfo)
		{
			Show();
			curCabinDataInfo = cabinDataInfo;
			R_DesignCabinRow row = cabinDataInfo.Row;
			if (!row.IsAvailable())
			{
				Log.Warn("row == null");
				SetRank(default(R_DesignCabinRow));
				cabinNameLabel.text = string.Empty;
			}
			else
			{
				cabinNameLabel.text = row.CabinNameString;
				SetRank(row);
			}
		}

		private void SetRank(R_DesignCabinRow cabinRow)
		{
			UICabinUtil.SetCabinRank(RTDesignUtil.CabinForm, cabinRow, rankSprites);
		}

		public void AddOnClickPageItemCB(OnClickPageItemCB callback)
		{
			onClickPageItemCB = (OnClickPageItemCB)Delegate.Combine(onClickPageItemCB, callback);
		}

		public void RemoveOnClickPageItemCB(OnClickPageItemCB callback)
		{
			onClickPageItemCB = (OnClickPageItemCB)Delegate.Remove(onClickPageItemCB, callback);
		}

		public void AddOnClickInfoBtnCB(EventDelegate.Callback callback)
		{
			EventDelegate.Add(infoBtn.onClick, callback);
		}

		private void CbOnClickPageItemButton()
		{
			if (onClickPageItemCB != null)
			{
				onClickPageItemCB(curCabinDataInfo);
			}
		}

		private void CbOnClickInfoBtn()
		{
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, OnClickInfoLaunchPanelCabinDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnClickInfoLaunchPanelCabinDo()
		{
			PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			panel.SetContent(curCabinDataInfo.Row, curCabinDataInfo);
			panel.Show(0f);
		}
	}
}
