using System;
using System.Collections.Generic;
using Game.Core.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignEndlessTowerForm : IDesignRTForm
	{
		private class TowerSort : IComparer<R_DesignEndlessTowerRow>
		{
			public int Compare(R_DesignEndlessTowerRow x, R_DesignEndlessTowerRow y)
			{
				if (x.Sort > y.Sort)
				{
					return 1;
				}
				if (x.Sort == y.Sort)
				{
					return 0;
				}
				return -1;
			}
		}

		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, List<R_DesignEndlessTowerRow>> _groupRows;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignEndlessTowerRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignEndlessTowerRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignEndlessTowerRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignEndlessTowerRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignEndlessTowerRow result;
				if (value != -1)
				{
					result = new R_DesignEndlessTowerRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignEndlessTowerRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignEndlessTowerRow);
					}
					result = new R_DesignEndlessTowerRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignEndlessTowerRow);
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
							num3 = R_DesignEndlessTowerRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignEndlessTowerRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_groupRows = new Dictionary<int, List<R_DesignEndlessTowerRow>>();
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
				Debug.LogError("R_DesignEndlessTowerRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public List<R_DesignEndlessTowerRow> GetGroupRows(int group)
		{
			if (!_groupRows.ContainsKey(group))
			{
				Log.Warn("Has no group rows:{0}", group);
				return new List<R_DesignEndlessTowerRow>();
			}
			return _groupRows[group];
		}

		public R_DesignEndlessTowerRow GetStageRowByIndex(int group, int nextId)
		{
			List<R_DesignEndlessTowerRow> groupRows = GetGroupRows(group);
			if (groupRows.Count <= nextId)
			{
				return default(R_DesignEndlessTowerRow);
			}
			return groupRows[nextId];
		}

		public void OnParsed()
		{
			if (_groupRows == null)
			{
				_groupRows = new Dictionary<int, List<R_DesignEndlessTowerRow>>();
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignEndlessTowerRow row = GetRow(enumerator.Current);
					if (!_groupRows.ContainsKey(row.Group))
					{
						_groupRows[row.Group] = new List<R_DesignEndlessTowerRow>();
					}
					if (!dictionary.ContainsKey(row.Group))
					{
						dictionary[row.Group] = 0;
					}
					if (!_groupRows[row.Group].Find((R_DesignEndlessTowerRow x) => x.Id == row.Id).IsAvailable())
					{
						row.Index = dictionary[row.Group];
						_groupRows[row.Group].Add(row);
						dictionary[row.Group] = dictionary[row.Group] + 1;
					}
				}
			}
			using (Dictionary<int, List<R_DesignEndlessTowerRow>>.KeyCollection.Enumerator enumerator2 = _groupRows.Keys.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_groupRows[enumerator2.Current].Sort(new TowerSort());
				}
			}
		}

		public List<int> GetGroupRowIDs()
		{
			return new List<int>(_groupRows.Keys);
		}
	}
}
