using Game.Core.Design;
using Game.Core.Util;
using Game.Player.Role;

namespace Game.Design
{
	public struct R_DesignRoleConsumeContextRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__FLAGS = 4;

		private bool[] _flags;

		private int _id;

		public RoleConsumeContextFlag ContextFlags;

		private bool _mbIsAvailable;

		public int Id => _id;

		public R_DesignRoleConsumeContextRow(byte[] aryBys, ref int iPos)
		{
			_flags = new bool[4];
			for (int i = 0; i < _flags.Length; i++)
			{
				_flags[i] = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ContextFlags = RoleConsumeContextFlag.Any;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 4; i++)
			{
				DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ContextFlags = (RoleConsumeContextFlag)BitwiseFlagHelper.ToValue(_flags);
		}

		public void Dispose()
		{
			_flags = null;
		}
	}
}
