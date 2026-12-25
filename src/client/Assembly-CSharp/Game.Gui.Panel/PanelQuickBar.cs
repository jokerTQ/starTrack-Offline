using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Bulletin;
using Game.Gui.Component.Common;
using Game.Gui.Component.QuickBar;
using Game.Gui.Component.TutorialAchievement;
using Game.Notifier;
using Game.Pandora;
using Game.Player.Achievement;
using Game.Player.Arena;
using Game.Player.Backpack;
using Game.Player.BeginnerCarnival;
using Game.Player.Challenge;
using Game.Player.LimitedReward;
using Game.Player.LoginBonus;
using Game.Player.Notification;
using Game.Player.Quest;
using Game.Player.Ranking;
using Game.Player.TrainingEvent;
using Game.Player.Trigger;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelQuickBar : PanelBase
	{
		public const int TAB_NOTIFIER = 0;

		public const int TAB_IDENTIFY = 1;

		public const int TAB_FREE_AP = 2;

		private const string _MODULE_ROOT = "Module_";

		private const float _FREE_AP_CHECK_PERIOD = 5f;

		private const float _EVENT_CHECK_PERIOD = 5f;

		private const float _SCROLLABLE_CHECK_PERIOD = 0.1f;

		private const int _BC_BUTTON_UPDATE_PERIOD = 5;

		private const int _CARNIVAL_DAY_COUNT = 7;

		private const string _ADV_NOTIFY_NAME = "Sprite_Notifier";

		private const int _RESOURCE_EXPLORE_CHAPTER = 99;

		private const int _CONTINUOUS_BATTLE_CHAPTER = 0;

		[SerializeField]
		private Transform _tfFlashItemParent;

		[SerializeField]
		private UIPlayTween _actionPlayTween;

		[SerializeField]
		private GameObject _memoMainUnreadNotifier;

		[SerializeField]
		private GameObject[] _memoSubUnreadNotifiers = new GameObject[2];

		[SerializeField]
		private GameObject _pandoraUnreadNotifier;

		[SerializeField]
		private GameObject _eventUnreadNotifier;

		[SerializeField]
		private GameObject _carnivalUnreadNotifier;

		[SerializeField]
		private UIButton _btnNotifier;

		[SerializeField]
		private UIButton _btnIdentify;

		[SerializeField]
		private UIButton _btnLoginBonus;

		[SerializeField]
		private GameObject _btnLoginBonusMask;

		[SerializeField]
		private UIButton _btnRanking;

		[SerializeField]
		private UIGrid _btnFuncGrid;

		[SerializeField]
		private UIButton _btnFuncMemo;

		[SerializeField]
		private UIButton _btnFuncTutorialAchievement;

		[SerializeField]
		private UIButton _btnFuncPandora;

		[SerializeField]
		private UIButton _btnFuncEventGroup;

		[SerializeField]
		private UIButton _btnFuncBeginnerCarnival;

		[SerializeField]
		private UIButton _btnFuncNews;

		[SerializeField]
		private UIButton _btnFuncAdvancingGuide;

		[SerializeField]
		private UIButton _btnFuncSpecialOffer;

		[SerializeField]
		private UIButton _btnFuncHelper;

		[SerializeField]
		private TriggerTogglable _eventTogglable;

		[SerializeField]
		private TriggerTogglable _carnivalTogglable;

		[SerializeField]
		private TriggerTogglable _advancingGuideToggleable;

		[SerializeField]
		private GameObject _goTutorialAchievementCtrl;

		[SerializeField]
		private GameObject _goBeginnerCarnivalCtrl;

		[SerializeField]
		private UITutorialAchievement _tutorialAchievement;

		[SerializeField]
		private UIBulletin _bulletin;

		[SerializeField]
		private UIScrollView _uiScrollView;

		[SerializeField]
		private GameObject _upArrow;

		[SerializeField]
		private GameObject _downArrow;

		[SerializeField]
		private UISlider _uiSlider;

		[SerializeField]
		private float _upLimit = 0.35f;

		[SerializeField]
		private float _downLimit = 0.8f;

		private bool _initDone;

		private bool _actionDisplaying;

		private int _timePassedFromBCSynced;

		private Dictionary<string, UINotifierFlashItem> _flashItems;

		private Action _openOnClickAction;

		private Action _flashBGOnClickAction;

		[Header("Event Groups")]
		[SerializeField]
		private UIEventGroupItem _btnChallenge;

		[SerializeField]
		private UIEventGroupItem _btnColosseum;

		[SerializeField]
		private UIEventGroupItem _btnInfiniteTower;

		[SerializeField]
		private UIEventGroupItem _btnTeamBattle;

		[SerializeField]
		private UIEventGroupItem _btnConquering;

		[SerializeField]
		private UIEventGroupItem _btnContinuousBattle;

		[SerializeField]
		private UIEventGroupItem _btnMelee;

		[SerializeField]
		private UIEventGroupItem _btnResourceExplore;

		[SerializeField]
		private UIEventGroupItem _btnDailyQuest;

		[SerializeField]
		private UIEventGroupItem _btnDungeon;

		[SerializeField]
		private UITweener _eventGroupTween;

		[SerializeField]
		private GameObject _eventGroupToggles;

		[SerializeField]
		private UIGrid _eventGroupGrid;

		[SerializeField]
		private UIScrollView _eventGroupScrollView;

		[Tooltip("按鈕範本")]
		[SerializeField]
		private UIEventGroupItem _eventBtn;

		private List<UIEventGroupItem> _btnActivities;

		private List<int> _activityChapters;

		protected override void OnPanelAwake()
		{
			if ((bool)_eventTogglable)
			{
				TriggerTogglable eventTogglable = _eventTogglable;
				eventTogglable.OnToggleFinished = (Action<bool>)Delegate.Combine(eventTogglable.OnToggleFinished, new Action<bool>(OnFuncTriggerToggleFinished));
			}
			if ((bool)_carnivalTogglable)
			{
				TriggerTogglable carnivalTogglable = _carnivalTogglable;
				carnivalTogglable.OnToggleFinished = (Action<bool>)Delegate.Combine(carnivalTogglable.OnToggleFinished, new Action<bool>(OnFuncTriggerToggleFinished));
			}
			if ((bool)_advancingGuideToggleable)
			{
				TriggerTogglable advancingGuideToggleable = _advancingGuideToggleable;
				advancingGuideToggleable.OnToggleFinished = (Action<bool>)Delegate.Combine(advancingGuideToggleable.OnToggleFinished, new Action<bool>(OnFuncTriggerToggleFinished));
			}
			EventGroupsSetup();
		}

		protected override void OnPanelStart()
		{
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerHelper"))
			{
				_btnFuncHelper.gameObject.SetGoActive(bActive: false);
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("SpecialOffer"))
			{
				_btnFuncSpecialOffer.gameObject.SetGoActive(bActive: false);
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			AddEvent();
			RefreshBarNotice();
			InvokeRepeating("UpdateFreeApNotice", 0f, 5f);
			InvokeRepeating("UpdateEventNotice", 0f, 5f);
			InvokeRepeating("SetScrollable", 0f, 0.1f);
			SyncBeginnerCarnivalInfo();
			_uiScrollView.ResetPosition();
			_btnFuncGrid.Reposition();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				CleanCache();
				RemoveEvent();
				CancelInvoke("UpdateFreeApNotice");
				CancelInvoke("UpdateEventNotice");
				CancelInvoke("UpdateBeginnerCarnivalButton");
				CancelInvoke("SetScrollable");
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowNotifierAction()
		{
			Init();
			ShowAction();
		}

		public void EventGroupButtonClick()
		{
			if (!_initDone)
			{
				return;
			}
			UIPlayTween[] components = _btnFuncEventGroup.GetComponents<UIPlayTween>();
			if (components != null && components.Length > 0)
			{
				for (int i = 0; i < components.Length; i++)
				{
					components[i].Play(forward: true);
				}
			}
		}

		private void NotifierFlashItemOnClick(GameObject go)
		{
			OpenNotifier();
		}

		private void IdentifyButtonOnClick(GameObject go)
		{
			OpenIdentify();
		}

		private void LoginBonusButtonOnClick(GameObject go)
		{
			OpenLoginBonus();
		}

		private void RankingButtonOnClick(GameObject go)
		{
			OpenRanking();
		}

		private void BulletinButtonOnClick(GameObject go)
		{
			OpenBulletin();
		}

		private void PandoraOnClick(GameObject go)
		{
			OpenPandora();
		}

		private void FunctionMemoButtonOnClick(GameObject go)
		{
			_btnLoginBonus.isEnabled = SingletonBase<PlayerLoginBonus>.Instance.GroupData.Count > 0;
			_btnLoginBonusMask.SetGoActive(SingletonBase<PlayerLoginBonus>.Instance.GroupData.Count <= 0);
			_bulletin.ShowContent();
		}

		private void FunctionNewsButtonOnClick(GameObject go)
		{
			OpenBulletin();
		}

		private void FunctionPandoraButtonOnClick(GameObject go)
		{
			OpenPandora();
		}

		private void FunctionTutorialAchievementButtonOnClick(GameObject go)
		{
			OpenUITutorialAchievement();
		}

		private void FunctionEventGroupButtonOnClick(GameObject go)
		{
			OnEventGroupOpen();
		}

		private void FunctionBeginnerCarnivalButtonOnClick(GameObject go)
		{
			OpenUIBeginnerCarnival();
		}

		private void FunctionAdvancingGuideOnClick(GameObject go)
		{
			PanelUtil.LaunchPanel("panel_advancing_guide", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void ConqueringButtonOnClick(GameObject go)
		{
			OpenConquering();
		}

		private void FunctionSpecialOfferButtonOnClick(GameObject go)
		{
			PanelUtil.LaunchPanel("panel_special_offer", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void FunctionHelperButtonOnClick(GameObject go)
		{
			PanelUtil.LaunchPanel("panel_url", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnFuncTriggerToggleFinished(bool success)
		{
			_uiScrollView.ResetPosition();
			_btnFuncGrid.Reposition();
		}

		private void OnAchievementChanged(AchievementEvent evt)
		{
			if (evt != null && evt.EventArgs is LimitedRewardReceiveEventArgs)
			{
				LimitedRewardReceiveEventArgs limitedRewardReceiveEventArgs = (LimitedRewardReceiveEventArgs)evt.EventArgs;
				if (limitedRewardReceiveEventArgs != null && !limitedRewardReceiveEventArgs.Success)
				{
					return;
				}
			}
			_tutorialAchievement.RefreshContent();
			_goTutorialAchievementCtrl.gameObject.SetGoActive(SingletonBase<PlayerAchievement>.Instance.HasAnyTutorialProceeding());
			if (_btnFuncGrid != null)
			{
				_uiScrollView.ResetPosition();
				_btnFuncGrid.Reposition();
			}
			RefreshAdvancingGuideNotify();
		}

		private void OnBackpackChanged(BackpackEvent evt)
		{
			ActivateSubNotice(1, SingletonBase<PlayerBackpack>.Instance.HasUnidentifiedRemains());
		}

		private void OnLimitedRewardReceived(LimitedRewardEvent evt)
		{
			UpdateFreeApNotice();
		}

		private void OnNotificationChanged(NotificationEvent evt)
		{
			ShowNotifierAction();
			ActivateSubNotice(0, SingletonBase<PlayerNotification>.Instance.UnreadList.Count > 0);
		}

		private void OnTriggerConditionChanged(TriggerEvent evt)
		{
			Timing.RunCoroutine(RefreshBarNoticeAfterAFrame());
		}

		private void OnBeginnerCarnivalSynced(BeginnerCarnivalEvent evt)
		{
			if (BeginnerCarnivalUtil.IsCarrivalNeedClose())
			{
				_goBeginnerCarnivalCtrl.SetGoActive(bActive: false);
				_uiScrollView.ResetPosition();
				_btnFuncGrid.Reposition();
				return;
			}
			_timePassedFromBCSynced = 0;
			if (!IsInvoking("UpdateBeginnerCarnivalUI"))
			{
				InvokeRepeating("UpdateBeginnerCarnivalUI", 0f, 5f);
			}
		}

		private void OnCheckBeginnerCarnivalActive(BeginnerCarnivalEvent evt)
		{
			DoCheckBeginnerCarnivalActive();
		}

		private void ActivateSubNotice(int index, bool active)
		{
			if (!(_memoSubUnreadNotifiers[index] == null))
			{
				_memoSubUnreadNotifiers[index].SetGoActive(active);
				if (index == 1 && !_btnIdentify.isEnabled)
				{
					_memoSubUnreadNotifiers[index].SetGoActive(bActive: false);
				}
				UpdateMainNotice();
			}
		}

		private void UpdateMainNotice()
		{
			bool bActive = false;
			for (int i = 0; i < _memoSubUnreadNotifiers.Length; i++)
			{
				if (_memoSubUnreadNotifiers[i].activeSelf)
				{
					bActive = true;
					break;
				}
			}
			_memoMainUnreadNotifier.SetGoActive(bActive);
		}

		public void UpdateEventNotice()
		{
			_eventUnreadNotifier.SetGoActive(IsEventGroupsNoticeable());
		}

		public void UpdateEventNotice(bool isShow)
		{
			_eventUnreadNotifier.SetGoActive(isShow);
		}

		private void UpdatePandoraNotice()
		{
			SingletonBase<PandoraManager>.Instance.Init();
			_pandoraUnreadNotifier.SetGoActive(SingletonBase<PandoraManager>.Instance.MainNotifier);
		}

		public void UpdatePandoraNotice(bool isShow)
		{
			_pandoraUnreadNotifier.SetGoActive(isShow);
		}

		public void UpdateCarnivalNotice()
		{
			bool bActive = BeginnerCarnivalUtil.HasAnyUnrewardInOpenDay() || BeginnerCarnivalUtil.IsAnyDayClearRewardReceivable();
			_carnivalUnreadNotifier.SetGoActive(bActive);
		}

		private IEnumerator<float> RefreshBarNoticeAfterAFrame()
		{
			yield return Timing.WaitForOneFrame;
			RefreshBarNotice();
		}

		private void RefreshBarNotice()
		{
			UpdatePandoraNotice();
			OnAchievementChanged(null);
			OnNotificationChanged(null);
			OnBackpackChanged(null);
			UpdateEventNotice();
		}

		private void RefreshAdvancingGuideNotify()
		{
			if ((bool)_btnFuncAdvancingGuide && _btnFuncAdvancingGuide.gameObject.activeInHierarchy)
			{
				GameObject gameObject = GlobalFunc.FindObjChild(_btnFuncAdvancingGuide.gameObject, "Sprite_Notifier", bRecurrence: true);
				if ((bool)gameObject)
				{
					PanelAdvancingGuide.UpdateNotifyCount();
					GlobalFunc.SetGOActive(gameObject, PanelAdvancingGuide.HasRewardNotify);
				}
			}
		}

		private void UpdateFreeApNotice()
		{
			try
			{
				bool flag = false;
				for (int i = 0; i < LimitedRewardDefine.FreeApIDs.Count; i++)
				{
					if (LimitedRewardUtil.IsRewardReceiveable(LimitedRewardDefine.FreeApIDs[i]))
					{
						flag = true;
						break;
					}
				}
				ActivateSubNotice(2, flag);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace, this);
			}
		}

		private void UpdateBeginnerCarnivalUI()
		{
			UpdateBeginnerCarnivalButton();
			UpdateCarnivalNotice();
		}

		private void UpdateBeginnerCarnivalButton()
		{
			bool flag = SingletonBase<PlayerBeginnerCarnival>.Instance.StartTime != 0;
			bool flag2 = BeginnerCarnivalUtil.IsCarrivalNeedClose();
			if (!flag && !flag2)
			{
				_goBeginnerCarnivalCtrl.SetGoActive(bActive: true);
				_uiScrollView.ResetPosition();
				_btnFuncGrid.Reposition();
			}
			else
			{
				_timePassedFromBCSynced += 5;
			}
		}

		private void DoCheckBeginnerCarnivalActive()
		{
			if (BeginnerCarnivalUtil.IsCarrivalNeedClose())
			{
				_goBeginnerCarnivalCtrl.SetGoActive(bActive: false);
				_uiScrollView.ResetPosition();
				_btnFuncGrid.Reposition();
				CancelInvoke("UpdateBeginnerCarnivalUI");
			}
		}

		private void SetScrollable()
		{
			int num = 0;
			if (_btnFuncMemo.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncTutorialAchievement.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncPandora.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncEventGroup.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncBeginnerCarnival.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncAdvancingGuide.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncNews.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncSpecialOffer.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (_btnFuncHelper.gameObject.activeInHierarchy)
			{
				num++;
			}
			if (num <= 4)
			{
				_uiScrollView.enabled = false;
				_upArrow.SetGoActive(bActive: false);
				_downArrow.SetGoActive(bActive: false);
				return;
			}
			_uiScrollView.enabled = true;
			if (_uiSlider.value >= _upLimit && _downLimit >= _uiSlider.value)
			{
				_upArrow.SetGoActive(bActive: true);
				_downArrow.SetGoActive(bActive: true);
			}
			else if (_uiSlider.value <= _upLimit)
			{
				_upArrow.SetGoActive(bActive: false);
				_downArrow.SetGoActive(bActive: true);
			}
			else if (_uiSlider.value >= _downLimit)
			{
				_upArrow.SetGoActive(bActive: true);
				_downArrow.SetGoActive(bActive: false);
			}
		}

		private void ShowAction()
		{
			if (_actionDisplaying)
			{
				return;
			}
			_actionDisplaying = true;
			bool flag = true;
			int num = 0;
			R_DesignNotificationRow r_DesignNotificationRow = default(R_DesignNotificationRow);
			UINotifierFlashItem uINotifierFlashItem = null;
			while (flag)
			{
				flag = false;
				num = SingletonBase<PlayerNotification>.Instance.NextAction;
				if (num == 0)
				{
					_actionDisplaying = false;
					return;
				}
				if (!RTDesignUtil.NotificationForm.HasRow(num))
				{
					Log.Warn("Get unknown notification ID {0}", num);
					flag = true;
					continue;
				}
				r_DesignNotificationRow = RTDesignUtil.NotificationForm.GetRow(num);
				string key = string.Format("{0}{1}", "Module_", r_DesignNotificationRow.Flash);
				if (!_flashItems.ContainsKey(key))
				{
					flag = true;
				}
				else
				{
					uINotifierFlashItem = _flashItems[key];
				}
			}
			using (Dictionary<string, UINotifierFlashItem>.KeyCollection.Enumerator enumerator = _flashItems.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_flashItems[enumerator.Current].gameObject.SetGoActive(bActive: false);
				}
			}
			uINotifierFlashItem.gameObject.SetGoActive(bActive: true);
			uINotifierFlashItem.SetMainDesc(r_DesignNotificationRow.MainDesc);
			uINotifierFlashItem.SetSubDesc(r_DesignNotificationRow.SubDesc);
			EventDelegate.Add(_actionPlayTween.onFinished, OnShowActionTweenFinishDo, oneShot: true);
			_actionPlayTween.Play(forward: true);
		}

		private void OnShowActionTweenFinishDo()
		{
			_actionDisplaying = false;
			Invoke("ShowAction", 0.1f);
		}

		private void SyncBeginnerCarnivalInfo()
		{
			SingletonBase<PlayerBeginnerCarnival>.Instance.SendSyncReq(0f);
		}

		private void Init()
		{
			if (_initDone)
			{
				return;
			}
			_flashItems = new Dictionary<string, UINotifierFlashItem>();
			for (int i = 0; i < _tfFlashItemParent.childCount; i++)
			{
				Transform child = _tfFlashItemParent.GetChild(i);
				child.gameObject.SetGoActive(bActive: false);
				UINotifierFlashItem component = child.GetComponent<UINotifierFlashItem>();
				if (component == null)
				{
					Log.Warn("Can not find component 'UINotifierFlashItem' in child {0}", child.name);
				}
				else if (_flashItems.ContainsKey(child.name))
				{
					Log.Warn("Repeatedly child name {0}", child.name);
				}
				else if (component.BGBoxCollider == null)
				{
					Log.Warn("Can not find Boxcollider in child {0}", child.name);
				}
				else
				{
					_flashItems.Add(child.name, component);
					component.BGBoxCollider.gameObject.GetOrAddComponent<UIEventListener>().onClick = NotifierFlashItemOnClick;
				}
			}
			UIEventListener.Get(_btnNotifier.gameObject).onClick = NotifierFlashItemOnClick;
			UIEventListener.Get(_btnIdentify.gameObject).onClick = IdentifyButtonOnClick;
			UIEventListener.Get(_btnLoginBonus.gameObject).onClick = LoginBonusButtonOnClick;
			UIEventListener.Get(_btnRanking.gameObject).onClick = RankingButtonOnClick;
			UIEventListener.Get(_btnFuncMemo.gameObject).onClick = FunctionMemoButtonOnClick;
			UIEventListener.Get(_btnFuncNews.gameObject).onClick = FunctionNewsButtonOnClick;
			UIEventListener.Get(_btnFuncPandora.gameObject).onClick = FunctionPandoraButtonOnClick;
			UIEventListener.Get(_btnFuncTutorialAchievement.gameObject).onClick = FunctionTutorialAchievementButtonOnClick;
			UIEventListener.Get(_btnFuncEventGroup.gameObject).onClick = FunctionEventGroupButtonOnClick;
			UIEventListener.Get(_btnFuncBeginnerCarnival.gameObject).onClick = FunctionBeginnerCarnivalButtonOnClick;
			UIEventListener.Get(_btnFuncAdvancingGuide.gameObject).onClick = FunctionAdvancingGuideOnClick;
			UIEventListener.Get(_btnConquering.gameObject).onClick = ConqueringButtonOnClick;
			UIEventListener.Get(_btnFuncSpecialOffer.gameObject).onClick = FunctionSpecialOfferButtonOnClick;
			UIEventListener.Get(_btnFuncHelper.gameObject).onClick = FunctionHelperButtonOnClick;
			_tutorialAchievement.gameObject.SetGoActive(bActive: false);
			EventGroupsInit();
			_actionDisplaying = false;
			_initDone = true;
		}

		private void CleanCache()
		{
			if (_flashItems != null)
			{
				_flashItems.Clear();
				_flashItems = null;
			}
			_initDone = false;
			_actionDisplaying = false;
		}

		private void AddEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, OnAchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, OnAchievementChanged);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(8, OnBackpackChanged);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChanged);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.AddNotExistListener(1, OnBeginnerCarnivalSynced);
			SingletonBase<PlayerLimitedReward>.Instance.Event.AddNotExistListener(2, OnLimitedRewardReceived);
			SingletonBase<PlayerNotification>.Instance.Event.AddNotExistListener(2, OnNotificationChanged);
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(3, OnTriggerConditionChanged);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.AddNotExistListener(4, OnCheckBeginnerCarnivalActive);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, OnAchievementChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, OnAchievementChanged);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(8, OnBackpackChanged);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChanged);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.RemoveExistListener(1, OnBeginnerCarnivalSynced);
			SingletonBase<PlayerLimitedReward>.Instance.Event.RemoveExistListener(2, OnLimitedRewardReceived);
			SingletonBase<PlayerNotification>.Instance.Event.RemoveExistListener(2, OnNotificationChanged);
			SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(3, OnTriggerConditionChanged);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.RemoveExistListener(4, OnCheckBeginnerCarnivalActive);
		}

		private void OnOpenBulletinLaunchedPanelBulletinDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenBulletin(isAuto: false);
		}

		private void OpenBulletin()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, OnOpenBulletinLaunchedPanelBulletinDo, PanelControlOption.ActivePanel);
		}

		private void OpenPandora()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_pandora", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void OpenUITutorialAchievement()
		{
			_tutorialAchievement.gameObject.SetGoActive(bActive: true);
		}

		private void OpenNotifier()
		{
			PanelUtil.LaunchPanel("panel_notifier", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OpenIdentify()
		{
			PanelUtil.LaunchPanel("panel_identify", PanelAnchor.Center, CbPanelIdentifyLoaded, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnOpenLoginBonusLaunchedPanelBulletinDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenLoginBonus(isAuto: false);
		}

		private void OpenLoginBonus()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, OnOpenLoginBonusLaunchedPanelBulletinDo, PanelControlOption.ActivePanel);
		}

		private void OpenRanking()
		{
			SingletonBase<PlayerRanking>.Instance.OpenRankingPanel();
		}

		private void OpenUIBeginnerCarnival()
		{
			PanelUtil.LaunchPanel("panel_beginner_carnival", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void CbPanelIdentifyLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				PanelIdentify panel = BR.GCorePanelMgr.GetPanel<PanelIdentify>("panel_identify");
				panel.Show();
			}
		}

		private void EventGroupsSetup()
		{
			SetupActivityButtons();
			_eventGroupGrid.onReposition = _eventGroupScrollView.ResetPosition;
			UIButtonOffset[] componentsInChildren = _eventGroupGrid.gameObject.GetComponentsInChildren<UIButtonOffset>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UIGrid eventGroupGrid = _eventGroupGrid;
				eventGroupGrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(eventGroupGrid.onReposition, new UIGrid.OnReposition(componentsInChildren[i].ForceRestart));
			}
		}

		private void EventGroupsInit()
		{
			_btnChallenge.SetOnClickAction(EventButtonOnClick);
			_btnColosseum.SetOnClickAction(EventButtonOnClick);
			_btnTeamBattle.SetOnClickAction(EventButtonOnClick);
			_btnContinuousBattle.SetOnClickAction(EventButtonOnClick);
			_btnMelee.SetOnClickAction(EventButtonOnClick);
			_btnResourceExplore.SetOnClickAction(EventButtonOnClick);
			_btnDailyQuest.SetOnClickAction(EventButtonOnClick);
			_btnDungeon.SetOnClickAction(EventButtonOnClick);
			_btnInfiniteTower.SetOnClickAction(EventButtonOnClick);
			for (int i = 0; i < _btnActivities.Count; i++)
			{
				_btnActivities[i].SetOnClickAction(EventButtonOnClick);
			}
			EventGroupsRefresh();
		}

		private void SetupActivityButtons()
		{
			_btnActivities = new List<UIEventGroupItem>();
			_activityChapters = new List<int>();
			List<R_DesignTrainingEventRow> chapterList = RTDesignUtil.TrainingEventForm.GetChapterList(3);
			for (int i = 0; i < chapterList.Count; i++)
			{
				R_DesignTrainingEventRow r_DesignTrainingEventRow = chapterList[i];
				int chapter = r_DesignTrainingEventRow.Chapter;
				if (chapter != 0)
				{
					GameObject gameObject = _eventGroupGrid.gameObject.AddChild(_eventBtn.gameObject);
					gameObject.SetGoActive(bActive: true);
					gameObject.transform.SetAsFirstSibling();
					UIEventGroupItem component = gameObject.GetComponent<UIEventGroupItem>();
					component.SetTitle(r_DesignTrainingEventRow.ChapterStr, string.Format(CommonUtil.GetText(100060018), r_DesignTrainingEventRow.DateStart.ToLocalTime().ToString("MM/dd"), r_DesignTrainingEventRow.DateEnd.ToLocalTime().ToString("MM/dd")));
					_btnActivities.Add(component);
					_activityChapters.Add(chapter);
				}
			}
		}

		private void EventGroupsRefresh()
		{
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerChallenge"))
			{
				_btnChallenge.gameObject.SetGoActive(bActive: false);
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerArena"))
			{
				_btnColosseum.gameObject.SetGoActive(bActive: false);
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerRaid"))
			{
				_btnTeamBattle.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				_btnTeamBattle.gameObject.SetGoActive(bActive: true);
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerEndlessTower"))
			{
				_btnInfiniteTower.gameObject.SetGoActive(bActive: false);
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerTrainingEvent"))
			{
				_btnContinuousBattle.gameObject.SetGoActive(bActive: false);
				_btnMelee.gameObject.SetGoActive(bActive: false);
				_btnResourceExplore.gameObject.SetGoActive(bActive: false);
				for (int i = 0; i < _btnActivities.Count; i++)
				{
					_btnActivities[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerDungeon"))
			{
				_btnDungeon.gameObject.SetGoActive(bActive: false);
			}
			if (!RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn(16))
			{
				_btnDailyQuest.gameObject.SetGoActive(bActive: false);
			}
			if (_btnContinuousBattle.gameObject.activeSelf && !TrainingEventUtil.IsChapterHasBrowsable(3, 0))
			{
				_btnContinuousBattle.gameObject.SetGoActive(bActive: false);
			}
			if (_btnMelee.gameObject.activeSelf && !TrainingEventUtil.IsBookHasBrowsable(2))
			{
				_btnMelee.gameObject.SetGoActive(bActive: false);
			}
			if (_btnResourceExplore.gameObject.activeSelf && !TrainingEventUtil.IsChapterHasBrowsable(1, 99))
			{
				_btnResourceExplore.gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < _btnActivities.Count; j++)
			{
				_btnActivities[j].gameObject.SetGoActive(TrainingEventUtil.IsChapterHasBrowsable(3, _activityChapters[j]));
			}
			_eventGroupGrid.Reposition();
		}

		private bool IsEventGroupsNoticeable()
		{
			bool flag = false;
			flag = UpdateChallengeNotice() || flag;
			flag = UpdateColosseumNotice() || flag;
			flag = UpdateDailyQuestNotice() || flag;
			flag = UpdateQuickBattleNotice(_btnContinuousBattle, TrainingEventBookType.Activity, 0) || flag;
			flag = UpdateQuickBattleNotice(_btnMelee, TrainingEventBookType.Melee) || flag;
			flag = UpdateQuickBattleNotice(_btnResourceExplore, TrainingEventBookType.Dungeon, 99) || flag;
			for (int i = 0; i < _btnActivities.Count; i++)
			{
				flag = UpdateQuickBattleNotice(_btnActivities[i], TrainingEventBookType.Activity, _activityChapters[i]) || flag;
			}
			return flag;
		}

		public bool UpdateChallengeNotice(bool? isShow = null)
		{
			bool flag = ((!isShow.HasValue) ? (SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rewardsGot > 0) : isShow.Value);
			_btnChallenge.SetUnreadNotifier(flag);
			return flag;
		}

		public bool UpdateColosseumNotice(bool? isShow = null)
		{
			bool flag = false;
			if (!isShow.HasValue)
			{
				if (SingletonBase<PlayerArena>.Instance.IsBanModeOn)
				{
					foreach (KeyValuePair<ArenaMode, ArenaData> item in SingletonBase<PlayerArena>.Instance.ArenaDic)
					{
						if (item.Value.arenaAchievement.honorScore == 0)
						{
							flag = true;
							break;
						}
					}
				}
				else if (SingletonBase<PlayerArena>.Instance.IndividualGeneral.honorScore == 0)
				{
					flag = true;
				}
			}
			else
			{
				flag = isShow.Value;
			}
			_btnColosseum.SetUnreadNotifier(flag);
			return flag;
		}

		private bool UpdateDailyQuestNotice()
		{
			bool flag = QuestUtil.HasAnyStartableQuest(QuestType.Daily);
			_btnDailyQuest.SetUnreadNotifier(flag);
			return flag;
		}

		private bool UpdateQuickBattleNotice(UIEventGroupItem item, TrainingEventBookType book, int? chapter = null, int? section = null)
		{
			bool flag = false;
			flag = ((chapter.HasValue && section.HasValue) ? (TrainingEventUtil.GetStartableButIncompleteCount((int)book, chapter.Value, section.Value) > 0) : ((!chapter.HasValue) ? (TrainingEventUtil.GetStartableButIncompleteCount((int)book) > 0) : (TrainingEventUtil.GetStartableButIncompleteCount((int)book, chapter.Value) > 0)));
			item.SetUnreadNotifier(flag);
			return flag;
		}

		private void OnEventGroupOpen()
		{
			EventGroupsRefresh();
		}

		private void EventButtonOnClick(GameObject go)
		{
			if (go == _btnChallenge.gameObject)
			{
				OpenChallenge();
				return;
			}
			if (go == _btnColosseum.gameObject)
			{
				OpenColosseum(SingletonBase<ForceTouch>.Instance.IsCurrentHeavyTouch());
				return;
			}
			if (go == _btnTeamBattle.gameObject)
			{
				OpenTeamBattle();
				return;
			}
			if (go == _btnDailyQuest.gameObject)
			{
				OpenDailyQuest();
				return;
			}
			if (go == _btnContinuousBattle.gameObject)
			{
				OpenQuickBattlePage(TrainingEventBookType.Activity, 0);
				return;
			}
			if (go == _btnMelee.gameObject)
			{
				OpenQuickBattlePage(TrainingEventBookType.Melee);
				return;
			}
			if (go == _btnResourceExplore.gameObject)
			{
				OpenQuickBattlePage(TrainingEventBookType.Dungeon, 99);
				return;
			}
			if (go == _btnDungeon.gameObject)
			{
				OpenDungeon();
				return;
			}
			if (go == _btnInfiniteTower.gameObject)
			{
				OpenEndlessTowerList();
				return;
			}
			for (int i = 0; i < _btnActivities.Count; i++)
			{
				if (go == _btnActivities[i].gameObject)
				{
					OpenQuickBattlePage(TrainingEventBookType.Activity, _activityChapters[i]);
					break;
				}
			}
		}

		private void OpenChallenge()
		{
			SingletonBase<PlayerChallenge>.Instance.OpenChallengePanel();
		}

		private void OnOpenColosseumLaunchedPanelColosseumDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			if ((bool)args[0])
			{
				BR.GCorePanelMgr.GetPanel<PanelColosseum>().OpenTeamEditor();
			}
		}

		private void OpenColosseum(bool openTeamEditor = false)
		{
			PanelUtil.LaunchPanel("panel_colosseum", PanelAnchor.Center, OnOpenColosseumLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, openTeamEditor);
		}

		private void OpenTeamBattle()
		{
			PanelUtil.LaunchPanel("panel_raid", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnOpenDailyQuestLaunchedDistrictMapDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			if (panel != null)
			{
				panel.CloseBtns();
				panel.BulletinQuestCtrl.SetIsOnlyShowDailyQuest(isOnlyShowDailyQuest: true);
				panel.TweenOpen.Play(forward: true);
			}
		}

		private void OpenDailyQuest()
		{
			BR.GCorePanelMgr.ClosePanel("panel_main_chardemo");
			BR.GCorePanelMgr.ClosePanel("panel_main_menubtn");
			BR.GCorePanelMgr.LaunchPanel("panel_district_map", PanelAnchor.Center, OnOpenDailyQuestLaunchedDistrictMapDo, PanelControlOption.ActivePanel, 15);
		}

		private void OpenQuickBattlePage(TrainingEventBookType book, int? chapter = null, int? section = null)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, delegate(PanelRes resObj, ExceptionBase resException, object[] args)
			{
				PanelQuickBattle panelQuickBattle = resObj as PanelQuickBattle;
				panelQuickBattle.SwitchToBook(book, chapter, section);
			}, PanelControlOption.ActivePanel);
		}

		private void OpenDungeon()
		{
			PanelUtil.LaunchPanel("panel_dungeon_select", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OpenEndlessTowerList()
		{
			PanelUtil.LaunchPanel("panel_tower_selectlist", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OpenConquering()
		{
			PanelUtil.LaunchPanel("panel_conquering", PanelAnchor.Center, delegate
			{
				BR.GCorePanelMgr.GetPanel<PanelConquering>().OpenPanel();
			}, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}
	}
}
