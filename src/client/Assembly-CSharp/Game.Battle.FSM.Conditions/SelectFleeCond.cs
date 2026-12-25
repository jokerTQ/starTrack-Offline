using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectFleeCond : BattleConditionBase
	{
		public SelectFleeCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsFleeBtn;
		}
	}
}
