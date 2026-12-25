using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignKizunaUnlockForm : IDesignRTForm
	{
		private const int _MAX_COUNT = 8;

		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, int> _countLookUP;

		public Dictionary<int, int> RarityLookUP;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignKizunaUnlockRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignKizunaUnlockRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignKizunaUnlockRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignKizunaUnlockRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignKizunaUnlockRow result;
				if (value != -1)
				{
					result = new R_DesignKizunaUnlockRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignKizunaUnlockRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignKizunaUnlockRow);
					}
					result = new R_DesignKizunaUnlockRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignKizunaUnlockRow);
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
							num3 = R_DesignKizunaUnlockRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignKizunaUnlockRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_countLookUP = new Dictionary<int, int>();
				RarityLookUP = new Dictionary<int, int>();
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
				Debug.LogError("R_DesignKizunaUnlockRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public int GetRarityByCount(int count)
		{
			if (_countLookUP.ContainsKey(count))
			{
				return _countLookUP[count];
			}
			return 0;
		}

		public void OnParsed()
		{
			if (RarityLookUP == null)
			{
				RarityLookUP = new Dictionary<int, int>();
			}
			if (_countLookUP == null)
			{
				_countLookUP = new Dictionary<int, int>();
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignKizunaUnlockRow row = GetRow(enumerator.Current);
					if (!RarityLookUP.ContainsKey(row.RoleRarity))
					{
						RarityLookUP.Add(row.RoleRarity, row.UnlockCount);
					}
				}
			}
			for (int i = 0; i < 8; i++)
			{
				R_DesignKizunaUnlockRow r_DesignKizunaUnlockRow = FindNearestCountRow(i + 1);
				_countLookUP.Add(i, r_DesignKizunaUnlockRow.RoleRarity);
			}
		}

		private R_DesignKizunaUnlockRow FindNearestCountRow(int count)
		{
			R_DesignKizunaUnlockRow result = default(R_DesignKizunaUnlockRow);
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignKizunaUnlockRow row = GetRow(enumerator.Current);
					if (!result.IsAvailable())
					{
						result = row;
					}
					else if (count < row.UnlockCount)
					{
						if (row.UnlockCount < result.UnlockCount)
						{
							result = row;
						}
					}
					else if (count == row.UnlockCount)
					{
						if (result.UnlockCount != row.UnlockCount)
						{
							result = row;
						}
						else if (row.RoleRarity < result.RoleRarity)
						{
							result = row;
						}
					}
				}
				return result;
			}
		}
	}
}
