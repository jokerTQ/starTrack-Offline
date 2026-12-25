using System;
using System.Collections.Generic;
using Game.Core.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignBooktabsForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>> BooktabsMaintitleParamKey;

		public Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>> BooktabsMaintitleBelongKey;

		public Dictionary<int, List<R_DesignBooktabsRow>> BooktabsMaintitleKey;

		public Dictionary<int, int> BooktabsNumber;

		public Dictionary<int, int> BooktabsMaxTitleLevel;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignBooktabsRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignBooktabsRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignBooktabsRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignBooktabsRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignBooktabsRow result;
				if (value != -1)
				{
					result = new R_DesignBooktabsRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignBooktabsRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignBooktabsRow);
					}
					result = new R_DesignBooktabsRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignBooktabsRow);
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
							num3 = R_DesignBooktabsRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignBooktabsRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				BooktabsMaintitleParamKey = new Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>>();
				BooktabsMaintitleBelongKey = new Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>>();
				BooktabsMaintitleKey = new Dictionary<int, List<R_DesignBooktabsRow>>();
				BooktabsNumber = new Dictionary<int, int>();
				BooktabsMaxTitleLevel = new Dictionary<int, int>();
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
				Debug.LogError("R_DesignBooktabsRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			BooktabsMaintitleParamKey = new Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>>();
			BooktabsMaintitleBelongKey = new Dictionary<int, Dictionary<int, List<R_DesignBooktabsRow>>>();
			BooktabsMaintitleKey = new Dictionary<int, List<R_DesignBooktabsRow>>();
			BooktabsNumber = new Dictionary<int, int>();
			BooktabsMaxTitleLevel = new Dictionary<int, int>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignBooktabsRow row = GetRow(enumerator.Current);
					if (!BooktabsMaintitleParamKey.ContainsKey(row.Maintitle))
					{
						List<R_DesignBooktabsRow> list = new List<R_DesignBooktabsRow>();
						list.Add(row);
						Dictionary<int, List<R_DesignBooktabsRow>> dictionary = new Dictionary<int, List<R_DesignBooktabsRow>>();
						dictionary.Add(row.Param, list);
						BooktabsMaintitleParamKey.Add(row.Maintitle, dictionary);
					}
					else if (!BooktabsMaintitleParamKey[row.Maintitle].ContainsKey(row.Param))
					{
						List<R_DesignBooktabsRow> list2 = new List<R_DesignBooktabsRow>();
						list2.Add(row);
						BooktabsMaintitleParamKey[row.Maintitle].Add(row.Param, list2);
					}
					else if (BooktabsMaintitleParamKey[row.Maintitle].ContainsKey(row.Param))
					{
						BooktabsMaintitleParamKey[row.Maintitle][row.Param].Add(row);
					}
					if (!BooktabsMaintitleBelongKey.ContainsKey(row.Maintitle))
					{
						List<R_DesignBooktabsRow> list3 = new List<R_DesignBooktabsRow>();
						list3.Add(row);
						Dictionary<int, List<R_DesignBooktabsRow>> dictionary2 = new Dictionary<int, List<R_DesignBooktabsRow>>();
						dictionary2.Add(row.Belong, list3);
						BooktabsMaintitleBelongKey.Add(row.Maintitle, dictionary2);
					}
					else if (!BooktabsMaintitleBelongKey[row.Maintitle].ContainsKey(row.Belong))
					{
						CensorBelongValue(row);
						List<R_DesignBooktabsRow> list4 = new List<R_DesignBooktabsRow>();
						list4.Add(row);
						BooktabsMaintitleBelongKey[row.Maintitle].Add(row.Belong, list4);
					}
					else if (BooktabsMaintitleBelongKey[row.Maintitle].ContainsKey(row.Belong))
					{
						BooktabsMaintitleBelongKey[row.Maintitle][row.Belong].Add(row);
					}
					if (!BooktabsMaintitleKey.ContainsKey(row.Maintitle))
					{
						List<R_DesignBooktabsRow> list5 = new List<R_DesignBooktabsRow>();
						list5.Add(row);
						BooktabsMaintitleKey.Add(row.Maintitle, list5);
					}
					else
					{
						BooktabsMaintitleKey[row.Maintitle].Add(row);
					}
					if (!BooktabsNumber.ContainsKey(row.Maintitle))
					{
						BooktabsNumber[row.Maintitle] = 0;
					}
					if (!BooktabsMaxTitleLevel.ContainsKey(row.Maintitle))
					{
						BooktabsMaxTitleLevel[row.Maintitle] = 0;
					}
					if (row.Belong > 0)
					{
						Dictionary<int, int> booktabsNumber;
						Dictionary<int, int> dictionary3 = (booktabsNumber = BooktabsNumber);
						int maintitle;
						int key = (maintitle = row.Maintitle);
						maintitle = booktabsNumber[maintitle];
						dictionary3[key] = maintitle + 1;
					}
					if (row.Titlelevel > BooktabsMaxTitleLevel[row.Maintitle])
					{
						BooktabsMaxTitleLevel[row.Maintitle] = row.Titlelevel;
					}
				}
			}
		}

		private void CensorBelongValue(R_DesignBooktabsRow row)
		{
			if (!HasRow(row.Belong))
			{
				Log.Error("**Booktabs Table Error** Booktabs Table Belong Value '{0}' , Points to a nonexistent Booktabs Id", row.Belong);
			}
			else if (GetRow(row.Belong).Maintitle != row.Maintitle)
			{
				Log.Error("**Booktabs Table Error** Booktabs Table Belong Value '{0}' Pointing Booktabs ID, Two belong to different 'Maintitle'", row.Belong);
			}
		}
	}
}
