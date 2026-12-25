using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Trigger;

namespace TitanStack
{
	public sealed class PlayerTriggerClientCmd : PlayerTriggerClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2)
		{
			SingletonBase<PlayerTrigger>.Instance.OnClientCmdReceived((TriggerRpcClientCmd)p1, p2);
		}
	}
}
