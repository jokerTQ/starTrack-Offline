using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignLimitedRewardRow : IDesignRTRow
	{
		private BytesString _startTimeStr;

		private BytesString _endTimeStr;

		private int _energy;

		private int _id;

		private bool _mbIsAvailable;

		public string StartTimeStr => _startTimeStr.ToString();

		public string EndTimeStr => _endTimeStr.ToString();

		public int Energy => _energy;

		public int Id => _id;

		public R_DesignLimitedRewardRow(byte[] aryBys, ref int iPos)
		{
			_startTimeStr = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_endTimeStr = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_energy = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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
