using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Design;
using Game.Design.Trigger;
using Game.Player.Trigger.Condition;
using UnityEngine;

namespace Game.Player.Trigger
{
	public static class TriggerUtil
	{
		private static List<int> _FNotExistRowId = new List<int>(10);

		private static List<int> _FNoCondRowId = new List<int>(10);

		private static List<int> _fContinuousChkLst = new List<int>();

		private static int _fContinuousMaxHistroy = 0;

		private static List<int> _fTutorialQuestPassLst = new List<int>();

		private static List<BaseTriggerInfoParser> _TRIGGER_INFO_PARSERS = null;

		public static void ClearStaticRef()
		{
			_FNotExistRowId.Clear();
			_FNoCondRowId.Clear();
		}

		public static bool IsLargeEqual(double a, double b)
		{
			return a >= b;
		}

		public static bool IsLessThan(double a, double b)
		{
			return a < b;
		}

		public static bool IsEqualThan(double a, double b)
		{
			return a == b;
		}

		public static bool IsNotEqualThan(double a, double b)
		{
			return a != b;
		}

		public static bool IsTriggerable(int id)
		{
			if (!RTDesignUtil.TriggerForm.IsClientTriggerable(id))
			{
				return false;
			}
			return CheckAllConditions(id);
		}

		public static int OutputMaxHistroyContinuousCheck()
		{
			int fContinuousMaxHistroy = _fContinuousMaxHistroy;
			_fContinuousMaxHistroy = 0;
			return fContinuousMaxHistroy;
		}

		public static bool OutputTutorialQuestIds(out int[] aryRet)
		{
			aryRet = null;
			if (_fTutorialQuestPassLst == null || _fTutorialQuestPassLst.Count <= 0)
			{
				return false;
			}
			aryRet = _fTutorialQuestPassLst.ToArray();
			_fTutorialQuestPassLst.Clear();
			return true;
		}

		public static bool CheckAllConditions(int id, bool bRecTutorialQuest = false)
		{
			if (_FNotExistRowId.Contains(id))
			{
				return false;
			}
			if (_FNoCondRowId.Contains(id))
			{
				return true;
			}
			if (!RTDesignUtil.TriggerForm.HasRow(id))
			{
				_FNotExistRowId.Add(id);
				return false;
			}
			ITriggerCondition[] allConditions = RTDesignUtil.TriggerForm.GetAllConditions(id);
			if (allConditions == null || allConditions.Length <= 0)
			{
				_FNoCondRowId.Add(id);
				return true;
			}
			bool result = true;
			for (int i = 0; i < allConditions.Length; i++)
			{
				try
				{
					ITriggerCondition triggerCondition = allConditions[i];
					if (triggerCondition == null)
					{
						continue;
					}
					if (!triggerCondition.Check())
					{
						result = false;
						break;
					}
					if (bRecTutorialQuest && triggerCondition is CheckQuestCondition)
					{
						int id2 = (triggerCondition as CheckQuestCondition).Id;
						if (id2 >= 9001 && id2 <= 9999)
						{
							_fTutorialQuestPassLst.Insert(_fTutorialQuestPassLst.Count, id2);
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("TriggerUtil.CheckAllConditions " + id + "error !" + ex.Message + ex.StackTrace);
				}
			}
			return result;
		}

		public static void CheckFuncEnable(int id, System.Action method)
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>() && CheckAllConditions(id))
			{
				method.SafeInvoke();
			}
		}

		public static void CheckFuncEnable<T>(int id, T arg, Action<T> method)
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>() && CheckAllConditions(id))
			{
				method.SafeInvoke(arg);
			}
		}

		public static void CheckFuncEnable<T1, T2>(int id, T1 arg1, T2 arg2, Action<T1, T2> method)
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>() && CheckAllConditions(id))
			{
				method.SafeInvoke(arg1, arg2);
			}
		}

		public static void CheckFuncEnable<T1, T2, T3>(int id, T1 arg1, T2 arg2, T3 arg3, Action<T1, T2, T3> method)
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>() && CheckAllConditions(id))
			{
				method.SafeInvoke(arg1, arg2, arg3);
			}
		}

		public static void CheckFuncEnable<T1, T2, T3, T4>(int id, T1 arg1, T2 arg2, T3 arg3, T4 arg4, Action<T1, T2, T3, T4> method)
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>() && CheckAllConditions(id))
			{
				method.SafeInvoke(arg1, arg2, arg3, arg4);
			}
		}

		public static List<BaseTriggerInfoParser> GetTriggerInfoParsers()
		{
			if (_TRIGGER_INFO_PARSERS == null)
			{
				_TRIGGER_INFO_PARSERS = new List<BaseTriggerInfoParser>();
				List<Type> s_TriggerParserAttrs = ScanUtil_AutoGen.S_TriggerParserAttrs;
				for (int i = 0; i < s_TriggerParserAttrs.Count; i++)
				{
					BaseTriggerInfoParser item = (BaseTriggerInfoParser)Activator.CreateInstance(s_TriggerParserAttrs[i]);
					_TRIGGER_INFO_PARSERS.Add(item);
				}
			}
			return _TRIGGER_INFO_PARSERS;
		}

		public static void ClearParsers()
		{
			_TRIGGER_INFO_PARSERS = null;
		}
	}
}
