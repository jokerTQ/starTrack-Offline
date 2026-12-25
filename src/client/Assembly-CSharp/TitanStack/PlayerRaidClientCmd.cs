using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Raid;

namespace TitanStack
{
	public sealed class PlayerRaidClientCmd : PlayerRaidClientCmdRT
	{
		protected override void Invoke(int p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerRaid>.Instance.OnClientCmdReceived((RaidRpcReplyCmd)p1, p2, p3);
		}
	}
}
