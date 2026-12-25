using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Arena;

namespace TitanStack
{
	public sealed class PlayerArenaClientCmd : PlayerArenaClientCmdRT
	{
		protected override void Invoke(uint p1, uint p2, List<int> p3, List<string> p4)
		{
			SingletonBase<PlayerArena>.Instance.OnClientCmdReceived((ArenaRpcClientCmd)p1, p2, p3, p4);
		}
	}
}
