using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCContinue : RPCBattleCmdBase
	{
		protected override int EventType => 11;

		protected override bool NeedDeath => false;

		public RPCContinue(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			SingletonBase<PlayerBattle>.Instance.Continue();
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AddAttackPerformCmd(cmd.battleAttackInfo[i]);
			}
			AddRestartPerformCmd();
		}
	}
}
