using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentUpgradeCost : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnNextPage;

		[SerializeField]
		private UIButton _btnPrevPage;

		[SerializeField]
		private UIEquipmentUpgradeCostItem[] _costItem;

		[SerializeField]
		private UILabel _page;

		private int _costId;

		private int _nowPage;

		private List<EquipmentUpgradeCostItemData> _costItemDatas = new List<EquipmentUpgradeCostItemData>();

		private void Start()
		{
			EventDelegate.Add(_btnNextPage.onClick, OnPageNext);
			EventDelegate.Add(_btnPrevPage.onClick, OnPagePrev);
		}

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
			}
		}

		public void SetCostInfo(int costId)
		{
			if (costId != 0)
			{
				Reset();
				_costId = costId;
				R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costId);
				if (row.IsAvailable())
				{
					SetCostInfo(row);
				}
			}
		}

		public void HideCostInfo()
		{
			int num = _costItem.Length;
			_costItemDatas.Clear();
			for (int i = 0; i < num; i++)
			{
				_costItem[i].gameObject.SetGoActive(bActive: false);
			}
			_page.text = "1/1";
		}

		private void Reset()
		{
			_nowPage = 1;
		}

		private void SetCostInfo(R_DesignCostRow data)
		{
			if (data.IsAvailable())
			{
				ProcessCostItems(data);
				ShowCostItems();
			}
		}

		private void ProcessCostItems(R_DesignCostRow data)
		{
			_costItemDatas.Clear();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < 8; i++)
			{
				num = data.CurrType[i];
				num2 = data.CurrAmount[i];
				if (num != 0 && num2 != 0)
				{
					EquipmentUpgradeCostItemData equipmentUpgradeCostItemData = new EquipmentUpgradeCostItemData();
					num3 = (int)SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num);
					equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Currency, num, num3, num2);
					_costItemDatas.Add(equipmentUpgradeCostItemData);
				}
			}
			for (int j = 0; j < 8; j++)
			{
				num = data.ItemId[j];
				num2 = data.ItemAmount[j];
				if (num != 0 && num2 != 0)
				{
					EquipmentUpgradeCostItemData equipmentUpgradeCostItemData = new EquipmentUpgradeCostItemData();
					num3 = SingletonBase<PlayerBackpack>.Instance.GetItemCount(num);
					equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Item, num, num3, num2);
					_costItemDatas.Add(equipmentUpgradeCostItemData);
				}
			}
		}

		private void ShowCostItems()
		{
			int count = _costItemDatas.Count;
			int num = _costItem.Length;
			int num2 = 0;
			UIEquipmentUpgradeCostItem uIEquipmentUpgradeCostItem = null;
			for (int i = 0; i < num; i++)
			{
				num2 = (_nowPage - 1) * num + i;
				uIEquipmentUpgradeCostItem = _costItem[i];
				if (num2 < count)
				{
					uIEquipmentUpgradeCostItem.Set(_costItemDatas[num2]);
					uIEquipmentUpgradeCostItem.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					uIEquipmentUpgradeCostItem.gameObject.SetGoActive(bActive: false);
				}
			}
			_page.text = _nowPage + "/" + GetMaxPage().ToString();
		}

		private int GetMaxPage()
		{
			int count = _costItemDatas.Count;
			int num = _costItem.Length;
			return 1 + (count - 1) / num;
		}

		private void OnPageNext()
		{
			if (_nowPage < GetMaxPage())
			{
				_nowPage++;
				ShowCostItems();
			}
		}

		private void OnPagePrev()
		{
			if (_nowPage > 1)
			{
				_nowPage--;
				ShowCostItems();
			}
		}

		private void OnBackpackChange(BackpackEvent evt)
		{
			SetCostInfo(_costId);
		}
	}
}
