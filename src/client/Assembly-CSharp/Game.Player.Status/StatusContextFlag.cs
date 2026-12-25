using System;

namespace Game.Player.Status
{
	[Flags]
	public enum StatusContextFlag
	{
		Any = 0,
		ClearOnExplorationStarted = 1,
		ShowOnDungeon = 2,
		TickOrEventOnDungeon = 4,
		AddOnDungeon = 8,
		ClearOnDungeonEnded = 0x10,
		AddOnDungeonFloorStarted = 0x20,
		ClearOnDungeonFloorEnded = 0x40,
		ShowOnBattle = 0x80,
		TickOrEventOnBattle = 0x100,
		AddOnBattle = 0x200,
		ClearOnBattleEnded = 0x400,
		ClearOnBattleDeath = 0x800
	}
}
