using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCMove : RPCBattleCmdBase
	{
		protected override int EventType => 6;

		protected override bool NeedDeath => true;

		public RPCMove(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			SingletonBase<PlayerBattle>.Instance.Move(base.NowUnit.Property.Order, request.AttackData.FinalPoint);
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			if (base.Type == RPCType.AI)
			{
				_timeLineMng.PreView(GetTarry(20f));
			}
			AddMovePerformCmd(cmd);
		}
	}
}
