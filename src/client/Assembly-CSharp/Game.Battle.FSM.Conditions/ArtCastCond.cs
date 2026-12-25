using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public class ArtCastCond : BattleConditionBase
	{
		public ArtCastCond(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool OnCheckCondition()
		{
			return _condParams.IsArtCast;
		}
	}
}
