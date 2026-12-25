using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignLevelIvalRow : IDesignRTRow
	{
		private int _xpCap;

		private bool _lvAutoUpdate;

		private int _id;

		private bool _mbIsAvailable;

		public int XpCap => _xpCap;

		public bool LvAutoUpdate => _lvAutoUpdate;

		public int Id => _id;

		public R_DesignLevelIvalRow(byte[] aryBys, ref int iPos)
		{
			_xpCap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lvAutoUpdate = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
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
