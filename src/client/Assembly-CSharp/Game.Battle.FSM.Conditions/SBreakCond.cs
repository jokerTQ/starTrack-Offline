using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SBreakCond : BattleConditionBase
	{
		public SBreakCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsSBreak;
		}
	}
}
