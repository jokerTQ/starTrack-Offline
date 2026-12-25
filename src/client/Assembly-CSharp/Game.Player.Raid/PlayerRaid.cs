using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.ChatRoom;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Raid
{
	public sealed class PlayerRaid : PlayerBase<PlayerRaid>
	{
		public Action showSearchRoomList;

		public Action showWaitingRoom;

		// 联战补丁：改房成功 / 编队保存成功后由面板刷新或关闭自身。
		public Action roomModified { get; set; }

		public Action teamSaved { get; set; }

		public RaidRoomData waitingRoomData = new RaidRoomData();

		public RoomMemberDic roomMemberDic = new RoomMemberDic();

		public SearchRoomResultDic searchRoomResult = new SearchRoomResultDic();

		public bool isRaid;

		public EventDispatcher<RaidEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<RaidEvent>();
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnClientCmdReceived(RaidRpcReplyCmd cmd, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case RaidRpcReplyCmd.sync_roominfo:
				HandleSyncDataReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.search_room_reply:
				HandleSearchRoomReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.create_room_reply:
				HandleCreateRoomReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.join_room_reply:
				HandleJoinRoomReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.leave_room_reply:
				HandleLeaveRoomReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.remove_member_reply:
				HandleRemoveMemberReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.modify_room_reply:
				HandleModifyRoomReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.pickup_role_reply:
				HandleModifyTeamReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.ready_start_reply:
				HandleReadyStartReplyCmd(intargs, strargs);
				break;
			case RaidRpcReplyCmd.error:
				HandleErrorReplyCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private void HandleSyncDataReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, sync ,intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, sync ,strargs, i = {j}, value = {strargs[j]}</color> ");
			}
			if (strargs.Count == 3)
			{
				waitingRoomData = new RaidRoomData();
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref waitingRoomData))
				{
					Log.Error("RoomSyncData deserialize error");
				}
				roomMemberDic = new RoomMemberDic();
				if (!JsonSerializationUtil.DeserializeObject(strargs[1], ref roomMemberDic))
				{
					Log.Error("roomMemberData deserialize error");
				}
				Log.Info("RaidSync1=" + strargs[0]);
				Log.Info("RaidSync2=" + strargs[1]);
				isRaid = true;
				Event.Dispatch(1, new RaidEvent());
			}
			else
			{
				// 服务器回空 512：当前不在任何房间里。
				if (isRaid)
				{
					isRaid = false;
					waitingRoomData = new RaidRoomData();
					roomMemberDic = new RoomMemberDic();
					Event.Dispatch(4, new RaidEvent());
				}
			}
		}

		private void HandleErrorReplyCmd(List<int> intargs, List<string> strargs)
		{
			int textId = intargs.Count > 0 ? intargs[0] : 0;
			Log.Warn("Raid RPC error text={0}", textId);
			if (textId > 0)
			{
				BR.GSceneMgr.ShowAutoCloseMsg(textId, 2f, null);
			}
		}

		private void HandleSearchRoomReplyCmd(List<int> intargs, List<string> strargs)
		{
			Debug.Log($"<color=#00ec00>MarkTest, HandleSearchRoomReplyCmd = {strargs[0]}</color> ");
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref searchRoomResult))
			{
				Log.Error("decode SearchRoomResultDic json error!");
			}
			else if (showSearchRoomList != null)
			{
				showSearchRoomList();
			}
		}

		private void HandleCreateRoomReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
			if (strargs.Count < 2)
			{
				return;
			}
			waitingRoomData = new RaidRoomData();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref waitingRoomData))
			{
				Log.Error("decode RaidRoomData json error!");
				return;
			}
			roomMemberDic = new RoomMemberDic();
			if (!JsonSerializationUtil.DeserializeObject(strargs[1], ref roomMemberDic))
			{
				Log.Error("decode RoomMemberDic json error!");
				return;
			}
			isRaid = true;
			RaidChatRoomModify();
			if (showWaitingRoom != null)
			{
				showWaitingRoom();
			}
			Event.Dispatch(1, new RaidEvent());
		}

		private void HandleJoinRoomReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
			if (strargs.Count < 2)
			{
				return;
			}
			waitingRoomData = new RaidRoomData();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref waitingRoomData))
			{
				Log.Error("decode RaidRoomData json error!");
				return;
			}
			roomMemberDic = new RoomMemberDic();
			if (!JsonSerializationUtil.DeserializeObject(strargs[1], ref roomMemberDic))
			{
				Log.Error("decode RoomMemberDic json error!");
				return;
			}
			isRaid = true;
			RaidChatRoomModify();
			if (showWaitingRoom != null)
			{
				showWaitingRoom();
			}
			Event.Dispatch(1, new RaidEvent());
		}

		private void HandleLeaveRoomReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
			isRaid = false;
			waitingRoomData = new RaidRoomData();
			roomMemberDic = new RoomMemberDic();
			RaidChatRoomModify();
			if (intargs.Count > 0 && intargs[0] > 0)
			{
				BR.GSceneMgr.ShowAutoCloseMsg(intargs[0], 2f, null);
			}
			Event.Dispatch(4, new RaidEvent());
		}

		private void HandleRemoveMemberReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
		}

		private void HandleModifyRoomReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
			if (roomModified != null)
			{
				roomModified();
			}
		}

		private void HandleModifyTeamReplyCmd(List<int> intargs, List<string> strargs)
		{
			if (teamSaved != null)
			{
				teamSaved();
			}
		}

		private void HandleReadyStartReplyCmd(List<int> intargs, List<string> strargs)
		{
			for (int i = 0; i < intargs.Count; i++)
			{
				Debug.Log($"<color=#00ec00>MarkTest, intargs, i = {i}, value = {intargs[i]}</color> ");
			}
			for (int j = 0; j < strargs.Count; j++)
			{
				Debug.Log($"<color=#b15bff>MarkTest, strargs, i = {j}, value = {strargs[j]}</color> ");
			}
		}

		public void RequestServerSearchRoom(int stage, int difficulty, int condition)
		{
			List<int> list = new List<int>();
			list.Add(stage);
			list.Add(difficulty);
			list.Add(condition);
			ServerRpc.PlayerRaidServerCmd(257, list, null);
		}

		public void RequestServerCreateRoom(int stage, int difficulty, int condition, string desc)
		{
			List<int> list = new List<int>();
			List<string> list2 = new List<string>();
			list.Add(stage);
			list.Add(difficulty);
			list.Add(condition);
			list2.Add(desc);
			ServerRpc.PlayerRaidServerCmd(258, list, list2);
		}

		public void RequestServerJoinRoom(string enterKey)
		{
			List<string> list = new List<string>();
			list.Add(enterKey);
			ServerRpc.PlayerRaidServerCmd(259, null, list);
		}

		public void RequestServerLeaveRoom()
		{
			ServerRpc.PlayerRaidServerCmd(260, null, null);
		}

		public void RequestServerRemovePlayer(int removeIndex)
		{
			List<int> list = new List<int>();
			list.Add(removeIndex + 1);
			ServerRpc.PlayerRaidServerCmd(261, list, null);
		}

		public void RequestServerModifyRoom(int stage, int difficulty, int condition, string desc)
		{
			List<int> list = new List<int>();
			List<string> list2 = new List<string>();
			list.Add(stage);
			list.Add(difficulty);
			list.Add(condition);
			list2.Add(desc);
			ServerRpc.PlayerRaidServerCmd(262, list, list2);
		}

		public void RequestServerModifyTeam(int professionID, string mainUID, string supportUID)
		{
			List<int> list = new List<int>();
			List<string> list2 = new List<string>();
			list.Add(professionID);
			list2.Add(mainUID);
			list2.Add(supportUID);
			ServerRpc.PlayerRaidServerCmd(336, list, list2);
		}

		public void RequestServerRoomSync()
		{
			List<int> p = new List<int>();
			List<string> p2 = new List<string>();
			ServerRpc.PlayerRaidServerCmd(256, p, p2);
		}

		public void RequestServerReadyStart()
		{
			List<int> p = new List<int>();
			List<string> p2 = new List<string>();
			ServerRpc.PlayerRaidServerCmd(337, p, p2);
		}

		public bool HaveRaid()
		{
			return isRaid;
		}

		public MemberData GetMemberData(int index)
		{
			foreach (KeyValuePair<string, MemberData> item in roomMemberDic.memberDataDic)
			{
				MemberData value = item.Value;
				if (value.index == index)
				{
					return value;
				}
			}
			Debug.LogError($"<color=#00ec00>Can't find ,index = {index}</color> ");
			return new MemberData();
		}

		private void RaidChatRoomModify()
		{
			SingletonBase<PlayerChatRoom>.Instance.ClearChannelMsgInfoList("raid");
			SingletonBase<PlayerChatRoom>.Instance.RefreshChatroom(1, "raid");
		}
	}
}
