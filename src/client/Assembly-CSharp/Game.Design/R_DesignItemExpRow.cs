using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignItemExpRow : IDesignRTRow
	{
		private int _group;

		private int _lv;

		private int _exp;

		private int _id;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Lv => _lv;

		public int Exp => _exp;

		public int Id => _id;

		public R_DesignItemExpRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lv = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_exp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
