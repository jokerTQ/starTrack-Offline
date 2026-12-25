using Game.Core.Common.FSM;

namespace Game.Battle.Situation.Handler
{
	public class PlayerSituation : SituationBase
	{
		public PlayerSituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.GameTeam == EnTeam.Player;
		}

		protected override void OnHandle()
		{
			_condParams.IsPlayer = true;
		}
	}
}
