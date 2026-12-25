using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class PerformCond : BattleConditionBase
	{
		public PerformCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsPerform;
		}
	}
}
