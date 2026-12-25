using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Gacha;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignGachaForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<int, Dictionary<int, GachaData>> GachaGroupDatas;

		public Dictionary<int, int> GachaGroupTotalRoles;

		public Dictionary<int, Dictionary<int, GachaData>> GachaGroupRatioDatas;

		public Dictionary<int, Dictionary<int, int>> GachaGroupRarityRole;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignGachaRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignGachaRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignGachaRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignGachaRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignGachaRow result;
				if (value != -1)
				{
					result = new R_DesignGachaRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignGachaRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignGachaRow);
					}
					result = new R_DesignGachaRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignGachaRow);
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
							num3 = R_DesignGachaRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignGachaRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				GachaGroupDatas = null;
				GachaGroupTotalRoles = null;
				GachaGroupRatioDatas = null;
				GachaGroupRarityRole = null;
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
				Debug.LogError("R_DesignGachaRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			int num = 0;
			GachaGroupDatas = new Dictionary<int, Dictionary<int, GachaData>>();
			GachaGroupRatioDatas = new Dictionary<int, Dictionary<int, GachaData>>();
			GachaGroupTotalRoles = new Dictionary<int, int>();
			GachaGroupRarityRole = new Dictionary<int, Dictionary<int, int>>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignGachaRow row = GetRow(enumerator.Current);
					num = row.GachaGroupId;
					if (num == 0)
					{
						continue;
					}
					if (!GachaGroupDatas.ContainsKey(num))
					{
						GachaGroupDatas[num] = new Dictionary<int, GachaData>();
						GachaGroupDatas[num][row.Id] = row.GachaData.Clone();
						GachaGroupRatioDatas[num] = new Dictionary<int, GachaData>();
						GachaGroupRatioDatas[num][row.GachaRarity] = row.GachaData.Clone();
					}
					else
					{
						GachaGroupDatas[num][row.Id] = row.GachaData.Clone();
						if (!GachaGroupRatioDatas[num].ContainsKey(row.GachaRarity))
						{
							GachaGroupRatioDatas[num][row.GachaRarity] = row.GachaData.Clone();
						}
						else
						{
							GachaGroupRatioDatas[num][row.GachaRarity].Add(row.GachaData.Clone());
						}
					}
					GachaGroupTotalRoles[num] = row.TotalRole;
					if (!GachaGroupRarityRole.ContainsKey(num))
					{
						GachaGroupRarityRole[num] = new Dictionary<int, int>();
					}
					for (int i = 0; i < row.Role.Length; i++)
					{
						if (row.Role[i] != 0)
						{
							GachaGroupRarityRole[num][row.Role[i]] = row.GachaRarity;
						}
					}
				}
			}
		}
	}
}
