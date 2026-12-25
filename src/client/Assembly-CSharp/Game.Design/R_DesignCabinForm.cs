using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignCabinForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, List<R_DesignCabinRow>> cabinGroupByOriginIDDic;

		private List<R_DesignCabinRow> rankZeroCabins;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public Dictionary<int, IDesignRTRow> Rows => GetAndCacheAllRows();

		public List<R_DesignCabinRow> RankZeroCabins => rankZeroCabins;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignCabinRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignCabinRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignCabinRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignCabinRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignCabinRow result;
				if (value != -1)
				{
					result = new R_DesignCabinRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignCabinRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignCabinRow);
					}
					result = new R_DesignCabinRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignCabinRow);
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
							num3 = R_DesignCabinRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignCabinRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				cabinGroupByOriginIDDic = new Dictionary<int, List<R_DesignCabinRow>>();
				rankZeroCabins = new List<R_DesignCabinRow>();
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
				Debug.LogError("R_DesignCabinRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			if (cabinGroupByOriginIDDic == null)
			{
				cabinGroupByOriginIDDic = new Dictionary<int, List<R_DesignCabinRow>>();
			}
			if (rankZeroCabins == null)
			{
				rankZeroCabins = new List<R_DesignCabinRow>();
			}
			foreach (R_DesignCabinRow value in Rows.Values)
			{
				if (!cabinGroupByOriginIDDic.ContainsKey(value.OriginID))
				{
					cabinGroupByOriginIDDic.Add(value.OriginID, new List<R_DesignCabinRow>());
				}
				cabinGroupByOriginIDDic[value.OriginID].Add(value);
				if (value.CabinRank == 0)
				{
					rankZeroCabins.Add(value);
				}
			}
		}

		public List<int> GetRecipeIDListByOriginalID(int originalID, int maxCabinRank)
		{
			List<int> list = new List<int>();
			if (cabinGroupByOriginIDDic.ContainsKey(originalID))
			{
				List<R_DesignCabinRow> list2 = cabinGroupByOriginIDDic[originalID];
				for (int i = 0; i < list2.Count; i++)
				{
					if (list2[i].CabinRank <= maxCabinRank && list2[i].ProduceRecipe > 0)
					{
						list.Add(list2[i].ProduceRecipe);
					}
				}
			}
			return list;
		}

		public int GetMaxRank(int originalID)
		{
			if (cabinGroupByOriginIDDic.ContainsKey(originalID))
			{
				return cabinGroupByOriginIDDic[originalID].Count - 1;
			}
			return 0;
		}
	}
}
