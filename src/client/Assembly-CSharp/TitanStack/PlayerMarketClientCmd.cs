using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Market;

namespace TitanStack
{
	public sealed class PlayerMarketClientCmd : PlayerMarketClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerMarket>.Instance.OnClientCmdReceived((RoleMarketRpcClientCmd)p1, p2, p3);
		}
	}
}
