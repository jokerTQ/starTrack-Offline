using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Session;

namespace TitanStack
{
	public sealed class PlayerSessionClientCmd : PlayerSessionClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerSession>.Instance.OnClientCmdReceived((SessionRpcCmd)p1, p2, p3, p4);
		}
	}
}
