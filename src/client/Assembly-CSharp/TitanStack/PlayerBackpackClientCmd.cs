using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Backpack;

namespace TitanStack
{
	public sealed class PlayerBackpackClientCmd : PlayerBackpackClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerBackpack>.Instance.OnClientCmdReceived((BackpackRpcCmd)p1, p2, p3, p4);
		}
	}
}
