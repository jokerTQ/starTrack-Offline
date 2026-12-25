using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core.Design;
using Game.Design.Trigger;
using Game.Player.Quest;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using Game.Player.Trigger.Condition;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignTriggerRow : IDesignRTRow, IDesignTriggerRow
	{
		private struct RPosInfo
		{
			internal byte byStart;

			internal byte byLen;

			internal RPosInfo(byte startPos, byte length)
			{
				byStart = startPos;
				byLen = length;
			}
		}

		private Dictionary<int, List<ITriggerCondition>> _conditionLookup;

		private Dictionary<int, List<ITriggerAction>> _actionLookup;

		private Dictionary<int, RPosInfo> _mtConditionPosMap;

		private ITriggerCondition[] _mAryConditions;

		private Dictionary<int, RPosInfo> _mtActionPosMap;

		private ITriggerAction[] _mAryActions;

		private ModifyQuestAction _mcQuestAct;

		private bool _mbIsAvailable;

		public int Id { get; private set; }

		public bool ClientTriggerable { get; private set; }

		public int TriggerFailTriggerId { get; private set; }

		public int SaveGameEvent { get; private set; }

		public int ABattleMobGroup { get; private set; }

		public bool QuestEnabled => _mcQuestAct != null;

		public int QuestAtype => (int)(QuestEnabled ? _mcQuestAct.Atype : ((QuestTriggerAtype)0));

		public int QuestId => QuestEnabled ? _mcQuestAct.Id : 0;

		public int QuestStep => QuestEnabled ? _mcQuestAct.Step : 0;

		internal ITriggerCondition[] AllConditions => _mAryConditions;

		internal ITriggerAction[] AllActions => _mAryActions;

		public R_DesignTriggerRow(rtRead_DesignTriggerRow data)
		{
			try
			{
				Id = data._id;
				ClientTriggerable = data._clientTriggerable;
				TriggerFailTriggerId = data._triggerFailTriggerId;
				SaveGameEvent = data._saveGameEvent;
				ABattleMobGroup = data.ABattleMobGroup;
				_conditionLookup = null;
				_actionLookup = null;
				_mtConditionPosMap = null;
				_mAryConditions = null;
				_mtActionPosMap = null;
				_mAryActions = null;
				ExecuteParser(data);
				_mbIsAvailable = true;
			}
			catch (Exception ex)
			{
				Debug.LogError(data.Id + " error! " + ex.Message + ex.StackTrace);
			}
		}

		public R_DesignTriggerRow()
		{
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public bool HasAnyCondition()
		{
			return _mAryConditions != null && _mAryConditions.Length > 0;
		}

		public bool HasAnyAction()
		{
			return _mAryActions != null && _mAryActions.Length > 0;
		}

		public bool HasCondition(int iConditionId)
		{
			if (!HasAnyCondition())
			{
				return false;
			}
			return _mtConditionPosMap.ContainsKey(iConditionId);
		}

		public bool HasAction(int iActionId)
		{
			if (!HasAnyAction())
			{
				return false;
			}
			return _mtActionPosMap.ContainsKey(iActionId);
		}

		public int GetConditionIdCount()
		{
			if (!HasAnyCondition())
			{
				return 0;
			}
			return _mtConditionPosMap.Count;
		}

		public int GetActionIdCount()
		{
			if (!HasAnyAction())
			{
				return 0;
			}
			return _mtActionPosMap.Count;
		}

		public int[] GetUsingConditionIds()
		{
			if (_mtConditionPosMap == null || _mtConditionPosMap.Count <= 0)
			{
				return null;
			}
			return _mtConditionPosMap.Keys.ToArray();
		}

		public ITriggerCondition[] GetConditions(int iConditionId)
		{
			if (!HasAnyCondition())
			{
				return null;
			}
			if (!_mtConditionPosMap.TryGetValue(iConditionId, out var value) || value.byLen <= 0)
			{
				return null;
			}
			ITriggerCondition[] array = new ITriggerCondition[value.byLen];
			for (int i = 0; i < value.byLen; i++)
			{
				array[i] = _mAryConditions[value.byStart + i];
			}
			return array;
		}

		public ITriggerAction[] GetActions(int iActionId)
		{
			if (!HasAnyAction())
			{
				return null;
			}
			if (!_mtActionPosMap.TryGetValue(iActionId, out var value) || value.byLen <= 0)
			{
				return null;
			}
			ITriggerAction[] array = new ITriggerAction[value.byLen];
			for (int i = 0; i < value.byLen; i++)
			{
				array[i] = _mAryActions[value.byStart + i];
			}
			return array;
		}

		public void AddCondition(ITriggerCondition condition)
		{
			int conditionId = condition.GetConditionId();
			if (_conditionLookup == null)
			{
				_conditionLookup = new Dictionary<int, List<ITriggerCondition>>(1);
			}
			if (!_conditionLookup.ContainsKey(conditionId))
			{
				_conditionLookup[conditionId] = new List<ITriggerCondition>(1);
			}
			_conditionLookup[conditionId].Add(condition);
		}

		public void AddAction(ITriggerAction action)
		{
			int actionId = action.GetActionId();
			if (_actionLookup == null)
			{
				_actionLookup = new Dictionary<int, List<ITriggerAction>>(1);
			}
			if (!_actionLookup.ContainsKey(actionId))
			{
				_actionLookup[actionId] = new List<ITriggerAction>(1);
			}
			_actionLookup[actionId].Add(action);
			if (action is ModifyQuestAction)
			{
				_mcQuestAct = action as ModifyQuestAction;
			}
		}

		private void ProcCondAry()
		{
			if (_conditionLookup == null || _conditionLookup.Count <= 0)
			{
				return;
			}
			int num = 0;
			using (Dictionary<int, List<ITriggerCondition>>.Enumerator enumerator = _conditionLookup.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					List<ITriggerCondition> value = enumerator.Current.Value;
					if (value != null && value.Count > 0)
					{
						if (_mtConditionPosMap == null)
						{
							_mtConditionPosMap = new Dictionary<int, RPosInfo>();
						}
						_mtConditionPosMap[enumerator.Current.Key] = new RPosInfo((byte)num, (byte)value.Count);
						num += value.Count;
					}
				}
			}
			if (num <= 0)
			{
				return;
			}
			_mAryConditions = new ITriggerCondition[num];
			int num2 = 0;
			foreach (KeyValuePair<int, List<ITriggerCondition>> item in _conditionLookup)
			{
				List<ITriggerCondition> value2 = item.Value;
				if (value2 != null && value2.Count > 0)
				{
					for (int i = 0; i < value2.Count; i++)
					{
						_mAryConditions[num2] = value2[i];
						num2++;
					}
				}
			}
			_conditionLookup.Clear();
			_conditionLookup = null;
		}

		private void ProcActAry()
		{
			if (_actionLookup == null || _actionLookup.Count <= 0)
			{
				return;
			}
			int num = 0;
			using (Dictionary<int, List<ITriggerAction>>.Enumerator enumerator = _actionLookup.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					List<ITriggerAction> value = enumerator.Current.Value;
					if (value != null && value.Count > 0)
					{
						if (_mtActionPosMap == null)
						{
							_mtActionPosMap = new Dictionary<int, RPosInfo>();
						}
						_mtActionPosMap[enumerator.Current.Key] = new RPosInfo((byte)num, (byte)value.Count);
						num += value.Count;
					}
				}
			}
			_mAryActions = new ITriggerAction[num];
			int num2 = 0;
			foreach (KeyValuePair<int, List<ITriggerAction>> item in _actionLookup)
			{
				List<ITriggerAction> value2 = item.Value;
				if (value2 != null && value2.Count > 0)
				{
					for (int i = 0; i < value2.Count; i++)
					{
						_mAryActions[num2] = value2[i];
						num2++;
					}
				}
			}
			_actionLookup.Clear();
			_actionLookup = null;
		}

		public void OnParsed()
		{
			ProcCondAry();
			ProcActAry();
		}

		private void ExecuteParser(rtRead_DesignTriggerRow data)
		{
			List<BaseTriggerInfoParser> triggerInfoParsers = TriggerUtil.GetTriggerInfoParsers();
			if (triggerInfoParsers != null && triggerInfoParsers.Count > 0)
			{
				for (int i = 0; i < triggerInfoParsers.Count; i++)
				{
					triggerInfoParsers[i].Parse(data, this);
				}
			}
		}

		public void Dispose()
		{
			if (_conditionLookup != null && _conditionLookup.Count > 0)
			{
				using (Dictionary<int, List<ITriggerCondition>>.ValueCollection.Enumerator enumerator = _conditionLookup.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current != null && enumerator.Current.Count > 0)
						{
							enumerator.Current.Clear();
						}
					}
				}
				_conditionLookup.Clear();
			}
			_conditionLookup = null;
			if (_actionLookup != null && _actionLookup.Count > 0)
			{
				using (Dictionary<int, List<ITriggerAction>>.ValueCollection.Enumerator enumerator2 = _actionLookup.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current != null && enumerator2.Current.Count > 0)
						{
							enumerator2.Current.Clear();
						}
					}
				}
				_actionLookup.Clear();
			}
			_actionLookup = null;
			_mtConditionPosMap = null;
			_mtActionPosMap = null;
			_mAryConditions = null;
			_mAryActions = null;
		}
	}
}
