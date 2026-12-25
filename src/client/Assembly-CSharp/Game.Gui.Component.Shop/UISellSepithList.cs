#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Currency;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Currency;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Shop;
using Game.Shop;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UISellSepithList : MonoBehaviour
	{
		[SerializeField]
		private UISellSepith[] _uiSepith;

		[SerializeField]
		private UILabel _itemHint;

		[SerializeField]
		private UIPanelInput _uiPanelInput;

		[SerializeField]
		private UIButton _btnInputConfirm;

		[SerializeField]
		private UIButton _btnExchange;

		[SerializeField]
		private UICurrencyCost _uiCurrencyCost;

		[SerializeField]
		private UILabel _totalMira;

		private Dictionary<int, SellSepithInfo> _sellSepithInfo = new Dictionary<int, SellSepithInfo>();

		private SellSepithInfo _nowSellSepithInfo;

		private Dictionary<int, int> _productPackage;

		private readonly int _tweenOpenInput = 101;

		private readonly int _tweenCloseInput = 199;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private int _shopId;

		private long _totalMiraCost;

		public Dictionary<int, int> ProductPackage => _productPackage;

		private void Awake()
		{
			InitUiTweens();
			Init();
		}

		private void Start()
		{
			EventDelegate.Add(_btnInputConfirm.onClick, InputConfirm);
			EventDelegate.Add(_btnExchange.onClick, SellSepith);
			for (int i = 0; i < _uiSepith.Length; i++)
			{
				_uiSepith[i].GetComponent<UIEventListener>().onClick = SepithOnClick;
			}
		}

		private void OnEnable()
		{
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(4, OnSellSepithFinish);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(4, OnSellSepithFinish);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
			}
		}

		public void OpenSellSepithList(int shopId)
		{
			_shopId = shopId;
			SetSepiths(_shopId);
			ResetCost();
			ResetHint();
		}

		public void ResetCost()
		{
			ResetProductPackage();
			ResetSellSepithAmount();
			if (_productPackage != null)
			{
				_uiCurrencyCost.Reset();
			}
			else
			{
				_uiCurrencyCost.OnBalanceChange(null);
			}
			SetSepithCost();
		}

		public void CloseHint()
		{
			_itemHint.text = string.Empty;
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

		private void Init()
		{
			_productPackage = new Dictionary<int, int>();
			_totalMira.text = _totalMiraCost.ToString();
			_uiCurrencyCost.ChangeColor = false;
			_uiCurrencyCost.DefaultColor = new Color(0f, 1f, 0.6f, 1f);
		}

		private void ResetProductPackage()
		{
			if (_productPackage != null)
			{
				_productPackage.Clear();
				CheckCanSellSepith();
			}
		}

		private void SetProductPackage(int id, int amount)
		{
			if (amount == 0)
			{
				if (_productPackage.ContainsKey(id))
				{
					_productPackage.Remove(id);
				}
			}
			else
			{
				_productPackage[id] = amount;
			}
		}

		private void SetSellSepithAmount(int id, int amount)
		{
			if (_sellSepithInfo.ContainsKey(id))
			{
				_sellSepithInfo[id].sell = amount;
				float proportion = RTDesignUtil.ShopForm.GetRow(id).Proportion;
				int cost = RTDesignUtil.ShopForm.GetRow(id).Cost;
				_sellSepithInfo[id].mira = (int)((float)SingletonBase<CostHandler>.Instance.GetCostCurrency(cost, CurrencyType.Mira) * proportion * (float)amount);
				CurrencyType currType = _sellSepithInfo[id].currType;
				int uISepithIdx = GetUISepithIdx(currType);
				_uiSepith[uISepithIdx].SetSepith(_sellSepithInfo[id]);
			}
		}

		private void ResetSellSepithAmount()
		{
			int num = 0;
			using (Dictionary<int, SellSepithInfo>.Enumerator enumerator = _sellSepithInfo.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.now = (int)SingletonBase<PlayerCurrency>.Instance.Balance(enumerator.Current.Value.currType);
					enumerator.Current.Value.sell = 0;
					enumerator.Current.Value.mira = 0;
					num = GetUISepithIdx(enumerator.Current.Value.currType);
					_uiSepith[num].SetSepith(enumerator.Current.Value);
				}
			}
			_totalMiraCost = 0L;
			_totalMira.text = _totalMiraCost.ToString();
		}

		private void SetSepiths(int shopId)
		{
			_sellSepithInfo.Clear();
			int num = 0;
			Dictionary<int, List<ProductData>> productList = RTDesignUtil.ShopForm.ProductList;
			if (!productList.ContainsKey(shopId))
			{
				return;
			}
			List<ProductData> list = productList[shopId];
			for (int i = 0; i < list.Count; i++)
			{
				ProductData productData = list[i].Clone();
				if (productData.ProductType == 2)
				{
					SellSepithInfo sellSepithInfo = new SellSepithInfo();
					sellSepithInfo.productId = productData.Id;
					CurrencyType currencyType = (sellSepithInfo.currType = (CurrencyType)productData.ItemId);
					sellSepithInfo.now = (int)SingletonBase<PlayerCurrency>.Instance.Balance(currencyType);
					sellSepithInfo.sell = 0;
					sellSepithInfo.mira = 0;
					_sellSepithInfo[productData.Id] = sellSepithInfo;
					num = GetUISepithIdx(currencyType);
					_uiSepith[num].SetSepith(_sellSepithInfo[productData.Id]);
				}
			}
		}

		private void SepithOnClick(GameObject o)
		{
			_nowSellSepithInfo = o.GetComponent<UISellSepith>().SellSepithInfo;
			OpenInput();
		}

		private void OpenInput()
		{
			int now = _nowSellSepithInfo.now;
			_uiPanelInput.Reset();
			_uiPanelInput.MaxNumber = now;
			if (_uiTweens.ContainsKey(_tweenOpenInput))
			{
				_uiTweens[_tweenOpenInput].Play(forward: true);
			}
			_uiPanelInput.SetDefaultValue(_nowSellSepithInfo.sell);
		}

		private void CloseInput()
		{
			_uiPanelInput.Reset();
			if (_uiTweens.ContainsKey(_tweenCloseInput))
			{
				_uiTweens[_tweenCloseInput].Play(forward: true);
			}
		}

		private void InputConfirm()
		{
			int inputShowNumber = _uiPanelInput.InputShowNumber;
			SetProductPackage(_nowSellSepithInfo.productId, inputShowNumber);
			SetSellSepithAmount(_nowSellSepithInfo.productId, inputShowNumber);
			SetCurrencyCost();
			CloseInput();
		}

		public void SetCurrencyCost()
		{
			long num = 0L;
			float num2 = 1f;
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					int cost = RTDesignUtil.ShopForm.GetRow(key).Cost;
					num2 = (float)value * RTDesignUtil.ShopForm.GetRow(key).Proportion;
					num += (long)((float)SingletonBase<CostHandler>.Instance.GetCostCurrency(cost, CurrencyType.Mira) * num2);
				}
			}
			_totalMiraCost = num;
			_totalMira.text = _totalMiraCost.ToString();
			_uiCurrencyCost.SetCostInfo((int)num);
			CheckCanSellSepith();
		}

		private void SellSepith()
		{
			if (_productPackage.Count == 0)
			{
				Log.Debug("sell nothing!");
				return;
			}
			if (!IsCurrencyEnough())
			{
				Log.Debug("not enough currency!");
				return;
			}
			if (!CanDeposit())
			{
				Log.Debug("currency overflow!");
				BR.GSceneMgr.ShowConfirmMsg(1150, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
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
				Log.Debug("sell none!");
			}
			else
			{
				SingletonBase<PlayerShop>.Instance.SendSellSepithCmd(list, list2, 0f);
			}
		}

		private bool IsCurrencyEnough()
		{
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Key > 0 && enumerator.Current.Value > 0)
					{
						CurrencyType itemId = (CurrencyType)RTDesignUtil.ShopForm.GetRow(enumerator.Current.Key).ItemId;
						if (!IsCurrencyEnough(itemId, enumerator.Current.Value))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		private bool IsCurrencyEnough(CurrencyType currType, int amount)
		{
			return (int)SingletonBase<PlayerCurrency>.Instance.Balance(currType) >= amount;
		}

		private bool CanDeposit()
		{
			float num = 0f;
			int num2 = 0;
			float num3 = 0f;
			using (Dictionary<int, int>.Enumerator enumerator = _productPackage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Key > 0 && enumerator.Current.Value > 0)
					{
						num2 = RTDesignUtil.ShopForm.GetRow(enumerator.Current.Key).Cost;
						num3 = RTDesignUtil.ShopForm.GetRow(enumerator.Current.Key).Proportion;
						num += (float)SingletonBase<CostHandler>.Instance.GetCostCurrency(num2, CurrencyType.Mira) * num3 * (float)enumerator.Current.Value;
					}
				}
			}
			if (SingletonBase<PlayerCurrency>.Instance.CanDeposit(CurrencyType.Mira, (long)num))
			{
				return true;
			}
			return false;
		}

		private void OnSellSepithFinish(ShopEvent evt)
		{
			ResetCost();
		}

		private void CheckCanSellSepith()
		{
			if (_productPackage.Count == 0)
			{
				_btnExchange.isEnabled = false;
			}
			else if (!IsCurrencyEnough())
			{
				_btnExchange.isEnabled = false;
			}
			else
			{
				_btnExchange.isEnabled = true;
			}
		}

		private void OnBalanceChange(CurrencyEvent evt)
		{
			CheckCanSellSepith();
		}

		private int GetUISepithIdx(CurrencyType currencyType)
		{
			switch (currencyType)
			{
			case CurrencyType.SepithEarth:
				return 0;
			case CurrencyType.SepithWater:
				return 1;
			case CurrencyType.SepithFire:
				return 2;
			case CurrencyType.SepithWind:
				return 3;
			case CurrencyType.SepithTime:
				return 4;
			case CurrencyType.SepithSpace:
				return 5;
			case CurrencyType.SepithMirage:
				return 6;
			default:
				return -1;
			}
		}

		private SepithData GetSepithCost(CurrencyType currType, int costId)
		{
			SepithData sepithData = new SepithData();
			int costCurrency = SingletonBase<CostHandler>.Instance.GetCostCurrency(costId, CurrencyType.Mira);
			switch (currType)
			{
			case CurrencyType.SepithEarth:
				sepithData.SepithEarth = costCurrency;
				break;
			case CurrencyType.SepithWater:
				sepithData.SepithWater = costCurrency;
				break;
			case CurrencyType.SepithFire:
				sepithData.SepithFire = costCurrency;
				break;
			case CurrencyType.SepithWind:
				sepithData.SepithWind = costCurrency;
				break;
			case CurrencyType.SepithTime:
				sepithData.SepithTime = costCurrency;
				break;
			case CurrencyType.SepithSpace:
				sepithData.SepithSpace = costCurrency;
				break;
			case CurrencyType.SepithMirage:
				sepithData.SepithMirage = costCurrency;
				break;
			}
			return sepithData;
		}

		private void SetSepithCost()
		{
			SepithData sepithData = new SepithData();
			using (Dictionary<int, SellSepithInfo>.Enumerator enumerator = _sellSepithInfo.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					CurrencyType currType = enumerator.Current.Value.currType;
					int cost = RTDesignUtil.ShopForm.GetRow(key).Cost;
					float proportion = RTDesignUtil.ShopForm.GetRow(key).Proportion;
					SepithData sepithCost = GetSepithCost(currType, cost);
					sepithData.AddSepithData(sepithCost, proportion);
				}
			}
			_uiCurrencyCost.SetCostSepithInfo(sepithData);
		}

		private void ResetHint()
		{
			_itemHint.text = RTDesignUtil.StoreForm.GetRow(_shopId).Text;
		}
	}
}
