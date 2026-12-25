using Game.Core.Design;
using Game.Player.Role;

namespace Game.Design
{
	public struct R_DesignRoleShopRow : IDesignRTRow
	{
		private int _sort;

		private int _roleID;

		private int _itemID;

		private int _itemCount;

		private int CondQuestID;

		private int _descriptID;

		private int _notify;

		private int _id;

		private bool _mbIsAvailable;

		public int Sort => _sort;

		public int RoleID => _roleID;

		public int ItemID => _itemID;

		public int ItemCount => _itemCount;

		public int DescriptID => _descriptID;

		public int Id => _id;

		public int RowCondQuestID => CondQuestID;

		public RoleShopNotifierFlag Notify => (RoleShopNotifierFlag)_notify;

		public R_DesignRoleShopRow(byte[] aryBys, ref int iPos)
		{
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_roleID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			CondQuestID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_descriptID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_notify = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
