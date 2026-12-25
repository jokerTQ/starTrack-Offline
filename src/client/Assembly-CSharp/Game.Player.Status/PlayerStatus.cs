using System;
using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Player;
using Game.Player.Common;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Status
{
	public class PlayerStatus : PlayerBase<PlayerStatus>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class StatusSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("pools")]
			public Dictionary<string, List<Status>> pools;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class StatusAppendData
		{
			[JsonProperty("uid")]
			public string uid;

			[JsonProperty("status")]
			public Status status;

			public void Dispose()
			{
				if (status != null)
				{
					status.Dispose();
				}
				status = null;
			}
		}

		private Dictionary<string, List<Status>> _pools;

		private DataSegment<StatusSyncData> _syncDataSegment;

		public EventDispatcher<StatusEvent> Event { get; private set; }

		public bool HasStatus(string uid, int id)
		{
			Status status;
			return TryGetStatus(uid, id, out status);
		}

		public Status GetStatus(string uid, int id)
		{
			if (!TryGetStatus(uid, id, out var status))
			{
				throw new StatusException(1, id, uid);
			}
			return status;
		}

		public List<Status> GetStatuses(string uid, StatusContextFlag contextFlag)
		{
			return (!HasPool(uid)) ? new List<Status>() : _pools[uid].FindAll((Status s) => s.HasContextFlag(contextFlag));
		}

		public List<Status> GetStatuses(string uid, StatusCase statusCase)
		{
			return (!HasPool(uid)) ? new List<Status>() : _pools[uid].FindAll((Status s) => s.Case == statusCase);
		}

		public Dictionary<string, List<Status>> GetStatuses(StatusContextFlag contextFlag)
		{
			Dictionary<string, List<Status>> dictionary = new Dictionary<string, List<Status>>();
			using (Dictionary<string, List<Status>>.Enumerator enumerator = _pools.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					dictionary[enumerator.Current.Key] = GetStatuses(enumerator.Current.Key, contextFlag);
				}
				return dictionary;
			}
		}

		public Dictionary<string, List<Status>> GetStatuses(StatusCase statusCase)
		{
			Dictionary<string, List<Status>> dictionary = new Dictionary<string, List<Status>>();
			using (Dictionary<string, List<Status>>.Enumerator enumerator = _pools.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					dictionary[enumerator.Current.Key] = GetStatuses(enumerator.Current.Key, statusCase);
				}
				return dictionary;
			}
		}

		public void OnClientCmdReceived(StatusRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case StatusRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Append:
				HandleAppendCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Remove:
				HandleRemoveCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Tick:
				HandleTickCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Event:
				HandleEventCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Clear:
				HandleClearCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Refresh:
				HandleRefreshCmd(intargs, strargs);
				break;
			case StatusRpcClientCmd.Reset:
				HandleResetCmd();
				break;
			case StatusRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerStatusServerCmd(256u);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<StatusSyncData>();
			}
			_syncDataSegment.Recover(segment);
			if (_syncDataSegment.IsRecovered)
			{
				_pools = _syncDataSegment.Data.pools;
				_syncDataSegment = null;
				RaiseStatusSyncedEvent();
			}
		}

		private void HandleAppendCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			StatusAppendData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				if (!HasPool(obj.uid))
				{
					_pools[obj.uid] = new List<Status>();
				}
				Status status = null;
				if (!TryGetStatus(obj.uid, obj.status.Id, out status))
				{
					_pools[obj.uid].Add(obj.status);
					RaiseStatusUpdatedEvent(StatusUpdateType.Append, obj.uid, obj.status);
				}
			}
		}

		private void HandleRemoveCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			string text = strargs[0];
			Status status = null;
			if (TryGetStatus(text, id, out status))
			{
				_pools[text].Remove(status);
				RaiseStatusUpdatedEvent(StatusUpdateType.Remove, text, status);
			}
		}

		private void HandleTickCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			string uid = strargs[0];
			Status status = null;
			if (TryGetStatus(uid, id, out status))
			{
				status.TickCounter++;
				RaiseStatusUpdatedEvent(StatusUpdateType.Tick, uid, status);
			}
		}

		private void HandleEventCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			string uid = strargs[0];
			Status status = null;
			if (TryGetStatus(uid, id, out status))
			{
				status.EventCounter++;
				RaiseStatusUpdatedEvent(StatusUpdateType.Event, uid, status);
			}
		}

		private void HandleClearCmd(List<uint> intargs, List<string> strargs)
		{
			string text = strargs[0];
			StatusContextFlag contextFlag = (StatusContextFlag)intargs[0];
			if (!HasPool(text))
			{
				return;
			}
			List<Status> statuses;
			if (contextFlag != 0)
			{
				Predicate<Status> match = (Status status) => status.HasContextFlag(contextFlag);
				statuses = _pools[text].FindAll(match);
				_pools[text].RemoveAll(match);
				if (_pools[text].Count == 0)
				{
					_pools.Remove(text);
				}
			}
			else
			{
				statuses = _pools[text];
				_pools.Remove(text);
			}
			RaiseStatusClearedEvent(text, statuses);
		}

		private void HandleRefreshCmd(List<uint> intargs, List<string> strargs)
		{
			string text = strargs[0];
			StatusContextFlag contextFlag = (StatusContextFlag)intargs[0];
			if (!HasPool(text))
			{
				return;
			}
			List<Status> statuses;
			if (contextFlag != 0)
			{
				Predicate<Status> match = (Status status) => status.HasContextFlag(contextFlag);
				statuses = _pools[text].FindAll(match);
			}
			else
			{
				statuses = _pools[text];
			}
			RaiseStatusRefreshedEvent(text, statuses);
		}

		private void HandleResetCmd()
		{
			_pools = new Dictionary<string, List<Status>>();
			RaiseStatusResetedEvent();
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			StatusRpcErrno errno = (StatusRpcErrno)intargs[0];
			StatusRpcErrorEventArgs statusRpcErrorEventArgs = new StatusRpcErrorEventArgs();
			statusRpcErrorEventArgs.Errno = errno;
			StatusEvent evt = new StatusEvent(statusRpcErrorEventArgs);
			Event.Dispatch(255, evt);
		}

		private EventWaiter<StatusEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<StatusEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<StatusEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerStatus>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(StatusEvent evt)
			{
				StatusRpcErrorEventArgs statusRpcErrorEventArgs = (StatusRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(statusRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private StatusException RpcErrorToException(StatusRpcErrno errno)
		{
			if (errno == StatusRpcErrno.CooldownNotOver)
			{
				return new StatusException(16);
			}
			return new StatusException(17, errno);
		}

		private void Awake()
		{
			_pools = new Dictionary<string, List<Status>>();
			Event = new EventDispatcher<StatusEvent>();
		}

		private bool HasPool(string uid)
		{
			return _pools.ContainsKey(uid);
		}

		private bool TryGetStatus(string uid, int id, out Status status)
		{
			status = null;
			if (!HasPool(uid))
			{
				return false;
			}
			int num = _pools[uid].FindIndex((Status obj) => obj.Id == id);
			if (num < 0)
			{
				return false;
			}
			status = _pools[uid][num];
			return true;
		}

		private void RaiseStatusSyncedEvent()
		{
			Event.Dispatch(1, new StatusEvent());
		}

		private void RaiseStatusUpdatedEvent(StatusUpdateType type, string uid, Status status)
		{
			StatusUpdatedEventArgs statusUpdatedEventArgs = new StatusUpdatedEventArgs();
			statusUpdatedEventArgs.Type = type;
			statusUpdatedEventArgs.Uid = uid;
			statusUpdatedEventArgs.Status = status;
			StatusEvent evt = new StatusEvent(statusUpdatedEventArgs);
			Event.Dispatch(2, evt);
		}

		private void RaiseStatusClearedEvent(string uid, IList<Status> statuses)
		{
			StatusClearedEventArgs statusClearedEventArgs = new StatusClearedEventArgs();
			statusClearedEventArgs.Uid = uid;
			statusClearedEventArgs.Statuses = statuses.ToArray();
			StatusEvent evt = new StatusEvent(statusClearedEventArgs);
			Event.Dispatch(3, evt);
		}

		private void RaiseStatusRefreshedEvent(string uid, IList<Status> statuses)
		{
			StatusRefreshedEventArgs statusRefreshedEventArgs = new StatusRefreshedEventArgs();
			statusRefreshedEventArgs.Uid = uid;
			statusRefreshedEventArgs.Statuses = statuses.ToArray();
			StatusEvent evt = new StatusEvent(statusRefreshedEventArgs);
			Event.Dispatch(4, evt);
		}

		private void RaiseStatusResetedEvent()
		{
			StatusEvent evt = new StatusEvent(new StatusRefreshedEventArgs());
			Event.Dispatch(16, evt);
		}
	}
}
