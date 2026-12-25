using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.ChatRoom;
using Game.Player.Common;
using Game.Player.General;
using Game.Player.Gm;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Guild
{
	public sealed class PlayerGuild : PlayerBase<PlayerGuild>
	{
		public bool LogSwitch;

		public GuildStatus gStatus;

		public string ApplyGuildUID = string.Empty;

		public GuildInfo MyGuild;

		public List<GuildSimpleInfo> SearchGuilds;

		private uint donateCount = 3u;

		private DataSegment<Dictionary<string, GuildMember>> _syncDataSegment;

		private bool _waitForApplyInfo;

		private bool _applyChecked;

		public uint DonateCount => donateCount;

		public bool IsLeader => MyGuild.OwnerUID.Equals(SingletonBase<PlayerGeneral>.Instance.Uid);

		public GuildRank SelfGuildRank
		{
			get
			{
				if (!SingletonBase<PlayerGuild>.Instance.HaveGuild())
				{
					return GuildRank.None;
				}
				if (MyGuild.Members.ContainsKey(SingletonBase<PlayerGeneral>.Instance.Uid))
				{
					return MyGuild.Members[SingletonBase<PlayerGeneral>.Instance.Uid].Rank;
				}
				return GuildRank.None;
			}
		}

		public bool ApplyChecked
		{
			get
			{
				return _applyChecked;
			}
			set
			{
				_applyChecked = value;
				Event.Dispatch(4, new GuildEvent());
			}
		}

		public EventDispatcher<GuildEvent> Event { get; private set; }

		private void SetGuildStatus(GuildStatus status)
		{
			if (status != gStatus)
			{
				gStatus = status;
				GuildStatusModify();
			}
		}

		private void GuildStatusModify()
		{
			SingletonBase<PlayerChatRoom>.Instance.ClearChannelMsgInfoList("guild");
			SingletonBase<PlayerChatRoom>.Instance.RefreshChatroom(1, "guild");
		}

		private void Awake()
		{
			Event = new EventDispatcher<GuildEvent>();
			SearchGuilds = new List<GuildSimpleInfo>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
			gStatus = GuildStatus.none;
		}

		private void OnGMCmd(GmEvent evt)
		{
			if ((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "guild")
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
				if (serverGmCmdSendEventArgs.Inputs.Count == 0)
				{
					GuildInfo("**********PlayerGuild.OnGMCmd no Args********");
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "log")
				{
					LogSwitch = !LogSwitch;
					Log.Info("LogSwitch = {0}", LogSwitch.ToString());
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "create")
				{
					RequestServerCreateGuild(serverGmCmdSendEventArgs.Inputs[1], serverGmCmdSendEventArgs.Inputs[2], uint.Parse(serverGmCmdSendEventArgs.Inputs[3]), serverGmCmdSendEventArgs.Inputs[4]);
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "quit")
				{
					RequestServerQuitGuild();
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "apply")
				{
					RequestServerApplyGuild(serverGmCmdSendEventArgs.Inputs[1], serverGmCmdSendEventArgs.Inputs[2], uint.Parse(serverGmCmdSendEventArgs.Inputs[3]));
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "check")
				{
					RequestServerCheck(uint.Parse(serverGmCmdSendEventArgs.Inputs[1]), serverGmCmdSendEventArgs.Inputs[2]);
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "memberlist")
				{
					RequestMemberList();
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "applylist")
				{
					RequestApplyList();
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "donate")
				{
					RequestServerDonate(new List<uint>
					{
						uint.Parse(serverGmCmdSendEventArgs.Inputs[1]),
						uint.Parse(serverGmCmdSendEventArgs.Inputs[2]),
						uint.Parse(serverGmCmdSendEventArgs.Inputs[3]),
						uint.Parse(serverGmCmdSendEventArgs.Inputs[4]),
						uint.Parse(serverGmCmdSendEventArgs.Inputs[5]),
						uint.Parse(serverGmCmdSendEventArgs.Inputs[6])
					});
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "rank")
				{
					RequestServerSetRank(uint.Parse(serverGmCmdSendEventArgs.Inputs[1]), serverGmCmdSendEventArgs.Inputs[2]);
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "set")
				{
					RequestServerBuildSet(uint.Parse(serverGmCmdSendEventArgs.Inputs[1]), uint.Parse(serverGmCmdSendEventArgs.Inputs[2]));
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "kick")
				{
					RequestKick(serverGmCmdSendEventArgs.Inputs[1]);
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "search")
				{
					RequestSearch(string.Empty, uint.Parse(serverGmCmdSendEventArgs.Inputs[1]));
				}
				else if (serverGmCmdSendEventArgs.Inputs[0] == "design")
				{
					GuildInfo(RTDesignUtil.GuildForm.GetRow(int.Parse(serverGmCmdSendEventArgs.Inputs[1])).needXP.ToString());
				}
			}
		}

		private void GuildInfo(string fmt, params object[] args)
		{
			if (LogSwitch)
			{
				Log.Info(fmt, args);
			}
		}

		private void _deserializeGuildData(string jData)
		{
			if (!JsonSerializationUtil.DeserializeObject(jData, ref MyGuild))
			{
				return;
			}
			using (Dictionary<int, GuildBuild>.Enumerator enumerator = MyGuild.builds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!RTDesignUtil.GuildForm.BuildMap.ContainsKey(enumerator.Current.Key))
					{
						BR.GSceneMgr.ShowConfirmMsg(600, null, UnitSettingOption.TextFormatParam(enumerator.Current.Key.ToString()));
					}
				}
			}
			BuildType[] array = new BuildType[3]
			{
				BuildType.Weapon,
				BuildType.Armor,
				BuildType.Quartz
			};
			for (int i = 0; i < array.Length; i++)
			{
				Dictionary<int, GuildBuild> buildsByType = GetBuildsByType(array[i]);
				using (Dictionary<int, GuildBuild>.Enumerator enumerator2 = buildsByType.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (!RTDesignUtil.GuildBuildEquipForm.BuildEquipMap.ContainsKey(enumerator2.Current.Key))
						{
							BR.GSceneMgr.ShowConfirmMsg(600, null, UnitSettingOption.TextFormatParam(enumerator2.Current.Key.ToString()));
						}
					}
				}
			}
			using (Dictionary<int, GuildLogInfo>.Enumerator enumerator3 = MyGuild.boards.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					MyGuild.listLog.Add(enumerator3.Current.Value);
				}
			}
			MyGuild.listLog.Sort(new SortBoard());
			GuildInfo("Guild LV({0}, xp({1}))", MyGuild.builds[1].level, MyGuild.builds[1].xp);
			GuildInfo("====== data ==== {0}", jData);
		}

		private void _deserializeSearchGuildData(string jData)
		{
			GuildSimpleInfo guildSimpleInfo = null;
			if (gStatus == GuildStatus.apply)
			{
				for (int i = 0; i < SearchGuilds.Count; i++)
				{
					if (SearchGuilds[i].UID == ApplyGuildUID)
					{
						guildSimpleInfo = SearchGuilds[i];
						break;
					}
				}
			}
			SearchGuilds.Clear();
			if (!JsonSerializationUtil.DeserializeObject(jData, ref SearchGuilds))
			{
				return;
			}
			int min = 1;
			if (guildSimpleInfo != null)
			{
				SearchGuilds.Insert(0, guildSimpleInfo);
				min = 2;
			}
			int num = 0;
			while (SearchGuilds.Count > GuildLimit.SearchCount)
			{
				num = UnityEngine.Random.Range(min, SearchGuilds.Count);
				SearchGuilds.RemoveAt(num);
			}
			if (gStatus != GuildStatus.apply)
			{
				return;
			}
			for (int j = 1; j < SearchGuilds.Count; j++)
			{
				if (SearchGuilds[j].UID == ApplyGuildUID)
				{
					SearchGuilds.RemoveAt(j);
					break;
				}
			}
			GuildInfo("====== myApply name({0}) ======", SearchGuilds[0].Name);
		}

		private void fillMember(string str)
		{
			Dictionary<string, GuildMember2> obj = new Dictionary<string, GuildMember2>();
			if (!JsonSerializationUtil.DeserializeObject(str, ref obj))
			{
				return;
			}
			using (Dictionary<string, GuildMember2>.Enumerator enumerator = obj.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (MyGuild.Members.ContainsKey(enumerator.Current.Key))
					{
						MyGuild.Members[enumerator.Current.Key].Rank = (GuildRank)enumerator.Current.Value.nRank;
						MyGuild.Members[enumerator.Current.Key].Contribution = enumerator.Current.Value.nContribution;
						MyGuild.Members[enumerator.Current.Key].ChallengePoint = enumerator.Current.Value.nChallengePoint;
						MyGuild.Members[enumerator.Current.Key].OnlineTime = enumerator.Current.Value.nOnlineTime;
					}
				}
			}
		}

		private void fillApply(string str)
		{
			Dictionary<string, int> obj = new Dictionary<string, int>();
			if (!JsonSerializationUtil.DeserializeObject(str, ref obj))
			{
				return;
			}
			using (Dictionary<string, int>.Enumerator enumerator = obj.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (MyGuild.Applys.ContainsKey(enumerator.Current.Key))
					{
						MyGuild.Applys[enumerator.Current.Key].Rank = GuildRank.None;
						MyGuild.Applys[enumerator.Current.Key].Contribution = 0;
						MyGuild.Applys[enumerator.Current.Key].ChallengePoint = 0;
						MyGuild.Applys[enumerator.Current.Key].OnlineTime = enumerator.Current.Value;
					}
				}
			}
		}

		public bool HaveGuild()
		{
			return gStatus == GuildStatus.member;
		}

		public Dictionary<int, GuildBuild> GetBuildsByType(BuildType type)
		{
			switch (type)
			{
			case BuildType.Weapon:
				return MyGuild.buildsWeapon;
			case BuildType.Armor:
				return MyGuild.buildsArmor;
			case BuildType.Quartz:
				return MyGuild.buildsQuartz;
			default:
				return MyGuild.builds;
			}
		}

		public string GetMemberRankLabel(int rank)
		{
			return MyGuild.rankLabel[rank];
		}

		private void _check_build_open(uint lv)
		{
			using (Dictionary<int, GuildBuild>.Enumerator enumerator = MyGuild.builds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.level == 0 && RTDesignUtil.GuildForm.BuildMap.ContainsKey(enumerator.Current.Key) && lv >= RTDesignUtil.GuildForm.BuildMap[enumerator.Current.Key][1].lockLV)
					{
						MyGuild.builds[enumerator.Current.Key].level = 1u;
					}
				}
			}
			BuildType[] array = new BuildType[3]
			{
				BuildType.Weapon,
				BuildType.Armor,
				BuildType.Quartz
			};
			for (int i = 0; i < array.Length; i++)
			{
				Dictionary<int, GuildBuild> buildsByType = GetBuildsByType(array[i]);
				using (Dictionary<int, GuildBuild>.Enumerator enumerator2 = buildsByType.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.Value.level == 0 && RTDesignUtil.GuildBuildEquipForm.BuildEquipMap.ContainsKey(enumerator2.Current.Key) && lv >= RTDesignUtil.GuildBuildEquipForm.BuildEquipMap[enumerator2.Current.Key][1].lockLV)
						{
							buildsByType[enumerator2.Current.Key].level = 1u;
						}
					}
				}
			}
		}

		private void RefreshGuild(PanelRefresh order = PanelRefresh.GUILD_NONE)
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
			panel.Init();
			PanelGuild panel2 = BR.GCorePanelMgr.GetPanel<PanelGuild>("panel_guild");
			if (panel2 != null && panel2.isActiveAndEnabled)
			{
				switch (order)
				{
				case PanelRefresh.GUILD_SEARCH:
					panel2.RefreshSearch();
					break;
				case PanelRefresh.GUILD_CREATE:
					panel2.Init();
					break;
				case PanelRefresh.GUILD_DISBAND:
					panel2.Init();
					break;
				case PanelRefresh.GUILD_EDIT:
					panel2.RefreshEdit();
					break;
				case PanelRefresh.GUILD_SETTING:
					panel2.RefreshFactory();
					break;
				case PanelRefresh.GUILD_JOIN:
					panel2.RefreshJoin();
					break;
				case PanelRefresh.GUILD_UPGRADE:
					panel2.RefreshUpgrade();
					break;
				case PanelRefresh.GUILD_MEMBER:
					break;
				}
			}
		}

		private void Cb_GuildIsFull(UnitSettingOption[] args)
		{
			RefreshGuild(PanelRefresh.GUILD_CREATE);
		}

		private int GetUnixTimestamp()
		{
			return (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}

		private void receivedSync(List<uint> intargs, List<string> strargs)
		{
			GuildInfo("====== PlayerGuild:sync ==== ");
			GuildStatus guildStatus = (GuildStatus)intargs[0];
			switch (guildStatus)
			{
			case GuildStatus.apply:
			{
				GuildSimpleInfo obj = null;
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
				{
					return;
				}
				SearchGuilds.Add(obj);
				ApplyGuildUID = obj.UID;
				break;
			}
			case GuildStatus.member:
			{
				_deserializeGuildData(strargs[0]);
				for (int i = 1; i < intargs.Count - 1; i++)
				{
					if (MyGuild.builds.ContainsKey((int)intargs[i]))
					{
						MyGuild.builds[(int)intargs[i]].active = true;
					}
				}
				donateCount = intargs[intargs.Count - 1];
				ApplyGuildUID = string.Empty;
				break;
			}
			default:
				ApplyGuildUID = string.Empty;
				break;
			}
			SetGuildStatus(guildStatus);
			Event.Dispatch(1, new GuildEvent());
		}

		private void receivedApply(List<uint> intargs, List<string> strargs)
		{
			GuildInfo("====== PlayerGuild:apply ====");
			uint num = intargs[0];
			if (num == 1)
			{
				ApplyGuildUID = strargs[0];
				SetGuildStatus(GuildStatus.apply);
				RefreshGuild(PanelRefresh.GUILD_JOIN);
				BR.GSceneMgr.ShowConfirmMsg(2001264, null, UnitSettingOption.TextFormatParam(strargs[1]));
			}
			else
			{
				ApplyGuildUID = string.Empty;
				SetGuildStatus(GuildStatus.none);
				RefreshGuild(PanelRefresh.GUILD_JOIN);
				BR.GSceneMgr.ShowConfirmMsg(2001265, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>();
			panel.Init();
		}

		private void receivedCheckTarget(List<uint> intargs, List<string> strargs)
		{
			GuildInfo("====== PlayerGuild:check_target({0}) ====", intargs[0]);
			ApplyGuildUID = string.Empty;
			if (intargs[0] == 1)
			{
				_deserializeGuildData(strargs[0]);
				donateCount = intargs[1];
				SearchGuilds.Clear();
				SetGuildStatus(GuildStatus.member);
			}
			else
			{
				SetGuildStatus(GuildStatus.none);
			}
			RefreshGuild(PanelRefresh.GUILD_CREATE);
		}

		private void receivedMembers(List<uint> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<Dictionary<string, GuildMember>>();
			}
			_syncDataSegment.Recover(segment);
			if (!_syncDataSegment.IsRecovered)
			{
				return;
			}
			string text = strargs[1];
			if (strargs.Count > 0)
			{
				GuildInfo("====== PlayerGuild:members1({0}) ====", text);
			}
			else
			{
				GuildInfo("====== PlayerGuild:members(null) ====");
			}
			uint num = intargs[0];
			uint applysUpdateTime = intargs[1];
			if (num == 1)
			{
				MyGuild.Members.Clear();
				MyGuild.Members = _syncDataSegment.Data;
				fillMember(text);
			}
			else
			{
				MyGuild.ApplysUpdateTime = applysUpdateTime;
				MyGuild.Applys.Clear();
				if (text != "[]")
				{
					MyGuild.Applys = _syncDataSegment.Data;
					fillApply(text);
				}
			}
			Event.Dispatch(3, new GuildEvent());
			if (_waitForApplyInfo)
			{
				_waitForApplyInfo = false;
				Event.Dispatch(4, new GuildEvent());
			}
			_syncDataSegment = null;
		}

		private void receivedMemberModify(List<uint> intargs, List<string> strargs)
		{
			uint num = intargs[0];
			if (SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				switch (num)
				{
				case 1u:
					MyGuild.MemberCount = (int)intargs[1];
					break;
				case 2u:
					MyGuild.ApplysUpdateTime = 0u;
					break;
				default:
					MyGuild.ApplysUpdateTime = 0u;
					MyGuild.MemberCount = (int)intargs[1];
					break;
				}
				Event.Dispatch(3, new GuildEvent());
			}
		}

		private void receivedEdit(List<uint> intargs, List<string> strargs)
		{
			GuildInfo("====== ChatRoomCmd edit =====");
			if (SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				if (intargs[0] == EditType.OWNER)
				{
					MyGuild.OwnerUID = strargs[0];
					MyGuild.OwnerName = strargs[1];
					MyGuild.OwnerPType = (int)intargs[1];
					MyGuild.OwnerPID = strargs[2];
				}
				else if (intargs[0] == EditType.AD)
				{
					MyGuild.ADText = strargs[0];
					MyGuild.QQ = strargs[1];
				}
				else if (intargs[0] == EditType.COMMENT)
				{
					MyGuild.EditTime = (int)intargs[1];
					MyGuild.Comment = strargs[0];
				}
				RefreshGuild(PanelRefresh.GUILD_EDIT);
			}
		}

		private void receivedDonate(List<uint> intargs, List<string> strargs)
		{
			if (!SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				return;
			}
			BuildType type = (BuildType)intargs[0];
			int num = (int)intargs[1];
			uint num2 = intargs[2];
			uint num3 = intargs[3];
			GuildInfo("====== PlayerGuild donate key={0}, lv={1}, xp={2}", num, num2, num3);
			if (num2 > MyGuild.builds[num].level)
			{
				if (num == 1)
				{
					_check_build_open(num2);
					string msg = string.Format(CommonUtil.GetText(623), intargs[4].ToString(), num2.ToString());
					SingletonBase<PlayerChatRoom>.Instance.AnnounceGuild(msg);
				}
				else
				{
					string msg2 = string.Format(CommonUtil.GetText(624), intargs[4].ToString(), num2.ToString());
					SingletonBase<PlayerChatRoom>.Instance.AnnounceGuild(msg2);
				}
			}
			Dictionary<int, GuildBuild> buildsByType = GetBuildsByType(type);
			if (strargs.Count > 0 && strargs[0] == SingletonBase<PlayerGeneral>.Instance.Uid)
			{
				if (intargs.Count >= 6)
				{
					donateCount = intargs[5];
				}
				if (buildsByType[num].level == num2)
				{
					if (num == 1)
					{
						BR.GSceneMgr.ShowConfirmMsg(621, null, UnitSettingOption.TextFormatParam(intargs[4].ToString()));
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(622, null, UnitSettingOption.TextFormatParam(intargs[4].ToString()));
					}
				}
				else if (num == 1)
				{
					BR.GSceneMgr.ShowConfirmMsg(623, null, UnitSettingOption.TextFormatParam(intargs[4].ToString(), num2.ToString()));
				}
				else
				{
					BR.GSceneMgr.ShowConfirmMsg(624, null, UnitSettingOption.TextFormatParam(intargs[4].ToString(), num2.ToString()));
				}
			}
			buildsByType[num].level = num2;
			buildsByType[num].xp = num3;
			RefreshGuild(PanelRefresh.GUILD_UPGRADE);
		}

		public void OnClientCmdReceived(GuildRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case GuildRpcClientCmd.sync:
				receivedSync(intargs, strargs);
				break;
			case GuildRpcClientCmd.create:
				GuildInfo("====== PlayerGuild:create ====");
				_deserializeGuildData(strargs[0]);
				donateCount = intargs[0];
				SetGuildStatus(GuildStatus.member);
				RefreshGuild(PanelRefresh.GUILD_CREATE);
				break;
			case GuildRpcClientCmd.disband:
				GuildInfo("====== PlayerGuild:disband({0}) ====", strargs[0]);
				MyGuild = null;
				SetGuildStatus(GuildStatus.none);
				RefreshGuild(PanelRefresh.GUILD_CREATE);
				break;
			case GuildRpcClientCmd.apply:
				receivedApply(intargs, strargs);
				break;
			case GuildRpcClientCmd.check:
				GuildInfo("====== PlayerGuild:check({0}) ====", strargs[0]);
				if (MyGuild.Applys.ContainsKey(strargs[0]))
				{
					MyGuild.Applys.Remove(strargs[0]);
					Event.Dispatch(3, new GuildEvent());
				}
				break;
			case GuildRpcClientCmd.check_target:
				receivedCheckTarget(intargs, strargs);
				break;
			case GuildRpcClientCmd.quit:
				GuildInfo("====== PlayerGuild:quit ====");
				MyGuild = null;
				SetGuildStatus(GuildStatus.none);
				RefreshGuild(PanelRefresh.GUILD_CREATE);
				break;
			case GuildRpcClientCmd.kick:
				GuildInfo("====== PlayerGuild:kick({0}) ====", strargs[0]);
				if (MyGuild.Members.ContainsKey(strargs[0]))
				{
					MyGuild.Members.Remove(strargs[0]);
				}
				Event.Dispatch(1, new GuildEvent());
				break;
			case GuildRpcClientCmd.kick_target:
				GuildInfo("====== PlayerGuild:kick_target ====");
				MyGuild = null;
				SetGuildStatus(GuildStatus.none);
				RefreshGuild(PanelRefresh.GUILD_CREATE);
				break;
			case GuildRpcClientCmd.members:
				receivedMembers(intargs, strargs);
				break;
			case GuildRpcClientCmd.member_modify:
				receivedMemberModify(intargs, strargs);
				break;
			case GuildRpcClientCmd.simple_modify:
			{
				GuildInfo("====== GuildRpcClientCmd simple_modify =====");
				GuildSimpleInfo obj = null;
				if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj) && SearchGuilds.Count > 0 && gStatus == GuildStatus.apply)
				{
					SearchGuilds[0] = obj;
				}
				break;
			}
			case GuildRpcClientCmd.search:
				GuildInfo("====== GuildRpcClientCmd search =====");
				_deserializeSearchGuildData(strargs[0]);
				RefreshGuild(PanelRefresh.GUILD_SEARCH);
				break;
			case GuildRpcClientCmd.edit:
				receivedEdit(intargs, strargs);
				break;
			case GuildRpcClientCmd.set_rank:
			{
				GuildInfo("====== PlayerGuild set_rank =====");
				GuildRank guildRank = (GuildRank)intargs[0];
				if (MyGuild.Members.ContainsKey(strargs[0]))
				{
					MyGuild.Members[strargs[0]].Rank = guildRank;
				}
				if (guildRank == GuildRank.President)
				{
					MyGuild.Members[SingletonBase<PlayerGeneral>.Instance.Uid].Rank = GuildRank.VicePresident;
				}
				break;
			}
			case GuildRpcClientCmd.set_rank_label:
			{
				GuildInfo("====== PlayerGuild set_rank_label =====");
				for (int i = 0; i < strargs.Count; i++)
				{
					MyGuild.rankLabel[i + 1] = strargs[i];
				}
				if (MyGuild.Members[SingletonBase<PlayerGeneral>.Instance.Uid].Rank == GuildRank.President)
				{
					BR.GSceneMgr.ShowConfirmMsg(18, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				break;
			}
			case GuildRpcClientCmd.donate:
				receivedDonate(intargs, strargs);
				break;
			case GuildRpcClientCmd.log:
				GuildInfo("====== PlayerGuild chat_target ===== {0}", strargs[0]);
				if (SingletonBase<PlayerGuild>.Instance.HaveGuild())
				{
					GuildLogInfo obj2 = null;
					if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj2))
					{
						GuildInfo(obj2.eventLog);
						MyGuild.listLog.Add(obj2);
					}
				}
				break;
			case GuildRpcClientCmd.build_set:
				if (intargs.Count == 2)
				{
					GuildInfo("====== PlayerGuild build_set ===== set key({0}) lv({1})", intargs[0], intargs[1]);
				}
				else
				{
					GuildInfo("====== PlayerGuild build_set ===== cancel key({0})", intargs[0]);
				}
				if (SingletonBase<PlayerGuild>.Instance.HaveGuild())
				{
					if (MyGuild.builds.ContainsKey((int)intargs[0]))
					{
						MyGuild.builds[(int)intargs[0]].active = intargs.Count == 2;
					}
					RefreshGuild(PanelRefresh.GUILD_SETTING);
				}
				break;
			case GuildRpcClientCmd.error:
				switch ((GuildRpcErrno)intargs[0])
				{
				case GuildRpcErrno.used_name:
					BR.GSceneMgr.ShowConfirmMsg(601, null, UnitSettingOption.TextFormatParam(strargs[0]));
					break;
				case GuildRpcErrno.join_cd:
				{
					uint num = intargs[1] / 3600;
					uint num2 = (intargs[1] % 3600 + 59) / 60;
					if (num == 0)
					{
						BR.GSceneMgr.ShowConfirmMsg(599, null, UnitSettingOption.TextFormatParam(num2.ToString()));
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(602, null, UnitSettingOption.TextFormatParam(num.ToString(), num2.ToString()));
					}
					break;
				}
				case GuildRpcErrno.member_full:
					BR.GSceneMgr.ShowConfirmMsg(603, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.apply_full:
					BR.GSceneMgr.ShowConfirmMsg(604, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.cost_fail:
					BR.GSceneMgr.ShowConfirmMsg(606, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.name_len:
					BR.GSceneMgr.ShowConfirmMsg(607, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.name_valid:
					BR.GSceneMgr.ShowConfirmMsg(608, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.guild_nil:
					BR.GSceneMgr.ShowConfirmMsg(605, (Action<UnitSettingOption[]>)Cb_GuildIsFull, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.str2long:
					BR.GSceneMgr.ShowConfirmMsg(610, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.donate_fail:
					BR.GSceneMgr.ShowConfirmMsg(606, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case GuildRpcErrno.cooldown_not_over:
					BR.GSceneMgr.ShowConfirmMsg(7101, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				default:
					BR.GSceneMgr.ShowConfirmMsg(600, null, UnitSettingOption.TextFormatParam(intargs[0].ToString()));
					break;
				}
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void RequestServerCreateGuild(string name, string ad, uint area, string qq)
		{
			if (gStatus == GuildStatus.none)
			{
				ServerRpc.PlayerGuildServerCmd(273u, new List<uint> { area }, new List<string> { name, ad, qq });
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(609, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		public void RequestServerQuitGuild()
		{
			ServerRpc.PlayerGuildServerCmd(278u, null, null);
			BR.GCorePanelMgr.RemovePanel("panel_guild");
			BR.GPanelMgr.RemoveAllReturnEvent();
		}

		public void RequestServerApplyGuild(string uid, string name, uint apply = 1)
		{
			ServerRpc.PlayerGuildServerCmd(274u, new List<uint> { apply }, new List<string> { uid, name });
		}

		public void RequestServerCheck(uint agree, string uid)
		{
			ServerRpc.PlayerGuildServerCmd(276u, new List<uint> { agree }, new List<string> { uid });
		}

		public void RequestKick(string uid)
		{
			ServerRpc.PlayerGuildServerCmd(277u, null, new List<string> { uid });
		}

		public void RequestMemberList()
		{
			ServerRpc.PlayerGuildServerCmd(306u, null, null);
		}

		public void RequestApplyList()
		{
			_waitForApplyInfo = true;
			ServerRpc.PlayerGuildServerCmd(307u, null, null);
		}

		public void RequestSearch(string name, uint area = 0)
		{
			ServerRpc.PlayerGuildServerCmd(304u, new List<uint> { area }, new List<string> { name });
		}

		public void RequestServerEditOuter(uint type, string text, string qq)
		{
			ServerRpc.PlayerGuildServerCmd(308u, new List<uint> { type }, new List<string> { text, qq });
		}

		public void RequestServerEditInter(uint type, string comment)
		{
			ServerRpc.PlayerGuildServerCmd(308u, new List<uint> { type }, new List<string> { comment });
		}

		public void RequestServerSetRank(uint rank, string uid)
		{
			ServerRpc.PlayerGuildServerCmd(280u, new List<uint> { rank }, new List<string> { uid });
		}

		public void RequestServerSetRankLabel(List<string> strargs)
		{
			ServerRpc.PlayerGuildServerCmd(291u, null, strargs);
		}

		public void RequestServerDonate(List<uint> intargs)
		{
			ServerRpc.PlayerGuildServerCmd(281u, intargs, null);
		}

		public void RequestServerBuildSet(uint key, uint open)
		{
			ServerRpc.PlayerGuildServerCmd(288u, new List<uint> { key, open }, null);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			ServerRpc.PlayerGuildServerCmd(272u, null, null);
			return WaitRpcEvents(timeout, 1);
		}

		private EventWaiter<GuildEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<GuildEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<GuildEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerGuild>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(GuildEvent evt)
			{
				GuildRpcErrorEventArgs guildRpcErrorEventArgs = (GuildRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(guildRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private GuildException RpcErrorToException(GuildRpcErrno errno)
		{
			if (errno == GuildRpcErrno.cooldown_not_over)
			{
				return new GuildException(16);
			}
			return new GuildException(17, errno);
		}
	}
}
