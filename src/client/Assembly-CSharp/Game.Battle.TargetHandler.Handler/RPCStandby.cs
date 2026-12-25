using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCStandby : RPCBattleCmdBase
	{
		protected override int EventType => 7;

		protected override bool NeedDeath => true;

		public RPCStandby(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			SingletonBase<PlayerBattle>.Instance.Wait();
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			if (base.Type == RPCType.AI)
			{
				_timeLineMng.PreView(GetTarry(20f));
			}
		}
	}
}
