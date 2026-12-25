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
using Game.Player.Common;
using Game.Player.Friend;
using Game.Player.Role;
using TitanStack;
using TitanUtil;

namespace Game.Player.Challenge
{
	public sealed class PlayerChallenge : PlayerBase<PlayerChallenge>
	{
		private const int STATE_SETTING_INDIVIDUALGENERAL = 1;

		private const int STATE_REFRESH_RANKING = 2;

		private const int STATE_REWARD_GET = 3;

		private const int STATE_BATTLE_REWARD = 4;

		private PanelChallenge challengePanel;

		private DataSegment<List<string>> _syncDataSegment;

		private ChallengeAchievement ChallengeInfo;

		public ChallengeAchievement IndividualGeneral => ChallengeInfo;

		public EventDispatcher<ChallengeEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<ChallengeEvent>();
			ChallengeInfo = new ChallengeAchievement();
		}

		public void OnClientCmdReceived(ChallengeRpcClientCmd cmd, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case ChallengeRpcClientCmd.sync_reply:
				SyncChallengeDataReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.reward_get_reply:
				ChallengeRewardGetReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.battle_end_reply:
				ChallengeBattleRewardReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.send_note:
				ChallengeNote(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.ranking_reply:
				FriendRankingReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.t_ranking_reply:
				TopRankingReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.g_ranking_reply:
				GuildRankingReply(intargs, strargs);
				break;
			case ChallengeRpcClientCmd.error:
				if (intargs.Count == 1)
				{
					int contentID = Convert.ToInt32(intargs[0]);
					BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				break;
			}
		}

		private void SyncChallengeDataReply(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count == 8 && strargs.Count == 1)
			{
				int rank = intargs[0];
				int highScore = intargs[1];
				int battleCnt = intargs[2];
				int rewardsGot = intargs[3];
				int totalDamage = intargs[4];
				int cashCount = intargs[5];
				int resetCount = intargs[6];
				int guildTotal = intargs[7];
				string text = strargs[0];
				if (ChallengeInfo.challengeKey != string.Empty && ChallengeInfo.challengeKey != text)
				{
					ChallengeInfo.rankingFriend.Clear();
					ChallengeInfo.rankingTop.Clear();
					ChallengeInfo.rankingGuild.Clear();
					RefreshUIChallenge(2, 0);
					RefreshUIChallenge(2, 1);
				}
				ChallengeInfo.challengeKey = text;
				ChallengeInfo.rank = rank;
				ChallengeInfo.highScore = highScore;
				ChallengeInfo.battleCnt = battleCnt;
				ChallengeInfo.rewardsGot = rewardsGot;
				ChallengeInfo.totalDamage = totalDamage;
				ChallengeInfo.cashCount = cashCount;
				ChallengeInfo.resetCount = resetCount;
				ChallengeInfo.guildTotal = guildTotal;
				Log.Info("===== SyncChallengeDataReply, rank='{0}', highscore='{1}', guildTotal='{2}', rewardsGot='{3}'=====", rank.ToString(), highScore.ToString(), guildTotal.ToString(), rewardsGot.ToString());
				RefreshUIChallenge(1);
				Event.Dispatch(1, new ChallengeEvent());
			}
		}

		private void ChallengeNote(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count == 1)
			{
				BR.GSceneMgr.ShowConfirmMsg(intargs[0], (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void FriendRankingReply(List<int> intargs, List<string> strargs)
		{
			ChallengeRanking obj = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				if (!JsonSerializationUtil.DeserializeObject(strargs[i], ref obj))
				{
					Log.Error("ChallengeRanking deserialize error");
					continue;
				}
				ChallengeInfo.rankingFriend[obj.uid] = obj;
				Log.Info("RankingReply UID =" + obj.uid.ToString());
			}
			Log.Info("RankingReply.count=" + strargs.Count);
			RefreshUIChallenge(2, 1);
		}

		private void TopRankingReply(List<int> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<List<string>>();
			}
			_syncDataSegment.Recover(segment);
			if (!_syncDataSegment.IsRecovered)
			{
				return;
			}
			List<string> obj = null;
			JsonSerializationUtil.DeserializeObject(strargs[1], ref obj);
			if (intargs.Count != obj.Count * 2 || intargs.Count != obj.Count * 2)
			{
				return;
			}
			ChallengeInfo.rankingTop.Clear();
			Game.Player.Friend.Friend obj2 = null;
			for (int i = 0; i < obj.Count; i++)
			{
				if (!(obj[i] == "NIL"))
				{
					if (!JsonSerializationUtil.DeserializeObject(obj[i], ref obj2))
					{
						Log.Error("ArenaPlayerInfo deserialize error");
						continue;
					}
					int rank = intargs[i * 2];
					int hs = intargs[i * 2 + 1];
					List<List<RoleData>> obj3 = null;
					JsonSerializationUtil.DeserializeObject(_syncDataSegment.Data[i], ref obj3);
					ChallengeRanking challengeRanking = new ChallengeRanking();
					challengeRanking.hs = hs;
					challengeRanking.rank = rank;
					challengeRanking.uid = obj2.uid;
					challengeRanking.playername = obj2.playername;
					challengeRanking.ptype = obj2.otype;
					challengeRanking.pid = obj2.oid;
					challengeRanking.lv = obj2.alv;
					challengeRanking.team = obj3;
					ChallengeInfo.rankingTop[challengeRanking.uid] = challengeRanking;
				}
			}
			_syncDataSegment = null;
			Log.Info("TopRankingReply.count=" + strargs.Count);
			RefreshUIChallenge(2, 0);
		}

		private void GuildRankingReply(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != strargs.Count * 2)
			{
				return;
			}
			ChallengeInfo.rankingGuild.Clear();
			for (int i = 0; i < strargs.Count; i++)
			{
				if (!(strargs[i] == "NIL"))
				{
					int rank = intargs[i * 2];
					int hs = intargs[i * 2 + 1];
					ChallengeRanking challengeRanking = new ChallengeRanking();
					challengeRanking.hs = hs;
					challengeRanking.rank = rank;
					challengeRanking.playername = strargs[i];
					ChallengeInfo.rankingGuild[challengeRanking.playername] = challengeRanking;
				}
			}
			Log.Info("GuildRankingReply.count=" + strargs.Count);
			RefreshUIChallenge(2, 2);
		}

		private void ChallengeRewardGetReply(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != 2 || strargs.Count != 2)
			{
				return;
			}
			Log.Info("ChallengeRewardGetReply:{0}", strargs[0]);
			Dictionary<int, List<ArenaRewardItem>> obj = new Dictionary<int, List<ArenaRewardItem>>();
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj, new LuaTableConverter()))
			{
				Log.Error("decode ChallengeRewardGetReply json error!");
				return;
			}
			Log.Info("ChallengeRewardGetReply:{0}", strargs[1]);
			Dictionary<int, List<ArenaRewardItem>> obj2 = new Dictionary<int, List<ArenaRewardItem>>();
			if (!JsonSerializationUtil.DeserializeObject(strargs[1], ref obj2, new LuaTableConverter()))
			{
				Log.Error("decode ChallengeRewardGetReply json error!");
				return;
			}
			int textID = 0;
			string score = string.Empty;
			int td = intargs[0];
			int num = intargs[1];
			GetChallengeTotalDamageText(td, out textID, out score);
			string text = $"{score} {CommonUtil.GetText(textID)}";
			if (num > 0)
			{
				GetChallengeTotalDamageText(num, out textID, out score);
				string text2 = CommonUtil.GetText(2549);
				string arg = $"{score} {CommonUtil.GetText(textID)}";
				text = text + "\n" + $"{text2} {arg}";
			}
			BR.GSceneMgr.ShowConfirmMsg(2547, null, UnitSettingOption.TextFormatParam(text));
			if (obj.Count > 0)
			{
				RefreshUIChallenge(3, obj);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(2548, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			if (obj2.Count > 0)
			{
				RefreshUIChallenge(3, obj2);
			}
			else if (num > 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(2550, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void ChallengeBattleRewardReply(List<int> intargs, List<string> strargs)
		{
			if (strargs.Count == 1)
			{
				Log.Info("ChallengeBattleRewardReply:{0}", strargs[0]);
				List<ArenaRewardItem> obj = new List<ArenaRewardItem>();
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
				{
					Log.Error("decode ChallengeRewardGetReply json error!");
					return;
				}
				Dictionary<int, List<ArenaRewardItem>> dictionary = new Dictionary<int, List<ArenaRewardItem>>();
				dictionary[0] = obj;
				RefreshUIChallenge(4, dictionary);
			}
		}

		private EventWaiter<ChallengeEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ChallengeEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ChallengeEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerChallenge>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(ChallengeEvent evt)
			{
				ChallengeRpcErrorEventArgs challengeRpcErrorEventArgs = (ChallengeRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(challengeRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		public void SendSyncCmd()
		{
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private ChallengeException RpcErrorToException(ChallengeRpcErrno errno)
		{
			if (errno == ChallengeRpcErrno.CooldownNotOver)
			{
				return new ChallengeException(16);
			}
			return new ChallengeException(17, errno);
		}

		public void RequestServerChallengeDataSync()
		{
			ServerRpc.PlayerChallengeServerCmd(272u, null, null);
		}

		public void RequestServerChallengeFight()
		{
			List<int> list = new List<int>();
			list.Add(0);
			ServerRpc.PlayerChallengeServerCmd(528u, list, null);
			BR.GCorePanelMgr.ClosePanel("panel_challenge");
		}

		public void RequestServerChallengeFightByCash()
		{
			List<int> list = new List<int>();
			list.Add(1);
			ServerRpc.PlayerChallengeServerCmd(528u, list, null);
			BR.GCorePanelMgr.ClosePanel("panel_challenge");
		}

		public void RequestServerChallengeRewardGet()
		{
			ServerRpc.PlayerChallengeServerCmd(529u, null, null);
		}

		public void GetChallengeTotalDamageText(int td, out int textID, out string score)
		{
			double num = (float)td / 100000f;
			if (num >= 1.0)
			{
				textID = 34;
			}
			else
			{
				num = (float)td / 10f;
				textID = 33;
			}
			num = Math.Floor(num * 10.0) / 10.0;
			score = $"{num:N1}";
		}

		private void RefreshUIChallenge(int order, params object[] args)
		{
			if (!chk_NullPanel())
			{
				switch (order)
				{
				case 1:
					challengePanel.RefreshInformation();
					break;
				case 2:
					challengePanel.RefreshRanking(Convert.ToInt32(args[0]));
					break;
				case 3:
					challengePanel.GetRewardInfo(args[0] as Dictionary<int, List<ArenaRewardItem>>);
					break;
				case 4:
					BR.GCorePanelMgr.LaunchPanel("panel_challenge", PanelAnchor.Center, cb_GetChallengeReward, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
					break;
				}
			}
		}

		private bool chk_NullPanel()
		{
			if (challengePanel == null)
			{
				challengePanel = BR.GCorePanelMgr.GetPanel<PanelChallenge>("panel_challenge");
			}
			return challengePanel == null;
		}

		private void cb_OpenChallengePanel(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (!chk_NullPanel())
			{
				challengePanel.OpenPanel();
			}
		}

		private void cb_GetChallengeReward(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (!chk_NullPanel())
			{
				challengePanel.OpenPanel();
				challengePanel.GetRewardInfo(args[0] as Dictionary<int, List<ArenaRewardItem>>);
			}
		}

		public void OpenChallengePanel()
		{
			PanelUtil.LaunchPanel("panel_challenge", PanelAnchor.Center, cb_OpenChallengePanel, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}
	}
}
