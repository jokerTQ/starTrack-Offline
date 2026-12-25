using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignSalvageGroupForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, Dictionary<int, int>> allSkillIdGroup;

		public Dictionary<int, Dictionary<int, string>> allSkillSpriteGroup;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignSalvageGroupRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignSalvageGroupRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignSalvageGroupRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignSalvageGroupRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignSalvageGroupRow result;
				if (value != -1)
				{
					result = new R_DesignSalvageGroupRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignSalvageGroupRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignSalvageGroupRow);
					}
					result = new R_DesignSalvageGroupRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignSalvageGroupRow);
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
							num3 = R_DesignSalvageGroupRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignSalvageGroupRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				allSkillIdGroup = null;
				allSkillSpriteGroup = null;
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
				Debug.LogError("R_DesignSalvageGroupRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			allSkillIdGroup = new Dictionary<int, Dictionary<int, int>>();
			allSkillSpriteGroup = new Dictionary<int, Dictionary<int, string>>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignSalvageGroupRow row = GetRow(enumerator.Current);
					if (!string.IsNullOrEmpty(row.SkillIdGroup))
					{
						List<int> list = CommonUtil.ConvertStringToIntList(row.SkillIdGroup);
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						for (int i = 0; i < list.Count; i += 2)
						{
							dictionary.Add(list[i], list[i + 1]);
						}
						allSkillIdGroup.Add(enumerator.Current, dictionary);
						List<string> list2 = CommonUtil.ConvertStringToStringList(row.SkillSpriteGroup);
						Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
						for (int j = 0; j < list2.Count; j++)
						{
							dictionary2.Add(list[j * 2], list2[j]);
						}
						allSkillSpriteGroup.Add(enumerator.Current, dictionary2);
					}
				}
			}
		}

		public Dictionary<int, int> GetSkillIdGroupById(int id)
		{
			return allSkillIdGroup[id];
		}

		public Dictionary<int, string> GetSkillSpriteGroupById(int id)
		{
			return allSkillSpriteGroup[id];
		}
	}
}
