using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common.FSM;

namespace Game.Battle.SelectStrategy
{
	public class SelectUnit : SelectBase
	{
		public SelectUnit(StateUserData userData)
			: base(userData)
		{
		}

		protected override SelectAnswer OnGetAnser()
		{
			List<BattleUnit> skillTargets = SkillTargetUtil.GetSkillTargets(base.NowUnit, _unitManager.Units, base.NowSkill.TargetInfo.Select);
			skillTargets = FilterSelectUnits(skillTargets, base.NowSkill.TargetInfo.Select);
			if (base.NowSkill.Type != EnType.Attack)
			{
				skillTargets = CheckInRng(skillTargets);
			}
			List<BattleUnit> unselectUnit = GetUnselectUnit(skillTargets);
			List<MapTile> unitsTiles = GetUnitsTiles(skillTargets);
			MapTile closestTile = GetClosestTile(skillTargets);
			return new SelectAnswer(unitsTiles, unselectUnit, closestTile);
		}

		private List<BattleUnit> FilterSelectUnits(List<BattleUnit> selects, SkillTarget target)
		{
			List<BattleUnit> list = new List<BattleUnit>(selects);
			if (SkillTargetUtil.HasFlag(target, SkillTarget.EnemyTeam))
			{
				for (int i = 0; i < selects.Count; i++)
				{
					if (selects[i].IsInvisible)
					{
						list.Remove(selects[i]);
					}
				}
			}
			return list;
		}

		private List<BattleUnit> CheckInRng(List<BattleUnit> units)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			for (int i = 0; i < units.Count; i++)
			{
				if (_mapManager.GetAttackPath(base.NowUnit, units[i], base.NowUnit.CurrRng).CanHit)
				{
					list.Add(units[i]);
				}
			}
			return list;
		}
	}
}
