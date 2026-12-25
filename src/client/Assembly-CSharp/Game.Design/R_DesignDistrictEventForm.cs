using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignDistrictEventForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, Dictionary<int, R_DesignDistrictEventRow>> DistrictNpcEventLookup;

		public Dictionary<int, Dictionary<int, string>> DistrictLookup;

		public Dictionary<int, Dictionary<int, int>> CityQuestList;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignDistrictEventRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignDistrictEventRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignDistrictEventRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignDistrictEventRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignDistrictEventRow result;
				if (value != -1)
				{
					result = new R_DesignDistrictEventRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignDistrictEventRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignDistrictEventRow);
					}
					result = new R_DesignDistrictEventRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignDistrictEventRow);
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
							num3 = R_DesignDistrictEventRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignDistrictEventRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				DistrictNpcEventLookup = new Dictionary<int, Dictionary<int, R_DesignDistrictEventRow>>();
				DistrictLookup = new Dictionary<int, Dictionary<int, string>>();
				CityQuestList = new Dictionary<int, Dictionary<int, int>>();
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
				Debug.LogError("R_DesignDistrictEventRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			if (DistrictNpcEventLookup == null)
			{
				DistrictNpcEventLookup = new Dictionary<int, Dictionary<int, R_DesignDistrictEventRow>>();
			}
			if (DistrictLookup == null)
			{
				DistrictLookup = new Dictionary<int, Dictionary<int, string>>();
			}
			if (CityQuestList == null)
			{
				CityQuestList = new Dictionary<int, Dictionary<int, int>>();
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignDistrictEventRow row = GetRow(enumerator.Current);
					if (!DistrictNpcEventLookup.ContainsKey(row.NpcID))
					{
						Dictionary<int, R_DesignDistrictEventRow> dictionary = new Dictionary<int, R_DesignDistrictEventRow>();
						dictionary.Add(row.Id, row);
						DistrictNpcEventLookup.Add(row.NpcID, dictionary);
					}
					else
					{
						DistrictNpcEventLookup[row.NpcID].Add(row.Id, row);
					}
					R_DesignExplorationCommonRow row2 = RTDesignUtil.ExplorationCommonForm.GetRow(row.DistrictID);
					if (!DistrictLookup.ContainsKey(row.CityID))
					{
						Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
						dictionary2.Add(row.DistrictID, row2.PrefabName);
						DistrictLookup.Add(row.CityID, dictionary2);
					}
					else if (!DistrictLookup[row.CityID].ContainsKey(row.DistrictID))
					{
						DistrictLookup[row.CityID].Add(row.DistrictID, row2.PrefabName);
					}
					if (!CityQuestList.ContainsKey(row.CityID))
					{
						Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
						dictionary3.Add(row.QuestID, row.Id);
						CityQuestList.Add(row.CityID, dictionary3);
					}
					else if (!CityQuestList[row.CityID].ContainsKey(row.QuestID))
					{
						CityQuestList[row.CityID].Add(row.QuestID, row.Id);
					}
				}
			}
		}
	}
}
