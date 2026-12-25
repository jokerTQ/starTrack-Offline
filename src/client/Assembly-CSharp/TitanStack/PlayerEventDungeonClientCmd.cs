using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.EventDungeon;

namespace TitanStack
{
	public sealed class PlayerEventDungeonClientCmd : PlayerEventDungeonClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerEventDungeon>.Instance.OnClientCmdReceived((EventDungeonRpcCmd)p1, p2, p3, p4);
		}
	}
}
