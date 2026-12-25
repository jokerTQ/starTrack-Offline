using Game.Core.Design;
using TitanUtil;

namespace Game.Design
{
	public struct R_DesignShowOffRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ARGTYPE = 5;

		private int _sysMsg;

		private int[] _argType;

		private int _id;

		private bool _mbIsAvailable;

		public int SysMsg => _sysMsg;

		public int[] ArgType => _argType;

		public int Id => _id;

		public R_DesignShowOffRow(byte[] aryBys, ref int iPos)
		{
			_sysMsg = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_argType = new int[5];
			for (int i = 0; i < _argType.Length; i++)
			{
				_argType[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (!RTDesignUtil.TextForm.HasRow(SysMsg))
			{
				Log.Warn("Invalid text ID {0} detected", SysMsg);
			}
		}

		public void Dispose()
		{
		}
	}
}
