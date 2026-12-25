using System;
using System.Collections.Generic;
using Game.Core.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignAchievementForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public SortedList<int, AchievementTabInfo> ParentTabData;

		public SortedList<int, AchievementTabInfo> ChildTabData;

		public List<int> TutorialList;

		public Dictionary<int, List<int>> TrainingEventGroupList;

		public Dictionary<int, List<int>> TrainingEventStageList;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public Dictionary<int, IDesignRTRow> Rows => GetAndCacheAllRows();

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignAchievementRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignAchievementRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignAchievementRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignAchievementRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignAchievementRow result;
				if (value != -1)
				{
					result = new R_DesignAchievementRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignAchievementRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignAchievementRow);
					}
					result = new R_DesignAchievementRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignAchievementRow);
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
							num3 = R_DesignAchievementRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignAchievementRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				ParentTabData = null;
				ChildTabData = null;
				TutorialList = null;
				TrainingEventGroupList = null;
				TrainingEventStageList = null;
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
				Debug.LogError("R_DesignAchievementRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			ParentTabData = new SortedList<int, AchievementTabInfo>();
			ChildTabData = new SortedList<int, AchievementTabInfo>();
			TutorialList = new List<int>();
			TrainingEventGroupList = new Dictionary<int, List<int>>();
			TrainingEventStageList = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, IDesignRTRow> row in Rows)
			{
				R_DesignAchievementRow r_DesignAchievementRow = (R_DesignAchievementRow)(object)row.Value;
				if (r_DesignAchievementRow.AchvType == 1)
				{
					AchievementTabInfo achievementTabInfo = new AchievementTabInfo();
					achievementTabInfo.Type = r_DesignAchievementRow.AchvType;
					achievementTabInfo.Parent = r_DesignAchievementRow.AchvParent;
					achievementTabInfo.Trigger = r_DesignAchievementRow.AchvTrigger;
					achievementTabInfo.Children = new List<int>();
					ParentTabData.Add(r_DesignAchievementRow.Id, achievementTabInfo);
				}
				else if (r_DesignAchievementRow.AchvType == 2)
				{
					AchievementTabInfo achievementTabInfo2 = new AchievementTabInfo();
					achievementTabInfo2.Type = r_DesignAchievementRow.AchvType;
					achievementTabInfo2.Parent = r_DesignAchievementRow.AchvParent;
					achievementTabInfo2.Trigger = r_DesignAchievementRow.AchvTrigger;
					achievementTabInfo2.Children = new List<int>();
					ChildTabData.Add(r_DesignAchievementRow.Id, achievementTabInfo2);
					ParentTabData[achievementTabInfo2.Parent].Children.Add(r_DesignAchievementRow.Id);
				}
				else if (r_DesignAchievementRow.AchvType == 3)
				{
					AchievementTabInfo value = null;
					if (!ChildTabData.TryGetValue(r_DesignAchievementRow.AchvParent, out value))
					{
						Log.Error("Invalid parent {0} in achievement {1}", r_DesignAchievementRow.AchvParent, r_DesignAchievementRow.Id);
					}
					else
					{
						value.Children.Add(r_DesignAchievementRow.Id);
					}
				}
				if (r_DesignAchievementRow.AchvType == 5)
				{
					TutorialList.Add(r_DesignAchievementRow.Id);
				}
				List<int> value2 = null;
				if (r_DesignAchievementRow.AchvType == 6)
				{
					int achvParent = r_DesignAchievementRow.AchvParent;
					if (!TrainingEventGroupList.TryGetValue(achvParent, out value2))
					{
						value2 = new List<int>(1);
						TrainingEventGroupList.Add(achvParent, value2);
					}
					value2.Add(r_DesignAchievementRow.Id);
				}
				else if (r_DesignAchievementRow.AchvType == 7)
				{
					int achvParent2 = r_DesignAchievementRow.AchvParent;
					if (!TrainingEventStageList.TryGetValue(achvParent2, out value2))
					{
						value2 = new List<int>(1);
						TrainingEventStageList.Add(achvParent2, value2);
					}
					value2.Add(r_DesignAchievementRow.Id);
				}
			}
			TutorialList.Sort();
		}
	}
}
