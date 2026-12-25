using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Ranking;

namespace TitanStack
{
	public sealed class PlayerRankingClientCmd : PlayerRankingClientCmdRT
	{
		protected override void Invoke(uint p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerRanking>.Instance.OnClientCmdReceived((RankingRpcReplyCmd)p1, p2, p3);
		}
	}
}
