using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Gm;
using Game.Player.Role;
using Game.Player.Session;
using MovementEffects;
using TitanStack;
using TitanUtil;

namespace Game.Player.ChatRoom
{
	public sealed class PlayerChatRoom : PlayerBase<PlayerChatRoom>
	{
		public static List<ChatRoom> SearchChatRooms;

		public static uint NowPage;

		public static uint MaxPage;

		public static bool HaveRoom;

		public static List<ChatRoom> MyChatRooms;

		private Dictionary<string, List<ChatMsgInfo>> ChannelMsgs;

		private uint GChatTimestamp;

		private IEnumerator<float> updateGChatCoroutine;

		public Dictionary<string, InterestedsInfo> Interesteds { get; private set; }

		public EventDispatcher<ChatRoomEvent> Event { get; private set; }

		private ChatRoom _insertRoomData(List<ChatRoom> rList, string jData, uint type)
		{
			ChatRoom obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jData, ref obj))
			{
				return null;
			}
			obj.FollowType = type;
			if (type == 1)
			{
				rList.Insert(0, obj);
			}
			else
			{
				rList.Add(obj);
			}
			return obj;
		}

		private RoomMember _insertMemberData(Dictionary<string, RoomMember> Dic, string jData)
		{
			RoomMember obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jData, ref obj))
			{
				return null;
			}
			RoleData roleData = new RoleData();
			roleData.SetMobRole(obj.RID, obj.RLV);
			obj.Helper = roleData;
			Dic[obj.UID] = obj;
			return obj;
		}

		private RoomMember _removeMemberData(Dictionary<string, RoomMember> Dic, string jData)
		{
			RoomMember obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jData, ref obj))
			{
				return null;
			}
			RoleData roleData = new RoleData();
			roleData.SetMobRole(obj.RID, obj.RLV);
			obj.Helper = roleData;
			if (Dic.ContainsKey(obj.UID))
			{
				Dic.Remove(obj.UID);
			}
			return obj;
		}

		private ChatRoom _getMyChatRoom(string rid)
		{
			for (int i = 0; i < MyChatRooms.Count; i++)
			{
				ChatRoom chatRoom = MyChatRooms[i];
				if (chatRoom.RID == rid)
				{
					return chatRoom;
				}
			}
			return null;
		}

		private ChatRoom _getSearchChatRoom(string rid)
		{
			for (int i = 0; i < SearchChatRooms.Count; i++)
			{
				ChatRoom chatRoom = SearchChatRooms[i];
				if (chatRoom.RID == rid)
				{
					return chatRoom;
				}
			}
			return null;
		}

		private uint GetUnixTimestamp()
		{
			return (uint)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}

		private void AddChannelMsgInfo(string channel, ChatMsgInfo chatmsgInfo)
		{
			if (!ChannelMsgs.ContainsKey(channel))
			{
				ChannelMsgs[channel] = new List<ChatMsgInfo>();
			}
			bool flag = false;
			if (PlayerFriend.block_uids != null && PlayerFriend.block_uids.ContainsKey(chatmsgInfo.uid))
			{
				flag = true;
			}
			if (chatmsgInfo != null && !flag)
			{
				ChannelMsgs[channel].Add(chatmsgInfo);
			}
			if (ChannelMsgs[channel].Count > 200)
			{
				ChannelMsgs[channel].RemoveRange(0, 100);
			}
		}

		public List<ChatMsgInfo> GetChannelMsgInfoList(string channel)
		{
			if (!ChannelMsgs.ContainsKey(channel))
			{
				ChannelMsgs[channel] = new List<ChatMsgInfo>();
			}
			return ChannelMsgs[channel];
		}

		public void ClearChannelMsgInfoList(string channel)
		{
			if (ChannelMsgs.ContainsKey(channel))
			{
				ChannelMsgs[channel].Clear();
			}
		}

		private void AddInteresteds(string name, string uid)
		{
			if (!Interesteds.ContainsKey(name))
			{
				Interesteds[name] = new InterestedsInfo();
			}
			Interesteds[name].name = name;
			Interesteds[name].uid = uid;
			Interesteds[name].update = GetUnixTimestamp();
		}

		public void DelInteresteds(string name)
		{
			if (Interesteds.ContainsKey(name))
			{
				Interesteds.Remove(name);
			}
		}

		private void ReviceServerPrivateMsg(List<uint> intargs, List<string> strargs)
		{
			if (intargs.Count == 2 && strargs.Count == 4)
			{
				ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
				chatMsgInfo.name = strargs[0];
				chatMsgInfo.uid = strargs[1];
				chatMsgInfo.msg = strargs[2];
				chatMsgInfo.pid = strargs[3];
				chatMsgInfo.ptype = intargs[0];
				chatMsgInfo.area = intargs[1];
				chatMsgInfo.bbcode = "[FF3F7F]";
				chatMsgInfo.time = GetUnixTimestamp();
				AddChannelMsgInfo("private", chatMsgInfo);
				AddChannelMsgInfo("global", chatMsgInfo);
				RefreshChatroom(2, string.Empty);
				AddInteresteds(chatMsgInfo.name, chatMsgInfo.uid);
			}
		}

		private void ReviceServerGuildMsg(List<uint> intargs, List<string> strargs)
		{
			if (intargs.Count == 1 && strargs.Count == 5)
			{
				ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
				chatMsgInfo.name = strargs[0];
				chatMsgInfo.uid = strargs[1];
				chatMsgInfo.msg = strargs[2];
				chatMsgInfo.pid = strargs[3];
				chatMsgInfo.pname = strargs[4];
				chatMsgInfo.ptype = intargs[0];
				chatMsgInfo.bbcode = "[00FF00]";
				chatMsgInfo.time = GetUnixTimestamp();
				AddChannelMsgInfo("guild", chatMsgInfo);
				RefreshChatroom(2, string.Empty);
				AddInteresteds(chatMsgInfo.name, chatMsgInfo.uid);
			}
		}

		private void ReviceServerRaidMsg(List<uint> intargs, List<string> strargs)
		{
			if (intargs.Count == 1 && strargs.Count == 5)
			{
				ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
				chatMsgInfo.name = strargs[0];
				chatMsgInfo.uid = strargs[1];
				chatMsgInfo.msg = strargs[2];
				chatMsgInfo.pid = strargs[3];
				chatMsgInfo.pname = strargs[4];
				chatMsgInfo.ptype = intargs[0];
				chatMsgInfo.bbcode = "[0099FF]";
				chatMsgInfo.time = GetUnixTimestamp();
				AddChannelMsgInfo("raid", chatMsgInfo);
				RefreshChatroom(2, string.Empty);
				AddInteresteds(chatMsgInfo.name, chatMsgInfo.uid);
			}
		}

		private void ReviceServerPublicMsgList(List<string> strargs)
		{
			ChatMsgInfo obj = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				string json = strargs[i];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				if (obj.uid == "ann")
				{
					obj.bbcode = "[FFBF3F]";
				}
				else if (obj.uid == "sho")
				{
					obj.bbcode = "[FFBBBB]";
				}
				else
				{
					obj.bbcode = "[FFFFFF]";
				}
				if (obj.uid == "ann")
				{
					CommonUtil.AddMarquee(obj.msg, 999);
				}
				else if (obj.uid == "sho")
				{
					Log.Info("todo: showoff msg, name: " + obj.name + ", msg: " + obj.msg + ", time: " + obj.time + "<br/>");
					int[] array = Array.ConvertAll(obj.msg.Split('_'), int.Parse);
					CommonUtil.AddShowOff(obj.name, array[0], 1, 0, array);
				}
				else
				{
					AddChannelMsgInfo("global", obj);
				}
			}
			if (obj != null)
			{
				GChatTimestamp = obj.time;
				PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
				if (panel != null && panel.gameObject.activeSelf)
				{
					RefreshChatroom(2, string.Empty);
				}
			}
		}

		private void ReviceServerPublicCycledMsgList(List<string> strargs)
		{
			for (int i = 0; i < strargs.Count; i++)
			{
				CommonUtil.AddMarquee(strargs[i], 998);
			}
		}

		public void AnnounceGuild(string msg)
		{
			ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
			chatMsgInfo.name = string.Empty;
			chatMsgInfo.uid = string.Empty;
			chatMsgInfo.ptype = 0u;
			chatMsgInfo.pid = string.Empty;
			chatMsgInfo.msg = msg;
			chatMsgInfo.time = GetUnixTimestamp();
			chatMsgInfo.bbcode = "[FFBF3F]";
			chatMsgInfo.pname = string.Empty;
			AddChannelMsgInfo("guild", chatMsgInfo);
			RefreshChatroom(2, string.Empty);
		}

		public void AnnounceRaid(string msg)
		{
			ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
			chatMsgInfo.name = string.Empty;
			chatMsgInfo.uid = string.Empty;
			chatMsgInfo.ptype = 0u;
			chatMsgInfo.pid = string.Empty;
			chatMsgInfo.msg = msg;
			chatMsgInfo.time = GetUnixTimestamp();
			chatMsgInfo.bbcode = "[0099FF]";
			chatMsgInfo.pname = string.Empty;
			AddChannelMsgInfo("raid", chatMsgInfo);
			RefreshChatroom(2, string.Empty);
		}

		public void AnnounceSystem(string msg)
		{
			ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
			chatMsgInfo.name = string.Empty;
			chatMsgInfo.uid = string.Empty;
			chatMsgInfo.ptype = 0u;
			chatMsgInfo.pid = string.Empty;
			chatMsgInfo.msg = msg;
			chatMsgInfo.time = GetUnixTimestamp();
			chatMsgInfo.bbcode = "[FFFFFF]";
			chatMsgInfo.pname = string.Empty;
			AddChannelMsgInfo("global", chatMsgInfo);
			RefreshChatroom(2, string.Empty);
		}

		public void OnClientCmdReceived(ChatRoomRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case ChatRoomRpcClientCmd.sync:
			{
				uint num2 = intargs[0];
				uint num3 = intargs[1];
				uint type = num2;
				if (num2 == 3 && num3 == 1)
				{
					type = 2u;
				}
				if (num3 != 0)
				{
					_insertRoomData(MyChatRooms, strargs[2], type);
				}
				break;
			}
			case ChatRoomRpcClientCmd.private_msg:
				ReviceServerPrivateMsg(intargs, strargs);
				break;
			case ChatRoomRpcClientCmd.public_msg_list:
				ReviceServerPublicMsgList(strargs);
				break;
			case ChatRoomRpcClientCmd.guild_msg:
				ReviceServerGuildMsg(intargs, strargs);
				break;
			case ChatRoomRpcClientCmd.raid_msg:
				ReviceServerRaidMsg(intargs, strargs);
				break;
			case ChatRoomRpcClientCmd.public_cycled_msg_list:
				ReviceServerPublicCycledMsgList(strargs);
				break;
			case ChatRoomRpcClientCmd.create:
				_insertRoomData(MyChatRooms, strargs[0], 1u);
				EditMyChannel();
				RefreshTelegram(2);
				break;
			case ChatRoomRpcClientCmd.apply_private:
			{
				uint num = intargs[0];
				ChatRoom chatRoom;
				if (num == 1)
				{
					chatRoom = _insertRoomData(MyChatRooms, strargs[1], 3u);
					RefreshTelegram(5);
					BR.GSceneMgr.ShowConfirmMsg(7001, null, UnitSettingOption.TextFormatParam(SingletonBase<PlayerGeneral>.Instance.Name, chatRoom.Name));
					break;
				}
				chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					MyChatRooms.Remove(chatRoom);
					RefreshTelegram(4);
					BR.GSceneMgr.ShowConfirmMsg(7002, null, UnitSettingOption.TextFormatParam(SingletonBase<PlayerGeneral>.Instance.Name, chatRoom.Name));
				}
				break;
			}
			case ChatRoomRpcClientCmd.join_public:
			{
				ChatRoom chatRoom = _insertRoomData(MyChatRooms, strargs[0], 2u);
				EditMyChannel();
				RefreshTelegram(5);
				BR.GSceneMgr.ShowConfirmMsg(7003, null, UnitSettingOption.TextFormatParam(SingletonBase<PlayerGeneral>.Instance.Name, chatRoom.Name));
				break;
			}
			case ChatRoomRpcClientCmd.check_target:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					if (intargs[0] == 1)
					{
						chatRoom.FollowType = 2u;
						EditMyChannel();
					}
					else
					{
						MyChatRooms.Remove(chatRoom);
					}
					RefreshTelegram(4);
					if (intargs[0] == 1)
					{
						Event.Dispatch(5, new ChatRoomEvent());
					}
				}
				break;
			}
			case ChatRoomRpcClientCmd.kick_target:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					EditMyChannel(chatRoom, isRemove: true);
					RefreshTelegram(4);
				}
				break;
			}
			case ChatRoomRpcClientCmd.quit:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					EditMyChannel(chatRoom, isRemove: true);
					RefreshTelegram(4);
					BR.GSceneMgr.ShowConfirmMsg(7004, null, UnitSettingOption.TextFormatParam(SingletonBase<PlayerGeneral>.Instance.Name, chatRoom.Name));
				}
				break;
			}
			case ChatRoomRpcClientCmd.disband:
				break;
			case ChatRoomRpcClientCmd.disband_target:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					EditMyChannel(chatRoom, isRemove: true);
					RefreshTelegram(3);
					RefreshTelegram(4);
				}
				break;
			}
			case ChatRoomRpcClientCmd.chat_target:
			{
				string channel = strargs[0];
				ChatMsgInfo chatMsgInfo4 = new ChatMsgInfo();
				chatMsgInfo4.name = strargs[2];
				chatMsgInfo4.uid = strargs[1];
				chatMsgInfo4.msg = strargs[3];
				chatMsgInfo4.ptype = intargs[0];
				chatMsgInfo4.pid = strargs[4];
				chatMsgInfo4.time = GetUnixTimestamp();
				chatMsgInfo4.bbcode = "[FFFFFF]";
				chatMsgInfo4.pname = string.Empty;
				AddChannelMsgInfo(channel, chatMsgInfo4);
				RefreshChatroom(2, string.Empty);
				break;
			}
			case ChatRoomRpcClientCmd.search:
			{
				SearchChatRooms.Clear();
				ChatRoom chatRoom = _insertRoomData(SearchChatRooms, strargs[0], 0u);
				RefreshTelegram(1);
				break;
			}
			case ChatRoomRpcClientCmd.tag_search:
			{
				SearchChatRooms.Clear();
				for (int i = 0; i < strargs.Count; i++)
				{
					string jData = strargs[i];
					_insertRoomData(SearchChatRooms, jData, 0u);
				}
				RefreshTelegram(1);
				MaxPage = (intargs[0] + 3) / 4;
				NowPage = 1u;
				break;
			}
			case ChatRoomRpcClientCmd.apply_msg:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom == null)
				{
					break;
				}
				if (intargs[0] == 1)
				{
					RoomMember roomMember = _insertMemberData(chatRoom.Applys, strargs[1]);
					R_DesignTextForm textForm3 = RTDesignUtil.TextForm;
					ChatMsgInfo chatMsgInfo3 = new ChatMsgInfo();
					chatMsgInfo3.name = string.Empty;
					chatMsgInfo3.uid = string.Empty;
					chatMsgInfo3.ptype = 0u;
					chatMsgInfo3.pid = string.Empty;
					chatMsgInfo3.msg = string.Format(textForm3.GetRow(7001).Text, roomMember.Name, chatRoom.Name);
					chatMsgInfo3.time = GetUnixTimestamp();
					chatMsgInfo3.bbcode = "[FFBF3F]";
					chatMsgInfo3.pname = string.Empty;
					AddChannelMsgInfo(chatRoom.RID, chatMsgInfo3);
					RefreshChatroom(2, string.Empty);
					if (SingletonBase<PlayerGeneral>.Instance.Name == chatRoom.OwnerName)
					{
						Event.Dispatch(4, new ChatRoomEvent());
					}
				}
				else if (chatRoom.Applys.ContainsKey(strargs[1]))
				{
					chatRoom.Applys.Remove(strargs[1]);
				}
				RefreshMembers(chatRoom.RID);
				break;
			}
			case ChatRoomRpcClientCmd.join_msg:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom == null)
				{
					break;
				}
				if (intargs[0] == 1)
				{
					if (chatRoom.RoomType == 1)
					{
						_removeMemberData(chatRoom.Applys, strargs[1]);
					}
					RoomMember roomMember = _insertMemberData(chatRoom.Members, strargs[1]);
					chatRoom.MemberCount++;
					R_DesignTextForm textForm = RTDesignUtil.TextForm;
					ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
					chatMsgInfo.name = string.Empty;
					chatMsgInfo.uid = string.Empty;
					chatMsgInfo.ptype = 0u;
					chatMsgInfo.pid = string.Empty;
					chatMsgInfo.msg = string.Format(textForm.GetRow(7003).Text, roomMember.Name, chatRoom.Name);
					chatMsgInfo.time = GetUnixTimestamp();
					chatMsgInfo.bbcode = "[FFFFFF]";
					chatMsgInfo.pname = string.Empty;
					AddChannelMsgInfo(chatRoom.RID, chatMsgInfo);
					RefreshChatroom(2, string.Empty);
				}
				else
				{
					RoomMember roomMember = _removeMemberData(chatRoom.Members, strargs[1]);
					chatRoom.MemberCount--;
					if (roomMember != null)
					{
						R_DesignTextForm textForm2 = RTDesignUtil.TextForm;
						ChatMsgInfo chatMsgInfo2 = new ChatMsgInfo();
						chatMsgInfo2.name = string.Empty;
						chatMsgInfo2.uid = string.Empty;
						chatMsgInfo2.ptype = 0u;
						chatMsgInfo2.pid = string.Empty;
						chatMsgInfo2.msg = string.Format(textForm2.GetRow(7004).Text, roomMember.Name, chatRoom.Name);
						chatMsgInfo2.time = GetUnixTimestamp();
						chatMsgInfo2.bbcode = "[FFBF3F]";
						chatMsgInfo2.pname = string.Empty;
						AddChannelMsgInfo(chatRoom.RID, chatMsgInfo2);
						RefreshChatroom(2, string.Empty);
					}
				}
				RefreshMembers(chatRoom.RID);
				break;
			}
			case ChatRoomRpcClientCmd.refuse_msg:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					if (chatRoom.Applys.ContainsKey(strargs[1]))
					{
						chatRoom.Applys.Remove(strargs[1]);
					}
					RefreshMembers(chatRoom.RID);
					RefreshTelegram(4);
				}
				break;
			}
			case ChatRoomRpcClientCmd.kick_msg:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					RoomMember roomMember = _removeMemberData(chatRoom.Members, strargs[1]);
					chatRoom.MemberCount--;
					if (roomMember != null)
					{
						R_DesignTextForm textForm4 = RTDesignUtil.TextForm;
						ChatMsgInfo chatMsgInfo5 = new ChatMsgInfo();
						chatMsgInfo5.name = string.Empty;
						chatMsgInfo5.uid = string.Empty;
						chatMsgInfo5.ptype = 0u;
						chatMsgInfo5.pid = string.Empty;
						chatMsgInfo5.msg = string.Format(textForm4.GetRow(7006).Text, roomMember.Name, chatRoom.Name);
						chatMsgInfo5.time = GetUnixTimestamp();
						chatMsgInfo5.bbcode = "[FFBF3F]";
						chatMsgInfo5.pname = string.Empty;
						AddChannelMsgInfo(chatRoom.RID, chatMsgInfo5);
						RefreshMembers(chatRoom.RID);
						RefreshTelegram(2);
						RefreshTelegram(4);
						RefreshChatroom(2, string.Empty);
					}
				}
				break;
			}
			case ChatRoomRpcClientCmd.members:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					Dictionary<string, RoomMember> dic;
					if (intargs[0] == 1)
					{
						dic = chatRoom.Members;
						chatRoom.MemberCount = strargs.Count - 1;
					}
					else
					{
						dic = chatRoom.Applys;
					}
					for (int j = 1; j < strargs.Count; j++)
					{
						_insertMemberData(dic, strargs[j]);
					}
				}
				chatRoom = _getSearchChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					Dictionary<string, RoomMember> dic;
					if (intargs[0] == 1)
					{
						dic = chatRoom.Members;
						chatRoom.MemberCount = strargs.Count - 1;
					}
					else
					{
						dic = chatRoom.Applys;
					}
					for (int k = 1; k < strargs.Count; k++)
					{
						_insertMemberData(dic, strargs[k]);
					}
				}
				RefreshMembers(strargs[0]);
				break;
			}
			case ChatRoomRpcClientCmd.edit:
			{
				ChatRoom chatRoom = _getMyChatRoom(strargs[0]);
				if (chatRoom != null)
				{
					if (intargs[0] == 1)
					{
						chatRoom.Name = strargs[1];
					}
					else if (intargs[0] == 2)
					{
						chatRoom.ADText = strargs[1];
					}
					else if (intargs[0] == 3)
					{
						chatRoom.Comment = strargs[1];
					}
				}
				break;
			}
			case ChatRoomRpcClientCmd.error:
				if (intargs.Count == 1)
				{
					int contentID = (int)intargs[0];
					BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void RequestServerCreateRoom(uint type, string name, string comment, uint tag, string adText = "", string password = "")
		{
			ServerRpc.PlayerChatRoomServerCmd(273u, new List<uint> { type, tag }, new List<string> { name, comment, adText, password });
		}

		public void RequestServerApplyFollow(string roomID, string roomUID, uint apply)
		{
			ServerRpc.PlayerChatRoomServerCmd(274u, new List<uint> { apply }, new List<string> { roomID, roomUID });
		}

		public void RequestServerJoinPublic(string roomID, string roomUID, string password = "")
		{
			ServerRpc.PlayerChatRoomServerCmd(275u, null, new List<string> { roomID, roomUID, password });
		}

		public void RequestServerApplyCheck(string roomID, string playerUid, uint check)
		{
			ServerRpc.PlayerChatRoomServerCmd(276u, new List<uint> { check }, new List<string> { roomID, playerUid });
		}

		public void RequestServerKickMember(string roomID, string playerUid)
		{
			ServerRpc.PlayerChatRoomServerCmd(277u, null, new List<string> { roomID, playerUid });
		}

		public void RequestServerQuitRoom(string roomID)
		{
			ServerRpc.PlayerChatRoomServerCmd(278u, null, new List<string> { roomID });
		}

		public void RequestServerDisbandRoom(string roomID)
		{
			ServerRpc.PlayerChatRoomServerCmd(279u, null, new List<string> { roomID });
		}

		public void RequestServerSearchRoom(string roomID)
		{
			ServerRpc.PlayerChatRoomServerCmd(304u, null, new List<string> { roomID });
		}

		public void RequestServerSearchTagRoom(uint tag, uint baseIdx)
		{
			ServerRpc.PlayerChatRoomServerCmd(305u, new List<uint> { tag, baseIdx }, null);
		}

		public void RequestServerChat(string roomID, string msg)
		{
			ServerRpc.PlayerChatRoomServerCmd(324u, null, new List<string> { roomID, msg });
		}

		public void RequestServerMembers(string roomUID)
		{
			ServerRpc.PlayerChatRoomServerCmd(306u, null, new List<string> { roomUID });
		}

		public void RequestServerApplys(string roomUID)
		{
			ServerRpc.PlayerChatRoomServerCmd(307u, null, new List<string> { roomUID });
		}

		public void RequestServerEdit(string roomID, uint type, string text)
		{
			ServerRpc.PlayerChatRoomServerCmd(308u, new List<uint> { type }, new List<string> { roomID, text });
		}

		public void RequestServerSendPublicMsg(string text)
		{
			if (GChatTimestamp == 0)
			{
				GChatTimestamp = (uint)SingletonBase<PlayerGeneral>.Instance.LoginTime;
			}
			List<uint> list = new List<uint>();
			list.Add(GChatTimestamp);
			List<string> list2 = new List<string>();
			list2.Add(text);
			ServerRpc.PlayerChatRoomServerCmd(338u, list, list2);
		}

		public void RequestServerGetPublicList()
		{
			if (GChatTimestamp == 0)
			{
				GChatTimestamp = (uint)SingletonBase<PlayerGeneral>.Instance.LoginTime;
			}
			List<uint> list = new List<uint>();
			list.Add(GChatTimestamp);
			ServerRpc.PlayerChatRoomServerCmd(339u, list, null);
		}

		public void RequestServerPrivateMsg(string text, string targetName)
		{
			if (Interesteds.ContainsKey(targetName) && Interesteds[targetName].uid != string.Empty)
			{
				RequestServerPrivateMsgbyUID(text, Interesteds[targetName].uid);
			}
			else
			{
				RequestServerPrivateMsgbyName(text, targetName);
				AddInteresteds(targetName, string.Empty);
			}
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			ChatMsgInfo chatMsgInfo = new ChatMsgInfo();
			chatMsgInfo.name = string.Empty;
			chatMsgInfo.uid = string.Empty;
			chatMsgInfo.ptype = 0u;
			chatMsgInfo.pid = string.Empty;
			chatMsgInfo.msg = string.Format(textForm.GetRow(7305).Text, targetName, text);
			chatMsgInfo.time = GetUnixTimestamp();
			chatMsgInfo.bbcode = "[FF3F7F]";
			chatMsgInfo.pname = string.Empty;
			AddChannelMsgInfo("private", chatMsgInfo);
			AddChannelMsgInfo("global", chatMsgInfo);
			RefreshChatroom(2, string.Empty);
		}

		public void RequestServerPrivateMsgbyName(string text, string targetName)
		{
			List<string> list = new List<string>();
			list.Add(text);
			list.Add(targetName);
			ServerRpc.PlayerChatRoomServerCmd(336u, null, list);
		}

		public void RequestServerPrivateMsgbyUID(string text, string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			list.Add(text);
			ServerRpc.PlayerChatRoomServerCmd(337u, null, list);
		}

		public void RequestServerSendGuildChat(string text)
		{
			List<string> list = new List<string>();
			list.Add(text);
			ServerRpc.PlayerChatRoomServerCmd(325u, null, list);
		}

		public void RequestServerSendRaidChat(string text)
		{
			List<string> list = new List<string>();
			list.Add(text);
			ServerRpc.PlayerChatRoomServerCmd(326u, null, list);
		}

		public void CheckHaveRoom()
		{
			HaveRoom = false;
			for (int i = 0; i < MyChatRooms.Count; i++)
			{
				if (MyChatRooms[i].FollowType == 1)
				{
					HaveRoom = true;
					break;
				}
			}
		}

		private IEnumerator<float> UpdateGChat()
		{
			while (true)
			{
				yield return Timing.WaitForSeconds(1f);
				if (SingletonBase<PlayerSession>.Instance.IsSessionEstablished)
				{
					SingletonBase<PlayerChatRoom>.Instance.RequestServerGetPublicList();
				}
			}
		}

		private void Awake()
		{
			Event = new EventDispatcher<ChatRoomEvent>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
			SearchChatRooms = new List<ChatRoom>();
			MyChatRooms = new List<ChatRoom>();
			ChannelMsgs = new Dictionary<string, List<ChatMsgInfo>>();
			Interesteds = new Dictionary<string, InterestedsInfo>();
			StartUpdateCoroutine();
		}

		private void OnDestroy()
		{
			StopUpdateCoroutine();
		}

		private void OnGMCmd(GmEvent evt)
		{
			if ((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "chat")
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
				if (serverGmCmdSendEventArgs.Inputs.Count == 0)
				{
					Log.Info("**********PlayerChatRoom.OnGMCmd no Args********");
				}
			}
		}

		private void RefreshTelegram(int order = 0)
		{
			PanelUtil.CheckToLaunchPanel("panel_telegram", PanelAnchor.Center, delegate
			{
				PanelTelegram panel = BR.GCorePanelMgr.GetPanel<PanelTelegram>("panel_telegram");
				if (panel != null)
				{
					switch (order)
					{
					case 1:
						panel.SearchResults = SearchChatRooms;
						panel.RefreshSearchRooms();
						break;
					case 2:
						CheckHaveRoom();
						panel.OpenAdminInfo();
						break;
					case 3:
						CheckHaveRoom();
						panel.RefreshCreateRoom();
						break;
					case 4:
						panel.CB_RefreshSetting();
						break;
					case 5:
						panel.CB_UpdateSearchRooms();
						break;
					}
				}
			}, PanelControlOption.ActivePanel, -1);
		}

		private void EditMyChannel(ChatRoom cr = null, bool isRemove = false)
		{
			string rid = string.Empty;
			if (isRemove)
			{
				rid = cr.RID;
				MyChatRooms.Remove(cr);
			}
			RefreshChatroom(1, rid);
		}

		public void RefreshChatroom(int order = 0, string rid = "")
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel != null)
			{
				switch (order)
				{
				case 1:
					panel.CB_ModifyChannel(rid);
					break;
				case 2:
					panel.CB_UpdateChatroom();
					break;
				}
			}
		}

		private void RefreshMembers(string rid)
		{
			PanelUtil.CheckToLaunchPanel("panel_telegram", PanelAnchor.Center, delegate
			{
				PanelTelegram panel = BR.GCorePanelMgr.GetPanel<PanelTelegram>("panel_telegram");
				if (panel != null)
				{
					panel.CB_RefreshMembers(rid);
				}
			}, PanelControlOption.ActivePanel, -1);
		}

		private void StartUpdateCoroutine()
		{
			if (updateGChatCoroutine == null)
			{
				updateGChatCoroutine = UpdateGChat();
				Timing.RunCoroutine(updateGChatCoroutine, GetInstanceID());
			}
		}

		private void StopUpdateCoroutine()
		{
			if (updateGChatCoroutine != null)
			{
				Timing.KillCoroutines(GetInstanceID());
				updateGChatCoroutine = null;
			}
		}
	}
}
