using Game.Core.Design;
using Game.Player.Currency;

namespace Game.Design
{
	public struct R_DesignRoleTrainingRow : IDesignRTRow
	{
		private int _group;

		private int _lv;

		private int _xp;

		private CurrencyType _currency_type;

		private int _currency_amount;

		private int _id;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Lv => _lv;

		public int Xp => _xp;

		public int Id => _id;

		public CurrencyType CurrencyType => _currency_type;

		public int CurrencyAmount => _currency_amount;

		public R_DesignRoleTrainingRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lv = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_xp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_currency_type = (CurrencyType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_currency_amount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
