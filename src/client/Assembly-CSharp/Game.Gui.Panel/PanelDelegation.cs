using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration;
using Game.Gui.Component.BracerGuild;
using Game.Player.Camping;
using Game.Player.Exploration;
using Game.Player.Quest;
using Game.Player.TrainingEvent;
using Game.Scene;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDelegation : PanelBase
	{
		private const string c_collider_blocker_obj_name = "Collider_toggle";

		private const int c_undefined_quest_id = -1;

		public UIPlayTween TweenOpen;

		public UIPlayTween TweenClose;

		public UIPlayTween TweenOpenPaper;

		public UIButton btnQuest;

		public UIButton btnBattle;

		public UIButton btnShop;

		public UIButton btnEvent;

		public UIButton btnCamping;

		public UIButton btnDropLink;

		public DistrictMap districtMap;

		[SerializeField]
		private UIGuildQuestContent _bulletinQuestContent;

		[SerializeField]
		private UIGuildQuestButton _bulletinQuestButton;

		[SerializeField]
		private UIGuildQuestLabelsCtrl _bulletinQuestLabelsCtrl;

		[SerializeField]
		private UILabel _normalquestStartableNum;

		[SerializeField]
		private UILabel _quickBattleIncompletedNum;

		[SerializeField]
		private UILabel _dailyquestStartableNum;

		[SerializeField]
		private UILabel _eventDungeonNum;

		[SerializeField]
		private GameObject _newDungeonNotifier;

		[SerializeField]
		private GameObject _showNormalQuestButtn;

		[SerializeField]
		private GameObject _showDailyQuestButtn;

		private int _dungeonId;

		private GameObject _objCtrlblocker;

		public static int FOpenPaperID = -1;

		public static int PreOpenPage = -1;

		private EventDispatcher<BGQuestMainEvent> _event;

		public UIGuildQuestContent BulletinQuestContent => _bulletinQuestContent;

		public UIGuildQuestButton BulletinQuestButton => _bulletinQuestButton;

		public UIGuildQuestLabelsCtrl BulletinQuestCtrl => _bulletinQuestLabelsCtrl;

		public EventDispatcher<BGQuestMainEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<BGQuestMainEvent>();
				}
				return _event;
			}
		}

		public SceneExploration SceneExploration { get; private set; }

		public void GoIn()
		{
			UIPlayTween[] components = GetComponents<UIPlayTween>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Play(forward: true);
			}
		}

		public void CloseBtns()
		{
			btnShop.gameObject.SetGoActive(bActive: false);
			btnDropLink.gameObject.SetGoActive(bActive: false);
			btnEvent.gameObject.SetGoActive(bActive: false);
			btnCamping.gameObject.SetGoActive(bActive: false);
			btnShop.transform.localScale = new Vector3(0f, 0f, 1f);
			btnDropLink.transform.localScale = new Vector3(0f, 0f, 1f);
			btnEvent.transform.localScale = new Vector3(0f, 0f, 1f);
			btnCamping.transform.localScale = new Vector3(0f, 0f, 1f);
		}

		public void OpenBtns()
		{
			btnBattle.gameObject.SetGoActive(bActive: true);
			btnShop.gameObject.SetGoActive(bActive: true);
			btnDropLink.gameObject.SetGoActive(bActive: true);
			btnEvent.gameObject.SetGoActive(bActive: true);
			int lastCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			R_DesignExplorationCityRow r_DesignExplorationCityRow = RTDesignUtil.ExplorationCityForm.CityLookup[lastCityID];
			btnCamping.gameObject.SetGoActive(r_DesignExplorationCityRow.CampingEnable);
			btnBattle.transform.localScale = new Vector3(1f, 1f, 1f);
			btnShop.transform.localScale = new Vector3(1f, 1f, 1f);
			btnDropLink.transform.localScale = new Vector3(1f, 1f, 1f);
			btnEvent.transform.localScale = new Vector3(1f, 1f, 1f);
			btnCamping.transform.localScale = new Vector3(1f, 1f, 1f);
		}

		public int CountOfStartableOrCompletable()
		{
			int num = 0;
			for (int i = 0; i < BulletinQuestCtrl.showQuests.Count; i++)
			{
				int id = BulletinQuestCtrl.showQuests[i];
				switch (QuestUtil.GetStatus(id))
				{
				case QuestStatus.Startable:
					num++;
					break;
				case QuestStatus.Pending:
				{
					Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(id);
					if (quest.AllStepsCompleted)
					{
						num++;
					}
					break;
				}
				}
			}
			return num;
		}

		public bool HasCompletable()
		{
			for (int i = 0; i < BulletinQuestCtrl.showQuests.Count; i++)
			{
				int id = BulletinQuestCtrl.showQuests[i];
				QuestStatus status = QuestUtil.GetStatus(id);
				if (status == QuestStatus.Pending)
				{
					Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(id);
					if (quest.AllStepsCompleted)
					{
						return true;
					}
				}
			}
			return false;
		}

		public R_DesignQuestRow GetTopOperableMainQuestRow()
		{
			for (int i = 0; i < BulletinQuestCtrl.showQuests.Count; i++)
			{
				int iRowId = BulletinQuestCtrl.showQuests[i];
				if (RTDesignUtil.QuestForm.HasRow(iRowId))
				{
					R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(iRowId);
					if (row.Type == QuestType.Main)
					{
						return row;
					}
				}
			}
			return default(R_DesignQuestRow);
		}

		public void SetSceneExploration(SceneExploration sceneExploration)
		{
			SceneExploration = sceneExploration;
		}

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_showNormalQuestButtn).onClick = ShowNormalQuestList;
			UIEventListener.Get(_showDailyQuestButtn).onClick = ShowDailyQuestList;
			OnMobileUISpecSet();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObjView(PanelCommObj.PnlSettingBtn, isShow: false);
			if ((bool)BR.GCorePanelMgr.GetPanel("panel_main_option"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_main_option");
			}
			Event.AddNotExistListener(2, GoToWolrdMapLocation);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(1, OnQuestStatusChange);
			UIEventListener.Get(btnBattle.gameObject).onClick = ButtonBattleOnClick;
			UIEventListener.Get(btnEvent.gameObject).onClick = ButtonEventOnClick;
			UIEventListener.Get(btnCamping.gameObject).onClick = ButtonCampingOnClick;
			UIEventListener.Get(btnShop.gameObject).onClick = ButtonShopOnClick;
			UIEventListener.Get(btnDropLink.gameObject).onClick = ButtonDropLinkOnClick;
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerTrainingEvent"))
			{
				btnBattle.isEnabled = false;
			}
			if (!RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(1) && !RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(2) && !RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(3) && !RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(17))
			{
				UIButton component = btnQuest.GetComponent<UIButton>();
				component.isEnabled = false;
			}
			if (!RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(16))
			{
				UIButton component2 = _showDailyQuestButtn.GetComponent<UIButton>();
				if (component2 != null)
				{
					component2.isEnabled = false;
				}
			}
			UpdateQuickBattleIncompleteCount();
			int lastCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			R_DesignExplorationCityRow r_DesignExplorationCityRow = RTDesignUtil.ExplorationCityForm.CityLookup[lastCityID];
			btnCamping.gameObject.SetGoActive(r_DesignExplorationCityRow.CampingEnable);
			_dungeonId = r_DesignExplorationCityRow.DungeonID;
			if (PreOpenPage <= 0)
			{
				return;
			}
			UIPlayTween[] array = null;
			int preOpenPage = PreOpenPage;
			if (preOpenPage == 1)
			{
				array = btnQuest.gameObject.GetComponents<UIPlayTween>();
			}
			if (array != null && array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Play(forward: true);
				}
			}
			PreOpenPage = -1;
		}

		protected override void OnPanelDisable()
		{
			Event.RemoveExistListener(2, GoToWolrdMapLocation);
			_dungeonId = 0;
			RemoveHideSub();
		}

		protected override void OnPanelDestroy()
		{
			_objCtrlblocker = null;
			CleanCache();
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(1, OnQuestStatusChange);
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void ButtonBattleOnClick(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void OnEventClickLaunchedPanelCampaignDo(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			BR.GPanelMgr.UnRegPureNeedShow("LoadingPanel");
		}

		private void ButtonEventOnClick(GameObject go)
		{
			BR.GPanelMgr.RegPureNeedShow("LoadingPanel");
			BR.GCorePanelMgr.LaunchPanel("panel_campaign", PanelAnchor.Center, OnEventClickLaunchedPanelCampaignDo, PanelControlOption.ActivePanel);
		}

		private void ButtonCampingOnClick(GameObject go)
		{
			SingletonBase<PlayerCamping>.Instance.EnterTownCamping();
		}

		private void ButtonDungeonOnClick(GameObject go)
		{
		}

		private void OnShopClickLaunchedPanelShowNpcInfoDo(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelShowNpcInfo panel = BR.GCorePanelMgr.GetPanel<PanelShowNpcInfo>();
			districtMap.LoadAllNpc(panel);
		}

		private void ButtonShopOnClick(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_show_npc_info", PanelAnchor.Center, OnShopClickLaunchedPanelShowNpcInfoDo, PanelControlOption.ActivePanel);
		}

		private void ButtonDropLinkOnClick(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, openCombatDropInfo, PanelControlOption.ActivePanel);
		}

		private void ShowNormalQuestList(GameObject go)
		{
			_bulletinQuestLabelsCtrl.SetIsOnlyShowDailyQuest(isOnlyShowDailyQuest: false);
		}

		private void ShowDailyQuestList(GameObject go)
		{
			_bulletinQuestLabelsCtrl.SetIsOnlyShowDailyQuest(isOnlyShowDailyQuest: true);
		}

		private void openCombatDropInfo(Object resObj, ExceptionBase resException, params object[] args)
		{
			PanelJournal panel = BR.GCorePanelMgr.GetPanel<PanelJournal>();
			if (!panel)
			{
				Debug.LogError("PanelJournal NOT launched!");
			}
			else
			{
				panel.ShowDropInfoDefault();
			}
		}

		private void subAddTweenOnFinish(GameObject objTweenSrc, params EventDelegate.Callback[] funcs)
		{
			if (!_bulletinQuestLabelsCtrl || !objTweenSrc || funcs == null || funcs.Length <= 0)
			{
				return;
			}
			UIPlayTween[] components = objTweenSrc.GetComponents<UIPlayTween>();
			if (components == null || components.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if ((bool)components[i] && components[i].tweenTarget == _bulletinQuestLabelsCtrl.gameObject)
				{
					for (int j = 0; j < funcs.Length; j++)
					{
						EventDelegate.Add(components[i].onFinished, funcs[j]);
					}
				}
			}
		}

		private void OnMobileUISpecSet()
		{
			if ((bool)TweenOpen)
			{
				Transform transform = base.transform.FindChild("Collider_toggle");
				if ((bool)transform)
				{
					_objCtrlblocker = transform.gameObject;
				}
				EventDelegate.Add(TweenOpen.onFinished, CheckBlocker);
				EventDelegate.Add(TweenOpen.onFinished, OnShowQuestSubPanel);
			}
			if ((bool)TweenClose)
			{
				EventDelegate.Add(TweenClose.onFinished, RemoveHideSub);
			}
			if ((bool)_bulletinQuestLabelsCtrl)
			{
				subAddTweenOnFinish(_showNormalQuestButtn, CheckBlocker, OnShowQuestSubPanel);
				subAddTweenOnFinish(_showDailyQuestButtn, CheckBlocker, OnShowQuestSubPanel);
				subAddTweenOnFinish(_bulletinQuestLabelsCtrl._closeBtn, RemoveHideSub);
			}
		}

		private void CheckBlocker()
		{
			if ((bool)_objCtrlblocker && _bulletinQuestLabelsCtrl.isActiveAndEnabled != _objCtrlblocker.activeSelf)
			{
				GlobalFunc.SetGOActive(_objCtrlblocker, _bulletinQuestLabelsCtrl.isActiveAndEnabled);
			}
		}

		private void OnShowQuestSubPanel()
		{
			BR.GPanelMgr.PushReturnEvent(HideSubPanel, this);
		}

		private void HideSubPanel()
		{
			TweenClose.Play(forward: true);
		}

		private void RemoveHideSub()
		{
			BR.GPanelMgr.RemoveReturnEvent(HideSubPanel);
			SingletonBase<PlayerQuest>.Instance.LastGuildQuestID = 0;
		}

		/// <summary>
		/// Drop the quest-detail sub panel's return event without playing TweenClose.
		/// The sub panel can stay "open" from the return-stack's point of view after an AVG
		/// took over the screen (its TweenClose never finishes while the AVG is up), which
		/// left HideSubPanel on top of the stack and made the map's back button take two taps.
		/// </summary>
		public void DropReturnEvent()
		{
			RemoveHideSub();
		}

		private void CleanCache()
		{
			_event = null;
		}

		public void ClosePaper()
		{
			TweenOpenPaper.Play(forward: false);
		}

		public void OpenPaper()
		{
			if (FOpenPaperID != -1)
			{
				int fOpenPaperID = FOpenPaperID;
				FOpenPaperID = -1;
				OpenPaper(fOpenPaperID);
			}
		}

		public void OpenPaper(int questID)
		{
			TweenOpen.Play(forward: true);
			TweenOpenPaper.Play(forward: true);
			BulletinQuestContent.SetBulletinQuestContent(questID);
			BulletinQuestButton.ChangeButtonDeploy(questID);
			_bulletinQuestLabelsCtrl.playTween.Play(forward: true);
		}

		public void SetStartableNormalQuestNum(int num)
		{
			if (num == 0)
			{
				_normalquestStartableNum.gameObject.SetGoActive(bActive: false);
				return;
			}
			_normalquestStartableNum.gameObject.SetGoActive(bActive: true);
			_normalquestStartableNum.text = num.ToString();
		}

		public void SetStartableDailyQuestNum(int num)
		{
			if (num == 0)
			{
				_dailyquestStartableNum.gameObject.SetGoActive(bActive: false);
				return;
			}
			_dailyquestStartableNum.gameObject.SetGoActive(bActive: true);
			_dailyquestStartableNum.text = num.ToString();
		}

		public void SetQuickBattleIncompletedNum(int num)
		{
			if (num == 0)
			{
				_quickBattleIncompletedNum.gameObject.SetGoActive(bActive: false);
				return;
			}
			_quickBattleIncompletedNum.gameObject.SetGoActive(bActive: true);
			_quickBattleIncompletedNum.text = num.ToString();
		}

		public void SetEventDungeonNum(int num)
		{
			if (num == 0)
			{
				_eventDungeonNum.gameObject.SetGoActive(bActive: false);
				return;
			}
			_eventDungeonNum.gameObject.SetGoActive(bActive: true);
			_eventDungeonNum.text = num.ToString();
		}

		private void GoToWolrdMapLocation(BGQuestMainEvent evt)
		{
			SubSceneWorld subScene = SceneExploration.GetSubScene<SubSceneWorld>();
			subScene.currentWorldMap.SetAirshipTargetCity(evt.Id);
		}

		private void OnQuestStatusChange(QuestEvent evt)
		{
			QuestQualificationConditionChangedEventArgs questQualificationConditionChangedEventArgs = evt.EventArgs as QuestQualificationConditionChangedEventArgs;
			foreach (int questId in questQualificationConditionChangedEventArgs.QuestIds)
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questId);
				if (ExplorationUtil.CheckQuestStartable(questId) && BulletinQuestCtrl.startableQuests.IndexOf(questId) == -1 && (row.Type == QuestType.Daily || row.Type == QuestType.Side || row.Type == QuestType.Main))
				{
					BulletinQuestCtrl.startableQuests.Add(questId);
					if (BulletinQuestCtrl.browsableQuests.IndexOf(questId) != -1)
					{
						BulletinQuestCtrl.browsableQuests.Remove(questId);
					}
				}
				if (ExplorationUtil.CheckQuestBrowsable(questId) && BulletinQuestCtrl.browsableQuests.IndexOf(questId) == -1)
				{
					BulletinQuestCtrl.browsableQuests.Add(questId);
				}
			}
			BulletinQuestCtrl.InitBulletinQuest();
			UpdateQuickBattleIncompleteCount();
		}

		private void UpdateQuickBattleIncompleteCount()
		{
			int startableButIncompleteCount = TrainingEventUtil.GetStartableButIncompleteCount();
			SetQuickBattleIncompletedNum(startableButIncompleteCount);
		}
	}
}
