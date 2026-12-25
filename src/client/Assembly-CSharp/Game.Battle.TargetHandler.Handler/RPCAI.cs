using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCAI : RPCBase
	{
		protected override int EventType => 0;

		public RPCAI(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			if (SingletonBase<PlayerBattle>.Instance.IsMyTurn())
			{
				base.NowUnit.ResetCheerUp();
				SingletonBase<PlayerBattle>.Instance.RequestAction();
			}
		}

		protected override void OnRPCReceive(BattleEvent e)
		{
			Log.Error("RPC AI Receive ?! It's Wrong!!");
		}
	}
}
