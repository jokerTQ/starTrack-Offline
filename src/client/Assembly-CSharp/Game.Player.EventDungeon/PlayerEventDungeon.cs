#define LOG_DEBUG
using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Core.Scene;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Player.EventDungeon
{
	public sealed class PlayerEventDungeon : PlayerBase<PlayerEventDungeon>
	{
		public EventDispatcher<EventDungeonEvent> Event;

		public string curEventDungeon = string.Empty;

		private List<EventDungeon> _publicEvtList = new List<EventDungeon>();

		private bool _publicReqInCD;

		private bool _privateReqInCD;

		private Dictionary<ulong, string> _packageStrarg = new Dictionary<ulong, string>();

		public List<EventDungeon> PublicEvtList => _publicEvtList;

		public int BuyEvtApTimes { get; set; }

		private void Awake()
		{
			BuyEvtApTimes = 0;
			Event = new EventDispatcher<EventDungeonEvent>();
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public EventDungeon GetEventByInstanceId(int id)
		{
			for (int i = 0; i < _publicEvtList.Count; i++)
			{
				if (_publicEvtList[i].InstanceId == id)
				{
					return _publicEvtList[i];
				}
			}
			return null;
		}

		public EventDungeon GetEventByKey(string eventKey)
		{
			for (int i = 0; i < _publicEvtList.Count; i++)
			{
				if (_publicEvtList[i].EventKey == eventKey)
				{
					return _publicEvtList[i];
				}
			}
			return null;
		}

		private void SetEventList(ulong id, int dataEnd, List<EventDungeon> list, string jsonData)
		{
			string arg = jsonData;
			if (!_packageStrarg.ContainsKey(id))
			{
				_packageStrarg.Add(id, string.Empty);
			}
			_packageStrarg[id] = $"{_packageStrarg[id]}{arg}";
			if (dataEnd != 1)
			{
				return;
			}
			arg = _packageStrarg[id].ToString();
			_packageStrarg.Remove(id);
			Dictionary<string, JObject> obj = new Dictionary<string, JObject>();
			if (!JsonSerializationUtil.DeserializeObject(ConvertJsonTable(arg), ref obj))
			{
				return;
			}
			list.Clear();
			using (Dictionary<string, JObject>.Enumerator enumerator = obj.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					EventDungeon eventDungeon = new EventDungeon(enumerator.Current.Key);
					eventDungeon.OutTime = (int)enumerator.Current.Value["10"] == 1;
					eventDungeon.StartTime = (long)enumerator.Current.Value["1"];
					eventDungeon.RestTime = (long)enumerator.Current.Value["2"];
					string json = enumerator.Current.Value["3"].ToString();
					List<long> obj2 = null;
					if (!JsonSerializationUtil.DeserializeObject(json, ref obj2))
					{
						return;
					}
					eventDungeon.UnlockStatus = obj2;
					string json2 = enumerator.Current.Value["9"].ToString();
					List<int> obj3 = null;
					if (!JsonSerializationUtil.DeserializeObject(json2, ref obj3))
					{
						return;
					}
					eventDungeon.PassLimit = obj3;
					if (eventDungeon.Type == 2)
					{
						string json3 = enumerator.Current.Value["5"].ToString();
						Dictionary<string, JObject> obj4 = new Dictionary<string, JObject>();
						if (JsonSerializationUtil.DeserializeObject(json3, ref obj4))
						{
							List<Member> list2 = new List<Member>();
							using (Dictionary<string, JObject>.Enumerator enumerator2 = obj4.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									Member member = new Member();
									member.identity = (string)enumerator2.Current.Value["6"];
									member.playerUid = enumerator2.Current.Key;
									member.name = (string)enumerator2.Current.Value["7"];
									member.roleId = (int)enumerator2.Current.Value["8"];
									list2.Add(member);
								}
							}
							eventDungeon.Members = list2;
						}
					}
					list.Add(eventDungeon);
				}
			}
			list.Sort(EventDungeon.SortByStartTime);
			Event.Dispatch(3, new EventDungeonEvent());
		}

		private void CreateEvent(string eventKey)
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8605, null);
			Event.Dispatch(2, new EventDungeonEvent(eventKey));
		}

		private void UpdateBuyEvtApTimes(int times)
		{
			BuyEvtApTimes = times;
		}

		private void BuyEvtApRply(List<uint> intArgs, List<string> strArgs)
		{
			SingletonBase<PlayerEventDungeon>.Instance.Event.Dispatch(4, new EventDungeonEvent());
		}

		private void DungeonUnlockErrorHandle(EventDungeonRpcErrno errno)
		{
			switch (errno)
			{
			case EventDungeonRpcErrno.AlreadyUnlock:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8603, null);
				return;
			case EventDungeonRpcErrno.ApNotEnough:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8604, null);
				return;
			}
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(errno.ToString());
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(4, null, unitSettingOption);
		}

		private void CreateEventErrorHandle(EventDungeonRpcErrno errno)
		{
			if (errno == EventDungeonRpcErrno.EventAlreadyCreate)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8611, null);
				return;
			}
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(errno.ToString());
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(4, null, unitSettingOption);
		}

		private void BuyEvtApErrorHandle(EventDungeonRpcErrno errno)
		{
			switch (errno)
			{
			case EventDungeonRpcErrno.EnergyEnough:
				Log.Debug("energy is enough");
				break;
			case EventDungeonRpcErrno.CanNotWithDraw:
				CommonUtil.ShowPrepayMsg(null, null);
				break;
			default:
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(errno.ToString());
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(4, null, unitSettingOption);
				break;
			}
			}
			SingletonBase<PlayerEventDungeon>.Instance.Event.Dispatch(4, new EventDungeonEvent(errno));
		}

		public EventDungeonRpcReq SendPublicEventListReq(bool showMinorLoading = true)
		{
			if (_publicReqInCD)
			{
				BR.GPanelMgr.UnRegPureNeedShow("Dungeon");
				return null;
			}
			if (showMinorLoading)
			{
				BR.GPanelMgr.RegPureNeedShow("Dungeon");
			}
			_publicReqInCD = true;
			Invoke("PublicReqCDEnd", 1f);
			return SendServerReq(EventDungeonRpcCmd.PublicEventListReq, null, null);
		}

		public EventDungeonRpcReq SendDungeonUnlockReq(int eventType, string eventKey, int index)
		{
			List<uint> list = new List<uint>();
			List<string> list2 = new List<string>();
			list.Add((uint)eventType);
			list.Add((uint)(index + 1));
			list2.Add(eventKey);
			return SendServerReq(EventDungeonRpcCmd.DungeonUnlockReq, list, list2);
		}

		public EventDungeonRpcReq SendStartEventDungeonReq()
		{
			if (curEventDungeon != string.Empty)
			{
				List<string> list = new List<string>();
				list.Add(curEventDungeon);
				return SendServerReq(EventDungeonRpcCmd.StartEventDungeonReq, null, list);
			}
			return null;
		}

		public EventDungeonRpcReq SendBuyEvtAp(int keyCount, int eventType, int index, string eventKey)
		{
			BR.GPanelMgr.RegPureNeedShow("Dungeon");
			List<uint> list = new List<uint>();
			list.Add((uint)keyCount);
			list.Add((uint)eventType);
			list.Add((uint)(index + 1));
			List<string> list2 = new List<string>();
			list2.Add(eventKey);
			return SendServerReq(EventDungeonRpcCmd.BuyEvtApReq, list, list2);
		}

		public EventDungeonRpcReq SendServerReq(EventDungeonRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			EventDungeonRpcReq eventDungeonRpcReq = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<EventDungeonRpcReq>(0f, new object[0]);
			if (eventDungeonRpcReq.Error == null)
			{
				eventDungeonRpcReq.Execute(cmd, intArgs, strArgs);
			}
			return eventDungeonRpcReq;
		}

		public void OnClientCmdReceived(EventDungeonRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			BR.GPanelMgr.UnRegPureNeedShow("Dungeon");
			EventDungeonRpcErrno eventDungeonRpcErrno = (EventDungeonRpcErrno)intArgs[0];
			if (eventDungeonRpcErrno != 0)
			{
				Log.Warn("get error({0}) cmd {1}", eventDungeonRpcErrno, cmd);
				EventDungeonRpcCmd eventDungeonRpcCmd = cmd;
				if (eventDungeonRpcCmd == EventDungeonRpcCmd.BuyEvtApRply)
				{
					BuyEvtApErrorHandle(eventDungeonRpcErrno);
				}
			}
			else
			{
				switch (cmd)
				{
				case EventDungeonRpcCmd.PublicEventListRply:
					SetEventList(id, (int)intArgs[1], _publicEvtList, strArgs[0]);
					break;
				case EventDungeonRpcCmd.UpdateBuyEvtApTimesRply:
					UpdateBuyEvtApTimes((int)intArgs[1]);
					break;
				case EventDungeonRpcCmd.BuyEvtApRply:
					BuyEvtApRply(intArgs, strArgs);
					break;
				}
			}
			if (SingletonBase<AsyncOpManager>.Instance.HasManagedAsyncOp(id))
			{
				EventDungeonRpcReq managedAsyncOp = SingletonBase<AsyncOpManager>.Instance.GetManagedAsyncOp<EventDungeonRpcReq>(id);
				managedAsyncOp.Done(EventDungeonRpcReq.ToEventDungeonException(eventDungeonRpcErrno));
			}
		}

		private void PublicReqCDEnd()
		{
			_publicReqInCD = false;
			CancelInvoke("PublicReqCDEnd");
		}

		private void PrivateReqCDEnd()
		{
			_privateReqInCD = false;
			CancelInvoke("PrivateReqCDEnd");
		}

		private string ConvertJsonTable(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "[]")
			{
				str = "{}";
			}
			return str;
		}

		private string ConvertJsonArray(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "{}")
			{
				str = "[]";
			}
			return str;
		}
	}
}
