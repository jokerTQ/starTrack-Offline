using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SBreakUICond : BattleConditionBase
	{
		public SBreakUICond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsSBreakUI;
		}
	}
}
