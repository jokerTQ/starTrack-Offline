using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectStandbyCond : BattleConditionBase
	{
		public SelectStandbyCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsStandbyBtn;
		}
	}
}
