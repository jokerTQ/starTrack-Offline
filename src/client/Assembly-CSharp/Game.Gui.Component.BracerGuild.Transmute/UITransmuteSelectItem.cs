using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Design;
using Game.Gui.Component.Common.Dropdown;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UITransmuteSelectItem : MonoBehaviour
	{
		[SerializeField]
		private UITransmute _uiTransmute;

		[SerializeField]
		private GameObject _equipment;

		[SerializeField]
		private GameObject _quartz;

		[SerializeField]
		private UIButton _tabWeapon;

		[SerializeField]
		private UIButton _tabArmor;

		[SerializeField]
		private UIButton _tabBoots;

		[SerializeField]
		private UIButton _tabAccessory;

		[SerializeField]
		private UIButton _tabMasterQuartz;

		[SerializeField]
		private UIButton _tabQuartz;

		[SerializeField]
		private List<ItemView> _eqItemList;

		[SerializeField]
		private List<GameObject> _selectedEqItemList;

		[SerializeField]
		private List<ItemView> _consumeItemList;

		[SerializeField]
		private List<GameObject> _selectedConsumeItemList;

		[SerializeField]
		private List<GameObject> _maxLvConsumeItemList;

		[SerializeField]
		private List<UIGrid> _itemGridList;

		[SerializeField]
		private UIButton _eqPagePrev;

		[SerializeField]
		private UIButton _eqPageNext;

		[SerializeField]
		private UILabel _eqPageLabel;

		[SerializeField]
		private UIButton _consumePagePrev;

		[SerializeField]
		private UIButton _consumePageNext;

		[SerializeField]
		private UILabel _consumePageLabel;

		[SerializeField]
		private UIButton _transmute;

		[SerializeField]
		private UIDropdown _eqTypeWeaponDropdown;

		[SerializeField]
		private UIDropdown _eqTypeArmorDropdown;

		[SerializeField]
		private UIButton _filterWeaponBtn;

		[SerializeField]
		private UIButton _filterArmorBtn;

		[SerializeField]
		private UIButton _filterWeaponCancelBtn;

		[SerializeField]
		private UIButton _filterArmorCancelBtn;

		private SelectItemState _selectItemState;

		private List<ItemStruct> _showEnhancedItemList;

		private List<ItemStruct> _showConsumeItemList;

		private List<RoleData> _roles;

		private Dictionary<string, RoleData> _rolesItem;

		private int _eqPage;

		private bool updateRole = true;

		private EqFilterType _eqFilterType = EqFilterType.Weapon;

		private void ShowWeaponFilter(bool active)
		{
			_filterWeaponBtn.gameObject.SetGoActive(active);
			_filterArmorBtn.gameObject.SetGoActive(!active);
			_eqTypeWeaponDropdown.HideMenu();
			_eqTypeArmorDropdown.HideMenu();
			if (active)
			{
				_eqTypeWeaponDropdown.ID = 1;
				_eqFilterType = EqFilterType.Weapon;
			}
			else
			{
				_eqTypeArmorDropdown.ID = 2;
				_eqFilterType = EqFilterType.Armor;
			}
		}

		private void Awake()
		{
			_showEnhancedItemList = new List<ItemStruct>();
			_showConsumeItemList = new List<ItemStruct>();
			_rolesItem = new Dictionary<string, RoleData>();
			ShowWeaponFilter(active: true);
		}

		private void Start()
		{
			EventDelegate.Add(_tabWeapon.onClick, OpenWeapon);
			EventDelegate.Add(_tabArmor.onClick, OpenArmor);
			EventDelegate.Add(_tabBoots.onClick, OpenBoots);
			EventDelegate.Add(_tabAccessory.onClick, OpenAccessory);
			EventDelegate.Add(_tabMasterQuartz.onClick, OpenMasterQuartz);
			EventDelegate.Add(_tabQuartz.onClick, OpenNormalQuartz);
			EventDelegate.Add(_eqPagePrev.onClick, EqPagePrev);
			EventDelegate.Add(_eqPageNext.onClick, EqPageNext);
			EventDelegate.Add(_consumePagePrev.onClick, EqPagePrev);
			EventDelegate.Add(_consumePageNext.onClick, EqPageNext);
			EventDelegate.Add(_transmute.onClick, ClickTransmute);
			EventDelegate.Add(_filterWeaponBtn.onClick, _eqTypeWeaponDropdown.ShowMenu);
			EventDelegate.Add(_filterArmorBtn.onClick, _eqTypeArmorDropdown.ShowMenu);
			EventDelegate.Add(_filterWeaponCancelBtn.onClick, _eqTypeWeaponDropdown.HideMenu);
			EventDelegate.Add(_filterWeaponCancelBtn.onClick, _eqTypeArmorDropdown.HideMenu);
			_eqTypeWeaponDropdown.OnSelectCb = OnEqTypeSelect;
			_eqTypeArmorDropdown.OnSelectCb = OnEqTypeSelect;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChanged);
			UpdateRole();
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, EqPagePrev);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, EqPageNext);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChanged);
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		private void OnDestroy()
		{
			_showEnhancedItemList.Clear();
			_showEnhancedItemList = null;
			_showConsumeItemList.Clear();
			_showConsumeItemList = null;
			_roles.Clear();
			_roles = null;
			_rolesItem.Clear();
			_rolesItem = null;
		}

		public void Reset()
		{
			_eqPage = 1;
		}

		public void OpenEq()
		{
			_equipment.SetGoActive(bActive: true);
			_quartz.SetGoActive(bActive: false);
			_tabWeapon.GetComponent<UIToggle>().Set(state: true);
			_tabArmor.GetComponent<UIToggle>().Set(state: false);
			_tabBoots.GetComponent<UIToggle>().Set(state: false);
			_tabAccessory.GetComponent<UIToggle>().Set(state: false);
			OpenWeapon();
		}

		public void OpenQuartz()
		{
			_equipment.SetGoActive(bActive: false);
			_quartz.SetGoActive(bActive: true);
			_tabQuartz.GetComponent<UIToggle>().Set(state: true);
			_tabMasterQuartz.GetComponent<UIToggle>().Set(state: false);
			OpenNormalQuartz();
		}

		public void SetSelectItemState(SelectItemState state)
		{
			_selectItemState = state;
		}

		public void ShowItems()
		{
			if (_uiTransmute.TransmuteType == TransmuteType.Equipment)
			{
				ShowEqItems();
			}
			else
			{
				ShowQuartzItems();
			}
		}

		public void ShowEqItems()
		{
			UpdateRole();
			UpdateRoleEquipment();
			SelectEqItems();
			SelectEqConsumeItems();
		}

		public void SelectEqItems()
		{
			if (_uiTransmute.TransmuteType != TransmuteType.Quartz && _selectItemState != SelectItemState.ConsumeItem)
			{
				SetItems(GetEqList(), _eqItemList, _eqPageLabel, ClickEqItem);
			}
		}

		public void SelectEqConsumeItems()
		{
			if (_uiTransmute.TransmuteType != TransmuteType.Quartz && _selectItemState != 0)
			{
				SetItems(GetConsumeEqList(), _consumeItemList, _consumePageLabel, ClickConsumeItem);
			}
		}

		public void ShowQuartzItems()
		{
			SelectQuartzItems();
			SelectQuartzConsumeItems();
		}

		public void SelectQuartzItems()
		{
			if (_uiTransmute.TransmuteType != 0 && _selectItemState != SelectItemState.ConsumeItem)
			{
				SetItems(GetQuartzList(), _eqItemList, _eqPageLabel, ClickEqItem);
			}
		}

		public void SelectQuartzConsumeItems()
		{
			if (_uiTransmute.TransmuteType != 0 && _selectItemState != 0)
			{
				SetItems(GetConsumeQuartzList(), _consumeItemList, _consumePageLabel, ClickConsumeItem);
			}
		}

		public bool IsSelectEqState()
		{
			return _selectItemState == SelectItemState.EquipmentItem;
		}

		public ItemStruct GetNewItem()
		{
			List<ItemStruct> eqList = GetEqList();
			if (eqList.Count == 0)
			{
				return null;
			}
			return eqList.Find((ItemStruct x) => x.UId == _uiTransmute.SelectedEq.UId);
		}

		public ItemStruct GetNewRoleItem()
		{
			if (_uiTransmute.SelectedRole == null)
			{
				return null;
			}
			EquipmentItem equipmentItem = null;
			for (int i = 0; i < _roles.Count; i++)
			{
				if (_roles[i].uid == _uiTransmute.SelectedRole.uid)
				{
					return _roles[i].GetEquipmentItem(_uiTransmute.EquipmentItemType)?.GetItem();
				}
			}
			return null;
		}

		public RoleData GetRoleByItemUid(string uid)
		{
			if (uid == null)
			{
				return null;
			}
			if (_rolesItem == null)
			{
				return null;
			}
			if (_rolesItem.ContainsKey(uid))
			{
				return _rolesItem[uid];
			}
			return null;
		}

		public void UpdateRole()
		{
			updateRole = true;
		}

		public void UpdateRoleEquipment()
		{
			if (!updateRole)
			{
				return;
			}
			_rolesItem.Clear();
			_roles = SingletonBase<PlayerRole>.Instance.GetRolesByEquipmentItemType(_uiTransmute.EquipmentItemType);
			EquipmentItem equipmentItem = null;
			for (int i = 0; i < _roles.Count; i++)
			{
				equipmentItem = _roles[i].GetEquipmentItem(_uiTransmute.EquipmentItemType);
				if (equipmentItem != null)
				{
					_rolesItem[equipmentItem.Uid] = _roles[i];
				}
			}
			updateRole = false;
		}

		public void SetTransmuteActive(bool active)
		{
			_transmute.isEnabled = active;
		}

		public void SetPage(int page)
		{
			_eqPage = page;
		}

		public void SetItemTween(bool active)
		{
			for (int i = 0; i < _eqItemList.Count; i++)
			{
				UIPlayTween[] components = _eqItemList[i].GetComponents<UIPlayTween>();
				foreach (UIPlayTween uIPlayTween in components)
				{
					if (uIPlayTween.tweenGroup == 100 || uIPlayTween.tweenGroup == 200)
					{
						uIPlayTween.enabled = active;
					}
				}
			}
		}

		private void SetItems(List<ItemStruct> items, List<ItemView> views, UILabel page, UIEventListener.VoidDelegate onClick)
		{
			if (items == null)
			{
				return;
			}
			int count = items.Count;
			int pageNum = GetPageNum();
			int num = 0;
			ItemView itemView = null;
			ItemStruct itemStruct = null;
			RoleData roleData = null;
			for (int i = 0; i < pageNum; i++)
			{
				num = (_eqPage - 1) * pageNum + i;
				itemView = views[i];
				if (num < count)
				{
					itemStruct = items[num];
					itemView.SetItem(itemStruct);
					roleData = GetRoleByItemUid(itemStruct.UId);
					if (roleData == null)
					{
						itemView.SetCharUse(null);
					}
					else
					{
						itemView.SetCharUse(roleData);
					}
					itemView.GetComponent<UIEventListener>().onHover = HoverItem;
					itemView.GetComponent<UIEventListener>().onClick = onClick;
					itemView.gameObject.SetGoActive(bActive: true);
					if (_uiTransmute.SelectedComsumeItems.ContainsKey(itemStruct.UId))
					{
						_selectedConsumeItemList[i].SetGoActive(bActive: true);
					}
					else
					{
						_selectedConsumeItemList[i].SetGoActive(bActive: false);
					}
					_selectedEqItemList[i].SetGoActive(bActive: false);
					if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Enchant && _uiTransmute.SelectedEq != null && itemStruct.UId == _uiTransmute.SelectedEq.UId)
					{
						_selectedEqItemList[i].SetGoActive(bActive: true);
					}
					itemView.GetComponent<UIButton>().isEnabled = true;
					if (_uiTransmute.GetTransmuteClass() == TransmuteClass.Recreate)
					{
						if (_selectItemState == SelectItemState.EquipmentItem)
						{
							if (_uiTransmute.IsMaxLv(itemStruct))
							{
								_maxLvConsumeItemList[i].SetGoActive(bActive: false);
							}
							else
							{
								itemView.GetComponent<UIButton>().isEnabled = false;
								_maxLvConsumeItemList[i].SetGoActive(bActive: true);
							}
						}
					}
					else
					{
						_maxLvConsumeItemList[i].SetGoActive(bActive: false);
					}
					_itemGridList[i].Reposition();
				}
				else
				{
					itemView.gameObject.SetGoActive(bActive: false);
				}
			}
			page.text = _eqPage + "/" + GetMaxEqPage(count, pageNum).ToString();
		}

		private bool IsFilterEq(int itemId)
		{
			int param = RTDesignUtil.ItemForm.GetRow(itemId).Param1;
			int num = RTDesignUtil.EquipmentForm.GetRow(param).SubType + 100;
			if (_eqFilterType == EqFilterType.Weapon)
			{
				if (num >= 101 && num <= 107)
				{
					return true;
				}
				return false;
			}
			if (_eqFilterType == EqFilterType.Armor)
			{
				if (num >= 111 && num <= 113)
				{
					return true;
				}
				return false;
			}
			return num == (int)_eqFilterType;
		}

		private bool IsSkipShowEq(int itemId)
		{
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
				if (!_uiTransmute.CanUpgrade(itemId))
				{
					return true;
				}
				break;
			case TransmuteClass.Recreate:
				if (!_uiTransmute.CanRecreate(itemId))
				{
					return true;
				}
				break;
			}
			if (!IsFilterEq(itemId))
			{
				return true;
			}
			return false;
		}

		private List<ItemStruct> GetEqList()
		{
			_showEnhancedItemList.Clear();
			for (int i = 0; i < _roles.Count; i++)
			{
				EquipmentItem equipmentItem = _roles[i].GetEquipmentItem(_uiTransmute.EquipmentItemType);
				if (equipmentItem != null)
				{
					ItemStruct item = equipmentItem.GetItem();
					if (!IsSkipShowEq(item.Id))
					{
						item.UId = equipmentItem.Uid;
						_showEnhancedItemList.Add(item);
					}
				}
			}
			for (int j = 0; j < SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType].Count; j++)
			{
				ItemStruct item = SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType][j];
				if (!IsSkipShowEq(item.Id))
				{
					_showEnhancedItemList.Add(item);
				}
			}
			return _showEnhancedItemList;
		}

		public List<ItemStruct> GetConsumeEqList()
		{
			_showConsumeItemList.Clear();
			if (_uiTransmute.SelectedEq == null)
			{
				return _showConsumeItemList;
			}
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
			{
				for (int k = 0; k < SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType].Count; k++)
				{
					ItemStruct item = SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType][k];
					if (_uiTransmute.SelectedEq != null && !(item.UId == _uiTransmute.SelectedEq.UId))
					{
						_showConsumeItemList.Add(item);
					}
				}
				break;
			}
			case TransmuteClass.Recreate:
			{
				for (int l = 0; l < SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType].Count; l++)
				{
					ItemStruct item = SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType][l];
					if (_uiTransmute.SelectedEq != null && !(item.UId == _uiTransmute.SelectedEq.UId))
					{
						EnhancedItem enhancedItem = new EnhancedItem(_uiTransmute.SelectedEq);
						if (enhancedItem != null && enhancedItem.IsSyntheticResource(item.Id))
						{
							_showConsumeItemList.Add(item);
						}
					}
				}
				break;
			}
			case TransmuteClass.Enchant:
			{
				for (int i = 0; i < _roles.Count; i++)
				{
					EquipmentItem equipmentItem = _roles[i].GetEquipmentItem(_uiTransmute.EquipmentItemType);
					if (equipmentItem != null)
					{
						ItemStruct item = equipmentItem.GetItem();
						item.UId = equipmentItem.Uid;
						if (item.UId == _uiTransmute.SelectedEq.UId)
						{
						}
						_showConsumeItemList.Add(item);
					}
				}
				for (int j = 0; j < SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType].Count; j++)
				{
					ItemStruct item = SingletonBase<PlayerBackpack>.Instance.BpEqList[_uiTransmute.EquipmentItemType][j];
					if (_uiTransmute.SelectedEq != null)
					{
						if (item.UId == _uiTransmute.SelectedEq.UId)
						{
						}
						_showConsumeItemList.Add(item);
					}
				}
				break;
			}
			}
			return _showConsumeItemList;
		}

		private List<ItemStruct> GetQuartzList()
		{
			_showEnhancedItemList.Clear();
			for (int i = 0; i < SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList.Count; i++)
			{
				ItemStruct item = SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList[i];
				_showEnhancedItemList.Add(item);
			}
			return _showEnhancedItemList;
		}

		private List<ItemStruct> GetConsumeQuartzList()
		{
			_showConsumeItemList.Clear();
			if (_uiTransmute.SelectedEq == null)
			{
				return _showConsumeItemList;
			}
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
			{
				for (int j = 0; j < SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList.Count; j++)
				{
					ItemStruct itemStruct = SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList[j];
					if (_uiTransmute.SelectedEq == null || !(itemStruct.UId == _uiTransmute.SelectedEq.UId))
					{
						_showConsumeItemList.Add(itemStruct);
					}
				}
				break;
			}
			case TransmuteClass.Recreate:
			{
				for (int i = 0; i < SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList.Count; i++)
				{
					ItemStruct itemStruct = SingletonBase<PlayerBackpack>.Instance.BpEnhancedQuartzList[i];
					if (_uiTransmute.SelectedEq == null || !(itemStruct.UId == _uiTransmute.SelectedEq.UId))
					{
						EnhancedItem enhancedItem = new EnhancedItem(_uiTransmute.SelectedEq);
						if (enhancedItem != null && enhancedItem.IsSyntheticResource(itemStruct.Id))
						{
							_showConsumeItemList.Add(itemStruct);
						}
					}
				}
				break;
			}
			}
			return _showConsumeItemList;
		}

		private int GetMaxEqPage(int total, int pageNum)
		{
			return 1 + (total - 1) / pageNum;
		}

		private void OpenWeapon()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_uiTransmute.EquipmentItemType = EquipmentItemType.Weapon;
			_uiTransmute.ResetSelectData();
			SetSelectItemState(SelectItemState.EquipmentItem);
			ShowWeaponFilter(active: true);
			_eqPage = 1;
			ShowItems();
		}

		private void OpenArmor()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_uiTransmute.EquipmentItemType = EquipmentItemType.Armor;
			_uiTransmute.ResetSelectData();
			SetSelectItemState(SelectItemState.EquipmentItem);
			ShowWeaponFilter(active: false);
			_eqPage = 1;
			ShowItems();
		}

		private void OpenBoots()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_uiTransmute.EquipmentItemType = EquipmentItemType.Boots;
			_eqPage = 1;
			ShowItems();
		}

		private void OpenAccessory()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_uiTransmute.EquipmentItemType = EquipmentItemType.Jewelry;
			_eqPage = 1;
			ShowItems();
		}

		private void OpenMasterQuartz()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_eqPage = 1;
			ShowItems();
		}

		private void OpenNormalQuartz()
		{
			_selectItemState = SelectItemState.EquipmentItem;
			_eqPage = 1;
			ShowItems();
		}

		private int GetItemsTotal()
		{
			if (_selectItemState == SelectItemState.EquipmentItem)
			{
				if (_uiTransmute.TransmuteType == TransmuteType.Equipment)
				{
					return GetEqList().Count;
				}
				return GetQuartzList().Count;
			}
			if (_uiTransmute.TransmuteType == TransmuteType.Equipment)
			{
				return GetConsumeEqList().Count;
			}
			return GetConsumeQuartzList().Count;
		}

		private int GetPageNum()
		{
			if (_selectItemState == SelectItemState.EquipmentItem)
			{
				return _eqItemList.Count;
			}
			return _consumeItemList.Count;
		}

		private void EqPageNext()
		{
			int itemsTotal = GetItemsTotal();
			int pageNum = GetPageNum();
			if (_eqPage < GetMaxEqPage(itemsTotal, pageNum))
			{
				_eqPage++;
				ShowItems();
			}
		}

		private void EqPagePrev()
		{
			if (_eqPage > 1)
			{
				_eqPage--;
				ShowItems();
			}
		}

		private void HideItems()
		{
			for (int i = 0; i < _eqItemList.Count; i++)
			{
				_eqItemList[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < _eqItemList.Count; j++)
			{
				_consumeItemList[j].gameObject.SetGoActive(bActive: false);
			}
		}

		private void ClickEqItem(GameObject o)
		{
			_uiTransmute.SelectEqItem(o);
		}

		private void HoverItem(GameObject o, bool state)
		{
			_uiTransmute.HoverItem(o, state);
		}

		private bool CheckConsume(GameObject o)
		{
			ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
			if (itemStruct == null)
			{
				return false;
			}
			switch (_uiTransmute.GetTransmuteClass())
			{
			case TransmuteClass.Upgrade:
				if (!_uiTransmute.SelectedComsumeItems.ContainsKey(itemStruct.UId))
				{
					if (_uiTransmute.IsMaxConsume())
					{
						return false;
					}
					if (_uiTransmute.IsLvMax)
					{
						return false;
					}
				}
				break;
			case TransmuteClass.Recreate:
				if (!_uiTransmute.SelectedComsumeItems.ContainsKey(itemStruct.UId))
				{
					int syntheticGroup = _uiTransmute.GetSyntheticGroup(itemStruct.Id);
					if (!_uiTransmute.NeedSyntheticRecource.ContainsKey(syntheticGroup))
					{
						return false;
					}
				}
				break;
			case TransmuteClass.Enchant:
				return false;
			}
			return true;
		}

		private void ClickConsumeItem(GameObject o)
		{
			if (CheckConsume(o))
			{
				_uiTransmute.SelectConsumeItem(o);
			}
		}

		private void ClickTransmute()
		{
			_uiTransmute.ClickTransmute();
		}

		private void OnBackpackChanged(BackpackEvent evt)
		{
			ShowItems();
		}

		private void OnEqTypeSelect(int type)
		{
			_eqFilterType = (EqFilterType)type;
			Debug.Log("eq:" + type + ":" + _eqFilterType);
			ShowItems();
		}
	}
}
