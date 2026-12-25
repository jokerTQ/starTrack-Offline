using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Achievement;
using TitanUtil;

namespace Game.Player.BeginnerCarnival
{
	public static class BeginnerCarnivalUtil
	{
		public static bool IsRequestCompleted(int bcID)
		{
			R_DesignBeginnerCarnivalRow beginnerCarnivalRow = GetBeginnerCarnivalRow(bcID);
			if (!beginnerCarnivalRow.IsAvailable())
			{
				return false;
			}
			if (beginnerCarnivalRow.Type != 1)
			{
				return false;
			}
			int achievement = beginnerCarnivalRow.Achievement;
			Game.Player.Achievement.Achievement achievement2 = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achievement);
			if (achievement2 == null)
			{
				if (BR.GDeveLog)
				{
					Log.Warn("Invalid achievement ID {0}", achievement);
				}
				return false;
			}
			return achievement2.IsAchieved;
		}

		public static bool IsRequestRewardReceived(int bcID)
		{
			if (SingletonBase<PlayerBeginnerCarnival>.Instance.ReceivedTable != null && SingletonBase<PlayerBeginnerCarnival>.Instance.ReceivedTable.ContainsKey(bcID))
			{
				return true;
			}
			R_DesignBeginnerCarnivalRow beginnerCarnivalRow = GetBeginnerCarnivalRow(bcID);
			if (!beginnerCarnivalRow.IsAvailable())
			{
				return false;
			}
			int achievement = beginnerCarnivalRow.Achievement;
			Game.Player.Achievement.Achievement achievement2 = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achievement);
			if (achievement2 == null)
			{
				if (BR.GDeveLog)
				{
					Log.Warn("Invalid achievement ID {0}", achievement);
				}
				return false;
			}
			return !achievement2.IsUnrewarded;
		}

		public static int GetDayCount()
		{
			return RTDesignUtil.BeginnerCarnivalForm.FinalDay;
		}

		public static bool IsDayOpened(int day)
		{
			int dayCount = GetDayCount();
			return dayCount >= day;
		}

		public static bool IsDayClearRewardReceivable(int day)
		{
			BeginnerCarnivalDayInfo dayInfo = GetDayInfo(day);
			if (dayInfo == null)
			{
				return false;
			}
			if (SingletonBase<PlayerBeginnerCarnival>.Instance.ReceivedTable.ContainsKey(dayInfo.DayBCID))
			{
				return false;
			}
			IEnumerator<int> enumerator = dayInfo.RequestList.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				List<int> list = dayInfo.RequestList[enumerator.Current];
				for (int i = 0; i < list.Count; i++)
				{
					if (!IsRequestCompleted(list[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		public static bool IsAnyDayClearRewardReceivable()
		{
			int dayCount = GetDayCount();
			bool flag = false;
			for (int i = 1; i <= dayCount; i++)
			{
				if (IsDayClearRewardReceivable(i))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsDayClearRewardReceived(int day)
		{
			BeginnerCarnivalDayInfo dayInfo = GetDayInfo(day);
			if (dayInfo == null)
			{
				return false;
			}
			return SingletonBase<PlayerBeginnerCarnival>.Instance.ReceivedTable.ContainsKey(dayInfo.DayBCID);
		}

		public static string GetRequestName(int bcID)
		{
			R_DesignBeginnerCarnivalRow beginnerCarnivalRow = GetBeginnerCarnivalRow(bcID);
			if (!beginnerCarnivalRow.IsAvailable())
			{
				return string.Empty;
			}
			if (beginnerCarnivalRow.Type != 1)
			{
				return string.Empty;
			}
			int achievement = beginnerCarnivalRow.Achievement;
			Game.Player.Achievement.Achievement achievement2 = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achievement);
			if (achievement2 == null)
			{
				if (BR.GDeveLog)
				{
					Log.Warn("Invalid achievement ID {0}", achievement);
				}
				return string.Empty;
			}
			return achievement2.Name;
		}

		public static int GetRequestShortCutTrigger(int bcID)
		{
			R_DesignBeginnerCarnivalRow beginnerCarnivalRow = GetBeginnerCarnivalRow(bcID);
			if (!beginnerCarnivalRow.IsAvailable())
			{
				return 0;
			}
			if (beginnerCarnivalRow.Type != 1)
			{
				return 0;
			}
			return beginnerCarnivalRow.ShortCut;
		}

		public static R_DesignBeginnerCarnivalRow GetBeginnerCarnivalRow(int bcID)
		{
			if (RTDesignUtil.BeginnerCarnivalForm == null)
			{
				Log.Error("Can not find form 'R_DesignBeginnerCarnivalForm'");
				return default(R_DesignBeginnerCarnivalRow);
			}
			if (!RTDesignUtil.BeginnerCarnivalForm.HasRow(bcID))
			{
				if (BR.GDeveLog)
				{
					Log.Warn("Invalid beginner carnival ID {0}", bcID);
				}
				return default(R_DesignBeginnerCarnivalRow);
			}
			return RTDesignUtil.BeginnerCarnivalForm.GetRow(bcID);
		}

		public static BeginnerCarnivalDayInfo GetDayInfo(int day)
		{
			if (RTDesignUtil.BeginnerCarnivalForm == null)
			{
				Log.Error("Can not find form 'R_DesignBeginnerCarnivalForm'");
				return null;
			}
			if (!RTDesignUtil.BeginnerCarnivalForm.DayInfoLookUp.ContainsKey(day))
			{
				if (BR.GDeveLog)
				{
					Log.Warn("Invalid day {0} to get day info", day);
				}
				return null;
			}
			return RTDesignUtil.BeginnerCarnivalForm.DayInfoLookUp[day];
		}

		public static bool HasAnyUnrewardInCategory(int day, int categoryID)
		{
			BeginnerCarnivalDayInfo dayInfo = GetDayInfo(day);
			if (dayInfo == null)
			{
				return false;
			}
			if (dayInfo.RequestList == null)
			{
				return false;
			}
			if (!dayInfo.RequestList.ContainsKey(categoryID))
			{
				return false;
			}
			List<int> list = dayInfo.RequestList[categoryID];
			for (int i = 0; i < list.Count; i++)
			{
				if (IsRequestCompleted(list[i]) && !IsRequestRewardReceived(list[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasAnyRequestInCategory(int day, int categoryID)
		{
			BeginnerCarnivalDayInfo dayInfo = GetDayInfo(day);
			if (dayInfo == null)
			{
				return false;
			}
			if (dayInfo.RequestList == null)
			{
				return false;
			}
			if (!dayInfo.RequestList.ContainsKey(categoryID))
			{
				return false;
			}
			if (dayInfo.RequestList[categoryID].Count <= 0)
			{
				return false;
			}
			return true;
		}

		public static bool HasAnyUnrewardInDay(int day)
		{
			IEnumerable<BeginnerCarnivalCategory> enumerable = (IEnumerable<BeginnerCarnivalCategory>)Enum.GetValues(typeof(BeginnerCarnivalCategory));
			IEnumerator<BeginnerCarnivalCategory> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (HasAnyUnrewardInCategory(day, (int)enumerator.Current))
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasAnyUnrewardInOpenDay()
		{
			bool flag = false;
			bool flag2 = false;
			int dayCount = GetDayCount();
			for (int i = 1; i <= dayCount; i++)
			{
				if (HasAnyUnrewardInDay(i))
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasUnCompletedOrUnreward(int day, int categoryID)
		{
			BeginnerCarnivalDayInfo dayInfo = GetDayInfo(day);
			if (dayInfo == null)
			{
				return false;
			}
			if (dayInfo.RequestList == null)
			{
				return false;
			}
			if (!dayInfo.RequestList.ContainsKey(categoryID))
			{
				return false;
			}
			List<int> list = dayInfo.RequestList[categoryID];
			for (int i = 0; i < list.Count; i++)
			{
				if (!IsRequestCompleted(list[i]))
				{
					return true;
				}
				if (!IsRequestRewardReceived(list[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasUnCompletedORUnrewardInDay(int day)
		{
			IEnumerable<BeginnerCarnivalCategory> enumerable = (IEnumerable<BeginnerCarnivalCategory>)Enum.GetValues(typeof(BeginnerCarnivalCategory));
			IEnumerator<BeginnerCarnivalCategory> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (HasUnCompletedOrUnreward(day, (int)enumerator.Current))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsCarrivalNeedClose()
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			int dayCount = GetDayCount();
			for (int i = 1; i <= dayCount; i++)
			{
				flag2 = IsDayClearRewardReceived(i);
				flag3 = HasUnCompletedORUnrewardInDay(i);
				if (!(!flag3 && flag2))
				{
					return false;
				}
			}
			return true;
		}

		public static int GetAllClearReward()
		{
			if (RTDesignUtil.BeginnerCarnivalForm == null)
			{
				Log.Error("Can not find form 'DesignBeginnerCarnivalForm'");
				return 0;
			}
			return RTDesignUtil.BeginnerCarnivalForm.AllClearBCID;
		}
	}
}
