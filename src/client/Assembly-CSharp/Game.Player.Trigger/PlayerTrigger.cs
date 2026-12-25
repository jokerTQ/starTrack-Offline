using System;
using System.Collections.Generic;
using Game.BiliSdk;
using Game.Core.Event;
using Game.Core.Player;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Trigger
{
	public sealed class PlayerTrigger : PlayerBase<PlayerTrigger>
	{
		public bool conditionChangeFlag = true;

		private List<int> _pendingTriggers;

		public EventDispatcher<TriggerEvent> Event { get; private set; }

		public void OnConditionChanged(int conditionId)
		{
			TriggerConditionChangedEventArgs triggerConditionChangedEventArgs = new TriggerConditionChangedEventArgs();
			triggerConditionChangedEventArgs.ConditionId = conditionId;
			TriggerEvent evt = new TriggerEvent(triggerConditionChangedEventArgs);
			conditionChangeFlag = true;
			Event.Dispatch(3, evt);
		}

		public void ResendAllPendingTriggers()
		{
			for (int i = 0; i < _pendingTriggers.Count; i++)
			{
				SendTriggerCmd(_pendingTriggers[i], bCheckTriggerable: false);
			}
		}

		public void OnClientCmdReceived(TriggerRpcClientCmd cmd, List<uint> intargs)
		{
			if (cmd == TriggerRpcClientCmd.Trigger)
			{
				HandleTriggerCmd(intargs);
				return;
			}
			Log.Warn("Unknown RPC cmd '{0}' received", cmd);
		}

		public void SendTriggerCmd(int id, bool bCheckTriggerable = true)
		{
			if (bCheckTriggerable && !TriggerUtil.IsTriggerable(id))
			{
				throw new TriggerException(1, id);
			}
			List<uint> list = new List<uint>();
			list.Add((uint)id);
			if (BR.GDeveLogTrigger)
			{
				Debug.Log("send trigger " + id);
			}
			ServerRpc.PlayerTriggerServerCmd(256u, list);
			if (!_pendingTriggers.Contains(id))
			{
				_pendingTriggers.Add(id);
			}
		}

		private void HandleTriggerCmd(List<uint> intargs)
		{
			bool flag = Convert.ToBoolean(intargs[0]);
			int num = (int)intargs[1];
			BiliApis.CheckSaveGameEvent(num);
			if (flag)
			{
				TriggerTriggeredEventArgs triggerTriggeredEventArgs = new TriggerTriggeredEventArgs();
				triggerTriggeredEventArgs.Id = num;
				TriggerEvent evt = new TriggerEvent(triggerTriggeredEventArgs);
				if (BR.GDeveLogTrigger)
				{
					Debug.Log("recv trigger success " + num);
				}
				Event.Dispatch(1, evt);
			}
			else
			{
				Log.Warn("Trigger failure detected (ID: {0})", num);
				TriggerFailedEventArgs triggerFailedEventArgs = new TriggerFailedEventArgs();
				triggerFailedEventArgs.Id = num;
				TriggerEvent evt2 = new TriggerEvent(triggerFailedEventArgs);
				Event.Dispatch(2, evt2);
			}
			_pendingTriggers.Remove(num);
		}

		private void Awake()
		{
			Event = new EventDispatcher<TriggerEvent>();
			_pendingTriggers = new List<int>();
		}
	}
}
