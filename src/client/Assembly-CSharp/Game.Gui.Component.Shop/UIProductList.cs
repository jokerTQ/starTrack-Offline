#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Currency;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Currency;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Panel.StarStone;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Orbment;
using Game.Player.Shop;
using Game.Player.StarStone;
using Game.Shop;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UIProductList : MonoBehaviour
	{
		private const int ITEM_TOGGLE_GROUP = 5;

		private const int PAGE_ITEM_TABS = 4;

		private const int c_tween_open_input = 901;

		private const int c_tween_close_input = 999;

		[SerializeField]
		private UIProduct _defaultItem;

		[SerializeField]
		private UICurrencyCost _uiCurrencyCost;

		[SerializeField]
		private UIItemCost _uiItemCost;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UILabel _ownNumber;

		[SerializeField]
		private UILabel _eqNumber;

		[SerializeField]
		private UILabel _itemHint;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		[SerializeField]
		private UIPanelInput _uiPanelInput;

		[SerializeField]
		private UIButton _btnInputConfirm;

		[SerializeField]
		private UIToggle[] _toggleItemTabs;

		[SerializeField]
		private UILabel[] _lbItemTabs;

		[SerializeField]
		private UIButton _btnTabsPrevious;

		[SerializeField]
		private UIButton _btnTabsNext;

		[SerializeField]
		private UIButton _btnBuy;

		[SerializeField]
		private UIButton _btnBack;

		[SerializeField]
		private UIStarStoneDetail _uiStarStoneDetail;

		private StarStoneData _stoneDataTemp = new StarStoneData();

		private List<UIProduct> _productList;

		private UIProduct _nowToggleProduct;

		private Dictionary<int, int> _productPackage;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private int _shopId;

		private List<ShopItemType> _itemTabs;

		private ShopItemType _nowItemTab;

		private int _nowPage;

		private int _maxPage;

		private ShopType _shopType = ShopType.BuyByCurrency;

		private StoreType _storeType = StoreType.Currency;

		public Dictionary<int, int> ProductPackage => _productPackage;

		private void Awake()
		{
			DoInit();
		}

		private void Start()
		{
			EventDelegate.Add(_btnInputConfirm.onClick, InputConfirm);
			EventDelegate.Add(_btnTabsPrevious.onClick, PreviousItemTabPage);
			EventDelegate.Add(_btnTabsNext.onClick, NextItemTabPage);
			EventDelegate.Add(_btnBuy.onClick, Buy);
			if (_btnBack != null)
			{
				EventDelegate.Add(_btnBack.onClick, Back);
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(2, OnBuyFinish);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(2, OnBuyFinish);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
			}
		}

		private void OnDestroy()
		{
			if (_productList != null && _productList.Count > 0)
			{
				_productList.Clear();
			}
			_productList = null;
			_nowToggleProduct = null;
			_productPackage = null;
			if (_uiTweens != null && _uiTweens.Count > 0)
			{
				_uiTweens.Clear();
			}
			_uiTweens = null;
			_itemTabs = null;
		}

		public void SetShopType(ShopType shopType)
		{
			_shopType = shopType;
		}

		public void OpenProductList(int shopId, StoreType StoreType, ShopItemType itemType)
		{
			_shopId = shopId;
			_storeType = StoreType;
			_nowItemTab = itemType;
			ShowProducts(shopId, itemType);
			InitItemTab();
			ResetCost();
			ResetHint();
		}

		private void DoInit()
		{
			InitUiTweens();
			InitProductList();
			InitItemTabs();
			if (_uiQuartzHint != null)
			{
				_uiQuartzHint.Reset();
			}
		}

		private void InitItemTab()
		{
			if (_itemTabs == null)
			{
				_itemTabs = new List<ShopItemType>();
			}
			_itemTabs.Clear();
			_itemTabs.Add(ShopItemType.All);
			Dictionary<int, int> dictionary = RTDesignUtil.ShopForm.ItemTypes[_shopId];
			if (dictionary == null)
			{
				return;
			}
			if (dictionary.Count > 1)
			{
				using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						_itemTabs.Add((ShopItemType)enumerator.Current.Key);
					}
				}
			}
			_maxPage = _itemTabs.Count / 4;
			for (int i = 0; i < _toggleItemTabs.Length; i++)
			{
				UIToggle uIToggle = _toggleItemTabs[i];
				EventDelegate.Add(uIToggle.onChange, ItemTabOnChange);
			}
			SetItemTabs(_nowPage);
		}

		public void ResetCost()
		{
			_uiCurrencyCost.SetStoreType(_storeType);
			ResetProductPackage();
			ResetBuyProductAmount();
			if ((bool)_uiCurrencyCost)
			{
				_uiCurrencyCost.Reset();
			}
			if ((bool)_uiItemCost)
			{
				_uiItemCost.Reset();
			}
		}

		public int GetProductAmount(int id)
		{
			for (int i = 0; i < _productList.Count; i++)
			{
				if (_productList[i].ProductData.Id == id)
				{
					return _productList[i].ProductData.Amount;
				}
			}
			return 0;
		}

		public void SetProductAmount(int id, int amount)
		{
			for (int i = 0; i < _productList.Count; i++)
			{
				if (_productList[i].ProductData.Id == id)
				{
					_productList[i].ProductData.Amount = amount;
					_productList[i].CheckSoldOut();
					break;
				}
			}
		}

		public void ClosetHint()
		{
			if (_itemHint != null)
			{
				_itemHint.text = string.Empty;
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

		private void InitItemTabs()
		{
			_nowPage = 0;
			_maxPage = 0;
		}

		private void InitProductList()
		{
			_productList = new List<UIProduct>();
			_productList.Add(_defaultItem);
			_productPackage = new Dictionary<int, int>();
			_nowToggleProduct = null;
			_ownNumber.text = "0";
			_eqNumber.text = "0";
		}

		private void ResetProductPackage()
		{
			_productPackage.Clear();
			CheckCanBuy();
		}

		private void SetProductPackage(int id, int amount)
		{
			if (amount == 0)
			{
				if (_productPackage.ContainsKey(id))
				{
					_productPackage.Remove(id);
				}
				return;
			}
			if (_shopType == ShopType.BuyByItem)
			{
				_productPackage.Clear();
			}
			_productPackage[id] = amount;
		}

		private void SetBuyProductAmount(int id, int amount)
		{
			if (_shopType == ShopType.BuyByItem && amount > 0)
			{
				ResetBuyProductAmount();
			}
			for (int i = 0; i < _productList.Count; i++)
			{
				if (_productList[i].ProductData.Id == id)
				{
					_productList[i].SetUIAmount(amount);
					break;
				}
			}
		}

		private void ResetBuyProductAmount()
		{
			InitSelectItem();
			CloseInput();
			for (int i = 0; i < _productList.Count; i++)
			{
				_productList[i].SetUIAmount(0);
			}
		}

		private void ShowProducts(int shopId, ShopItemType itemType)
		{
			if (_productList == null)
			{
				DoInit();
			}
			List<ProductData> productList = SingletonBase<PlayerShop>.Instance.GetProductList(shopId, ProductType.Normal, itemType);
			int count = productList.Count;
			if (_productList.Count > count)
			{
				for (int i = count; i < _productList.Count; i++)
				{
					if (i != 0)
					{
						UnityEngine.Object.Destroy(_productList[i].gameObject);
						_productList[i] = null;
					}
				}
				int count2 = _productList.Count - count;
				if (_productList.Count > 1)
				{
					if (count == 0)
					{
						_productList.RemoveRange(1, count2);
					}
					else
					{
						_productList.RemoveRange(count, count2);
					}
				}
			}
			if (count <= 0)
			{
				_productList[0].gameObject.SetGoActive(bActive: false);
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					if (productList[j] != null)
					{
						if (j > 0 && _productList.Count < j + 1)
						{
							UIProduct uIProduct = (UIProduct)UnityEngine.Object.Instantiate(_defaultItem);
							uIProduct.name = _defaultItem.name + "_" + j;
							uIProduct.transform.parent = _grid.transform;
							uIProduct.transform.localScale = new Vector3(1f, 1f, 1f);
							_productList.Add(uIProduct);
						}
						_productList[j].GetComponent<UIEventListener>().onClick = ProductOnClick;
						_productList[j].SetProduct(productList[j]);
						_productList[j].gameObject.SetGoActive(bActive: true);
						_productList[j].gameObject.GetComponent<UIToggle>().value = false;
					}
				}
			}
			_grid.Reposition();
			_scrollView.ResetPosition();
			_scrollView.gameObject.SetGoActive(bActive: true);
		}

		private void ProductOnClick(GameObject o)
		{
			SelectItem(o);
			_nowToggleProduct = o.GetComponent<UIProduct>();
			if (!_nowToggleProduct.CheckSoldOut())
			{
				OpenInput();
			}
		}

		private void OpenInput()
		{
			int id = _nowToggleProduct.ProductData.Id;
			_uiPanelInput.Reset();
			int num = _nowToggleProduct.ProductData.Amount;
			if (num == -1 || num >= 999)
			{
				num = 999;
			}
			_uiPanelInput.MaxNumber = num;
			if (_uiTweens.ContainsKey(901))
			{
				_uiTweens[901].Play(forward: true);
			}
			if (_productPackage.ContainsKey(id))
			{
				_uiPanelInput.SetDefaultValue(_productPackage[id]);
			}
			else
			{
				_uiPanelInput.SetDefaultValue(1);
			}
		}

		private void CloseInput()
		{
			_uiPanelInput.Reset();
			if (_uiTweens.ContainsKey(999))
			{
				_uiTweens[999].Play(forward: true);
			}
		}

		private void InputConfirm()
		{
			int inputShowNumber = _uiPanelInput.InputShowNumber;
			SetProductPackage(_nowToggleProduct.ProductData.Id, inputShowNumber);
			SetBuyProductAmount(_nowToggleProduct.ProductData.Id, inputShowNumber);
			SetCostInfo();
			CloseInput();
		}

		private void SelectItem(GameObject o)
		{
			if (_uiQuartzHint != null)
			{
				_uiQuartzHint.Reset();
			}
			int itemId = o.GetComponent<UIProduct>().ProductData.ItemId;
			if (itemId != 0)
			{
				switch (o.GetComponent<UIProduct>().ProductData.ItemObjType)
				{
				case 0:
				case 2:
					if (OrbmentUtil.IsQuartz(itemId))
					{
						Quartz quartz = new Quartz(itemId);
						if (quartz != null)
						{
							if (_itemHint != null)
							{
								_itemHint.text = string.Empty;
							}
							if (_uiQuartzHint != null)
							{
								_uiQuartzHint.Show(quartz);
							}
						}
					}
					else
					{
						ItemStruct itemStruct = new ItemStruct(RTDesignUtil.ItemForm.GetRow(itemId).Id);
						string note = itemStruct.Note1;
						string note2 = itemStruct.Note2;
						if (_itemHint != null)
						{
							_itemHint.text = $"{note}\n{note2}";
						}
					}
					SetOwnItem(itemId);
					break;
				case 3:
					if (itemId <= 100)
					{
						R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(itemId);
						R_DesignRoleModelInfoRow row2 = RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo);
						_itemHint.text = CommonUtil.GetText(row2.Comment);
					}
					else
					{
						_itemHint.text = string.Empty;
					}
					SetOwnItem(-2);
					break;
				default:
					_itemHint.text = string.Empty;
					SetOwnItem(-2);
					break;
				}
			}
			else
			{
				ResetHint();
				SetOwnItem();
			}
			if ((bool)_uiItemCost && !HasBuyProduct())
			{
				int id = o.GetComponent<UIProduct>().ProductData.Id;
				SetHoverCostInfo(id);
			}
			if (_itemHint != null)
			{
				_itemHint.gameObject.SetActive(value: true);
			}
		}

		private void InitSelectItem()
		{
			if (_uiQuartzHint != null)
			{
				_uiQuartzHint.Reset();
			}
			if (_uiPanelInput.transform.localScale != Vector3.one)
			{
				ResetHint();
				if (_nowToggleProduct != null && _nowToggleProduct.GetComponent<UIToggle>().value)
				{
					int ownItem = 0;
					switch (_nowToggleProduct.ProductData.ItemObjType)
					{
					case 1:
					case 3:
						ownItem = -2;
						break;
					case 0:
					case 2:
						ownItem = _nowToggleProduct.ProductData.ItemId;
						break;
					}
					SetOwnItem(ownItem);
				}
				else
				{
					SetOwnItem();
				}
				if ((bool)_uiItemCost)
				{
					SetCostInfo();
				}
			}
			if (_itemHint != null)
			{
				_itemHint.gameObject.SetActive(value: true);
			}
		}

		private void ResetHint()
		{
			if (_shopId != 0 && _itemHint != null)
			{
				_itemHint.text = RTDesignUtil.StoreForm.GetRow(_shopId).Text;
			}
			if (_uiQuartzHint != null)
			{
				_uiQuartzHint.Reset();
			}
		}

		private void SetOwnItem(int itemId = -1)
		{
			if (itemId == -2)
			{
				_ownNumber.text = "--";
				_eqNumber.text = "--";
			}
			if (itemId == -1)
			{
				_ownNumber.text = "0";
				_eqNumber.text = "0";
			}
			else
			{
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemId);
				int itemEqCount = SingletonBase<PlayerBackpack>.Instance.GetItemEqCount(itemId);
				_ownNumber.text = itemCount.ToString();
				_eqNumber.text = itemEqCount.ToString();
			}
			_ownNumber.gameObject.SetGoActive(bActive: true);
			_eqNumber.gameObject.SetGoActive(bActive: true);
		}

		private void SetCostInfo()
		{
			SepithData sepithData = new SepithData();
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 1f;
			if ((bool)_uiItemCost)
			{
				_uiItemCost.Reset();
			}
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					int cost = RTDesignUtil.ShopForm.GetRow(key).Cost;
					R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(cost);
					SepithData data = new SepithData(row);
					num4 = (float)value * RTDesignUtil.ShopForm.GetRow(key).Proportion;
					sepithData.AddSepithData(data, num4);
					num += (float)SingletonBase<CostHandler>.Instance.GetCostCurrency(cost, CurrencyType.Mira) * num4;
					num3 += (float)SingletonBase<CostHandler>.Instance.GetCostCurrency(cost, CurrencyType.GuildPoints) * num4;
					num2 += (float)SingletonBase<CostHandler>.Instance.GetCostCurrency(cost, CurrencyType.Cash) * num4;
					if ((bool)_uiItemCost)
					{
						_uiItemCost.SetCostInfo(cost, num4);
					}
				}
			}
			if ((bool)_uiCurrencyCost)
			{
				_uiCurrencyCost.SetCostSepithInfo(sepithData);
				if (num != 0f)
				{
					_uiCurrencyCost.SetCostInfo(Convert.ToInt32(num));
				}
				else if (num3 != 0f)
				{
					_uiCurrencyCost.SetGpCostInfo(Convert.ToInt32(num3));
				}
				_uiCurrencyCost.SetBcCostInfo(Convert.ToInt32(num2));
			}
			CheckCanBuy();
		}

		private void ItemTabOnChange()
		{
			int num = 0;
			if (!UIToggle.current.value || UIToggle.current.group != 1)
			{
				return;
			}
			for (int i = 0; i < _toggleItemTabs.Length; i++)
			{
				if (UIToggle.current == _toggleItemTabs[i])
				{
					num = _nowPage * 4 + i;
					if (num >= 10)
					{
						break;
					}
					_nowItemTab = _itemTabs[num];
					ShowProducts(_shopId, _nowItemTab);
					ResetCost();
				}
			}
		}

		private void PreviousItemTabPage()
		{
			if (_nowPage > 0)
			{
				_nowPage--;
				SetItemTabs(_nowPage);
			}
		}

		private void NextItemTabPage()
		{
			if (_nowPage < _maxPage)
			{
				_nowPage++;
				SetItemTabs(_nowPage);
			}
		}

		private void SetItemTabs(int page)
		{
			int num = 0;
			bool flag = false;
			for (int i = 0; i < 4; i++)
			{
				num = page * 4 + i;
				if (num < _itemTabs.Count)
				{
					_toggleItemTabs[i].gameObject.SetGoActive(bActive: true);
					if (_itemTabs[num] == _nowItemTab)
					{
						_toggleItemTabs[i].value = true;
						flag = true;
					}
					_lbItemTabs[i].text = GetItemTabString(_itemTabs[num]);
				}
				else
				{
					_toggleItemTabs[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (!flag)
			{
				_toggleItemTabs[4].value = true;
			}
		}

		private string GetItemTabString(ShopItemType itemType)
		{
			switch (itemType)
			{
			case ShopItemType.All:
				return RTDesignUtil.TextForm.GetRow(1029).Text;
			case ShopItemType.Item:
				return RTDesignUtil.TextForm.GetRow(1030).Text;
			case ShopItemType.Accessory:
				return RTDesignUtil.TextForm.GetRow(1031).Text;
			case ShopItemType.MAxterQuartz:
				return RTDesignUtil.TextForm.GetRow(1032).Text;
			case ShopItemType.Quartz:
				return RTDesignUtil.TextForm.GetRow(1033).Text;
			case ShopItemType.Materials:
				return RTDesignUtil.TextForm.GetRow(1034).Text;
			case ShopItemType.FoodIngredients:
				return RTDesignUtil.TextForm.GetRow(1035).Text;
			case ShopItemType.Others:
				return RTDesignUtil.TextForm.GetRow(1036).Text;
			case ShopItemType.Powder:
				return RTDesignUtil.TextForm.GetRow(1063).Text;
			case ShopItemType.Act:
				return RTDesignUtil.TextForm.GetRow(1064).Text;
			default:
				return RTDesignUtil.TextForm.GetRow(1029).Text;
			}
		}

		private void Buy()
		{
			if (_productPackage.Count == 0)
			{
				Log.Debug("buy nothing!");
			}
			else if (!IsCurrencyEnough())
			{
				Log.Debug("not enough currenct!");
			}
			else if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				if (IsStorageOverflowAfterBuy())
				{
					int contentID = 80;
					BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else if (_uiCurrencyCost != null && _uiCurrencyCost.GetBcCost() > 0)
				{
					int contentID2 = 2000106;
					BR.GSceneMgr.ShowConfirmCacelMsg(contentID2, ConfirmBuy, null);
				}
				else
				{
					ConfirmBuy(null);
				}
			}
		}

		private void ConfirmBuy(UnitSettingOption[] options)
		{
			List<uint> list = new List<uint>();
			List<string> list2 = new List<string>();
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Key > 0 && enumerator.Current.Value > 0)
					{
						list.Add((uint)enumerator.Current.Key);
						list2.Add(enumerator.Current.Value.ToString());
					}
				}
			}
			if (list.Count == 0)
			{
				Log.Debug("buy zero");
			}
			else
			{
				SingletonBase<PlayerShop>.Instance.SendBuyItemCmd(list, list2, 0f);
			}
		}

		private bool IsEnough()
		{
			if (_shopType == ShopType.BuyByCurrency)
			{
				return IsCurrencyEnough();
			}
			if (_shopType == ShopType.BuyByItem)
			{
				return IsItemEnough();
			}
			return false;
		}

		private bool IsCurrencyEnough()
		{
			if (!IsCurrencyEnough(CurrencyType.Mira))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.Cash))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithEarth))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithWater))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithFire))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithWind))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithTime))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithSpace))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.SepithMirage))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.GuildPoints))
			{
				return false;
			}
			if (!IsCurrencyEnough(CurrencyType.ColosseumPoints))
			{
				return false;
			}
			return true;
		}

		private bool IsCurrencyEnough(CurrencyType currType)
		{
			int amount = 0;
			switch (currType)
			{
			case CurrencyType.Cash:
				if ((bool)_uiCurrencyCost)
				{
					amount = _uiCurrencyCost.GetBcCost();
				}
				break;
			case CurrencyType.Mira:
				if ((bool)_uiCurrencyCost)
				{
					amount = _uiCurrencyCost.GetCost();
				}
				break;
			case CurrencyType.SepithEarth:
			case CurrencyType.SepithWater:
			case CurrencyType.SepithFire:
			case CurrencyType.SepithWind:
			case CurrencyType.SepithTime:
			case CurrencyType.SepithSpace:
			case CurrencyType.SepithMirage:
				if ((bool)_uiCurrencyCost)
				{
					amount = _uiCurrencyCost.GetSepithCost(currType);
				}
				break;
			case CurrencyType.GuildPoints:
				if ((bool)_uiCurrencyCost)
				{
					amount = _uiCurrencyCost.GetGpCost();
				}
				break;
			case CurrencyType.ColosseumPoints:
				if ((bool)_uiCurrencyCost)
				{
					amount = _uiCurrencyCost.GetCpCost();
				}
				break;
			default:
				return false;
			}
			return IsCurrencyEnough(currType, amount);
		}

		private bool IsCurrencyEnough(CurrencyType currType, int amount)
		{
			return (int)SingletonBase<PlayerCurrency>.Instance.Balance(currType) >= amount;
		}

		private bool IsItemEnough()
		{
			if (_uiItemCost == null)
			{
				return false;
			}
			return _uiItemCost.IsItemEnough();
		}

		private void OnBuyFinish(ShopEvent evt)
		{
			ShopRpcBuyItemEventArgs shopRpcBuyItemEventArgs = (ShopRpcBuyItemEventArgs)evt.EventArgs;
			List<int> ids = shopRpcBuyItemEventArgs.Ids;
			List<int> amounts = shopRpcBuyItemEventArgs.Amounts;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < ids.Count; i++)
			{
				num = GetProductAmount(ids[i]);
				if (num >= 0)
				{
					num2 = num - amounts[i];
					if (num2 < 0)
					{
						num2 = 0;
					}
					SetProductAmount(ids[i], num2);
				}
			}
			ResetProductPackage();
			ResetBuyProductAmount();
			if ((bool)_uiCurrencyCost)
			{
				_uiCurrencyCost.Reset();
			}
		}

		private void CheckCanBuy()
		{
			if (_productPackage.Count == 0)
			{
				_btnBuy.isEnabled = false;
			}
			else if (!IsEnough())
			{
				_btnBuy.isEnabled = false;
			}
			else
			{
				_btnBuy.isEnabled = true;
			}
		}

		private bool IsStorageOverflowAfterBuy()
		{
			BackpackInfo backpackInfo = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[2];
			if (backpackInfo == null)
			{
				return false;
			}
			int quantity = backpackInfo.quantity;
			int capacity = backpackInfo.capacity;
			int num = 0;
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					R_DesignShopRow row = RTDesignUtil.ShopForm.GetRow(key);
					if (!row.IsAvailable())
					{
						return false;
					}
					value *= row.ItemCount;
					int itemId = row.ItemId;
					switch (row.ItemObjType)
					{
					case 2:
					{
						int storageStack = RTDesignUtil.ItemForm.GetRow(itemId).StorageStack;
						if (value > 0)
						{
							num += (value - 1) / storageStack + 1;
						}
						break;
					}
					case 1:
						return !SingletonBase<PlayerCurrency>.Instance.CanDeposit((CurrencyType)itemId, value);
					case 3:
						return false;
					}
				}
			}
			return quantity + num > capacity;
		}

		private void OnBalanceChange(CurrencyEvent evt)
		{
			CheckCanBuy();
		}

		private bool HasBuyProduct()
		{
			foreach (KeyValuePair<int, int> item in _productPackage)
			{
				if (item.Value > 0)
				{
					return true;
				}
			}
			return false;
		}

		private void SetHoverCostInfo(int pId)
		{
			if ((bool)_uiItemCost)
			{
				R_DesignShopRow row = RTDesignUtil.ShopForm.GetRow(pId);
				float proportion = row.Proportion;
				int cost = row.Cost;
				_uiItemCost.Reset();
				_uiItemCost.SetCostInfo(cost, proportion);
			}
		}

		private int GetItemIdByProductId(int pId)
		{
			R_DesignShopRow row = RTDesignUtil.ShopForm.GetRow(pId);
			if (!row.IsAvailable())
			{
				return 0;
			}
			return row.ItemId;
		}

		private void Back()
		{
			ResetHint();
		}
	}
}
