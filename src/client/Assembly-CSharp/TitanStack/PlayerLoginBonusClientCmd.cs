using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.LoginBonus;

namespace TitanStack
{
	public sealed class PlayerLoginBonusClientCmd : PlayerLoginBonusClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerLoginBonus>.Instance.OnClientCmdReceived((LoginBonusRpcCmd)p1, p2, p3, p4);
		}
	}
}
