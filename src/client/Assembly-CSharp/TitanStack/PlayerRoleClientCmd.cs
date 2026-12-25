using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Role;

namespace TitanStack
{
	public sealed class PlayerRoleClientCmd : PlayerRoleClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerRole>.Instance.OnClientCmdReceived((RoleRpcClientCmd)p1, p2, p3);
		}
	}
}
