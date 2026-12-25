using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Player;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Currency;

namespace Game.Player.Common
{
	public sealed class CostHandler : PlayerBase<CostHandler>
	{
		private R_DesignCostRow _costData;

		private bool GetCostData(int costId)
		{
			_costData = RTDesignUtil.CostForm.GetRow(costId);
			if (!_costData.IsAvailable())
			{
				return false;
			}
			return true;
		}

		public bool IsCurrencyEnough(int costId, float percent = 1f)
		{
			if (!GetCostData(costId))
			{
				return false;
			}
			for (int i = 0; i < 8; i++)
			{
				int num = _costData.CurrType[i];
				int num2 = _costData.CurrAmount[i];
				if (num != 0 && num2 != 0)
				{
					int num3 = (int)SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num);
					if (num3 < num2)
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsItemEnough(int costId, float percent = 1f)
		{
			if (!GetCostData(costId))
			{
				return false;
			}
			for (int i = 0; i < 8; i++)
			{
				int num = _costData.ItemId[i];
				int num2 = _costData.ItemAmount[i];
				if (num != 0 && num2 != 0)
				{
					int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(num);
					if (itemCount < num2)
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsResourceEnough(int costId, float percent = 1f)
		{
			if (!IsCurrencyEnough(costId, percent))
			{
				return false;
			}
			if (!IsItemEnough(costId, percent))
			{
				return false;
			}
			return true;
		}

		public int GetCostCurrency(int costId, CurrencyType currType, float percent = 1f)
		{
			if (!GetCostData(costId))
			{
				return 0;
			}
			for (int i = 0; i < 8; i++)
			{
				if (_costData.CurrType[i] == (int)currType)
				{
					return _costData.CurrAmount[i];
				}
			}
			return 0;
		}

		public Dictionary<CurrencyType, int> GetCostCurrencyList(int costId, float percent = 1f)
		{
			Dictionary<CurrencyType, int> dictionary = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);
			if (!GetCostData(costId))
			{
				return dictionary;
			}
			Array values = Enum.GetValues(typeof(CurrencyType));
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < values.Length; j++)
				{
					CurrencyType currencyType = (CurrencyType)(int)values.GetValue(j);
					if (_costData.CurrType[i] == (int)currencyType)
					{
						dictionary.Add(currencyType, _costData.CurrAmount[i]);
					}
				}
			}
			return dictionary;
		}

		public Dictionary<int, int> GetCostItems(int costId, float percent = 1f)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (!GetCostData(costId))
			{
				return dictionary;
			}
			for (int i = 0; i < 8; i++)
			{
				if (_costData.ItemId[i] > 0)
				{
					dictionary[_costData.ItemId[i]] = _costData.ItemAmount[i];
				}
			}
			return dictionary;
		}
	}
}
