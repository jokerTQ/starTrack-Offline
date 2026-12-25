using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCFlee : RPCBattleCmdBase
	{
		protected override int EventType => 4;

		protected override bool NeedDeath => !SingletonBase<PlayerBattle>.Instance.IsRetreat;

		public RPCFlee(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			SingletonBase<PlayerBattle>.Instance.Retreat();
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
		}
	}
}
