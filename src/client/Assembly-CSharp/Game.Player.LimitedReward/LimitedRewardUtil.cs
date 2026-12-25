using System;
using System.Globalization;
using Game.Core.Common;
using Game.Core.Util;
using Game.Design;
using Game.Player.TrainingEvent;

namespace Game.Player.LimitedReward
{
	public static class LimitedRewardUtil
	{
		public static bool IsRewardReceiveable(int rewardID)
		{
			if (!RTDesignUtil.LimitedRewardForm.HasRow(rewardID))
			{
				return false;
			}
			R_DesignLimitedRewardRow row = RTDesignUtil.LimitedRewardForm.GetRow(rewardID);
			DateTime realTime = SingletonBase<PlayerTrainingEvent>.Instance.RealTime;
			string s = string.Format("{0}{1}{2}{3}", realTime.Year.ToString("0000"), realTime.Month.ToString("00"), realTime.Day.ToString("00"), row.StartTimeStr);
			string s2 = string.Format("{0}{1}{2}{3}", realTime.Year.ToString("0000"), realTime.Month.ToString("00"), realTime.Day.ToString("00"), row.EndTimeStr);
			DateTime dateTime = DateTime.ParseExact(s, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			DateTime dateTime2 = DateTime.ParseExact(s2, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			if (realTime < dateTime || realTime > dateTime2)
			{
				return false;
			}
			if (SingletonBase<PlayerLimitedReward>.Instance.ReceivedTime.ContainsKey(rewardID))
			{
				int num = SingletonBase<PlayerLimitedReward>.Instance.ReceivedTime[rewardID];
				DateTime dateTime3 = EpochTime.ToDateTime(num);
				if (dateTime3 >= dateTime && dateTime3 <= dateTime2)
				{
					return false;
				}
			}
			return true;
		}
	}
}
