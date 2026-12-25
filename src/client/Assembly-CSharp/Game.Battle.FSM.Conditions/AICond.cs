using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class AICond : BattleConditionBase
	{
		public AICond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsAI;
		}
	}
}
