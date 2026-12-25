using Game.Core.Design;
using Game.Core.Util;
using Game.Player.Status;

namespace Game.Design
{
	public struct R_DesignStatusContextRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__FLAGS = 12;

		private bool[] _flags;

		private int _id;

		public StatusContextFlag ContextFlags;

		private bool _mbIsAvailable;

		public int Id => _id;

		public R_DesignStatusContextRow(byte[] aryBys, ref int iPos)
		{
			_flags = new bool[12];
			for (int i = 0; i < _flags.Length; i++)
			{
				_flags[i] = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ContextFlags = StatusContextFlag.Any;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 12; i++)
			{
				DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ContextFlags = (StatusContextFlag)BitwiseFlagHelper.ToValue(_flags);
		}

		public void Dispose()
		{
			_flags = null;
		}
	}
}
