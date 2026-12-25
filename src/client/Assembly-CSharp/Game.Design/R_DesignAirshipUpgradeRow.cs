using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAirshipUpgradeRow : IDesignRTRow
	{
		private int _shipRank;

		private int _shipModel;

		private int _upgradePrice;

		private int _upgradeRef;

		private int _crewCount;

		private int _storageCount;

		private int _conserveCount;

		private int _backpackCount;

		private int _moraleCount;

		private int _id;

		private bool _mbIsAvailable;

		public int ShipRank => _shipRank;

		public int ShipModel => _shipModel;

		public int UpgradePrice => _upgradePrice;

		public int UpgradeRef => _upgradeRef;

		public int CrewCount => _crewCount;

		public int StorageCount => _storageCount;

		public int ConserveCount => _conserveCount;

		public int Id => _id;

		public int BackpackConut => _backpackCount;

		public int Morale => _moraleCount;

		public R_DesignAirshipUpgradeRow(byte[] aryBys, ref int iPos)
		{
			_shipRank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shipModel = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradePrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradeRef = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_crewCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storageCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_conserveCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_backpackCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_moraleCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
