using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignEquipmentForm : IDesignRTForm
	{
		private const int W_CRITICAL_TEXT_ID = 1229;

		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		public Dictionary<RoleAttribute, string> AttrText;

		public static readonly bool USE_EXTRA_ATTRS = true;

		public static readonly bool USE_ENCHANT_ATTRS = true;

		private static string _strSWCritical;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public static string SWCritical
		{
			get
			{
				if (_strSWCritical == null)
				{
					_strSWCritical = RTDesignUtil.TextForm.GetRow(1229).Text;
				}
				return _strSWCritical;
			}
		}

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignEquipmentRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignEquipmentRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignEquipmentRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignEquipmentRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignEquipmentRow result;
				if (value != -1)
				{
					result = new R_DesignEquipmentRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignEquipmentRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignEquipmentRow);
					}
					result = new R_DesignEquipmentRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignEquipmentRow);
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
							num3 = R_DesignEquipmentRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignEquipmentRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				AttrText = new Dictionary<RoleAttribute, string>();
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
				Debug.LogError("R_DesignEquipmentRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			SetAttrText();
		}

		private void SetAttrText()
		{
			int num = 2001500;
			AttrText = new Dictionary<RoleAttribute, string>(RoleAttributeComparer.CommInst);
			for (int i = 1; i < 58; i++)
			{
				AttrText[(RoleAttribute)i] = CommonUtil.GetText(num + i);
			}
		}

		public string AddExtraRateText(RoleAttribute attr, string desc)
		{
			switch (attr)
			{
			case RoleAttribute.HitExtraRate:
			case RoleAttribute.MissExtraRate:
			case RoleAttribute.CriticalExtraRate:
			case RoleAttribute.EarthAdd:
			case RoleAttribute.WaterAdd:
			case RoleAttribute.FireAdd:
			case RoleAttribute.WindAdd:
			case RoleAttribute.TimeAdd:
			case RoleAttribute.SpaceAdd:
			case RoleAttribute.MirageAdd:
				desc += "%";
				break;
			}
			return desc;
		}

		public string GetAttrText(RoleAttribute roleAttribute)
		{
			if (AttrText.ContainsKey(roleAttribute))
			{
				return AttrText[roleAttribute];
			}
			Log.Error("錯誤!， roleAttribute = {0}, 在 AttrText 中沒有值", roleAttribute.ToString());
			return string.Empty;
		}
	}
}
