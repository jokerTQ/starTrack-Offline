using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignLoginBonusRow : IDesignRTRow
	{
		private int _group;

		private int _day;

		private int _grade;

		private int _mail;

		private int _id;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Day => _day;

		public int Grade => _grade;

		public int Mail => _mail;

		public int Id => _id;

		public R_DesignLoginBonusRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_day = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_grade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mail = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
