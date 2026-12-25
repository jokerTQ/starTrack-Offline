using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Gui.Panel;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Ranking
{
	public sealed class PlayerRanking : PlayerBase<PlayerRanking>
	{
		[JsonObject(MemberSerialization.OptIn)]
		public sealed class RankingSyncData
		{
			public int rank;

			public int score;

			[JsonProperty("uid")]
			public string uid;

			[JsonProperty("ptype")]
			public int ptype;

			[JsonProperty("pid")]
			public string pid;

			[JsonProperty("tbp")]
			public int tbp;

			[JsonProperty("updatetime")]
			public int updatetime;

			[JsonProperty("playername")]
			public string playername;

			[JsonProperty("alv")]
			public int alv;

			[JsonProperty("rid")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, int> rids;
		}

		public List<RankingSyncData> rankingCache = new List<RankingSyncData>();

		private PanelRanking panelRanking;

		public EventDispatcher<RankingEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<RankingEvent>();
		}

		public void OnClientCmdReceived(RankingRpcReplyCmd cmd, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case RankingRpcReplyCmd.board_reply:
				HandleSyncReplyCmd(intargs, strargs);
				break;
			case RankingRpcReplyCmd.error:
				Log.Warn("Error RPC cmd '{0}' received", cmd);
				BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private void HandleSyncReplyCmd(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count != strargs.Count * 2)
			{
				return;
			}
			if (rankingCache == null)
			{
				rankingCache = new List<RankingSyncData>();
			}
			rankingCache.Clear();
			RankingSyncData obj = null;
			for (int i = 0; i < strargs.Count; i++)
			{
				if (!(strargs[i] == "NIL"))
				{
					if (!JsonSerializationUtil.DeserializeObject(strargs[i], ref obj))
					{
						Log.Error("RankingSyncData deserialize error");
						continue;
					}
					obj.rank = intargs[i * 2];
					obj.score = intargs[i * 2 + 1];
					Log.Info("RankingReply, uid=>" + obj.uid + "name=>" + obj.playername + "rank=>" + obj.rank + "score=>" + obj.score);
					rankingCache.Add(obj);
				}
			}
			Log.Info("RankingReply.count=" + strargs.Count);
			Event.Dispatch(1, new RankingEvent(rankingCache));
		}

		public void RequestServerRankingSync(int ranking)
		{
			List<int> list = new List<int>();
			list.Add(ranking);
			ServerRpc.PlayerRankingServerCmd(272u, list, null);
		}

		private bool chk_NullPanel()
		{
			if (panelRanking == null)
			{
				panelRanking = BR.GCorePanelMgr.GetPanel<PanelRanking>("panel_ranking");
			}
			return panelRanking == null;
		}

		private void cb_OpenRankingPanel(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (!chk_NullPanel())
			{
				panelRanking.OpenPanel();
			}
		}

		private void cb_GetRanking(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (!chk_NullPanel())
			{
				panelRanking.OpenPanel();
			}
		}

		public void OpenRankingPanel()
		{
			PanelUtil.LaunchPanel("panel_ranking", PanelAnchor.Center, cb_GetRanking, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}
	}
}
