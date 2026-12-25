using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class GameLoseCond : BattleConditionBase
	{
		public GameLoseCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsLose;
		}
	}
}
