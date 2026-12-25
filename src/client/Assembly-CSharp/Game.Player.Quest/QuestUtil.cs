using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Game.Core.Common;
using Game.Design;
using Game.Player.Exploration;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using Game.Player.Trigger.Condition;

namespace Game.Player.Quest
{
	public static class QuestUtil
	{
		public static QuestStatus GetStatus(int id)
		{
			if (GetStatusWithoutTriggerCheck(id, out var status))
			{
				return status;
			}
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(id);
			if (row.HasTriggerOnQualify() && !TriggerUtil.CheckAllConditions(row.TriggerOnQualify))
			{
				return QuestStatus.Unstartable;
			}
			return QuestStatus.Startable;
		}

		public static bool GetStatusWithoutTriggerCheck(int id, out QuestStatus status)
		{
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(id))
			{
				status = SingletonBase<PlayerQuest>.Instance.GetQuest(id).Status;
				return true;
			}
			if (!RTDesignUtil.QuestForm.HasRow(id))
			{
				status = QuestStatus.None;
				return true;
			}
			if (IsExpirable(id))
			{
				PlayerQuest.DateSetting questDateSetting = SingletonBase<PlayerQuest>.Instance.GetQuestDateSetting(id);
				if (DateTime.UtcNow < questDateSetting.UtcDateStart)
				{
					status = QuestStatus.Unstartable;
					return true;
				}
				if (DateTime.UtcNow > questDateSetting.UtcDateEnd)
				{
					status = QuestStatus.Unstartable;
					return true;
				}
			}
			status = QuestStatus.None;
			return false;
		}

		public static bool QuestOnRewardHasAnyAction(int iQuestId)
		{
			int triggerOnReward = RTDesignUtil.QuestForm.GetRow(iQuestId).TriggerOnReward;
			return RTDesignUtil.TriggerForm.HasAnyAction(triggerOnReward);
		}

		public static bool OnRewardHasAction(int iQuestId, int iActionId)
		{
			int triggerOnReward = RTDesignUtil.QuestForm.GetRow(iQuestId).TriggerOnReward;
			return RTDesignUtil.TriggerForm.HasAction(triggerOnReward, iActionId);
		}

		public static ITriggerAction[] GetActionsOnReward(int id, int iActionId)
		{
			int triggerOnReward = RTDesignUtil.QuestForm.GetRow(id).TriggerOnReward;
			return RTDesignUtil.TriggerForm.GetActions(triggerOnReward, iActionId);
		}

		public static bool HasAnyQuestStepCondition(int id, int step)
		{
			int stepTriggerOnCheck = RTDesignUtil.QuestForm.GetRow(id).GetStepTriggerOnCheck(step);
			return RTDesignUtil.TriggerForm.HasAnyCondition(stepTriggerOnCheck);
		}

		public static ITriggerCondition[] GetStepConditionsOnCheck(int id, int step, int iConditionId)
		{
			int stepTriggerOnCheck = RTDesignUtil.QuestForm.GetRow(id).GetStepTriggerOnCheck(step);
			return RTDesignUtil.TriggerForm.GetConditions(stepTriggerOnCheck, iConditionId);
		}

		public static DateTime GetUtcExpiringDate(int id)
		{
			if (!IsExpirable(id) || !IsInDuration(id))
			{
				return DateTime.MaxValue;
			}
			PlayerQuest.DateSetting questDateSetting = SingletonBase<PlayerQuest>.Instance.GetQuestDateSetting(id);
			double totalSeconds = (DateTime.UtcNow - questDateSetting.UtcDateStart).TotalSeconds;
			double totalSeconds2 = (questDateSetting.UtcDateEnd - DateTime.UtcNow).TotalSeconds;
			double value = ((questDateSetting.Cycle <= 0) ? totalSeconds2 : ((!(totalSeconds2 >= (double)questDateSetting.Cycle)) ? totalSeconds2 : ((double)questDateSetting.Cycle - totalSeconds % (double)questDateSetting.Cycle)));
			return DateTime.UtcNow.AddSeconds(value);
		}

		public static bool IsBrowsable(int id)
		{
			if (!RTDesignUtil.QuestForm.HasRow(id))
			{
				return false;
			}
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(id);
			if (row.HasTriggerOnBrowse() && !TriggerUtil.CheckAllConditions(row.TriggerOnBrowse))
			{
				return false;
			}
			return true;
		}

		public static bool IsExpirable(int id)
		{
			return RTDesignUtil.QuestForm.GetRow(id).Expirable && !SingletonBase<PlayerQuest>.Instance.NodateMode;
		}

		public static bool IsInDuration(int id)
		{
			if (!IsExpirable(id))
			{
				return false;
			}
			PlayerQuest.DateSetting questDateSetting = SingletonBase<PlayerQuest>.Instance.GetQuestDateSetting(id);
			if (DateTime.UtcNow < questDateSetting.UtcDateStart)
			{
				return false;
			}
			if (DateTime.UtcNow >= questDateSetting.UtcDateEnd)
			{
				return false;
			}
			return true;
		}

		public static DateTime ToUtcDate(string rawDate, int tz)
		{
			DateTime value = DateTime.ParseExact(rawDate, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
			value -= new TimeSpan(tz, 0, 0);
			return DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}

		public static bool HasAnyStartableQuest()
		{
			return HasAnyStartableQuest(QuestType.Daily, QuestType.Side, QuestType.Main);
		}

		public static bool HasAnyStartableQuest(params QuestType[] types)
		{
			foreach (Quest item in SingletonBase<PlayerQuest>.Instance.IterateQuests())
			{
				if ((item.Status == QuestStatus.Pending || item.Status == QuestStatus.Failed) && item.AllStepsCompleted && types.Contains(item.Type))
				{
					return true;
				}
			}
			Dictionary<int, bool> cityList = SingletonBase<PlayerExploration>.Instance.CityList;
			foreach (int key in cityList.Keys)
			{
				if (!cityList[key] || !RTDesignUtil.DistrictEventForm.CityQuestList.ContainsKey(key))
				{
					continue;
				}
				foreach (int key2 in RTDesignUtil.DistrictEventForm.CityQuestList[key].Keys)
				{
					QuestStatus status = GetStatus(key2);
					R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(key2);
					if (status == QuestStatus.Startable && types.Contains(row.Type))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
