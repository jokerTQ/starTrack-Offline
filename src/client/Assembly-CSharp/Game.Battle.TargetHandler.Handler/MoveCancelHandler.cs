using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class MoveCancelHandler : MoveResetHandlerBase
	{
		public MoveCancelHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnReset(HandlerRequest request)
		{
			_timeLineMng.PreviewCancel();
		}
	}
}
