using System;
using System.Collections.Generic;
using Game.Battle;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Gui.Component.Battle.Common;
using Game.Item;
using Game.Player.Common;
using Game.Player.Conquering;
using Game.Player.Currency;
using Game.Player.General;
using Game.Player.Gm;
using Game.Player.Role;
using Game.Player.Session;
using Game.Scene;
using Newtonsoft.Json;
using TitanConsole;
using TitanStack;
using UnityEngine;

namespace Game.Player.Battle
{
	public sealed class PlayerBattle : PlayerBase<PlayerBattle>
	{
		[JsonObject(MemberSerialization.OptIn)]
		public class BattleInput
		{
			[JsonProperty("type")]
			public BattleType type;

			[JsonProperty("mob_ids")]
			public List<int> mobIds;

			[JsonProperty("mob_uids")]
			public List<string> mobUids;

			[JsonProperty("mob_lv")]
			public int mobLv;

			[JsonProperty("enemy_roles")]
			public List<RoleData> enemyRoles;

			[JsonProperty("battle_scene_id")]
			public int battleSceneId;

			[JsonProperty("combat_state")]
			public int combatState;

			[JsonProperty("total_mob_ids")]
			public List<int> totalMobIds;

			[JsonProperty("mob_group_id")]
			public int mobGroupId;

			[JsonProperty("continue")]
			public bool couldContinue;

			[JsonProperty("deployment")]
			public int battleKind;

			[JsonProperty("retreat_rate")]
			public int retreatRate;

			[JsonProperty("trigger_id")]
			public int triggerId;

			[JsonProperty("now_wave")]
			public int nowWave;

			[JsonProperty("max_wave")]
			public int maxWave;

			[JsonProperty("has_next")]
			public bool hasNext;

			[JsonProperty("non_player_team")]
			public bool NonPlayerTeam;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("map_deployment")]
			public Dictionary<int, DeploymentInfo> DeploymentInfos;

			[JsonProperty("owner_uid")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, string> ownerUid;

			[JsonProperty("at_bonus")]
			public List<ATBonusData> aTBonus;

			[JsonProperty("timeline")]
			public SyncTimeline timeline;

			[JsonProperty("cost_update")]
			public List<RoleDataUpdate> costUpdate;

			[JsonProperty("roles_data_update")]
			public List<RoleDataUpdate> roleDataUpdate;

			[JsonProperty("battle_attack_info")]
			public List<BattleAttackInfo> battleAttackInfo;

			[JsonProperty("team_roles")]
			public List<RoleData>[] TeamRoles;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class BattleInfo
		{
			[JsonProperty("is_battle_finish")]
			public bool isBattleFinish;

			[JsonProperty("is_game_win")]
			public bool isGameWin;

			[JsonProperty("is_retreat")]
			public bool isRetreat;

			[JsonProperty("is_sbreaking")]
			public bool isSbreaking;

			[JsonProperty("changed")]
			public bool changed;

			[JsonProperty("total_damage")]
			public int totalDamage;

			[JsonProperty("continued_times")]
			public int continuedTimes;

			[JsonProperty("resume_opening")]
			public bool resumeOpening;
		}

		[JsonObject(MemberSerialization.OptOut)]
		public class TestData
		{
			[JsonProperty("mob_ids")]
			public List<int> mobIds = new List<int> { 100101, 100102, 100103 };

			[JsonProperty("mob_lv")]
			public int mobLv = 1;

			[JsonProperty("enemy_roles")]
			public List<RoleData> enemyRoles;

			[JsonProperty("combat_state")]
			public int combatState = 1;

			[JsonProperty("mob_group_id")]
			public int mobGroupId = 1;

			[JsonProperty("deployment")]
			public int deployment;

			[JsonProperty("battle_scene_id")]
			public int battleSceneId = 1;

			[JsonProperty("continue")]
			public bool isContinue = true;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class SyncTimeline
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("timeline_infos")]
			public Dictionary<int, RpcTimelineInfo> timelineInfos = new Dictionary<int, RpcTimelineInfo>();
		}

		private const string _GM_BATTLE_CMD = "battle";

		private const string _GM_BATTLE_UNLOCKV_SUB_CMD = "unlockv";

		private ATBonusData _previousAtBonusData;

		private BattleAiMode _aiMode;

		private SpeedModType _speedMod;

		private bool _endOfReward = true;

		private List<RoleData> _enemyPreLoadData;

		private List<List<int>> _rolesHpRecord = new List<List<int>>();

		private bool _isRoomMaker;

		private BattleEvent _emptyEvent;

		private bool _nonPlayerTeam;

		private int _eventType;

		private PollingState _pollingState;

		private BattleCmd _battleCmd;

		private List<BattleAttackInfo> _battleAttackInfos;

		private Queue<Action> _rpcCmds = new Queue<Action>();

		private DataSegment<BattleInput> _startDataSegment;

		private DataSegment<List<RoleData>> _resumeDataSegment;

		private bool _isLoadBattle;

		public bool IsUnlimited;

		public bool vLocked = true;

		public bool IsLoadBattle => _isLoadBattle;

		public List<int> PreLoadMobIDs { get; set; }

		public List<RoleData> PreLoadHumans
		{
			get
			{
				List<RoleData> list = new List<RoleData>();
				if (TeamRoles != null)
				{
					for (int i = 0; i < TeamRoles[0].Count; i++)
					{
						list.Add(TeamRoles[0][i]);
					}
				}
				if (_enemyPreLoadData != null)
				{
					for (int j = 0; j < _enemyPreLoadData.Count; j++)
					{
						list.Add(_enemyPreLoadData[j]);
					}
				}
				return list;
			}
		}

		public int BattleSceneID { get; set; }

		public Queue<BattleCmd> Cmds { get; set; }

		public BattleType Type { get; set; }

		public BattleType UIType => (Type == BattleType.Arena || Type == BattleType.Conquering) ? BattleType.Arena : BattleType.Normal;

		public BattleRolesPropertyMng RolesAttributeMng { get; private set; }

		public BattlePacket BattlePacket { get; private set; }

		public bool IsInBattle { get; private set; }

		public bool IsGameWin { get; set; }

		public bool IsBattleFinish { get; set; }

		public bool IsRetreat { get; set; }

		public bool IsSbreaking { get; set; }

		public bool IsEntrustAI => _aiMode == BattleAiMode.Simple || _aiMode == BattleAiMode.Complex;

		// Offline build: the battle mode pref is scoped to the account, not just the uid. The
		// offline server hands every account the same uid ("1", SyncChannels.GeneralUid) and
		// PlayerPrefs survive an overwrite install, so a uid-only key would carry one account's
		// 自动/半自动 into every other account on the device -- a brand-new account's opening fight
		// would play itself, with the mode button not even unlocked at that point. The key also
		// differs from the original "BattleAiMode" so an old install's saved mode is never read.
		// No entry for this account -> GetIntPrefData falls back to 0 (BattleAiMode.None, manual).
		private static string AiModePrefKey()
		{
			PlayerGeneral general = SingletonBase<PlayerGeneral>.Instance;
			return general.Acc + "_OfflineBattleAiMode";
		}

		public BattleAiMode AiMode
		{
			get
			{
				return _aiMode;
			}
			set
			{
				string uid = SingletonBase<PlayerGeneral>.Instance.Uid;
				if (_aiMode != value)
				{
					_aiMode = value;
					SetIntPrefData(uid, AiModePrefKey(), (int)_aiMode);
				}
			}
		}

		public SpeedModType SpeedMod
		{
			get
			{
				return _speedMod;
			}
			set
			{
				string uid = SingletonBase<PlayerGeneral>.Instance.Uid;
				if (_speedMod != value)
				{
					_speedMod = value;
					SetIntPrefData(uid, "BattleSpeedMode", (int)_speedMod);
				}
			}
		}

		public Reward RewardData { get; set; }

		public List<RoleData>[] TeamRoles { get; set; }

		public int RetreatRate { get; set; }

		public int TriggerId { get; set; }

		public bool IsResume { get; set; }

		public bool ResumeOpening { get; set; }

		public int ContinuedTimes { get; set; }

		public bool CanChange { get; private set; }

		public Dictionary<int, RpcTimelineInfo> Timeline { get; set; }

		public List<ATBonusData> ATBonusDatas { get; set; }

		public ATBonusData FirstATBonusData
		{
			get
			{
				if (_previousAtBonusData != null)
				{
					return _previousAtBonusData;
				}
				return ATBonusDatas[0];
			}
		}

		public ATBonusData LastATBonusData => ATBonusDatas[ATBonusDatas.Count - 1];

		public bool IsTriggerBattle => (TriggerId != 0) ? true : false;

		public Dictionary<string, RoleData> OriginalRoles { get; set; }

		public Dictionary<string, RoleData> BattleRolesDic { get; set; }

		public List<RoleData> BattleRoles { get; set; }

		public bool EndOfReward => _endOfReward;

		public int TotalDamage { get; private set; }

		public int NowWave { get; set; }

		public int MaxWave { get; set; }

		public bool HasNext { get; set; }

		public bool ShowRemainedBattle { get; set; }

		public EventDispatcher<BattleEvent> Event { get; private set; }

		public bool IsMyTurn()
		{
			int firstRoleOrder = GetFirstRoleOrder();
			if (firstRoleOrder < 0)
			{
				return _isRoomMaker;
			}
			if (BattleRoles[firstRoleOrder].owner == null && _isRoomMaker)
			{
				return true;
			}
			if (BattleRoles[firstRoleOrder] != null && BattleRoles[firstRoleOrder].owner == SingletonBase<PlayerGeneral>.Instance.Uid)
			{
				return true;
			}
			return false;
		}

		public bool HasNextBattle()
		{
			return HasNext && IsGameWin;
		}

		public void StartBattle()
		{
			if (!BattleRpcClickFlag.StartBattle)
			{
				BattleRpcClickFlag.StartBattle = true;
				if (_isRoomMaker)
				{
					ServerRpc.PlayerBattleServerCmd(117u, null, null);
				}
			}
		}

		public void Attack(List<int> attackersOrder, List<int> attackeesOrder, int skillId, Point targerPoint)
		{
			if (IsBattleFinish)
			{
				if ((bool)SceneBattle.FInstanced)
				{
					SceneBattle.FInstanced.CancelCurrentState();
				}
				return;
			}
			List<string> list = new List<string>();
			List<int> list2 = new List<int>(attackersOrder);
			for (int i = 0; i < list2.Count; i++)
			{
				List<int> list3;
				List<int> list4 = (list3 = list2);
				int index;
				int index2 = (index = i);
				index = list3[index];
				list4[index2] = index + 1;
			}
			List<int> list5 = new List<int>(attackeesOrder);
			for (int j = 0; j < list5.Count; j++)
			{
				List<int> list6;
				List<int> list7 = (list6 = list5);
				int index;
				int index3 = (index = j);
				index = list6[index];
				list7[index3] = index + 1;
			}
			list.Add(JsonConvert.SerializeObject(list2));
			list.Add(JsonConvert.SerializeObject(list5));
			list.Add(JsonConvert.SerializeObject(skillId));
			list.Add(JsonConvert.SerializeObject(targerPoint));
			ServerRpc.PlayerBattleServerCmd(101u, null, list);
		}

		public void Retreat()
		{
			ServerRpc.PlayerBattleServerCmd(102u, null, null);
		}

		public void Spell(int attacker, int skillId, Point targetPoint)
		{
			if (IsBattleFinish)
			{
				if ((bool)SceneBattle.FInstanced)
				{
					SceneBattle.FInstanced.CancelCurrentState();
				}
				return;
			}
			List<int> list = new List<int>();
			list.Add(attacker + 1);
			list.Add(skillId);
			List<string> list2 = new List<string>();
			list2.Add(JsonConvert.SerializeObject(targetPoint));
			ServerRpc.PlayerBattleServerCmd(103u, list, list2);
		}

		public void Move(int mover, Point targetPoint)
		{
			if (IsBattleFinish)
			{
				if ((bool)SceneBattle.FInstanced)
				{
					SceneBattle.FInstanced.CancelCurrentState();
				}
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(mover + 1);
				list.Add(targetPoint.x);
				list.Add(targetPoint.y);
				ServerRpc.PlayerBattleServerCmd(104u, list, null);
			}
		}

		public void Use(List<int> attackersOrder, List<int> attackeesOrder, ItemStruct item, Point targerPoint)
		{
			List<string> list = new List<string>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>(attackersOrder);
			for (int i = 0; i < list3.Count; i++)
			{
				List<int> list4;
				List<int> list5 = (list4 = list3);
				int index;
				int index2 = (index = i);
				index = list4[index];
				list5[index2] = index + 1;
			}
			List<int> list6 = new List<int>(attackeesOrder);
			for (int j = 0; j < list6.Count; j++)
			{
				List<int> list7;
				List<int> list8 = (list7 = list6);
				int index;
				int index3 = (index = j);
				index = list7[index];
				list8[index3] = index + 1;
			}
			list2.Add(item.SlotId);
			list2.Add(item.Id);
			list.Add(JsonConvert.SerializeObject(list3));
			list.Add(JsonConvert.SerializeObject(list6));
			list.Add(JsonConvert.SerializeObject(targerPoint));
			ServerRpc.PlayerBattleServerCmd(106u, list2, list);
		}

		public void SBreak(int speller)
		{
			if (IsBattleFinish)
			{
				if ((bool)SceneBattle.FInstanced)
				{
					SceneBattle.FInstanced.CancelCurrentState();
				}
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(speller + 1);
				ServerRpc.PlayerBattleServerCmd(108u, list, null);
			}
		}

		public void Wait()
		{
			ServerRpc.PlayerBattleServerCmd(105u, null, null);
		}

		public void EndReward()
		{
			SendRolesHpRecord();
			if (_isRoomMaker)
			{
				ServerRpc.PlayerBattleServerCmd(107u, null, null);
			}
		}

		public void StartTurn()
		{
			if (!IsResume)
			{
				CanChange = true;
			}
			else
			{
				IsResume = false;
			}
			List<int> list = new List<int>();
			list.Add((int)AiMode);
			ServerRpc.PlayerBattleServerCmd(109u, list, null);
		}

		public void UpdateRoleData(RoleDataUpdate rolesDataUpdate)
		{
			UpdateByNormalCast(rolesDataUpdate.roleUpdate);
			UpdateByStatus(rolesDataUpdate.roleUpdateByStatus);
			List<int> list = new List<int>();
			for (int i = 0; i < BattleRoles.Count; i++)
			{
				list.Add(BattleRoles[i].Hp);
			}
			_rolesHpRecord.Add(list);
		}

		public void SendRolesHpRecord()
		{
			if (_isRoomMaker)
			{
				List<string> list = new List<string>();
				list.Add(JsonConvert.SerializeObject(_rolesHpRecord));
				_rolesHpRecord = new List<List<int>>();
				ServerRpc.PlayerBattleServerCmd(115u, null, list);
			}
		}

		public void SendErrorDataInfo()
		{
			List<string> list = new List<string>();
			list.Add(JsonConvert.SerializeObject(BattleRoles));
			ServerRpc.PlayerBattleServerCmd(999u, null, list);
		}

		public void Continue(bool isContinue = true, ContinueCostType costType = ContinueCostType.Currency)
		{
			IsBattleFinish = false;
			List<int> list = new List<int>();
			if (isContinue)
			{
				list.Add(1);
			}
			else
			{
				list.Add(0);
			}
			list.Add((int)costType);
			ServerRpc.PlayerBattleServerCmd(110u, list, null);
		}

		public void RequestAction()
		{
			if (IsMyTurn())
			{
				List<int> list = new List<int>();
				list.Add((int)_aiMode);
				ServerRpc.PlayerBattleServerCmd(111u, list, null);
			}
		}

		public void OpeningSkill()
		{
			_battleCmd = new BattleCmd();
			ServerRpc.PlayerBattleServerCmd(114u, null, null);
		}

		public void ResetCheckpoint()
		{
			if (_isRoomMaker)
			{
				ServerRpc.PlayerBattleServerCmd(116u, null, null);
			}
		}

		public void RaidResume()
		{
			ServerRpc.PlayerBattleServerCmd(118u, null, null);
		}

		public void RaidBattleFinishRelease()
		{
			SceneExploration instance = SceneExploration.Instance;
			instance.LaunchScene();
			if (!SingletonBase<PlayerBattle>.Instance.HasNextBattle())
			{
				SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
			}
			SceneBattle fInstanced = SceneBattle.FInstanced;
			fInstanced.ReleaseBattleResource();
			SingletonBase<PlayerBattle>.Instance.EndReward();
		}

		public void SetIsLoadBattle(bool isLoadBattle)
		{
			_isLoadBattle = isLoadBattle;
		}

		private void Awake()
		{
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(1, OnGMCmd);
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnClientGmCmdEvent);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			_emptyEvent = new BattleEvent();
			Event = new EventDispatcher<BattleEvent>();
			Cmds = new Queue<BattleCmd>();
			RolesAttributeMng = new BattleRolesPropertyMng();
			BattleSceneID = 1;
			BattlePacket = new BattlePacket();
			IsGameWin = false;
		}

		private void OnDestroy()
		{
			if (RolesAttributeMng != null)
			{
				RolesAttributeMng.Clear();
			}
			if (Cmds != null)
			{
				Cmds.Clear();
			}
			Event = null;
			RolesAttributeMng = null;
			_emptyEvent = null;
			BattlePacket = null;
			Cmds = null;
		}

		private void OnGMCmd(GmEvent evt)
		{
			if ((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "battle")
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = evt.EventArgs as ServerGmCmdSendEventArgs;
				switch (serverGmCmdSendEventArgs.Inputs[0])
				{
				case "start":
				{
					TestData testData = new TestData();
					if (serverGmCmdSendEventArgs.Inputs.Count > 1)
					{
						if (Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[1]) == 1)
						{
							testData.mobIds.Clear();
							testData.combatState = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[2]);
							testData.deployment = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[3]);
							testData.mobLv = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[4]);
							for (int i = 5; i < serverGmCmdSendEventArgs.Inputs.Count; i++)
							{
								int result = 0;
								if (int.TryParse(serverGmCmdSendEventArgs.Inputs[i], out result))
								{
									testData.mobIds.Add(result);
								}
							}
						}
						else if (Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[1]) == 2)
						{
							testData.mobIds.Clear();
							testData.combatState = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[2]);
							testData.deployment = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[3]);
							testData.mobLv = Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[4]);
							string[] array = new string[4];
							string[] substitues = new string[4];
							for (int j = 0; j < 4; j++)
							{
								array[j] = SingletonBase<PlayerRole>.Instance.RolePool[Convert.ToInt32(serverGmCmdSendEventArgs.Inputs[j + 5])].uid;
							}
							SingletonBase<PlayerRole>.Instance.SetTeamOrder(array, substitues);
							for (int k = 9; k < serverGmCmdSendEventArgs.Inputs.Count; k++)
							{
								int result2 = 0;
								if (int.TryParse(serverGmCmdSendEventArgs.Inputs[k], out result2))
								{
									testData.mobIds.Add(result2);
								}
							}
						}
					}
					serverGmCmdSendEventArgs.Inputs.Clear();
					serverGmCmdSendEventArgs.Inputs.Add("start");
					serverGmCmdSendEventArgs.Inputs.Add(JsonConvert.SerializeObject(testData));
					break;
				}
				}
			}
			if ((evt.EventArgs as ServerGmCmdSendEventArgs).Cmd == "skill")
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs2 = evt.EventArgs as ServerGmCmdSendEventArgs;
				switch (serverGmCmdSendEventArgs2.Inputs[0])
				{
				case "unlimited":
				{
					IsUnlimited = !IsUnlimited;
					string text = string.Format("{0} [{1}]", "Skill Unlimited", IsUnlimited);
					text = TitanConsole.Console.Color(text, "FFFF00");
					TitanConsole.Console.Print(text);
					serverGmCmdSendEventArgs2.Inputs.Clear();
					serverGmCmdSendEventArgs2.Inputs.Add("unlimited");
					serverGmCmdSendEventArgs2.Inputs.Add(IsUnlimited.ToString());
					break;
				}
				}
			}
		}

		private void OnClientGmCmdEvent(GmEvent e)
		{
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = (ClientGmCmdExecEventArgs)e.EventArgs;
			if (clientGmCmdExecEventArgs.Cmd.Equals("battle") && clientGmCmdExecEventArgs.Inputs.Count >= 1)
			{
				string text = clientGmCmdExecEventArgs.Inputs[0];
				if (text.Equals("unlockv"))
				{
					vLocked = false;
				}
			}
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			BattleRpcClickFlag.StartBattle = false;
		}

		public void OnClientCmdReceived(BattleRpcClientCmd cmd, List<int> intargs, List<string> strargs)
		{
			if (!IsInBattle && cmd != BattleRpcClientCmd.ShowLoading && cmd != BattleRpcClientCmd.StartBattle && cmd != BattleRpcClientCmd.EndReward && cmd != BattleRpcClientCmd.Roles && cmd != BattleRpcClientCmd.Resume && cmd != BattleRpcClientCmd.Error)
			{
				_rpcCmds.Enqueue(delegate
				{
					OnClientCmdReceived(cmd, intargs, strargs);
				});
				return;
			}
			switch (cmd)
			{
			case BattleRpcClientCmd.StartBattle:
				HandleServerStart(strargs);
				break;
			case BattleRpcClientCmd.EndBattle:
				HandleServerEnd(strargs);
				break;
			case BattleRpcClientCmd.Attack:
				HandleAttack(strargs);
				break;
			case BattleRpcClientCmd.Retreat:
				HandleRetreat(intargs);
				break;
			case BattleRpcClientCmd.Spell:
				HandleSpell(intargs, strargs);
				break;
			case BattleRpcClientCmd.Move:
				HandleMove(strargs);
				break;
			case BattleRpcClientCmd.SBreak:
				HandleSBreak(intargs);
				break;
			case BattleRpcClientCmd.Wait:
				HandleWait();
				break;
			case BattleRpcClientCmd.EndReward:
				HandleEndReward();
				break;
			case BattleRpcClientCmd.StartTurn:
				HandleStartTurn(strargs);
				break;
			case BattleRpcClientCmd.Continue:
				HandleContinue(intargs, strargs);
				break;
			case BattleRpcClientCmd.RoleStatusFlag:
				HandleRoleStatusFlag(intargs, strargs);
				break;
			case BattleRpcClientCmd.Resume:
				HandleResume(strargs);
				break;
			case BattleRpcClientCmd.Retarget:
				HandleRetarget(intargs, strargs);
				break;
			case BattleRpcClientCmd.Roles:
				HandleRoles(strargs);
				break;
			case BattleRpcClientCmd.SingleRetreat:
				HandleSingleRetreat(intargs, strargs);
				break;
			case BattleRpcClientCmd.OpeningSkill:
				HandleOpeningSkill(strargs);
				break;
			case BattleRpcClientCmd.SkillTarryChange:
				HandleSkillTarryChange(intargs);
				break;
			case BattleRpcClientCmd.SpellingTarryChange:
				HandleSpellingTarryChange(intargs);
				break;
			case BattleRpcClientCmd.RetreatRateChange:
				HandleRetreatRateChange(intargs);
				break;
			case BattleRpcClientCmd.Change:
				HandleChange(intargs, strargs);
				break;
			case BattleRpcClientCmd.ItemRange:
				HandleItemRange(intargs);
				break;
			case BattleRpcClientCmd.AttrUpdate:
				HandleAttrUpdate(intargs);
				break;
			case BattleRpcClientCmd.SkillPolling:
				HandleSkillPolling(intargs, strargs);
				break;
			case BattleRpcClientCmd.EndTurn:
				HandleEndTurn(strargs);
				break;
			case BattleRpcClientCmd.TotalDamage:
				HandleTotalDamage(intargs);
				break;
			case BattleRpcClientCmd.ResetCheckpoint:
				HandleResetCheckpoint(intargs);
				break;
			case BattleRpcClientCmd.ShowLoading:
				HandleShowLoading(intargs);
				break;
			case BattleRpcClientCmd.RequestAction:
				HandleRequestAction(intargs);
				break;
			case BattleRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Debug.LogWarning($"PlayerBattle:OnClientCmdReceived: Unknown cmd '{cmd}' received");
				break;
			}
		}

		private void HandleErrorCmd(List<int> intargs, List<string> strargs)
		{
			BattleRpcErrno errno = (BattleRpcErrno)intargs[0];
			BattleRpcErrorEventArgs battleRpcErrorEventArgs = new BattleRpcErrorEventArgs();
			battleRpcErrorEventArgs.Errno = errno;
			BattleRpcErrorEventArgs battleRpcErrorEventArgs2 = battleRpcErrorEventArgs;
			Event.Dispatch(65535, new BattleEvent(battleRpcErrorEventArgs2));
		}

		private void HandleServerStart(List<string> strargs)
		{
			string segment = strargs[0];
			if (_startDataSegment == null)
			{
				_startDataSegment = new DataSegment<BattleInput>();
			}
			_startDataSegment.Recover(segment);
			if (!_startDataSegment.IsRecovered)
			{
				return;
			}
			IsResume = false;
			IsGameWin = false;
			TotalDamage = 0;
			ContinuedTimes = 0;
			ResumeOpening = false;
			_rolesHpRecord = new List<List<int>>();
			if (BR.GDeveLogBattle)
			{
				Debug.Log("PlayerBattle:HandleServerStart: ");
			}
			if (_startDataSegment.Data.TeamRoles != null)
			{
				if (TeamRoles != null)
				{
					Debug.LogError("there's a team for battle at client, but still get a team from server");
				}
				TeamRoles = _startDataSegment.Data.TeamRoles;
				_startDataSegment.Data.TeamRoles = null;
			}
			else if (TeamRoles == null)
			{
				TeamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRolesClone();
			}
			SetBattleRole(_startDataSegment.Data);
			SetBattleRoleDic();
			InitBattle(_startDataSegment.Data);
			if (_startDataSegment.Data.costUpdate != null)
			{
				for (int i = 0; i < _startDataSegment.Data.costUpdate.Count; i++)
				{
					UpdateRoleData(_startDataSegment.Data.costUpdate[i]);
				}
			}
			if (_startDataSegment.Data.roleDataUpdate != null)
			{
				for (int j = 0; j < _startDataSegment.Data.roleDataUpdate.Count; j++)
				{
					UpdateRoleData(_startDataSegment.Data.roleDataUpdate[j]);
				}
			}
			_startDataSegment = null;
			while (_rpcCmds.Count > 0)
			{
				_rpcCmds.Dequeue()();
			}
			SingletonBase<PlayerBattle>.Instance.SendRolesHpRecord();
			BattleRpcClickFlag.StartBattle = false;
			Event.Dispatch(2, _emptyEvent);
		}

		private void _subReplaceLeakDict(RoleDataUpdate cSrc)
		{
			using (Dictionary<int, RoleUpdateByStatusSync>.KeyCollection.Enumerator enumerator = cSrc.roleUpdateByStatus.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RoleUpdateByStatusSync roleUpdateByStatusSync = cSrc.roleUpdateByStatus[enumerator.Current];
					CommonUtil.ReplaceEnumKeyDictionary(RoleAttributeComparer.CommInst, ref roleUpdateByStatusSync.roleUpdate);
				}
			}
		}

		private void HandleServerEnd(List<string> strargs)
		{
			string text = strargs[0];
			Reward obj = null;
			IsBattleFinish = true;
			IsRetreat = false;
			if (text != string.Empty)
			{
				bool obj2 = false;
				JsonSerializationUtil.DeserializeObject(text, ref obj2);
				IsGameWin = obj2;
			}
			if (IsGameWin)
			{
				string json = strargs[1];
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				string json2 = strargs[2];
				if (_battleAttackInfos != null && _battleAttackInfos.Count > 0)
				{
					for (int num = _battleAttackInfos.Count - 1; num >= 0; num--)
					{
						_battleAttackInfos[num].Dispose();
						_battleAttackInfos[num] = null;
						_battleAttackInfos.RemoveAt(num);
					}
				}
				JsonSerializationUtil.DeserializeObject(json2, ref _battleAttackInfos);
				if (_battleAttackInfos != null && _battleAttackInfos.Count > 0)
				{
					for (int i = 0; i < _battleAttackInfos.Count; i++)
					{
						_subReplaceLeakDict(_battleAttackInfos[i].costUpdate);
						_subReplaceLeakDict(_battleAttackInfos[i].roleDataUpdate);
					}
				}
			}
			if (obj != null && obj.sepiths != null)
			{
				CommonUtil.ReplaceEnumKeyDictionary(CurrencyTypeComparer.CommInst, ref obj.sepiths);
			}
			if (RewardData != null)
			{
				RewardData.Dispose();
				RewardData = null;
			}
			RewardData = obj;
			BattleEvent evt = new BattleEvent(new BattleEndEventArgs
			{
				HasNext = HasNext
			});
			Event.Dispatch(1, evt);
		}

		private void HandleAttack(List<string> strargs)
		{
			_battleCmd = new BattleCmd();
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref _battleCmd.movePosition);
			IsSbreaking = false;
			_eventType = 3;
		}

		private void HandleRetreat(List<int> intargs)
		{
			_battleCmd = new BattleCmd();
			IsRetreat = intargs[0] > 0;
			if (IsRetreat)
			{
				SetBackBattleRole();
			}
			RetreatRate = intargs[1];
			_eventType = 4;
		}

		private void HandleSpell(List<int> intargs, List<string> strargs)
		{
			_battleCmd = new BattleCmd();
			int index = intargs[0];
			RoleData roleData = BattleRoles[index];
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref _battleCmd.spellingInfo);
			roleData.spellingInfo = _battleCmd.spellingInfo;
			_eventType = 5;
		}

		private void HandleMove(List<string> strargs)
		{
			_battleCmd = new BattleCmd();
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref _battleCmd.movePosition);
			_eventType = 6;
		}

		private void HandleSBreak(List<int> intargs)
		{
			if (intargs.Count > 0)
			{
				bool flag = false;
				if (intargs[0] == 1)
				{
					flag = true;
				}
				IsSbreaking = flag;
				Event.Dispatch(8, new BattleEvent(flag));
			}
		}

		private void HandleWait()
		{
			_battleCmd = new BattleCmd();
			_eventType = 7;
		}

		private void HandleEndReward()
		{
			IsInBattle = false;
			_endOfReward = true;
			if (_battleAttackInfos != null)
			{
				for (int i = 0; i < _battleAttackInfos.Count; i++)
				{
					BattleAttackInfo battleAttackInfo = _battleAttackInfos[i];
					UpdateRoleData(battleAttackInfo.roleDataUpdate);
				}
				_battleAttackInfos = null;
			}
			SetBackBattleRole();
			BattleEvent evt = new BattleEvent(new BattleEndRewardEventArgs
			{
				HasNext = HasNext
			});
			Event.Dispatch(9, evt);
			_isRoomMaker = false;
			Cmds.Clear();
		}

		private void HandleStartTurn(List<string> strargs)
		{
			_previousAtBonusData = null;
			BattleCmd battleCmd = new BattleCmd();
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref battleCmd.battleAttackInfo);
			battleCmd.eventType = 10;
			Cmds.Enqueue(battleCmd);
			Event.Dispatch(10, _emptyEvent);
		}

		private void HandleContinue(List<int> intargs, List<string> strargs)
		{
			BattleCmd battleCmd = new BattleCmd();
			ContinuedTimes = intargs[0];
			string json = strargs[0];
			bool obj = false;
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			json = strargs[1];
			JsonSerializationUtil.DeserializeObject(json, ref battleCmd.battleAttackInfo);
			json = strargs[2];
			SyncTimeline obj2 = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj2);
			Timeline = obj2.timelineInfos;
			battleCmd.eventType = 11;
			Cmds.Enqueue(battleCmd);
			Event.Dispatch(11, _emptyEvent);
		}

		private void HandleRoleStatusFlag(List<int> intargs, List<string> strargs)
		{
			int index = intargs[0];
			RoleData roleData = BattleRoles[index];
			Dictionary<RoleStatusFlag, int> obj = null;
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref obj, new LuaTableConverter());
			CommonUtil.ReplaceEnumKeyDictionary(RoleStatusFlagComparer.CommInst, ref obj);
			roleData.StatusFlag = obj;
			roleData.OnStatusFlagChanged();
			Event.Dispatch(12, new BattleEvent(roleData.uid));
		}

		private void HandleResume(List<string> strargs)
		{
			string segment = strargs[0];
			if (_resumeDataSegment == null)
			{
				_resumeDataSegment = new DataSegment<List<RoleData>>();
			}
			_resumeDataSegment.Recover(segment);
			if (!_resumeDataSegment.IsRecovered)
			{
				return;
			}
			_rpcCmds.Clear();
			BattleInput obj = null;
			BattleInfo obj2 = null;
			string json = strargs[1];
			string json2 = strargs[2];
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			JsonSerializationUtil.DeserializeObject(json2, ref obj2);
			IsResume = true;
			_isRoomMaker = true;
			BattleRoles = _resumeDataSegment.Data;
			_resumeDataSegment.Data = null;
			_resumeDataSegment = null;
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			for (int i = 0; i < BattleRoles.Count; i++)
			{
				if (BattleRoles[i].faction == EnTeam.Player)
				{
					if (i < 4)
					{
						array[0].Add(BattleRoles[i]);
					}
					else
					{
						array[1].Add(BattleRoles[i]);
					}
				}
				else if (BattleRoles[i].CraftGroup != 0)
				{
					if (_enemyPreLoadData == null)
					{
						_enemyPreLoadData = new List<RoleData>();
					}
					_enemyPreLoadData.Add(BattleRoles[i]);
				}
				BattleRoles[i].OnStatusFlagChanged();
			}
			if (TeamRoles == null)
			{
				TeamRoles = array;
			}
			SwapRoleBackToDungeon(BattleRoles, TeamRoles);
			SetBattleRoleDic();
			InitBattle(obj);
			if (obj2 != null)
			{
				IsBattleFinish = obj2.isBattleFinish;
				IsGameWin = obj2.isGameWin;
				IsRetreat = obj2.isRetreat;
				IsSbreaking = obj2.isSbreaking;
				CanChange = !obj2.changed;
				TotalDamage = obj2.totalDamage;
				ContinuedTimes = obj2.continuedTimes;
				ResumeOpening = obj2.resumeOpening;
			}
			Event.Dispatch(2, _emptyEvent);
		}

		private void HandleRetarget(List<int> intargs, List<string> strargs)
		{
			int num = intargs[0];
			if (BattleRoles != null && BattleRoles.Count > num)
			{
				string json = strargs[0];
				SpellingInfo obj = null;
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				RoleData roleData = BattleRoles[num];
				roleData.spellingInfo = obj;
				Event.Dispatch(14, new BattleEvent(roleData.uid));
			}
		}

		private void HandleRoles(List<string> strargs)
		{
			List<RoleData> obj = null;
			string json = strargs[0];
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			BattleRoles = obj;
			SetBattleRoleDic();
			IsGameWin = true;
		}

		private void HandleSingleRetreat(List<int> intargs, List<string> strargs)
		{
			BattleCmd battleCmd = new BattleCmd();
			battleCmd.skillId = intargs[0];
			string json = strargs[0];
			SyncTimeline obj = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			Timeline = obj.timelineInfos;
			json = strargs[1];
			JsonSerializationUtil.DeserializeObject(json, ref battleCmd.aTBonusData);
			AddATBonusData(battleCmd.aTBonusData);
			battleCmd.eventType = 13;
			Cmds.Enqueue(battleCmd);
			Event.Dispatch(13, _emptyEvent);
		}

		private void HandleOpeningSkill(List<string> strargs)
		{
			if (_battleCmd != null)
			{
				string json = strargs[0];
				SyncTimeline obj = null;
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				Timeline = obj.timelineInfos;
				_battleCmd.eventType = 15;
				Cmds.Enqueue(_battleCmd);
				_battleCmd = null;
				Event.Dispatch(15, _emptyEvent);
			}
		}

		private void HandleSkillTarryChange(List<int> intargs)
		{
			int num = intargs[0];
			int key = intargs[1];
			int value = 100;
			if (intargs.Count > 2)
			{
				value = intargs[2];
			}
			RoleData roleData = BattleRoles[num];
			if (roleData.SkillTarryChange.ContainsKey(key))
			{
				roleData.SkillTarryChange[key] = value;
			}
			else
			{
				roleData.SkillTarryChange.Add(key, value);
			}
			Event.Dispatch(17, new BattleEvent(num));
		}

		private void HandleSpellingTarryChange(List<int> intargs)
		{
			int num = intargs[0];
			ElementType key = (ElementType)intargs[1];
			int value = 100;
			if (intargs.Count > 2)
			{
				value = intargs[2];
			}
			RoleData roleData = BattleRoles[num];
			if (roleData.SpellingTarryChange.ContainsKey((int)key))
			{
				roleData.SpellingTarryChange[(int)key] = value;
			}
			else
			{
				roleData.SpellingTarryChange.Add((int)key, value);
			}
			Event.Dispatch(18, new BattleEvent(num));
		}

		private void HandleRetreatRateChange(List<int> intargs)
		{
			int num = intargs[0];
			int retreatRate = intargs[1];
			RoleData roleData = BattleRoles[num];
			roleData.retreatRate = retreatRate;
			Event.Dispatch(19, new BattleEvent(num));
		}

		private void HandleChange(List<int> intargs, List<string> strargs)
		{
			string json = strargs[0];
			SyncTimeline obj = null;
			JsonSerializationUtil.DeserializeObject(json, ref obj);
			Timeline = obj.timelineInfos;
			BattleCmd battleCmd = new BattleCmd();
			battleCmd.eventType = 16;
			int num = intargs[0];
			if (num != 1)
			{
				Cmds.Enqueue(battleCmd);
				Event.Dispatch(16, _emptyEvent);
				return;
			}
			int num2 = intargs[1];
			int num3 = intargs[2];
			RolesAttributeMng.Change(num2, num3);
			RoleData value = BattleRoles[num2];
			BattleRoles[num2] = BattleRoles[num3];
			BattleRoles[num3] = value;
			num3 -= 4;
			RoleData value2 = TeamRoles[0][num2];
			TeamRoles[0][num2] = TeamRoles[1][num3];
			TeamRoles[1][num3] = value2;
			if (!IsGameWin)
			{
				IsBattleFinish = false;
			}
			CanChange = false;
			battleCmd.skillId = 100097;
			Cmds.Enqueue(battleCmd);
			Event.Dispatch(16, _emptyEvent);
		}

		private void HandleItemRange(List<int> intargs)
		{
			int num = intargs[0];
			int itemRange = 0;
			if (intargs.Count > 1)
			{
				itemRange = intargs[1];
			}
			RoleData roleData = BattleRoles[num];
			roleData.ItemRange = itemRange;
			Event.Dispatch(20, new BattleEvent(num));
		}

		private void HandleAttrUpdate(List<int> intargs)
		{
			int index = intargs[0];
			RoleAttribute attribute = (RoleAttribute)intargs[1];
			float value = intargs[2];
			RoleData roleData = BattleRoles[index];
			roleData.SetAttibute(attribute, value);
		}

		private void HandleSkillPolling(List<int> intargs, List<string> strargs)
		{
			PollingState pollingState = (PollingState)intargs[0];
			if (_battleCmd != null)
			{
				string json = strargs[0];
				List<BattleAttackInfo> obj = null;
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				AddToBattleAttackInfo(_battleCmd.battleAttackInfo, obj);
				json = strargs[1];
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				AddToBattleAttackInfo(_battleCmd.battleTickInfo, obj);
			}
			if (pollingState != PollingState.PollingEnd)
			{
				Polling();
			}
		}

		private void HandleEndTurn(List<string> strargs)
		{
			if (_battleCmd != null)
			{
				string json = strargs[0];
				SyncTimeline obj = null;
				JsonSerializationUtil.DeserializeObject(json, ref obj);
				Timeline = obj.timelineInfos;
				json = strargs[1];
				JsonSerializationUtil.DeserializeObject(json, ref _battleCmd.aTBonusData);
				AddATBonusData(_battleCmd.aTBonusData);
				_battleCmd.eventType = _eventType;
				Cmds.Enqueue(_battleCmd);
				_battleCmd = null;
				Event.Dispatch(_eventType, _emptyEvent);
			}
		}

		private void HandleTotalDamage(List<int> intargs)
		{
			TotalDamage = intargs[0];
			Event.Dispatch(21, _emptyEvent);
		}

		private void HandleResetCheckpoint(List<int> intargs)
		{
			bool success = intargs[0] > 0;
			BattleEvent evt = new BattleEvent(new BattleResetCheckpointEventArgs
			{
				Success = success
			});
			Event.Dispatch(22, evt);
		}

		private void HandleShowLoading(List<int> intargs)
		{
			Event.Dispatch(23, _emptyEvent);
			_isRoomMaker = intargs[0] == 1;
			StartBattle();
		}

		private void HandleRequestAction(List<int> intargs)
		{
			if (intargs != null && intargs.Count != 0)
			{
				Event.Dispatch(24, new BattleEvent(intargs[0]));
			}
		}

		private void AddToBattleAttackInfo(List<BattleAttackInfo> battleAttackInfos1, List<BattleAttackInfo> battleAttackInfos2)
		{
			if (battleAttackInfos2 != null)
			{
				for (int i = 0; i < battleAttackInfos2.Count; i++)
				{
					battleAttackInfos1.Add(battleAttackInfos2[i]);
				}
			}
		}

		private void SetBattleRole(BattleInput battleInput)
		{
			BattleRoles = new List<RoleData>();
			R_DesignMobGroupRow row = RTDesignUtil.MobGroupForm.GetRow(battleInput.mobGroupId);
			for (int i = 0; i < TeamRoles[0].Count; i++)
			{
				RoleData roleData = TeamRoles[0][i];
				RoleData roleData2 = roleData.CloneRole();
				roleData2.appear = true;
				roleData2.faction = EnTeam.Player;
				roleData2.Cp += row.PlusCpPlayer;
				BattleRoles.Add(roleData2);
			}
			for (int j = 0; j < TeamRoles[1].Count; j++)
			{
				RoleData roleData3 = TeamRoles[1][j];
				RoleData roleData4 = roleData3.CloneRole();
				roleData4.appear = false;
				roleData4.faction = EnTeam.Player;
				roleData4.Cp += row.PlusCpPlayer;
				BattleRoles.Add(roleData4);
			}
			if (battleInput.mobIds != null)
			{
				for (int k = 0; k < battleInput.mobIds.Count; k++)
				{
					RoleData mobClone = SingletonBase<PlayerRole>.Instance.GetMobClone(battleInput.mobIds[k], battleInput.mobLv, battleInput.mobUids[k]);
					mobClone.faction = EnTeam.Enemy;
					mobClone.appear = true;
					mobClone.Cp += row.PlusCpEnemy;
					BattleRoles.Add(mobClone);
				}
			}
			if (battleInput.enemyRoles != null)
			{
				for (int l = 0; l < battleInput.enemyRoles.Count; l++)
				{
					RoleData roleData5 = battleInput.enemyRoles[l];
					roleData5.faction = EnTeam.Enemy;
					roleData5.appear = true;
					roleData5.Cp += row.PlusCpEnemy;
					BattleRoles.Add(roleData5);
				}
			}
			if (battleInput.ownerUid == null)
			{
				return;
			}
			using (Dictionary<int, string>.Enumerator enumerator = battleInput.ownerUid.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BattleRoles[enumerator.Current.Key - 1].owner = enumerator.Current.Value;
				}
			}
		}

		private void SetBattleRoleDic()
		{
			BattleRolesDic = new Dictionary<string, RoleData>();
			for (int i = 0; i < BattleRoles.Count; i++)
			{
				if (BattleRolesDic.ContainsKey(BattleRoles[i].uid))
				{
					Debug.LogWarning($"PlayerBattle:SetBattleRoleDic: Duplicate role's uid {BattleRoles[i].uid}, id = {BattleRolesDic[BattleRoles[i].uid].id}, {BattleRoles[i].id}");
				}
				else
				{
					BattleRolesDic.Add(BattleRoles[i].uid, BattleRoles[i]);
				}
			}
		}

		private void SetBackRole(RoleData setRole, RoleData getRole)
		{
			if (setRole.level == getRole.level)
			{
				setRole.Hp = getRole.Hp;
				setRole.Ep = getRole.Ep;
			}
			setRole.Cp = getRole.Cp;
			if (setRole.Hp <= 0)
			{
				setRole.Hp = 1;
			}
			if (setRole.Hp > setRole.MaxHp)
			{
				setRole.Hp = setRole.MaxHp;
			}
			if (setRole.Ep > setRole.MaxEp)
			{
				setRole.Ep = setRole.MaxEp;
			}
		}

		private void SetBackBattleRole()
		{
			if (BattleRoles == null || TeamRoles == null)
			{
				return;
			}
			for (int i = 0; i < BattleRoles.Count; i++)
			{
				RoleData roleData = BattleRoles[i];
				for (int j = 0; j < TeamRoles.Length; j++)
				{
					for (int k = 0; k < TeamRoles[j].Count; k++)
					{
						RoleData roleData2 = TeamRoles[j][k];
						if (roleData.uid == roleData2.uid)
						{
							SetBackRole(roleData2, roleData);
						}
					}
				}
			}
		}

		private void UpdateByNormalCast(Dictionary<int, RoleUpdate> roleUpdate)
		{
			using (Dictionary<int, RoleUpdate>.Enumerator enumerator = roleUpdate.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.SetToRoleData(BattleRoles[enumerator.Current.Key]);
				}
			}
		}

		private void UpdateByStatus(Dictionary<int, RoleUpdateByStatusSync> roleUpdateByStatus)
		{
			using (Dictionary<int, RoleUpdateByStatusSync>.Enumerator enumerator = roleUpdateByStatus.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SingletonBase<PlayerRole>.Instance.UpdateRoleByStatus(BattleRoles[enumerator.Current.Key], enumerator.Current.Value);
				}
			}
		}

		private void AddATBonusData(ATBonusData newATBonusData)
		{
			_previousAtBonusData = ATBonusDatas[0];
			ATBonusDatas.RemoveAt(0);
			ATBonusDatas.Add(newATBonusData);
		}

		private void InitBattle(BattleInput battleInput)
		{
			R_DesignMobGroupRow row = RTDesignUtil.MobGroupForm.GetRow(battleInput.mobGroupId);
			_endOfReward = false;
			IsBattleFinish = false;
			Type = battleInput.type;
			BattleSceneID = battleInput.battleSceneId;
			RetreatRate = battleInput.retreatRate;
			TriggerId = battleInput.triggerId;
			NowWave = battleInput.nowWave;
			MaxWave = battleInput.maxWave;
			HasNext = battleInput.hasNext;
			ShowRemainedBattle = row.ShowRemainedBattle;
			_nonPlayerTeam = battleInput.NonPlayerTeam;
			_aiMode = (BattleAiMode)GetIntPrefData(SingletonBase<PlayerGeneral>.Instance.Uid, AiModePrefKey(), 0);
			_speedMod = (SpeedModType)GetIntPrefData(SingletonBase<PlayerGeneral>.Instance.Uid, "BattleSpeedMode", 0);
			PreLoadMobIDs = new List<int>(battleInput.totalMobIds);
			if (battleInput.enemyRoles != null)
			{
				_enemyPreLoadData = new List<RoleData>();
				for (int i = 0; i < battleInput.enemyRoles.Count; i++)
				{
					_enemyPreLoadData.Add(battleInput.enemyRoles[i]);
				}
			}
			ATBonusDatas = battleInput.aTBonus;
			BattlePacket.MobGroupID = battleInput.mobGroupId;
			BattlePacket.CombteState = (EnCombatState)battleInput.combatState;
			BattlePacket.IsContinue = battleInput.couldContinue;
			BattlePacket.BoardData = new BoardDataSet(battleInput.battleKind);
			BattlePacket.DeploymentInfos = battleInput.DeploymentInfos;
			BattlePacket.RolesID.Clear();
			RolesAttributeMng.Clear();
			for (int j = 0; j < BattleRoles.Count; j++)
			{
				if (BattleRoles[j].appear)
				{
					BattleRoles[j].PrintRoleInfo();
					RolesAttributeMng.CreateBatRoleProperty(BattleRoles[j], j);
					BattlePacket.RolesID.Add(j);
				}
			}
			Timeline = battleInput.timeline.timelineInfos;
			if (!_nonPlayerTeam)
			{
				SaveOriginalRole();
			}
			IsInBattle = true;
		}

		private void SaveOriginalRole()
		{
			OriginalRoles = new Dictionary<string, RoleData>();
			for (int i = 0; i < BattleRoles.Count; i++)
			{
				RoleData roleData = BattleRoles[i];
				if (roleData.faction == EnTeam.Player && !roleData.isSupporter)
				{
					RoleData roleData2 = null;
					roleData2 = ((!SingletonBase<PlayerConquering>.Instance.IsHelperRole(roleData.uid)) ? SingletonBase<PlayerRole>.Instance.GetRoleClone(roleData.uid) : SingletonBase<PlayerConquering>.Instance.GetOriRoleData(roleData.uid));
					OriginalRoles.Add(roleData.uid, roleData2);
				}
			}
		}

		private void Polling()
		{
			if (_isRoomMaker)
			{
				ServerRpc.PlayerBattleServerCmd(113u, null, null);
			}
		}

		private void SwapRoleBackToDungeon(List<RoleData> battleRoles, List<RoleData>[] overriddenTeamRoles)
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < overriddenTeamRoles.Length; i++)
			{
				for (int j = 0; j < overriddenTeamRoles[i].Count; j++)
				{
					list.Add(overriddenTeamRoles[i][j]);
				}
			}
			for (int k = 0; k < overriddenTeamRoles.Length; k++)
			{
				for (int l = 0; l < overriddenTeamRoles[k].Count; l++)
				{
					string uid = battleRoles[k * overriddenTeamRoles[0].Count + l].uid;
					for (int m = 0; m < list.Count; m++)
					{
						if (list[m].uid == uid)
						{
							overriddenTeamRoles[k][l] = list[m];
						}
					}
				}
			}
		}

		private int GetFirstRoleOrder()
		{
			using (Dictionary<int, RpcTimelineInfo>.Enumerator enumerator = Timeline.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.id == 1)
					{
						return enumerator.Current.Value.order;
					}
				}
			}
			return -1;
		}

		private static int GetIntPrefData(string uid, string key, int defaultValue = -1)
		{
			string key2 = $"{uid}_{key}";
			if (!PlayerPrefs.HasKey(key2))
			{
				return defaultValue;
			}
			return PlayerPrefs.GetInt(key2);
		}

		private static void SetIntPrefData(string uid, string key, int value)
		{
			string key2 = $"{uid}_{key}";
			PlayerPrefs.SetInt(key2, value);
		}
	}
}
