using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Design;
using Game.Player.Trigger.Action;
using Game.Player.Trigger.Condition;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignTriggerForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private R_DesignTriggerRow _Empty;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsMap != null) ? _rowsMap.Count : 0;

		public Dictionary<int, IDesignRTRow> Rows => _rowsMap;

		public bool HasRow(int iRowId)
		{
			return _rowsMap != null && _rowsMap.ContainsKey(iRowId);
		}

		public R_DesignTriggerRow GetRow(int iRowId)
		{
			if (!_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
			{
				return null;
			}
			return (R_DesignTriggerRow)RTDesignManager.GTempGet;
		}

		public bool CheckTimeStamp(int iCheck)
		{
			return _miTimeStamp.Equals(iCheck);
		}

		public string ReadFileBytes(byte[] aryBys, bool isIosAryBys = false)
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
				if (!isIosAryBys)
				{
					_rowsMap = null;
				}
				if (num2 > 0)
				{
					if (!isIosAryBys)
					{
						_rowsMap = new Dictionary<int, IDesignRTRow>(num2);
					}
					BytesString.FUseCopy = true;
					for (int i = 0; i < num2; i++)
					{
						num = i;
						rtRead_DesignTriggerRow data = new rtRead_DesignTriggerRow(aryBys, ref iReadPos);
						R_DesignTriggerRow value = new R_DesignTriggerRow(data);
						_rowsMap[data._id] = value;
					}
				}
				return null;
			}
			catch (Exception ex)
			{
				return $"讀取 {GetType().Name} 的第 {num} 筆發生錯誤! 訊息: {ex.Message}";
			}
			finally
			{
				BytesString.FUseCopy = false;
			}
		}

		public void DoParseAll()
		{
			try
			{
				if (_rowsMap != null && _rowsMap.Count > 0)
				{
					foreach (IDesignRTRow value in _rowsMap.Values)
					{
						value.OnParsed();
					}
				}
				OnParsed();
				IsAvailable = true;
			}
			catch (Exception ex)
			{
				Debug.LogError("R_DesignTriggerRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		internal R_DesignTriggerRow SafeGetRow(int iRowId)
		{
			if (!HasRow(iRowId))
			{
				if (_Empty == null)
				{
					_Empty = Activator.CreateInstance<R_DesignTriggerRow>();
				}
				return _Empty;
			}
			return GetRow(iRowId);
		}

		public bool TryGetRow(int iRowId, out R_DesignTriggerRow cRow)
		{
			cRow = null;
			if (_rowsMap == null || _rowsMap.Count <= 0)
			{
				return false;
			}
			IDesignRTRow value = null;
			if (!_rowsMap.TryGetValue(iRowId, out value))
			{
				return false;
			}
			cRow = (R_DesignTriggerRow)value;
			return true;
		}

		public bool IsClientTriggerable(int id)
		{
			return SafeGetRow(id).ClientTriggerable;
		}

		public int GetTriggerFailTriggerId(int id)
		{
			return SafeGetRow(id).TriggerFailTriggerId;
		}

		public int GetSaveGameEvent(int id)
		{
			return SafeGetRow(id).SaveGameEvent;
		}

		public bool HasAnyCondition(int id)
		{
			return SafeGetRow(id).HasAnyCondition();
		}

		public bool HasAnyAction(int id)
		{
			return SafeGetRow(id).HasAnyAction();
		}

		public bool HasCondition(int id, int conditionId)
		{
			return SafeGetRow(id).HasCondition(conditionId);
		}

		public bool HasAction(int id, int actionId)
		{
			return SafeGetRow(id).HasAction(actionId);
		}

		public ITriggerCondition[] GetConditions(int id, int conditionId)
		{
			return SafeGetRow(id).GetConditions(conditionId);
		}

		public ITriggerAction[] GetActions(int id, int actionId)
		{
			return SafeGetRow(id).GetActions(actionId);
		}

		public ITriggerCondition[] GetAllConditions(int iRowId)
		{
			return SafeGetRow(iRowId).AllConditions;
		}

		public ITriggerAction[] GetAllActions(int iRowId)
		{
			return SafeGetRow(iRowId).AllActions;
		}

		public int GetConditionIdCount(int iRowid)
		{
			return SafeGetRow(iRowid).GetConditionIdCount();
		}

		public int[] IEnuRowConditionIds(int iRowid)
		{
			return SafeGetRow(iRowid).GetUsingConditionIds();
		}

		public int GetActionIdCount(int iRowid)
		{
			return SafeGetRow(iRowid).GetActionIdCount();
		}

		public void OnParsed()
		{
		}
	}
}
