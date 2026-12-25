using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDgnMobAIRow : IDesignRTRow
	{
		private BytesString _alertRange;

		private int _alertAngle;

		private BytesString _attackRange;

		private int _attackAngle;

		private int _sleepChance;

		private int _guideLine;

		private int _id;

		private bool _mbIsAvailable;

		public string AlertRange => _alertRange.ToString();

		public int AlertAngle => _alertAngle;

		public string AttackRange => _attackRange.ToString();

		public int AttackAngle => _attackAngle;

		public int SleepChance => _sleepChance;

		public int GuideLine => _guideLine;

		public int Id => _id;

		public R_DesignDgnMobAIRow(byte[] aryBys, ref int iPos)
		{
			_alertRange = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_alertAngle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attackRange = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_attackAngle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sleepChance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_guideLine = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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
