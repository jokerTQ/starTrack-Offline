using Game.Core.Common.FSM;

namespace Game.Battle.Situation.Handler
{
	public class NerfSituation : SituationBase
	{
		public NerfSituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.Unactionable;
		}

		protected override void OnHandle()
		{
			_condParams.IsAI = true;
		}
	}
}
