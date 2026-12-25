using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;
using Game.Player.BeginnerCarnival;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignBeginnerCarnivalForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, BeginnerCarnivalDayInfo> DayInfoLookUp;

		public int AllClearBCID;

		public int FinalDay;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignBeginnerCarnivalRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignBeginnerCarnivalRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignBeginnerCarnivalRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignBeginnerCarnivalRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignBeginnerCarnivalRow result;
				if (value != -1)
				{
					result = new R_DesignBeginnerCarnivalRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignBeginnerCarnivalRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignBeginnerCarnivalRow);
					}
					result = new R_DesignBeginnerCarnivalRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignBeginnerCarnivalRow);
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
							num3 = R_DesignBeginnerCarnivalRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignBeginnerCarnivalRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				DayInfoLookUp = null;
				AllClearBCID = 0;
				FinalDay = 0;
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
				Debug.LogError("R_DesignBeginnerCarnivalRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			DayInfoLookUp = new Dictionary<int, BeginnerCarnivalDayInfo>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignBeginnerCarnivalRow row = GetRow(enumerator.Current);
					if (row.Type == 1)
					{
						AddRequestToDay(row);
					}
					else if (row.Type == 2)
					{
						SetDayClearReward(row);
						CheckAndSetFinalDay(row.Day);
					}
					else if (row.Type == 3)
					{
						AllClearBCID = row.Id;
					}
				}
			}
		}

		private void InitDayInfo(int day)
		{
			if (!DayInfoLookUp.ContainsKey(day))
			{
				DayInfoLookUp[day] = new BeginnerCarnivalDayInfo();
				IEnumerable<BeginnerCarnivalCategory> enumerable = (IEnumerable<BeginnerCarnivalCategory>)Enum.GetValues(typeof(BeginnerCarnivalCategory));
				IEnumerator<BeginnerCarnivalCategory> enumerator = enumerable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DayInfoLookUp[day].RequestList[(int)enumerator.Current] = new List<int>();
				}
			}
		}

		private void AddRequestToDay(R_DesignBeginnerCarnivalRow row)
		{
			InitDayInfo(row.Day);
			DayInfoLookUp[row.Day].RequestList[row.Category].Add(row.Id);
			if (!DayInfoLookUp[row.Day].CategoryTitle.ContainsKey(row.Category) && row.Order == 1)
			{
				DayInfoLookUp[row.Day].CategoryTitle.Add(row.Category, row.MainTitle);
			}
		}

		private void SetDayClearReward(R_DesignBeginnerCarnivalRow row)
		{
			InitDayInfo(row.Day);
			DayInfoLookUp[row.Day].Day = row.Day;
			DayInfoLookUp[row.Day].DayBCID = row.Id;
			DayInfoLookUp[row.Day].ClearReward = row.Reward;
			DayInfoLookUp[row.Day].MainTitle = CommonUtil.GetText(row.MainTitle);
			DayInfoLookUp[row.Day].SubTitle = CommonUtil.GetText(row.SubTitle);
		}

		private void CheckAndSetFinalDay(int day)
		{
			if (day > FinalDay)
			{
				FinalDay = day;
			}
		}
	}
}
