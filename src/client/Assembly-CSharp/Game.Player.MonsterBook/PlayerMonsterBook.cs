#define LOG_DEBUG
using System.Collections.Generic;
using System.Text;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.MonsterBook
{
	public sealed class PlayerMonsterBook : PlayerBase<PlayerMonsterBook>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class MonsterBookData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("data")]
			public Dictionary<int, bool> list;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class MonsterBookMeetData
		{
			[JsonProperty("data")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> list;
		}

		private bool DEBUG;

		private StringBuilder _package_strarg = new StringBuilder();

		private Dictionary<int, int> _meetList;

		private Dictionary<int, bool> _watchList;

		private Dictionary<int, List<R_DesignBooktabsRow>> booktabsMaintitleParamKey;

		private Dictionary<int, List<R_DesignBooktabsRow>> booktabsMaintitleBelongKey;

		private Dictionary<int, List<int>> _monsterTabId;

		public EventDispatcher<MonsterBookEvent> Event { get; private set; }

		public CombatRecordData CombatRecordData { get; private set; }

		public void OnClientCmdReceived(MonsterBookRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case MonsterBookRpcClientCmd.MeetList:
				HandleMeetListCmd(intargs, strargs);
				break;
			case MonsterBookRpcClientCmd.WatchList:
				HandleWatchlistCmd(intargs, strargs);
				break;
			case MonsterBookRpcClientCmd.MeetChanged:
				HandleMeetChangedCmd(intargs);
				break;
			case MonsterBookRpcClientCmd.WatchChanged:
				HandleWatchChangedCmd(intargs);
				break;
			case MonsterBookRpcClientCmd.CombatInfoAll:
				HandleCombatInfoAllCmd(strargs);
				break;
			case MonsterBookRpcClientCmd.CombatInfoPart:
				HandleCombatInfoPartCmd(strargs);
				break;
			case MonsterBookRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendMeetListSyncCmd()
		{
			ServerRpc.PlayerMonsterBookServerCmd(256u, null, null);
		}

		public AsyncOpBase SendMeetListSyncCmd(float timeout)
		{
			SendMeetListSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		public void SendWatchListSyncCmd()
		{
			ServerRpc.PlayerMonsterBookServerCmd(257u, null, null);
		}

		public AsyncOpBase SendWatchListSyncCmd(float timeout)
		{
			SendWatchListSyncCmd();
			return WaitRpcEvents(timeout, 2);
		}

		public void SendCombatInfoSyncCmd()
		{
			ServerRpc.PlayerMonsterBookServerCmd(258u, null, null);
		}

		public AsyncOpBase SendCombatInfoSyncCmd(float timeout)
		{
			SendCombatInfoSyncCmd();
			return WaitRpcEvents(timeout, 5);
		}

		private void HandleMeetListCmd(List<uint> intargs, List<string> strargs)
		{
			string value = strargs[0];
			int num = (int)intargs[0];
			_package_strarg.Append(value);
			if (num != 1)
			{
				return;
			}
			value = _package_strarg.ToString();
			_package_strarg.Remove(0, _package_strarg.Length);
			if (DEBUG)
			{
				Log.Debug("meet:" + value);
			}
			MonsterBookMeetData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
			{
				Log.Error("decode meet json error!");
				return;
			}
			_meetList = obj.list;
			foreach (KeyValuePair<int, int> meet in _meetList)
			{
				AddMeetRecordNumber(meet.Key);
			}
			Event.Dispatch(1, new MonsterBookEvent());
		}

		private void HandleWatchlistCmd(List<uint> intargs, List<string> strargs)
		{
			string value = strargs[0];
			int num = (int)intargs[0];
			_package_strarg.Append(value);
			if (num == 1)
			{
				value = _package_strarg.ToString();
				_package_strarg.Remove(0, _package_strarg.Length);
				if (DEBUG)
				{
					Log.Debug("watch:" + value);
				}
				MonsterBookData obj = null;
				if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
				{
					Log.Error("decode watch json error!");
					return;
				}
				_watchList = obj.list;
				CombatRecordData.AddRecordNumber(_watchList.Count);
				Event.Dispatch(2, new MonsterBookEvent());
			}
		}

		private void HandleMeetChangedCmd(List<uint> intargs)
		{
			int num = (int)intargs[0];
			if (num > 0)
			{
				int value = (int)intargs[1];
				if (!_meetList.ContainsKey(num))
				{
					AddMeetRecordNumber(num);
				}
				_meetList[num] = value;
				Event.Dispatch(3, new MonsterBookEvent(num));
			}
		}

		private void HandleWatchChangedCmd(List<uint> intargs)
		{
			int num = (int)intargs[0];
			if (num > 0)
			{
				if (!_watchList.ContainsKey(num))
				{
					_watchList[num] = true;
					CombatRecordData.recordNumber++;
				}
				Event.Dispatch(3, new MonsterBookEvent(num));
			}
		}

		private void HandleCombatInfoAllCmd(List<string> strargs)
		{
			string text = strargs[0];
			if (DEBUG)
			{
				Log.Debug("combat all:" + text);
			}
			List<int> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("decode watch json error!");
				return;
			}
			CombatRecordData.SetData(obj);
			Event.Dispatch(5, new MonsterBookEvent());
		}

		private void HandleCombatInfoPartCmd(List<string> strargs)
		{
			string text = strargs[0];
			if (DEBUG)
			{
				Log.Debug("combat part:" + text);
			}
			List<int> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("decode watch json error!");
				return;
			}
			CombatRecordData.AddData(obj);
			Event.Dispatch(6, new MonsterBookEvent());
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			MonsterBookRpcErrno errno = (MonsterBookRpcErrno)intargs[0];
			MonsterBookRpcErrorEventArgs monsterBookRpcErrorEventArgs = new MonsterBookRpcErrorEventArgs();
			monsterBookRpcErrorEventArgs.Errno = errno;
			MonsterBookRpcErrorEventArgs eventArgs = monsterBookRpcErrorEventArgs;
			Event.Dispatch(255, new MonsterBookEvent(eventArgs));
		}

		private EventWaiter<MonsterBookEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<MonsterBookEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<MonsterBookEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerMonsterBook>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(MonsterBookEvent evt)
			{
				MonsterBookRpcErrorEventArgs monsterBookRpcErrorEventArgs = (MonsterBookRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(monsterBookRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private MonsterBookException RpcErrorToException(MonsterBookRpcErrno errno)
		{
			switch (errno)
			{
			case MonsterBookRpcErrno.CombatInfoAllError:
				return new MonsterBookException(18);
			case MonsterBookRpcErrno.CombatInfoPartError:
				return new MonsterBookException(19);
			case MonsterBookRpcErrno.CooldownNotOver:
				return new MonsterBookException(16);
			default:
				return new MonsterBookException(17, errno);
			}
		}

		private void Awake()
		{
			Event = new EventDispatcher<MonsterBookEvent>();
			_meetList = new Dictionary<int, int>();
			_watchList = new Dictionary<int, bool>();
			CombatRecordData = new CombatRecordData();
			_monsterTabId = new Dictionary<int, List<int>>();
			InitTabsFormData();
		}

		public bool IsMeeted(int id, int meet)
		{
			if (meet == 0)
			{
				return false;
			}
			if (!_meetList.ContainsKey(id))
			{
				return false;
			}
			return _meetList[id] >= meet;
		}

		public bool IsWatched(int id)
		{
			return _watchList.ContainsKey(id);
		}

		public bool IsShowChapter(int tabId)
		{
			if (!booktabsMaintitleBelongKey.ContainsKey(tabId))
			{
				return false;
			}
			for (int i = 0; i < booktabsMaintitleBelongKey[tabId].Count; i++)
			{
				if (IsShowSection(booktabsMaintitleBelongKey[tabId][i].Id))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsShowSection(int tabId)
		{
			if (!booktabsMaintitleBelongKey.ContainsKey(tabId))
			{
				return false;
			}
			for (int i = 0; i < booktabsMaintitleBelongKey[tabId].Count; i++)
			{
				if (IsMeeted(booktabsMaintitleBelongKey[tabId][i].Param, 1))
				{
					return true;
				}
			}
			return false;
		}

		private void InitTabsFormData()
		{
			if (RTDesignUtil.BooktabsForm.BooktabsMaintitleParamKey.ContainsKey(3))
			{
				booktabsMaintitleParamKey = RTDesignUtil.BooktabsForm.BooktabsMaintitleParamKey[3];
			}
			else
			{
				booktabsMaintitleParamKey = new Dictionary<int, List<R_DesignBooktabsRow>>();
			}
			if (RTDesignUtil.BooktabsForm.BooktabsMaintitleBelongKey.ContainsKey(3))
			{
				booktabsMaintitleBelongKey = RTDesignUtil.BooktabsForm.BooktabsMaintitleBelongKey[3];
			}
			else
			{
				booktabsMaintitleBelongKey = new Dictionary<int, List<R_DesignBooktabsRow>>();
			}
			using (Dictionary<int, List<R_DesignBooktabsRow>>.Enumerator enumerator = booktabsMaintitleParamKey.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Key == 0)
					{
						continue;
					}
					for (int i = 0; i < enumerator.Current.Value.Count; i++)
					{
						if (enumerator.Current.Value[i].Belong != 0)
						{
							if (!_monsterTabId.ContainsKey(enumerator.Current.Key))
							{
								_monsterTabId[enumerator.Current.Key] = new List<int>();
							}
							_monsterTabId[enumerator.Current.Key].Add(enumerator.Current.Value[i].Id);
						}
					}
				}
			}
		}

		private void AddMeetRecordNumber(int mobId)
		{
			int num = 0;
			if (!_monsterTabId.ContainsKey(mobId))
			{
				return;
			}
			for (int i = 0; i < _monsterTabId[mobId].Count; i++)
			{
				num = _monsterTabId[mobId][i];
				if (RTDesignUtil.BooktabsForm.GetRow(num).Param1 == 1)
				{
					CombatRecordData.AddRecordNumber(1);
				}
			}
		}
	}
}
