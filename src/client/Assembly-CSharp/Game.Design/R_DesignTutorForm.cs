using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignTutorForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, R_DesignTutorRow> _lookup;

		private int _highestLv;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public Dictionary<int, IDesignRTRow> Rows => GetAndCacheAllRows();

		public int HighestRewardLevel => _highestLv;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignTutorRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignTutorRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignTutorRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignTutorRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignTutorRow result;
				if (value != -1)
				{
					result = new R_DesignTutorRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignTutorRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignTutorRow);
					}
					result = new R_DesignTutorRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignTutorRow);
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
							num3 = R_DesignTutorRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignTutorRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_lookup = new Dictionary<int, R_DesignTutorRow>();
				_highestLv = 0;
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
				Debug.LogError("R_DesignTutorRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			if (_lookup == null)
			{
				_lookup = new Dictionary<int, R_DesignTutorRow>();
			}
			using (IEnumerator<IDesignRTRow> enumerator = (IEnumerator<IDesignRTRow>)(object)Rows.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignTutorRow value = (R_DesignTutorRow)(object)enumerator.Current;
					_lookup.Add(value.LV, value);
					if (value.LV > _highestLv)
					{
						_highestLv = value.LV;
					}
				}
			}
		}

		public R_DesignTutorRow GetTutorReward(int lv)
		{
			R_DesignTutorRow value = default(R_DesignTutorRow);
			_lookup.TryGetValue(lv, out value);
			return value;
		}

		public int GetPreviousRewardLevel(int alv)
		{
			for (int num = alv; num > 0; num--)
			{
				R_DesignTutorRow tutorReward = GetTutorReward(num);
				if (tutorReward.IsAvailable())
				{
					return tutorReward.LV;
				}
			}
			return 0;
		}

		public int GetNextRewardLevel(int alv, bool excludeTarget = false)
		{
			for (int i = alv; i <= HighestRewardLevel; i++)
			{
				if (!excludeTarget || i != alv)
				{
					R_DesignTutorRow tutorReward = GetTutorReward(i);
					if (tutorReward.IsAvailable())
					{
						return tutorReward.LV;
					}
				}
			}
			return HighestRewardLevel;
		}
	}
}
