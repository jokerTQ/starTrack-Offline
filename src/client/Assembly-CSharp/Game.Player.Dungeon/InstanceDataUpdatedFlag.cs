using System;

namespace Game.Player.Dungeon
{
	[Flags]
	public enum InstanceDataUpdatedFlag
	{
		None = 0,
		Enable = 1,
		Clear = 2,
		IsNew = 4,
		Score = 8
	}
}
