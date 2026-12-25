using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Gui.Component.Common;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Component.Storage;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Inventory
{
	public class UIPrepareInventory : MonoBehaviour
	{
		[SerializeField]
		private GameObject _backpackRoot;

		[SerializeField]
		private ItemView[] _backpackItem;

		[SerializeField]
		private UIButton _btnBackpackPageLeft;

		[SerializeField]
		private UIButton _btnBackpackPageRight;

		[SerializeField]
		private UILabel _labelPageBackpack;

		[SerializeField]
		private UILabel _labelBackpackQuantity;

		[SerializeField]
		private UIButton _btnBackpackBuyCapacity;

		[SerializeField]
		private GameObject _storageRoot;

		[SerializeField]
		private ItemView[] _storageItem;

		[SerializeField]
		private UIButton _btnStoragePageLeft;

		[SerializeField]
		private UIButton _btnStoragePageRight;

		[SerializeField]
		private UILabel _labelPageStorage;

		[SerializeField]
		private UILabel _labelStorageQuantity;

		[SerializeField]
		private UIButton[] _btnStorageTabs;

		[SerializeField]
		private UIButton _btnStorageBuyCapacity;

		[SerializeField]
		private UIToggle _toggleAll;

		[SerializeField]
		private UIPanelInput _uiPanelInput;

		[SerializeField]
		private UIButton _btnInputConfirm;

		[SerializeField]
		private UIButton _btnExchange;

		[SerializeField]
		private UILabel _labelItemHint;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		private readonly int _tweenOpenInput = 101;

		private readonly int _tweenCloseInput = 199;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private UIToggle[] _toggle;

		private int _backpackPage;

		private int _backpackTotalPage;

		private StorageTab _storageTab;

		private int _storagePage;

		private int _storageTotalPage;

		private readonly int _pageNumber = 7;

		private bool _waitForExchangeReply;

		private ItemView _nowToggleItem;

		private int _inputShowNumber;

		private void Awake()
		{
			InitUiTweens();
			_toggle = GetComponentsInChildren<UIToggle>(includeInactive: true);
		}

		private void Start()
		{
			EventDelegate.Add(_btnBackpackPageLeft.onClick, SubBackpackPage);
			EventDelegate.Add(_btnBackpackPageRight.onClick, AddBackpackPage);
			EventDelegate.Add(_btnStorageTabs[0].onClick, ClickAllTab);
			EventDelegate.Add(_btnStorageTabs[1].onClick, ClickConsumeTab);
			EventDelegate.Add(_btnStorageTabs[2].onClick, ClickFoodTab);
			EventDelegate.Add(_btnStorageTabs[3].onClick, ClickMaterialsTab);
			EventDelegate.Add(_btnStorageTabs[4].onClick, ClickWeaponTab);
			EventDelegate.Add(_btnStorageTabs[5].onClick, ClickArmorTab);
			EventDelegate.Add(_btnStorageTabs[6].onClick, ClickAccessoriesTab);
			EventDelegate.Add(_btnStorageTabs[7].onClick, ClickMasterQuartzTab);
			EventDelegate.Add(_btnStorageTabs[8].onClick, ClickQuartzTab);
			EventDelegate.Add(_btnStorageTabs[9].onClick, ClickStarStoneTab);
			EventDelegate.Add(_btnStoragePageLeft.onClick, SubStoragePage);
			EventDelegate.Add(_btnStoragePageRight.onClick, AddStoragePage);
			EventDelegate.Add(_btnExchange.onClick, ClickExchange);
			EventDelegate.Add(_btnInputConfirm.onClick, ClickExchangeConfirm);
			EventDelegate.Add(_btnBackpackBuyCapacity.onClick, SingletonBase<PlayerBackpack>.Instance.BuyBackpackCapacity);
			EventDelegate.Add(_btnStorageBuyCapacity.onClick, SingletonBase<PlayerBackpack>.Instance.BuyStorageCapacity);
			for (int i = 0; i < _toggle.Length; i++)
			{
				EventDelegate.Add(_toggle[i].onChange, ToggleOnChange);
			}
			for (int j = 0; j < _backpackItem.Length; j++)
			{
				_backpackItem[j].gameObject.GetComponent<UIEventListener>().onClick = ShowSelectItemInfo;
			}
			for (int k = 0; k < _storageItem.Length; k++)
			{
				_storageItem[k].gameObject.GetComponent<UIEventListener>().onClick = ShowSelectItemInfo;
			}
		}

		private void OnEnable()
		{
			Reset();
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(2, BackpackInfoChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(9, ExchangeDone);
			BR.GSwipeMgr.RegisterSwipeObject(_backpackRoot, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(_backpackRoot, DragGuesture.Down, SubBackpackPage);
			BR.GSwipeMgr.SetSwipeEvent(_backpackRoot, DragGuesture.Up, AddBackpackPage);
			BR.GSwipeMgr.RegisterSwipeObject(_storageRoot, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(_storageRoot, DragGuesture.Down, SubStoragePage);
			BR.GSwipeMgr.SetSwipeEvent(_storageRoot, DragGuesture.Up, AddStoragePage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(2, BackpackInfoChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(9, ExchangeDone);
				BR.GSwipeMgr.UnRegisterSwipeObject(_backpackRoot);
				BR.GSwipeMgr.UnRegisterSwipeObject(_storageRoot);
			}
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>(includeInactive: true);
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		private void ResetToggle()
		{
			for (int i = 0; i < _btnStorageTabs.Length; i++)
			{
				_btnStorageTabs[i].GetComponent<UIToggle>().Set(state: false);
			}
			_toggleAll.Set(state: true);
		}

		public void Reset()
		{
			_backpackPage = 1;
			_backpackTotalPage = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count / _pageNumber + 1;
			_storageTab = StorageTab.All;
			_storagePage = 1;
			_storageTotalPage = SingletonBase<PlayerBackpack>.Instance.StorageList.Count / _pageNumber + 1;
			_inputShowNumber = 0;
			_waitForExchangeReply = false;
			ResetToggle();
			ResetItemHint();
			SetBackpack();
			SetStorage();
		}

		private void BackpackInfoChange(BackpackEvent e)
		{
			if (e.EventArgs != null)
			{
				ClientBackpackType cbp = (ClientBackpackType)(int)e.EventArgs;
				switch (SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType(cbp))
				{
				case BackpackType.Dungeon:
					SetBackpack(_backpackPage);
					break;
				case BackpackType.Storage:
					SetStorage(GetStorageList(), _storageTab, _storagePage);
					break;
				}
			}
		}

		public void SetBackpack()
		{
			if (SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count > 0)
			{
				_backpackTotalPage = (SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count - 1) / _pageNumber + 1;
			}
			else
			{
				_backpackTotalPage = 1;
			}
			if (_backpackPage > _backpackTotalPage)
			{
				_backpackPage = _backpackTotalPage;
			}
			SetBackpack(_backpackPage);
		}

		private void SetBackpack(int page)
		{
			for (int i = 0; i < _pageNumber; i++)
			{
				int num = (page - 1) * _pageNumber + i;
				ItemView itemView = _backpackItem[i];
				if (num < SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count)
				{
					ItemStruct itemStruct = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList[num];
					itemView.SetItem(itemStruct);
					SetEnabled(itemView);
					itemView.gameObject.SetActive(value: true);
					continue;
				}
				if (itemView == _nowToggleItem)
				{
					_nowToggleItem = null;
					ResetItemHint();
				}
				itemView.gameObject.SetActive(value: false);
			}
			_labelPageBackpack.text = _backpackPage + "/" + _backpackTotalPage;
			SetBackpackInfo();
			if (_nowToggleItem != null)
			{
				SetItemHint(_nowToggleItem);
			}
		}

		public void SetBackpackInfo()
		{
			int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].quantity;
			int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].capacity;
			_labelBackpackQuantity.text = quantity + "/" + capacity;
		}

		private void AddBackpackPage()
		{
			SwitchBackpackPage(addPage: true);
		}

		private void SubBackpackPage()
		{
			SwitchBackpackPage(addPage: false);
		}

		private void SwitchBackpackPage(bool addPage)
		{
			if (addPage)
			{
				int count = SingletonBase<PlayerBackpack>.Instance.DungeonBackpackList.Count;
				if (count > 0)
				{
					_backpackTotalPage = (count - 1) / _pageNumber + 1;
				}
				else
				{
					_backpackTotalPage = 1;
				}
				if (_backpackPage < _backpackTotalPage)
				{
					_backpackPage++;
					SetBackpack(_backpackPage);
				}
			}
			else if (_backpackPage > 1)
			{
				_backpackPage--;
				SetBackpack(_backpackPage);
			}
		}

		private void ClickAllTab()
		{
			ChangeStorageTab(StorageTab.All);
		}

		private void ClickConsumeTab()
		{
			ChangeStorageTab(StorageTab.Consume);
		}

		private void ClickFoodTab()
		{
			ChangeStorageTab(StorageTab.Food);
		}

		private void ClickMaterialsTab()
		{
			ChangeStorageTab(StorageTab.Materials);
		}

		private void ClickWeaponTab()
		{
			ChangeStorageTab(StorageTab.Weapon);
		}

		private void ClickArmorTab()
		{
			ChangeStorageTab(StorageTab.Armor);
		}

		private void ClickAccessoriesTab()
		{
			ChangeStorageTab(StorageTab.Accessories);
		}

		private void ClickMasterQuartzTab()
		{
			ChangeStorageTab(StorageTab.MasterQuartz);
		}

		private void ClickQuartzTab()
		{
			ChangeStorageTab(StorageTab.Quartz);
		}

		private void ClickStarStoneTab()
		{
			ChangeStorageTab(StorageTab.StarStone);
		}

		private void ChangeStorageTab(StorageTab tab)
		{
			_storageTab = tab;
			_storagePage = 1;
			SetStorage();
		}

		private List<ItemStruct> GetStorageList()
		{
			switch (_storageTab)
			{
			case StorageTab.All:
				return SingletonBase<PlayerBackpack>.Instance.StorageList;
			case StorageTab.Consume:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Consume);
			case StorageTab.Food:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Food);
			case StorageTab.Materials:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Materials);
			case StorageTab.Weapon:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Weapon);
			case StorageTab.Armor:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Armor);
			case StorageTab.Accessories:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Accessories);
			case StorageTab.MasterQuartz:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.MasterQuartz);
			case StorageTab.Quartz:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.Quartz);
			case StorageTab.StarStone:
				return SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.StarStone);
			default:
				return SingletonBase<PlayerBackpack>.Instance.StorageList;
			}
		}

		public void SetStorage()
		{
			List<ItemStruct> storageList = GetStorageList();
			if (storageList.Count > 0)
			{
				_storageTotalPage = (storageList.Count - 1) / _pageNumber + 1;
			}
			else
			{
				_storageTotalPage = 1;
			}
			if (_storagePage > _storageTotalPage)
			{
				_storagePage = _storageTotalPage;
			}
			SetStorage(storageList, _storageTab, _storagePage);
		}

		private void SetStorage(List<ItemStruct> storage, StorageTab tab, int page)
		{
			for (int i = 0; i < _pageNumber; i++)
			{
				int num = (page - 1) * _pageNumber + i;
				ItemView itemView = _storageItem[i];
				if (num < storage.Count)
				{
					ItemStruct itemStruct = storage[num];
					itemView.SetItem(itemStruct);
					SetEnabled(itemView);
					itemView.gameObject.SetActive(value: true);
					continue;
				}
				if (itemView == _nowToggleItem)
				{
					_nowToggleItem = null;
					ResetItemHint();
				}
				itemView.gameObject.SetActive(value: false);
			}
			_labelPageStorage.text = _storagePage + "/" + _storageTotalPage;
			SetStorageInfo();
			if (_nowToggleItem != null)
			{
				SetItemHint(_nowToggleItem);
			}
		}

		public void SetStorageInfo()
		{
			int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[2].quantity;
			int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[2].capacity;
			_labelStorageQuantity.text = quantity + "/" + capacity;
		}

		private void SetEnabled(ItemView item)
		{
			BackpackGroup backpackGroup = (BackpackGroup)item.ItemStruct.BackpackGroup;
			BackpackType backpackType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType((ClientBackpackType)item.ItemStruct.CbpType);
			bool flag = true;
			BackpackType bpType;
			if (backpackType == BackpackType.Storage)
			{
				bpType = BackpackType.Dungeon;
				if (item == _nowToggleItem && item.ItemStruct.BackpackGroup == 0)
				{
					_nowToggleItem = null;
					ResetItemHint();
				}
				if (backpackGroup == BackpackGroup.NotFromStorageToBackpack)
				{
					flag = false;
				}
			}
			else
			{
				bpType = BackpackType.Storage;
			}
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull((int)bpType))
			{
				int itemStackSpace = SingletonBase<PlayerBackpack>.Instance.GetItemStackSpace(bpType, item.ItemStruct.Id);
				if (itemStackSpace <= 0)
				{
					flag = false;
				}
			}
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull((int)bpType, overflow: true))
			{
				flag = false;
			}
			if (!flag)
			{
				item.gameObject.GetComponent<UIToggle>().enabled = false;
				item.gameObject.GetComponent<UIToggle>().Set(state: false);
				item.gameObject.GetComponent<UIButton>().enabled = false;
				item.SetColor(Color.gray);
				if (item == _nowToggleItem)
				{
					_nowToggleItem = null;
					ResetItemHint();
				}
			}
			else
			{
				item.gameObject.GetComponent<UIToggle>().enabled = true;
				item.gameObject.GetComponent<UIButton>().enabled = true;
				item.SetColor(Color.white);
			}
		}

		private void AddStoragePage()
		{
			SwitchStoragePage(addPage: true);
		}

		private void SubStoragePage()
		{
			SwitchStoragePage(addPage: false);
		}

		private void SwitchStoragePage(bool addPage)
		{
			List<ItemStruct> storageList = GetStorageList();
			if (addPage)
			{
				if (_storagePage > _storageTotalPage)
				{
					_storagePage = _storageTotalPage;
				}
				if (_storagePage < _storageTotalPage)
				{
					_storagePage++;
					SetStorage(storageList, _storageTab, _storagePage);
				}
			}
			else
			{
				if (_storagePage > _storageTotalPage)
				{
					_storagePage = _storageTotalPage;
				}
				if (_storagePage > 1)
				{
					_storagePage--;
					SetStorage(storageList, _storageTab, _storagePage);
				}
			}
		}

		private void ToggleOnChange()
		{
			if (!(UIToggle.current == null) && UIToggle.current.value && UIToggle.current.group == 1)
			{
				_nowToggleItem = UIToggle.current.gameObject.GetComponent<ItemView>();
				SetItemHint(_nowToggleItem);
			}
		}

		private void ItemOnHover(GameObject o, bool state)
		{
			if (state)
			{
				ItemView component = o.GetComponent<ItemView>();
				if (component != null)
				{
					SetItemHint(component);
				}
			}
			else if (_nowToggleItem != null)
			{
				SetItemHint(_nowToggleItem);
			}
			else
			{
				ResetItemHint();
			}
		}

		private void ShowSelectItemInfo(GameObject o)
		{
			ItemView component = o.GetComponent<ItemView>();
			if (component != null)
			{
				SetItemHint(component);
			}
		}

		private void HideSelectItemInfo(GameObject o)
		{
			if (_nowToggleItem != null)
			{
				SetItemHint(_nowToggleItem);
			}
			else
			{
				ResetItemHint();
			}
		}

		private void ResetItemHint()
		{
			_labelItemHint.text = string.Empty;
			_uiQuartzHint.Reset();
		}

		private void SetItemHint(ItemView itemView)
		{
			_uiQuartzHint.Reset();
			itemView.StarStoneMsg(state: false);
			_labelItemHint.text = string.Empty;
			if (OrbmentUtil.IsQuartz(itemView.ItemStruct.Id))
			{
				Quartz quartz = new Quartz(itemView.ItemStruct);
				if (quartz != null)
				{
					_uiQuartzHint.Show(quartz);
				}
			}
			else if (itemView.ItemStruct.Class == 16)
			{
				itemView.StarStoneMsg(state: true);
			}
			else
			{
				_labelItemHint.text = $"{itemView.ItemStruct.Note1}\n{itemView.ItemStruct.Note2}";
			}
		}

		private void ClickExchange()
		{
			if (!(_nowToggleItem != null))
			{
				return;
			}
			BackpackType backpackType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType((ClientBackpackType)_nowToggleItem.ItemStruct.CbpType);
			BackpackType backpackType2 = ((backpackType == BackpackType.Storage) ? BackpackType.Dungeon : BackpackType.Storage);
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull((int)backpackType2, overflow: true))
			{
				return;
			}
			if (_nowToggleItem.ItemStruct.Amount <= 1)
			{
				if (!_waitForExchangeReply)
				{
					ItemView component = _nowToggleItem.gameObject.GetComponent<ItemView>();
					if (!(component == null) && _nowToggleItem.ItemStruct.Amount > 0)
					{
						SingletonBase<PlayerBackpack>.Instance.SendExchangeReq(backpackType, backpackType2, component.ItemStruct.SlotId, _nowToggleItem.ItemStruct.Amount);
						_waitForExchangeReply = true;
					}
				}
				return;
			}
			OpenInput();
			_inputShowNumber = _nowToggleItem.ItemStruct.Amount;
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull((int)backpackType2))
			{
				int itemStackSpace = SingletonBase<PlayerBackpack>.Instance.GetItemStackSpace(backpackType2, _nowToggleItem.ItemStruct.Id);
				if (_inputShowNumber > itemStackSpace)
				{
					_inputShowNumber = itemStackSpace;
				}
				return;
			}
			int itemStackSpace2 = SingletonBase<PlayerBackpack>.Instance.GetItemStackSpace(backpackType2, _nowToggleItem.ItemStruct.Id);
			int backpackSpace = SingletonBase<PlayerBackpack>.Instance.GetBackpackSpace(backpackType2);
			int itemStack = SingletonBase<PlayerBackpack>.Instance.GetItemStack(backpackType2, _nowToggleItem.ItemStruct.Id);
			int num = itemStackSpace2 + backpackSpace * itemStack;
			if (_inputShowNumber > num)
			{
				_inputShowNumber = num;
			}
		}

		private void OpenInput()
		{
			_uiPanelInput.Reset();
			_uiPanelInput.MaxNumber = GetMaxInput();
			if (_uiTweens.ContainsKey(_tweenOpenInput))
			{
				_uiTweens[_tweenOpenInput].Play(forward: true);
			}
		}

		private void CloseInput()
		{
			_uiPanelInput.Reset();
			if (_uiTweens.ContainsKey(_tweenCloseInput))
			{
				_uiTweens[_tweenCloseInput].Play(forward: true);
			}
		}

		private void ClickExchangeConfirm()
		{
			if (_waitForExchangeReply)
			{
				return;
			}
			ClientBackpackType cbpType = (ClientBackpackType)_nowToggleItem.ItemStruct.CbpType;
			BackpackType backpackType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType(cbpType);
			BackpackType targetBpType = ((backpackType != BackpackType.Dungeon) ? BackpackType.Dungeon : BackpackType.Storage);
			ItemView component = _nowToggleItem.gameObject.GetComponent<ItemView>();
			if (component == null)
			{
				return;
			}
			int num = _uiPanelInput.InputShowNumber;
			if (num > 0)
			{
				int maxInput = GetMaxInput();
				if (num > maxInput)
				{
					num = maxInput;
				}
				SingletonBase<PlayerBackpack>.Instance.SendExchangeReq(backpackType, targetBpType, component.ItemStruct.SlotId, num);
				_waitForExchangeReply = true;
				CloseInput();
			}
		}

		private void ExchangeDone(BackpackEvent evt)
		{
			_waitForExchangeReply = false;
		}

		private int GetMaxInput()
		{
			int num = _nowToggleItem.ItemStruct.Amount;
			BackpackType backpackType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType((ClientBackpackType)_nowToggleItem.ItemStruct.CbpType);
			BackpackType bpType = ((backpackType == BackpackType.Storage) ? BackpackType.Dungeon : BackpackType.Storage);
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull((int)bpType))
			{
				int itemStackSpace = SingletonBase<PlayerBackpack>.Instance.GetItemStackSpace(bpType, _nowToggleItem.ItemStruct.Id);
				if (num > itemStackSpace)
				{
					num = itemStackSpace;
				}
			}
			else
			{
				int itemStackSpace2 = SingletonBase<PlayerBackpack>.Instance.GetItemStackSpace(bpType, _nowToggleItem.ItemStruct.Id);
				int backpackSpace = SingletonBase<PlayerBackpack>.Instance.GetBackpackSpace(bpType);
				int itemStack = SingletonBase<PlayerBackpack>.Instance.GetItemStack(bpType, _nowToggleItem.ItemStruct.Id);
				int num2 = itemStackSpace2 + backpackSpace * itemStack;
				if (num > num2)
				{
					num = num2;
				}
			}
			return num;
		}
	}
}
