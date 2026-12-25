using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class MoveConfirmHandler : MoveResetHandlerBase
	{
		public MoveConfirmHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnReset(HandlerRequest request)
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
		}
	}
}
