using System;
using Game.Core.Common;
using Game.Currency;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Shop;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Currency
{
	public class UICurrencyCost : MonoBehaviour
	{
		[SerializeField]
		private bool _resetOnEnable = true;

		[SerializeField]
		private UISprite _currencySprite;

		[SerializeField]
		private UILabel _balanceLabel;

		[SerializeField]
		private UILabel _costLabel;

		private StoreType _storeType = StoreType.Currency;

		private int _cost;

		private int _bcCost;

		private int _gpCost;

		private int _cpCost;

		[SerializeField]
		private UILabel[] _lbSepithCount;

		[SerializeField]
		private UILabel[] _lbSepithCost;

		private int[] _sepithCost = new int[7];

		public bool ChangeColor = true;

		public Color DefaultColor = Color.gray;

		[NonSerialized]
		public Color _colorGreen = new Color(0.2f, 1f, 0.6f, 1f);

		[NonSerialized]
		public Color _colorRed = new Color(1f, 0.2f, 0.4f, 1f);

		private void OnEnable()
		{
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
			if (_resetOnEnable)
			{
				Reset();
			}
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
			}
		}

		public void SetStoreType(StoreType storeType)
		{
			_storeType = storeType;
			OnBalanceChange(null);
		}

		public void Reset()
		{
			ResetCost();
			ResetSepith();
			ResetBc();
			ResetGp();
			ResetCp();
			OnBalanceChange(null);
		}

		public void InitCostInfo(int costId)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costId);
			if (row.IsAvailable())
			{
				InitCostInfo(row);
			}
		}

		public void InitCostInfo(R_DesignCostRow data)
		{
			if (!data.IsAvailable())
			{
				return;
			}
			Reset();
			for (int i = 0; i < 8; i++)
			{
				int num = data.CurrType[i];
				int num2 = data.CurrAmount[i];
				switch (num)
				{
				case 16:
					SetCost(num2);
					break;
				case 1:
					SetBcCost(num2);
					break;
				case 64:
					SetGpCost(num2);
					break;
				case 86:
					SetCpCost(num2);
					break;
				default:
					SetSepithCost((CurrencyType)num, num2);
					break;
				}
			}
		}

		public void SetCostInfo(int amount)
		{
			if (!(_costLabel == null))
			{
				SetCost(amount);
			}
		}

		public void SetCostInfo(R_DesignCostRow data)
		{
			if (!data.IsAvailable())
			{
				return;
			}
			for (int i = 0; i < 8; i++)
			{
				int num = data.CurrType[i];
				int num2 = data.CurrAmount[i];
				switch (num)
				{
				case 16:
					SetCost(num2);
					break;
				case 1:
					SetBcCost(num2);
					break;
				case 64:
					SetGpCost(num2);
					break;
				case 86:
					SetCpCost(num2);
					break;
				default:
					SetSepithCost((CurrencyType)num, num2);
					break;
				}
			}
		}

		public void SetBcCostInfo(int amount)
		{
			if (!(_costLabel == null))
			{
				SetBcCost(amount);
			}
		}

		public void SetGpCostInfo(int amount)
		{
			if (!(_costLabel == null))
			{
				SetGpCost(amount);
				SetCost(amount);
			}
		}

		public void SetCpCostInfo(int amount)
		{
			if (!(_costLabel == null))
			{
				SetCpCost(amount);
				SetCost(amount);
			}
		}

		public void ResetCost()
		{
			if (!(_costLabel == null))
			{
				_cost = 0;
				_costLabel.text = "( 0 )";
				_costLabel.color = DefaultColor;
				_costLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void ResetBc()
		{
			if (!(_costLabel == null))
			{
				_bcCost = 0;
				_costLabel.text = "( 0 )";
				_costLabel.color = DefaultColor;
				_costLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void ResetGp()
		{
			if (!(_costLabel == null))
			{
				_gpCost = 0;
				_costLabel.text = "( 0 )";
				_costLabel.color = DefaultColor;
				_costLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void ResetCp()
		{
			if (!(_costLabel == null))
			{
				_cpCost = 0;
				_costLabel.text = "( 0 )";
				_costLabel.color = DefaultColor;
				_costLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void setCurrencyIcon(CurrencyType currType)
		{
			if (!(_currencySprite == null))
			{
				CurrencyUtil.SetCurrencySprite(currType, _currencySprite, LoadAtlasOptions.None, 32);
			}
		}

		private void SetBalance(long amount)
		{
			if (!(_balanceLabel == null))
			{
				_balanceLabel.text = amount.ToString();
			}
		}

		public void OnBalanceChange(CurrencyEvent evt)
		{
			UpdateBalance();
			UpdateColor();
		}

		public int GetCost()
		{
			return _cost;
		}

		public int GetBcCost()
		{
			return _bcCost;
		}

		public int GetGpCost()
		{
			return _gpCost;
		}

		public int GetCpCost()
		{
			return _cpCost;
		}

		private void UpdateBalance()
		{
			SetSepithCount(CurrencyType.SepithEarth, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithEarth));
			SetSepithCount(CurrencyType.SepithWater, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWater));
			SetSepithCount(CurrencyType.SepithFire, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithFire));
			SetSepithCount(CurrencyType.SepithWind, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithWind));
			SetSepithCount(CurrencyType.SepithTime, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithTime));
			SetSepithCount(CurrencyType.SepithSpace, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithSpace));
			SetSepithCount(CurrencyType.SepithMirage, SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.SepithMirage));
			if (_storeType == StoreType.Currency)
			{
				SetBalance(SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira));
				setCurrencyIcon(CurrencyType.Mira);
			}
			else if (_storeType == StoreType.GuildPoints)
			{
				SetBalance(SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.GuildPoints));
				setCurrencyIcon(CurrencyType.GuildPoints);
			}
			else if (_storeType == StoreType.ColosseumPoints)
			{
				SetBalance(SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.ColosseumPoints));
				setCurrencyIcon(CurrencyType.ColosseumPoints);
			}
		}

		private void UpdateColor()
		{
			SetSepithColor(CurrencyType.SepithEarth, _sepithCost[0]);
			SetSepithColor(CurrencyType.SepithWater, _sepithCost[1]);
			SetSepithColor(CurrencyType.SepithFire, _sepithCost[2]);
			SetSepithColor(CurrencyType.SepithWind, _sepithCost[3]);
			SetSepithColor(CurrencyType.SepithTime, _sepithCost[4]);
			SetSepithColor(CurrencyType.SepithSpace, _sepithCost[5]);
			SetSepithColor(CurrencyType.SepithMirage, _sepithCost[6]);
			SetCostColor(_cost);
		}

		private void SetCost(int amount)
		{
			_cost = amount;
			_costLabel.text = "( " + amount + " )";
			_costLabel.gameObject.SetGoActive(bActive: true);
			SetCostColor(amount);
		}

		private void SetCostColor(int amount)
		{
			if (ChangeColor && !(_costLabel == null))
			{
				int num = 0;
				if (_storeType == StoreType.Currency)
				{
					num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira);
				}
				else if (_storeType == StoreType.GuildPoints)
				{
					num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.GuildPoints);
				}
				else if (_storeType == StoreType.ColosseumPoints)
				{
					num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.ColosseumPoints);
				}
				if (num >= amount)
				{
					_costLabel.color = _colorGreen;
				}
				else
				{
					_costLabel.color = _colorRed;
				}
				if (amount == 0)
				{
					_costLabel.color = DefaultColor;
				}
				_costLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		private void SetBcCost(int amount)
		{
			_bcCost = amount;
			_costLabel.text = "( " + amount + " )";
			_costLabel.gameObject.SetGoActive(bActive: true);
			SetCostColor(amount);
		}

		private void SetGpCost(int amount)
		{
			_gpCost = amount;
			_costLabel.text = "( " + amount + " )";
			_costLabel.gameObject.SetGoActive(bActive: true);
			SetCostColor(amount);
		}

		private void SetCpCost(int amount)
		{
			_cpCost = amount;
			_costLabel.text = "( " + amount + " )";
			_costLabel.gameObject.SetGoActive(bActive: true);
			SetCostColor(amount);
		}

		public void ResetSepith()
		{
			if (_lbSepithCost.Length == 0)
			{
				return;
			}
			for (int i = 0; i < _lbSepithCost.Length; i++)
			{
				_sepithCost[i] = 0;
				if (!(_lbSepithCost[i] == null))
				{
					_lbSepithCost[i].text = _sepithCost[i].ToString();
					_lbSepithCost[i].color = DefaultColor;
					_lbSepithCost[i].gameObject.SetGoActive(bActive: true);
				}
			}
		}

		public int GetSepithCost(CurrencyType currencyType)
		{
			int enumSepith = GetEnumSepith(currencyType);
			if (enumSepith == -1)
			{
				return 0;
			}
			return _sepithCost[enumSepith];
		}

		public int GetEnumSepith(CurrencyType currencyType)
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

		public void SetSepithCost(CurrencyType currencyType, int amount)
		{
			if (currencyType != 0)
			{
				SetSepith(currencyType, amount);
				SetSepithColor(currencyType, amount);
			}
		}

		private void SetSepithCount(CurrencyType currencyType, long amount)
		{
			UILabel sepithCountLabel = GetSepithCountLabel(currencyType);
			if (!(sepithCountLabel == null))
			{
				sepithCountLabel.text = amount.ToString();
				sepithCountLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void SetCostSepithInfo(R_DesignCostRow data)
		{
			if (data.IsAvailable())
			{
				ResetSepith();
				for (int i = 0; i < 8; i++)
				{
					int currencyType = data.CurrType[i];
					int amount = data.CurrAmount[i];
					SetSepithCost((CurrencyType)currencyType, amount);
				}
			}
		}

		public void SetCostSepithInfo(SepithData data)
		{
			if (data != null)
			{
				ResetSepith();
				SetSepithCost(CurrencyType.SepithEarth, data.SepithEarth);
				SetSepithCost(CurrencyType.SepithWater, data.SepithWater);
				SetSepithCost(CurrencyType.SepithFire, data.SepithFire);
				SetSepithCost(CurrencyType.SepithWind, data.SepithWind);
				SetSepithCost(CurrencyType.SepithTime, data.SepithTime);
				SetSepithCost(CurrencyType.SepithSpace, data.SepithSpace);
				SetSepithCost(CurrencyType.SepithMirage, data.SepithMirage);
			}
		}

		private void SetSepith(CurrencyType currencyType, int amount)
		{
			SetSepithData(currencyType, amount);
			UILabel sepithCostLabel = GetSepithCostLabel(currencyType);
			if (!(sepithCostLabel == null))
			{
				sepithCostLabel.text = amount.ToString();
				sepithCostLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		private void SetSepithData(CurrencyType currencyType, int amount)
		{
			int enumSepith = GetEnumSepith(currencyType);
			if (enumSepith != -1)
			{
				_sepithCost[enumSepith] = amount;
			}
		}

		private void SetSepithColor(CurrencyType currencyType, int amount)
		{
			if (!ChangeColor)
			{
				return;
			}
			UILabel sepithCostLabel = GetSepithCostLabel(currencyType);
			if (!(sepithCostLabel == null))
			{
				int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(currencyType);
				if (num >= amount)
				{
					sepithCostLabel.color = _colorGreen;
				}
				else
				{
					sepithCostLabel.color = _colorRed;
				}
				if (amount == 0)
				{
					sepithCostLabel.color = DefaultColor;
				}
				sepithCostLabel.gameObject.SetGoActive(bActive: true);
			}
		}

		private UILabel GetSepithCountLabel(CurrencyType currencyType)
		{
			int enumSepith = GetEnumSepith(currencyType);
			if (enumSepith == -1)
			{
				return null;
			}
			return _lbSepithCount[enumSepith];
		}

		private UILabel GetSepithCostLabel(CurrencyType currencyType)
		{
			int enumSepith = GetEnumSepith(currencyType);
			if (enumSepith == -1)
			{
				return null;
			}
			return _lbSepithCost[enumSepith];
		}
	}
}
