using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignGachaMethodRow : IDesignRTRow
	{
		private int _priceType;

		private int _priceA;

		private int _numberA;

		private int _limitedGroupA;

		private int _priceB;

		private int _numberB;

		private int _limitedGroupB;

		private int _id;

		private bool _mbIsAvailable;

		public int PriceType => _priceType;

		public int PriceA => _priceA;

		public int NumberA => _numberA;

		public int LimitedGroupA => _limitedGroupA;

		public int PriceB => _priceB;

		public int NumberB => _numberB;

		public int LimitedGroupB => _limitedGroupB;

		public int Id => _id;

		public R_DesignGachaMethodRow(byte[] aryBys, ref int iPos)
		{
			_priceType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_priceA = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_numberA = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_limitedGroupA = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_priceB = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_numberB = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_limitedGroupB = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
