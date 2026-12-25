using System;

namespace Game.Player.Role
{
	[Flags]
	public enum RoleShopNotifierFlag
	{
		None = 0,
		GetSoul = 1,
		CanExchange = 2,
		CanUseCommon = 4,
		CanUseProCommon = 8
	}
}
