using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BracerGuild.EquipmentUpgrade;
using Game.Player.Backpack;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UITransmuteCost : MonoBehaviour
	{
		[SerializeField]
		private UIEquipmentUpgradeCostItem[] _costItem;

		private List<int> _costId;

		private List<float> _xpUpRate;

		private Dictionary<int, EquipmentUpgradeCostItemData> _costItemDic = new Dictionary<int, EquipmentUpgradeCostItemData>();

		private List<EquipmentUpgradeCostItemData> _costItemDatas = new List<EquipmentUpgradeCostItemData>();

		private bool _isResourceEnough;

		private void Awake()
		{
			_costId = new List<int>();
			_xpUpRate = new List<float>();
		}

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
			}
		}

		public void SetCostInfo(List<int> costId, List<float> xpUpRate)
		{
			if (costId.Count == 0)
			{
				HideCostInfo();
				return;
			}
			_costId = costId;
			_xpUpRate = xpUpRate;
			SetCostInfo();
		}

		public void HideCostInfo()
		{
			_costItemDatas.Clear();
			for (int i = 0; i < _costItem.Length; i++)
			{
				_costItem[i].gameObject.SetGoActive(bActive: false);
			}
		}

		public bool IsResourceEnough()
		{
			return _isResourceEnough;
		}

		public void Reset()
		{
			_costItemDatas.Clear();
			_costItemDic.Clear();
			_isResourceEnough = false;
			ShowCostItems();
		}

		private void SetCostInfo()
		{
			ProcessCostItems();
			ShowCostItems();
		}

		private void ProcessCostItems()
		{
			_costItemDatas.Clear();
			_costItemDic.Clear();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < _costId.Count; i++)
			{
				if (_costId[i] == 0)
				{
					continue;
				}
				R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(_costId[i]);
				if (!row.IsAvailable())
				{
					Log.Error("cost id {0} is null", _costId[i]);
					return;
				}
				float num5 = 0f;
				for (int j = 0; j < 8; j++)
				{
					num = row.CurrType[j];
					num2 = row.CurrAmount[j];
					if (num != 0 && num2 != 0)
					{
						num5 = _xpUpRate[i] * (float)num2;
						num3 = (int)Math.Ceiling(num5);
						if (num3 == 0)
						{
							num3 = 1;
						}
						EquipmentUpgradeCostItemData equipmentUpgradeCostItemData = new EquipmentUpgradeCostItemData();
						num4 = (int)SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num);
						equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Currency, num, num4, num3);
						if (!_costItemDic.ContainsKey(num))
						{
							_costItemDic[num] = equipmentUpgradeCostItemData;
						}
						else
						{
							_costItemDic[num].Add(equipmentUpgradeCostItemData);
						}
					}
				}
				for (int k = 0; k < 8; k++)
				{
					num = row.ItemId[k];
					num2 = row.ItemAmount[k];
					if (num != 0 && num2 != 0)
					{
						num5 = _xpUpRate[i] * (float)num2;
						num3 = (int)Math.Ceiling(num5);
						if (num3 == 0)
						{
							num3 = 1;
						}
						EquipmentUpgradeCostItemData equipmentUpgradeCostItemData = new EquipmentUpgradeCostItemData();
						num4 = SingletonBase<PlayerBackpack>.Instance.GetItemCount(num);
						equipmentUpgradeCostItemData.Set(UpgradeCostItemType.Item, num, num4, num3);
						if (!_costItemDic.ContainsKey(num))
						{
							_costItemDic[num] = equipmentUpgradeCostItemData;
						}
						else
						{
							_costItemDic[num].Add(equipmentUpgradeCostItemData);
						}
					}
				}
			}
			using (Dictionary<int, EquipmentUpgradeCostItemData>.Enumerator enumerator = _costItemDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_costItemDatas.Add(enumerator.Current.Value);
				}
			}
		}

		private void ShowCostItems()
		{
			int count = _costItemDatas.Count;
			int num = _costItem.Length;
			UIEquipmentUpgradeCostItem uIEquipmentUpgradeCostItem = null;
			bool isResourceEnough = true;
			for (int i = 0; i < num; i++)
			{
				uIEquipmentUpgradeCostItem = _costItem[i];
				if (i < count)
				{
					uIEquipmentUpgradeCostItem.Set(_costItemDatas[i], only: true);
					uIEquipmentUpgradeCostItem.gameObject.SetGoActive(bActive: true);
					if (_costItemDatas[i].Own < _costItemDatas[i].Cost)
					{
						isResourceEnough = false;
					}
				}
				else
				{
					uIEquipmentUpgradeCostItem.gameObject.SetGoActive(bActive: false);
				}
			}
			_isResourceEnough = isResourceEnough;
		}

		private void OnBackpackChange(BackpackEvent evt)
		{
			SetCostInfo(_costId, _xpUpRate);
		}
	}
}
