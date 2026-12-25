using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignKizunaBaseAdditionForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, float> _scoreLookUp;

		private int _maxScoreId;

		private int _maxScore;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignKizunaBaseAdditionRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignKizunaBaseAdditionRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignKizunaBaseAdditionRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignKizunaBaseAdditionRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignKizunaBaseAdditionRow result;
				if (value != -1)
				{
					result = new R_DesignKizunaBaseAdditionRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignKizunaBaseAdditionRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignKizunaBaseAdditionRow);
					}
					result = new R_DesignKizunaBaseAdditionRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignKizunaBaseAdditionRow);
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
							num3 = R_DesignKizunaBaseAdditionRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignKizunaBaseAdditionRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_scoreLookUp = new Dictionary<int, float>();
				_maxScoreId = 0;
				_maxScore = 0;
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
				Debug.LogError("R_DesignKizunaBaseAdditionRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			if (_scoreLookUp == null)
			{
				_scoreLookUp = new Dictionary<int, float>(RowCount);
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignKizunaBaseAdditionRow row = GetRow(enumerator.Current);
					if (_maxScore < row.RoleScore)
					{
						_maxScore = row.RoleScore;
						_maxScoreId = row.Id;
					}
					_scoreLookUp.Add(row.Id, row.AddPercent);
				}
			}
		}

		public float GetAdditionPercent(int roleScore)
		{
			int key = 0;
			if (roleScore >= _maxScore)
			{
				return _scoreLookUp[_maxScoreId];
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignKizunaBaseAdditionRow row = GetRow(enumerator.Current);
					if (roleScore < row.RoleScore)
					{
						key = row.Id - 1;
						break;
					}
				}
			}
			if (!_scoreLookUp.ContainsKey(key))
			{
				return 0f;
			}
			return _scoreLookUp[key];
		}
	}
}
