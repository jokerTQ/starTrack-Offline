using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignRoleForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, List<int>> _groupCharIdLookUp;

		private Dictionary<int, Dictionary<int, Dictionary<int, int>>> _avatarLookUp;

		private Dictionary<int, List<R_DesignRoleRow>> _avatarGroup;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public Dictionary<int, IDesignRTRow> Rows => GetAndCacheAllRows();

		public List<int> GroupIds
		{
			get
			{
				List<int> list = new List<int>();
				foreach (int key in _groupCharIdLookUp.Keys)
				{
					list.Add(key);
				}
				return list;
			}
		}

		public Dictionary<int, Dictionary<int, Dictionary<int, int>>> AvatarLookUp => _avatarLookUp;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignRoleRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignRoleRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignRoleRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignRoleRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignRoleRow result;
				if (value != -1)
				{
					result = new R_DesignRoleRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignRoleRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignRoleRow);
					}
					result = new R_DesignRoleRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignRoleRow);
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
							num3 = R_DesignRoleRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignRoleRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_groupCharIdLookUp = null;
				_avatarLookUp = null;
				_avatarGroup = null;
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
				Debug.LogError("R_DesignRoleRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public bool ContainsGroupID(int id)
		{
			return _groupCharIdLookUp.ContainsKey(id);
		}

		public int GetMaxRankId(int id)
		{
			R_DesignRoleRow row = GetRow(id);
			int id2 = row.Id;
			while (row.Next != 0 && row.Next != row.Id)
			{
				row = GetRow(row.Next);
				id2 = row.Id;
			}
			while (row.SpecialNext != 0 && row.SpecialNext != row.Id)
			{
				row = GetRow(row.SpecialNext);
				id2 = row.Id;
			}
			return id2;
		}

		public List<int> GetRoleIdListByGroupId(int groupId)
		{
			List<int> value = null;
			if (_groupCharIdLookUp.TryGetValue(groupId, out value))
			{
				return value;
			}
			return new List<int>(0);
		}

		public bool HasAvatarId(int id)
		{
			return _avatarGroup.ContainsKey(id);
		}

		public List<R_DesignRoleRow> GetAvatarGroup(int avatarId)
		{
			if (!_avatarGroup.ContainsKey(avatarId))
			{
				return new List<R_DesignRoleRow>();
			}
			return _avatarGroup[avatarId];
		}

		public void OnParsed()
		{
			_groupCharIdLookUp = new Dictionary<int, List<int>>();
			_avatarLookUp = new Dictionary<int, Dictionary<int, Dictionary<int, int>>>();
			foreach (R_DesignRoleRow value in Rows.Values)
			{
				if (value.Next != 0 && !HasRow(value.Next))
				{
					Debug.LogError($"id {value.Id}, {value.Next.ToString()} role id {value.Next} is null.");
				}
				if (value.Faction != 0)
				{
					continue;
				}
				if (_groupCharIdLookUp.ContainsKey(value.RoleGroup))
				{
					_groupCharIdLookUp[value.RoleGroup].Add(value.Id);
				}
				else
				{
					List<int> list = new List<int>();
					list.Add(value.Id);
					_groupCharIdLookUp.Add(value.RoleGroup, list);
				}
				if (value.AvatarId == 0)
				{
					continue;
				}
				if (value.AvatarSwitchGroup != 0)
				{
					if (!_avatarLookUp.ContainsKey(value.RoleGroup))
					{
						_avatarLookUp[value.RoleGroup] = new Dictionary<int, Dictionary<int, int>>();
					}
					if (!_avatarLookUp[value.RoleGroup].ContainsKey(value.AvatarSwitchGroup))
					{
						_avatarLookUp[value.RoleGroup][value.AvatarSwitchGroup] = new Dictionary<int, int>();
					}
					_avatarLookUp[value.RoleGroup][value.AvatarSwitchGroup].Add(value.AvatarId, value.Id);
				}
				else
				{
					Debug.LogWarning($"the role {value.Id} has avatar ID but without avatar switch info");
				}
			}
			_avatarGroup = new Dictionary<int, List<R_DesignRoleRow>>();
			foreach (R_DesignRoleRow value2 in Rows.Values)
			{
				if (value2.AvatarId != 0)
				{
					if (!_avatarGroup.ContainsKey(value2.AvatarId))
					{
						_avatarGroup.Add(value2.AvatarId, new List<R_DesignRoleRow>());
					}
					_avatarGroup[value2.AvatarId].Add(value2);
				}
			}
		}
	}
}
