using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Gm;
using TitanUtil;

namespace Game.Player.Notification
{
	public sealed class PlayerNotification : PlayerBase<PlayerNotification>
	{
		private Dictionary<int, Notification> _notificationList = new Dictionary<int, Notification>();

		private List<int> _unreadList = new List<int>();

		private Queue<int> _actionQueue = new Queue<int>();

		public EventDispatcher<NotificationEvent> Event { get; private set; }

		public Dictionary<int, Notification> NotificationList => _notificationList;

		public List<int> UnreadList => _unreadList;

		public int NextAction
		{
			get
			{
				if (_actionQueue.Count == 0)
				{
					return 0;
				}
				return _actionQueue.Dequeue();
			}
		}

		private void Awake()
		{
			Event = new EventDispatcher<NotificationEvent>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
		}

		private void OnGMCmd(GmEvent evt)
		{
			if (!((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "notification"))
			{
				return;
			}
			ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
			if (serverGmCmdSendEventArgs.Inputs.Count != 2)
			{
				Log.Warn("usage: /notification [ add | remove ] [notificationID]");
				return;
			}
			if (serverGmCmdSendEventArgs.Inputs[0] != "add" && serverGmCmdSendEventArgs.Inputs[0] != "remove")
			{
				Log.Warn("usage: /notification [ add | remove ] [notificationID]");
				return;
			}
			int result = 0;
			if (!int.TryParse(serverGmCmdSendEventArgs.Inputs[1], out result))
			{
				Log.Warn("Notification ID must be integer");
			}
		}

		public void ShortcutOnExecute(string strPanelName, object[] args)
		{
			Event.Dispatch(5, new NotificationEvent(new NotificationShortcutOpenPanelEventArgs
			{
				PanelName = strPanelName,
				AryArgs = args
			}));
		}

		public NotificationRpcReq SendSyncReq(float timeout)
		{
			NotificationRpcReq notificationRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<NotificationRpcReq>(timeout, new object[0]);
			if (notificationRpcReq.Error == null)
			{
				notificationRpcReq.Execute(NotificationRequestRpcCmd.Sync, null, null);
			}
			return notificationRpcReq;
		}

		public NotificationRpcReq SendAddReq(float timeout, int notificationID)
		{
			NotificationRpcReq notificationRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<NotificationRpcReq>(timeout, new object[0]);
			if (notificationRpcReq.Error == null)
			{
				notificationRpcReq.Execute(NotificationRequestRpcCmd.Add, new List<uint> { (uint)notificationID }, null);
			}
			return notificationRpcReq;
		}

		public NotificationRpcReq SendRemoveReq(float timeout, int notificationID)
		{
			NotificationRpcReq notificationRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<NotificationRpcReq>(timeout, new object[0]);
			if (notificationRpcReq.Error == null)
			{
				notificationRpcReq.Execute(NotificationRequestRpcCmd.Remove, new List<uint> { (uint)notificationID }, null);
			}
			return notificationRpcReq;
		}

		public NotificationRpcReq SendReadReq(float timeout, List<int> notificationList)
		{
			NotificationRpcReq notificationRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<NotificationRpcReq>(timeout, new object[0]);
			string text = string.Empty;
			for (int i = 0; i < notificationList.Count; i++)
			{
				text = ((i != 0) ? $"{text}, {notificationList[i]}" : $"{notificationList[i]}");
			}
			List<string> list = new List<string>();
			list.Add(text);
			if (notificationRpcReq.Error == null)
			{
				notificationRpcReq.Execute(NotificationRequestRpcCmd.Read, null, list);
			}
			return notificationRpcReq;
		}

		public void OnClientCmdReceived(NotificationReplyRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			NotificationRpcErrno notificationRpcErrno = (NotificationRpcErrno)intArgs[0];
			switch (notificationRpcErrno)
			{
			case NotificationRpcErrno.Success:
				switch (cmd)
				{
				case NotificationReplyRpcCmd.Sync:
					HandleSyncCmd(intArgs, strArgs);
					break;
				case NotificationReplyRpcCmd.Update:
					HandleUpdateCmd(intArgs, strArgs);
					break;
				default:
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
				break;
			}
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				NotificationRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<NotificationRpcReq>(id);
				managedAsyncOp.Done(NotificationRpcReq.ToNotificationException(notificationRpcErrno));
			}
		}

		private void HandleSyncCmd(List<uint> intArgs, List<string> strArgs)
		{
			List<Notification> obj = new List<Notification>();
			string json = strArgs[0];
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Notification sync data deserializing error");
				return;
			}
			for (int i = 0; i < obj.Count; i++)
			{
				AddToNotificationTable(obj[i]);
				if (obj[i].read == 0)
				{
					AddToUnreadList(obj[i].id);
				}
			}
			Event.Dispatch(1, new NotificationEvent());
			obj.Clear();
		}

		private void HandleUpdateCmd(List<uint> intArgs, List<string> strArgs)
		{
			string json = strArgs[0];
			List<NotificationUpdateData> obj = new List<NotificationUpdateData>();
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Notification update data deserializing error");
				return;
			}
			for (int i = 0; i < obj.Count; i++)
			{
				NotificationUpdateData notificationUpdateData = obj[i];
				if (notificationUpdateData.type == 1)
				{
					AddToNotificationTable(notificationUpdateData);
					AddToUnreadList(notificationUpdateData.id);
					AddToActionList(notificationUpdateData.id);
				}
				else if (notificationUpdateData.type == 2)
				{
					RemoveFromNotificationTable(notificationUpdateData.id);
					RemoveFromUnreadList(notificationUpdateData.id);
				}
				else if (notificationUpdateData.type == 3)
				{
					RemoveFromUnreadList(notificationUpdateData.id);
				}
				else
				{
					Log.Warn("Invalid update type {0}", notificationUpdateData.type);
				}
			}
			Event.Dispatch(2, new NotificationEvent());
			obj.Clear();
		}

		private void AddToNotificationTable(Notification notification)
		{
			if (!_notificationList.ContainsKey(notification.id))
			{
				_notificationList.Add(notification.id, notification);
			}
			else
			{
				_notificationList[notification.id] = notification;
			}
		}

		private void AddToNotificationTable(NotificationUpdateData notificationUpdateData)
		{
			Notification notification = new Notification();
			notification.id = notificationUpdateData.id;
			notification.time = notificationUpdateData.value;
			Notification notification2 = notification;
			AddToNotificationTable(notification2);
		}

		private void RemoveFromNotificationTable(int notificationID)
		{
			if (_notificationList.ContainsKey(notificationID))
			{
				_notificationList.Remove(notificationID);
			}
		}

		private void AddToUnreadList(int notificationID)
		{
			if (!_unreadList.Contains(notificationID))
			{
				_unreadList.Add(notificationID);
			}
		}

		private void RemoveFromUnreadList(int notificatinoID)
		{
			if (_unreadList.Contains(notificatinoID))
			{
				_unreadList.Remove(notificatinoID);
			}
		}

		private void AddToActionList(int notificationID)
		{
			_actionQueue.Enqueue(notificationID);
		}
	}
}
