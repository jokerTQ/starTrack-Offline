using System;

namespace Game.Battle.Board
{
	[Flags]
	public enum BbLayerKind
	{
		None = 0,
		Deployment = 1,
		Enemies = 2,
		Obstacles = 4,
		Players = 8,
		Victory = 0x10
	}
}
