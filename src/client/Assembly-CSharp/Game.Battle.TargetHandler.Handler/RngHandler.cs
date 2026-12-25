using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class RngHandler : HandlerBase
	{
		public RngHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_rngCtrl.AddRngToUnit(base.NowUnit, request.Rng);
		}
	}
}
