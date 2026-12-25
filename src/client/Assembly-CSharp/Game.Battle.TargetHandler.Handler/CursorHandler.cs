using Game.Battle.Mouse.Cursor;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class CursorHandler : HandlerBase
	{
		public CursorHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			if (request.CurrTile == null || request.AttackData == null)
			{
				_cursorCtrl.CursorState(EnCursor.None);
			}
			else if (base.NowSkill.TargetInfo.SelectMap)
			{
				_cursorCtrl.MoveState(request.AttackData.CanHit);
				_cursorCtrl.FollowTarget(request.CurrTile.transform);
			}
			else
			{
				_cursorCtrl.AtkState(request.AttackData.CanHit);
				_cursorCtrl.FollowTarget(request.CurrTile.Data.Unit.Doll.TopHP);
			}
		}
	}
}
