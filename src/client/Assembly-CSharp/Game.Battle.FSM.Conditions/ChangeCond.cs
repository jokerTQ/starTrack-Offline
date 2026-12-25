using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class ChangeCond : BattleConditionBase
	{
		public ChangeCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsChangeBtn;
		}
	}
}
