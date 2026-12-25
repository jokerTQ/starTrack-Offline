using System;
using System.Collections.Generic;
using Game.Battle.Skill;
using Game.Core.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignSkillForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private List<int> _artList;

		private Dictionary<int, List<R_DesignSkillRow>> _skillGroupList;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public List<int> Arts => _artList;

		public Dictionary<int, List<R_DesignSkillRow>> SkillGroupList => _skillGroupList;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignSkillRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignSkillRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignSkillRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignSkillRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignSkillRow result;
				if (value != -1)
				{
					result = new R_DesignSkillRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignSkillRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignSkillRow);
					}
					result = new R_DesignSkillRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignSkillRow);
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
							num3 = R_DesignSkillRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignSkillRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_artList = null;
				_skillGroupList = null;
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
				Debug.LogError("R_DesignSkillRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public int GetMinimumLevelSkillIDInGroupBySkillID(int skillID)
		{
			if (!HasRow(skillID))
			{
				return 0;
			}
			return GetMinimumLevelSkillIDInGroupBySkillGroupID(GetRow(skillID).SkillGroup);
		}

		public int GetMinimumLevelSkillIDInGroupBySkillGroupID(int skillGroupID)
		{
			int result = 0;
			if (!_skillGroupList.ContainsKey(skillGroupID))
			{
				return result;
			}
			int num = 0;
			List<R_DesignSkillRow> list = _skillGroupList[skillGroupID];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].SkillLV < num || num == 0)
				{
					num = list[i].SkillLV;
					result = list[i].Id;
				}
			}
			return result;
		}

		public int GetMaximumLevelInGroupBySkillID(int skillID)
		{
			if (!HasRow(skillID))
			{
				return 0;
			}
			return GetMaximumLevelInGroupByGroupID(GetRow(skillID).SkillGroup);
		}

		public int GetMaximumLevelInGroupByGroupID(int groupID)
		{
			int num = 0;
			if (!_skillGroupList.ContainsKey(groupID))
			{
				return num;
			}
			List<R_DesignSkillRow> list = _skillGroupList[groupID];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].SkillLV > num)
				{
					num = list[i].SkillLV;
				}
			}
			return num;
		}

		private void LogNotExist(string strLogNotFoundHead, int iRowID)
		{
			if (BR.GDeveLog && !string.IsNullOrEmpty(strLogNotFoundHead))
			{
				Log.Error(strLogNotFoundHead + "取技能名稱失敗! ID=" + iRowID + " 資料不存在!");
			}
		}

		public string GetSkillName(int id, string strLogNotFoundHead = null)
		{
			R_DesignSkillRow row = GetRow(id);
			if (!row.IsAvailable())
			{
				LogNotExist(strLogNotFoundHead, id);
				return null;
			}
			return row.Name;
		}

		public string GetSkillScriptName(int id, string strLogNotFoundHead = null)
		{
			R_DesignSkillRow row = GetRow(id);
			if (!row.IsAvailable())
			{
				LogNotExist(strLogNotFoundHead, id);
				return null;
			}
			return row.Script;
		}

		public int[] GetSkillElementsNeed(int iID)
		{
			R_DesignSkillRow row = GetRow(iID);
			if (!row.IsAvailable())
			{
				return null;
			}
			return row.GetElementsNeed();
		}

		public Dictionary<int, int> GetSkillElementsNeed2(int iID)
		{
			R_DesignSkillRow row = GetRow(iID);
			if (!row.IsAvailable())
			{
				return null;
			}
			return row.GetElementsNeed2();
		}

		public string GetSkillNote1(int iID)
		{
			R_DesignSkillRow row = GetRow(iID);
			if (!row.IsAvailable())
			{
				return null;
			}
			return row.GetNote1();
		}

		public string GetSkillNote2(int iID, bool bAllowZero)
		{
			R_DesignSkillRow row = GetRow(iID);
			if (!row.IsAvailable())
			{
				return null;
			}
			return row.GetNote2(bAllowZero);
		}

		public SkillInfo GetSkillInfo(int id, bool bClone = false, string strLogNotFoundHead = null)
		{
			int num = 0;
			try
			{
				num = 1;
				R_DesignSkillRow row = GetRow(id);
				if (!row.IsAvailable())
				{
					LogNotExist(strLogNotFoundHead, id);
					return null;
				}
				num = 2;
				return (!bClone) ? row.Skill : row.Skill.DoClone();
			}
			catch (Exception ex)
			{
				num = 3;
				Debug.LogError("SkillForm Get SkillInfo ID:[" + id + "] Step= " + num + " Error! " + ex.Message + " ,TRACE: " + ex.StackTrace);
				return null;
			}
		}

		public void OnParsed()
		{
			_artList = new List<int>();
			_skillGroupList = new Dictionary<int, List<R_DesignSkillRow>>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignSkillRow row = GetRow(enumerator.Current);
					if (row.Type == EnType.Magic && !row.MobArt)
					{
						_artList.Add(enumerator.Current);
					}
					int skillGroup = row.SkillGroup;
					if (skillGroup != 0)
					{
						if (_skillGroupList.ContainsKey(skillGroup))
						{
							_skillGroupList[skillGroup].Add(row);
							continue;
						}
						List<R_DesignSkillRow> list = new List<R_DesignSkillRow>();
						list.Add(row);
						_skillGroupList.Add(skillGroup, list);
					}
				}
			}
		}
	}
}
