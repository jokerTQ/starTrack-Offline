using Game.Battle.Role;
using Game.Battle.Skill;

namespace Game.Battle
{
	public class ChangeData
	{
		public BattleUnit Current { get; set; }

		public BattleUnit Target { get; set; }

		public SkillInfo Skill { get; set; }
	}
}
