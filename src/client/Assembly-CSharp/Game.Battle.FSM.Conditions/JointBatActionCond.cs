using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class JointBatActionCond : BattleConditionBase
	{
		public JointBatActionCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsJointBatAction;
		}
	}
}
