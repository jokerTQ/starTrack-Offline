using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignRoleAttributeBonusRuleForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, int> _maxPointLookUp;

		private Dictionary<int, int> _indicateValueLookUp;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignRoleAttributeBonusRuleRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignRoleAttributeBonusRuleRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignRoleAttributeBonusRuleRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignRoleAttributeBonusRuleRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignRoleAttributeBonusRuleRow result;
				if (value != -1)
				{
					result = new R_DesignRoleAttributeBonusRuleRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignRoleAttributeBonusRuleRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignRoleAttributeBonusRuleRow);
					}
					result = new R_DesignRoleAttributeBonusRuleRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignRoleAttributeBonusRuleRow);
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
							num3 = R_DesignRoleAttributeBonusRuleRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignRoleAttributeBonusRuleRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_maxPointLookUp = new Dictionary<int, int>();
				_indicateValueLookUp = new Dictionary<int, int>();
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
				Debug.LogError("R_DesignRoleAttributeBonusRuleRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public int GetMaxPoint(RoleAttribute attrID)
		{
			return GetMaxPoint((int)attrID);
		}

		public int GetMaxPoint(int attrID)
		{
			return _maxPointLookUp.ContainsKey(attrID) ? _maxPointLookUp[attrID] : 0;
		}

		public int GetIndicateValue(RoleAttribute attrID)
		{
			return GetIndicateValue((int)attrID);
		}

		public int GetIndicateValue(int attrID)
		{
			return _indicateValueLookUp.ContainsKey(attrID) ? _indicateValueLookUp[attrID] : 0;
		}

		public int GetConvertValue(int attrID, int point)
		{
			return GetIndicateValue(attrID) * point;
		}

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> GetAttrs(Dictionary<int, int> bonuses)
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>(RoleAttributeComparer.CommInst);
			using (Dictionary<int, int>.Enumerator enumerator = bonuses.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					dictionary[(RoleAttribute)enumerator.Current.Key] = new Dictionary<Game.Player.Common.ValueType, int>(ValueTypeComparer.CommInst) { 
					{
						Game.Player.Common.ValueType.Point,
						GetConvertValue(enumerator.Current.Key, enumerator.Current.Value)
					} };
				}
				return dictionary;
			}
		}

		public void OnParsed()
		{
			if (_maxPointLookUp == null)
			{
				_maxPointLookUp = new Dictionary<int, int>();
			}
			if (_indicateValueLookUp == null)
			{
				_indicateValueLookUp = new Dictionary<int, int>();
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignRoleAttributeBonusRuleRow row = GetRow(enumerator.Current);
					_maxPointLookUp.Add(row.AttrID, row.MaxPoint);
					_indicateValueLookUp.Add(row.AttrID, row.IndicateValue);
				}
			}
		}
	}
}
