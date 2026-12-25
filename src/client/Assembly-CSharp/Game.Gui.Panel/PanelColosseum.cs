using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Colosseum;
using Game.Gui.Component.RewardReport;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelColosseum : PanelBase
	{
		[SerializeField]
		private UILabel mBP;

		[SerializeField]
		private UILabel mVersion;

		[SerializeField]
		private GameObject _btnTeamEditor;

		[SerializeField]
		private GameObject _btnRank;

		[SerializeField]
		private GameObject _btnReward;

		[SerializeField]
		private GameObject _btnShop;

		[SerializeField]
		private GameObject _btnUpdate;

		[SerializeField]
		private GameObject _toggleRival;

		[SerializeField]
		private GameObject _toggleHistory;

		[SerializeField]
		private GameObject _uiMainPanel;

		[SerializeField]
		private GameObject _rivalPage;

		[SerializeField]
		private GameObject _historyPage;

		[SerializeField]
		private UIColosseumMainInfo uiMainInfo;

		[SerializeField]
		private UIColosseumHistory uiColosseumHistory;

		[SerializeField]
		private UIColosseumAntagonist uiAntagonist;

		protected override void OnPanelAwake()
		{
			_btnTeamEditor.GetOrAddComponent<UIEventListener>().onClick = OnClickChange;
			_toggleRival.GetOrAddComponent<UIEventListener>().onClick = OnClickBattle;
			_toggleHistory.GetOrAddComponent<UIEventListener>().onClick = OnClickLog;
			_btnRank.GetOrAddComponent<UIEventListener>().onClick = OnClickRank;
			_btnReward.GetOrAddComponent<UIEventListener>().onClick = OnClickReward;
			_btnShop.GetOrAddComponent<UIEventListener>().onClick = OnClickShop;
			mVersion.gameObject.SetGoActive(bActive: false);
			uiMainInfo.Init();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitColosseum);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			EnterCheckUIMode();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.RemoveReturnEvent(ExitColosseum);
			BR.GPanelMgr.RemoveReturnEvent(EnterCheckUIMode);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void InitWithCurrentMode()
		{
			RefreshShelfPage();
			RefreshTeamMember();
			_rivalPage.SetGoActive(bActive: true);
			_historyPage.SetGoActive(bActive: false);
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_first_competition");
			if (SingletonBase<PlayerArena>.Instance.IsBanModeOn)
			{
				BR.GPanelMgr.PushReturnEvent(EnterCheckUIMode);
			}
		}

		public void RefreshInformation()
		{
			uiMainInfo.RefreshAchievement();
		}

		public void RefreshTeamMember()
		{
			_uiMainPanel.SetGoActive(bActive: true);
			uiMainInfo.Init();
			uiMainInfo.RefreshTeamMember();
		}

		public void RefreshShelfPage()
		{
			_uiMainPanel.SetGoActive(bActive: true);
			uiAntagonist.Init();
			mBP.text = SingletonBase<PlayerArena>.Instance.IndividualGeneral.fightTimes.ToString();
		}

		public void SetRewardData(Dictionary<int, List<ArenaRewardItem>> dic)
		{
			if (dic == null || dic.Count == 0)
			{
				return;
			}
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.Colosseum;
			int num = 0;
			using (Dictionary<int, List<ArenaRewardItem>>.Enumerator enumerator = dic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value != null)
					{
						cReportData.ItemList = new List<RRewardReport>();
						for (num = 0; num < enumerator.Current.Value.Count; num++)
						{
							cReportData.ItemList.Add(new RRewardReport(RewardReportItemType.Item, enumerator.Current.Value[num].id, enumerator.Current.Value[num].count));
						}
						RewardUtil.ShowRewardReport(cReportData);
					}
				}
			}
		}

		public void StartBattle(string uid)
		{
			SingletonBase<PlayerArena>.Instance.CurrentAntagonistsUID = uid;
			PreloadCutIn(uid);
		}

		public void OnActiveMain()
		{
			_uiMainPanel.SetGoActive(bActive: true);
		}

		public void OpenTeamEditor()
		{
			OnClickChange(_btnTeamEditor);
		}

		private void EnterCheckUIMode()
		{
			if (SingletonBase<PlayerArena>.Instance.IsBanModeOn || SingletonBase<PlayerArena>.Instance.IndividualGeneral.honorScore == 0)
			{
				_uiMainPanel.SetGoActive(bActive: false);
				PanelUtil.CheckToLaunchPanel("panel_colosseum_first_competition", PanelAnchor.Center, DoNothing, PanelControlOption.ActivePanel, -1);
			}
			else
			{
				InitWithCurrentMode();
			}
		}

		private void PreloadCutIn(string uid)
		{
			if (!SingletonBase<PlayerArena>.Instance.Antagonists.ContainsKey(uid))
			{
				Debug.LogError("Missing Antagonist from : " + uid);
				return;
			}
			ArenaPlayerInfo rival = SingletonBase<PlayerArena>.Instance.Antagonists[uid];
			SingletonBase<PlayerArena>.Instance.LoadingFinishFunc = PreloadFinish;
			SingletonBase<PlayerArena>.Instance.PreloadModel(SingletonBase<PlayerArena>.Instance.MyArenaTeam, rival);
		}

		internal void ExitColosseum()
		{
			BR.GCorePanelMgr.RemovePanel("panel_colosseum");
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_first_competition");
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_team_editor");
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_ranking");
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_reward");
		}

		private void OnClickBattle(GameObject go)
		{
			uiMainInfo.RefreshAchievement();
			uiAntagonist.Init();
			_rivalPage.SetGoActive(bActive: true);
			_historyPage.SetGoActive(bActive: false);
		}

		private void OnClickLog(GameObject go)
		{
			uiColosseumHistory.RequestFightRecord();
			_rivalPage.SetGoActive(bActive: false);
			_historyPage.SetGoActive(bActive: true);
		}

		private void OnClickChange(GameObject go)
		{
			_uiMainPanel.SetGoActive(bActive: false);
			PanelUtil.CheckToLaunchPanel("panel_colosseum_team_editor", PanelAnchor.Center, DoNothing, PanelControlOption.ActivePanel, -1);
		}

		private void OnClickRank(GameObject go)
		{
			PanelUtil.CheckToLaunchPanel("panel_colosseum_ranking", PanelAnchor.Center, DoNothing, PanelControlOption.ActivePanel, -1);
		}

		private void OnClickReward(GameObject go)
		{
			PanelUtil.CheckToLaunchPanel("panel_colosseum_reward", PanelAnchor.Center, DoNothing, PanelControlOption.ActivePanel, -1);
		}

		private void OnClickShop(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_market", PanelAnchor.Center, CbOpenMarketPanel, PanelControlOption.ActivePanel);
		}

		private void CbOpenMarketPanel(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			BR.GCorePanelMgr.GetPanel<PanelMarket>().SetMarketID((SingletonBase<PlayerArena>.FInstanced.CurrentMode != 0) ? 4 : 2);
		}

		private void PreloadFinish()
		{
			SingletonBase<PlayerArena>.Instance.RequestServerArenaFightApply();
		}

		private void DoNothing()
		{
		}

		private void OnClickUpdate()
		{
			SingletonBase<PlayerArena>.Instance.RequestServerRewardGet();
		}
	}
}
