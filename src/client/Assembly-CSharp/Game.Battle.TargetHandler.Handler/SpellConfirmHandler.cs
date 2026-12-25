using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class SpellConfirmHandler : ResetHandlerBase
	{
		public SpellConfirmHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnReset(HandlerRequest request)
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
			_areaCtrl.CurrentArea.StopMask();
			_areaCtrl.RemoveCurrArea();
		}
	}
}
