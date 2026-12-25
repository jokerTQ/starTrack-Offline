using System;

namespace Game.Battle.Skill
{
	[Flags]
	public enum SkillTarget
	{
		Map = 0,
		Self = 1,
		SelfDeath = 2,
		SelfTeam = 4,
		SelfTeamDeaths = 8,
		SelfTeamSubstitute = 0x10,
		SelfTeamDeathSubstitute = 0x20,
		EnemyTeam = 0x40,
		EnemyTeamSubstitute = 0x80,
		DungeonPlayer = 0x100
	}
}
