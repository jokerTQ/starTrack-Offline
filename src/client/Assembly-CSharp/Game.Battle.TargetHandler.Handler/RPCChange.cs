using System;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCChange : RPCBattleCmdBase
	{
		protected override int EventType => 16;

		protected override bool NeedDeath => false;

		public RPCChange(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			if (base.NowUnit != null)
			{
				base.NowUnit.ResetCheerUp();
			}
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			if (base.Request.DeathChange)
			{
				AddChangePerformCmd(cmd);
			}
		}
	}
}
