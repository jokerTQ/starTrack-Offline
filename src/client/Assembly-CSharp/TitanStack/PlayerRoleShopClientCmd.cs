using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.RoleShop;

namespace TitanStack
{
	public sealed class PlayerRoleShopClientCmd : PlayerRoleShopClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerRoleShop>.Instance.OnClientCmdReceived((RoleShopRpcClientCmd)p1, p2, p3);
		}
	}
}
