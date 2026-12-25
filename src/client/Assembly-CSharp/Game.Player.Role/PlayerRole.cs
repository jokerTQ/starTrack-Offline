#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Battle.Res;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Conquering;
using Game.Player.Currency;
using Game.Player.Gm;
using Game.Player.Level;
using Game.Player.Session;
using Game.Player.StarPlate;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Role
{
	public sealed class PlayerRole : PlayerBase<PlayerRole>
	{
		private sealed class RoleEventWaiter : AsyncOpBase
		{
			private EventDispatcher<RoleEvent> _event;

			public RoleEventWaiter(ulong id, float timeout)
				: base(id, timeout)
			{
			}

			protected override void OnExecute(params object[] args)
			{
				_event = (EventDispatcher<RoleEvent>)args[0];
				AddEventListeners();
			}

			private void AddEventListeners()
			{
				_event.AddNotExistListener(1, OnEventReceived);
			}

			private void OnEventReceived(RoleEvent evt)
			{
				_event.RemoveExistListener(1, OnEventReceived);
				Done();
			}
		}

		private Dictionary<int, RoleData> _roles;

		private DataSegment<RoleSyncData> _syncDataSegment;

		private Dictionary<int, Craft> _craftGroups;

		private List<Team> _team;

		private int _additionalNumber;

		private int _maxNumber;

		private List<int> _charsRecords;

		private List<List<int>> _deployment;

		public Action showPlayerIconsAction;

		public bool CharInfoShowSupAddValue;

		private EventDispatcher<RoleEvent> _event;

		public static int CanShareTime;

		public static int SharableTimeLimit = 30;

		public int MaxNumber => _additionalNumber + _maxNumber;

		public int MaxCapacity => _additionalNumber + 300;

		public Dictionary<int, RoleData> RolePool => _roles;

		public int TeamSelect { get; set; }

		public EventDispatcher<RoleEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<RoleEvent>();
				}
				return _event;
			}
		}

		public static int CurrentTime()
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return (int)(DateTime.UtcNow - dateTime).TotalSeconds;
		}

		private void Awake()
		{
			_roles = new Dictionary<int, RoleData>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void OnGMCmd(GmEvent evt)
		{
			if (!((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "role"))
			{
				return;
			}
			ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
			if (serverGmCmdSendEventArgs.Inputs.Count == 0)
			{
				using (Dictionary<int, RoleData>.Enumerator enumerator = _roles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Log.Debug($"Role: PID = {enumerator.Current.Key}, ID = {enumerator.Current.Value.id}, UID = {enumerator.Current.Value.uid}");
					}
					return;
				}
			}
			int result;
			if (serverGmCmdSendEventArgs.Inputs[0] == "mob")
			{
				if (serverGmCmdSendEventArgs.Inputs.Count != 3)
				{
					Log.Warn("Wrong format.");
					return;
				}
				int id = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[1]);
				int lv = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[2]);
				RoleData mobClone = GetMobClone(id, lv);
				mobClone.PrintRoleInfo();
			}
			else if (int.TryParse(serverGmCmdSendEventArgs.Inputs[0], out result) && _roles.ContainsKey(result))
			{
				_roles[Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[0])].PrintRoleInfo();
			}
		}

		public void OnClientCmdReceived(RoleRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case RoleRpcClientCmd.SyncData:
				HandleServerSyncData(strargs);
				break;
			case RoleRpcClientCmd.SyncRole:
			case RoleRpcClientCmd.LvChange:
				HandleServerSyncRole(intargs, strargs, cmd);
				break;
			case RoleRpcClientCmd.RemoveRole:
				HandleServerRemovedData(strargs);
				break;
			case RoleRpcClientCmd.EditTeam:
				HandleServerEditTeam(intargs, strargs);
				break;
			case RoleRpcClientCmd.OnOffShip:
				HandleServerOnOffShip();
				break;
			case RoleRpcClientCmd.ChangeBehavior:
				HandleServerChangeBehavior(intargs, strargs);
				break;
			case RoleRpcClientCmd.SyncCraft:
				HandleServerSyncCraft(strargs);
				break;
			case RoleRpcClientCmd.TrainRole:
				HandleServerTrainRole(intargs);
				break;
			case RoleRpcClientCmd.AdvanceRole:
				HandleServerAdvanceRole(intargs);
				break;
			case RoleRpcClientCmd.SelectTeam:
				HandleServerSelectTeam(intargs);
				break;
			case RoleRpcClientCmd.SetLocked:
				HandleServerSetLocked(strargs);
				break;
			case RoleRpcClientCmd.Expand:
				HandleServerExpand(intargs);
				break;
			case RoleRpcClientCmd.Disband:
				HandleServerDisband(intargs);
				break;
			case RoleRpcClientCmd.TeamDeployment:
				HandleServerTeamDeployment(intargs);
				break;
			case RoleRpcClientCmd.UpgradeRelation:
				HandleRelationLevel(intargs, strargs);
				break;
			case RoleRpcClientCmd.ModifyKizunaMember:
				HandleModifyKizunaMembers(intargs, strargs);
				break;
			case RoleRpcClientCmd.AdditionalNumber:
				HandleAdditionalNumber(intargs);
				break;
			case RoleRpcClientCmd.AvatarChanging:
				HandleAvatarChanging(intargs, strargs);
				break;
			case RoleRpcClientCmd.get_records_reply:
				HandleRecords(intargs, strargs);
				break;
			case RoleRpcClientCmd.PowerUpInherit:
				HandlePowerUpInherit(intargs, strargs);
				break;
			case RoleRpcClientCmd.ReturnRole:
				HandleReturnRole(intargs, strargs);
				break;
			case RoleRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown cmd '{0}' received", cmd);
				break;
			}
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			RoleRpcClickFlag.TrainRole = false;
			RoleRpcClickFlag.EditTeam = false;
			RoleRpcClickFlag.OnOffShip = false;
			RoleRpcClickFlag.TrainRole = false;
			RoleRpcClickFlag.AdvanceRole = false;
			RoleRpcClickFlag.Expand = false;
			RoleRpcClickFlag.Disband = false;
			RoleRpcClickFlag.TeamDeployment = false;
			RoleRpcClickFlag.UpgradeRelation = false;
			RoleRpcClickFlag.ModifyKizunaMember = false;
			RoleRpcClickFlag.RemoveKizunaMemberRelation = false;
			RoleRpcClickFlag.AvatarChanging = false;
		}

		public void RequestServerSyncData()
		{
			List<uint> list = new List<uint>();
			list.Add(1u);
			List<uint> p = list;
			ServerRpc.PlayerRoleServerCmd(257u, p, null);
		}

		public AsyncOpBase RequestServerSyncData(float timeout)
		{
			RequestServerSyncData();
			return BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<RoleEventWaiter>(timeout, new object[2] { Event, 1 });
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			RoleRpcErrno errno = (RoleRpcErrno)intargs[0];
			RoleRpcErrorEventArgs roleRpcErrorEventArgs = new RoleRpcErrorEventArgs();
			roleRpcErrorEventArgs.Errno = errno;
			RoleRpcErrorEventArgs eventArgs = roleRpcErrorEventArgs;
			Event.Dispatch(65535, new RoleEvent(eventArgs));
		}

		private void ClearRoleSyncData()
		{
			if (_craftGroups != null && _craftGroups.Count > 0)
			{
				using (Dictionary<int, Craft>.ValueCollection.Enumerator enumerator = _craftGroups.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current != null)
						{
							enumerator.Current.Dispose();
						}
					}
				}
				_craftGroups.Clear();
			}
			_craftGroups = null;
			if (_roles != null && _roles.Count > 0)
			{
				using (Dictionary<int, RoleData>.ValueCollection.Enumerator enumerator2 = _roles.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current != null)
						{
							enumerator2.Current.Dispose();
						}
					}
				}
				_roles.Clear();
			}
			_roles = null;
			if (_deployment != null && _deployment.Count > 0)
			{
				_deployment.Clear();
			}
			_deployment = null;
		}

		private void HandleServerSyncData(List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<RoleSyncData>();
			}
			_syncDataSegment.Recover(segment);
			if (!_syncDataSegment.IsRecovered)
			{
				return;
			}
			ClearRoleSyncData();
			_craftGroups = _syncDataSegment.Data.craftGroups;
			_roles = _syncDataSegment.Data.roles;
			_maxNumber = _syncDataSegment.Data.maxNumber;
			_additionalNumber = _syncDataSegment.Data.additionalNumber;
			_deployment = _syncDataSegment.Data.deployment;
			TeamSelect = _syncDataSegment.Data.teamSelect - 1;
			_syncDataSegment = null;
			foreach (RoleData value in _roles.Values)
			{
				CheckAndSetCraft(value);
				if (value.starPlate != null)
				{
					SingletonBase<PlayerStarPlate>.Instance.UpdateStarPlate(value.uid, value.starPlate);
				}
			}
			string text = strargs[1];
			if (text != string.Empty)
			{
				List<string[][]> obj = null;
				JsonSerializationUtil.DeserializeObject(text, ref obj);
				_team = new List<Team>(obj.Count);
				for (int i = 0; i < obj.Count; i++)
				{
					_team.Add(new Team());
					_team[i].SyncTeamOrder(obj[i]);
				}
				PreLoadTeamRes();
			}
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, GmEditTeam);
			Event.Dispatch(1, new RoleEvent());
		}

		private void HandleServerSyncRole(List<uint> intargs, List<string> strargs, RoleRpcClientCmd cmd)
		{
			if (_roles.Count == 0)
			{
				return;
			}
			List<RoleData> list = new List<RoleData>();
			RoleCreateType createType = (RoleCreateType)intargs[0];
			string text = strargs[0];
			if (text != string.Empty)
			{
				RoleSyncData obj = null;
				JsonSerializationUtil.DeserializeObject(text, ref obj);
				using (Dictionary<int, RoleData>.Enumerator enumerator = obj.roles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CheckAndSetCraft(enumerator.Current.Value);
						if (!_roles.ContainsKey(enumerator.Current.Key))
						{
							_roles.Add(enumerator.Current.Key, enumerator.Current.Value);
						}
						else
						{
							_roles[enumerator.Current.Key] = enumerator.Current.Value;
						}
						list.Add(enumerator.Current.Value);
						RoleData value = enumerator.Current.Value;
						if (value.IsKizunaMember)
						{
							RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(value.KizunaAssist);
							role.KizunaMembersScore = new List<int>();
							List<RoleData> kizunaMembers = GetKizunaMembers(role);
							for (int i = 0; i < kizunaMembers.Count; i++)
							{
								role.KizunaMembersScore.Add(kizunaMembers[i].GetRoleScore());
							}
						}
					}
				}
			}
			if (cmd == RoleRpcClientCmd.LvChange)
			{
				Event.Dispatch(3, new RoleEvent());
				return;
			}
			ServerRoleUpdateEventArgs serverRoleUpdateEventArgs = new ServerRoleUpdateEventArgs();
			serverRoleUpdateEventArgs.Roles = list;
			serverRoleUpdateEventArgs.CreateType = createType;
			RoleEvent evt = new RoleEvent(serverRoleUpdateEventArgs);
			Event.Dispatch(2, evt);
		}

		private void HandleServerSyncCraft(List<string> strargs)
		{
			if (_craftGroups == null)
			{
				return;
			}
			string json = strargs[0];
			Craft obj = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			if (obj == null)
			{
				return;
			}
			if (_craftGroups.ContainsKey(obj.CraftGroup))
			{
				_craftGroups[obj.CraftGroup].Dispose();
				_craftGroups[obj.CraftGroup] = obj;
			}
			else
			{
				_craftGroups.Add(obj.CraftGroup, obj);
			}
			foreach (RoleData value in _roles.Values)
			{
				if (value.CraftGroup != obj.CraftGroup)
				{
					continue;
				}
				value.SetCraft(obj);
				if (!RTDesignUtil.SkillForm.HasRow(value.defaultScraft))
				{
					continue;
				}
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(value.defaultScraft);
				for (int i = 0; i < value.crafts.Count; i++)
				{
					int num = value.crafts[i];
					R_DesignSkillRow row2 = RTDesignUtil.SkillForm.GetRow(num);
					if (row2.IsAvailable() && row.SkillGroup == row2.SkillGroup)
					{
						value.defaultScraft = num;
					}
				}
			}
			Event.Dispatch(18, new RoleEvent());
		}

		private void HandleServerRemovedData(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
				List<uint> obj = null;
				JsonSerializationUtil.DeserializeObject(strargs[0], ref obj);
				for (int i = 0; i < obj.Count; i++)
				{
					uint key = obj[i];
					_roles.Remove((int)key);
				}
			}
			Event.Dispatch(2, new RoleEvent());
		}

		private void HandleServerEditTeam(List<uint> intargs, List<string> strargs)
		{
			if (_roles.Count != 0)
			{
				RoleRpcClickFlag.EditTeam = false;
				int index = (int)(intargs[0] - 1);
				string text = strargs[0];
				if (text != string.Empty)
				{
					string[][] obj = null;
					JsonSerializationUtil.DeserializeObject(text, ref obj);
					_team[index].SyncTeamOrder(obj);
					PreLoadTeamRes();
				}
				Event.Dispatch(4, new RoleEvent());
			}
		}

		private void HandleServerOnOffShip()
		{
			RoleRpcClickFlag.OnOffShip = false;
			Event.Dispatch(5, new RoleEvent());
		}

		private void HandleServerChangeBehavior(List<uint> intargs, List<string> strargs)
		{
			int key = (int)intargs[0];
			if (_roles.ContainsKey(key))
			{
				string json = strargs[0];
				BehaviorInfo obj = null;
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				BehaviorInfo behavior = _roles[key].behavior;
				_roles[key].behavior = obj;
				object[] eventArgs = new object[3]
				{
					_roles[key].uid,
					behavior,
					obj
				};
				Event.Dispatch(7, new RoleEvent(eventArgs));
			}
		}

		private void HandleServerTrainRole(List<uint> intargs)
		{
			RoleRpcClickFlag.TrainRole = false;
			ServerTrainRoleEventArgs serverTrainRoleEventArgs = new ServerTrainRoleEventArgs();
			serverTrainRoleEventArgs.Success = intargs[0] == 1;
			RoleEvent evt = new RoleEvent(serverTrainRoleEventArgs);
			Event.Dispatch(8, evt);
		}

		private void HandleServerAdvanceRole(List<uint> intargs)
		{
			RoleRpcClickFlag.AdvanceRole = false;
			ServerAdvanceRoleEventArgs serverAdvanceRoleEventArgs = new ServerAdvanceRoleEventArgs();
			serverAdvanceRoleEventArgs.Success = intargs[0] == 1;
			RoleEvent evt = new RoleEvent(serverAdvanceRoleEventArgs);
			Event.Dispatch(9, evt);
		}

		private void HandleServerSelectTeam(List<uint> intargs)
		{
			int num = (int)(intargs[0] - 1);
			if (num >= 0 && num < 5)
			{
				TeamSelect = num;
			}
			RoleEvent evt = new RoleEvent();
			Event.Dispatch(4, evt);
		}

		private void HandleServerSetLocked(List<string> strargs)
		{
			string json = strargs[0];
			Dictionary<int, bool> obj = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj, new LuaTableConverter());
			using (Dictionary<int, bool>.Enumerator enumerator = obj.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RolePool[enumerator.Current.Key].locked = enumerator.Current.Value;
				}
			}
			Event.Dispatch(11, new RoleEvent());
		}

		private void HandleServerExpand(List<uint> intargs)
		{
			RoleRpcClickFlag.Expand = false;
			_maxNumber = (int)intargs[0];
			Event.Dispatch(12, new RoleEvent());
		}

		private void HandleServerDisband(List<uint> intargs)
		{
			RoleRpcClickFlag.Disband = false;
			ServerDisbandEventArgs serverDisbandEventArgs = new ServerDisbandEventArgs();
			serverDisbandEventArgs.Count = (int)intargs[0];
			serverDisbandEventArgs.Mira = (int)intargs[1];
			Event.Dispatch(13, new RoleEvent(serverDisbandEventArgs));
		}

		private void HandleServerTeamDeployment(List<uint> intargs)
		{
			RoleRpcClickFlag.TeamDeployment = false;
			_deployment[TeamSelect].Clear();
			for (int i = 0; i < intargs.Count; i++)
			{
				_deployment[TeamSelect].Add((int)intargs[i]);
			}
			Event.Dispatch(14, new RoleEvent());
		}

		private void HandleRelationLevel(List<uint> intargs, List<string> strargs)
		{
			RoleRpcClickFlag.UpgradeRelation = false;
			int num = (int)intargs[0];
			ServerRelationEventArgs serverRelationEventArgs = new ServerRelationEventArgs();
			if (num == 1)
			{
				serverRelationEventArgs.Success = true;
				serverRelationEventArgs.UnlockedRelationLevel = (int)intargs[1];
			}
			else
			{
				serverRelationEventArgs.Success = false;
			}
			Event.Dispatch(15, new RoleEvent(serverRelationEventArgs));
		}

		private void HandleModifyKizunaMembers(List<uint> intargs, List<string> strargs)
		{
			RoleRpcClickFlag.ModifyKizunaMember = false;
			int num = (int)intargs[0];
			ServerKizunaEventArgs serverKizunaEventArgs = new ServerKizunaEventArgs();
			if (num == 1)
			{
				KizunaModifyData obj = null;
				string json = strargs[0];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					return;
				}
				string uid = obj.uid;
				List<string> oldMembers = obj.oldMembers;
				for (int i = 0; i < oldMembers.Count; i++)
				{
					RoleData role = GetRole(oldMembers[i]);
					role.KizunaAssist = string.Empty;
				}
				List<string> newMembers = obj.newMembers;
				for (int j = 0; j < newMembers.Count; j++)
				{
					RoleData role2 = GetRole(newMembers[j]);
					role2.KizunaAssist = uid;
				}
				RoleData role3 = GetRole(uid);
				role3.KizunaMembers = obj.newMembers;
				role3.KizunaMembersScore = obj.scoreList;
				role3.KizunaMembersGroupID = obj.groupIDList;
				role3.KizunaAssist = string.Empty;
				role3.OnConstructRole();
				serverKizunaEventArgs.Success = true;
			}
			else
			{
				serverKizunaEventArgs.Success = false;
			}
			Event.Dispatch(16, new RoleEvent(serverKizunaEventArgs));
		}

		private void HandleAdditionalNumber(List<uint> intargs)
		{
			_additionalNumber = (int)intargs[0];
			Event.Dispatch(12, new RoleEvent());
		}

		private void HandleAvatarChanging(List<uint> intargs, List<string> strargs)
		{
			RoleRpcClickFlag.AvatarChanging = false;
			string roleUID = strargs[0];
			Event.Dispatch(19, new RoleEvent(new ServerAvatarChangingEventArgs
			{
				RoleUID = roleUID
			}));
		}

		private void HandleRecords(List<uint> intargs, List<string> strargs)
		{
			List<int> obj = new List<int>();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
			{
				Log.Error("HandleRecords deserializing error");
				return;
			}
			Event.Dispatch(34, new RoleEvent(new ServerCharBookEventArgs
			{
				CharBook = obj
			}));
			if (_charsRecords != null && _charsRecords.Count > 0)
			{
				_charsRecords.Clear();
			}
			_charsRecords = obj;
			if (showPlayerIconsAction != null)
			{
				showPlayerIconsAction();
			}
		}

		public void HandlePowerUpInherit(List<uint> intargs, List<string> strargs)
		{
			Event.Dispatch(35, new RoleEvent());
		}

		private void HandleReturnRole(List<uint> intargs, List<string> strargs)
		{
			bool success = intargs.Count > 0 && intargs[0] == 1;
			IdentifyItems identify_Items = null;
			ServerReturnRoleEventArgs serverReturnRoleEventArgs = new ServerReturnRoleEventArgs();
			serverReturnRoleEventArgs.Success = success;
			serverReturnRoleEventArgs.Identify_Items = identify_Items;
			RoleEvent evt = new RoleEvent(serverReturnRoleEventArgs);
			Event.Dispatch(36, evt);
		}

		public List<int> GetCharsRecords()
		{
			return _charsRecords;
		}

		public Craft GetCraft(int craftGroup)
		{
			if (!_craftGroups.ContainsKey(craftGroup))
			{
				return null;
			}
			return _craftGroups[craftGroup];
		}

		public RoleData GetVirtualKizunaAddition(RoleData role, List<RoleData> virtualMembers)
		{
			RoleData roleData = role.CloneRole();
			roleData.KizunaMembers = new List<string>();
			roleData.KizunaMembersScore = new List<int>();
			if (virtualMembers != null)
			{
				for (int i = 0; i < virtualMembers.Count; i++)
				{
					RoleData roleData2 = virtualMembers[i];
					if (roleData2.uid.Equals(role.uid))
					{
						Log.Debug("yes {0}, role group id = {1}", roleData2.uid, roleData2.RoleGroup);
					}
					roleData.KizunaMembers.Add(roleData2.uid);
					roleData.KizunaMembersScore.Add(roleData2.GetRoleScore());
				}
			}
			roleData.OnConstructRole();
			return roleData;
		}

		public Dictionary<RoleAttribute, int> GetVirtualKizunaAdditionDeviation(RoleData role, List<RoleData> virtualMembers)
		{
			Dictionary<RoleAttribute, int> dictionary = new Dictionary<RoleAttribute, int>(RoleAttributeComparer.CommInst);
			RoleData virtualKizunaAddition = GetVirtualKizunaAddition(role, virtualMembers);
			for (int i = 0; i < KizunaAdditionType.ADDITION_TYPE.Length; i++)
			{
				int num = (int)virtualKizunaAddition.GetAttribute(KizunaAdditionType.ADDITION_TYPE[i]);
				int num2 = (int)role.GetAttribute(KizunaAdditionType.ADDITION_TYPE[i]);
				if (num - num2 != 0)
				{
					dictionary.Add(KizunaAdditionType.ADDITION_TYPE[i], num - num2);
				}
			}
			return dictionary;
		}

		public RoleData GetVirtualWithoutKizuna(RoleData role)
		{
			RoleData roleData = role.CloneRole();
			roleData.KizunaMembers = new List<string>();
			roleData.KizunaMembersScore = new List<int>();
			roleData.OnConstructRole();
			return roleData;
		}

		public void UpgradeRelationLevel(int unlockLv, string uid)
		{
			if (!RoleRpcClickFlag.UpgradeRelation)
			{
				RoleRpcClickFlag.UpgradeRelation = true;
				List<uint> list = new List<uint>();
				list.Add((uint)unlockLv);
				List<string> list2 = new List<string>();
				list2.Add(uid);
				ServerRpc.PlayerRoleServerCmd(267u, list, list2);
			}
		}

		public void ModifyKizunaMember(RoleData role, List<string> members)
		{
			if (!RoleRpcClickFlag.ModifyKizunaMember)
			{
				RoleRpcClickFlag.ModifyKizunaMember = true;
				List<string> list = new List<string>();
				list.Add(role.uid);
				list.AddRange(members);
				ServerRpc.PlayerRoleServerCmd(268u, null, list);
			}
		}

		public void ChangeRoleAvatar(int avatarID, string uid)
		{
			if (!RoleRpcClickFlag.AvatarChanging)
			{
				RoleRpcClickFlag.AvatarChanging = true;
				List<uint> list = new List<uint>();
				list.Add((uint)avatarID);
				List<string> list2 = new List<string>();
				list2.Add(uid);
				ServerRpc.PlayerRoleServerCmd(270u, list, list2);
			}
		}

		public void GetRecords()
		{
			ServerRpc.PlayerRoleServerCmd(271u, null, null);
		}

		public void SetTeamOrder(string[] starters, string[] substitues)
		{
			if (!RoleRpcClickFlag.EditTeam)
			{
				RoleRpcClickFlag.EditTeam = true;
				if (substitues == null)
				{
					substitues = new string[4];
				}
				if (substitues == null)
				{
					substitues = new string[4];
				}
				if (starters.Length > 4)
				{
					Log.Error($"Starters length can not be more than {4}.");
				}
				if (substitues.Length > 4)
				{
					Log.Error($"Substitues length can not be more than {4}.");
				}
				_team[TeamSelect].SetTeamOrder(starters, substitues);
				List<string> list = new List<string>();
				string item = JsonConvert.SerializeObject(_team[TeamSelect].GetTeamOrder());
				list.Add(item);
				ServerRpc.PlayerRoleServerCmd(258u, null, list);
			}
		}

		public void SetTeamOrder(int[] starters, int[] substitues)
		{
			string[] array = new string[4];
			string[] array2 = new string[4];
			for (int i = 0; i < 4; i++)
			{
				if (starters[i] != 0)
				{
					array[i] = _roles[starters[i]].uid;
				}
			}
			for (int j = 0; j < 4; j++)
			{
				if (substitues[j] != 0)
				{
					array2[j] = _roles[substitues[j]].uid;
				}
			}
			SetTeamOrder(array, array2);
		}

		public void OnOffShip(Dictionary<int, RoleBehavior> logistics)
		{
			if (!RoleRpcClickFlag.OnOffShip)
			{
				RoleRpcClickFlag.OnOffShip = true;
				List<string> list = new List<string>();
				list.Add(JsonConvert.SerializeObject(logistics));
				ServerRpc.PlayerRoleServerCmd(259u, null, list);
			}
		}

		public void TrainRole(RoleData role, RoleData[] rolesToConsume)
		{
			if (!RoleRpcClickFlag.TrainRole)
			{
				RoleRpcClickFlag.TrainRole = true;
				List<string> list = new List<string>();
				string text = role.uid;
				for (int i = 0; i < rolesToConsume.Length; i++)
				{
					text = $"{text},{rolesToConsume[i].uid}";
				}
				list.Add(text);
				ServerRpc.PlayerRoleServerCmd(261u, null, list);
			}
		}

		public void PowerUpInherit(RoleData baseRole, RoleData rightRole)
		{
			List<string> list = new List<string>();
			list.Add(baseRole.uid);
			list.Add(rightRole.uid);
			ServerRpc.PlayerRoleServerCmd(273u, null, list);
		}

		public void AdvanceRole(RoleData role, RoleData[] rolesToConsume, bool consumeChanceItem)
		{
			if (!RoleRpcClickFlag.AdvanceRole)
			{
				RoleRpcClickFlag.AdvanceRole = true;
				List<uint> list = new List<uint>();
				list.Add(consumeChanceItem ? 1u : 0u);
				List<uint> p = list;
				List<string> list2 = new List<string>();
				list2.Add(role.uid);
				for (int i = 0; i < rolesToConsume.Length; i++)
				{
					list2.Add(rolesToConsume[i].uid);
				}
				ServerRpc.PlayerRoleServerCmd(262u, p, list2);
			}
		}

		public void SelectTeam(int select)
		{
			if (select >= 0 && select < 5)
			{
				TeamSelect = select;
			}
			List<uint> list = new List<uint>();
			list.Add((uint)(select + 1));
			List<uint> p = list;
			ServerRpc.PlayerRoleServerCmd(263u, p, null);
		}

		public void SetLocked(Dictionary<string, bool> roleChanges)
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			using (Dictionary<string, bool>.Enumerator enumerator = roleChanges.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int rolePid = GetRolePid(enumerator.Current.Key);
					if (rolePid != 0)
					{
						dictionary.Add(GetRolePid(enumerator.Current.Key), enumerator.Current.Value);
						SingletonBase<PlayerRole>.Instance.RolePool[rolePid].locked = enumerator.Current.Value;
					}
				}
			}
			List<string> list = new List<string>();
			list.Add(JsonConvert.SerializeObject(dictionary));
			ServerRpc.PlayerRoleServerCmd(260u, null, list);
		}

		public void Expand(uint times = 1)
		{
			if (!RoleRpcClickFlag.Expand)
			{
				RoleRpcClickFlag.Expand = true;
				List<uint> list = new List<uint>();
				list.Add((times == 0) ? 1u : times);
				List<uint> p = list;
				ServerRpc.PlayerRoleServerCmd(264u, p, null);
			}
		}

		public void Disband(List<string> disbandRoleUIDs)
		{
			if (!RoleRpcClickFlag.Disband)
			{
				RoleRpcClickFlag.Disband = true;
				ServerRpc.PlayerRoleServerCmd(265u, null, disbandRoleUIDs);
			}
		}

		public void AllDisband(string disbandRoleUIDs)
		{
			if (!RoleRpcClickFlag.Disband)
			{
				RoleRpcClickFlag.Disband = true;
				List<string> list = new List<string>();
				list.Add(disbandRoleUIDs);
				List<string> p = list;
				ServerRpc.PlayerRoleServerCmd(272u, null, p);
			}
		}

		public void Deploy(List<uint> newDeployment)
		{
			if (!RoleRpcClickFlag.TeamDeployment)
			{
				RoleRpcClickFlag.TeamDeployment = true;
				ServerRpc.PlayerRoleServerCmd(266u, newDeployment, null);
			}
		}

		public string[] GetTeamStarters(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			return _team[teamIndex].GetStarters();
		}

		public int[] GetTeamStartersPid(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			int[] array = new int[4];
			for (int i = 0; i < 4; i++)
			{
				if (_team[teamIndex].GetStarters()[i] != null)
				{
					array[i] = GetRolePid(_team[teamIndex].GetStarters()[i]);
				}
			}
			return array;
		}

		public string[][] GetTeam(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			return new string[2][]
			{
				_team[teamIndex].GetStarters(),
				_team[teamIndex].GetSubstitues()
			};
		}

		public string[] GetTeamSubstitues(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			return _team[teamIndex].GetSubstitues();
		}

		public int[] GetTeamSubstituesPid(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			int[] array = new int[4];
			for (int i = 0; i < 4; i++)
			{
				if (_team[teamIndex].GetSubstitues()[i] != null)
				{
					array[i] = GetRolePid(_team[teamIndex].GetSubstitues()[i]);
				}
			}
			return array;
		}

		public bool HasRole(string uid)
		{
			if (string.IsNullOrEmpty(uid))
			{
				return false;
			}
			foreach (RoleData value in _roles.Values)
			{
				if (value.uid == uid)
				{
					return true;
				}
			}
			return false;
		}

		public RoleData GetRoleClone(int pid)
		{
			return _roles[pid].CloneRole();
		}

		public RoleData GetRoleClone(string uid)
		{
			if (string.IsNullOrEmpty(uid))
			{
				return null;
			}
			using (Dictionary<int, RoleData>.ValueCollection.Enumerator enumerator = _roles.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.uid == uid)
					{
						return enumerator.Current.CloneRole();
					}
				}
			}
			Log.Error("role counld not be found");
			return null;
		}

		public RoleData GetRole(string uid, bool showErrorMsg = true)
		{
			if (string.IsNullOrEmpty(uid))
			{
				return null;
			}
			using (Dictionary<int, RoleData>.ValueCollection.Enumerator enumerator = _roles.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.uid == uid)
					{
						return enumerator.Current;
					}
				}
			}
			if (showErrorMsg)
			{
				Log.Error("role {0} counld not be found", uid);
			}
			return null;
		}

		public int GetRolePid(string uid)
		{
			if (string.IsNullOrEmpty(uid))
			{
				return 0;
			}
			using (Dictionary<int, RoleData>.Enumerator enumerator = _roles.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.uid == uid)
					{
						return enumerator.Current.Key;
					}
				}
			}
			Log.Error("role counld not be found");
			return 0;
		}

		public List<RoleData>[] GetTeamRolesClone(int initCp = 0, int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			string[] teamStarters = GetTeamStarters(teamIndex);
			foreach (string text in teamStarters)
			{
				if (text != null)
				{
					RoleData roleClone = GetRoleClone(text);
					roleClone.Cp += initCp;
					array[0].Add(roleClone);
				}
			}
			teamStarters = GetTeamSubstitues(teamIndex);
			foreach (string text2 in teamStarters)
			{
				if (text2 != null)
				{
					RoleData roleClone2 = GetRoleClone(text2);
					roleClone2.Cp += initCp;
					array[1].Add(roleClone2);
				}
			}
			return array;
		}

		public List<RoleData>[] GetTeamRoles(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			string[] teamStarters = GetTeamStarters(teamIndex);
			foreach (string text in teamStarters)
			{
				if (text != null)
				{
					array[0].Add(GetRole(text));
				}
			}
			teamStarters = GetTeamSubstitues(teamIndex);
			foreach (string text2 in teamStarters)
			{
				if (text2 != null)
				{
					array[1].Add(GetRole(text2));
				}
			}
			return array;
		}

		public List<RoleData> GetTeamRolesList(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			List<RoleData> list = new List<RoleData>();
			string[] teamStarters = GetTeamStarters(teamIndex);
			foreach (string text in teamStarters)
			{
				if (text != null)
				{
					list.Add(GetRole(text));
				}
			}
			teamStarters = GetTeamSubstitues(teamIndex);
			foreach (string text2 in teamStarters)
			{
				if (text2 != null)
				{
					list.Add(GetRole(text2));
				}
			}
			return list;
		}

		public RoleData GetMobClone(int id, int lv, string uid = null)
		{
			RoleData roleData = new RoleData();
			roleData.SetMobRole(id, lv, uid);
			return roleData;
		}

		public List<int> GetSkillsByLevel(int roleId, int startLevel, int endLevel)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleId);
			return RTDesignUtil.CraftLearningForm.GetSkillsByLevel(row.CraftGroup, startLevel, endLevel);
		}

		public int GetOrderAtTeam(string[][] team, RoleData roleData)
		{
			for (int i = 0; i < team.Length; i++)
			{
				for (int j = 0; j < team[i].Length; j++)
				{
					if (team[i][j] == roleData.uid)
					{
						return i * 4 + j;
					}
				}
			}
			return -1;
		}

		public RoleData GetRoleInTeam(List<RoleData>[] teamRoles, int index)
		{
			return _team[TeamSelect].GetRoleInTeam(teamRoles, index);
		}

		public int GetTeamStarterIndex(RoleData role)
		{
			return _team[TeamSelect].GetStartersIndex(role);
		}

		public void TeamLevelUpdate(List<RoleData>[] teamRoles)
		{
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					if (!teamRoles[i][j].isSupporter)
					{
						RoleData roleClone = GetRoleClone(teamRoles[i][j].uid);
						if (teamRoles[i][j].level != roleClone.level)
						{
							roleClone.Cp = teamRoles[i][j].Cp;
							teamRoles[i][j] = roleClone;
						}
					}
				}
			}
		}

		public void UpdateTeamRoles(List<RoleData>[] teamRoles, List<RoleUpdate> roleUpdate)
		{
			for (int i = 0; i < roleUpdate.Count; i++)
			{
				if (roleUpdate[i] != null)
				{
					int num = ((i >= 4) ? 1 : 0);
					int index = ((i >= 4) ? (i - 4) : i);
					roleUpdate[i].SetToRoleData(teamRoles[num][index]);
				}
			}
		}

		public void UpdateRoleByStatus(RoleData role, RoleUpdateByStatusSync roleSync)
		{
			using (Dictionary<RoleAttribute, RoleUpdateByStatus>.Enumerator enumerator = roleSync.roleUpdate.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					role.SetAttibute(enumerator.Current.Key, enumerator.Current.Value.newValue);
				}
			}
		}

		public bool IsRoleOverflow(bool showMsg)
		{
			bool flag = RolePool.Count > MaxNumber;
			if (flag && showMsg)
			{
				int contentID = 83;
				BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			return flag;
		}

		public bool IsContained(string[] container, string item)
		{
			foreach (string text in container)
			{
				if (text == item)
				{
					return true;
				}
			}
			return false;
		}

		public RoleConsumingResult CalcConsumingResult(RoleData role, RoleData[] consumedRoles)
		{
			int num = 0;
			foreach (RoleData roleData in consumedRoles)
			{
				if (RTDesignUtil.RoleForm.GetRow(role.id).RoleGroup == RTDesignUtil.RoleForm.GetRow(roleData.id).RoleGroup)
				{
					num += roleData.luck;
				}
			}
			RoleConsumingResult roleConsumingResult = new RoleConsumingResult();
			roleConsumingResult.luck = Mathf.Min(role.luck + num, 100);
			return roleConsumingResult;
		}

		public RoleTrainingResult CalcTrainingResult(RoleData role, RoleData[] consumedRoles)
		{
			Dictionary<CurrencyType, int> dictionary = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);
			int num = 0;
			RoleTrainingResult roleTrainingResult = new RoleTrainingResult();
			roleTrainingResult.upgradePhysical = false;
			roleTrainingResult.upgradeMagic = false;
			foreach (RoleData roleData in consumedRoles)
			{
				if (RTDesignUtil.RoleForm.HasRow(roleData.id))
				{
					R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleData.id);
					R_DesignRoleTrainingRow r_DesignRoleTrainingRow = RTDesignUtil.RoleTrainingForm.SafeGetRow(row.TrainingGroup, roleData.level);
					if (!dictionary.ContainsKey(r_DesignRoleTrainingRow.CurrencyType))
					{
						dictionary[r_DesignRoleTrainingRow.CurrencyType] = 0;
					}
					Dictionary<CurrencyType, int> dictionary2;
					Dictionary<CurrencyType, int> dictionary3 = (dictionary2 = dictionary);
					CurrencyType currencyType;
					CurrencyType key = (currencyType = r_DesignRoleTrainingRow.CurrencyType);
					int num2 = dictionary2[currencyType];
					dictionary3[key] = num2 + r_DesignRoleTrainingRow.CurrencyAmount;
					num += r_DesignRoleTrainingRow.Xp;
					if (!roleTrainingResult.upgradePhysical)
					{
						roleTrainingResult.upgradePhysical = roleData.id == 21 || roleData.id == 85001;
					}
					if (!roleTrainingResult.upgradeMagic)
					{
						roleTrainingResult.upgradeMagic = roleData.id == 31 || roleData.id == 85002;
					}
				}
			}
			Game.Player.Level.Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(role.uid);
			roleTrainingResult.currencies = dictionary;
			roleTrainingResult.lv = level.CalcNewLv(num, out roleTrainingResult.xp);
			roleTrainingResult.luck = CalcConsumingResult(role, consumedRoles).luck;
			roleTrainingResult.increasedXp = num;
			Dictionary<int, int> xpCapLookup = level.GetXpCapLookup();
			int num3 = level.Xp;
			int num4 = 0;
			foreach (int key2 in xpCapLookup.Keys)
			{
				if (key2 < role.level)
				{
					num3 += xpCapLookup[key2];
				}
				if (key2 <= role.LevelMax)
				{
					num4 += xpCapLookup[key2];
				}
			}
			roleTrainingResult.redundantXp = num3 + num - num4;
			return roleTrainingResult;
		}

		public RoleAdvancingResult CalcNormalAdvancingResult(RoleData role, RoleData[] consumedRoles)
		{
			if (!RTDesignUtil.RoleForm.HasRow(role.id))
			{
				return null;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(role.id);
			if (!RTDesignUtil.RoleForm.HasRow(row.Next))
			{
				return null;
			}
			R_DesignRoleRow row2 = RTDesignUtil.RoleForm.GetRow(row.Next);
			if (!RTDesignUtil.LevelForm.HasRow(row2.LevelGroup))
			{
				return null;
			}
			R_DesignLevelRow row3 = RTDesignUtil.LevelForm.GetRow(row2.LevelGroup);
			if (!RTDesignUtil.UpgradeForm.HasRow(row.UpgradeRequest))
			{
				return null;
			}
			R_DesignUpgradeRow row4 = RTDesignUtil.UpgradeForm.GetRow(row.UpgradeRequest);
			RoleAdvancingResult roleAdvancingResult = new RoleAdvancingResult();
			roleAdvancingResult.lvMax = role.level == role.LevelMax;
			roleAdvancingResult.role = CreateDummyRole(row.Next, row3.LvMin);
			roleAdvancingResult.luck = CalcConsumingResult(role, consumedRoles).luck;
			roleAdvancingResult.mira = SingletonBase<UpgradeHandler>.Instance.GetCostCurrency(row4.Id, CurrencyType.Mira);
			roleAdvancingResult.requiredCount = (roleAdvancingResult.lvMax ? GetAdvancingConsumableCount((RoleRarity)role.Rarity) : 0);
			roleAdvancingResult.requiredRarity = role.Rarity;
			int num = row4.Chance + CalcAdvancingExtraChance(role, consumedRoles);
			if (num > 100)
			{
				num = 100;
			}
			roleAdvancingResult.chance = num;
			return roleAdvancingResult;
		}

		public RoleAdvancingResult CalcSpecialAdvancingResult(RoleData role, RoleData[] consumedRoles)
		{
			if (!RTDesignUtil.RoleForm.HasRow(role.id))
			{
				return null;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(role.id);
			if (!RTDesignUtil.RoleForm.HasRow(row.SpecialNext))
			{
				return null;
			}
			R_DesignRoleRow row2 = RTDesignUtil.RoleForm.GetRow(row.SpecialNext);
			if (!RTDesignUtil.LevelForm.HasRow(row2.LevelGroup))
			{
				return null;
			}
			R_DesignLevelRow row3 = RTDesignUtil.LevelForm.GetRow(row2.LevelGroup);
			if (!RTDesignUtil.UpgradeForm.HasRow(row.SpecialUpgradeRequest))
			{
				return null;
			}
			R_DesignUpgradeRow row4 = RTDesignUtil.UpgradeForm.GetRow(row.SpecialUpgradeRequest);
			RoleAdvancingResult roleAdvancingResult = new RoleAdvancingResult();
			roleAdvancingResult.lvMax = role.level == role.LevelMax;
			roleAdvancingResult.role = ((row.SpecialNext == role.id) ? CreateDummyRole(row.SpecialNext, row3.LvMax) : CreateDummyRole(row.SpecialNext, row3.LvMin));
			roleAdvancingResult.luck = CalcConsumingResult(role, consumedRoles).luck;
			roleAdvancingResult.mira = SingletonBase<UpgradeHandler>.Instance.GetCostCurrency(row4.Id, CurrencyType.Mira);
			if (roleAdvancingResult.lvMax)
			{
				roleAdvancingResult.requiredCount = 1;
				if (role.Rarity >= 7)
				{
					roleAdvancingResult.requiredCount = 2;
					roleAdvancingResult.requiredRarity = 6;
				}
			}
			else
			{
				roleAdvancingResult.requiredCount = 0;
			}
			int num = row4.Chance + CalcAdvancingExtraChance(role, consumedRoles);
			if (num > 100)
			{
				num = 100;
			}
			roleAdvancingResult.chance = num;
			return roleAdvancingResult;
		}

		public int CalcAdvancingExtraChance(RoleData role, RoleData[] consumedRoles)
		{
			int num = 0;
			if (consumedRoles != null)
			{
				foreach (RoleData roleData in consumedRoles)
				{
					if (RTDesignUtil.RoleForm.HasRow(roleData.id))
					{
						R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleData.id);
						if (role.RoleGroup == roleData.RoleGroup || BitwiseFlagHelper.HasFlag(row.Catalyst, 1))
						{
							num += row.UpgradeBonusChance;
						}
					}
				}
			}
			return num;
		}

		public static int GetRoleReturnBaseRoleID(int roleID, int star)
		{
			if (!RTDesignUtil.RoleForm.HasRow(roleID))
			{
				Log.Error($"role id {roleID} is null.");
				return 0;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleID);
			int num = ((star > 0) ? (star - 1) : 0);
			return row.RoleGroup + num;
		}

		public RoleReturnResult CalcReturnRoleResult(RoleData role)
		{
			if (!RTDesignUtil.RoleForm.HasRow(role.id))
			{
				return null;
			}
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(40000);
			RoleReturnResult roleReturnResult = new RoleReturnResult();
			int id = role.id - role.id % 100 + 5;
			roleReturnResult.lv = 1;
			roleReturnResult.role = CreateDummyRole(id, roleReturnResult.lv);
			roleReturnResult.costBC = row.CurrAmount[0];
			return roleReturnResult;
		}

		public List<RoleData> TransTeamToList(List<RoleData>[] teamRoles)
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					RoleData item = teamRoles[i][j];
					list.Add(item);
				}
			}
			return list;
		}

		public void AddSupporter(List<RoleData>[] teamRoles, RoleData supporter, int initCp = 0)
		{
			supporter.Cp += initCp;
			supporter.isSupporter = true;
			if (teamRoles[0].Count < 4)
			{
				teamRoles[0].Add(supporter);
			}
			else
			{
				teamRoles[1].Add(supporter);
			}
		}

		public RoleData CreateDummyRole(int id, int lv, RoleData cReUseRole = null)
		{
			RoleData roleData = null;
			roleData = ((cReUseRole != null) ? cReUseRole : new RoleData());
			if (!RTDesignUtil.RoleForm.HasRow(id))
			{
				Log.Error($"role id {id} is null.");
				return roleData;
			}
			InitDummyRole(roleData, id, lv);
			roleData.OnConstructRole();
			roleData.SetCraft(new Craft(roleData.CraftGroup));
			roleData.InitAvatar();
			return roleData;
		}

		public RoleData GetGmUIRole(int id, int lv)
		{
			RoleData roleData = new RoleData();
			if (!RTDesignUtil.RoleForm.HasRow(id))
			{
				Log.Error($"role id {id} is null.");
				return roleData;
			}
			InitDummyRole(roleData, id, lv);
			return roleData;
		}

		public int GetTeamSlotCount()
		{
			List<int> sLOT_TRIGGER_IDS = TeamDefine.SLOT_TRIGGER_IDS;
			int num = 3;
			int num2 = 8;
			for (int i = 0; i < sLOT_TRIGGER_IDS.Count; i++)
			{
				int id = sLOT_TRIGGER_IDS[i];
				if (TriggerUtil.CheckAllConditions(id))
				{
					num++;
				}
			}
			if (num > num2)
			{
				num = num2;
			}
			return num;
		}

		public int GetFriendship(string uid)
		{
			string uid2 = $"friendship_{uid}";
			Game.Player.Level.Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(uid2);
			return level.Xp;
		}

		public int GetRelationLevel(string uid)
		{
			string uid2 = $"friendship_{uid}";
			Game.Player.Level.Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(uid2);
			return level.Lv;
		}

		public int GetFriendshipCap(string uid)
		{
			string uid2 = $"friendship_{uid}";
			Game.Player.Level.Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(uid2);
			return level.XpCap;
		}

		public Game.Player.Level.Level GetRelationshipLevelData(string uid)
		{
			if (!HasRole(uid))
			{
				return null;
			}
			RoleData role = GetRole(uid);
			int roleGroup = role.RoleGroup;
			int avatarId = role.AvatarId;
			string uid2 = $"relationship_{roleGroup}_{avatarId}";
			if (!SingletonBase<PlayerLevel>.Instance.HasLevel(uid2))
			{
				return null;
			}
			return SingletonBase<PlayerLevel>.Instance.GetLevel(uid2);
		}

		public List<RoleData> GetKizunaMembers(RoleData role)
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < role.KizunaMembers.Count; i++)
			{
				string uid = role.KizunaMembers[i];
				list.Add(GetRole(uid));
			}
			return list;
		}

		public List<int> GetKizunaMemberGroupIDs(RoleData role)
		{
			List<int> list = new List<int>();
			if (role.KizunaMembers != null)
			{
				for (int i = 0; i < role.KizunaMembers.Count; i++)
				{
					string uid = role.KizunaMembers[i];
					RoleData role2 = SingletonBase<PlayerRole>.Instance.GetRole(uid);
					list.Add(role2.RoleGroup);
				}
			}
			return list;
		}

		public List<KizunaInfo> GetActiveKizuna(RoleData role)
		{
			List<KizunaInfo> list = new List<KizunaInfo>();
			R_DesignKizunaGroupRow r_DesignKizunaGroupRow = RTDesignUtil.KizunaGroupForm.KizunaGroupLookUp[role.RoleGroup];
			List<int> kizunaMemberGroupIDs = GetKizunaMemberGroupIDs(role);
			kizunaMemberGroupIDs.Add(role.RoleGroup);
			for (int i = 0; i < r_DesignKizunaGroupRow.KizunaIds.Count; i++)
			{
				int iRowId = r_DesignKizunaGroupRow.KizunaIds[i];
				R_DesignKizunaRow row = RTDesignUtil.KizunaForm.GetRow(iRowId);
				List<int> roleGroup = row.RoleGroup;
				bool flag = true;
				for (int j = 0; j < roleGroup.Count; j++)
				{
					if (!kizunaMemberGroupIDs.Contains(roleGroup[j]))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(RTDesignUtil.KizunaForm.KizunaInfoList[row.Id]);
				}
			}
			return list;
		}

		private int GetAdvancingConsumableCount(RoleRarity rarity)
		{
			int result = 0;
			switch (rarity)
			{
			case RoleRarity.N:
				result = 1;
				break;
			case RoleRarity.HN:
				result = 2;
				break;
			case RoleRarity.R:
				result = 3;
				break;
			case RoleRarity.SR:
				result = 4;
				break;
			case RoleRarity.SSR:
			case RoleRarity.UR:
			case RoleRarity.LE:
				result = 5;
				break;
			default:
				Log.Warn("Invalid role rarity {0}", rarity);
				break;
			}
			return result;
		}

		public bool HasAnyRoleAdvancable()
		{
			foreach (RoleData value in RolePool.Values)
			{
				if (IsRoleNormalAdvancable(value) || IsRoleSpecialAdvancable(value))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAnyRoleNormalAdvancable()
		{
			foreach (RoleData value in RolePool.Values)
			{
				if (IsRoleNormalAdvancable(value))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAnyRoleSpecialAdvancable()
		{
			foreach (RoleData value in RolePool.Values)
			{
				if (IsRoleSpecialAdvancable(value))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsRoleNormalAdvancable(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			if (!RTDesignUtil.RoleForm.HasRow(role.id))
			{
				return false;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(role.id);
			return role.level == role.LevelMax && row.Next != 0;
		}

		public bool IsRoleSpecialAdvancable(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			if (!RTDesignUtil.RoleForm.HasRow(role.id))
			{
				return false;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(role.id);
			return role.level == role.LevelMax && row.SpecialNext != 0;
		}

		public List<RoleData> GetRolesByEquipmentItemType(EquipmentItemType equipmentItemType)
		{
			List<RoleData> list = new List<RoleData>();
			foreach (RoleData value in RolePool.Values)
			{
				if (value.HasEquipmentItem(equipmentItemType))
				{
					list.Add(value);
				}
			}
			return list;
		}

		public bool IsRoleAttendingConquering(string roleUID)
		{
			IEnumerator<int> enumerator = SingletonBase<PlayerConquering>.Instance.TeamData.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				List<string> oriRoleUIDs = SingletonBase<PlayerConquering>.Instance.TeamData[enumerator.Current].oriRoleUIDs;
				for (int i = 0; i < oriRoleUIDs.Count; i++)
				{
					if (oriRoleUIDs[i] == roleUID)
					{
						return true;
					}
				}
			}
			return false;
		}

		public string GetRoleShareInfoJson(RoleData role)
		{
			RoleShareInfo roleShareInfo = new RoleShareInfo();
			roleShareInfo.id = role.id;
			roleShareInfo.lv = role.level;
			roleShareInfo.crafts = role.crafts;
			roleShareInfo.attrBonus = role.AttrBonus;
			return JsonConvert.SerializeObject(roleShareInfo);
		}

		public RoleData CreateDummyRoleByShareInfoJson(string shareInfoJson)
		{
			RoleShareInfo obj = null;
			if (!JsonSerializationUtil.DeserializeObject(shareInfoJson, ref obj))
			{
				Log.Error("Login bonus sync data deserializing error");
				return null;
			}
			RoleData roleData = CreateDummyRole(obj.id, obj.lv);
			roleData.crafts = obj.crafts;
			roleData.AttrBonus = obj.attrBonus;
			return roleData;
		}

		public bool CheckShareCoolTime()
		{
			return CurrentTime() >= CanShareTime;
		}

		public List<int> GetDeployment(int teamIndex = -1)
		{
			if (teamIndex == -1)
			{
				teamIndex = TeamSelect;
			}
			return _deployment[teamIndex];
		}

		private void InitDummyRole(RoleData role, int id, int lv)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(id);
			R_DesignOrbmentRow row2 = RTDesignUtil.OrbmentForm.GetRow(row.Orbment);
			role.id = id;
			role.level = lv;
			role.uid = string.Empty;
			role.equipment = new int[3] { row.Weapon, row.Armor, 0 };
			role.equipmentLv = new int[3];
			role.orbment = new int[7];
			role.orbment[0] = 0;
			for (int i = 1; i <= 6; i++)
			{
				role.orbment[i] = row2.GetSlotDefaultRank(i);
			}
			role.quartz = new int[7];
			if (row2.HasDefaultMasterQuartz())
			{
				role.quartz[0] = row2.GetDefaultMasterQuartz();
			}
			else
			{
				role.quartz[0] = 0;
			}
			for (int j = 1; j <= 6; j++)
			{
				if (row2.HasSlotDefaultQuartz(j))
				{
					role.quartz[j] = row2.GetSlotDefaultQuartz(j);
				}
				else
				{
					role.quartz[j] = 0;
				}
			}
		}

		private void CheckAndSetCraft(RoleData role)
		{
			if (_craftGroups.ContainsKey(role.CraftGroup))
			{
				role.SetCraft(_craftGroups[role.CraftGroup]);
			}
			else
			{
				role.SetCraft(null);
			}
		}

		private void SetSupAddValue(RoleData role)
		{
			role.MaxHp += role.SupAddHp;
			role.MaxEp += role.SupAddEp;
			role.DummySupAddHp = role.SupAddHp;
			role.DummySupAddEp = role.SupAddEp;
			role.DummySupAddStr = role.SupAddStr;
			role.DummySupAddDef = role.SupAddDef;
			role.DummySupAddAdf = role.SupAddAdf;
			role.DummySupAddAts = role.SupAddAts;
		}

		public void ReLoadTeamRes()
		{
			BattleCharResAgent instance = BattleCharResAgent.GetInstance();
			if (!instance || !SingletonBase<PlayerRole>.FInstanced)
			{
				return;
			}
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _team.Count; i++)
			{
				string[] starters = _team[i].GetStarters();
				for (int j = 0; j < starters.Length; j++)
				{
					RoleData role = SingletonBase<PlayerRole>.FInstanced.GetRole(starters[j]);
					if (role != null && !list.Contains(role))
					{
						list.Add(role);
					}
				}
			}
			instance.ForceDoSyncChars(list);
		}

		public bool IsRoleInNowTeamStarter(RoleData roleData)
		{
			string[] starters = _team[TeamSelect].GetStarters();
			bool result = false;
			for (int i = 0; i < starters.Length; i++)
			{
				RoleData role = SingletonBase<PlayerRole>.FInstanced.GetRole(starters[i]);
				if (role != null && roleData.uid == role.uid)
				{
					result = true;
				}
			}
			return result;
		}

		private void PreLoadTeamRes()
		{
			BattleCharResAgent instance = BattleCharResAgent.GetInstance();
			if (!instance || !SingletonBase<PlayerRole>.FInstanced)
			{
				return;
			}
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _team.Count; i++)
			{
				string[] starters = _team[i].GetStarters();
				for (int j = 0; j < starters.Length; j++)
				{
					RoleData role = SingletonBase<PlayerRole>.FInstanced.GetRole(starters[j]);
					if (role != null && !list.Contains(role))
					{
						list.Add(role);
					}
				}
			}
			instance.DoSyncChars(list);
		}

		private void GmEditTeam(GmEvent evt)
		{
			if (!((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "team"))
			{
				return;
			}
			ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
			string[] array = new string[4];
			try
			{
				for (int i = 0; i < serverGmCmdSendEventArgs.Inputs.Count; i++)
				{
					if (serverGmCmdSendEventArgs.Inputs[i] != null)
					{
						array[i] = SingletonBase<PlayerRole>.Instance.RolePool[Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[i])].uid;
					}
				}
				SetTeamOrder(array, null);
				Log.Debug("Success!");
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "Not success, command error");
			}
		}
	}
}
