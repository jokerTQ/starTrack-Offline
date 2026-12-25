using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Design;
using Game.Gui.Component.RewardReport;
using Game.Item;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignTrainingEventForm : IDesignRTForm
	{
		private const string _GROUP_KEY_FORMAT = "{0}_{1}_{2}_{3}";

		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private SortedList<int, SortedList<int, SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>>> _eventTable;

		private Dictionary<string, int> _starGroupTable;

		private Dictionary<int, DropInformationData> _dropInformationDatas;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public int FirstDropId { get; private set; }

		public int FirstDropType { get; private set; }

		public Dictionary<int, IDesignRTRow> Rows => GetAndCacheAllRows();

		public SortedList<int, SortedList<int, SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>>> EventTable => _eventTable;

		public Dictionary<string, int> StarGroupTable => _starGroupTable;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignTrainingEventRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignTrainingEventRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignTrainingEventRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignTrainingEventRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignTrainingEventRow result;
				if (value != -1)
				{
					result = new R_DesignTrainingEventRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignTrainingEventRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignTrainingEventRow);
					}
					result = new R_DesignTrainingEventRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignTrainingEventRow);
		}

		private IEnumerator<int> GetKeysEnumerator()
		{
			return _rowsPos.Keys.GetEnumerator();
		}

		private Dictionary<int, IDesignRTRow> GetAndCacheAllRows()
		{
			if (_rowsMap == null)
			{
				Dictionary<int, IDesignRTRow> dictionary = new Dictionary<int, IDesignRTRow>(RowCount);
				using (IEnumerator<int> enumerator = (IEnumerator<int>)(object)_rowsPos.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						dictionary[enumerator.Current] = GetRow(enumerator.Current);
					}
				}
				_rowsMap = dictionary;
			}
			return _rowsMap;
		}

		public bool CheckTimeStamp(int iCheck)
		{
			return _miTimeStamp.Equals(iCheck);
		}

		public string ReadFileBytes(byte[] aryBys, bool isOverwriteAryBys = false)
		{
			int num = 0;
			try
			{
				if (aryBys == null || aryBys.Length < 8)
				{
					return "資料過少";
				}
				int iReadPos = 0;
				_miTimeStamp = DesignUtil.PosRead_Int32(aryBys, ref iReadPos);
				int num2 = DesignUtil.PosRead_Int32(aryBys, ref iReadPos);
				if (!isOverwriteAryBys)
				{
					_rowsMap = null;
				}
				if (num2 > 0)
				{
					if (!isOverwriteAryBys)
					{
						_aryBys = aryBys;
						_rowsPos = new Dictionary<int, int>(num2);
						int num3 = 0;
						int num4 = 0;
						for (int i = 0; i < num2; i++)
						{
							num = i;
							num4 = iReadPos;
							num3 = R_DesignTrainingEventRow.GetIDAndPos(aryBys, ref iReadPos);
							_rowsPos[num3] = num4;
						}
					}
					else
					{
						_overWriteAryBys = aryBys;
						_overWriteRowsPos = new Dictionary<int, int>(num2);
						int num5 = 0;
						int num6 = 0;
						for (int j = 0; j < num2; j++)
						{
							num = j;
							num6 = iReadPos;
							num5 = R_DesignTrainingEventRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
							if (_rowsPos == null)
							{
								_rowsPos = new Dictionary<int, int>(num2);
							}
							_rowsPos[num5] = -1;
							_overWriteRowsPos[num5] = num6;
						}
					}
				}
				if (iReadPos != aryBys.Length)
				{
					return "bytes 檔案總長度不正確";
				}
				_eventTable = null;
				_starGroupTable = null;
				return null;
			}
			catch (Exception ex)
			{
				return $"讀取 {GetType().Name} 的第 {num} 筆發生錯誤! 訊息: {ex.Message}";
			}
		}

		public void DoParseAll()
		{
			try
			{
				OnParsed();
				IsAvailable = true;
			}
			catch (Exception ex)
			{
				Debug.LogError("R_DesignTrainingEventRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public R_DesignTrainingEventRow GetFirstEventInBook(int bookIndex)
		{
			R_DesignTrainingEventRow result = default(R_DesignTrainingEventRow);
			if (!_eventTable.ContainsKey(bookIndex))
			{
				return result;
			}
			int key = _eventTable[bookIndex].Keys[0];
			int key2 = _eventTable[bookIndex][key].Keys[0];
			int key3 = _eventTable[bookIndex][key][key2].Keys[0];
			return _eventTable[bookIndex][key][key2][key3].Values[0];
		}

		public R_DesignTrainingEventRow GetFirstEventInChapter(int bookIndex, int chapterIndex)
		{
			R_DesignTrainingEventRow result = default(R_DesignTrainingEventRow);
			if (!_eventTable.ContainsKey(bookIndex))
			{
				return result;
			}
			if (!_eventTable[bookIndex].ContainsKey(chapterIndex))
			{
				return result;
			}
			int key = _eventTable[bookIndex][chapterIndex].Keys[0];
			int key2 = _eventTable[bookIndex][chapterIndex][key].Keys[0];
			return _eventTable[bookIndex][chapterIndex][key][key2].Values[0];
		}

		public R_DesignTrainingEventRow GetFirstEventInSection(int bookIndex, int chapterIndex, int sectionIndex)
		{
			R_DesignTrainingEventRow result = default(R_DesignTrainingEventRow);
			if (!_eventTable.ContainsKey(bookIndex))
			{
				return result;
			}
			if (!_eventTable[bookIndex].ContainsKey(chapterIndex))
			{
				return result;
			}
			if (!_eventTable[bookIndex][chapterIndex].ContainsKey(sectionIndex))
			{
				return result;
			}
			int key = _eventTable[bookIndex][chapterIndex][sectionIndex].Keys[0];
			return _eventTable[bookIndex][chapterIndex][sectionIndex][key].Values[0];
		}

		public List<R_DesignTrainingEventRow> GetChapterList(int bookIndex)
		{
			List<R_DesignTrainingEventRow> list = new List<R_DesignTrainingEventRow>();
			if (!_eventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return list;
			}
			List<int> list2 = new List<int>(_eventTable[bookIndex].Keys);
			for (int i = 0; i < list2.Count; i++)
			{
				R_DesignTrainingEventRow firstEventInChapter = GetFirstEventInChapter(bookIndex, list2[i]);
				if (firstEventInChapter.IsAvailable())
				{
					list.Add(firstEventInChapter);
				}
			}
			return list;
		}

		public List<R_DesignTrainingEventRow> GetSectionList(int bookIndex, int chapterIndex)
		{
			List<R_DesignTrainingEventRow> list = new List<R_DesignTrainingEventRow>();
			if (!_eventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return list;
			}
			if (!_eventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return list;
			}
			List<int> list2 = new List<int>(_eventTable[bookIndex][chapterIndex].Keys);
			for (int i = 0; i < list2.Count; i++)
			{
				R_DesignTrainingEventRow firstEventInSection = GetFirstEventInSection(bookIndex, chapterIndex, list2[i]);
				if (firstEventInSection.IsAvailable())
				{
					list.Add(firstEventInSection);
				}
			}
			return list;
		}

		public List<R_DesignTrainingEventRow> GetStageList(int bookIndex, int chapterIndex, int sectionIndex, int difficulty)
		{
			List<R_DesignTrainingEventRow> result = new List<R_DesignTrainingEventRow>();
			if (!_eventTable.ContainsKey(bookIndex))
			{
				Log.Warn("Invalid book index {0}", bookIndex);
				return result;
			}
			if (!_eventTable[bookIndex].ContainsKey(chapterIndex))
			{
				Log.Warn("Invalid chapter index {0} in book {1}", chapterIndex, bookIndex);
				return result;
			}
			if (!_eventTable[bookIndex][chapterIndex].ContainsKey(sectionIndex))
			{
				Log.Warn("Invalid section index {0} in book {1}, chapter {2}", difficulty, bookIndex, chapterIndex);
				return result;
			}
			if (!_eventTable[bookIndex][chapterIndex][sectionIndex].ContainsKey(difficulty))
			{
				Log.Warn("Invalid difficulty index {0} in book {1}, chapter {2}, section {3}", difficulty, bookIndex, chapterIndex, sectionIndex);
				return result;
			}
			return new List<R_DesignTrainingEventRow>(_eventTable[bookIndex][chapterIndex][sectionIndex][difficulty].Values);
		}

		public int GetStarGroup(int bookID, int chapterID, int sectionID, int difficulty)
		{
			string key = $"{bookID}_{chapterID}_{sectionID}_{difficulty}";
			int result = 0;
			if (_starGroupTable.ContainsKey(key))
			{
				result = _starGroupTable[key];
			}
			return result;
		}

		public void AddDropInformation(int dropInformation, int itemID, int trainingEventID)
		{
			DropInformationData dropInformationData;
			if (_dropInformationDatas.ContainsKey(dropInformation))
			{
				dropInformationData = _dropInformationDatas[dropInformation];
			}
			else
			{
				dropInformationData = new DropInformationData();
				_dropInformationDatas.Add(dropInformation, dropInformationData);
			}
			dropInformationData.AddItemInfo(itemID, trainingEventID);
		}

		public void ParsedDropInformation()
		{
			if (_dropInformationDatas != null)
			{
				return;
			}
			SingletonBase<Timer>.Instance.SetTimerStart("整理物品資訊(目前判定增加的記憶體是別處造成的)");
			_dropInformationDatas = new Dictionary<int, DropInformationData>();
			foreach (KeyValuePair<int, IDesignRTRow> row in Rows)
			{
				R_DesignTrainingEventRow r_DesignTrainingEventRow = (R_DesignTrainingEventRow)(object)row.Value;
				if (r_DesignTrainingEventRow.Type != 1 && r_DesignTrainingEventRow.Type != 3)
				{
					continue;
				}
				List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(r_DesignTrainingEventRow.RushGift, withoutAccumulate: true);
				for (int i = 0; i < giftBoxReward.Count; i++)
				{
					RRewardReport rRewardReport = giftBoxReward[i];
					ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(rRewardReport.ID, bClone: false);
					if (itemStruct.DropInformation != 0 && rRewardReport.Type == RewardReportItemType.Item)
					{
						if (_dropInformationDatas.Count <= 0)
						{
							FirstDropId = rRewardReport.ID;
							FirstDropType = (int)rRewardReport.Type;
						}
						AddDropInformation(itemStruct.DropInformation, rRewardReport.ID, r_DesignTrainingEventRow.Id);
					}
				}
			}
			SingletonBase<Timer>.Instance.ShowPassTime("整理物品資訊(目前判定增加的記憶體是別處造成的)");
		}

		public void ClearDropInformation()
		{
			SingletonBase<Timer>.Instance.SetTimerStart("整理物品資訊:釋放記憶體");
			_dropInformationDatas.Clear();
			_dropInformationDatas = null;
			SingletonBase<Timer>.Instance.ShowPassTime("整理物品資訊:釋放記憶體");
		}

		public Dictionary<int, DropInformationData> GetDropInfoDatas()
		{
			return _dropInformationDatas;
		}

		public void ShowAllDropInformation()
		{
			using (Dictionary<int, DropInformationData>.Enumerator enumerator = _dropInformationDatas.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					DropInformationData value = enumerator.Current.Value;
					value.ShowAllItemInfo(key);
				}
			}
		}

		public void OnParsed()
		{
			_eventTable = new SortedList<int, SortedList<int, SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>>>();
			_starGroupTable = new Dictionary<string, int>();
			foreach (KeyValuePair<int, IDesignRTRow> row in Rows)
			{
				R_DesignTrainingEventRow value = (R_DesignTrainingEventRow)(object)row.Value;
				if (!_eventTable.ContainsKey(value.Book))
				{
					_eventTable[value.Book] = new SortedList<int, SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>>();
				}
				if (!_eventTable[value.Book].ContainsKey(value.Chapter))
				{
					_eventTable[value.Book][value.Chapter] = new SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>();
				}
				if (!_eventTable[value.Book][value.Chapter].ContainsKey(value.Section))
				{
					_eventTable[value.Book][value.Chapter][value.Section] = new SortedList<int, SortedList<int, R_DesignTrainingEventRow>>();
				}
				if (!_eventTable[value.Book][value.Chapter][value.Section].ContainsKey(value.Difficulty))
				{
					_eventTable[value.Book][value.Chapter][value.Section][value.Difficulty] = new SortedList<int, R_DesignTrainingEventRow>();
				}
				if (!_eventTable[value.Book][value.Chapter][value.Section][value.Difficulty].ContainsKey(value.Sort))
				{
					_eventTable[value.Book][value.Chapter][value.Section][value.Difficulty].Add(value.Sort, value);
				}
				else
				{
					Log.Warn("Sort type {0} of row ID {1} has already existed in book {2} chapter {3} section {4} difficulty {5}", value.Sort, value.Id, value.Book, value.Chapter, value.Section, value.Difficulty);
				}
				if (value.ChapterAchvGroup != 0)
				{
					string key = $"{value.Book}_{value.Chapter}_{value.Section}_{value.Difficulty}";
					if (!_starGroupTable.ContainsKey(key))
					{
						_starGroupTable.Add(key, value.ChapterAchvGroup);
					}
				}
			}
		}
	}
}
