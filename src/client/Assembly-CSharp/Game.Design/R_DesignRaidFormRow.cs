using Game.Common;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignRaidFormRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__AP = 3;

		private const byte C_FIELD_LEN__MOBGROUP = 3;

		private const byte C_FIELD_LEN__BOXWIN = 3;

		private int _stageName;

		private int[] _ap;

		private int[] _mobGroup;

		private int[] _boxWin;

		private int _id;

		private bool _mbIsAvailable;

		public int[] Ap => _ap;

		public int[] MobGroup => _mobGroup;

		public int[] BoxWin => _boxWin;

		public int Id => _id;

		public R_DesignRaidFormRow(byte[] aryBys, ref int iPos)
		{
			_stageName = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ap = new int[3];
			for (int i = 0; i < _ap.Length; i++)
			{
				_ap[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_mobGroup = new int[3];
			for (int j = 0; j < _mobGroup.Length; j++)
			{
				_mobGroup[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_boxWin = new int[3];
			for (int k = 0; k < _boxWin.Length; k++)
			{
				_boxWin[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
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
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 3; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 3; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public string GetStageName()
		{
			return CommonUtil.GetText(_stageName);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
		}
	}
}
