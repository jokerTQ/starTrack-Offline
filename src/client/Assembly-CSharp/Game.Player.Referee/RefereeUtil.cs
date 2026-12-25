using Game.Design;

namespace Game.Player.Referee
{
	public class RefereeUtil
	{
		public static int GetNextRewardLevel(RefereeInfo data, int playerLevel)
		{
			int previousRewardLevel = RTDesignUtil.TutorForm.GetPreviousRewardLevel(playerLevel);
			int num = int.Parse(data.state);
			if (data.state == playerLevel.ToString())
			{
				if (num >= RTDesignUtil.TutorForm.HighestRewardLevel)
				{
					return playerLevel;
				}
				return RTDesignUtil.TutorForm.GetNextRewardLevel(playerLevel, excludeTarget: true);
			}
			if (num >= RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				return playerLevel;
			}
			if (num < previousRewardLevel)
			{
				return previousRewardLevel;
			}
			return RTDesignUtil.TutorForm.GetNextRewardLevel(playerLevel);
		}
	}
}
