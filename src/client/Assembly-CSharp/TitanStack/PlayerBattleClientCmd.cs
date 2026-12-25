using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;

namespace TitanStack
{
	public sealed class PlayerBattleClientCmd : PlayerBattleClientCmdRT
	{
		protected override void Invoke(uint p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerBattle>.Instance.OnClientCmdReceived((BattleRpcClientCmd)p1, p2, p3);
		}
	}
}
