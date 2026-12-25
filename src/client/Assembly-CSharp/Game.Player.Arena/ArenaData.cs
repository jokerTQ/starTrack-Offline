using System.Collections.Generic;

namespace Game.Player.Arena
{
	public class ArenaData
	{
		public ArenaPlayerInfo myArenaTeam;

		public ArenaAchievement arenaAchievement;

		public Dictionary<string, ArenaPlayerInfo> antagonists;

		public List<List<ArenaRewardBlock>> rewardBlockList;
	}
}
