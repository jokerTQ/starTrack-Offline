using Dungeon2;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Gui.Panel.Tutor;
using Game.Player.Achievement;
using Game.Player.Dungeon;
using Game.Player.Friend;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournal : PanelBase
	{
		private const string _LOADING_MINOR_FACTOR_SYNC = "TutorSync";

		public const int TAB_MAIN = 0;

		public const int TAB_QUEST = 1;

		public const int TAB_COMBAT = 2;

		public const int TAB_FISHING = 3;

		public const int TAB_COOKING = 4;

		public const int TAB_INFO = 5;

		public const int TAB_COMMUNITY = 6;

		public const int TAB_ACHIEVEMENT = 7;

		public const int TAB_AVG_REPLY = 8;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIToggle[] _toggles;

		[SerializeField]
		private UISprite _spAchvNotifier;

		[SerializeField]
		private UISprite _spCommunityNotifier;

		[SerializeField]
		private UIBRJournalCommunity _community;

		[SerializeField]
		private UICustomScrollView _commonScrollView;

		[SerializeField]
		private UIRefereeNotifier _refereeNotifier;

		private int _currentTabIndex;

		private int _nextTabIndex;

		private object[] _customParameters;

		private bool _isCommBgClipping = true;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => _isCommBgClipping;

		protected override void OnPanelAwake()
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "ToggleOnChanged");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(i);
				_toggles[i].onChange.Add(eventDelegate);
			}
			_currentTabIndex = CurrentTabIndex();
			BR.GPanelMgr.AddPanelAliveRef("panel_bracer_journal_achievement", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_bracer_journal_avgreplay", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_bracer_journal_combat", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_bracer_journal_manual", this);
			BR.GPanelMgr.AddPanelAliveRef("panel_bracer_journal_quest", this);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (customParameters != null && customParameters.Length >= 3)
			{
				_isCommBgClipping = (bool)customParameters[2];
			}
			BR.GPanelMgr.PushReturnEvent(Back);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, _isCommBgClipping, this);
			SingletonBase<PlayerFriend>.Instance.RequestServerfriends();
			_customParameters = customParameters;
			SyncRefereeInfo();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, _isCommBgClipping);
			if (!_isCommBgClipping && SingletonBase<PlayerDungeon>.Instance.IsInGame)
			{
				SingletonBase<DungeonManager>.Instance.ShowSettingPanel(show: true);
			}
			if (!GameRuntime.IsShuttingDown)
			{
				ShowPanelMarquee();
				RemovePlayerEvent();
				RemoveAllSubPanel();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void Close()
		{
			BR.GCorePanelMgr.ClosePanel("panel_bracer_journal");
		}

		private int CurrentTabIndex()
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				if (_toggles[i].value)
				{
					return i;
				}
			}
			Debug.LogError("分頁標籤錯誤");
			return -1;
		}

		private void ToggleOnChanged(int toggleIndex)
		{
			if (!_toggles[toggleIndex].value)
			{
				return;
			}
			_nextTabIndex = toggleIndex;
			if (_nextTabIndex != _currentTabIndex)
			{
				_commonScrollView.ResetPosition();
				if (_nextTabIndex == 6)
				{
					_community.CheckShowTutorSearchBtn();
					_community.gameObject.SetGoActive(bActive: true);
					CloseSubPanel(_currentTabIndex);
				}
				else
				{
					_community.gameObject.SetGoActive(bActive: false);
					ChangeSubPanel(_nextTabIndex);
				}
				_currentTabIndex = _nextTabIndex;
			}
		}

		private void ChangeSubPanel(int nextTabIndex)
		{
			switch (nextTabIndex)
			{
			case 0:
				break;
			case 1:
				OpenSubPanel("panel_bracer_journal_quest");
				CloseSubPanel(_currentTabIndex);
				break;
			case 2:
				OpenSubPanel("panel_bracer_journal_combat");
				CloseSubPanel(_currentTabIndex);
				break;
			case 3:
				break;
			case 4:
				break;
			case 5:
				OpenSubPanel("panel_bracer_journal_manual");
				CloseSubPanel(_currentTabIndex);
				break;
			case 6:
				break;
			case 7:
				OpenSubPanel("panel_bracer_journal_achievement");
				CloseSubPanel(_currentTabIndex);
				break;
			case 8:
				OpenSubPanel("panel_bracer_journal_avgreplay");
				CloseSubPanel(_currentTabIndex);
				break;
			}
		}

		private void OpenSubPanel(string subPanelName)
		{
			PanelUtil.LaunchPanel(subPanelName, PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void CloseSubPanel(int currentTabIndex)
		{
			switch (currentTabIndex)
			{
			case 0:
				break;
			case 1:
				BR.GCorePanelMgr.ClosePanel("panel_bracer_journal_quest");
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_quest");
				break;
			case 2:
				BR.GCorePanelMgr.ClosePanel("panel_bracer_journal_combat");
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_combat");
				break;
			case 3:
				break;
			case 4:
				break;
			case 5:
				BR.GCorePanelMgr.ClosePanel("panel_bracer_journal_manual");
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_manual");
				break;
			case 6:
				_community.gameObject.SetGoActive(bActive: false);
				break;
			case 7:
				BR.GCorePanelMgr.ClosePanel("panel_bracer_journal_achievement");
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_achievement");
				break;
			case 8:
				BR.GCorePanelMgr.ClosePanel("panel_bracer_journal_avgreplay");
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_avgreplay");
				break;
			}
		}

		public void SetTab(int nextTabIndex)
		{
			for (int i = 0; i < _toggles.Length; i++)
			{
				_toggles[i].optionCanBeNone = true;
				_toggles[i].value = i == nextTabIndex;
				_toggles[i].optionCanBeNone = false;
			}
			ToggleOnChanged(nextTabIndex);
		}

		public void ShowQuestContent(int questID)
		{
			SetTab(1);
			BR.GPanelMgr.RegPureNeedShow("panel_bracer_journal_quest");
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal_quest", PanelAnchor.Center, delegate
			{
				PanelJournalQuest panel = BR.GCorePanelMgr.GetPanel<PanelJournalQuest>("panel_bracer_journal_quest");
				panel.ShowQuestContent(questID);
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_quest");
			}, PanelControlOption.ActivePanel, -1);
		}

		public void ShowAchievementContent(int achvID)
		{
			SetTab(7);
			BR.GPanelMgr.RegPureNeedShow("panel_bracer_journal_achievement");
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal_achievement", PanelAnchor.Center, delegate
			{
				PanelJournalAchievement panel = BR.GCorePanelMgr.GetPanel<PanelJournalAchievement>("panel_bracer_journal_achievement");
				panel.ShowAchievementContent(achvID);
				BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_achievement");
			}, PanelControlOption.ActivePanel, -1);
		}

		public void ShowCommunityContent(int communityPage)
		{
			SetTab(6);
			_community.ShowCommunityContent(communityPage);
		}

		public void ShowDropInfoDefault()
		{
			BR.GPanelMgr.RegPureNeedShow("panel_bracer_journal_combat");
			SetTab(2);
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal_combat", PanelAnchor.Center, OnShowDropInfoLaunchedPanelJournalCombat, PanelControlOption.ActivePanel, -1);
		}

		private void OnShowDropInfoLaunchedPanelJournalCombat()
		{
			BR.GPanelMgr.UnRegPureNeedShow("panel_bracer_journal_combat");
			PanelJournalCombat panel = BR.GCorePanelMgr.GetPanel<PanelJournalCombat>();
			if ((bool)panel)
			{
				panel.OpenDropDefault();
			}
		}

		private void AchievementChanged(AchievementEvent evt)
		{
			UpdateAchievementNotifier();
		}

		private void FriendSynced(FriendEvent evt)
		{
			UpdateCommunityNotifier();
		}

		private void Back()
		{
			DoDisableCommBackground();
			BR.GCorePanelMgr.ClosePanel("panel_bracer_journal");
		}

		private void OpenOriginSubPanel()
		{
			PanelUtil.LaunchPanel("panel_bracer_journal_quest", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void RemoveAllSubPanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_bracer_journal_quest");
			BR.GCorePanelMgr.RemovePanel("panel_bracer_journal_achievement");
			BR.GCorePanelMgr.RemovePanel("panel_bracer_journal_avgreplay");
			BR.GCorePanelMgr.RemovePanel("panel_bracer_journal_combat");
			BR.GCorePanelMgr.RemovePanel("panel_bracer_journal_manual");
		}

		private void SyncRefereeInfo()
		{
			if (!SingletonBase<PlayerReferee>.Instance.IsSyncReady)
			{
				InitUI();
				return;
			}
			BR.GPanelMgr.RegPureNeedShow("TutorSync");
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(256, OnSyncRefereeFinish);
			SingletonBase<PlayerReferee>.Instance.RequestServerRefereeDataSync();
		}

		private void OnSyncRefereeFinish(RefereeEvent obj)
		{
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(256, OnSyncRefereeFinish);
			InitUI();
			BR.GPanelMgr.UnRegPureNeedShow("TutorSync");
			_refereeNotifier.OnTabChange = UpdateCommunityNotifier;
			_refereeNotifier.Init();
		}

		private void InitUI()
		{
			_ptEnter.Play(forward: true);
			UpdateAchievementNotifier();
			UpdateCommunityNotifier();
			UpdateTutorSearch();
			HidePanelMarquee();
			AddPlayerEvent();
			if (_customParameters != null && _customParameters.Length > 1)
			{
				int num = (int)_customParameters[0];
				int num2 = (int)_customParameters[1];
				switch (num)
				{
				case 1:
					ShowQuestContent(num2);
					break;
				case 7:
					ShowAchievementContent(num2);
					break;
				case 6:
					ShowCommunityContent(num2);
					break;
				}
			}
		}

		private void UpdateTutorSearch()
		{
			_community.CheckShowTutorSearchBtn();
		}

		private void UpdateAchievementNotifier()
		{
			bool bActive = SingletonBase<PlayerAchievement>.Instance.HasNormalUnrewarded();
			_spAchvNotifier.gameObject.SetGoActive(bActive);
		}

		private void UpdateCommunityNotifier()
		{
			bool flag = PlayerFriend.applys.Count > 0;
			flag = _refereeNotifier.ActiveTab || flag;
			_spCommunityNotifier.gameObject.SetGoActive(flag);
			_community.UpdatePageNotifier();
		}

		private void HidePanelMarquee()
		{
			PanelMarquee panel = BR.GCorePanelMgr.GetPanel<PanelMarquee>();
			panel.GetComponent<UIPanel>().alpha = 0f;
			BR.GCorePanelMgr.ClosePanel("panel_marquee");
		}

		private void ShowPanelMarquee()
		{
			PanelMarquee panel = BR.GCorePanelMgr.GetPanel<PanelMarquee>();
			panel.GetComponent<UIPanel>().alpha = 1f;
			BR.GCorePanelMgr.OpenPanel("panel_marquee", PanelAnchor.Top, PanelControlOption.ActivePanel, 500, PanelGroup.GameTopUI);
		}

		private void AddPlayerEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, AchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, AchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(6, AchievementChanged);
			SingletonBase<PlayerFriend>.Instance.Event.AddNotExistListener(1, FriendSynced);
		}

		private void RemovePlayerEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, AchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, AchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(6, AchievementChanged);
			SingletonBase<PlayerFriend>.Instance.Event.RemoveExistListener(1, FriendSynced);
		}
	}
}
