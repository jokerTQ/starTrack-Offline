using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCabinRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ADDITION_TYPE = 5;

		private const byte C_FIELD_LEN__ADDITION_MODIFIRE = 5;

		private const byte C_FIELD_LEN__ADDITION_V1 = 5;

		private const byte C_FIELD_LEN__ADDITION_V2 = 5;

		private const byte C_FIELD_LEN__ADDITION_V3 = 5;

		private const byte C_FIELD_LEN__ADDITION_LIMIT = 5;

		private const byte C_FIELD_LEN__ADDITION_TEXT = 5;

		private int _origin_id;

		private int _cabin_rank;

		private int _cabin_size;

		private int _cabin_type;

		private int _cabin_name;

		private int _cabin_ref;

		private BytesString _cabin_model;

		private int _have_limit;

		private int _people_limit;

		private int _upgrade_price;

		private int _upgrade_cabin_id;

		private int _implement_group;

		private int _buy_level_cap;

		private int _buy_shiprank_cap;

		private int _buy_price;

		private int _sale_price;

		private int[] _addition_type;

		private int[] _addition_modifire;

		private int[] _addition_v1;

		private int[] _addition_v2;

		private int[] _addition_v3;

		private int[] _addition_limit;

		private int[] _addition_text;

		private int _add_time_min;

		private int _produce_recipe;

		private int _id;

		public string[] AdditionTextString;

		public string CabinNameString;

		public string CabinRefString;

		public Dictionary<int, CabinAdditionDataValue> AdditionValueMap;

		public Dictionary<int, int> AdditionLimitLookUp;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int OriginID => _origin_id;

		public int CabinSize => _cabin_size;

		public int CabinRank => _cabin_rank;

		public int CabinType => _cabin_type;

		public int CabinName => _cabin_name;

		public int CabinRef => _cabin_ref;

		public string CabinModel => _cabin_model.ToString();

		public int HaveLimit => _have_limit;

		public int PeopleLimit => _people_limit;

		public int UpgradePrice => _upgrade_price;

		public int UpgradeCabinID => _upgrade_cabin_id;

		public int ImplementGroup => _implement_group;

		public int BuyLevelCap => _buy_level_cap;

		public int BuyShipRankCap => _buy_shiprank_cap;

		public int BuyPrice => _buy_price;

		public int SalePrice => _sale_price;

		public int AddTimeMin => _add_time_min;

		public int ProduceRecipe => _produce_recipe;

		public R_DesignCabinRow(byte[] aryBys, ref int iPos)
		{
			_origin_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_rank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_size = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_ref = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_model = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_have_limit = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_people_limit = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgrade_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgrade_cabin_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_implement_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_buy_level_cap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_buy_shiprank_cap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_buy_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sale_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_addition_type = new int[5];
			for (int i = 0; i < _addition_type.Length; i++)
			{
				_addition_type[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_modifire = new int[5];
			for (int j = 0; j < _addition_modifire.Length; j++)
			{
				_addition_modifire[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_v1 = new int[5];
			for (int k = 0; k < _addition_v1.Length; k++)
			{
				_addition_v1[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_v2 = new int[5];
			for (int l = 0; l < _addition_v2.Length; l++)
			{
				_addition_v2[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_v3 = new int[5];
			for (int m = 0; m < _addition_v3.Length; m++)
			{
				_addition_v3[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_limit = new int[5];
			for (int n = 0; n < _addition_limit.Length; n++)
			{
				_addition_limit[n] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_addition_text = new int[5];
			for (int num = 0; num < _addition_text.Length; num++)
			{
				_addition_text[num] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add_time_min = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_produce_recipe = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			AdditionTextString = new string[5];
			CabinNameString = string.Empty;
			CabinRefString = string.Empty;
			AdditionValueMap = new Dictionary<int, CabinAdditionDataValue>();
			AdditionLimitLookUp = new Dictionary<int, int>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 5; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 5; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 5; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int m = 0; m < 5; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int n = 0; n < 5; n++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int num = 0; num < 5; num++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			CabinNameString = RTDesignUtil.TextForm.GetText(CabinName);
			CabinRefString = RTDesignUtil.TextForm.GetText(CabinRef);
			if (AdditionTextString == null)
			{
				AdditionTextString = new string[5];
			}
			for (int i = 0; i < _addition_text.Length; i++)
			{
				AdditionTextString[i] = RTDesignUtil.TextForm.GetText(_addition_text[i]);
			}
			if (AdditionValueMap == null)
			{
				AdditionValueMap = new Dictionary<int, CabinAdditionDataValue>();
			}
			if (AdditionLimitLookUp == null)
			{
				AdditionLimitLookUp = new Dictionary<int, int>();
			}
			for (int j = 0; j < 5; j++)
			{
				CabinAdditionDataValue cabinAdditionDataValue = new CabinAdditionDataValue();
				cabinAdditionDataValue.AdditionType = _addition_type[j];
				cabinAdditionDataValue.CrewModID = _addition_modifire[j];
				cabinAdditionDataValue.Values[0] = _addition_v1[j];
				cabinAdditionDataValue.Values[1] = _addition_v2[j];
				cabinAdditionDataValue.Values[2] = _addition_v3[j];
				cabinAdditionDataValue.DescText = AdditionTextString[j];
				cabinAdditionDataValue.Limit = _addition_limit[j];
				AdditionValueMap.Add(j, cabinAdditionDataValue);
				if (_addition_type[j] != 0)
				{
					AdditionLimitLookUp.Add(_addition_type[j], _addition_limit[j]);
				}
				if ((_addition_v1[j] != 0 || _addition_v2[j] != 0 || _addition_v3[j] != 0) && _addition_limit[j] <= 0)
				{
					throw new Exception($"have addition value but no addition limit in row {Id}, addition {j + 1}");
				}
			}
		}

		public void Dispose()
		{
			_cabin_model.Dispose();
			_addition_type = null;
			_addition_modifire = null;
			_addition_v1 = null;
			_addition_v2 = null;
			_addition_v3 = null;
			_addition_limit = null;
			_addition_text = null;
			AdditionTextString = null;
			CabinNameString = null;
			CabinRefString = null;
			if (AdditionValueMap != null && AdditionValueMap.Count > 0)
			{
				foreach (CabinAdditionDataValue value in AdditionValueMap.Values)
				{
					value.Dispose();
				}
				AdditionValueMap.Clear();
			}
			AdditionValueMap = null;
			if (AdditionLimitLookUp != null)
			{
				AdditionLimitLookUp.Clear();
			}
			AdditionLimitLookUp = null;
		}
	}
}
