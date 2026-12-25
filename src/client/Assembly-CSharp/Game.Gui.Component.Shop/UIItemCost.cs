using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Item;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UIItemCost : MonoBehaviour
	{
		[SerializeField]
		private bool _resetOnEnable = true;

		[SerializeField]
		private ItemView[] _itemViewList;

		[SerializeField]
		private UILabel[] _itemCost;

		private Color _colorGreen = new Color(0.2f, 1f, 0.6f, 1f);

		private Color _colorRed = new Color(1f, 0.2f, 0.4f, 1f);

		public Color DefaultColor = Color.gray;

		private List<ItemStruct> itemIds = new List<ItemStruct>();

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
			if (_resetOnEnable)
			{
				Reset();
			}
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
			}
		}

		public void Reset()
		{
			for (int i = 0; i < _itemViewList.Length; i++)
			{
				_itemViewList[i].gameObject.SetGoActive(bActive: false);
			}
			itemIds.Clear();
		}

		public void SetCostInfo(int costId, float multiple = 1f)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costId);
			if (row.IsAvailable())
			{
				SetCostInfo(row, multiple);
			}
		}

		public void SetCostInfo(R_DesignCostRow data, float multiple = 1f)
		{
			itemIds.Clear();
			Reset();
			if (!data.IsAvailable() || multiple == 0f)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				int num2 = data.ItemId[i];
				int num3 = Convert.ToInt32((float)data.ItemAmount[i] * multiple);
				if (num2 != 0 && num3 != 0)
				{
					ItemStruct itemStruct = new ItemStruct();
					itemStruct.Id = num2;
					_itemViewList[num].SetItem(itemStruct);
					_itemViewList[num].gameObject.SetGoActive(bActive: true);
					SetItemsColor(num, num2, num3);
					itemStruct.Amount = num3;
					itemIds.Add(itemStruct);
					num++;
				}
			}
		}

		public bool IsItemEnough()
		{
			for (int i = 0; i < itemIds.Count; i++)
			{
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemIds[i].Id);
				int amount = itemIds[i].Amount;
				if (itemCount < amount)
				{
					return false;
				}
			}
			return true;
		}

		public void OnBackpackChange(BackpackEvent evt)
		{
			if (itemIds != null && itemIds.Count != 0)
			{
				for (int i = 0; i < itemIds.Count; i++)
				{
					SetItemsColor(i, itemIds[i].Id, itemIds[i].Amount);
				}
			}
		}

		private void SetItemsColor(int idx, int itemId, int amount)
		{
			UILabel uILabel = _itemCost[idx];
			if (!(uILabel == null))
			{
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemId);
				if (itemCount >= amount)
				{
					uILabel.color = _colorGreen;
				}
				else
				{
					uILabel.color = _colorRed;
				}
				if (amount == 0)
				{
					uILabel.color = DefaultColor;
				}
				uILabel.text = $"{itemCount}/{amount}";
				uILabel.gameObject.SetGoActive(bActive: true);
			}
		}
	}
}
