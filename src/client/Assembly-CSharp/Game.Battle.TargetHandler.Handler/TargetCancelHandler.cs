using Game.Battle.Mouse.Cursor;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class TargetCancelHandler : HandlerBase
	{
		public TargetCancelHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected sealed override void OnExcute(HandlerRequest request)
		{
			_cursorCtrl.CursorState(EnCursor.None);
			_areaCtrl.CurrentArea.HideMask();
			_areaCtrl.HideCurrArea();
			_panelBattle.RoleName.Hide();
		}
	}
}
