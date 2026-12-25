using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignUpgradeRow : IDesignRTRow
	{
		private int _upgradeType;

		private int _condition1;

		private int _param1;

		private int _condition2;

		private int _param2;

		private int _chance;

		private int _chance_item;

		private int _cost;

		private int _id;

		private bool _mbIsAvailable;

		public int UpgradeType => _upgradeType;

		public int Condition1 => _condition1;

		public int Param1 => _param1;

		public int Condition2 => _condition2;

		public int Param2 => _param2;

		public int Chance => _chance;

		public int Cost => _cost;

		public int Id => _id;

		public int ChanceItem => _chance_item;

		public R_DesignUpgradeRow(byte[] aryBys, ref int iPos)
		{
			_upgradeType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chance_item = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
		}

		public void OnParsed()
		{
		}
	}
}
