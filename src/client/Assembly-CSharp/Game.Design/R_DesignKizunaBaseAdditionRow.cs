using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignKizunaBaseAdditionRow : IDesignRTRow
	{
		private int _roleScore;

		private float _addPercent;

		private int _id;

		private bool _mbIsAvailable;

		public int RoleScore => _roleScore;

		public float AddPercent => _addPercent;

		public int Id => _id;

		public R_DesignKizunaBaseAdditionRow(byte[] aryBys, ref int iPos)
		{
			_roleScore = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_addPercent = DesignUtil.PosRead_Single(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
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
