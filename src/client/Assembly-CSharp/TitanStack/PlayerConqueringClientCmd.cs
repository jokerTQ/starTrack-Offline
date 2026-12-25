using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Conquering;

namespace TitanStack
{
	public sealed class PlayerConqueringClientCmd : PlayerConqueringClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerConquering>.Instance.OnClientCmdReceived((ConqueringRpcReplyCmd)p1, p2, p3, p4);
		}
	}
}
