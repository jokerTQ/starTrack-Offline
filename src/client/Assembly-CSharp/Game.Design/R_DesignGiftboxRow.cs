using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Currency;

namespace Game.Design
{
	public struct R_DesignGiftboxRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__TYPEDATA = 25;

		private const byte C_FIELD_LEN__PIDDATA = 25;

		private const byte C_FIELD_LEN__AMOUNTDATA = 25;

		private int[] _typeData;

		private int[] _pidData;

		private int[] _amountData;

		private int _id;

		private Dictionary<int, int> _items;

		private Dictionary<int, int> _roles;

		private List<int> _drops;

		private List<int> _itemList;

		private Dictionary<CurrencyType, int> _currency;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int KCoin
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.Cash))
				{
					return 0;
				}
				return _currency[CurrencyType.Cash];
			}
		}

		public int Mira
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.Mira))
				{
					return 0;
				}
				return _currency[CurrencyType.Mira];
			}
		}

		public int KP
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.Friendship))
				{
					return 0;
				}
				return _currency[CurrencyType.Friendship];
			}
		}

		public int SepithEarth
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithEarth))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithEarth];
			}
		}

		public int SepithFire
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithFire))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithFire];
			}
		}

		public int SepithWater
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithWater))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithWater];
			}
		}

		public int SepithWind
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithWind))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithWind];
			}
		}

		public int SepithTime
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithTime))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithTime];
			}
		}

		public int SepithSpace
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithSpace))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithSpace];
			}
		}

		public int SepithMirage
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				if (!_currency.ContainsKey(CurrencyType.SepithMirage))
				{
					return 0;
				}
				return _currency[CurrencyType.SepithMirage];
			}
		}

		public Dictionary<int, int> Items
		{
			get
			{
				if (_items == null)
				{
					CreateReferenceData();
				}
				return _items;
			}
		}

		public List<int> ItemList
		{
			get
			{
				if (_itemList == null)
				{
					CreateReferenceData();
				}
				return _itemList;
			}
		}

		public Dictionary<int, int> Roles
		{
			get
			{
				if (_roles == null)
				{
					CreateReferenceData();
				}
				return _roles;
			}
		}

		public List<int> Drops
		{
			get
			{
				if (_drops == null)
				{
					CreateReferenceData();
				}
				return _drops;
			}
		}

		public Dictionary<CurrencyType, int> Currency
		{
			get
			{
				if (_currency == null)
				{
					CreateReferenceData();
				}
				return _currency;
			}
		}

		public int[] RawTypes => _typeData;

		public int[] RawIDs => _pidData;

		public int[] RawAmounts => _amountData;

		public R_DesignGiftboxRow(byte[] aryBys, ref int iPos)
		{
			_typeData = new int[25];
			for (int i = 0; i < _typeData.Length; i++)
			{
				_typeData[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_pidData = new int[25];
			for (int j = 0; j < _pidData.Length; j++)
			{
				_pidData[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_amountData = new int[25];
			for (int k = 0; k < _amountData.Length; k++)
			{
				_amountData[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_items = null;
			_roles = null;
			_drops = null;
			_itemList = null;
			_currency = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 25; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 25; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 25; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			if (_items != null && _items.Count > 0)
			{
				_items.Clear();
			}
			_items = null;
			if (_roles != null && _roles.Count > 0)
			{
				_roles.Clear();
			}
			_roles = null;
			if (_drops != null && _drops.Count > 0)
			{
				_drops.Clear();
			}
			_drops = null;
			if (_itemList != null && _itemList.Count > 0)
			{
				_itemList.Clear();
			}
			_itemList = null;
			if (_currency != null && _currency.Count > 0)
			{
				_currency.Clear();
			}
			_currency = null;
			_typeData = null;
			_pidData = null;
			_amountData = null;
		}

		private void CreateReferenceData()
		{
			_currency = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);
			_items = new Dictionary<int, int>();
			_roles = new Dictionary<int, int>();
			_drops = new List<int>();
			_itemList = new List<int>();
			for (int i = 0; i < _typeData.Length; i++)
			{
				if (i >= _pidData.Length || i >= _amountData.Length)
				{
					continue;
				}
				if (_typeData[i] == 1 && _pidData[i] != 0)
				{
					CurrencyType currencyType = (CurrencyType)_pidData[i];
					if (_currency.ContainsKey(currencyType))
					{
						Dictionary<CurrencyType, int> currency;
						Dictionary<CurrencyType, int> dictionary = (currency = _currency);
						CurrencyType key;
						CurrencyType key2 = (key = currencyType);
						int num = currency[key];
						dictionary[key2] = num + _amountData[i];
					}
					else
					{
						_currency.Add(currencyType, _amountData[i]);
					}
				}
				if (_typeData[i] == 2 && _pidData[i] != 0)
				{
					int num2 = _pidData[i];
					if (_items.ContainsKey(num2))
					{
						Dictionary<int, int> items;
						Dictionary<int, int> dictionary2 = (items = _items);
						int num;
						int key3 = (num = num2);
						num = items[num];
						dictionary2[key3] = num + _amountData[i];
					}
					else
					{
						_items.Add(num2, _amountData[i]);
						_itemList.Add(num2);
					}
				}
				if (_typeData[i] == 3 && _pidData[i] != 0)
				{
					int num3 = _pidData[i];
					if (_roles.ContainsKey(num3))
					{
						Dictionary<int, int> roles;
						Dictionary<int, int> dictionary3 = (roles = _roles);
						int num;
						int key4 = (num = num3);
						num = roles[num];
						dictionary3[key4] = num + _amountData[i];
					}
					else
					{
						_roles.Add(_pidData[i], _amountData[i]);
					}
				}
				if (_typeData[i] == 4 && _pidData[i] != 0)
				{
					_drops.Add(_pidData[i]);
				}
			}
		}
	}
}
