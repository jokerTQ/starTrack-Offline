using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignQuickShopRow : IDesignRTRow
	{
		private int _group;

		private int _level;

		private int _itemId;

		private int _cabin_type;

		private int _cabin_level;

		private int _cabin_tech;

		private int _amount;

		private int _currency;

		private int _price;

		private int _id;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Level => _level;

		public int ItemId => _itemId;

		public int Amount => _amount;

		public int Currency => _currency;

		public int Price => _price;

		public int Id => _id;

		public int CabinType => _cabin_type;

		public int CabinLevel => _cabin_level;

		public int CabinTech => _cabin_tech;

		public R_DesignQuickShopRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cabin_tech = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_amount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_currency = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
		}
	}
}
