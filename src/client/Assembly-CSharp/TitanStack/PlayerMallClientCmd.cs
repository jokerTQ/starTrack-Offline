using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Mall;

namespace TitanStack
{
	public sealed class PlayerMallClientCmd : PlayerMallClientCmdRT
	{
		protected override void Invoke(int p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerMall>.Instance.OnClientCmdReceived((MallRpcReplyCmd)p1, p2, p3);
		}
	}
}
