using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class PlayerCond : BattleConditionBase
	{
		public PlayerCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsPlayer;
		}
	}
}
