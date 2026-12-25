using System;
using Game.AirshipSimulation;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Level;
using Game.Player.Quest;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Upgrade
{
	public class UIBridgeUpgradePrice : UICabinSubUIBase
	{
		[SerializeField]
		private UITweener[] uiTweeners;

		[SerializeField]
		private UILabel curRankLabel;

		[SerializeField]
		private UILabel nextRankLabel;

		[SerializeField]
		private UIItemRequireLabel[] itemRequireLabels;

		[SerializeField]
		private UILabel miraCountLabel;

		[SerializeField]
		private UICurrencyLabel earthCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel waterCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel fireCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel windCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel timeCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel skyCurrencyLabel;

		[SerializeField]
		private UICurrencyLabel mirageCurrencyLabel;

		[SerializeField]
		private ConfirmBtn upgradeBtn;

		private void OnEnable()
		{
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventSetContent);
		}

		private void OnDisable()
		{
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventSetContent);
		}

		public void Init()
		{
			InitBase();
			for (int i = 0; i < itemRequireLabels.Length; i++)
			{
				itemRequireLabels[i].Init();
			}
			upgradeBtn.Init();
		}

		private void EventSetContent(CurrencyEvent evt)
		{
			SetContent(null);
		}

		public override void Show()
		{
			for (int i = 0; i < uiTweeners.Length; i++)
			{
				uiTweeners[i].PlayForward();
			}
			SetContent(null);
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			upgradeBtn.IsEnable = false;
			int shipRank = SingletonBase<PlayerAirship>.Instance.ShipRank;
			int num = shipRank + 1;
			if (!RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(shipRank))
			{
				Log.Warn("RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey = false. ID " + shipRank);
				return;
			}
			nextRankLabel.text = num.ToString();
			curRankLabel.text = SingletonBase<PlayerAirship>.Instance.ShipRank.ToString();
			R_DesignAirshipUpgradeRow r_DesignAirshipUpgradeRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[shipRank];
			if (!RTDesignUtil.UpgradeForm.HasRow(r_DesignAirshipUpgradeRow.UpgradePrice))
			{
				Log.Warn("designUpgradeForm.HasRow = false. ID " + r_DesignAirshipUpgradeRow.UpgradePrice);
				return;
			}
			R_DesignUpgradeRow row = RTDesignUtil.UpgradeForm.GetRow(r_DesignAirshipUpgradeRow.UpgradePrice);
			bool flag = true;
			if (row.Condition1 == 3)
			{
				Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
				flag = uniqueLevel.Lv >= row.Param1;
			}
			bool flag2 = true;
			if (row.Condition2 == 2)
			{
				QuestStatus status = QuestUtil.GetStatus(row.Param2);
				flag2 = status == QuestStatus.Completed;
			}
			if (!RTDesignUtil.CostForm.HasRow(row.Cost))
			{
				Log.Warn("designCostForm.HasRow = false. ID " + row.Cost);
				return;
			}
			R_DesignCostRow row2 = RTDesignUtil.CostForm.GetRow(row.Cost);
			int num2 = 0;
			for (int i = 0; i < row2.ItemId.Length; i++)
			{
				if (row2.ItemId[i] > 0)
				{
					SetItemRequire(row2.ItemId[i], row2.ItemAmount[i], num2);
					num2++;
				}
			}
			for (int j = num2; j < itemRequireLabels.Length; j++)
			{
				itemRequireLabels[j].Hide();
			}
			miraCountLabel.text = "0";
			miraCountLabel.color = Color.white;
			earthCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithEarth));
			waterCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWater));
			fireCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithFire));
			windCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWind));
			timeCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithTime));
			skyCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithSpace));
			mirageCurrencyLabel.SetValue(0L, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithMirage));
			for (int k = 0; k < row2.CurrType.Length; k++)
			{
				if (row2.CurrType[k] == 16)
				{
					miraCountLabel.text = row2.CurrAmount[k].ToString();
					if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira) < row2.CurrAmount[k])
					{
						miraCountLabel.color = Color.red;
					}
					else
					{
						miraCountLabel.color = Color.white;
					}
				}
				else if (row2.CurrType[k] == 32)
				{
					earthCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithEarth));
				}
				else if (row2.CurrType[k] == 33)
				{
					waterCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWater));
				}
				else if (row2.CurrType[k] == 34)
				{
					fireCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithFire));
				}
				else if (row2.CurrType[k] == 35)
				{
					windCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWind));
				}
				else if (row2.CurrType[k] == 36)
				{
					timeCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithTime));
				}
				else if (row2.CurrType[k] == 37)
				{
					skyCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithSpace));
				}
				else if (row2.CurrType[k] == 38)
				{
					mirageCurrencyLabel.SetValue(row2.CurrAmount[k], SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithMirage));
				}
			}
			bool isEnable = flag && flag2 && SingletonBase<CostHandler>.Instance.IsItemEnough(row.Cost) && SingletonBase<CostHandler>.Instance.IsCurrencyEnough(row.Cost);
			upgradeBtn.IsEnable = isEnable;
		}

		public void AddOnClickUpgradeBtnCB(Action callback)
		{
			upgradeBtn.AddOnClickBtnCB(callback);
		}

		private void SetItemRequire(int itemID, int requirNum, int labelIndex)
		{
			if (labelIndex >= itemRequireLabels.Length)
			{
				Log.Warn("labelIndex >= itemRequireLabels.Length. " + labelIndex);
				return;
			}
			if (!RTDesignUtil.ItemForm.HasRow(itemID))
			{
				Log.Warn("designItemForm.HasRow = false. ID " + itemID);
				return;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemID);
			itemRequireLabels[labelIndex].SetValue(row, SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemID), requirNum);
		}
	}
}
