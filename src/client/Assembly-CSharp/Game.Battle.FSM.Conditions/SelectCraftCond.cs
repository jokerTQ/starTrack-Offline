using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectCraftCond : BattleConditionBase
	{
		public SelectCraftCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsCraftBtn;
		}
	}
}
