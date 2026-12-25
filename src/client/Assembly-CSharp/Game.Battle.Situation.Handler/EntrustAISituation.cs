using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.Situation.Handler
{
	public class EntrustAISituation : SituationBase
	{
		public EntrustAISituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.GameTeam == EnTeam.Player && SingletonBase<PlayerBattle>.Instance.IsEntrustAI;
		}

		protected override void OnHandle()
		{
			_condParams.IsAI = true;
		}
	}
}
