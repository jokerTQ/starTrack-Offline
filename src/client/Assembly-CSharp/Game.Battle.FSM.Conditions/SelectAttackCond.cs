using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectAttackCond : BattleConditionBase
	{
		public SelectAttackCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsAttackBtn;
		}
	}
}
