using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.StarStone;

namespace TitanStack
{
	public sealed class PlayerStarStoneClientCmd : PlayerStarStoneClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerStarStone>.Instance.OnClientCmdReceived((StarStoneCleintRpcCmd)p1, p2, p3);
		}
	}
}
