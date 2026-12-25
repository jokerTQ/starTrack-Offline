using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Shop;

namespace TitanStack
{
	public sealed class PlayerShopClientCmd : PlayerShopClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerShop>.Instance.OnClientCmdReceived((ShopRpcClientCmd)p1, p2, p3);
		}
	}
}
