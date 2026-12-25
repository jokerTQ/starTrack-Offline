using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Role;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Conquering
{
	public sealed class PlayerConquering : PlayerBase<PlayerConquering>
	{
		[JsonObject(MemberSerialization.OptIn)]
		public sealed class ConqueringRecommendSyncData
		{
			[JsonProperty("stage_id")]
			public int stageId;

			[JsonProperty("stage_wave")]
			public int stageWave;

			[JsonProperty("team_data")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, string> teamSyncData;

			[JsonProperty("player_data")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, string> playerData;

			[JsonProperty("player_level")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, int> playerLevel;

			public Dictionary<string, List<List<RoleData>>> teamData;

			public void ConvertSyncData()
			{
				if (teamData == null)
				{
					teamData = new Dictionary<string, List<List<RoleData>>>();
				}
				teamData.Clear();
				foreach (string key in teamSyncData.Keys)
				{
					string json = teamSyncData[key];
					List<List<RoleData>> obj = null;
					JsonSerializationUtil.DeserializeObject(json, ref obj);
					teamData.Add(key, obj);
				}
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ConqueringSyncData
		{
			[JsonProperty("in_period")]
			public int inPeriod;

			[JsonProperty("max_credit")]
			public int maxCredit;

			[JsonProperty("cur_credit")]
			public int curCredit;

			[JsonProperty("stage")]
			public int stage;

			[JsonProperty("reward")]
			public int reward;

			[JsonProperty("count")]
			public int count;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("roles_prototype")]
			public Dictionary<string, RoleData> roleOriData;

			[JsonProperty("roles_status")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, ConqueringRoleStatus> roleStatus;

			[JsonProperty("enemy_data")]
			public List<ConqueringEnemyData> enemyData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("team_data")]
			public Dictionary<int, ConqueringTeamData> teamData;

			[JsonProperty("bc_refresh_count")]
			public int bcRefreshCount;

			[JsonProperty("stage_wave")]
			public int stageWave;

			[JsonProperty("shop_id")]
			public int shopId;

			[JsonProperty("team_credit_max")]
			public int teamCreditMax;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("helper_role_data")]
			public Dictionary<string, RoleData> helperRoleData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("use_helper_role")]
			public Dictionary<string, string> useHelperRoleUid;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ConqueringTeamSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("team_data")]
			public Dictionary<int, ConqueringTeamData> teamData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("use_helper_role")]
			public Dictionary<string, string> useHelperRoleUid;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public sealed class ConqueringTeamData
		{
			[JsonProperty("id")]
			public int teamID { get; set; }

			[JsonProperty("credit")]
			public int credit { get; set; }

			[JsonProperty("ori_role_uids")]
			public List<string> oriRoleUIDs { get; set; }

			[JsonProperty("cur_role_uids")]
			public List<string> curRoleUIDs { get; set; }

			public ConqueringTeamData()
			{
				teamID = 0;
				credit = 5;
				oriRoleUIDs = new List<string>();
				curRoleUIDs = new List<string>();
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class ConqueringRoleStatus
		{
			[JsonProperty("hp")]
			public int hp { get; set; }

			[JsonProperty("ep")]
			public int ep { get; set; }

			[JsonProperty("cp")]
			public int cp { get; set; }
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class ConqueringEnemyData
		{
			[JsonProperty("score")]
			public int score { get; set; }

			[JsonProperty("gift_box")]
			public int giftBox { get; set; }

			[JsonProperty("roles")]
			public List<int> roles { get; set; }

			[JsonProperty("levels")]
			public List<int> levels { get; set; }
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ConqueringRewardData
		{
			[JsonProperty("currency")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> currencyData;

			[JsonProperty("item")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> itemData;

			[JsonProperty("role")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> roleData;
		}

		private Dictionary<ConqueringRpcRequestCmd, bool> _cmdSendFlag;

		private StringBuilder _rpcStringBuilder;

		private StringBuilder _rpcRecommendStringBuilder;

		public ConqueringRecommendSyncData RecommendData { get; private set; }

		public EventDispatcher<ConqueringEvent> Event { get; private set; }

		public bool InPeriod { get; private set; }

		public int MaxCredit { get; private set; }

		public int CurCredit { get; private set; }

		public int Stage { get; private set; }

		public int Reward { get; private set; }

		public int ChallengedCount { get; private set; }

		public int BCRefreshCount { get; private set; }

		public Dictionary<string, RoleData> RoleOriData { get; private set; }

		public Dictionary<string, RoleData> RoleHelperData { get; private set; }

		public Dictionary<string, string> UseRoleHelperUid { get; private set; }

		public Dictionary<string, ConqueringRoleStatus> RoleStatus { get; private set; }

		public List<ConqueringEnemyData> EnemyData { get; private set; }

		public Dictionary<int, ConqueringTeamData> TeamData { get; private set; }

		public int StageWave { get; private set; }

		public int ShopId { get; private set; }

		public int TeamCreditMax { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<ConqueringEvent>();
			InitRpcCmdSendFlag();
		}

		public bool IsHelperRole(string roleUID)
		{
			if (roleUID == null)
			{
				return false;
			}
			if (RoleHelperData != null && RoleHelperData.ContainsKey(roleUID))
			{
				return true;
			}
			if (UseRoleHelperUid == null)
			{
				Debug.LogWarning("this.UseRoleHelperUid == null");
				return false;
			}
			return UseRoleHelperUid.ContainsKey(roleUID);
		}

		public RoleData GetOriRoleData(string roleUID)
		{
			return (!RoleOriData.ContainsKey(roleUID)) ? null : RoleOriData[roleUID];
		}

		public int GetRefreshPrice()
		{
			int id = BCRefreshCount + 1;
			return RTDesignUtil.ProgressivePriceForm.GetConqueringRefreshPrice(id);
		}

		public ConqueringRpcReq SendSyncReq(float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.Sync, null, null, timeout);
		}

		public ConqueringRpcReq SendNewRoundReq(float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.NewRound, null, null, timeout);
		}

		public ConqueringRpcReq SendBattleStartReq(int stageID, int teamIndex, float timeout = 0f)
		{
			SingletonBase<PlayerBattle>.Instance.TeamRoles = GetConqueringTeamRolesClone(teamIndex);
			List<uint> list = new List<uint>();
			list.Add((uint)stageID);
			list.Add((uint)teamIndex);
			List<uint> intArgs = list;
			return SendRPCRequest(ConqueringRpcRequestCmd.BattleStart, intArgs, null, timeout);
		}

		public ConqueringRpcReq SendBattleEndReq(float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.BattleEnd, null, null, timeout);
		}

		public ConqueringRpcReq SendRewardReq(int rewardID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)rewardID);
			List<uint> intArgs = list;
			return SendRPCRequest(ConqueringRpcRequestCmd.Reward, intArgs, null, timeout);
		}

		public ConqueringRpcReq SendRestartReq(float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.Restart, null, null, timeout);
		}

		public ConqueringRpcReq SendBCRestartReq(float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.BCRestart, null, null, timeout);
		}

		public ConqueringRpcReq SendTeamEdit(List<string> roleUIDs, float timeout = 0f)
		{
			return SendRPCRequest(ConqueringRpcRequestCmd.TeamEdit, null, roleUIDs, timeout);
		}

		public ConqueringRpcReq SendRecommendTeamReq(int stageID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)stageID);
			List<uint> intArgs = list;
			return SendRPCRequest(ConqueringRpcRequestCmd.RecommendTeam, intArgs, null, timeout);
		}

		private ConqueringRpcReq SendRPCRequest(ConqueringRpcRequestCmd cmd, List<uint> intArgs, List<string> strArgs, float timeout = 0f)
		{
			if (IsRpcCmdSending(cmd))
			{
				return null;
			}
			SetRpcCmdRequesting(cmd);
			ConqueringRpcReq conqueringRpcReq = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<ConqueringRpcReq>(timeout, new object[0]);
			if (conqueringRpcReq.Error == null)
			{
				conqueringRpcReq.Execute(cmd, intArgs, strArgs);
			}
			else
			{
				SetRpcCmdReceived(cmd);
			}
			return conqueringRpcReq;
		}

		public void OnClientCmdReceived(ConqueringRpcReplyCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			ConqueringRpcErrno conqueringRpcErrno = (ConqueringRpcErrno)intArgs[0];
			if (conqueringRpcErrno == ConqueringRpcErrno.Success)
			{
				switch (cmd)
				{
				case ConqueringRpcReplyCmd.Sync:
					HandleSyncReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.NewRound:
					HandleNewRoundReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.BattleStart:
					HandleBattleStartReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.BattleEnd:
					HandleBattleEndReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.Reward:
					HandleRewardReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.Restart:
					HandleRestartReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.BCRestart:
					HandleBCRestartReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.TeamEdit:
					HandleTeamEditReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.CreditUpdate:
					HandleCreditUpdateReplyCmd(intArgs, strArgs);
					break;
				case ConqueringRpcReplyCmd.RecommendTeam:
					HandleRecommendTeam(intArgs, strArgs);
					break;
				default:
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			else
			{
				switch (conqueringRpcErrno)
				{
				case ConqueringRpcErrno.SyncError:
					OnSyncErrorReceived();
					break;
				case ConqueringRpcErrno.NewRoundError:
					OnNewRoundErrorReceived();
					break;
				case ConqueringRpcErrno.BattleStartError:
					OnBattleStartErrorReceived();
					break;
				case ConqueringRpcErrno.RewardError:
					OnRewardErrorReceived();
					break;
				case ConqueringRpcErrno.RestartError:
					OnRestartErrorReceived();
					break;
				case ConqueringRpcErrno.TeamEditError:
					OnTeamEditErrorReceived();
					break;
				case ConqueringRpcErrno.CooldownNotOver:
					OnCooldownNotOverReceived((int)cmd);
					break;
				default:
					OnUnknownRpcCmdReceived((int)cmd);
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			if (SingletonBase<AsyncOpManager>.Instance.HasManagedAsyncOp(id))
			{
				ConqueringRpcReq managedAsyncOp = SingletonBase<AsyncOpManager>.Instance.GetManagedAsyncOp<ConqueringRpcReq>(id);
				managedAsyncOp.Done(ConqueringRpcReq.ToConqueringException(conqueringRpcErrno));
			}
		}

		private void UpdateData(string syncDataJson)
		{
			ConqueringSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(syncDataJson, ref obj))
			{
				Log.Error("Conquering sync data deserializing error");
				return;
			}
			InPeriod = obj.inPeriod == 1;
			MaxCredit = obj.maxCredit;
			CurCredit = obj.curCredit;
			Stage = obj.stage;
			Reward = obj.reward;
			ChallengedCount = obj.count;
			RoleOriData = obj.roleOriData;
			RoleStatus = obj.roleStatus;
			EnemyData = obj.enemyData;
			TeamData = obj.teamData;
			BCRefreshCount = obj.bcRefreshCount;
			StageWave = obj.stageWave;
			ShopId = obj.shopId;
			TeamCreditMax = obj.teamCreditMax;
			RoleHelperData = obj.helperRoleData;
			UseRoleHelperUid = obj.useHelperRoleUid;
		}

		private void UpdateRecommendData(string syncDataJson)
		{
			ConqueringRecommendSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(syncDataJson, ref obj))
			{
				Log.Error("Conquering Recommend Sync data deserializing error");
				return;
			}
			RecommendData = obj;
			RecommendData.ConvertSyncData();
		}

		private void HandleSyncReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			if (intArgs == null || intArgs.Count < 3)
			{
				Event.Dispatch(1, new ConqueringEvent(new ConqueringSyncEventArgs
				{
					Success = false
				}));
				return;
			}
			if (_rpcStringBuilder == null)
			{
				_rpcStringBuilder = new StringBuilder();
			}
			_rpcStringBuilder.Append(strArgs[0]);
			if (intArgs[1] == intArgs[2])
			{
				SetRpcCmdReceived(ConqueringRpcRequestCmd.Sync);
				Debug.Log("試煉之道:" + _rpcStringBuilder.ToString());
				UpdateData(_rpcStringBuilder.ToString());
				_rpcStringBuilder.Length = 0;
				_rpcStringBuilder = null;
				Event.Dispatch(1, new ConqueringEvent(new ConqueringSyncEventArgs
				{
					Success = true
				}));
			}
		}

		private void HandleNewRoundReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.NewRound);
			string syncDataJson = strArgs[0];
			UpdateData(syncDataJson);
			Event.Dispatch(2, new ConqueringEvent(new ConqueringNewRoundEventArgs
			{
				Success = true
			}));
		}

		private void HandleBattleStartReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.BattleStart);
			int stageID = (int)intArgs[0];
			Event.Dispatch(3, new ConqueringEvent(new ConqueringBattleStartEventArgs
			{
				Success = true,
				StageID = stageID
			}));
		}

		private void HandleBattleEndReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.BattleEnd);
			SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
			int stageID = (Stage = (int)intArgs[0]);
			Event.Dispatch(4, new ConqueringEvent(new ConqueringBattleEndEventArgs
			{
				Success = true,
				StageID = stageID
			}));
		}

		private void HandleRewardReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.Reward);
			int num = (int)intArgs[1];
			int giftBoxID = (int)intArgs[2];
			Reward = num;
			string json = strArgs[0];
			GiftBoxResultInfo obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Conquering reward data deserializing error");
				return;
			}
			Event.Dispatch(5, new ConqueringEvent(new ConqueringRewardEventArgs
			{
				Success = true,
				RewardID = num,
				GiftBoxID = giftBoxID,
				GiftResult = obj
			}));
		}

		private void HandleRestartReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.Restart);
			string syncDataJson = strArgs[0];
			UpdateData(syncDataJson);
			Event.Dispatch(6, new ConqueringEvent(new ConqueringRestartEventArgs
			{
				Success = true
			}));
		}

		private void HandleBCRestartReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.BCRestart);
			string syncDataJson = strArgs[0];
			UpdateData(syncDataJson);
			Event.Dispatch(6, new ConqueringEvent(new ConqueringRestartEventArgs
			{
				Success = true
			}));
		}

		private void HandleTeamEditReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.TeamEdit);
			string json = strArgs[0];
			ConqueringTeamSyncData obj = new ConqueringTeamSyncData();
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Conquering team data deserializing error");
				return;
			}
			TeamData = obj.teamData;
			UseRoleHelperUid = obj.useHelperRoleUid;
			Event.Dispatch(7, new ConqueringEvent(new ConqueringTeamEditEventArgs
			{
				Success = true
			}));
		}

		private void HandleCreditUpdateReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			int newCurCredit = (CurCredit = (int)intArgs[1]);
			Event.Dispatch(8, new ConqueringEvent(new ConqueringCreditUpdateEventArgs
			{
				Success = true,
				NewCurCredit = newCurCredit
			}));
		}

		private void HandleRecommendTeam(List<uint> intArgs, List<string> strArgs)
		{
			if (intArgs == null || intArgs.Count < 3)
			{
				Event.Dispatch(9, new ConqueringEvent(new ConqueringRecommendEventArgs
				{
					Success = false
				}));
				return;
			}
			if (_rpcRecommendStringBuilder == null)
			{
				_rpcRecommendStringBuilder = new StringBuilder();
			}
			_rpcRecommendStringBuilder.Append(strArgs[0]);
			if (intArgs[1] == intArgs[2])
			{
				Debug.Log("Data: " + _rpcRecommendStringBuilder);
				SetRpcCmdReceived(ConqueringRpcRequestCmd.RecommendTeam);
				UpdateRecommendData(_rpcRecommendStringBuilder.ToString());
				_rpcRecommendStringBuilder.Length = 0;
				_rpcRecommendStringBuilder = null;
				Event.Dispatch(9, new ConqueringEvent(new ConqueringRecommendEventArgs
				{
					Success = true
				}));
			}
		}

		private void OnSyncErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.Sync);
			Event.Dispatch(1, new ConqueringEvent(new ConqueringSyncEventArgs
			{
				Success = false
			}));
		}

		private void OnNewRoundErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.NewRound);
			Event.Dispatch(2, new ConqueringEvent(new ConqueringNewRoundEventArgs
			{
				Success = false
			}));
		}

		private void OnBattleStartErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.BattleStart);
			Event.Dispatch(3, new ConqueringEvent(new ConqueringBattleStartEventArgs
			{
				Success = false
			}));
		}

		private void OnBattleEndErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.BattleEnd);
			Event.Dispatch(4, new ConqueringEvent(new ConqueringBattleEndEventArgs
			{
				Success = false
			}));
		}

		private void OnRewardErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.Reward);
			Event.Dispatch(5, new ConqueringEvent(new ConqueringRewardEventArgs
			{
				Success = false
			}));
		}

		private void OnRestartErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.Restart);
			Event.Dispatch(6, new ConqueringEvent(new ConqueringRestartEventArgs
			{
				Success = false
			}));
		}

		private void OnTeamEditErrorReceived()
		{
			SetRpcCmdReceived(ConqueringRpcRequestCmd.TeamEdit);
			Event.Dispatch(7, new ConqueringEvent(new ConqueringTeamEditEventArgs
			{
				Success = false
			}));
		}

		private void OnCooldownNotOverReceived(int cmd)
		{
			SetRpcCmdReceived((ConqueringRpcRequestCmd)cmd);
		}

		private void OnUnknownRpcCmdReceived(int cmd)
		{
		}

		private void InitRpcCmdSendFlag()
		{
			_cmdSendFlag = new Dictionary<ConqueringRpcRequestCmd, bool>();
			IEnumerable<ConqueringRpcRequestCmd> enumerable = (IEnumerable<ConqueringRpcRequestCmd>)Enum.GetValues(typeof(ConqueringRpcRequestCmd));
			IEnumerator<ConqueringRpcRequestCmd> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_cmdSendFlag.Add(enumerator.Current, value: false);
			}
		}

		private bool IsRpcCmdSending(ConqueringRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Request Cmd {0}", cmd);
				return false;
			}
			return _cmdSendFlag[cmd];
		}

		private bool SetRpcCmdRequesting(ConqueringRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Cmd {0} to set Requesting", cmd);
				return false;
			}
			_cmdSendFlag[cmd] = true;
			return true;
		}

		private bool SetRpcCmdReceived(ConqueringRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Cmd {0} Received", cmd);
				return false;
			}
			_cmdSendFlag[cmd] = false;
			return true;
		}

		private List<RoleData>[] GetConqueringTeamRolesClone(int teamID)
		{
			ConqueringTeamData conqueringTeamData = SingletonBase<PlayerConquering>.Instance.TeamData[teamID];
			List<string> curRoleUIDs = conqueringTeamData.curRoleUIDs;
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			for (int i = 0; i < curRoleUIDs.Count; i++)
			{
				string text = curRoleUIDs[i];
				RoleData roleData = null;
				roleData = GetOriRoleData(text);
				if (roleData == null)
				{
					SingletonBase<PlayerConquering>.Instance.RoleHelperData.TryGetValue(text, out roleData);
				}
				if (roleData == null)
				{
					roleData = SingletonBase<PlayerRole>.Instance.GetRoleClone(text);
				}
				ConqueringRoleStatus conqueringRoleStatus = ((!RoleStatus.ContainsKey(text)) ? null : RoleStatus[text]);
				if (conqueringRoleStatus != null)
				{
					roleData.Hp = conqueringRoleStatus.hp;
					roleData.Ep = conqueringRoleStatus.ep;
					roleData.Cp = conqueringRoleStatus.cp;
				}
				if (i < 4)
				{
					array[0].Add(roleData);
				}
				else
				{
					array[1].Add(roleData);
				}
			}
			return array;
		}
	}
}
