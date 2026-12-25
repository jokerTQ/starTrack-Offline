using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignBeginnerCarnivalRow : IDesignRTRow
	{
		private int _day;

		private int _type;

		private int _achievement;

		private int _reward;

		private int _category;

		private int _order;

		private int _shortCut;

		private int _mainTitle;

		private int _subTitle;

		private int _id;

		private bool _mbIsAvailable;

		public int Day => _day;

		public int Type => _type;

		public int Achievement => _achievement;

		public int Reward => _reward;

		public int Category => _category;

		public int Order => _order;

		public int ShortCut => _shortCut;

		public int MainTitle => _mainTitle;

		public int SubTitle => _subTitle;

		public int Id => _id;

		public R_DesignBeginnerCarnivalRow(byte[] aryBys, ref int iPos)
		{
			_day = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achievement = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_reward = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_category = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shortCut = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mainTitle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subTitle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
