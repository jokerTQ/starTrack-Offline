using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class SelectArtCond : BattleConditionBase
	{
		public SelectArtCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsArtBtn;
		}
	}
}
