using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class GameStartCond : BattleConditionBase
	{
		public GameStartCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsGameStart;
		}
	}
}
