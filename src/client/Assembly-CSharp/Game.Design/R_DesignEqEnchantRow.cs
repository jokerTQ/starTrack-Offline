using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignEqEnchantRow : IDesignRTRow
	{
		private int _part;

		private int _type;

		private int _mainAttr;

		private int _cost;

		private int _id;

		private bool _mbIsAvailable;

		public int Part => _part;

		public int MainAttr => _mainAttr;

		public int Cost => _cost;

		public int Id => _id;

		public int SubType => _type;

		public R_DesignEqEnchantRow(byte[] aryBys, ref int iPos)
		{
			_part = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mainAttr = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cost = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
