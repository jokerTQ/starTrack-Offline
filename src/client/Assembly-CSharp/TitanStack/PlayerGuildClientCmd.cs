using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Guild;

namespace TitanStack
{
	public sealed class PlayerGuildClientCmd : PlayerGuildClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerGuild>.Instance.OnClientCmdReceived((GuildRpcClientCmd)p1, p2, p3);
		}
	}
}
