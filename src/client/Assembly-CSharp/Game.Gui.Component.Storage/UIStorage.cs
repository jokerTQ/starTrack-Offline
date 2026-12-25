#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Panel.StarStone;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Orbment;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Storage
{
	public class UIStorage : MonoBehaviour
	{
		private const int _DEFAULT_SELL_AMOUNT = 1;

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
		private UIPanelInput _uiPanelInput;

		[SerializeField]
		private UIButton _btnInputConfirm;

		[SerializeField]
		private UILabel _labelItemHint;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		[SerializeField]
		private UILabel _labelTotalPrice;

		[SerializeField]
		private GameObject _sellItemCostGridGameObject;

		[SerializeField]
		private GameObject _sellItemCostRes;

		[SerializeField]
		private GameObject _currencyPageObj;

		[SerializeField]
		private GameObject _itemPageObj;

		[SerializeField]
		private GameObject _bgMask;

		[SerializeField]
		private UIButton _btnBuyStorageCapacity;

		[SerializeField]
		private UIStarStoneDetail _uiStarStoneDetail;

		[SerializeField]
		private GameObject _uiRaritySellPurpleCheck;

		[SerializeField]
		private GameObject _uiRaritySellBlueCheck;

		[SerializeField]
		private GameObject _uiRaritySellGreenCheck;

		[SerializeField]
		private GameObject _uiRaritySellWhiteCheck;

		[SerializeField]
		private UIButton _uiRaritySellPurpleBtn;

		[SerializeField]
		private UIButton _uiRaritySellBlueBtn;

		[SerializeField]
		private UIButton _uiRaritySellGreenBtn;

		[SerializeField]
		private UIButton _uiRaritySellWhiteBtn;

		[SerializeField]
		private UIButton _uiSellBtn;

		[SerializeField]
		private UIButton _uiClearBtn;

		private readonly int _tweenOpenInput = 101;

		private readonly int _tweenCloseInput = 199;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private StorageTab _storageTab;

		private int _storagePage;

		private int _storageTotalPage;

		private readonly int _pageNumber = 7;

		private ItemView _nowToggleItem;

		private int _inputDigit;

		private int _inputShowNumber;

		private bool _openInputUI;

		private bool inputPanelInit;

		private int _sellAmount;

		private Dictionary<int, int> _sellList = new Dictionary<int, int>();

		private ClientBackpackType _cbpt = ClientBackpackType.StorageNormal;

		private void Awake()
		{
			InitUiTweens();
			_storageTab = StorageTab.All;
		}

		private unsafe void Start()
		{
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
			EventDelegate.Add(_btnInputConfirm.onClick, InputConfirm);
			EventDelegate.Add(_uiRaritySellPurpleBtn.onClick, AddOrRemoveAllPrupleItem);
			EventDelegate.Add(_uiRaritySellBlueBtn.onClick, AddOrRemoveAllBlueItem);
			EventDelegate.Add(_uiRaritySellGreenBtn.onClick, AddOrRemoveAllGreenItem);
			EventDelegate.Add(_uiRaritySellWhiteBtn.onClick, AddOrRemoveAllWhiteItem);
			EventDelegate.Add(_uiSellBtn.onClick, AskSell);
			EventDelegate.Add(_uiClearBtn.onClick, new EventDelegate.Callback(() => RemoveAllItemFromSell()));
			_bgMask.GetComponent<UIEventListener>().onClick = ClickBg;
			EventDelegate.Add(_btnBuyStorageCapacity.onClick, SingletonBase<PlayerBackpack>.Instance.BuyStorageCapacity);
		}

		private void Update()
		{
			if (!inputPanelInit && _uiPanelInput.Event != null)
			{
				_uiPanelInput.Event.AddNotExistListener(1, OnInputChange);
				inputPanelInit = true;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(5, SellItemDone);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(2, SetStorageInfo);
			if (_uiPanelInput.Event != null)
			{
				_uiPanelInput.Event.AddNotExistListener(1, OnInputChange);
			}
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(5, SellItemDone);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(2, SetStorageInfo);
				if (_uiPanelInput.Event != null)
				{
					_uiPanelInput.Event.RemoveExistListener(1, OnInputChange);
				}
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
			ResetHint();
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

		public void Reset()
		{
			_storagePage = 1;
			_storageTotalPage = SingletonBase<PlayerBackpack>.Instance.StorageList.Count / _pageNumber + 1;
			ResetHint();
			SetStorage();
			_sellList = null;
			_sellList = new Dictionary<int, int>();
		}

		private void ResetHint()
		{
			_labelItemHint.text = string.Empty;
			_uiQuartzHint.Reset();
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

		internal void ToggleTab(StorageTab tab)
		{
			for (int i = 0; i < _btnStorageTabs.Length; i++)
			{
				if (!_btnStorageTabs[i])
				{
					continue;
				}
				UIToggle component = _btnStorageTabs[i].gameObject.GetComponent<UIToggle>();
				if ((bool)component)
				{
					if (i == (int)tab)
					{
						component.value = true;
						component.startsActive = true;
						ChangeStorageTab(tab);
					}
					else
					{
						component.value = false;
						component.startsActive = false;
					}
				}
			}
		}

		private StorageGroup? CurrentStorageGroup()
		{
			switch (_storageTab)
			{
			case StorageTab.Consume:
				return StorageGroup.Consume;
			case StorageTab.Food:
				return StorageGroup.Food;
			case StorageTab.Materials:
				return StorageGroup.Materials;
			case StorageTab.Weapon:
				return StorageGroup.Weapon;
			case StorageTab.Armor:
				return StorageGroup.Armor;
			case StorageTab.Accessories:
				return StorageGroup.Accessories;
			case StorageTab.MasterQuartz:
				return StorageGroup.MasterQuartz;
			case StorageTab.Quartz:
				return StorageGroup.Quartz;
			case StorageTab.StarStone:
				return StorageGroup.StarStone;
			default:
				return null;
			}
		}

		private List<ItemStruct> GetStorageList()
		{
			PlayerBackpack backpack = SingletonBase<PlayerBackpack>.Instance;
			StorageGroup? storageGroup = CurrentStorageGroup();
			List<ItemStruct> list = new List<ItemStruct>();
			if (storageGroup.HasValue)
			{
				list.AddRange(backpack.GetStorageList(storageGroup.Value));
			}
			else
			{
				list.AddRange(backpack.StorageList);
			}
			// 背包（ClientBackpackType.DungeonNormal）里的道具也一并列出，可以直接出售，
			// 不再要求先转到仓库；两袋槽位都是 base + 道具 id，而道具 id 可达 2 亿，
			// 槽位区间会重叠（背包 1,000,000+id 可能 >= 仓库 2,000,000），归属由服务端
			// 按“扣掉各自 base 后的候选道具是否实际持有且可卖”判定。
			List<ItemStruct> dungeonBackpackList = backpack.DungeonBackpackList;
			for (int i = 0; i < dungeonBackpackList.Count; i++)
			{
				ItemStruct itemStruct = dungeonBackpackList[i];
				if (itemStruct == null)
				{
					continue;
				}
				if (storageGroup.HasValue)
				{
					R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemStruct.Id);
					if (!row.IsAvailable() || row.StorageGroup != (int)storageGroup.Value)
					{
						continue;
					}
				}
				list.Add(itemStruct);
			}
			return list;
		}

		private ItemStruct GetSellItemBySlot(int slotId)
		{
			ItemStruct itemBySlotId = SingletonBase<PlayerBackpack>.Instance.GetItemBySlotId(_cbpt, slotId);
			if (itemBySlotId == null)
			{
				itemBySlotId = SingletonBase<PlayerBackpack>.Instance.GetItemBySlotId(ClientBackpackType.DungeonNormal, slotId);
			}
			return itemBySlotId;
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
					if (itemView == _nowToggleItem && _nowToggleItem.ItemStruct.UId != itemStruct.UId)
					{
						SetToggledItem(null);
					}
					int slotId = itemStruct.SlotId;
					if (_sellList.ContainsKey(slotId))
					{
						itemView.SetItem(itemStruct, 0, sell: true, _sellList[slotId]);
					}
					else
					{
						itemView.SetItem(itemStruct, 0, sell: true);
					}
					itemView.GetComponent<UIEventListener>().onHover = HoverItem;
					itemView.GetComponent<UIEventListener>().onClick = ItemOnClick;
					SetEnabled(itemView);
					itemView.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					itemView.gameObject.GetComponent<UIToggle>().value = false;
					if (itemView == _nowToggleItem)
					{
						SetToggledItem(null);
					}
					itemView.gameObject.SetGoActive(bActive: false);
				}
			}
			_labelPageStorage.text = _storagePage + "/" + _storageTotalPage;
			SetStorageInfo(null);
			setSellCheck();
			setRaritySellCheck();
		}

		private void SetStorageInfo(BackpackEvent e)
		{
			if (e != null)
			{
				ClientBackpackType cbp = (ClientBackpackType)(int)e.EventArgs;
				BackpackType backpackType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType(cbp);
				if (backpackType != BackpackType.Storage)
				{
					return;
				}
			}
			int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[2].quantity;
			int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[2].capacity;
			_labelStorageQuantity.text = quantity + "/" + capacity;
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

		private void OnBackpackChange(BackpackEvent evt)
		{
			SetStorage();
		}

		private void SetCostItemInfo()
		{
			UIGrid component = _sellItemCostGridGameObject.GetComponent<UIGrid>();
			_sellItemCostGridGameObject.transform.DestroyChildren();
			component.repositionNow = true;
			_itemPageObj.GetComponent<UIScrollView>().verticalScrollBar.value = 0f;
			if (_sellList == null)
			{
				return;
			}
			Dictionary<int, int>.Enumerator enumerator = _sellList.GetEnumerator();
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			while (enumerator.MoveNext())
			{
				ItemStruct itemBySlotId = GetSellItemBySlot(enumerator.Current.Key);
				if (itemBySlotId.Id > 0 && itemBySlotId.SellCost != 0)
				{
					list.Add(itemBySlotId.SellCost);
					list2.Add(enumerator.Current.Value);
				}
			}
			if (list.Count <= 0)
			{
				_itemPageObj.SetGoActive(bActive: false);
				return;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<int, int> costItems = SingletonBase<CostHandler>.Instance.GetCostItems(list[i]);
				foreach (KeyValuePair<int, int> item in costItems)
				{
					if (dictionary.ContainsKey(item.Key))
					{
						dictionary[item.Key] = dictionary[item.Key] + item.Value * list2[i];
					}
					else
					{
						dictionary.Add(item.Key, item.Value * list2[i]);
					}
				}
			}
			using (Dictionary<int, int>.Enumerator enumerator3 = dictionary.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					ItemStruct itemStruct = new ItemStruct();
					itemStruct.Id = enumerator3.Current.Key;
					itemStruct.Amount = enumerator3.Current.Value;
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_sellItemCostRes);
					component.AddChild(gameObject.transform);
					gameObject.transform.localScale = Vector3.one;
					ItemView component2 = gameObject.GetComponent<ItemView>();
					component.repositionNow = true;
					component2.SetItem(itemStruct, 0, sell: true);
				}
			}
			_itemPageObj.SetGoActive(bActive: true);
		}

		private void SetCostCurrencyInfo()
		{
			int num = 0;
			if (_sellList == null)
			{
				return;
			}
			Dictionary<int, int>.Enumerator enumerator = _sellList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ItemStruct itemBySlotId = GetSellItemBySlot(enumerator.Current.Key);
				if (itemBySlotId != null && itemBySlotId.Id > 0)
				{
					num += itemBySlotId.Sell * enumerator.Current.Value;
				}
			}
			if (num <= 0)
			{
				_currencyPageObj.SetGoActive(bActive: false);
				return;
			}
			_labelTotalPrice.text = num.ToString();
			_currencyPageObj.SetGoActive(bActive: true);
		}

		private void SetCostPage()
		{
			SetCostCurrencyInfo();
			SetCostItemInfo();
		}

		private void HoverItem(GameObject o, bool state)
		{
			ItemView component = o.GetComponent<ItemView>();
			if (component == _nowToggleItem)
			{
				return;
			}
			ResetHint();
			if (state)
			{
				ShowItem(component);
			}
			else
			{
				ShowItem(null);
			}
			if (o != null)
			{
				ItemView component2 = o.GetComponent<ItemView>();
				if (component2.ItemStruct.Class == 16)
				{
					ResetHint();
					component2.OnStarStoenHover(o, state);
				}
			}
		}

		private void ItemOnClick(GameObject o)
		{
			ItemView component = o.GetComponent<ItemView>();
			if (CanSell(component.ItemStruct))
			{
				SetToggledItem(component);
				OpenInput();
			}
		}

		private void SetEnabled(ItemView item)
		{
			if (!CanSell(item.ItemStruct))
			{
				item.gameObject.GetComponent<UIToggle>().enabled = false;
				item.gameObject.GetComponent<UIToggle>().Set(state: false);
				item.gameObject.GetComponent<UIButton>().enabled = false;
				item.SetColor(Color.gray);
			}
			else
			{
				item.gameObject.GetComponent<UIToggle>().enabled = true;
				item.gameObject.GetComponent<UIButton>().enabled = true;
				item.SetColor(Color.white);
			}
		}

		private void ShowItem(ItemView itemView)
		{
			_labelItemHint.text = string.Empty;
			_uiStarStoneDetail.gameObject.SetGoActive(bActive: false);
			ResetHint();
			if (itemView != null)
			{
				itemView.StarStoneMsg(state: false);
				if (OrbmentUtil.IsQuartz(itemView.ItemStruct.Id))
				{
					Quartz quartz = new Quartz(itemView.ItemStruct);
					_uiQuartzHint.Show(quartz);
				}
				else if (itemView.ItemStruct.Class == 16)
				{
					itemView.StarStoneMsg(state: true);
				}
				else
				{
					_labelItemHint.text = $"{itemView.ItemStruct.Note1}\n{itemView.ItemStruct.Note2}";
				}
				SetCostPage();
				setRaritySellCheck();
				setSellCheck();
			}
			else
			{
				_labelItemHint.text = RTDesignUtil.TextForm.GetRow(7601).Text;
			}
		}

		private void SetToggledItem(ItemView itemView)
		{
			if (itemView == null)
			{
				if (_nowToggleItem != null)
				{
					_nowToggleItem.GetComponent<UIToggle>().Set(state: false);
					_nowToggleItem = null;
				}
				ShowItem(null);
			}
			else
			{
				_nowToggleItem = itemView;
				ShowItem(itemView);
			}
		}

		private void OpenInput()
		{
			_uiPanelInput.Reset();
			if (_nowToggleItem.ItemStruct.Amount <= 999)
			{
				_uiPanelInput.MaxNumber = _nowToggleItem.ItemStruct.Amount;
			}
			else
			{
				_uiPanelInput.MaxNumber = 999;
			}
			if (_uiPanelInput.MaxNumber == 1)
			{
				if (_sellList.ContainsKey(_nowToggleItem.ItemStruct.SlotId))
				{
					_uiPanelInput.InputShowNumber = 0;
				}
				else
				{
					_uiPanelInput.InputShowNumber = 1;
				}
				InputConfirm();
				return;
			}
			if (_uiTweens.ContainsKey(_tweenOpenInput))
			{
				_uiTweens[_tweenOpenInput].Play(forward: true);
			}
			int slotId = _nowToggleItem.ItemStruct.SlotId;
			if (_sellList.ContainsKey(slotId))
			{
				_uiPanelInput.SetDefaultValue(_sellList[slotId]);
			}
			else
			{
				_uiPanelInput.SetDefaultValue(1);
			}
			_openInputUI = true;
		}

		private void CloseInput()
		{
			_uiPanelInput.Reset();
			if (_uiTweens.ContainsKey(_tweenCloseInput))
			{
				_uiTweens[_tweenCloseInput].Play(forward: true);
			}
			_openInputUI = false;
		}

		private void InputConfirm()
		{
			_sellAmount = _uiPanelInput.InputShowNumber;
			ItemStruct itemStruct = _nowToggleItem.ItemStruct;
			int num = _sellAmount * itemStruct.Sell;
			int slotId = itemStruct.SlotId;
			if (_sellAmount <= 0)
			{
				if (_sellList.ContainsKey(slotId))
				{
					_sellList.Remove(slotId);
				}
				SetCostPage();
				if (_uiPanelInput.MaxNumber != 1)
				{
					CloseInput();
				}
				SetStorage();
			}
			else if (!SingletonBase<PlayerCurrency>.Instance.CanDeposit(CurrencyType.Mira, num))
			{
				BR.GSceneMgr.ShowConfirmMsg(1150, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				if (_uiPanelInput.MaxNumber != 1)
				{
					CloseInput();
				}
				Log.Debug("currency overflow!");
			}
			else
			{
				if (_sellList.ContainsKey(slotId))
				{
					_sellList[slotId] = _sellAmount;
				}
				else
				{
					_sellList.Add(slotId, _sellAmount);
				}
				SetCostPage();
				if (_uiPanelInput.MaxNumber != 1)
				{
					CloseInput();
				}
				SetStorage();
			}
		}

		private void setSellCheck()
		{
			for (int i = 0; i < _storageItem.Length; i++)
			{
				if (_storageItem[i].ItemStruct != null)
				{
					_storageItem[i].SellCheck.SetGoActive(_sellList.ContainsKey(_storageItem[i].ItemStruct.SlotId));
				}
			}
			_uiSellBtn.isEnabled = _sellList.Count > 0;
			_uiClearBtn.isEnabled = _sellList.Count > 0;
		}

		private void setRaritySellCheck()
		{
			List<ItemStruct> storageList = GetStorageList();
			bool[] array = new bool[4];
			for (int i = 0; i < storageList.Count; i++)
			{
				ItemStruct itemStruct = storageList[i];
				if (CanSell(itemStruct) && itemStruct.Rarity <= array.Length)
				{
					array[itemStruct.Rarity - 1] = true;
				}
				int num = 0;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j])
					{
						num++;
					}
				}
				if (num >= array.Length)
				{
					break;
				}
			}
			_uiRaritySellPurpleBtn.isEnabled = array[3];
			_uiRaritySellBlueBtn.isEnabled = array[2];
			_uiRaritySellGreenBtn.isEnabled = array[1];
			_uiRaritySellWhiteBtn.isEnabled = array[0];
			bool[] array2 = new bool[4] { true, true, true, true };
			for (int k = 0; k < storageList.Count; k++)
			{
				ItemStruct itemStruct2 = storageList[k];
				int slotId = itemStruct2.SlotId;
				if (((!_sellList.ContainsKey(slotId) && CanSell(itemStruct2)) || (_sellList.ContainsKey(slotId) && itemStruct2.Amount != _sellList[slotId])) && itemStruct2.Rarity <= array2.Length)
				{
					array2[itemStruct2.Rarity - 1] = false;
				}
				int num2 = 0;
				for (int l = 0; l < array2.Length; l++)
				{
					if (!array2[l])
					{
						num2++;
					}
				}
				if (num2 >= array2.Length)
				{
					break;
				}
			}
			_uiRaritySellPurpleCheck.SetGoActive(array2[3] && _uiRaritySellPurpleBtn.isEnabled);
			_uiRaritySellBlueCheck.SetGoActive(array2[2] && _uiRaritySellBlueBtn.isEnabled);
			_uiRaritySellGreenCheck.SetGoActive(array2[1] && _uiRaritySellGreenBtn.isEnabled);
			_uiRaritySellWhiteCheck.SetGoActive(array2[0] && _uiRaritySellWhiteBtn.isEnabled);
		}

		private void AskSell()
		{
			int num = 0;
			if (_sellList == null)
			{
				return;
			}
			Dictionary<int, int>.Enumerator enumerator = _sellList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ItemStruct itemBySlotId = GetSellItemBySlot(enumerator.Current.Key);
				if (itemBySlotId.Id > 0)
				{
					num += itemBySlotId.Sell * enumerator.Current.Value;
				}
			}
			string[] args = new string[1] { num.ToString() };
			BR.GSceneMgr.ShowConfirmCacelMsg(200008426, ConfirmSell, null, UnitSettingOption.TextFormatParam(args));
		}

		private void ConfirmSell(UnitSettingOption[] unitSettingOption = null)
		{
			BackpackType bpType = SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType(_cbpt);
			SingletonBase<PlayerBackpack>.Instance.SendSellReq(bpType, _sellList);
			ShowItem(null);
		}

		private void SellItemDone(BackpackEvent evt)
		{
			RemoveAllItemFromSell();
			ShowItem(null);
		}

		private void OnInputChange(UIPanelInputEvent evt)
		{
			if (!(_nowToggleItem == null) && _nowToggleItem.ItemStruct != null)
			{
				SetCostPage();
			}
		}

		private void ClickBg(GameObject o)
		{
			CloseInput();
			SetToggledItem(null);
		}

		private bool CanSell(ItemStruct item)
		{
			if (item == null)
			{
				return false;
			}
			if (item.Class == 1)
			{
				return false;
			}
			if (item.Sell == 0 && item.SellCost == 0)
			{
				return false;
			}
			return true;
		}

		private void AddOrRemoveAllPrupleItem()
		{
			if (_uiRaritySellPurpleCheck.activeInHierarchy)
			{
				RemoveAllItemFromSell(4);
			}
			else
			{
				AddAllItemToSell(4);
			}
		}

		private void AddOrRemoveAllBlueItem()
		{
			if (_uiRaritySellBlueCheck.activeInHierarchy)
			{
				RemoveAllItemFromSell(3);
			}
			else
			{
				AddAllItemToSell(3);
			}
		}

		private void AddOrRemoveAllGreenItem()
		{
			if (_uiRaritySellGreenCheck.activeInHierarchy)
			{
				RemoveAllItemFromSell(2);
			}
			else
			{
				AddAllItemToSell(2);
			}
		}

		private void AddOrRemoveAllWhiteItem()
		{
			if (_uiRaritySellWhiteCheck.activeInHierarchy)
			{
				RemoveAllItemFromSell(1);
			}
			else
			{
				AddAllItemToSell(1);
			}
		}

		private void AddAllItemToSell(int rarity = 0)
		{
			List<ItemStruct> storageList = GetStorageList();
			for (int i = 0; i < storageList.Count; i++)
			{
				ItemStruct itemStruct = storageList[i];
				if ((itemStruct.Rarity == rarity || rarity == 0) && CanSell(itemStruct))
				{
					int slotId = itemStruct.SlotId;
					int amount = itemStruct.Amount;
					if (_sellList.ContainsKey(slotId))
					{
						_sellList[slotId] = amount;
					}
					else
					{
						_sellList.Add(itemStruct.SlotId, amount);
					}
				}
			}
			SetCostPage();
			SetStorage();
		}

		private void RemoveAllItemFromSell(int rarity = 0)
		{
			if (rarity == 0)
			{
				_sellList.Clear();
			}
			else
			{
				Dictionary<int, int>.Enumerator enumerator = _sellList.GetEnumerator();
				List<int> list = new List<int>();
				while (enumerator.MoveNext())
				{
					ItemStruct itemBySlotId = GetSellItemBySlot(enumerator.Current.Key);
					if ((itemBySlotId.Rarity == rarity || rarity == 0) && CanSell(itemBySlotId))
					{
						list.Add(enumerator.Current.Key);
					}
				}
				for (int i = 0; i < list.Count; i++)
				{
					_sellList.Remove(list[i]);
				}
			}
			SetCostPage();
			SetStorage();
		}
	}
}
