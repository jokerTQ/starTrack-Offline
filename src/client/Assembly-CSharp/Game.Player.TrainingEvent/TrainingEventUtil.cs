using System;
using System.Collections.Generic;
using System.Globalization;
using Defines;
using Game.Core.Common;
using Game.Core.Util;
using Game.Design;
using Game.Player.Quest;
using Game.Player.Trigger;
using TitanUtil;

namespace Game.Player.TrainingEvent
{
	public static class TrainingEventUtil
	{
		public static R_DesignTrainingEventRow GetTrainingEventRow(int eventID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(eventID))
			{
				Log.Warn("Invalid training event ID {0}", eventID);
				return default(R_DesignTrainingEventRow);
			}
			return RTDesignUtil.TrainingEventForm.GetRow(eventID);
		}

		public static bool IsStageCleared(R_DesignTrainingEventRow teRow)
		{
			if (!teRow.IsAvailable())
			{
				Log.Warn("Invalid training event row to check stage is cleared");
				return false;
			}
			if (teRow.Quest != 0)
			{
				return QuestUtil.GetStatus(teRow.Quest) == QuestStatus.Completed;
			}
			return SingletonBase<PlayerTrainingEvent>.Instance.RewardData.ContainsKey(teRow.Id);
		}

		public static bool IsStageCleared(int eventID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(eventID))
			{
				Log.Warn("Invalid training event ID {0}", eventID);
				return false;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(eventID);
			return IsStageCleared(row);
		}

		public static bool IsStageStartable(R_DesignTrainingEventRow teRow)
		{
			if (!teRow.IsAvailable())
			{
				Log.Warn("Invalid training event row to check stage is cleared");
				return false;
			}
			if (teRow.Quest != 0)
			{
				QuestStatus status = QuestUtil.GetStatus(teRow.Quest);
				return status != 0 && status != QuestStatus.Unstartable;
			}
			return (teRow.CStage == 0 || IsStageCleared(teRow.CStage)) && (teRow.CTrigger == 0 || TriggerUtil.CheckAllConditions(teRow.CTrigger));
		}

		public static bool IsStageStartable(int eventID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(eventID))
			{
				Log.Warn("Invalid training event ID {0}", eventID);
				return false;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(eventID);
			return IsStageStartable(row);
		}

		public static bool IsStageBrowsable(R_DesignTrainingEventRow teRow)
		{
			if (!teRow.IsAvailable())
			{
				Log.Warn("Invalid training event row to check stage is cleared");
				return false;
			}
			if (teRow.Quest != 0)
			{
				return QuestUtil.IsBrowsable(teRow.Quest);
			}
			DateTime realTime = SingletonBase<PlayerTrainingEvent>.Instance.RealTime;
			DateTime dateTime = realTime.AddHours(-teRow.TimeZone);
			DateTime dateTime2 = realTime.AddHours(-6.0);
			if (!teRow.Weekdays.Contains((int)(dateTime2.DayOfWeek + 1)) || !(teRow.DateStart <= dateTime) || !(dateTime < teRow.DateEnd))
			{
				return false;
			}
			if (teRow.CloseType != 0)
			{
				if (teRow.CloseType == 1)
				{
					if (!SingletonBase<PlayerTrainingEvent>.Instance.HiddenData.ContainsKey(teRow.Id))
					{
						return false;
					}
					int num = SingletonBase<PlayerTrainingEvent>.Instance.HiddenData[teRow.Id];
					int num2 = num + teRow.CloseParam * 60;
					if ((double)num2 >= EpochTime.Current)
					{
						return false;
					}
				}
				else
				{
					if (teRow.CloseType != 2)
					{
						return false;
					}
					int num3 = (SingletonBase<PlayerTrainingEvent>.Instance.EntranceData.ContainsKey(teRow.Id) ? SingletonBase<PlayerTrainingEvent>.Instance.EntranceData[teRow.Id] : 0);
					int closeParam = teRow.CloseParam;
					if (num3 >= closeParam)
					{
						return false;
					}
				}
			}
			if (teRow.NoticeEnable && teRow.NoticeStage != 0 && IsStageCleared(teRow.NoticeStage))
			{
				return true;
			}
			return (teRow.CStage == 0 || IsStageCleared(teRow.CStage)) && (teRow.CTrigger == 0 || TriggerUtil.CheckAllConditions(teRow.CTrigger));
		}

		public static bool IsStageBrowsable(int eventID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(eventID))
			{
				Log.Warn("Invalid training event ID {0}", eventID);
				return false;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(eventID);
			return IsStageBrowsable(row);
		}

		public static bool IsStageIncomplete(R_DesignTrainingEventRow teRow)
		{
			if (!teRow.IsAvailable())
			{
				Log.Warn("Invalid training event row to check stage is cleared");
				return false;
			}
			return IsStageStartable(teRow) && !IsStageCleared(teRow);
		}

		public static bool IsStageIncomplete(int eventID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(eventID))
			{
				Log.Warn("Invalid training event ID {0}", eventID);
				return false;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(eventID);
			return IsStageIncomplete(row);
		}

		public static bool IsBookHasBrowsable(int bookIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return false;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int chapterIndex = keys[i];
				if (IsChapterHasBrowsable(bookIndex, chapterIndex))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsChapterHasBrowsable(int bookIndex, int chapterIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return false;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int sectionIndex = keys[i];
				if (IsSectionHasBrowsable(bookIndex, chapterIndex, sectionIndex))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsSectionHasBrowsable(int bookIndex, int chapterIndex, int sectionIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].ContainsKey(sectionIndex))
			{
				Log.Warn("Invalid section index {0} in book {1} chapter {2}", sectionIndex, bookIndex, chapterIndex);
				return false;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex][sectionIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int difficultyIndex = keys[i];
				if (IsDifficultyHasBrowsable(bookIndex, chapterIndex, sectionIndex, difficultyIndex))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsDifficultyHasBrowsable(int bookIndex, int chapterIndex, int sectionIndex, int difficultyIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].ContainsKey(sectionIndex))
			{
				Log.Warn("Invalid section index {0} in book {1} chapter {2}", sectionIndex, bookIndex, chapterIndex);
				return false;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex][sectionIndex].ContainsKey(difficultyIndex))
			{
				Log.Warn("Invalid difficulty index {0} in book {1} chapter {2} section {3}", difficultyIndex, bookIndex, chapterIndex, sectionIndex);
				return false;
			}
			SortedList<int, R_DesignTrainingEventRow> sortedList = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex][sectionIndex][difficultyIndex];
			IList<int> keys = sortedList.Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int key = keys[i];
				if (IsStageBrowsable(sortedList[key].Id))
				{
					return true;
				}
			}
			return false;
		}

		public static int GetFirstBrowsableChapterInBook(int bookIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return 0;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int num = keys[i];
				if (IsChapterHasBrowsable(bookIndex, num))
				{
					return num;
				}
			}
			return 0;
		}

		public static int GetFirstBrowsableSectionInBookAndChapter(int bookIndex, int chapterIndex)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return 0;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return 0;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int num = keys[i];
				if (IsSectionHasBrowsable(bookIndex, chapterIndex, num))
				{
					return num;
				}
			}
			return 0;
		}

		public static DateTime ToUtcDate(string rawDate, int tz)
		{
			DateTime value = DateTime.ParseExact(rawDate, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
			value -= new TimeSpan(tz, 0, 0);
			return DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}

		public static int GetStartableButIncompleteCount()
		{
			int num = 0;
			if (BR.Lang == E_Lang.Cn || BR.Lang == E_Lang.Jp)
			{
				return 0;
			}
			foreach (int key in RTDesignUtil.TrainingEventForm.Rows.Keys)
			{
				if (IsStageStartable(key) && IsStageBrowsable(key) && IsStageIncomplete(key))
				{
					num++;
				}
			}
			return num;
		}

		public static int GetStartableButIncompleteCount(int bookIndex)
		{
			int num = 0;
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex))
			{
				return 0;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				num += GetStartableButIncompleteCount(bookIndex, keys[i]);
			}
			return num;
		}

		public static int GetStartableButIncompleteCount(int bookIndex, int chapterIndex)
		{
			int num = 0;
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex) || !RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex))
			{
				return 0;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				num += GetStartableButIncompleteCount(bookIndex, chapterIndex, keys[i]);
			}
			return num;
		}

		public static int GetStartableButIncompleteCount(int bookIndex, int chapterIndex, int sectionIndex)
		{
			int num = 0;
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookIndex) || !RTDesignUtil.TrainingEventForm.EventTable[bookIndex].ContainsKey(chapterIndex) || !RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex].ContainsKey(sectionIndex))
			{
				return 0;
			}
			IList<int> keys = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex][sectionIndex].Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				IList<R_DesignTrainingEventRow> values = RTDesignUtil.TrainingEventForm.EventTable[bookIndex][chapterIndex][sectionIndex][keys[i]].Values;
				for (int j = 0; j < values.Count; j++)
				{
					if (IsStageStartable(values[j]) && IsStageBrowsable(values[j]) && IsStageIncomplete(values[j]))
					{
						num++;
					}
				}
			}
			return num;
		}

		public static bool HasAnyStartableTrainingEvent()
		{
			return GetStartableButIncompleteCount() > 0;
		}
	}
}
