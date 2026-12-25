using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class GameWinCond : BattleConditionBase
	{
		public GameWinCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsWin;
		}
	}
}
