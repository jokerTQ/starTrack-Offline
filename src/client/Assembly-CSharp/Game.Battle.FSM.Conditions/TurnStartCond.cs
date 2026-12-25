using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class TurnStartCond : BattleConditionBase
	{
		public TurnStartCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsTurnStart;
		}
	}
}
