using System;
using Game.Core.Util;
using UnityEngine;

namespace Game.Common.DailyNotifySysMsg
{
	public static class DailyNotifySysMsg
	{
		public const int NO_DAILY_SYSMSG = -1;

		public static int GetLastTime(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				return PlayerPrefs.GetInt(key);
			}
			return -1;
		}

		public static void SetLastTime(string key)
		{
			PlayerPrefs.SetInt(key, (int)EpochTime.Current);
			PlayerPrefs.Save();
		}

		public static void DeleteKey(string key)
		{
			PlayerPrefs.DeleteKey(key);
		}

		public static bool IsIgnoreDailyNotifySysMsg(string key)
		{
			int lastTime = GetLastTime(key);
			if (lastTime == -1)
			{
				return false;
			}
			DateTime date = EpochTime.ToDateTime(lastTime).Date;
			return EpochTime.ToDateTime(EpochTime.Current).Date.Equals(date);
		}
	}
}
