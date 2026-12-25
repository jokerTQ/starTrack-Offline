using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCATBonus : RPCBattleCmdBase
	{
		protected override int EventType => 10;

		protected override bool NeedDeath => false;

		public RPCATBonus(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			if (BR.GDeveLogBattle)
			{
				Debug.Log("-----------send start turn rpc");
			}
			SingletonBase<PlayerBattle>.Instance.StartTurn();
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
		}
	}
}
