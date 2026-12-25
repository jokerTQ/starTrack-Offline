using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Gm;
using Game.Player.Guild;
using Game.Player.Role;
using TitanStack;
using TitanUtil;

namespace Game.Player.Friend
{
	public sealed class PlayerFriend : PlayerBase<PlayerFriend>
	{
		public static List<Friend> applys;

		public static List<Friend> friends;

		public static List<Friend> waitings;

		public static List<Friend> block_list;

		public static Dictionary<string, int> friends_log;

		public static Dictionary<string, Friend> friends_mapping;

		public static Dictionary<string, int> friends_applying;

		public static Dictionary<string, int> block_uids;

		public static List<Friend> helpers;

		public static Dictionary<string, int> helpers_log;

		public static uint lastSelectSection = 65535u;

		public static Friend currentHelper;

		public static string guild_uid_ask;

		public static string guild_name_ask;

		public EventDispatcher<FriendEvent> Event { get; private set; }

		public void OnClientCmdReceived(FriendRpcClientCmd cmd, List<string> strargs, List<string> strargs2)
		{
			switch (cmd)
			{
			case FriendRpcClientCmd.helpers:
				ReviceServerHelpersData(strargs, strargs2);
				break;
			case FriendRpcClientCmd.friends:
				ReviceServerFriendsData(strargs, strargs2);
				break;
			case FriendRpcClientCmd.sync_block_list:
				ReviceServerBlockListData(strargs, strargs2);
				break;
			case FriendRpcClientCmd.invite:
				Event.Dispatch(4, new FriendEvent());
				break;
			case FriendRpcClientCmd.accept:
				ReviceServerAccept(strargs, strargs2);
				break;
			case FriendRpcClientCmd.reject:
				Log.Info("FriendRpcClientCmd.reject");
				break;
			case FriendRpcClientCmd.remove:
				Log.Info("FriendRpcClientCmd.remove");
				break;
			case FriendRpcClientCmd.queryfriend_reply:
				QueryFriendByName_Reply(strargs);
				break;
			case FriendRpcClientCmd.queryplayer_reply:
				QueryPlayer_Reply(strargs, strargs2);
				break;
			case FriendRpcClientCmd.ginvite_reply:
				InviteGuildAsk_Reply(strargs);
				break;
			case FriendRpcClientCmd.error:
			{
				uint num = Convert.ToUInt32(strargs[0]);
				Log.Info("FriendRpcClientCmd.error '{0}' ", num);
				BR.GSceneMgr.ShowConfirmMsg((int)num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			}
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void ReviceServerHelpersData(List<string> strargs, List<string> strargs2)
		{
			Friend obj = null;
			helpers = new List<Friend>();
			helpers_log = new Dictionary<string, int>();
			for (int i = 0; i < strargs.Count; i++)
			{
				string json = strargs[i];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					Log.Error("ReviceServerHelpersData deserialize error");
					continue;
				}
				RoleData roleData = new RoleData();
				roleData.SetMobRole(obj.rid, obj.rlv);
				obj.helper = roleData;
				obj.isFriend = false;
				helpers.Add(obj);
			}
			if (strargs2 != null && strargs2.Count > 0 && strargs2[0] != "[]" && !JsonSerializationUtil.DeserializeObject(strargs2[0], ref helpers_log))
			{
				Log.Error("used_helper deserialize error");
			}
		}

		public void ReviceServerFriendsData(List<string> strargs, List<string> strargs2)
		{
			Friend obj = null;
			friends = new List<Friend>();
			applys = new List<Friend>();
			waitings = new List<Friend>();
			friends_log = new Dictionary<string, int>();
			friends_mapping = new Dictionary<string, Friend>();
			friends_applying = new Dictionary<string, int>();
			for (int i = 0; i < strargs.Count; i++)
			{
				string text = strargs2[i];
				string json = strargs[i];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					Log.Error("ReviceServerFriendsData[friend] deserialize error");
					continue;
				}
				RoleData roleData = new RoleData();
				roleData.SetMobRole(obj.rid, obj.rlv);
				obj.helper = roleData;
				switch (text)
				{
				case "friend":
					obj.isFriend = true;
					friends.Add(obj);
					friends_log[obj.uid] = 1;
					friends_mapping[obj.uid] = obj;
					break;
				case "apply":
					applys.Add(obj);
					friends_applying[obj.uid] = 1;
					break;
				case "waiting":
					waitings.Add(obj);
					friends_applying[obj.uid] = 1;
					break;
				}
			}
			Event.Dispatch(1, new FriendEvent());
		}

		public void ReviceServerAccept(List<string> strargs, List<string> strargs2)
		{
			string text = strargs[0];
			if (text == "1")
			{
				Event.Dispatch(5, new FriendEvent());
			}
		}

		public void ReviceServerBlockListData(List<string> strargs, List<string> strargs2)
		{
			Friend obj = null;
			block_list = new List<Friend>();
			block_uids = new Dictionary<string, int>();
			for (int i = 0; i < strargs.Count; i++)
			{
				string json = strargs[i];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					Log.Error("ReviceServerBlockListData deserialize error");
					continue;
				}
				block_list.Add(obj);
				block_uids[obj.uid] = 1;
				Log.Info("block: " + obj.playername + "=>" + obj.alv + "<br/>");
			}
			RefreshChatSys();
		}

		public void QueryFriendByName_Reply(List<string> strargs)
		{
			if (strargs.Count != 1)
			{
				return;
			}
			if (strargs[0] != "NIL")
			{
				Friend obj = null;
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
				{
					Log.Error("QueryFriendByName_Reply deserialize error");
					return;
				}
				RequestServerApplyfriends(obj.uid);
				BR.GSceneMgr.ShowConfirmMsg(133, null, UnitSettingOption.TextFormatParam(obj.playername));
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(139, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		public void QueryPlayer_Reply(List<string> strargs, List<string> strargs2)
		{
			Log.Info("========== QueryPlayer_Reply ===========");
			BR.GCorePanelMgr.LaunchPanel("panel_playerInfo", PanelAnchor.Center, delegate
			{
				PanelPlayerInfo panel = BR.GCorePanelMgr.GetPanel<PanelPlayerInfo>();
				if (strargs.Count == 1)
				{
					if (strargs[0] != "NIL")
					{
						Friend obj = null;
						if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
						{
							Log.Error("QueryPlayer_Reply deserialize error");
							return;
						}
						Log.Info(obj.playername + "=>" + obj.alv + "<br/>");
						panel.ShowPlayerBaseInfo(obj);
					}
					else
					{
						Log.Error("錯誤 查不到此玩家");
					}
				}
				if (strargs2.Count == 1)
				{
					if (strargs2[0] != "NIL")
					{
						ArenaPlayerInfo obj2 = null;
						if (!JsonSerializationUtil.DeserializeObject(strargs2[0], ref obj2))
						{
							Log.Error("ArenaPlayerInfo deserialize error");
							return;
						}
						Log.Info(obj2.uid + "=>" + obj2.playername + "<br/>");
						panel.SetArenaPlayerInfo(obj2);
					}
					else
					{
						panel.SetArenaPlayerInfo(null);
					}
				}
				Log.Info("==============================");
			}, PanelControlOption.ActivePanel);
		}

		public void InviteGuildAsk_Reply(List<string> strargs)
		{
			Log.Info("========== InviteGuildAsk_Reply ===========");
			if (strargs.Count == 3)
			{
				string text = strargs[0];
				string text2 = strargs[1];
				string text3 = strargs[2];
				guild_uid_ask = text2;
				guild_name_ask = text;
				BR.GSceneMgr.ShowConfirmCacelMsg(158, InviteGuildAsk_Confirm, null, UnitSettingOption.TextFormatParam(text3, text));
			}
			Log.Info("==============================");
		}

		private void InviteGuildAsk_Confirm(UnitSettingOption[] param)
		{
			SingletonBase<PlayerGuild>.Instance.RequestServerApplyGuild(guild_uid_ask, guild_name_ask, 1u);
		}

		public void SendSyncCmd()
		{
			RequestServerBlocks();
			RequestServerfriends();
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		public void RequestServerfriends()
		{
			ServerRpc.PlayerFriendServerCmd(273u, null, null);
		}

		public void RequestServerBlocks()
		{
			ServerRpc.PlayerFriendServerCmd(274u, null, null);
		}

		public void RequestServerQueryfriendsByName(string name)
		{
			List<string> list = new List<string>();
			list.Add(name);
			ServerRpc.PlayerFriendServerCmd(342u, null, list);
		}

		public void RequestServerApplyfriends(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(338u, null, list);
		}

		public void RequestServerAcceptfriends(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(339u, null, list);
		}

		public void RequestServerRejectfriends(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(340u, null, list);
		}

		public void RequestServerCancelApplyfriends(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(355u, null, list);
		}

		public void RequestServerRemovefriends(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(341u, null, list);
		}

		public void RequestServerBatchRemovefriends()
		{
			ServerRpc.PlayerFriendServerCmd(343u, null, null);
		}

		public void RequestServerSetBlock(string name)
		{
			List<string> list = new List<string>();
			list.Add(name);
			ServerRpc.PlayerFriendServerCmd(353u, null, list);
		}

		public void RequestServerRemoveBlock(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(354u, null, list);
		}

		public void RequestServerQueryPlayer(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerFriendServerCmd(356u, null, list);
		}

		public void RequestServerInviteGuildAsk(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			BR.GSceneMgr.ShowConfirmMsg(132, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			ServerRpc.PlayerFriendServerCmd(357u, null, list);
		}

		private void EnterDungeon()
		{
		}

		public bool IsFriend(Friend player)
		{
			for (int i = 0; i < friends.Count; i++)
			{
				if (friends[i].uid == player.uid)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsApply(Friend player)
		{
			for (int i = 0; i < applys.Count; i++)
			{
				if (applys[i].uid == player.uid)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsWait(Friend player)
		{
			for (int i = 0; i < waitings.Count; i++)
			{
				if (waitings[i].uid == player.uid)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsBlackList(Friend player)
		{
			for (int i = 0; i < block_list.Count; i++)
			{
				if (block_list[i].uid == player.uid)
				{
					return true;
				}
			}
			return false;
		}

		private EventWaiter<FriendEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<FriendEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<FriendEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerFriend>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(3);
			eventWaiter.OnInterrupted = delegate(FriendEvent evt)
			{
				FriendRpcErrorEventArgs friendRpcErrorEventArgs = (FriendRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(friendRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private FriendException RpcErrorToException(FriendRpcErrno errno)
		{
			if (errno == FriendRpcErrno.CooldownNotOver)
			{
				return new FriendException(16);
			}
			return new FriendException(17, errno);
		}

		private void Awake()
		{
			Event = new EventDispatcher<FriendEvent>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
		}

		private void OnGMCmd(GmEvent evt)
		{
			if ((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "ibo")
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
				if (serverGmCmdSendEventArgs.Inputs.Count == 0)
				{
					Log.Info("**********PlayerFriend.OnGMCmd no Args********");
				}
			}
		}

		public int CalFriendshipPoint(Friend FriendInfo)
		{
			if (helpers_log.ContainsKey(FriendInfo.uid))
			{
				return 0;
			}
			if (FriendInfo.uid == "sys")
			{
				return 0;
			}
			int result = 10;
			if (FriendInfo.isFriend)
			{
				result = ((FriendInfo.blv < 14) ? 20 : ((FriendInfo.blv < 18) ? 30 : ((FriendInfo.blv >= 20) ? 50 : 40)));
			}
			return result;
		}

		public bool CheckFriendship()
		{
			bool result = false;
			if (currentHelper != null && !(currentHelper.uid == "sys") && !currentHelper.isFriend && !friends_applying.ContainsKey(currentHelper.uid))
			{
				result = true;
			}
			return result;
		}

		private void RefreshChatSys()
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel != null)
			{
				panel.CB_RefreshChatSys();
			}
		}
	}
}
