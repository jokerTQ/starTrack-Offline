using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectMoveCond : BattleConditionBase
	{
		public SelectMoveCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsMoveBtn;
		}
	}
}
