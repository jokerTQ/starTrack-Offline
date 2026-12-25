using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Currency;
using Game.Player.Level;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Modify.Purchase
{
	public class UIPurchasePageItem : UIPageItemBase
	{
		public delegate void OnClickPageItemCB(R_DesignCabinRow rowData);

		protected OnClickPageItemCB onClickPageItemCB;

		[SerializeField]
		private UIButton uiButton;

		[SerializeField]
		private UIButton infoBtn;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UILabel _hintLabel;

		[SerializeField]
		private GameObject miraCostObj;

		[SerializeField]
		private UILabel miraCostLabel;

		[SerializeField]
		private GameObject bcCostObj;

		[SerializeField]
		private UILabel bcCostLabel;

		[SerializeField]
		private UIGrid costGird;

		private int miraCostNum;

		private int bcCostNum;

		private R_DesignCabinRow rowData;

		public void Init()
		{
			EventDelegate.Add(uiButton.onClick, CbOnClickPageItemButton);
			AddOnClickInfoBtnCB(CbOnClickInfoBtn);
			isHiding = false;
		}

		public void SetValue(R_DesignCabinRow rowData, R_DesignCostRow designCostRow)
		{
			if (!rowData.IsAvailable())
			{
				Log.Warn("rowData == null");
				return;
			}
			miraCostNum = 0;
			bcCostNum = 0;
			this.rowData = rowData;
			int playerCabinOwnCount = UICabinUtil.GetPlayerCabinOwnCount(rowData.OriginID);
			nameLabel.text = $"{rowData.CabinNameString} ({playerCabinOwnCount}/{rowData.HaveLimit})";
			if (CheckRankEnough() && CheckLevelEnough() && CheckMiraEnough() && playerCabinOwnCount < rowData.HaveLimit)
			{
				nameLabel.color = Color.white;
			}
			else
			{
				nameLabel.color = Color.gray;
			}
			SetHintLabel();
			if (designCostRow.IsAvailable())
			{
				for (int i = 0; i < designCostRow.CurrType.Length; i++)
				{
					if (designCostRow.CurrType[i] == 16)
					{
						miraCostNum = designCostRow.CurrAmount[i];
						if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira) < miraCostNum)
						{
							miraCostLabel.color = Color.red;
						}
						else
						{
							miraCostLabel.color = Color.white;
						}
						miraCostLabel.text = miraCostNum.ToString();
					}
					if (designCostRow.CurrType[i] == 1)
					{
						bcCostNum = designCostRow.CurrAmount[i];
						if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) < bcCostNum)
						{
							bcCostLabel.color = Color.red;
						}
						else
						{
							bcCostLabel.color = Color.white;
						}
						bcCostLabel.text = bcCostNum.ToString();
					}
				}
			}
			miraCostObj.SetGoActive(miraCostNum > 0);
			bcCostObj.SetGoActive(bcCostNum > 0);
			costGird.Reposition();
			Show();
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
			if (!CheckMiraEnough())
			{
				BR.GSceneMgr.ShowConfirmMsg(800034, null, UnitSettingOption.TextFormatParam(CurrencyUtil.GetCurrencyName(CurrencyType.Mira) + miraCostNum));
			}
			else if (!CheckBCEnough())
			{
				BR.GSceneMgr.ShowConfirmMsg(800034, null, UnitSettingOption.TextFormatParam(CurrencyUtil.GetCurrencyName(CurrencyType.Cash) + bcCostNum));
			}
			else if (!CheckLevelEnough())
			{
				BR.GSceneMgr.ShowConfirmMsg(800012, null, UnitSettingOption.TextFormatParam(rowData.BuyLevelCap.ToString(), rowData.BuyShipRankCap.ToString()));
			}
			else if (!CheckRankEnough())
			{
				BR.GSceneMgr.ShowConfirmMsg(800012, null, UnitSettingOption.TextFormatParam(rowData.BuyLevelCap.ToString(), rowData.BuyShipRankCap.ToString()));
			}
			else if (UICabinUtil.GetPlayerCabinOwnCount(rowData.OriginID) + 1 > rowData.HaveLimit)
			{
				BR.GSceneMgr.ShowConfirmMsg(800013, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(TextID.CABIN_BUY_MSG, OnConfirmClickPageItem, null);
			}
		}

		private void OnConfirmClickPageItem(UnitSettingOption[] obj)
		{
			if (onClickPageItemCB != null)
			{
				onClickPageItemCB(rowData);
			}
		}

		private bool CheckMiraEnough()
		{
			return SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira) >= miraCostNum;
		}

		private bool CheckBCEnough()
		{
			return SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) >= bcCostNum;
		}

		private bool CheckLevelEnough()
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			return rowData.BuyLevelCap <= uniqueLevel.Lv;
		}

		private bool CheckRankEnough()
		{
			return rowData.BuyShipRankCap <= SingletonBase<PlayerAirship>.Instance.ShipRank;
		}

		private void CbOnClickInfoBtn()
		{
			CabinDataInfo cabinDataInfo = new CabinDataInfo();
			cabinDataInfo.CabinID = rowData.Id;
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, OnClickInfoLaunchedPanelCabinDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnClickInfoLaunchedPanelCabinDo()
		{
			PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			panel.SetContent(rowData, null);
			panel.Show(0f);
		}

		private void SetHintLabel()
		{
			if ((bool)_hintLabel)
			{
				if (!CheckRankEnough())
				{
					_hintLabel.text = string.Format(CommonUtil.GetText(800027), rowData.BuyShipRankCap);
				}
				else if (!CheckLevelEnough())
				{
					_hintLabel.text = string.Format(CommonUtil.GetText(800028), rowData.BuyLevelCap);
				}
				else if (UICabinUtil.GetPlayerCabinOwnCount(rowData.OriginID) >= rowData.HaveLimit)
				{
					_hintLabel.text = string.Format(CommonUtil.GetText(800029));
				}
				else
				{
					_hintLabel.text = string.Empty;
				}
			}
		}
	}
}
