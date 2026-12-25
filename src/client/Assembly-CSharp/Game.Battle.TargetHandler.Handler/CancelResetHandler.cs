using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class CancelResetHandler : ResetHandlerBase
	{
		public CancelResetHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnReset(HandlerRequest request)
		{
			_areaCtrl.CurrentArea.StopMask();
			_areaCtrl.RemoveCurrArea();
			_timeLineMng.PreviewCancel();
		}
	}
}
