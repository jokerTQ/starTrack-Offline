using System;

namespace Game.Common.Checker
{
	[Flags]
	public enum CheckType
	{
		None = 0,
		Energy = 1,
		Item = 2,
		Backpack = 4,
		Role = 8,
		Mail = 0x10
	}
}
