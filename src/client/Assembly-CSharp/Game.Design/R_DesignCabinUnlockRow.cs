using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCabinUnlockRow : IDesignRTRow
	{
		private int _unlockConut;

		private int _playerLevel;

		private int _shipRank;

		private int _unlockPrice;

		private int _id;

		private bool _mbIsAvailable;

		public int UnlockConut => _unlockConut;

		public int PlayerLevel => _playerLevel;

		public int ShipRank => _shipRank;

		public int UnlockPrice => _unlockPrice;

		public int Id => _id;

		public R_DesignCabinUnlockRow(byte[] aryBys, ref int iPos)
		{
			_unlockConut = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_playerLevel = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shipRank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
