using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignItemSettingRow : IDesignRTRow
	{
		private int _battle_group;

		private int _backpack_group;

		private int _storage_group;

		private int _id;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int BattleGroup => _battle_group;

		public int BackpackGroup => _backpack_group;

		public int StorageGroup => _storage_group;

		public R_DesignItemSettingRow(byte[] aryBys, ref int iPos)
		{
			_battle_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_backpack_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storage_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
