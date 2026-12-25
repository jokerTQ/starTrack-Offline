using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class FleePreviewHandler : PreviewBaseHandler
	{
		public FleePreviewHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_timeLineMng.ShowFleePreview();
		}
	}
}
