using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class JointBatWatchCond : BattleConditionBase
	{
		public JointBatWatchCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsJointBatWatch;
		}
	}
}
