using System;

namespace Game.Player.Role
{
	[Flags]
	public enum RoleCatalyst
	{
		None = 0,
		UpgradeBonusChance = 1,
		UpgradeCraft = 2,
		AuraCraft = 4,
		AttrBonus = 8,
		Legend = 0x10
	}
}
