using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class ItemPreviewHandler : PreviewBaseHandler
	{
		public ItemPreviewHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_areaCtrl.CurrentArea.GetHitTargets();
			_timeLineMng.ShowItemPreview(base.NowItem);
		}
	}
}
