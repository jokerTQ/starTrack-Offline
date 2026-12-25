using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class TurnEndCond : BattleConditionBase
	{
		public TurnEndCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsPerformEnd;
		}
	}
}
