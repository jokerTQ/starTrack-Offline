using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSystemDefineRow : IDesignRTRow
	{
		private int _defineInt;

		private int _id;

		private bool _mbIsAvailable;

		public int DefineInt => _defineInt;

		public int Id => _id;

		public R_DesignSystemDefineRow(byte[] aryBys, ref int iPos)
		{
			_defineInt = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
