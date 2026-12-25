using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Core.Design;
using Game.Design;
using Game.Gui.Component.Cabin.Modify.Inventory;
using Game.Gui.Component.Cabin.Modify.Purchase;
using Game.Gui.Component.Common;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Modify
{
	public class UICabinModify : UICabinBase
	{
		[SerializeField]
		private UIToggle purchaseToggle;

		[SerializeField]
		private UIPurchasePageContent purchaseTabHandler;

		[SerializeField]
		private UIToggle inventoryToggle;

		[SerializeField]
		private UIInventoryPageContent inventoryTabHandler;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		private bool lastPurchaseToggleValue;

		private bool lastInventoryToggleValue;

		private R_DesignCabinRow[] designCabinRows;

		private PanelCabinModify.Tab curTab;

		private PanelCabinModify.Tab lastTab;

		private CabinModleType cabinModleType = CabinModleType.Normal;

		private bool someUITriggerByUIInventory;

		private bool someUITriggerByUIPurchase;

		public PanelCabinModify.Tab CurTab => curTab;

		public PanelCabinModify.Tab LastTab => lastTab;

		public CabinModleType CabinTypeNeedToShow
		{
			get
			{
				return cabinModleType;
			}
			set
			{
				cabinModleType = value;
				purchaseTabHandler.CabinTypeNeedToShow = value;
				inventoryTabHandler.CabinTypeNeedToShow = value;
			}
		}

		public bool SomeUITriggerByUIInventory
		{
			get
			{
				return someUITriggerByUIInventory;
			}
			set
			{
				someUITriggerByUIInventory = value;
			}
		}

		public bool SomeUITriggerByUIPurchase
		{
			get
			{
				return someUITriggerByUIPurchase;
			}
			set
			{
				someUITriggerByUIPurchase = value;
			}
		}

		private void Awake()
		{
			Dictionary<int, IDesignRTRow> rows = RTDesignUtil.CabinForm.Rows;
			designCabinRows = new R_DesignCabinRow[rows.Count];
			int num = 0;
			using (Dictionary<int, IDesignRTRow>.Enumerator enumerator = rows.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ref R_DesignCabinRow reference = ref designCabinRows[num];
					reference = (R_DesignCabinRow)(object)enumerator.Current.Value;
					num++;
				}
			}
			EventDelegate.Add(purchaseToggle.onChange, CbOnToggleChange);
			EventDelegate.Add(inventoryToggle.onChange, CbOnToggleChange);
			purchaseToggle.startsActive = false;
			inventoryToggle.startsActive = false;
			purchaseTabHandler.Init();
			purchaseTabHandler.AddOnClickInfoBtnCB(CbOnClickPurchaseInfoBtn);
			inventoryTabHandler.Init();
			inventoryTabHandler.AddOnClickInfoBtnCB(CbOnClickInventoryInfoBtn);
			AddOnClickInventoryPageItemCB(CbOnClickInventoryPageItem);
			AddOnClickPurchasePageItemCB(CbOnClickPurchasePageItem);
			SwitchTab(PanelCabinModify.Tab.purchase);
		}

		public override void DoShow()
		{
			base.DoShow();
			SwitchTab(PanelCabinModify.Tab.purchase);
			UICabinBase.DisableAirShipCamera();
		}

		public override bool DoHide()
		{
			lastPurchaseToggleValue = false;
			lastInventoryToggleValue = false;
			lastTab = curTab;
			curTab = PanelCabinModify.Tab.None;
			return base.DoHide();
		}

		public void SwitchTab(PanelCabinModify.Tab tab)
		{
			if (curTab != tab)
			{
				lastTab = curTab;
				curTab = tab;
				purchaseToggle.Set(state: false);
				inventoryToggle.Set(state: false);
				switch (tab)
				{
				case PanelCabinModify.Tab.purchase:
					purchaseToggle.Set(state: true);
					break;
				case PanelCabinModify.Tab.inventory:
					inventoryToggle.Set(state: true);
					break;
				}
			}
		}

		public void AddOnClickInventoryPageItemCB(UIInventoryPageItem.OnClickPageItemCB callback)
		{
			inventoryTabHandler.AddOnClickPageItemCB(callback);
		}

		public void RemoveOnClickInventoryPageItemCB(UIInventoryPageItem.OnClickPageItemCB callback)
		{
			inventoryTabHandler.RemoveOnClickPageItemCB(callback);
		}

		public void AddOnClickPurchasePageItemCB(UIPurchasePageItem.OnClickPageItemCB callback)
		{
			purchaseTabHandler.AddOnClickPageItemCB(callback);
		}

		public void RemoveOnClickPurchasePageItemCB(UIPurchasePageItem.OnClickPageItemCB callback)
		{
			purchaseTabHandler.RemoveOnClickPageItemCB(callback);
		}

		private void CbOnToggleChange()
		{
			if (purchaseToggle.value != lastPurchaseToggleValue)
			{
				lastPurchaseToggleValue = purchaseToggle.value;
				if (lastPurchaseToggleValue)
				{
					pageSwitcher.ClearPageClickCallback();
					purchaseTabHandler.SetContent(designCabinRows);
					pageSwitcher.SetPageInfo(purchaseTabHandler.CurPageIndex, purchaseTabHandler.MaxPages);
					pageSwitcher.AddPageClickCallback(purchaseTabHandler.CbForwardPage, purchaseTabHandler.CbBackWardPage);
				}
			}
			else if (inventoryToggle.value != lastInventoryToggleValue)
			{
				lastInventoryToggleValue = inventoryToggle.value;
				if (lastInventoryToggleValue)
				{
					pageSwitcher.ClearPageClickCallback();
					inventoryTabHandler.SetContent(SingletonBase<PlayerAirship>.Instance.CabinStorage);
					pageSwitcher.SetPageInfo(1, inventoryTabHandler.MaxPages);
					pageSwitcher.AddPageClickCallback(inventoryTabHandler.CbForwardPage, inventoryTabHandler.CbBackWardPage);
				}
			}
		}

		private void CbOnClickInventoryPageItem(CabinDataInfo cabinDataInfo)
		{
			UICabinBase.EnableAirShipCamera();
		}

		private void CbOnClickPurchasePageItem(R_DesignCabinRow cabinRow)
		{
			UICabinBase.EnableAirShipCamera();
		}

		private void CbOnClickInventoryInfoBtn()
		{
			SomeUITriggerByUIInventory = true;
			DoHide();
		}

		private void CbOnClickPurchaseInfoBtn()
		{
			SomeUITriggerByUIPurchase = true;
			DoHide();
		}
	}
}
