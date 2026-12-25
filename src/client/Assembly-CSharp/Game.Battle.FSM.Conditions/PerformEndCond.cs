using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class PerformEndCond : BattleConditionBase
	{
		public PerformEndCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsPerformEnd;
		}
	}
}
