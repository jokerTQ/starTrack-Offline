using Game.Battle;
using Game.Core.Design;
using Game.Player.Role;

namespace Game.Design
{
	public struct R_DesignFactionRelationRow : IDesignRTRow
	{
		private EnTeam _faction;

		private EnTeam _targetFaction;

		private FactionRelation _relation;

		private int _id;

		private bool _mbIsAvailable;

		public EnTeam Faction => _faction;

		public EnTeam TargetFaction => _targetFaction;

		public FactionRelation Relation => _relation;

		public int Id => _id;

		public R_DesignFactionRelationRow(byte[] aryBys, ref int iPos)
		{
			_faction = (EnTeam)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_targetFaction = (EnTeam)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_relation = (FactionRelation)DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
