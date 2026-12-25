using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignGuildBuildEquipForm : IDesignRTForm
	{
		private class SortBuildEquip : IComparer<R_DesignGuildBuildEquipRow>
		{
			public int Compare(R_DesignGuildBuildEquipRow x, R_DesignGuildBuildEquipRow y)
			{
				return x.sort.CompareTo(y.sort);
			}
		}

		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, Dictionary<int, R_DesignGuildBuildEquipRow>> BuildEquipMap;

		public List<int> BuildWeaponKeys;

		public List<int> BuildArmorKeys;

		public List<int> BuildQuartzKeys;

		public Dictionary<int, int> EqSubTypeMap;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignGuildBuildEquipRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignGuildBuildEquipRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignGuildBuildEquipRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignGuildBuildEquipRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignGuildBuildEquipRow result;
				if (value != -1)
				{
					result = new R_DesignGuildBuildEquipRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignGuildBuildEquipRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignGuildBuildEquipRow);
					}
					result = new R_DesignGuildBuildEquipRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignGuildBuildEquipRow);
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
							num3 = R_DesignGuildBuildEquipRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignGuildBuildEquipRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				BuildEquipMap = new Dictionary<int, Dictionary<int, R_DesignGuildBuildEquipRow>>();
				BuildWeaponKeys = new List<int>();
				BuildArmorKeys = new List<int>();
				BuildQuartzKeys = new List<int>();
				EqSubTypeMap = new Dictionary<int, int>();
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
				Debug.LogError("R_DesignGuildBuildEquipRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			if (BuildEquipMap == null)
			{
				BuildEquipMap = new Dictionary<int, Dictionary<int, R_DesignGuildBuildEquipRow>>();
			}
			if (EqSubTypeMap == null)
			{
				EqSubTypeMap = new Dictionary<int, int>();
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignGuildBuildEquipRow row = GetRow(enumerator.Current);
					if (!BuildEquipMap.ContainsKey(row.group))
					{
						BuildEquipMap.Add(row.group, new Dictionary<int, R_DesignGuildBuildEquipRow>());
					}
					BuildEquipMap[row.group].Add(row.level, row);
					if (!EqSubTypeMap.ContainsKey(row.eqSubType))
					{
						EqSubTypeMap[row.eqSubType] = row.group;
					}
				}
			}
			List<R_DesignGuildBuildEquipRow> list = new List<R_DesignGuildBuildEquipRow>();
			using (Dictionary<int, Dictionary<int, R_DesignGuildBuildEquipRow>>.KeyCollection.Enumerator enumerator2 = BuildEquipMap.Keys.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					list.Add(BuildEquipMap[enumerator2.Current][1]);
				}
			}
			list.Sort(new SortBuildEquip());
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].group / 100 == 1)
				{
					BuildWeaponKeys.Add(list[i].group);
				}
				else if (list[i].group / 100 == 2)
				{
					BuildArmorKeys.Add(list[i].group);
				}
				else if (list[i].group / 100 == 3)
				{
					BuildQuartzKeys.Add(list[i].group);
				}
			}
		}
	}
}
