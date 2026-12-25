using Game.Battle.Skill;
using Game.Core.Common.FSM;

namespace Game.Battle.SelectStrategy
{
	public class SelectStrategyCtrl
	{
		private SelectBase Map { get; set; }

		private SelectBase Unit { get; set; }

		public SelectAnswer this[SkillTarget target]
		{
			get
			{
				if (target == SkillTarget.Map)
				{
					return Map.GetAnser();
				}
				return Unit.GetAnser();
			}
		}

		public SelectStrategyCtrl(StateUserData userData)
		{
			Map = new SelectMap(userData);
			Unit = new SelectUnit(userData);
		}
	}
}
