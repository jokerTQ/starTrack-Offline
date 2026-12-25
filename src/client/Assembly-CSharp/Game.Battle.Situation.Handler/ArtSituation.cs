using Game.Core.Common.FSM;

namespace Game.Battle.Situation.Handler
{
	public class ArtSituation : SituationBase
	{
		public ArtSituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.IsSpell;
		}

		protected override void OnHandle()
		{
			_condParams.IsArtCast = true;
		}
	}
}
