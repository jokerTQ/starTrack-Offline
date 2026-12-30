using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignCraftLearningForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, List<R_DesignCraftLearningRow>> _craftGroup;

		private Dictionary<int, int> _skillCraftGroup;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignCraftLearningRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignCraftLearningRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignCraftLearningRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignCraftLearningRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignCraftLearningRow result;
				if (value != -1)
				{
					result = new R_DesignCraftLearningRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignCraftLearningRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignCraftLearningRow);
					}
					result = new R_DesignCraftLearningRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignCraftLearningRow);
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
							num3 = R_DesignCraftLearningRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignCraftLearningRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_craftGroup = null;
				_skillCraftGroup = null;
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
				Debug.LogError("R_DesignCraftLearningRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		/// <summary>Whether the craft group has any row; callers that only probe a role row must not let GetCraftGroup throw.</summary>
		public bool HasCraftGroup(int groupId)
		{
			return _craftGroup != null && _craftGroup.ContainsKey(groupId);
		}

		public List<R_DesignCraftLearningRow> GetCraftGroup(int groupId)
		{
			if (!_craftGroup.ContainsKey(groupId))
			{
				Log.Error($"Craft group is out of range: {groupId}.");
			}
			return _craftGroup[groupId];
		}

		public bool IsAuraSkill(int skillID)
		{
			int skillGroup = RTDesignUtil.SkillForm.GetRow(skillID).SkillGroup;
			if (_skillCraftGroup.ContainsKey(skillGroup))
			{
				int groupId = _skillCraftGroup[skillGroup];
				List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(groupId);
				for (int i = 0; i < craftGroup.Count; i++)
				{
					R_DesignCraftLearningRow r_DesignCraftLearningRow = craftGroup[i];
					if (skillGroup != r_DesignCraftLearningRow.Skill)
					{
						continue;
					}
					for (int j = 0; j < r_DesignCraftLearningRow.Condition.Length; j++)
					{
						if (r_DesignCraftLearningRow.Condition[j] == CraftLearningCond.Aura)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public List<int> GetSkillsByLevel(int groupId, int startLevel, int endLevel)
		{
			List<int> list = new List<int>();
			if (_craftGroup.ContainsKey(groupId))
			{
				for (int i = 0; i < _craftGroup[groupId].Count; i++)
				{
					CraftLearningCond craftLearningCond = _craftGroup[groupId][i].Condition[0];
					int num = _craftGroup[groupId][i].Param[0, 0];
					if (craftLearningCond == CraftLearningCond.Rarity && num >= startLevel && num <= endLevel)
					{
						list.Add(_craftGroup[groupId][i].Skill);
					}
				}
				list.Sort();
			}
			return list;
		}

		public void OnParsed()
		{
			_craftGroup = new Dictionary<int, List<R_DesignCraftLearningRow>>();
			_craftGroup.Add(0, new List<R_DesignCraftLearningRow>());
			_skillCraftGroup = new Dictionary<int, int>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignCraftLearningRow row = GetRow(enumerator.Current);
					if (!_craftGroup.ContainsKey(row.Group))
					{
						_craftGroup.Add(row.Group, new List<R_DesignCraftLearningRow>());
					}
					_craftGroup[row.Group].Add(row);
					if (!_skillCraftGroup.ContainsKey(row.Skill))
					{
						_skillCraftGroup[row.Skill] = row.Group;
					}
				}
			}
		}
	}
}
