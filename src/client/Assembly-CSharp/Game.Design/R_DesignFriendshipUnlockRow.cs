using System;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignFriendshipUnlockRow : IDesignRTRow
	{
		private int _role_id;

		private int _replace_craft_group;

		private int _relation_lv;

		private int _bonus_type;

		private int _bonus;

		private int _cost_id;

		private int _avg_id;

		private int _id;

		private bool _mbIsAvailable;

		public int Bonus => _bonus;

		public int Id => _id;

		public int RoleID => _role_id;

		public int ReplaceCraftGroup => _replace_craft_group;

		public int RelationLv => _relation_lv;

		public int BonusType => _bonus_type;

		public int CostID => _cost_id;

		public int AVGID => _avg_id;

		public R_DesignFriendshipUnlockRow(byte[] aryBys, ref int iPos)
		{
			_role_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_replace_craft_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_relation_lv = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_bonus_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_bonus = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cost_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avg_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			if (_bonus_type == 0)
			{
				throw new Exception($"bonus type can not be 0, row id = {Id}");
			}
			if (_bonus_type == 2 && _replace_craft_group == 0)
			{
				throw new Exception($"bonus type = {_bonus_type}, the repalce craft can not be 0, row id = {Id}");
			}
		}

		public void Dispose()
		{
		}
	}
}
