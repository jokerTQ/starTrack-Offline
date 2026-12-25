using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDistrictEventRow : IDesignRTRow
	{
		private int _order;

		private int _map_id;

		private int _city_id;

		private int _district_id;

		private int _quest_id;

		private int _npc_id;

		private int _npc_name_id;

		private int _loc_name;

		private int _npc_icon;

		private int _step_npc_enabled;

		private int _step_npc_closed;

		private int _id;

		public string NpcNameString;

		public string LocNameString;

		private bool _mbIsAvailable;

		public int Order => _order;

		public int Id => _id;

		public int MapID => _map_id;

		public int CityID => _city_id;

		public int DistrictID => _district_id;

		public int QuestID => _quest_id;

		public int NpcID => _npc_id;

		public int NpcNameID => _npc_name_id;

		public int LocNameID => _loc_name;

		public int NpcIcon => _npc_icon;

		public int StepEnabled => _step_npc_enabled;

		public int StepClosed => _step_npc_closed;

		public R_DesignDistrictEventRow(byte[] aryBys, ref int iPos)
		{
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_map_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_district_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_quest_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_npc_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_npc_name_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_loc_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_npc_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_step_npc_enabled = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_step_npc_closed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			NpcNameString = string.Empty;
			LocNameString = string.Empty;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			NpcNameString = RTDesignUtil.TextForm.GetText(NpcNameID);
			LocNameString = RTDesignUtil.TextForm.GetText(LocNameID);
		}

		public void Dispose()
		{
			NpcNameString = null;
			LocNameString = null;
		}
	}
}
