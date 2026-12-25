using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectItemCond : BattleConditionBase
	{
		public SelectItemCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsItemBtn;
		}
	}
}
