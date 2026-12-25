namespace Game.Player.Arena
{
	public class ArenaAchievement
	{
		public string groupID;

		public int themeTextID;

		public int rank;

		public int honorScore;

		public int rankRate;

		public int battleCnt;

		public int lastRank;

		public int lastScore;

		public int wonSelf;

		public int lostSelf;

		public int wonDefense;

		public int lostDefense;

		public int fightTimes;

		public int[] plusRoleGroup;

		public int[] banRoleGroup;

		public ArenaAchievement()
		{
			groupID = "0";
			themeTextID = 0;
			rank = 0;
			honorScore = 0;
			wonSelf = 0;
			lostSelf = 0;
			wonDefense = 0;
			lostDefense = 0;
			rankRate = 0;
			battleCnt = 0;
			lastRank = 0;
			lastScore = 0;
			fightTimes = 0;
		}
	}
}
