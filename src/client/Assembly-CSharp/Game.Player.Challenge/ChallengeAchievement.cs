using System.Collections.Generic;

namespace Game.Player.Challenge
{
	public class ChallengeAchievement
	{
		public int rank;

		public int highScore;

		public int battleCnt;

		public int rewardsGot;

		public int totalDamage;

		public int cashCount;

		public int resetCount;

		public int guildTotal;

		public string challengeKey;

		public Dictionary<string, ChallengeRanking> rankingTop;

		public Dictionary<string, ChallengeRanking> rankingFriend;

		public Dictionary<string, ChallengeRanking> rankingGuild;

		public ChallengeAchievement()
		{
			rank = 0;
			highScore = 0;
			battleCnt = 0;
			rewardsGot = 0;
			totalDamage = 0;
			cashCount = 0;
			resetCount = 0;
			guildTotal = 0;
			challengeKey = string.Empty;
			rankingTop = new Dictionary<string, ChallengeRanking>();
			rankingFriend = new Dictionary<string, ChallengeRanking>();
			rankingGuild = new Dictionary<string, ChallengeRanking>();
		}
	}
}
