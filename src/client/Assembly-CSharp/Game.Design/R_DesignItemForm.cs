using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Item;
using Game.Player.Backpack;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignItemForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, List<int>> _groupItemIdLookUp;

		private Dictionary<int, List<int>> _equipmentGroupItemIDLookUp;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public List<int> GroupIds
		{
			get
			{
				CreateItemGroup();
				List<int> list = new List<int>();
				foreach (int key in _groupItemIdLookUp.Keys)
				{
					list.Add(key);
				}
				return list;
			}
		}

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignItemRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignItemRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignItemRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignItemRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignItemRow result;
				if (value != -1)
				{
					result = new R_DesignItemRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignItemRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignItemRow);
					}
					result = new R_DesignItemRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignItemRow);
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
							num3 = R_DesignItemRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignItemRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_groupItemIdLookUp = null;
				_equipmentGroupItemIDLookUp = null;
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
				Debug.LogError("R_DesignItemRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public ItemStruct GetItemStruct(int id, bool bClone = true)
		{
			if (!HasRow(id))
			{
				Log.Error($"The Row ID: {id} is not in form");
				return null;
			}
			if (bClone)
			{
				return GetRow(id).ItemStruct.Clone();
			}
			return GetRow(id).ItemStruct;
		}

		public bool ContainsGroupID(int id)
		{
			CreateItemGroup();
			return _groupItemIdLookUp.ContainsKey(id);
		}

		public List<int> GetItemsListByGroupId(int groupId)
		{
			CreateItemGroup();
			if (_groupItemIdLookUp.ContainsKey(groupId))
			{
				return _groupItemIdLookUp[groupId];
			}
			return new List<int>();
		}

		private void CreateItemGroup()
		{
			if (_groupItemIdLookUp != null)
			{
				return;
			}
			_groupItemIdLookUp = new Dictionary<int, List<int>>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignItemRow row = GetRow(enumerator.Current);
					if (!_groupItemIdLookUp.ContainsKey(row.Class))
					{
						_groupItemIdLookUp[row.Class] = new List<int>();
					}
					_groupItemIdLookUp[row.Class].Add(row.Id);
				}
			}
		}

		public List<int> GetEquipmentItemListByGroupID(int groupID)
		{
			CreateEquipmentItemGroupData();
			return (!_equipmentGroupItemIDLookUp.ContainsKey(groupID)) ? new List<int>() : _equipmentGroupItemIDLookUp[groupID];
		}

		private void CreateEquipmentItemGroupData()
		{
			if (_equipmentGroupItemIDLookUp != null)
			{
				return;
			}
			_equipmentGroupItemIDLookUp = new Dictionary<int, List<int>>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignItemRow row = GetRow(enumerator.Current);
					if (!IsEquipmentItem((ItemType)row.Class))
					{
						continue;
					}
					int param = row.Param2;
					if (param != 0)
					{
						if (!_equipmentGroupItemIDLookUp.ContainsKey(param))
						{
							_equipmentGroupItemIDLookUp[param] = new List<int>();
						}
						_equipmentGroupItemIDLookUp[param].Add(row.Id);
					}
				}
			}
		}

		private bool IsEquipmentItem(ItemType type)
		{
			return type == ItemType.Accessories || type == ItemType.Weapon || type == ItemType.Armor || type == ItemType.Boots;
		}

		public void OnParsed()
		{
		}
	}
}
