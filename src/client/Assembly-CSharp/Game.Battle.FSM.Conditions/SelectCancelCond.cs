using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectCancelCond : BattleConditionBase
	{
		public SelectCancelCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsCancel;
		}
	}
}
