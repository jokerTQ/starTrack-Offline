using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.LimitedReward;

namespace TitanStack
{
	public sealed class PlayerLimitedRewardClientCmd : PlayerLimitedRewardClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerLimitedReward>.Instance.OnClientCmdReceived((LimitedRewardRpcReplyCmd)p1, p2, p3, p4);
		}
	}
}
