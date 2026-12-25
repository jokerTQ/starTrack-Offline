using Game.Core.Common.FSM;

namespace Game.Battle.Situation.Handler
{
	public class AISituation : SituationBase
	{
		public AISituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.GameTeam == EnTeam.Enemy;
		}

		protected override void OnHandle()
		{
			_condParams.IsAI = true;
		}
	}
}
