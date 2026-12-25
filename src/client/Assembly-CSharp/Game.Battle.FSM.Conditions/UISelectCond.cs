using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class UISelectCond : BattleConditionBase
	{
		public UISelectCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsUISelect;
		}
	}
}
