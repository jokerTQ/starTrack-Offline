using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Core.Common.FSM;

namespace Game.Battle.Skill
{
	public class SkillAreaCollider
	{
		private MapManager MapManager;

		private SkillAreaSpec Spec;

		private BattleUnit Caster => Spec.Caster;

		private EnArea Area => Spec.Skill.TargetInfo.Area;

		public SkillAreaCollider(StateUserData userData, SkillAreaSpec spec)
		{
			MapManager = userData.Get<MapManager>("MapManager");
			Spec = spec;
		}

		public List<BattleUnit> GetHitTarget(IArea spellObject)
		{
			return MapManager.FilterUnitsOutsideAttackArea(Spec.Opponents, Area, Caster, spellObject.AreaPoint);
		}
	}
}
