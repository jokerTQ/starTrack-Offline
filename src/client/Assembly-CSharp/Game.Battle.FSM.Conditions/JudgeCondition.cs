using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class JudgeCondition : BattleConditionBase
	{
		public JudgeCondition(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsJudge;
		}
	}
}
