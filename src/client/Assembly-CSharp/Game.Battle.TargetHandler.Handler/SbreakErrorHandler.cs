using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class SbreakErrorHandler : HandlerBase
	{
		public SbreakErrorHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			if (request.CurrTile == null || request.AttackData == null)
			{
				BattleRpcErrorEventArgs battleRpcErrorEventArgs = new BattleRpcErrorEventArgs();
				battleRpcErrorEventArgs.Errno = BattleRpcErrno.DataNotMatch;
				SingletonBase<PlayerBattle>.Instance.Event.Dispatch(65535, new BattleEvent(battleRpcErrorEventArgs));
			}
		}
	}
}
