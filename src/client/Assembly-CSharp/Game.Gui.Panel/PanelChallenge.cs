using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Challenge;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.RewardReport;
using Game.Player.Arena;
using Game.Player.Challenge;
using Game.Player.Currency;
using Game.Player.Guild;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelChallenge : PanelBase
	{
		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UIPlayTween _FadeOut;

		[SerializeField]
		private UIPlayTween _tipIn;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mCountDown;

		[SerializeField]
		private UILabel mHighScore;

		[SerializeField]
		private UILabel mBattleCnt;

		[SerializeField]
		private GameObject mBtnEnter;

		[SerializeField]
		private GameObject mBtnBattle;

		[SerializeField]
		private GameObject mBtnReward;

		[SerializeField]
		private GameObject mBtnTeam;

		[SerializeField]
		private GameObject _refreshBtn;

		[SerializeField]
		private GameObject _tipBtn;

		[SerializeField]
		private UIChallengeReward uiReward;

		[SerializeField]
		private UIChallengeRanking uiRanking;

		[SerializeField]
		private UIDropdown _teamSelectDrop;

		private int hasReward;

		private int _teamSelect;

		private EventDispatcher<PanelChallengeEvent> _event;

		private readonly int TWEEN_ENTER_CHALLENGE = 1;

		private Dictionary<int, List<UIPlayTween>> _uiTweens;

		public EventDispatcher<PanelChallengeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelChallengeEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
			UIEventListener.Get(mBtnBattle).onClick = OnBattleClick;
			UIEventListener.Get(mBtnReward).onClick = OnRewardClick;
			UIEventListener.Get(mBtnTeam).onClick = OnTeamClick;
			UIEventListener.Get(mBtnEnter).onClick = OnEntryClick;
			UIEventListener.Get(_tipBtn).onClick = OnTipClick;
			if (_refreshBtn != null)
			{
				UIEventListener.Get(_refreshBtn).onClick = OnRefreshRankingClick;
			}
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitPanelChallenge);
			SingletonBase<PlayerGuild>.Instance.Event.AddNotExistListener(3, RefreshGuildMember);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, OnTeamSelectEvent);
			BR.GPanelMgr.AddPanelAliveRef("panel_challenge", BR.GPanelMgr);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (customParameters.Length > 0 && customParameters[0] is int && (int)customParameters[0] == 0)
			{
				OpenPanel();
			}
		}

		protected override void OnPanelDisable()
		{
			if (_teamSelect != SingletonBase<PlayerRole>.Instance.TeamSelect)
			{
				SingletonBase<PlayerRole>.Instance.SelectTeam(_teamSelect);
			}
			SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(3, RefreshGuildMember);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, OnTeamSelectEvent);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(3, RefreshGuildMember);
			}
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void InitUiTweens()
		{
			_uiTweens = new Dictionary<int, List<UIPlayTween>>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup].Add(uIPlayTween);
					continue;
				}
				_uiTweens.Add(uIPlayTween.tweenGroup, new List<UIPlayTween> { uIPlayTween });
			}
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			for (int i = 0; i < _uiTweens[id].Count; i++)
			{
				EventDelegate.Add(_uiTweens[id][i].onFinished, callback);
			}
		}

		public void OpenPanel()
		{
			uiReward.Init();
			uiRanking.Init();
			SingletonBase<PlayerGuild>.Instance.RequestMemberList();
			SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeDataSync();
			if (_uiTweens.ContainsKey(TWEEN_ENTER_CHALLENGE))
			{
				_uiTweens[TWEEN_ENTER_CHALLENGE][0].Play(forward: true);
			}
			_teamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = _teamSelect;
			}
		}

		public void RefreshInformation()
		{
			int highScore = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.highScore;
			string empty = string.Empty;
			empty = ((highScore != 0) ? (SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rank + 1).ToString() : "--");
			mRank.text = string.Format(CommonUtil.GetText(8653), empty);
			mHighScore.text = $"{highScore:n0}";
			mBattleCnt.text = string.Format(CommonUtil.GetText(8656), SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.battleCnt);
			setCountDown();
			PanelQuickBar panel = BR.GCorePanelMgr.GetPanel<PanelQuickBar>("panel_main_quickbar");
			hasReward = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rewardsGot;
			if (hasReward > 0)
			{
				mBtnEnter.GetComponent<UIButton>().isEnabled = false;
				mBtnReward.GetComponent<UIButton>().isEnabled = true;
				panel.UpdateChallengeNotice(true);
				panel.UpdateEventNotice(isShow: true);
			}
			else
			{
				mBtnEnter.GetComponent<UIButton>().isEnabled = true;
				mBtnReward.GetComponent<UIButton>().isEnabled = false;
				panel.UpdateChallengeNotice(false);
				panel.UpdateEventNotice();
			}
			uiReward.RefreshScore();
		}

		public void RefreshRanking(int tag)
		{
			if (tag == 0 && uiRanking.NowMode == RankingMode.RANKING_TOP)
			{
				uiRanking.Refresh_RankTop();
			}
			else if (tag == 1 && uiRanking.NowMode == RankingMode.RANKING_FRIEND)
			{
				uiRanking.Refresh_RankFriend();
			}
			else if (uiRanking.NowMode == RankingMode.RANKING_GUILD)
			{
				uiRanking.Refresh_RankGuild();
			}
		}

		public void RefreshGuildMember(GuildEvent ent)
		{
			if (uiRanking.NowMode == RankingMode.RANKING_GUILD_MEMBER)
			{
				uiRanking.Refresh_RankGuildMember();
			}
		}

		public void GetRewardInfo(Dictionary<int, List<ArenaRewardItem>> dicReward)
		{
			if (dicReward == null || dicReward.Count == 0)
			{
				return;
			}
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.Challenge;
			int num = 0;
			using (Dictionary<int, List<ArenaRewardItem>>.Enumerator enumerator = dicReward.GetEnumerator())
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

		private void setCountDown()
		{
			int num = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.resetCount * -1;
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			string empty = string.Empty;
			if (timeSpan.Hours > 0)
			{
				empty = CommonUtil.GetText(8640);
				mCountDown.text = string.Format(empty, timeSpan.Hours);
			}
			else
			{
				empty = CommonUtil.GetText(8641);
				mCountDown.text = string.Format(empty, timeSpan.Minutes, timeSpan.Seconds);
			}
		}

		private void LeavePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_challenge");
		}

		private void OnEntryClick(GameObject go)
		{
			uiRanking.ShowRanking();
		}

		private void OnBattleClick(GameObject go)
		{
			if (SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.battleCnt == 0)
			{
				int cashCount = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.cashCount;
				if (SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, cashCount))
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(156, FightByCashCB, null, UnitSettingOption.TextFormatParam(cashCount.ToString()));
				}
				else
				{
					BR.GSceneMgr.ShowConfirmMsg(1017, null);
				}
			}
			else
			{
				SingletonBase<PlayerRole>.Instance.SelectTeam(_teamSelect);
				SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeFight();
			}
		}

		private void OnTipClick(GameObject go)
		{
			_tipIn.Play(forward: true);
			BR.GPanelMgr.PushReturnEvent(CloseTip, _tipIn);
		}

		private void OnRewardClick(GameObject go)
		{
			if (hasReward > 0)
			{
				SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeRewardGet();
			}
		}

		private void OnTeamClick(GameObject go)
		{
			SingletonBase<PlayerRole>.Instance.SelectTeam(_teamSelect);
			CommonUtil.LaunchRole(UIRolePageType.Formation);
		}

		private void OnRefreshRankingClick(GameObject go)
		{
			SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeDataSync();
		}

		private void FightByCashCB(UnitSettingOption[] param)
		{
			SingletonBase<PlayerRole>.Instance.SelectTeam(_teamSelect);
			SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeFightByCash();
		}

		private void OnTeamSelect(int teamIndex)
		{
			_teamSelect = teamIndex;
		}

		private void OnTeamSelectEvent(RoleEvent e)
		{
			_teamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = _teamSelect;
			}
		}

		private void ExitPanelChallenge()
		{
			BR.GPanelMgr.DelPanelAliveRef(BR.GPanelMgr);
			BR.GCorePanelMgr.ClosePanel("panel_challenge");
		}

		private void CloseTip()
		{
			_tipIn.Play(forward: false);
		}
	}
}
