using System;
using Game.Battle.Skill;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSkillTargetRow : IDesignRTRow
	{
		private bool _sMaps;

		private int _select;

		private EnArea _area;

		private int _cast;

		private int _id;

		public SkillTarget SelectTarget;

		public SkillTarget CastTarget;

		public SkillTargetInfo TargetInfo;

		private bool _mbIsAvailable;

		public EnArea Area => _area;

		public int Id => _id;

		public bool SelectMap => _sMaps;

		public R_DesignSkillTargetRow(byte[] aryBys, ref int iPos)
		{
			_sMaps = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_select = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_area = (EnArea)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cast = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			SelectTarget = SkillTarget.Map;
			CastTarget = SkillTarget.Map;
			TargetInfo = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			SelectTarget = RTDesignUtil.RoleTargetForm.GetTarget(_select);
			CastTarget = RTDesignUtil.RoleTargetForm.GetTarget(_cast);
			HandelException();
			TargetInfo = new SkillTargetInfo(this);
		}

		public void Dispose()
		{
			TargetInfo = null;
		}

		private void HandelException()
		{
			if (SelectMap && SelectTarget > SkillTarget.Map)
			{
				throw new Exception($"Can't SelectMap with others case [SelectTarget: {SelectTarget}]");
			}
			if (CastTarget == SkillTarget.Map)
			{
				throw new Exception($"The CastTarget Can't be nothing [CastTarget: {CastTarget}]");
			}
		}
	}
}
