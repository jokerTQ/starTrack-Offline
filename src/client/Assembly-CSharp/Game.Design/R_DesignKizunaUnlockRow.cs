using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignKizunaUnlockRow : IDesignRTRow
	{
		private int _roleRarity;

		private int _unlockCount;

		private int _id;

		private bool _mbIsAvailable;

		public int RoleRarity => _roleRarity;

		public int UnlockCount => _unlockCount;

		public int Id => _id;

		public R_DesignKizunaUnlockRow(byte[] aryBys, ref int iPos)
		{
			_roleRarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
