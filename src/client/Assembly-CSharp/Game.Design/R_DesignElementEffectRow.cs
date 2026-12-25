using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignElementEffectRow : IDesignRTRow
	{
		private int _earthAdd;

		private int _waterAdd;

		private int _fireAdd;

		private int _windAdd;

		private int _timeAdd;

		private int _spaceAdd;

		private int _mirageAdd;

		private int _id;

		private bool _mbIsAvailable;

		public int EarthAdd => _earthAdd;

		public int WaterAdd => _waterAdd;

		public int FireAdd => _fireAdd;

		public int WindAdd => _windAdd;

		public int TimeAdd => _timeAdd;

		public int SpaceAdd => _spaceAdd;

		public int MirageAdd => _mirageAdd;

		public int Id => _id;

		public R_DesignElementEffectRow(byte[] aryBys, ref int iPos)
		{
			_earthAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_waterAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fireAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_windAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_timeAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_spaceAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mirageAdd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
