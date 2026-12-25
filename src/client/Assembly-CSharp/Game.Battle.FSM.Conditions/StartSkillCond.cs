using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class StartSkillCond : BattleConditionBase
	{
		public StartSkillCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsStartSkill;
		}
	}
}
