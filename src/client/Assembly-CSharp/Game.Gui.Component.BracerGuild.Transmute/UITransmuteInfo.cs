using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UITransmuteInfo : MonoBehaviour
	{
		[SerializeField]
		private UITransmute _uiTransmute;

		[SerializeField]
		private ItemView _selectEq;

		[SerializeField]
		private ItemView _nextEq;

		[SerializeField]
		private List<ItemView> _consumeItemList;

		[SerializeField]
		private List<GameObject> _consumeNotSelect;

		[SerializeField]
		private List<GameObject> _consumeItemGameObjectList;

		[SerializeField]
		private GameObject _selected;

		[SerializeField]
		private UIProgressBar _nowExp;

		[SerializeField]
		private UIProgressBar _addExp;

		[SerializeField]
		private UILabel _expText;

		[SerializeField]
		private UIButton _reset;

		[SerializeField]
		private UITransmuteCost _uiTransmuteCost;

		[SerializeField]
		private UIExpBar _expBar;

		[SerializeField]
		private GameObject _maxLv;

		[SerializeField]
		private UILabel _consumeItemText;

		[SerializeField]
		private UITransmuteEnchantItem[] _uiTransmuteEnchantItem;

		[SerializeField]
		private UILabel _enchantTimes;

		private EnhancedItem eqItem;

		private int _addExpNum;

		private List<XpUpLookUp> _xpUpLookUp;

		private UIPlayTween[] _resetTws;

		private void Awake()
		{
			Init();
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
			if (_xpUpLookUp != null && _xpUpLookUp.Count > 0)
			{
				_xpUpLookUp.Clear();
			}
			_xpUpLookUp = null;
			eqItem = null;
			_resetTws = null;
		}

		public void Reset()
		{
			SetSelectEq(null, null);
			UpdateInfo();
		}

		public void SetSelectEq(ItemStruct item, RoleData role, bool resetPage = true)
		{
			_uiTransmute.SetTransmuteActive(active: true);
			if (resetPage)
			{
				_uiTransmute.ResetPage();
			}
			_uiTransmute.SelectedRole = role;
			if (item == null)
			{
				item = new ItemStruct();
				item.Id = 0;
				_selectEq.SetItem(item);
				_selectEq.SetCharUse(null);
				_selectEq.gameObject.SetGoActive(bActive: true);
				if (_nextEq != null)
				{
					_nextEq.SetItem(item);
				}
				_selected.SetGoActive(bActive: true);
				if ((bool)_expText)
				{
					_expText.gameObject.SetGoActive(bActive: false);
				}
				if ((bool)_expBar)
				{
					_expBar.SetBaseLevel(null);
				}
				if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Recreate)
				{
					_nowExp.value = 0f;
					_addExp.value = 0f;
				}
				if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Enchant)
				{
					_uiTransmuteCost.HideCostInfo();
					_uiTransmute.ResetEnchantAttrDesc();
				}
				_uiTransmute.IsLvMax = false;
				if (_maxLv != null)
				{
					_maxLv.SetGoActive(_uiTransmute.IsLvMax);
				}
				if (_consumeItemText != null)
				{
					_consumeItemText.gameObject.SetGoActive(bActive: false);
				}
				ShowConsumeItem(_consumeItemList.Count);
				return;
			}
			if (role == null)
			{
				eqItem = new EnhancedItem(item);
			}
			else
			{
				eqItem = role.GetEquipmentItem(_uiTransmute.EquipmentItemType).Clone() as EnhancedItem;
			}
			_selectEq.SetItem(item, eqItem.Lv);
			_selectEq.SetCharUse(role);
			_selected.SetGoActive(bActive: false);
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
				if (_nextEq != null)
				{
					if (eqItem.NextItemId != 0)
					{
						ItemStruct itemStruct = new ItemStruct(eqItem.NextItemId);
						_nextEq.SetItem(itemStruct);
					}
					else
					{
						_nextEq.SetItem(item, eqItem.Lv);
					}
				}
				break;
			case TransmuteClass.Recreate:
			{
				int needConsume = GetNeedConsume(eqItem);
				ShowConsumeItem(needConsume);
				if (_consumeItemText != null)
				{
					_consumeItemText.text = _uiTransmute.GetSyntheticText(item.Id);
					_consumeItemText.gameObject.SetGoActive(bActive: true);
				}
				break;
			}
			case TransmuteClass.Enchant:
				_uiTransmute.SetEnchantAttrDesc(_selectEq.ItemStruct);
				break;
			}
			if (eqItem.IsLvMax)
			{
				_uiTransmute.IsLvMax = true;
			}
			else
			{
				_uiTransmute.IsLvMax = false;
			}
			if (_maxLv != null)
			{
				_maxLv.SetGoActive(_uiTransmute.IsLvMax);
			}
			if (_expText != null)
			{
				if (eqItem.ExpCap != 0)
				{
					float num = (float)eqItem.Exp / (float)eqItem.ExpCap;
					_expText.text = num.ToString("0%");
					_expText.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_expText.gameObject.SetGoActive(bActive: false);
				}
			}
			if ((bool)_expBar)
			{
				_expBar.SetBaseLevel(eqItem.Level);
			}
			UpdateBtnTween();
		}

		public void UpdateEnchantCost(int part, ItemStruct item)
		{
			if (item == null)
			{
				_uiTransmuteCost.HideCostInfo();
				return;
			}
			List<float> list = new List<float>();
			List<int> list2 = new List<int>();
			int enchantCostId = GetEnchantCostId(item, part);
			list2.Add(enchantCostId);
			list.Add(1f);
			_uiTransmuteCost.SetCostInfo(list2, list);
		}

		public List<ItemView> GetConsumeItemList()
		{
			return _consumeItemList;
		}

		public void RemoveSelectEq(GameObject o)
		{
			if (_selectEq.ItemStruct.Id != 0)
			{
				SetSelectEq(null, null);
				_uiTransmute.ResetSelectEq();
				UpdateInfo();
			}
		}

		public void ResetButton()
		{
			if (_resetTws.Length > 0)
			{
				for (int i = 0; i < _resetTws.Length; i++)
				{
					_resetTws[i].Play(forward: true);
				}
			}
		}

		public bool IsSelectEqEmpty()
		{
			return _selectEq.IsEmpty();
		}

		public void UpdateInfo()
		{
			UpdateConsumeItem();
			UpdateCost();
			UpdateEnchantItem();
			UpdateBtnTween();
		}

		public bool IsResourceEnough()
		{
			return _uiTransmuteCost.IsResourceEnough();
		}

		public void UpdateCost()
		{
			if (_selectEq.ItemStruct.Id == 0)
			{
				_uiTransmuteCost.Reset();
				_uiTransmute.SetTransmuteActive(active: false);
				return;
			}
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
				UpdateUpgradeCost();
				break;
			case TransmuteClass.Recreate:
				UpdateRecreateCost();
				break;
			case TransmuteClass.Enchant:
				_uiTransmute.SetEnchantAttrDesc(_uiTransmute.SelectedEq);
				break;
			}
			if (_uiTransmute.ConsumeItemDataList.Count <= 0 && _uiTransmute.SelectedEq == null)
			{
				_uiTransmute.SetTransmuteActive(active: false);
			}
			else if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Recreate && !_uiTransmute.IsRecreateFull)
			{
				_uiTransmute.SetTransmuteActive(active: false);
			}
			else
			{
				_uiTransmute.SetTransmuteActive(IsResourceEnough());
			}
		}

		public void HideCost()
		{
			_uiTransmuteCost.HideCostInfo();
		}

		public bool CheckEnchantCost(int part, ItemStruct item)
		{
			if (item == null)
			{
				return false;
			}
			int enchantCostId = GetEnchantCostId(item, part);
			return SingletonBase<CostHandler>.Instance.IsResourceEnough(enchantCostId);
		}

		private void Init()
		{
			_xpUpLookUp = new List<XpUpLookUp>();
			for (int i = 0; i < _consumeItemList.Count; i++)
			{
				_consumeItemList[i].GetComponent<UIEventListener>().onClick = RemoveComsumeItem;
				_consumeItemList[i].GetComponent<UIEventListener>().onHover = HoverItem;
			}
			_selectEq.GetComponent<UIEventListener>().onHover = HoverItem;
			_selectEq.GetComponent<UIEventListener>().onClick = RemoveSelectEq;
			if (_nextEq != null)
			{
				_nextEq.GetComponent<UIEventListener>().onHover = HoverItem;
			}
			_resetTws = _reset.GetComponents<UIPlayTween>();
			_addExpNum = 0;
		}

		private void RemoveComsumeItem(GameObject o)
		{
			ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
			_uiTransmute.RemoveComsumeItem(itemStruct);
		}

		private void HoverItem(GameObject o, bool state)
		{
			_uiTransmute.HoverItem(o, state);
		}

		private int GetProvideExp(List<ItemStruct> items)
		{
			if (items == null)
			{
				return 0;
			}
			if (items.Count == 0)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < items.Count; i++)
			{
				EquipmentItem equipmentItem = new EquipmentItem(items[i]);
				num += equipmentItem.ProvidedExp;
			}
			return num;
		}

		private void UpdateConsumeItem()
		{
			_uiTransmute.ConsumeItemDataList.Clear();
			_uiTransmute.ConsumeItemDataIdList.Clear();
			_uiTransmute.ConsumeItemDataUidList.Clear();
			_uiTransmuteCost.HideCostInfo();
			using (Dictionary<string, ItemStruct>.Enumerator enumerator = _uiTransmute.SelectedComsumeItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_uiTransmute.ConsumeItemDataList.Add(enumerator.Current.Value);
					_uiTransmute.ConsumeItemDataIdList.Add(enumerator.Current.Value.Id);
					_uiTransmute.ConsumeItemDataUidList.Add(enumerator.Current.Value.UId);
				}
			}
			int count = _consumeItemList.Count;
			int count2 = _uiTransmute.ConsumeItemDataList.Count;
			for (int i = 0; i < count; i++)
			{
				if (i < count2)
				{
					ItemStruct itemStruct = _uiTransmute.ConsumeItemDataList[i];
					_consumeItemList[i].SetItem(itemStruct);
					_consumeNotSelect[i].SetGoActive(bActive: false);
				}
				else
				{
					ItemStruct itemStruct2 = new ItemStruct();
					itemStruct2.Id = 0;
					_consumeItemList[i].SetItem(itemStruct2);
					_consumeNotSelect[i].SetGoActive(bActive: true);
				}
				_consumeItemList[i].gameObject.SetGoActive(bActive: true);
			}
			if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Recreate && _uiTransmute.SelectedEq != null)
			{
				EquipmentItem equipmentItem = new EquipmentItem(_uiTransmute.SelectedEq);
				_uiTransmute.NeedSyntheticRecource = equipmentItem.NeedSyntheticRecource(_uiTransmute.ConsumeItemDataIdList);
			}
			_uiTransmute.UpdateConsumeItem();
		}

		private void UpdateUpgradeCost()
		{
			int exp = (_addExpNum = GetProvideExp(_uiTransmute.ConsumeItemDataList));
			EnhancedItem newEnhancedItem = null;
			_xpUpLookUp = eqItem.TestExpUp(exp, out newEnhancedItem);
			if (newEnhancedItem.IsLvMax)
			{
				_uiTransmute.IsLvMax = true;
			}
			else
			{
				_uiTransmute.IsLvMax = false;
			}
			if (_maxLv != null)
			{
				_maxLv.SetGoActive(_uiTransmute.IsLvMax);
			}
			List<int> list = new List<int>();
			List<float> list2 = new List<float>();
			float num = 0f;
			for (int i = 0; i < _xpUpLookUp.Count; i++)
			{
				list.Add(_xpUpLookUp[i].upgradeId);
				list2.Add(_xpUpLookUp[i].xpUpRate);
				num += _xpUpLookUp[i].xpUpRate;
				_uiTransmute.ExpUpRate = num;
			}
			if (list.Count == 0)
			{
				_uiTransmuteCost.HideCostInfo();
			}
			else
			{
				_uiTransmuteCost.SetCostInfo(list, list2);
			}
			if (_nextEq != null)
			{
				if (newEnhancedItem.NextItemId != 0)
				{
					ItemStruct itemStruct = new ItemStruct(newEnhancedItem.NextItemId);
					_nextEq.SetItem(itemStruct);
				}
				else
				{
					ItemStruct itemStruct = newEnhancedItem.GetItem();
					_nextEq.SetItem(itemStruct, newEnhancedItem.Lv);
				}
			}
			if (eqItem.ExpCap != 0)
			{
				float num2 = (float)eqItem.Exp / (float)eqItem.ExpCap;
				if (list2.Count > 0)
				{
					if (list2.Count == 1)
					{
						_expText.text = string.Format("{0}(+{1})", (num2 + list2[list2.Count - 1]).ToString("0.##%"), num.ToString("0.##%"));
					}
					else
					{
						_expText.text = string.Format("{0}(+{1})", list2[list2.Count - 1].ToString("0.##%"), num.ToString("0.##%"));
					}
				}
				else
				{
					_expText.text = num2.ToString("0.##%");
				}
				_expText.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_expText.gameObject.SetGoActive(bActive: false);
			}
			UpdateExp();
		}

		private void UpdateRecreateCost()
		{
			EnhancedItem enhancedItem = new EnhancedItem(_selectEq.ItemStruct);
			_uiTransmute.NeedSyntheticRecource = enhancedItem.NeedSyntheticRecource(_uiTransmute.ConsumeItemDataIdList);
			_uiTransmute.IsRecreateFull = enhancedItem.SyntheticCheck(_uiTransmute.ConsumeItemDataIdList);
			int needConsume = GetNeedConsume(enhancedItem);
			float num = (float)_uiTransmute.ConsumeItemDataIdList.Count / (float)needConsume;
			_nowExp.value = num;
			_expText.text = num.ToString("0.##%");
			List<int> list = new List<int>();
			list.Add(enhancedItem.SyntheticUpgradeId);
			List<float> list2 = new List<float>();
			list2.Add(num);
			if (num != 0f)
			{
				_uiTransmuteCost.SetCostInfo(list, list2);
			}
			else
			{
				_uiTransmuteCost.HideCostInfo();
			}
		}

		public int GetEnchantCostId(ItemStruct item, int part)
		{
			int param = RTDesignUtil.ItemForm.GetRow(item.Id).Param1;
			int subType = RTDesignUtil.EquipmentForm.GetRow(param).SubType;
			int key = 0;
			if (_uiTransmute.EquipmentItemType == EquipmentItemType.Weapon)
			{
				key = RTDesignUtil.EquipmentForm.GetRow(param).ATTRS[0];
			}
			return RTDesignUtil.EqEnchantForm.CostMap[part][subType][key];
		}

		public void UpdateEnchantCost()
		{
			if (_uiTransmute.SelectedEq == null)
			{
				_uiTransmuteCost.HideCostInfo();
				return;
			}
			List<float> list = new List<float>();
			List<int> list2 = new List<int>();
			int enchantPart = (int)_uiTransmute.EnchantPart;
			int enchantCostId = GetEnchantCostId(_uiTransmute.SelectedEq, enchantPart);
			list2.Add(enchantCostId);
			list.Add(1f);
			_uiTransmuteCost.SetCostInfo(list2, list);
		}

		private void UpdateEnchantItem()
		{
			if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Enchant)
			{
				_enchantTimes.text = $"{SingletonBase<PlayerBackpack>.Instance.EnchantTimes} / {5}";
			}
		}

		private bool CheckHoverItem()
		{
			if (_uiTransmute.IsLvMax)
			{
				return false;
			}
			if (_uiTransmute.HoverConsumeItem == null)
			{
				return false;
			}
			if (_uiTransmute.IsMaxConsume())
			{
				return false;
			}
			if (_uiTransmute.HoverConsumeItem.UId == _uiTransmute.SelectedEq.UId)
			{
				return false;
			}
			if (_nextEq != null && _nextEq.ItemStruct != null && _uiTransmute.HoverConsumeItem.UId == _nextEq.ItemStruct.UId)
			{
				return false;
			}
			ItemStruct itemStruct = _uiTransmute.ConsumeItemDataList.Find((ItemStruct x) => x.UId == _uiTransmute.HoverConsumeItem.UId);
			if (itemStruct != null)
			{
				return false;
			}
			return true;
		}

		private int GetNeedConsume(EnhancedItem item)
		{
			if (item == null)
			{
				return 0;
			}
			int num = 0;
			foreach (KeyValuePair<int, int> item2 in item.SyntheticRequirement)
			{
				num += item2.Value;
			}
			return num;
		}

		private void UpdateExp()
		{
			if (_uiTransmute.SelectedEq != null && (bool)_expBar)
			{
				_expBar.SetIncreasedExp(_addExpNum);
			}
		}

		private void ShowConsumeItem(int num)
		{
			if (_uiTransmute.GetTransmuteClass() != TransmuteClass.Recreate)
			{
				return;
			}
			for (int i = 0; i < _consumeItemGameObjectList.Count; i++)
			{
				if (i < num)
				{
					if ((bool)_consumeItemGameObjectList[i])
					{
						_consumeItemGameObjectList[i].SetGoActive(bActive: true);
					}
				}
				else if ((bool)_consumeItemGameObjectList[i])
				{
					_consumeItemGameObjectList[i].SetGoActive(bActive: false);
				}
			}
		}

		private void UpdateBtnTween()
		{
			for (int i = 0; i < _selectEq.GetComponents<UIPlayTween>().Length; i++)
			{
				_selectEq.GetComponents<UIPlayTween>()[i].enabled = _selectEq.ItemStruct.Id != 0;
			}
		}
	}
}
