using System;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCRunaway : RPCBattleCmdBase
	{
		protected override int EventType => 13;

		protected override bool NeedDeath => true;

		public RPCRunaway(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			Log.Error("RPC Send Runaway?! It's Wrong!!");
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			if (base.Type != RPCType.AI)
			{
				Log.Error("Not AI but RPC Receive Runaway?! It's Wrong~~!!");
			}
			AddRunawayPerformCmd(cmd);
		}
	}
}
