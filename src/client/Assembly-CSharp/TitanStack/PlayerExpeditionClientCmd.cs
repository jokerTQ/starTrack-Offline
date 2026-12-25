using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Expedition;

namespace TitanStack
{
	public sealed class PlayerExpeditionClientCmd : PlayerExpeditionClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerExpedition>.Instance.OnClientCmdReceived((ExpeditionRpcClientCmd)p1, p2, p3);
		}
	}
}
