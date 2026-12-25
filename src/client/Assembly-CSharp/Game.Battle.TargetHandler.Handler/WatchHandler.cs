using Game.Battle.Mouse;
using Game.Core.Common.FSM;
using Game.Core.Extension;

namespace Game.Battle.TargetHandler.Handler
{
	public class WatchHandler : HandlerBase
	{
		private HandlerRequest Request { get; set; }

		public WatchHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			Request = request;
			_mouseInput.MouseStatus = EnMouseStatus.Off;
			request.BeganSendRPC.SafeInvoke();
			_panelBattle.BattleHpBarCtrl.HideHpBar(request.CurrTile.Data.Unit);
			_panelBattle.Watch.CallBack = OnClose;
			_panelBattle.Watch.Show(request.CurrTile.Data.Unit);
		}

		private void OnClose()
		{
			_panelBattle.Watch.CallBack = null;
			Request.OnRPCEndCB.SafeInvoke();
			_mouseInput.MouseStatus = EnMouseStatus.On;
		}
	}
}
