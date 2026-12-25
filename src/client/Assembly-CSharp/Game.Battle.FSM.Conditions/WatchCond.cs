using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class WatchCond : BattleConditionBase
	{
		public WatchCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsWatchBtn;
		}
	}
}
