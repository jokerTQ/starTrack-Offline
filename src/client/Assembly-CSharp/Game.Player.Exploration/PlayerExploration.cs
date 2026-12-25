using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Exploration
{
	public sealed class PlayerExploration : PlayerBase<PlayerExploration>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class WorldMapSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("city_list")]
			public Dictionary<int, bool> cityList;

			[JsonProperty("map_list")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, bool> mapList;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class AirShipSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("cabin_list")]
			public Dictionary<int, int> cabinList;

			[JsonProperty("people_list")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> peopleList;
		}

		private EventDispatcher<ExplorationEvent> _event = new EventDispatcher<ExplorationEvent>();

		private int _lastMapID;

		private int _lastCityID;

		private Dictionary<int, bool> _cityList;

		private Dictionary<int, bool> _mapList;

		public bool IsReconnected;

		public EventDispatcher<ExplorationEvent> Event
		{
			get
			{
				return _event;
			}
			private set
			{
			}
		}

		public Dictionary<int, bool> CityList => _cityList;

		public Dictionary<int, bool> MapList => _mapList;

		public int LastCityID
		{
			get
			{
				return _lastCityID;
			}
			set
			{
				_lastCityID = value;
			}
		}

		public int LastMapID
		{
			get
			{
				return _lastMapID;
			}
			set
			{
				_lastMapID = value;
			}
		}

		public void OnClientCmdReceived(ExplorationRpcClientCmd cmd, List<uint> intergs, List<string> strargs)
		{
			switch (cmd)
			{
			case ExplorationRpcClientCmd.Sync:
				HandleServerSync(intergs, strargs);
				break;
			case ExplorationRpcClientCmd.SwitchCity:
				HandleSwitchCity(intergs, strargs);
				break;
			case ExplorationRpcClientCmd.SwitchMap:
				HandleSwitchMap(intergs, strargs);
				break;
			case ExplorationRpcClientCmd.DistrictEventCheck:
				HandleDistrictEventCheck(intergs, strargs);
				break;
			case ExplorationRpcClientCmd.WorldEventCheck:
				HandleWorldEventCheck(intergs, strargs);
				break;
			case ExplorationRpcClientCmd.Error:
				HandleServerError(intergs, strargs);
				break;
			}
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			ServerRpc.PlayerExplorationServerCmd(16u, null, null);
			return WaitRpcEvents(timeout, 1);
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerExplorationServerCmd(16u, null, null);
		}

		public void SendReconnectCmd()
		{
			ServerRpc.PlayerExplorationServerCmd(144u, null, null);
		}

		public void UpdateLocation(int cityid, int mapid)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)mapid);
			list.Add((uint)cityid);
			ServerRpc.PlayerExplorationServerCmd(96u, list, null);
		}

		public void SwitchCity(int cityid)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)cityid);
			ServerRpc.PlayerExplorationServerCmd(48u, list, null);
		}

		public void SwitchMap(int mapid)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)mapid);
			HandleSwitchMap(list, null);
		}

		private void HandleServerSync(List<uint> intargs, List<string> strargs)
		{
			_lastMapID = (int)intargs[0];
			_lastCityID = (int)intargs[1];
			int num = (int)intargs[2];
			if (num == 1)
			{
				IsReconnected = true;
			}
			else
			{
				IsReconnected = false;
			}
			string json = strargs[0];
			WorldMapSyncData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				_mapList = obj.mapList;
				_cityList = obj.cityList;
				Event.Dispatch(1, new ExplorationEvent());
			}
		}

		private void HandleSwitchCity(List<uint> intargs, List<string> strargs)
		{
			LastCityID = (int)intargs[0];
			LastMapID = (int)intargs[1];
			SingletonBase<PlayerExploration>.Instance.Event.Dispatch(64, new ExplorationEvent());
		}

		private void HandleSwitchMap(List<uint> intargs, List<string> strargs)
		{
			LastMapID = (int)intargs[0];
			switch ((WorldMapType)LastMapID)
			{
			case WorldMapType.Crossbell:
				LastCityID = 101;
				break;
			case WorldMapType.Liberl:
				LastCityID = 201;
				break;
			case WorldMapType.Principality:
				LastCityID = 401;
				break;
			}
			SingletonBase<PlayerExploration>.Instance.UpdateLocation(LastCityID, LastMapID);
			SingletonBase<PlayerExploration>.Instance.Event.Dispatch(80, new ExplorationEvent());
		}

		private void HandleServerError(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			int num2 = (int)intargs[1];
			if (num == 4095)
			{
				Log.Error("fail to trigger event id {0}", num2);
			}
		}

		private void HandleDistrictEventCheck(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				Event.Dispatch(9, new ExplorationEvent());
			}
			else
			{
				Event.Dispatch(16, new ExplorationEvent());
			}
		}

		private void HandleWorldEventCheck(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (num == 1)
			{
				Event.Dispatch(17, new ExplorationEvent());
			}
			else
			{
				Event.Dispatch(18, new ExplorationEvent());
			}
		}

		private EventWaiter<ExplorationEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ExplorationEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ExplorationEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerExploration>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(5);
			eventWaiter.OnInterrupted = delegate(ExplorationEvent evt)
			{
				ExplorationServerErrorEventArgs explorationServerErrorEventArgs = (ExplorationServerErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(explorationServerErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private ExplorationException RpcErrorToException(ExplorationRpcErrno errno)
		{
			if (errno == ExplorationRpcErrno.CooldownNotOver)
			{
				return new ExplorationException(16);
			}
			return new ExplorationException(17, errno);
		}
	}
}
