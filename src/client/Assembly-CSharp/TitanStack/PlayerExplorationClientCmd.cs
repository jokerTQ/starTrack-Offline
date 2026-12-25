using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Exploration;

namespace TitanStack
{
	public sealed class PlayerExplorationClientCmd : PlayerExplorationClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerExploration>.Instance.OnClientCmdReceived((ExplorationRpcClientCmd)p1, p2, p3);
		}
	}
}
