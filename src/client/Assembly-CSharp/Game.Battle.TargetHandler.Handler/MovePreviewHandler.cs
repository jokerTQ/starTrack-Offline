using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class MovePreviewHandler : PreviewBaseHandler
	{
		public MovePreviewHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_timeLineMng.ShowMovePreview(request.AttackData);
		}
	}
}
