using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Status;

namespace TitanStack
{
	public sealed class PlayerStatusClientCmd : PlayerStatusClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerStatus>.Instance.OnClientCmdReceived((StatusRpcClientCmd)p1, p2, p3);
		}
	}
}
