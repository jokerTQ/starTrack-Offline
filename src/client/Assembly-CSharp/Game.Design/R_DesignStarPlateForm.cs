using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignStarPlateForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private RoleGroupStarPlateData _emptyRoleGroupStarPlateData;

		public Dictionary<int, RoleGroupStarPlateData> roleGroupList;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignStarPlateRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignStarPlateRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignStarPlateRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignStarPlateRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignStarPlateRow result;
				if (value != -1)
				{
					result = new R_DesignStarPlateRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignStarPlateRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignStarPlateRow);
					}
					result = new R_DesignStarPlateRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignStarPlateRow);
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
							num3 = R_DesignStarPlateRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignStarPlateRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_emptyRoleGroupStarPlateData = new RoleGroupStarPlateData();
				roleGroupList = null;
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
				Debug.LogError("R_DesignStarPlateRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			roleGroupList = new Dictionary<int, RoleGroupStarPlateData>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignStarPlateRow row = GetRow(enumerator.Current);
					RoleGroupStarPlateData dicObjectValue = CommonUtil.GetDicObjectValue(roleGroupList, row.RoleGroup);
					dicObjectValue.slotElementList = CommonUtil.ConvertStringToIntList(row.SlotElement);
					SlotSkillGroupData dicObjectValue2 = CommonUtil.GetDicObjectValue(dicObjectValue.slotSkillGroupList, row.SlotSkillGroup);
					dicObjectValue2.slotName = row.SlotName;
					dicObjectValue2.openSlotCostId = row.OpenSlotCostId;
					dicObjectValue2.activeSlotList = CommonUtil.ConvertStringToIntList(row.ActiveSlot);
					dicObjectValue2.activeSlotNoLineList = CommonUtil.ConvertStringToStringList(row.ActiveSlotNoLine);
					SkillGroupData dicObjectValue3 = CommonUtil.GetDicObjectValue(dicObjectValue2.skillGroupList, row.SkillGroup);
					LevelSkillData dicObjectValue4 = CommonUtil.GetDicObjectValue(dicObjectValue3.levelSkillList, row.Level);
					dicObjectValue4.level = row.Level;
					dicObjectValue4.skillGroup = row.SkillGroup;
					dicObjectValue4.skillName = row.SkillName;
					dicObjectValue4.skillNote = row.SkillNote;
					dicObjectValue4.elementNeed = row.ElementNeed;
					dicObjectValue4.switchDataList = row.SwitchDataList;
				}
			}
		}

		public RoleGroupStarPlateData GetRoleGroupStarPlateData(int roleGroupID)
		{
			if (!roleGroupList.ContainsKey(roleGroupID))
			{
				Log.Error("roleGroupID = {0},design has no value", roleGroupID);
				return _emptyRoleGroupStarPlateData;
			}
			return roleGroupList[roleGroupID];
		}

		public SlotSkillGroupData GetSlotSkillGroupData(int roleGroupID, int chooseSlotSkillGroupID)
		{
			RoleGroupStarPlateData roleGroupStarPlateData = GetRoleGroupStarPlateData(roleGroupID);
			return roleGroupStarPlateData.GetSlotSkillGroupData(chooseSlotSkillGroupID);
		}
	}
}
