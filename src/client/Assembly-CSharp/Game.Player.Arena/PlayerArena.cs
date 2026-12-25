using System;
using System.Collections.Generic;
using Game.Battle.Res.CharUI;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Player.Role;
using Game.Res;
using Game.Res.Cutin;
using TitanStack;
using TitanUtil;

namespace Game.Player.Arena
{
	public sealed class PlayerArena : PlayerBase<PlayerArena>
	{
		private const string LOADING_LOCK_KEY = "ArenaLoadingRes";

		private string _previewUID = string.Empty;

		private int _previewIndex;

		private List<RoleData> _roleList = new List<RoleData>();

		private PanelColosseum colosseumPanel;

		private string[] pathRoles = new string[2];

		private Action m_loadingFinishCB;

		private ResAgent resAgent;

		private string currentAntagonistsUID;

		private int[] _emptyArray = new int[0];

		public ArenaMode CurrentMode;

		public bool IsBanModeOn;

		public Dictionary<ArenaMode, ArenaData> ArenaDic;

		public List<ArenaPlayerInfo> rankingCache = new List<ArenaPlayerInfo>();

		public List<FightRecord> fightRecordCache = new List<FightRecord>();

		public string[] PathRoles => pathRoles;

		public Action LoadingFinishFunc
		{
			get
			{
				return m_loadingFinishCB;
			}
			set
			{
				m_loadingFinishCB = value;
			}
		}

		public ResAgent ArenaResAgent
		{
			get
			{
				return resAgent;
			}
			set
			{
				resAgent = value;
			}
		}

		public string CurrentAntagonistsUID
		{
			get
			{
				return currentAntagonistsUID;
			}
			set
			{
				currentAntagonistsUID = value;
			}
		}

		public ArenaPlayerInfo MyArenaTeam => ArenaDic[CurrentMode].myArenaTeam;

		public ArenaAchievement IndividualGeneral => ArenaDic[CurrentMode].arenaAchievement;

		public Dictionary<string, ArenaPlayerInfo> Antagonists => ArenaDic[CurrentMode].antagonists;

		public List<List<ArenaRewardBlock>> RewardBlockList => ArenaDic[CurrentMode].rewardBlockList;

		public EventDispatcher<ArenaEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<ArenaEvent>();
			IsBanModeOn = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("ColosseumBanMode");
			ArenaDic = new Dictionary<ArenaMode, ArenaData>();
			ArenaMode[] array = (ArenaMode[])Enum.GetValues(typeof(ArenaMode));
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != ArenaMode.Unset)
				{
					ArenaDic.Add(array[i], new ArenaData());
				}
			}
		}

		private void OnDestroy()
		{
		}

		public void OnClientCmdReceived(ArenaRpcClientCmd cmd, uint mode, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case ArenaRpcClientCmd.sync_reply:
				SyncArenaDataReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.sync_enemy_reply:
				SyncEnemyReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.sync_teams_reply:
				SyncTeamsReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.ranking_reply:
				RankingReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.record_reply:
				FightRecordReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.battle_end:
				BattleEndReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.vs_begin_reply:
				ArenaVSBeginReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.vs_end:
				ArenaVSInfoReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.arena_energy_less:
				ArenaEnergyLess(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.arena_energy_no_more:
				ArenaEnergyNoMore(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.arena_bonus:
				ArenaBonus(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.send_note:
				ArenaNote(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.reward_list_reply:
				ArenaRewardListReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.reward_get_reply:
				ArenaRewardGetReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.query_team_reply:
				QueryPlayerTeamReply(mode, intargs, strargs);
				break;
			case ArenaRpcClientCmd.error:
				if (intargs.Count == 1)
				{
					int contentID = Convert.ToInt32(intargs[0]);
					BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				break;
			}
		}

		private void SyncArenaDataReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count >= 7 && strargs.Count >= 7)
			{
				int num = intargs[0];
				int num2 = intargs[1];
				int num3 = intargs[2];
				int lastRank = intargs[3];
				int lastScore = intargs[4];
				int themeTextID = intargs[5];
				int fightTimes = intargs[6];
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				if (strargs[0] != "NIL")
				{
					num4 = Convert.ToInt32(strargs[0]);
				}
				if (strargs[1] != "NIL")
				{
					num5 = Convert.ToInt32(strargs[1]);
				}
				if (strargs[2] != "NIL")
				{
					num6 = Convert.ToInt32(strargs[2]);
				}
				if (strargs[3] != "NIL")
				{
					num7 = Convert.ToInt32(strargs[3]);
				}
				string text = strargs[4];
				string text2 = strargs[5];
				string text3 = strargs[6];
				ArenaData arenaData = ArenaDic[(ArenaMode)mode];
				if (arenaData.arenaAchievement == null)
				{
					arenaData.arenaAchievement = new ArenaAchievement();
				}
				if (arenaData.arenaAchievement.groupID != text || arenaData.rewardBlockList == null)
				{
					arenaData.rewardBlockList = new List<List<ArenaRewardBlock>>();
				}
				arenaData.arenaAchievement.rank = num;
				arenaData.arenaAchievement.honorScore = num2;
				arenaData.arenaAchievement.battleCnt = num4 + num5;
				arenaData.arenaAchievement.lastRank = lastRank;
				arenaData.arenaAchievement.lastScore = lastScore;
				arenaData.arenaAchievement.wonSelf = num4;
				arenaData.arenaAchievement.lostSelf = num5;
				arenaData.arenaAchievement.wonDefense = num6;
				arenaData.arenaAchievement.lostDefense = num7;
				arenaData.arenaAchievement.rankRate = ((num3 > 0) ? (num * 100 / num3) : 0);
				arenaData.arenaAchievement.groupID = text;
				arenaData.arenaAchievement.themeTextID = themeTextID;
				arenaData.arenaAchievement.fightTimes = fightTimes;
				if (!string.IsNullOrEmpty(text2))
				{
					string[] array = text2.Split(',');
					arenaData.arenaAchievement.plusRoleGroup = Array.ConvertAll(array, int.Parse);
				}
				else
				{
					arenaData.arenaAchievement.plusRoleGroup = _emptyArray;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					string[] array2 = text3.Split(',');
					arenaData.arenaAchievement.banRoleGroup = Array.ConvertAll(array2, int.Parse);
				}
				else
				{
					arenaData.arenaAchievement.banRoleGroup = _emptyArray;
				}
				if (BR.GDeveLog)
				{
					Log.Info("===== SyncArenaDataReply, rank='{0}', score='{1}', rankRate='{2}', battleCnt='{3}'=====", num, num2, arenaData.arenaAchievement.rankRate, arenaData.arenaAchievement.battleCnt);
					Log.Info("===== '{0}'+'{1}'/'{2}'+'{3}' =====", num4, num6, num5, num7);
				}
				RefreshColosseum(5);
				Event.Dispatch(1, new ArenaEvent());
			}
		}

		private void SyncEnemyReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != strargs.Count * 2)
			{
				return;
			}
			ArenaData arenaData = ArenaDic[(ArenaMode)mode];
			if (arenaData.antagonists == null)
			{
				arenaData.antagonists = new Dictionary<string, ArenaPlayerInfo>();
			}
			arenaData.antagonists.Clear();
			ArenaPlayerInfo obj = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				if (strargs[i] == "NIL")
				{
					continue;
				}
				if (!JsonSerializationUtil.DeserializeObject(strargs[i], ref obj))
				{
					Log.Error("ArenaPlayerInfo deserialize error");
					continue;
				}
				obj.teams = new Dictionary<string, RoleData>();
				foreach (string key in obj.rids.Keys)
				{
					int id = obj.rids[key];
					RoleData roleData = new RoleData();
					roleData.SetMobRole(id, 1);
					obj.teams[key] = roleData;
				}
				obj.rank = intargs[i * 2];
				obj.win_cnt = intargs[i * 2 + 1];
				arenaData.antagonists.Add(obj.uid, obj);
				if (BR.GDeveLog)
				{
					Log.Info("SyncEnemyReply, uid=>" + obj.uid + "rank=>" + obj.rank);
				}
			}
			RefreshColosseum(6);
		}

		private void SyncTeamsReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (strargs.Count != 1 || strargs[0] == "NIL")
			{
				return;
			}
			ArenaPlayerInfo obj = null;
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
			{
				Log.Error("ArenaPlayerInfo deserialize error");
				return;
			}
			ArenaData arenaData = ArenaDic[(ArenaMode)mode];
			arenaData.myArenaTeam = obj;
			RefreshColosseum(7);
			if (BR.GDeveLog)
			{
				Log.Info("SyncTeamsReply, uid=>" + obj.uid);
			}
		}

		private void RankingReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != strargs.Count * 2)
			{
				return;
			}
			if (rankingCache == null)
			{
				rankingCache = new List<ArenaPlayerInfo>();
			}
			rankingCache.Clear();
			ArenaPlayerInfo obj = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				if (strargs[i] == "NIL")
				{
					continue;
				}
				if (!JsonSerializationUtil.DeserializeObject(strargs[i], ref obj))
				{
					Log.Error("ArenaPlayerInfo deserialize error");
					continue;
				}
				obj.teams = new Dictionary<string, RoleData>();
				foreach (string key in obj.rids.Keys)
				{
					int id = obj.rids[key];
					RoleData roleData = new RoleData();
					roleData.SetMobRole(id, 1);
					obj.teams[key] = roleData;
				}
				obj.rank = intargs[i * 2];
				obj.score = intargs[i * 2 + 1];
				rankingCache.Add(obj);
			}
			if (BR.GDeveLog)
			{
				Log.Info("RankingReply.count=" + strargs.Count);
			}
			Event.Dispatch(3, new ArenaEvent());
		}

		private bool FightRecordDecode(string json, ref FightRecord fdata)
		{
			if (!JsonSerializationUtil.DeserializeObject(json, ref fdata))
			{
				Log.Error("FightRecordDecode deserialize error");
				return false;
			}
			fdata.l_teams = new Dictionary<string, RoleData>();
			foreach (string key in fdata.l_rids.Keys)
			{
				int id = fdata.l_rids[key];
				RoleData roleData = new RoleData();
				roleData.SetMobRole(id, 1);
				fdata.l_teams[key] = roleData;
			}
			fdata.r_teams = new Dictionary<string, RoleData>();
			foreach (string key2 in fdata.r_rids.Keys)
			{
				int id2 = fdata.r_rids[key2];
				RoleData roleData2 = new RoleData();
				roleData2.SetMobRole(id2, 1);
				fdata.r_teams[key2] = roleData2;
			}
			fdata.l_player = new ArenaPlayerInfo();
			fdata.l_player.alv = fdata.l_alv;
			fdata.l_player.playername = fdata.l_name;
			fdata.l_player.tbp = fdata.l_tbp;
			fdata.l_player.teams = fdata.l_teams;
			fdata.l_player.uid = fdata.l_uid;
			fdata.l_player.ptype = fdata.l_ptype;
			fdata.l_player.pid = fdata.l_pid;
			fdata.r_player = new ArenaPlayerInfo();
			fdata.r_player.alv = fdata.r_alv;
			fdata.r_player.playername = fdata.r_name;
			fdata.r_player.tbp = fdata.r_tbp;
			fdata.r_player.teams = fdata.r_teams;
			fdata.r_player.uid = fdata.r_uid;
			fdata.r_player.ptype = fdata.r_ptype;
			fdata.r_player.pid = fdata.r_pid;
			return true;
		}

		private void FightRecordReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (fightRecordCache == null)
			{
				fightRecordCache = new List<FightRecord>();
			}
			fightRecordCache.Clear();
			FightRecord fdata = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				if (!(strargs[i] == "NIL") && FightRecordDecode(strargs[i], ref fdata))
				{
					fightRecordCache.Add(fdata);
				}
			}
			if (BR.GDeveLog)
			{
				Log.Info("FightRecordReply.count=" + strargs.Count);
			}
			Event.Dispatch(4, new ArenaEvent());
		}

		private void ArenaVSInfoReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != 4 || strargs.Count != 1)
			{
				return;
			}
			int self_score = intargs[0];
			int sscore = intargs[2];
			CurrentMode = (ArenaMode)mode;
			FightRecord fdata = null;
			if (FightRecordDecode(strargs[0], ref fdata))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_arena_vs", PanelAnchor.Center, delegate
				{
					PanelArenaVS panel = BR.GCorePanelMgr.GetPanel<PanelArenaVS>();
					panel.InitResult(self_score, sscore, fdata.result, fdata.l_player);
					panel.Init(isStart: false, fdata.l_player, fdata.r_player);
				}, PanelControlOption.ActivePanel);
			}
		}

		private void ArenaVSBeginReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != 5 || strargs.Count != 1)
			{
				return;
			}
			int ArenaID = intargs[0];
			int Text = intargs[1];
			int Description = intargs[2];
			FightRecord fdata = null;
			if (FightRecordDecode(strargs[0], ref fdata))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_arena_vs", PanelAnchor.Center, delegate
				{
					PanelArenaVS panel = BR.GCorePanelMgr.GetPanel<PanelArenaVS>();
					panel.InitBattlefield(ArenaID, Description, Text);
					panel.Init(isStart: true, fdata.l_player, fdata.r_player);
					BR.GCorePanelMgr.ClosePanel("panel_colosseum");
				}, PanelControlOption.ActivePanel);
			}
		}

		private void BattleEndReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (BR.GDeveLog)
			{
				Log.Info("BattleEndReply");
			}
			SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
		}

		private void ArenaRewardListReply(uint mode, List<int> intargs, List<string> strargs)
		{
			ArenaData arenaData = ArenaDic[(ArenaMode)mode];
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref arenaData.rewardBlockList))
			{
				Log.Error("decode rewardBlockList json error!");
				return;
			}
			for (int i = 0; i < arenaData.rewardBlockList.Count; i++)
			{
				List<ArenaRewardBlock> list = arenaData.rewardBlockList[i];
				list.Sort((ArenaRewardBlock x, ArenaRewardBlock y) => x.LowerLimit.CompareTo(y.LowerLimit));
			}
			if (BR.GDeveLog)
			{
				Log.Info("ArenaRewardListReply End");
			}
			Event.Dispatch(5, new ArenaEvent());
		}

		private void ArenaRewardGetReply(uint mode, List<int> intargs, List<string> strargs)
		{
			if (BR.GDeveLog)
			{
				Log.Info("ArenaRewardGetReply:{0}", strargs[0]);
			}
			Dictionary<int, List<ArenaRewardItem>> obj = new Dictionary<int, List<ArenaRewardItem>>();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj, new LuaTableConverter()))
			{
				Log.Error("decode ArenaRewardGetReply json error!");
			}
			else if (intargs.Count > 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(2546, null, UnitSettingOption.TextFormatParam(intargs[0].ToString(), intargs[1].ToString(), intargs[2].ToString(), intargs[3].ToString()));
				RefreshColosseum(8, obj);
			}
		}

		private void ArenaEnergyLess(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count == 3)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(2994, ArenaEnergyLessCB, null, UnitSettingOption.TextFormatParam(intargs[0].ToString(), intargs[1].ToString(), intargs[2].ToString()));
			}
		}

		private void ArenaEnergyNoMore(uint mode, List<int> intargs, List<string> strargs)
		{
			BR.GSceneMgr.ShowConfirmMsg(2995, null);
		}

		private void ArenaBonus(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count == 1)
			{
				BR.GSceneMgr.ShowConfirmMsg(2541, null, UnitSettingOption.TextFormatParam(intargs[0].ToString()));
			}
		}

		private void ArenaNote(uint mode, List<int> intargs, List<string> strargs)
		{
			if (intargs.Count == 1)
			{
				BR.GSceneMgr.ShowConfirmMsg(intargs[0], (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void ArenaEnergyLessCB(UnitSettingOption[] param)
		{
			RequestServerArenaFightCashApply(CurrentAntagonistsUID);
		}

		public void PreviewPlayer(string uid, int index = 0)
		{
			_previewIndex = index;
			if (_previewUID != string.Empty && _previewUID == uid)
			{
				ShowPreviewPlayerTeam();
			}
			else
			{
				SingletonBase<PlayerArena>.Instance.RequestServerPlayerTeam(uid);
			}
		}

		private void QueryPlayerTeamReply(uint mode, List<int> intargs, List<string> strargs)
		{
			ArenaPlayerInfo obj = null;
			if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
			{
				if (_roleList == null)
				{
					_roleList = new List<RoleData>();
				}
				else
				{
					_roleList.Clear();
				}
				_previewUID = obj.uid;
				for (int i = 0; i < obj.teams.Count; i++)
				{
					string key = (i + 1).ToString();
					if (obj.teams.ContainsKey(key))
					{
						_roleList.Add(obj.teams[key]);
					}
				}
			}
			ShowPreviewPlayerTeam();
		}

		private void ShowPreviewPlayerTeam()
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRoleList(_roleList, _previewIndex, DisplayType.Player);
			});
		}

		public void CleanPreviewData()
		{
			_roleList.Clear();
			_previewUID = string.Empty;
			_previewIndex = 0;
		}

		private uint GetModeParameter(ArenaMode mode)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			return (uint)mode;
		}

		public void RequestServerArenaDataSync(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(272u, GetModeParameter(mode), null, null);
		}

		public void RequestServerArenaSyncLogin(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(274u, GetModeParameter(mode), null, null);
		}

		public void RequestServerEnemyDataSync(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(273u, GetModeParameter(mode), null, null);
		}

		public void RequestServerSeasonStart(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(528u, GetModeParameter(mode), null, null);
		}

		public void RequestServerArenaFightApply(ArenaMode mode = ArenaMode.Unset)
		{
			if (string.IsNullOrEmpty(currentAntagonistsUID))
			{
				Log.Error("Null Antagonist UID !!!");
			}
			List<string> list = new List<string>();
			list.Add(currentAntagonistsUID);
			List<int> list2 = new List<int>();
			list2.Add(0);
			ServerRpc.PlayerArenaServerCmd(529u, GetModeParameter(mode), list2, list);
		}

		public void RequestServerArenaSimulationFightApply(string target_uid, ArenaMode mode = ArenaMode.Unset)
		{
			List<string> list = new List<string>();
			list.Add(target_uid);
			List<int> list2 = new List<int>();
			list2.Add(0);
			ServerRpc.PlayerArenaServerCmd(536u, GetModeParameter(mode), list2, list);
		}

		public void RequestServerArenaFightCashApply(string target_uid, ArenaMode mode = ArenaMode.Unset)
		{
			List<string> list = new List<string>();
			list.Add(target_uid);
			List<int> list2 = new List<int>();
			list2.Add(1);
			ServerRpc.PlayerArenaServerCmd(529u, GetModeParameter(mode), list2, list);
		}

		public void RequestServerArenaFight(ArenaMode mode = ArenaMode.Unset)
		{
			SingletonBase<PlayerBattle>.Instance.TeamRoles = GetArenaTeamRolesClone(mode);
			ServerRpc.PlayerArenaServerCmd(534u, GetModeParameter(mode), null, null);
		}

		public void RequestServerRefreshEnemy(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(530u, GetModeParameter(mode), null, null);
		}

		public void RequestServerSetArenaTeam(List<string> teamlist, int forceWrite, ArenaMode mode = ArenaMode.Unset)
		{
			List<int> list = new List<int>();
			list.Add(forceWrite);
			ServerRpc.PlayerArenaServerCmd(531u, GetModeParameter(mode), list, teamlist);
		}

		public void RequestServerArenaRanking(int maxRank, int minRank, ArenaMode mode = ArenaMode.Unset)
		{
			List<int> list = new List<int>();
			list.Add(maxRank);
			list.Add(minRank);
			if (rankingCache != null)
			{
				rankingCache.Clear();
			}
			ServerRpc.PlayerArenaServerCmd(532u, GetModeParameter(mode), list, null);
		}

		public void RequestServerFightRecord(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(533u, GetModeParameter(mode), null, null);
		}

		public void RequestServerRewardList(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(535u, GetModeParameter(mode), null, null);
		}

		public void RequestServerRewardGet(ArenaMode mode = ArenaMode.Unset)
		{
			ServerRpc.PlayerArenaServerCmd(537u, GetModeParameter(mode), null, null);
		}

		public void RequestServerPlayerTeam(string uid, ArenaMode mode = ArenaMode.Unset)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerArenaServerCmd(544u, GetModeParameter(mode), null, list);
		}

		public List<RoleData>[] GetArenaTeamRolesClone(ArenaMode mode = ArenaMode.Unset)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			ArenaData arenaData = ArenaDic[mode];
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			for (int i = 1; i <= 4; i++)
			{
				string key = i.ToString();
				if (arenaData.myArenaTeam.teams.ContainsKey(key))
				{
					RoleData roleData = arenaData.myArenaTeam.teams[key];
					RoleData roleClone = SingletonBase<PlayerRole>.Instance.GetRoleClone(roleData.uid);
					if (roleClone != null)
					{
						array[0].Add(roleClone);
					}
				}
			}
			return array;
		}

		private EventWaiter<ArenaEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ArenaEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ArenaEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerArena>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(ArenaEvent evt)
			{
				ArenaRpcErrorEventArgs arenaRpcErrorEventArgs = (ArenaRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(arenaRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		public void SendSyncCmd(ArenaMode mode)
		{
			RequestServerArenaSyncLogin(mode);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			foreach (KeyValuePair<ArenaMode, ArenaData> item in ArenaDic)
			{
				SendSyncCmd(item.Key);
			}
			return WaitRpcEvents(timeout, 1);
		}

		private ArenaException RpcErrorToException(ArenaRpcErrno errno)
		{
			if (errno == ArenaRpcErrno.CooldownNotOver)
			{
				return new ArenaException(16);
			}
			return new ArenaException(17, errno);
		}

		public bool DoRewardList(ArenaMode mode = ArenaMode.Unset)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			if (ArenaDic[mode].rewardBlockList.Count > 0)
			{
				Event.Dispatch(5, new ArenaEvent());
				return false;
			}
			RequestServerRewardList(mode);
			return true;
		}

		public int GetCurRewardIndex(int index, ArenaMode mode = ArenaMode.Unset)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			ArenaData arenaData = ArenaDic[mode];
			int[] array = new int[4]
			{
				arenaData.arenaAchievement.rank,
				arenaData.arenaAchievement.rankRate,
				arenaData.arenaAchievement.honorScore,
				arenaData.arenaAchievement.wonSelf + arenaData.arenaAchievement.lostSelf
			};
			for (int i = 0; i < arenaData.rewardBlockList[index].Count; i++)
			{
				ArenaRewardBlock arenaRewardBlock = arenaData.rewardBlockList[index][i];
				if (array[index] >= arenaRewardBlock.LowerLimit && array[index] <= arenaRewardBlock.UpperLimit)
				{
					return i;
				}
			}
			return -1;
		}

		public bool IsScorePlusRole(int roleRroupId, ArenaMode mode = ArenaMode.Unset)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			ArenaData arenaData = ArenaDic[mode];
			if (arenaData.arenaAchievement.plusRoleGroup != null && Array.IndexOf(arenaData.arenaAchievement.plusRoleGroup, roleRroupId) >= 0)
			{
				return true;
			}
			return false;
		}

		public bool IsBannedRole(int roleRroupId, ArenaMode mode = ArenaMode.Unset)
		{
			if (mode == ArenaMode.Unset)
			{
				mode = CurrentMode;
			}
			ArenaData arenaData = ArenaDic[mode];
			if (arenaData.arenaAchievement.banRoleGroup != null && Array.IndexOf(arenaData.arenaAchievement.banRoleGroup, roleRroupId) >= 0)
			{
				return true;
			}
			return false;
		}

		private void cb_LoadingFinish()
		{
			resAgent.CallBack = null;
			BR.GPanelMgr.UnRegPureNeedShow("ArenaLoadingRes");
			if (m_loadingFinishCB != null)
			{
				m_loadingFinishCB();
				m_loadingFinishCB = null;
			}
		}

		private void resAgentAddCmd(ArenaPlayerInfo contestant, ref string key)
		{
			if (contestant != null && contestant.teams != null && contestant.teams.ContainsKey("1"))
			{
				RoleData roleData = contestant.teams["1"];
				key = roleData.BattlePortrait.ToString();
				resAgent.AddCommand(ResType.CutIn, key, new CutInResCmd(roleData.BattlePortrait));
			}
		}

		public void PreloadModel(ArenaPlayerInfo mine, ArenaPlayerInfo rival)
		{
			if (resAgent == null)
			{
				resAgent = base.gameObject.AddComponent<ResAgent>();
			}
			BR.GPanelMgr.RegPureNeedShow("ArenaLoadingRes");
			resAgent.CallBack = cb_LoadingFinish;
			resAgentAddCmd(mine, ref pathRoles[0]);
			resAgentAddCmd(rival, ref pathRoles[1]);
			resAgent.ExecuteAllCmd(0f);
		}

		public BattleCharUIRes SafeGetUIRes(string key)
		{
			CutInRes @object = resAgent.GetObject<CutInRes>(ResType.CutIn, key);
			return (!@object) ? null : @object.GetBattleCharUIClone();
		}

		public void ReleaseModel()
		{
			if (resAgent == null)
			{
				resAgent = base.gameObject.AddComponent<ResAgent>();
			}
			resAgent.ReleaseAllRes();
		}

		public void RefreshColosseum(int order, params object[] args)
		{
			if (colosseumPanel == null)
			{
				colosseumPanel = BR.GCorePanelMgr.GetPanel<PanelColosseum>("panel_colosseum");
				if (colosseumPanel == null)
				{
					return;
				}
			}
			switch (order)
			{
			case 5:
				colosseumPanel.RefreshInformation();
				break;
			case 6:
				colosseumPanel.RefreshShelfPage();
				break;
			case 7:
				colosseumPanel.RefreshTeamMember();
				break;
			case 8:
				colosseumPanel.SetRewardData(args[0] as Dictionary<int, List<ArenaRewardItem>>);
				break;
			}
		}
	}
}
