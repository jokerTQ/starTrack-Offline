using Game.Battle.Mouse;
using Game.Battle.Mouse.Cursor;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class MoveResetHandlerBase : HandlerBase
	{
		public MoveResetHandlerBase(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected sealed override void OnExcute(HandlerRequest request)
		{
			_mouseInput.MouseStatus = EnMouseStatus.Off;
			if (_mapManager.CurrDrag != null)
			{
				_mapManager.CurrDrag.CancelSelect();
			}
			for (int i = 0; i < request.Answer.Selectable.Count; i++)
			{
				request.Answer.Selectable[i].BeNormal();
			}
			_mapManager.MapShow(isShow: false);
			_cursorCtrl.CursorState(EnCursor.None);
			_cameraCtrl.ChangeState(request.EnCamera);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
			OnReset(request);
		}

		protected abstract void OnReset(HandlerRequest request);
	}
}
