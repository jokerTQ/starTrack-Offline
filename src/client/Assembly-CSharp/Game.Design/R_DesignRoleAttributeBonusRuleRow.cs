using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignRoleAttributeBonusRuleRow : IDesignRTRow
	{
		private int _attrID;

		private int _maxPoint;

		private int _indicateValue;

		private int _id;

		private bool _mbIsAvailable;

		public int AttrID => _attrID;

		public int MaxPoint => _maxPoint;

		public int IndicateValue => _indicateValue;

		public int Id => _id;

		public R_DesignRoleAttributeBonusRuleRow(byte[] aryBys, ref int iPos)
		{
			_attrID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_maxPoint = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_indicateValue = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
