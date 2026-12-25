using Game.Core.Common.FSM;

namespace Game.Battle.Situation.Handler
{
	public class SBreakSituation : SituationBase
	{
		public SBreakSituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			return base.NowUnit.IsSBreak;
		}

		protected override void OnHandle()
		{
			_condParams.IsSBreak = true;
		}
	}
}
