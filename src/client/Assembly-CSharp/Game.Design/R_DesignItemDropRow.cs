using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Currency;

namespace Game.Design
{
	public struct R_DesignItemDropRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__TYPE = 30;

		private const byte C_FIELD_LEN__ITEM = 30;

		private const byte C_FIELD_LEN__AMOUNT = 30;

		private int[] _type;

		private int[] _item;

		private int[] _amount;

		private int _id;

		private List<int> _currencies;

		private List<int> _items;

		private List<int> _roles;

		private Dictionary<CurrencyType, int> _currencyDic;

		private Dictionary<int, int> _itemDic;

		private Dictionary<int, int> _roleDic;

		private bool _mbIsAvailable;

		public int Id => _id;

		public List<int> Currencies
		{
			get
			{
				if (_currencies == null)
				{
					CreateReferenceData();
				}
				return _currencies;
			}
		}

		public List<int> Items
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

		public List<int> Roles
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

		public Dictionary<CurrencyType, int> CurrencyDic
		{
			get
			{
				if (_currencyDic == null)
				{
					CreateReferenceData();
				}
				return _currencyDic;
			}
		}

		public Dictionary<int, int> ItemDic
		{
			get
			{
				if (_itemDic == null)
				{
					CreateReferenceData();
				}
				return _itemDic;
			}
		}

		public Dictionary<int, int> RoleDic
		{
			get
			{
				if (_roleDic == null)
				{
					CreateReferenceData();
				}
				return _roleDic;
			}
		}

		public R_DesignItemDropRow(byte[] aryBys, ref int iPos)
		{
			_type = new int[30];
			for (int i = 0; i < _type.Length; i++)
			{
				_type[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_item = new int[30];
			for (int j = 0; j < _item.Length; j++)
			{
				_item[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_amount = new int[30];
			for (int k = 0; k < _amount.Length; k++)
			{
				_amount[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_currencies = null;
			_items = null;
			_roles = null;
			_currencyDic = null;
			_itemDic = null;
			_roleDic = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 30; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 30; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 30; k++)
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
			if (_currencies != null && _currencies.Count > 0)
			{
				_currencies.Clear();
			}
			_currencies = null;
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
			if (_currencyDic != null && _currencyDic.Count > 0)
			{
				_currencyDic.Clear();
			}
			_currencyDic = null;
			if (_itemDic != null && _itemDic.Count > 0)
			{
				_itemDic.Clear();
			}
			_itemDic = null;
			if (_roleDic != null && _roleDic.Count > 0)
			{
				_roleDic.Clear();
			}
			_roleDic = null;
			_type = null;
			_item = null;
			_amount = null;
		}

		private void CreateReferenceData()
		{
			_currencies = new List<int>();
			_items = new List<int>();
			_roles = new List<int>();
			_currencyDic = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);
			_itemDic = new Dictionary<int, int>();
			_roleDic = new Dictionary<int, int>();
			for (int i = 0; i < _type.Length; i++)
			{
				if (i >= _item.Length)
				{
					continue;
				}
				if (_type[i] == 1 && _item[i] != 0)
				{
					_currencies.Add(_item[i]);
					if (_currencyDic.ContainsKey((CurrencyType)_item[i]))
					{
						Dictionary<CurrencyType, int> currencyDic;
						Dictionary<CurrencyType, int> dictionary = (currencyDic = _currencyDic);
						CurrencyType key;
						CurrencyType key2 = (key = (CurrencyType)_item[i]);
						int num = currencyDic[key];
						dictionary[key2] = num + _amount[i];
					}
					else
					{
						_currencyDic[(CurrencyType)_item[i]] = _amount[i];
					}
				}
				if (_type[i] == 2 && _item[i] != 0)
				{
					_items.Add(_item[i]);
					if (_itemDic.ContainsKey(_item[i]))
					{
						Dictionary<int, int> itemDic;
						Dictionary<int, int> dictionary2 = (itemDic = _itemDic);
						int num;
						int key3 = (num = _item[i]);
						num = itemDic[num];
						dictionary2[key3] = num + _amount[i];
					}
					else
					{
						_itemDic[_item[i]] = _amount[i];
					}
				}
				if (_type[i] == 3 && _item[i] != 0)
				{
					_roles.Add(_item[i]);
					if (_roleDic.ContainsKey(_item[i]))
					{
						Dictionary<int, int> roleDic;
						Dictionary<int, int> dictionary3 = (roleDic = _roleDic);
						int num;
						int key4 = (num = _item[i]);
						num = roleDic[num];
						dictionary3[key4] = num + _amount[i];
					}
					else
					{
						_roleDic[_item[i]] = _amount[i];
					}
				}
			}
		}
	}
}
