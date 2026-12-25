using Game.Core.Common;
using Game.Player.Achievement;
using TitanUtil;

namespace Game.Common
{
	public static class AchievementUtil
	{
		public static void ShowAchievementReward(int achvID)
		{
			Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvID);
			if (achievement == null)
			{
				Log.Warn("Invalid achivement ID {0} to show reward received message", achvID);
			}
			else if (achievement.Design.RewardType == 0)
			{
				Log.Warn("Achivement ID {0} has no reward", achvID);
			}
			else if (achievement.Design.RewardType != 1 || achievement.Design.RewardID != 1)
			{
				string empty = string.Empty;
				empty = ((achievement.Design.RewardType != 3) ? achievement.RewardName : $"{CommonUtil.GetText(993)}{achievement.RewardName}");
				string text = achievement.Design.RewardAmount.ToString();
				BR.GSceneMgr.ShowConfirmMsg(99993, null, UnitSettingOption.TextFormatParam(empty, text));
			}
		}
	}
}
