using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCStartStatus : RPCBattleCmdBase
	{
		protected override int EventType => 15;

		protected override bool NeedDeath => false;

		public RPCStartStatus(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			SingletonBase<PlayerBattle>.Instance.OpeningSkill();
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AddAttackPerformCmd(cmd.battleAttackInfo[i]);
			}
		}
	}
}
