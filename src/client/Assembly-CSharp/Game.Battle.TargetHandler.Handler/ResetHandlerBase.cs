using System.Collections.Generic;
using Game.Battle.Mouse;
using Game.Battle.Mouse.Cursor;
using Game.Battle.Role;
using Game.Battle.Role.Doll;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class ResetHandlerBase : HandlerBase
	{
		public ResetHandlerBase(StateUserData userData, params HandlerConditionBase[] conditions)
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
			_mapManager.HideValidRange();
			_mapManager.MapShow(isShow: false);
			_cursorCtrl.CursorState(EnCursor.None);
			_rngCtrl.RemoveRng();
			_cameraCtrl.ChangeState(request.EnCamera);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
			for (int i = 0; i < request.Answer.Unselectables.Count; i++)
			{
				request.Answer.Unselectables[i].Doll.RemoveMask(EnMask.BeGray);
			}
			_panelBattle.RoleName.Hide();
			ResetHpBar();
			OnReset(request);
		}

		private void ResetHpBar()
		{
			List<BattleUnit> units = _unitManager.Units;
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				if (units[i].Property.Data.appear)
				{
					_panelBattle.BattleHpBarCtrl.HideHpBar(units[i]);
				}
			}
		}

		protected abstract void OnReset(HandlerRequest request);
	}
}
