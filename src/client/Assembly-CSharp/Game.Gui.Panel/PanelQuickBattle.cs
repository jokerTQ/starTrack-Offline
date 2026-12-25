using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Common;
using Game.Common.Checker;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Battle.ContinueMenu;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.QuickBattle;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel.Orbment;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Battle;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.Session;
using Game.Player.TrainingEvent;
using Game.Scene;
using MovementEffects;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelQuickBattle : PanelBase
	{
		public enum DifficultyIndex
		{
			Normal,
			Hard,
			Nightmare
		}

		public enum GradeType
		{
			Common,
			Medium,
			High
		}

		private const int TRIGGER_OPEN_PAGE_DEFAULT = -1;

		private const int EVENT_BOOK_INDEX = 3;

		private const int EVENT_SHOP_ID = 303;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptToInfoPage;

		[SerializeField]
		private GameObject _goStagePage;

		[SerializeField]
		private GameObject _downMenu;

		[SerializeField]
		private UILabel _chapterTitle;

		[SerializeField]
		private UICustomScrollView _chapterScrollView;

		[SerializeField]
		private UICustomGrid _chapterGrid;

		[SerializeField]
		private UIQuickBattleChapterItem _chapterItem;

		[SerializeField]
		private UIQuickBattleSectionItem _sectionItem;

		[SerializeField]
		private List<UIQuickBattleBookItem> _bookItemList;

		[SerializeField]
		private List<GameObject> _bookItemRedDot;

		[SerializeField]
		private List<UIQuickBattleDifficultyItem> _difficultyItemList;

		[SerializeField]
		private UILabel _lbDifficultyText;

		[SerializeField]
		private UICustomScrollView _stageScrollView;

		[SerializeField]
		private UISlider _slider;

		[SerializeField]
		private UICustomGrid _stageGrid;

		[SerializeField]
		private UIQuickBattleStageItem[] _stageItemList;

		[SerializeField]
		private UIButton _btnEditTeamOpen;

		[SerializeField]
		private UIButton _btnManualOpen;

		[SerializeField]
		private UIButton _btnEventShop;

		[SerializeField]
		private UIQuickBattleRatingScore _uiRatingScore;

		[SerializeField]
		private UIQuickBattleRatingRewardMenu _uiRatingRewardMenu;

		private readonly int _refreshPeriod = 10;

		private int _bookIndex;

		private int _chapterIndex;

		private int _sectionIndex;

		private int _difficultyIndex;

		private bool _useLastStageScrollBarValue;

		private int _triggerOpenPage = -1;

		private R_DesignTrainingEventRow _lastSelectedTERow;

		private R_DesignTrainingEventRow _tempTERow;

		private float _lastStageScrollBarValue;

		private List<int> _unclearedStageIDs;

		private List<UIQuickBattleChapterItem> _chapterItemList;

		private List<UIQuickBattleSectionItem> _sectionItemList;

		private List<R_DesignTrainingEventRow> _browsableStageList;

		private SceneExploration _sceneExploration;

		private bool _isSwitchToStageItem;

		private List<int> nonCompeleteStageList;

		public static bool isEnteredBattle;

		public UIQuickBattleInfo battleInfo;

		private SceneExploration sceneExploration
		{
			get
			{
				if (_sceneExploration == null)
				{
					_sceneExploration = SceneExploration.Instance;
				}
				return _sceneExploration;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			BR.GPanelMgr.AddPanelAliveRef("panel_quickbattle_manual", this);
			_chapterItemList = new List<UIQuickBattleChapterItem>();
			_sectionItemList = new List<UIQuickBattleSectionItem>();
		}

		protected override void OnPanelStart()
		{
			_btnEventShop.AddOnClickEvent(OpenEventShop);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			if (!CheckCurrentScene())
			{
				ClosePanel();
				return;
			}
			BR.GPanelMgr.PushReturnEvent(Back);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			_ptEnter.Play(forward: true);
			_goStagePage.SetGoActive(bActive: false);
			AddEvents();
			Init();
			SendTrainingEventSyncRpc();
			if (IsInvoking("ShowStageItems"))
			{
				CancelInvoke("ShowStageItems");
			}
			InvokeRepeating("ShowStageItems", 0f, _refreshPeriod);
			ShowRewardReport();
			UpdateEventShopButton();
			CheckTrigger(customParameters);
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				if (_lastSelectedTERow.IsAvailable())
				{
					_useLastStageScrollBarValue = true;
				}
				_browsableStageList = null;
				_tempTERow = default(R_DesignTrainingEventRow);
				RemoveEvents();
				ResetChapterAndSectionList();
				CloseLoadingMinor();
				CancelInvoke("ShowStageItems");
			}
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_lastSelectedTERow = default(R_DesignTrainingEventRow);
				ResetChapterAndSectionList();
				_chapterItemList = null;
				_sectionItemList = null;
				_sceneExploration = null;
			}
		}

		public void SetSceneExploration(SceneExploration sceneExploration)
		{
			_sceneExploration = sceneExploration;
		}

		public void SwitchToStageItem(int designID)
		{
			_lastSelectedTERow = RTDesignUtil.TrainingEventForm.GetRow(designID);
		}

		public void SwitchToBook(TrainingEventBookType book, int? chapter = null, int? section = null)
		{
			int num = ((!chapter.HasValue) ? TrainingEventUtil.GetFirstBrowsableChapterInBook((int)book) : chapter.Value);
			int key = ((!section.HasValue) ? TrainingEventUtil.GetFirstBrowsableSectionInBookAndChapter((int)book, num) : section.Value);
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey((int)book) || !RTDesignUtil.TrainingEventForm.EventTable[(int)book].ContainsKey(num) || !RTDesignUtil.TrainingEventForm.EventTable[(int)book][num].ContainsKey(key))
			{
				_lastSelectedTERow = RTDesignUtil.TrainingEventForm.GetFirstEventInBook(0);
			}
			else
			{
				_lastSelectedTERow = RTDesignUtil.TrainingEventForm.EventTable[(int)book][num][key].Values[0].Values[0];
			}
		}

		public void ClosePlayTweenOnFinished()
		{
			ClosePanel();
		}

		private void ManualOpenOnClick(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_quickbattle_manual", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void EditTeamOpenOnClick(GameObject go)
		{
			if (battleInfo.TeamSelect != SingletonBase<PlayerRole>.Instance.TeamSelect)
			{
				SingletonBase<PlayerRole>.Instance.SelectTeam(battleInfo.TeamSelect);
			}
			CommonUtil.LaunchRole(UIRolePageType.Formation);
		}

		private void BackpackUpdated(BackpackEvent evt)
		{
			battleInfo.Refresh();
		}

		private void EnergyUpdated(EnergyEvent evt)
		{
			battleInfo.Refresh();
		}

		private void Synced(TrainingEventEvent evt)
		{
			CloseLoadingMinor();
			TrainingEventSyncEventArgs trainingEventSyncEventArgs = (TrainingEventSyncEventArgs)evt.EventArgs;
			if (!trainingEventSyncEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			GetInitIndices();
			CheckAndShowBattleCompletedResult();
			RefreshBookTabStatus();
			ShowChapterAndSectionTitle();
			ShowChapterAndSectionItems();
			InitChapterItemToggle();
			ShowDifficultyItems();
			ShowStageItems();
			UpdateRatingScore();
			UpdateRatingRewardScore();
			if (_isSwitchToStageItem)
			{
				_isSwitchToStageItem = false;
				ShowStageItem(_lastSelectedTERow);
			}
			if (_triggerOpenPage != -1)
			{
				_bookItemList[_triggerOpenPage].ButtonOnClick();
				_bookItemList[_triggerOpenPage].GetComponent<UIToggle>().Set(state: true);
				_triggerOpenPage = -1;
			}
			SetRedDot();
			UpdateEventShopButton();
		}

		private void Executed(TrainingEventEvent evt)
		{
			CloseLoadingMinor();
			TrainingEventExecuteEventArgs trainingEventExecuteEventArgs = (TrainingEventExecuteEventArgs)evt.EventArgs;
			if (!trainingEventExecuteEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			int iD = trainingEventExecuteEventArgs.ID;
			R_DesignTrainingEventRow trainingEventRow = TrainingEventUtil.GetTrainingEventRow(iD);
			if (trainingEventRow.Quest != 0)
			{
				return;
			}
			if (trainingEventRow.Type == 0)
			{
				if (_sceneExploration != null && _sceneExploration.AvgCtrl != null)
				{
					AvgPlayerCtrl avgCtrl = _sceneExploration.AvgCtrl;
					avgCtrl.CBAvgFinish = (Action)Delegate.Combine(avgCtrl.CBAvgFinish, new Action(StageAvgCompleted));
					AvgPlayCmd cmd = new AvgPlayCmd(trainingEventRow.Action);
					_sceneExploration.AvgCtrl.Play(cmd);
				}
			}
			else if (trainingEventRow.Type == 2)
			{
				StageRewardCompleted(null);
			}
		}

		private void Purchased(TrainingEventEvent evt)
		{
			CloseLoadingMinor();
			TrainingEventPurchaseEventArgs trainingEventPurchaseEventArgs = (TrainingEventPurchaseEventArgs)evt.EventArgs;
			if (!trainingEventPurchaseEventArgs.Success)
			{
				BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				RefreshStageItems();
			}
		}

		private void Rushed(TrainingEventEvent evt)
		{
			CloseLoadingMinor();
			ShowRewardReport();
		}

		private void ShowRewardReport()
		{
			if (SingletonBase<PlayerTrainingEvent>.Instance.trainingEventRushGiftEventArgsCache == null)
			{
				return;
			}
			TrainingEventRushGiftEventArgs trainingEventRushGiftEventArgsCache = SingletonBase<PlayerTrainingEvent>.Instance.trainingEventRushGiftEventArgsCache;
			if (!trainingEventRushGiftEventArgsCache.Success)
			{
				BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.QuickBattleRush;
			cReportData.ItemList.Add(new RRewardReport(RewardReportItemType.Level, 1, trainingEventRushGiftEventArgsCache.Exp));
			cReportData.ItemList.AddRange(trainingEventRushGiftEventArgsCache.GiftResult.GetReportItems());
			RewardUtil.ShowRewardReport(cReportData);
			RefreshStageItems();
			if (SingletonBase<PlayerTrainingEvent>.Instance.trainingEventRushGiftEventArgsCache != null)
			{
				SingletonBase<PlayerTrainingEvent>.Instance.trainingEventRushGiftEventArgsCache.Dispose();
			}
			SingletonBase<PlayerTrainingEvent>.Instance.trainingEventRushGiftEventArgsCache = null;
		}

		private void CheckTrigger(object[] customParameters)
		{
			if (customParameters != null && customParameters.Length != 0)
			{
				_triggerOpenPage = (int)customParameters[0];
			}
		}

		private void SetRedDot()
		{
			for (int i = 0; i < _bookItemRedDot.Count; i++)
			{
				_bookItemRedDot[i].SetGoActive(TrainingEventUtil.GetStartableButIncompleteCount(i) != 0 && _bookItemList[i].IsEnable);
			}
		}

		private void StageAvgCompleted()
		{
			CheckStageIsClearedAndShowReward();
			RefreshChapterAndSectionItems();
			RefreshDifficultyItems();
			ShowStageItems();
			if (sceneExploration != null && sceneExploration.AvgCtrl != null)
			{
				AvgPlayerCtrl avgCtrl = sceneExploration.AvgCtrl;
				avgCtrl.CBAvgFinish = (Action)Delegate.Remove(avgCtrl.CBAvgFinish, new Action(StageAvgCompleted));
			}
		}

		private void StageBattleCompleted()
		{
			CheckStageIsClearedAndShowReward();
		}

		private void StageRewardCompleted(QuestEvent evt)
		{
			CheckStageIsClearedAndShowReward();
			RefreshChapterAndSectionItems();
			RefreshDifficultyItems();
			ShowStageItems();
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(18, StageRewardCompleted);
		}

		private void CheckStageIsClearedAndShowReward()
		{
			if (_unclearedStageIDs == null)
			{
				return;
			}
			for (int i = 0; i < _unclearedStageIDs.Count; i++)
			{
				int num = _unclearedStageIDs[i];
				if (TrainingEventUtil.IsStageCleared(num))
				{
					ShowStageClearedReward(num);
				}
			}
		}

		private void SendTrainingEventSyncRpc()
		{
			OpenLoadingMinor();
			ServerRpc.PlayerTrainingEventServerCmd(1u, 0uL, null);
		}

		private void SendTrainingEventExecuteRpc(int trainingEventID)
		{
			_useLastStageScrollBarValue = true;
			_lastSelectedTERow = RTDesignUtil.TrainingEventForm.GetRow(trainingEventID);
			_unclearedStageIDs = GetUnclearedStageIDs(_lastSelectedTERow);
			_lastStageScrollBarValue = GetStageScrollBarValue();
			if (_lastSelectedTERow.Type == 2 && TrainingEventUtil.IsStageCleared(_lastSelectedTERow))
			{
				BR.GSceneMgr.ShowConfirmMsg(2832, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (_lastSelectedTERow.Quest != 0)
			{
				if (_lastSelectedTERow.Type == 0)
				{
					if (_sceneExploration != null && _sceneExploration.AvgCtrl != null)
					{
						AvgPlayerCtrl avgCtrl = _sceneExploration.AvgCtrl;
						avgCtrl.CBAvgFinish = (Action)Delegate.Combine(avgCtrl.CBAvgFinish, new Action(StageAvgCompleted));
					}
				}
				else if (_lastSelectedTERow.Type == 1)
				{
					isEnteredBattle = true;
				}
				else if (_lastSelectedTERow.Type == 2)
				{
					SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(18, StageRewardCompleted);
				}
			}
			else if (_lastSelectedTERow.Type == 1)
			{
				isEnteredBattle = true;
			}
			OpenLoadingMinor();
			Timing.RunCoroutine(WaitExecuteQuickBattle(trainingEventID));
		}

		private IEnumerator<float> WaitExecuteQuickBattle(int trainingEventID)
		{
			yield return Timing.WaitForSeconds(0.5f);
			SingletonBase<PlayerTrainingEvent>.Instance.SendExecuteReq(trainingEventID, 0f);
		}

		private void SendTrainingEventPurchaseRpc(int purchaseGroup)
		{
			OpenLoadingMinor();
			SingletonBase<PlayerTrainingEvent>.Instance.SendPurchaseReq(purchaseGroup, 0f);
		}

		private void SendTrainingEventRushRpc(int trainingEventID, int executeCount)
		{
			OpenLoadingMinor();
			SingletonBase<PlayerTrainingEvent>.Instance.SendRushReq(trainingEventID, executeCount, 0f);
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			battleInfo.TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			battleInfo.Refresh();
		}

		private void Init()
		{
			_btnManualOpen.gameObject.GetOrAddComponent<UIEventListener>().onClick = ManualOpenOnClick;
			_btnEditTeamOpen.gameObject.GetOrAddComponent<UIEventListener>().onClick = EditTeamOpenOnClick;
			InitializeBookItems();
			_chapterTitle.text = string.Empty;
			InitializeDifficultyItems();
			_stageGrid.onDragChangeItem = OnStageGridDragChange;
			InitializeStageItems();
			battleInfo.SetBattleButtonOnClickAction(BattleButtonOnClickAction);
			battleInfo.SetRushButtonOnClickAction(RushButtonOnClickAction);
		}

		private void AddEvents()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, BackpackUpdated);
			SingletonBase<PlayerEnergy>.Instance.Event.AddNotExistListener(2, EnergyUpdated);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.AddNotExistListener(1, Synced);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.AddNotExistListener(2, Executed);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.AddNotExistListener(3, Purchased);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.AddNotExistListener(4, Rushed);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, BackpackUpdated);
			SingletonBase<PlayerEnergy>.Instance.Event.RemoveExistListener(2, EnergyUpdated);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.RemoveExistListener(1, Synced);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.RemoveExistListener(2, Executed);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.RemoveExistListener(3, Purchased);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.RemoveExistListener(4, Rushed);
			SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			CloseLoadingMinor();
			SingletonBase<PlayerTrainingEvent>.Instance.ResetRpcCmdSendFlag();
		}

		private int GetLatesetBrowsableChapterIndex(int bookIndex)
		{
			List<R_DesignTrainingEventRow> chapterList = RTDesignUtil.TrainingEventForm.GetChapterList(bookIndex);
			chapterList.Sort(ChapterItemCompare);
			for (int i = 0; i < chapterList.Count; i++)
			{
				if (TrainingEventUtil.IsStageBrowsable(chapterList[i].Id))
				{
					return chapterList[i].Chapter;
				}
			}
			return 0;
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_quickbattle");
		}

		private void Back()
		{
			ClosePanel();
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("QuickBattleExecute");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("QuickBattleExecute");
		}

		private bool CheckCurrentScene()
		{
			if (sceneExploration == null)
			{
				Log.Warn("Get null main scene exploration");
				return false;
			}
			SubSceneDistrict subScene = sceneExploration.GetSubScene<SubSceneDistrict>();
			if (subScene == null)
			{
				Log.Warn("Get null sub scene district");
				return false;
			}
			return true;
		}

		private List<int> GetUnclearedStageIDs(R_DesignTrainingEventRow row)
		{
			List<int> list = new List<int>();
			if (!row.IsAvailable())
			{
				Log.Warn("Get null training event row");
				return list;
			}
			List<R_DesignTrainingEventRow> stageList = RTDesignUtil.TrainingEventForm.GetStageList(row.Book, row.Chapter, row.Section, row.Difficulty);
			stageList.Sort(StageItemComparer);
			for (int i = 0; i < stageList.Count; i++)
			{
				if (!TrainingEventUtil.IsStageCleared(stageList[i].Id))
				{
					list.Add(stageList[i].Id);
				}
			}
			return list;
		}

		private bool CheckBookEnable(int bookId)
		{
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(bookId))
			{
				return false;
			}
			foreach (KeyValuePair<int, SortedList<int, SortedList<int, SortedList<int, R_DesignTrainingEventRow>>>> item in RTDesignUtil.TrainingEventForm.EventTable[bookId])
			{
				if (TrainingEventUtil.IsChapterHasBrowsable(bookId, item.Key))
				{
					return true;
				}
			}
			return false;
		}

		private void ChangeToAvailableTab()
		{
			for (int i = 0; i < _bookItemList.Count; i++)
			{
				if (_bookItemList[i].IsEnable)
				{
					_bookIndex = _bookItemList[i].BookID;
					break;
				}
			}
		}

		private void GetInitIndices()
		{
			for (int i = 0; i < _bookItemList.Count; i++)
			{
				if (!CheckBookEnable(_bookItemList[i].BookID) || !RTDesignUtil.SystemSwitcherForm.IsTrainingEventCaseOn(_bookItemList[i].BookID))
				{
					_bookItemList[i].IsEnable = false;
				}
				else if (!_bookItemList[i].IsEnable)
				{
					_bookItemList[i].IsEnable = true;
				}
			}
			if (_lastSelectedTERow.IsAvailable() && !_bookItemList[_lastSelectedTERow.Book].IsEnable)
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				_lastSelectedTERow = default(R_DesignTrainingEventRow);
			}
			if (!_lastSelectedTERow.IsAvailable())
			{
				_bookIndex = RTDesignUtil.TrainingEventForm.EventTable.Keys[0];
				if (!_bookItemList[_bookIndex].IsEnable)
				{
					ChangeToAvailableTab();
				}
				_chapterIndex = GetLatesetBrowsableChapterIndex(_bookIndex);
				_sectionIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex].Keys[0];
				_difficultyIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys[0];
			}
			else
			{
				_bookIndex = _lastSelectedTERow.Book;
				if (!_bookItemList[_bookIndex].IsEnable)
				{
					ChangeToAvailableTab();
				}
				_chapterIndex = _lastSelectedTERow.Chapter;
				_sectionIndex = _lastSelectedTERow.Section;
				_difficultyIndex = _lastSelectedTERow.Difficulty;
			}
		}

		private void CheckAndShowBattleCompletedResult()
		{
			if (_lastSelectedTERow.IsAvailable() && isEnteredBattle)
			{
				StageBattleCompleted();
				isEnteredBattle = false;
			}
		}

		private void InitializeBookItems()
		{
			for (int i = 0; i < _bookItemList.Count; i++)
			{
				_bookItemList[i].SetBookID(i);
				_bookItemList[i].SetOnClickAction(BookItemOnClickAction);
			}
		}

		private void RefreshBookTabStatus()
		{
			for (int i = 0; i < _bookItemList.Count; i++)
			{
				UIToggle component = _bookItemList[i].gameObject.GetComponent<UIToggle>();
				if (component != null)
				{
					component.Set(i == _bookIndex);
				}
			}
		}

		private void BookItemOnClickAction(UIQuickBattleBookItem bookItem)
		{
			if (bookItem == null)
			{
				Log.Warn("Get null component 'UIQuickBattleBookItem'");
			}
			else if (_bookIndex != bookItem.BookID)
			{
				_bookIndex = bookItem.BookID;
				_chapterIndex = TrainingEventUtil.GetFirstBrowsableChapterInBook(_bookIndex);
				_sectionIndex = TrainingEventUtil.GetFirstBrowsableSectionInBookAndChapter(_bookIndex, _chapterIndex);
				if (!RTDesignUtil.TrainingEventForm.EventTable[_bookIndex].ContainsKey(_chapterIndex) || !RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex].ContainsKey(_sectionIndex))
				{
					_bookIndex = 0;
					_chapterIndex = RTDesignUtil.TrainingEventForm.GetFirstEventInBook(_bookIndex).Chapter;
					_sectionIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex].Keys[0];
					GetInitIndices();
					CheckAndShowBattleCompletedResult();
					RefreshBookTabStatus();
				}
				else
				{
					_difficultyIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys[0];
				}
				_useLastStageScrollBarValue = false;
				ShowChapterAndSectionTitle();
				ShowChapterAndSectionItems();
				ShowDifficultyItems();
				ShowStageItems();
				UpdateRatingScore();
				UpdateRatingRewardScore();
				UpdateEventShopButton();
			}
		}

		private void ApplyChapterListLayout(bool isTraining)
		{
			UIPanel panel = _chapterScrollView.panel;
			if (panel == null)
			{
				panel = _chapterScrollView.GetComponent<UIPanel>();
			}
			if (panel != null)
			{
				// The prefab clip is 324x500 with its top edge at the chapter list top. Its lower
				// 170px have always been covered by the rating reward chest (TrainingRatingReward),
				// which only looked fine while the book had six chapters. Keep the same top edge,
				// stop above the chest title bar, and let the list scroll for the training book.
				Vector4 target = isTraining ? new Vector4(-10f, 82f, 324f, 336f) : new Vector4(-10f, 0f, 324f, 500f);
				if (panel.baseClipRegion != target)
				{
					// The disabled legacy UIScrollView on the same object would otherwise run
					// UpdatePosition from baseClipRegion's setter and move the list; suppress it.
					UIScrollView legacyScroll = panel.GetComponent<UIScrollView>();
					UIProgressBar legacyH = null;
					UIProgressBar legacyV = null;
					if (legacyScroll != null)
					{
						legacyH = legacyScroll.horizontalScrollBar;
						legacyV = legacyScroll.verticalScrollBar;
						legacyScroll.horizontalScrollBar = null;
						legacyScroll.verticalScrollBar = null;
					}
					panel.baseClipRegion = target;
					if (legacyScroll != null)
					{
						legacyScroll.horizontalScrollBar = legacyH;
						legacyScroll.verticalScrollBar = legacyV;
					}
				}
			}
			UIProgressBar chapterScrollBar = _chapterScrollView.verticalScrollBar;
			if (!isTraining)
			{
				if (chapterScrollBar != null && chapterScrollBar.gameObject.activeSelf)
				{
					chapterScrollBar.gameObject.SetActive(false);
				}
				_chapterScrollView.showScrollBars = UICustomScrollView.ShowCondition.OnlyIfNeeded;
				return;
			}
			if (panel == null || chapterScrollBar == null)
			{
				return;
			}
			GameObject barObject = chapterScrollBar.gameObject;
			UIAtlas barAtlas = null;
			if (_slider != null)
			{
				UISprite stageTrack = _slider.backgroundWidget as UISprite;
				if (stageTrack != null)
				{
					barAtlas = stageTrack.atlas;
				}
				if (barAtlas == null && _slider.thumb != null)
				{
					UISprite stageThumb = _slider.thumb.GetComponent<UISprite>();
					if (stageThumb != null)
					{
						barAtlas = stageThumb.atlas;
					}
				}
			}
			if (barAtlas != null)
			{
				UISprite chapterTrack = chapterScrollBar.backgroundWidget as UISprite;
				if (chapterTrack != null && chapterTrack.atlas == null)
				{
					chapterTrack.atlas = barAtlas;
				}
				if (chapterScrollBar.thumb != null)
				{
					UISprite chapterThumb = chapterScrollBar.thumb.GetComponent<UISprite>();
					if (chapterThumb != null && chapterThumb.atlas == null)
					{
						chapterThumb.atlas = barAtlas;
					}
				}
			}
			UIPanel barPanel = barObject.GetComponent<UIPanel>();
			if (barPanel == null)
			{
				barPanel = barObject.AddComponent<UIPanel>();
			}
			if (!barObject.activeSelf)
			{
				barObject.SetActive(true);
			}
			barPanel.clipping = UIDrawCall.Clipping.None;
			barPanel.depth = panel.depth + 1;
			Transform barParent = chapterScrollBar.transform.parent;
			if (barParent != null)
			{
				Vector3[] corners = panel.worldCorners;
				float minX = float.MaxValue;
				float maxX = float.MinValue;
				float minY = float.MaxValue;
				float maxY = float.MinValue;
				for (int i = 0; i < corners.Length; i++)
				{
					Vector3 local = barParent.InverseTransformPoint(corners[i]);
					if (local.x < minX)
					{
						minX = local.x;
					}
					if (local.x > maxX)
					{
						maxX = local.x;
					}
					if (local.y < minY)
					{
						minY = local.y;
					}
					if (local.y > maxY)
					{
						maxY = local.y;
					}
				}
				float viewHeight = maxY - minY;
				float trackHeight = Mathf.Max(22f, viewHeight - 24f);
				Vector3 barPos = chapterScrollBar.transform.localPosition;
				chapterScrollBar.transform.localPosition = new Vector3(maxX, (minY + maxY) * 0.5f, barPos.z);
				int trackHeightInt = Mathf.RoundToInt(trackHeight);
				UIWidget track = chapterScrollBar.backgroundWidget;
				if (track != null)
				{
					track.autoResizeBoxCollider = true;
					track.height = trackHeightInt;
					track.ResizeCollider();
				}
				UIWidget foreground = chapterScrollBar.foregroundWidget;
				if (foreground != null)
				{
					foreground.height = trackHeightInt;
				}
				BoxCollider collider = barObject.GetComponent<BoxCollider>();
				if (collider != null)
				{
					Vector3 size = collider.size;
					size.y = trackHeight;
					collider.size = size;
				}
			}
			_chapterScrollView.showScrollBars = UICustomScrollView.ShowCondition.Always;
			chapterScrollBar.alpha = 1f;
			chapterScrollBar.ForceUpdate();
		}

		private void ApplyChapterTitleFontForTraining()
		{
			if (_bookIndex != (int)TrainingEventBookType.training || _chapterTitle == null)
			{
				return;
			}
			const int BaseFontSize = 35;
			int minFontSize = BaseFontSize;
			string headerText = _chapterTitle.text;
			List<R_DesignTrainingEventRow> chapterList = RTDesignUtil.TrainingEventForm.GetChapterList(_bookIndex);
			for (int i = 0; i < chapterList.Count; i++)
			{
				if (!TrainingEventUtil.IsChapterHasBrowsable(chapterList[i].Book, chapterList[i].Chapter))
				{
					continue;
				}
				string title = chapterList[i].ChapterStr;
				if (string.IsNullOrEmpty(title))
				{
					continue;
				}
				_chapterTitle.fontSize = BaseFontSize;
				_chapterTitle.text = title;
				_chapterTitle.ProcessText();
				int finalSize = _chapterTitle.finalFontSize;
				if (finalSize > 0 && finalSize < minFontSize)
				{
					minFontSize = finalSize;
				}
			}
			_chapterTitle.fontSize = BaseFontSize;
			_chapterTitle.text = headerText;
			_chapterTitle.ProcessText();
			_chapterTitle.fontSize = Mathf.Max(1, minFontSize);
			_chapterTitle.ProcessText();
		}

		private void ApplyChapterItemTitleFontForTraining()
		{
			if (_bookIndex != (int)TrainingEventBookType.training)
			{
				return;
			}
			const int BaseFontSize = 30;
			int minFontSize = BaseFontSize;
			bool any = false;
			for (int i = 0; i < _chapterItemList.Count; i++)
			{
				UILabel label = _chapterItemList[i].GetTitleLabel();
				if (label == null)
				{
					continue;
				}
				label.fontSize = BaseFontSize;
				label.ProcessText();
				int finalSize = label.finalFontSize;
				if (finalSize > 0)
				{
					if (!any || finalSize < minFontSize)
					{
						minFontSize = finalSize;
					}
					any = true;
				}
			}
			if (!any)
			{
				return;
			}
			int uniformSize = Mathf.Max(1, minFontSize);
			for (int j = 0; j < _chapterItemList.Count; j++)
			{
				UILabel label2 = _chapterItemList[j].GetTitleLabel();
				if (label2 != null)
				{
					label2.fontSize = uniformSize;
					label2.ProcessText();
				}
			}
		}

		private void ShowChapterAndSectionItems()
		{
			bool isTraining = _bookIndex == (int)TrainingEventBookType.training;
			ApplyChapterListLayout(isTraining);
			ResetChapterAndSectionList();
			List<R_DesignTrainingEventRow> chapterList = RTDesignUtil.TrainingEventForm.GetChapterList(_bookIndex);
			for (int i = 0; i < chapterList.Count; i++)
			{
				if (!TrainingEventUtil.IsChapterHasBrowsable(chapterList[i].Book, chapterList[i].Chapter))
				{
					continue;
				}
				AddChapterItem(chapterList[i]);
				List<R_DesignTrainingEventRow> sectionList = RTDesignUtil.TrainingEventForm.GetSectionList(_bookIndex, chapterList[i].Chapter);
				if (sectionList.Count > 1)
				{
					for (int j = 0; j < sectionList.Count; j++)
					{
						AddSectionItem(sectionList[j]);
					}
				}
			}
			if (isTraining)
			{
				ApplyChapterItemTitleFontForTraining();
			}
			_chapterGrid.Reposition();
			_chapterScrollView.ResetPosition();
			int num = 0;
			int k = 0;
			int num2 = 0;
			for (; k < _chapterItemList.Count; k++)
			{
				if (_chapterItemList[k].ChapterIndex == _chapterIndex)
				{
					num = num2;
					break;
				}
				if (_chapterItemList[k].gameObject.activeSelf)
				{
					num2++;
				}
			}
			if (isTraining)
			{
				float contentHeight = _chapterScrollView.bounds.extents.y * 2f;
				float scrollRange = contentHeight - _chapterScrollView.panel.height;
				float dragY = 0f;
				if (scrollRange > 0.01f)
				{
					float offset = (float)num * _chapterGrid.cellHeight;
					dragY = Mathf.Clamp01(offset / scrollRange);
				}
				_chapterScrollView.SetDragAmount(0f, dragY, updateScrollbars: true);
				UIProgressBar chapterScrollBar = _chapterScrollView.verticalScrollBar;
				if (chapterScrollBar != null)
				{
					chapterScrollBar.ForceUpdate();
				}
			}
			else
			{
				float num3 = _chapterScrollView.bounds.extents.y * 2f - _chapterScrollView.panel.height;
				float num4 = (float)num * _chapterScrollView.Grid.cellHeight;
				_chapterScrollView.SetDragAmount(0f, num4 / num3, updateScrollbars: false);
			}
			_chapterScrollView.Scroll(0f);
			_chapterScrollView.currentMomentum = Vector3.zero;
		}

		private void ShowChapterAndSectionTitle()
		{
			R_DesignTrainingEventRow firstEventInSection = RTDesignUtil.TrainingEventForm.GetFirstEventInSection(_bookIndex, _chapterIndex, _sectionIndex);
			if (!firstEventInSection.IsAvailable())
			{
				Log.Warn("Stage informations not found: book index = {0}, chapter index = {1}", _bookIndex, _chapterIndex);
			}
			else if (string.IsNullOrEmpty(firstEventInSection.SectionStr))
			{
				_chapterTitle.text = firstEventInSection.ChapterStr;
			}
			else
			{
				_chapterTitle.text = $"{firstEventInSection.ChapterStr} - {firstEventInSection.SectionStr}";
			}
			if (_bookIndex == (int)TrainingEventBookType.training)
			{
				ApplyChapterTitleFontForTraining();
			}
			else
			{
				_chapterTitle.fontSize = 35;
			}
		}

		private void ResetChapterAndSectionList()
		{
			if (_chapterItemList != null)
			{
				for (int i = 0; i < _chapterItemList.Count; i++)
				{
					if ((bool)_chapterItemList[i] && (bool)_chapterItemList[i].gameObject)
					{
						UnityEngine.Object.DestroyImmediate(_chapterItemList[i].gameObject, allowDestroyingAssets: true);
					}
				}
				_chapterItemList.Clear();
			}
			if (_sectionItemList != null)
			{
				for (int j = 0; j < _sectionItemList.Count; j++)
				{
					UnityEngine.Object.DestroyImmediate(_sectionItemList[j].gameObject, allowDestroyingAssets: true);
				}
				_sectionItemList.Clear();
			}
		}

		private void AddChapterItem(R_DesignTrainingEventRow teRow)
		{
			GameObject gameObject = _chapterGrid.gameObject.AddChild(_chapterItem.gameObject);
			UIQuickBattleChapterItem component = gameObject.GetComponent<UIQuickBattleChapterItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIQuickBattleChapterItem' in gameobject");
				return;
			}
			gameObject.SetGoActive(bActive: true);
			component.SetRowInfo(teRow);
			component.SetOnClickAction(ChapterItemOnClickAction);
			_chapterItemList.Add(component);
		}

		private void AddSectionItem(R_DesignTrainingEventRow teRow)
		{
			GameObject gameObject = _chapterGrid.gameObject.AddChild(_sectionItem.gameObject);
			UIQuickBattleSectionItem component = gameObject.GetComponent<UIQuickBattleSectionItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIQuickBattleSectionItem' in gameobject");
				return;
			}
			gameObject.SetGoActive(bActive: true);
			component.SetRowInfo(teRow);
			component.SetCurrentIndex(_bookIndex, _chapterIndex);
			component.SetOnClickAction(SectionItemOnClickAction);
			_sectionItemList.Add(component);
		}

		private void RefreshChapterAndSectionItems()
		{
			for (int i = 0; i < _chapterItemList.Count; i++)
			{
				_chapterItemList[i].Refresh();
			}
			for (int j = 0; j < _sectionItemList.Count; j++)
			{
				_sectionItemList[j].SetCurrentIndex(_bookIndex, _chapterIndex);
				_sectionItemList[j].Refresh();
			}
			_chapterGrid.Reposition();
		}

		private void ChapterItemOnClickAction(UIQuickBattleChapterItem chapterItem)
		{
			if (chapterItem == null)
			{
				Log.Warn("Get null component 'UIQuickBattleChapterItem'");
			}
			else if (_chapterIndex != chapterItem.ChapterIndex)
			{
				_chapterIndex = chapterItem.ChapterIndex;
				_sectionIndex = TrainingEventUtil.GetFirstBrowsableSectionInBookAndChapter(_bookIndex, _chapterIndex);
				if (!TrainingEventUtil.IsDifficultyHasBrowsable(_bookIndex, _chapterIndex, _sectionIndex, _difficultyIndex))
				{
					_difficultyIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys[0];
				}
				_useLastStageScrollBarValue = false;
				RefreshChapterAndSectionItems();
				ShowChapterAndSectionTitle();
				ShowDifficultyItems();
				ShowStageItems();
				UpdateRatingScore();
				UpdateRatingRewardScore();
			}
		}

		private void SectionItemOnClickAction(UIQuickBattleSectionItem sectionItem)
		{
			if (sectionItem == null)
			{
				Log.Warn("Get null component 'UIQuickBattleSectionItem'");
			}
			else if (_chapterIndex != sectionItem.ChapterIndex || _sectionIndex != sectionItem.SectionIndex)
			{
				_chapterIndex = sectionItem.ChapterIndex;
				_sectionIndex = sectionItem.SectionIndex;
				if (!TrainingEventUtil.IsDifficultyHasBrowsable(_bookIndex, _chapterIndex, _sectionIndex, _difficultyIndex))
				{
					_difficultyIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys[0];
				}
				_useLastStageScrollBarValue = false;
				ShowChapterAndSectionTitle();
				ShowDifficultyItems();
				ShowStageItems();
				UpdateRatingScore();
				UpdateRatingRewardScore();
			}
		}

		private void InitChapterItemToggle()
		{
			if (_chapterItemList == null)
			{
				return;
			}
			for (int i = 0; i < _chapterItemList.Count; i++)
			{
				if (_chapterItemList[i].ChapterIndex == _chapterIndex)
				{
					UIToggle component = _chapterItemList[i].gameObject.GetComponent<UIToggle>();
					if (component != null)
					{
						component.Set(state: true);
					}
				}
			}
		}

		private void InitializeDifficultyItems()
		{
			for (int i = 0; i < _difficultyItemList.Count; i++)
			{
				if (Enum.IsDefined(typeof(DifficultyIndex), i))
				{
					_difficultyItemList[i].SetBaseDifficulty(i);
					_difficultyItemList[i].SetButtonOnClickAction(DifficultyItemOnClick);
					_difficultyItemList[i].gameObject.SetGoActive(bActive: false);
				}
				else
				{
					Log.Warn("difficulty item error {0}", i);
				}
			}
		}

		private void ShowDifficultyItems()
		{
			if (RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys.Count <= 1)
			{
				_downMenu.SetActive(value: false);
				return;
			}
			_downMenu.SetActive(value: true);
			for (int i = 0; i < _difficultyItemList.Count; i++)
			{
				_difficultyItemList[i].SetSelectingBook(_bookIndex);
				_difficultyItemList[i].SetSelectingChapter(_chapterIndex);
				_difficultyItemList[i].SetSelectingSection(_sectionIndex);
				_difficultyItemList[i].SetSelectingDifficulty(_difficultyIndex);
				_difficultyItemList[i].Refresh();
			}
			if (_lbDifficultyText != null)
			{
				UIQuickBattleDifficultyItem uIQuickBattleDifficultyItem = _difficultyItemList[_difficultyIndex];
				_lbDifficultyText.text = uIQuickBattleDifficultyItem.DifficultyText;
			}
		}

		private void RefreshDifficultyItems()
		{
			for (int i = 0; i < _difficultyItemList.Count; i++)
			{
				_difficultyItemList[i].Refresh();
			}
		}

		private void DifficultyItemOnClick(UIQuickBattleDifficultyItem difficultyItem)
		{
			if (difficultyItem == null)
			{
				Log.Warn("Get null component 'UIQuickBattleDifficultyItem'");
				return;
			}
			UIDropdown uIDropdown = null;
			if ((bool)_downMenu)
			{
				uIDropdown = _downMenu.GetComponent<UIDropdown>();
			}
			if (_difficultyIndex == difficultyItem.BaseDifficulty)
			{
				if ((bool)uIDropdown)
				{
					uIDropdown.HideMenu();
				}
				return;
			}
			_difficultyIndex = difficultyItem.BaseDifficulty;
			_useLastStageScrollBarValue = false;
			ShowChapterAndSectionTitle();
			ShowDifficultyItems();
			ShowStageItems();
			UpdateRatingScore();
			UpdateRatingRewardScore();
			if ((bool)uIDropdown)
			{
				uIDropdown.HideMenu();
			}
		}

		private void InitializeStageItems()
		{
			for (int i = 0; i < _stageItemList.Length; i++)
			{
				_stageItemList[i].SetStageOnClickAction(StageItemOnClickAction);
				_stageItemList[i].SetRewardOnClickAction(StageItemRewardOnClickAction);
				_stageItemList[i].SetResetOnClickAction(StageItemResetOnClickAction);
			}
		}

		private void ShowStageItems()
		{
			_goStagePage.SetGoActive(bActive: true);
			for (int i = 0; i < _bookItemList.Count; i++)
			{
				if (!CheckBookEnable(_bookItemList[i].BookID) || !RTDesignUtil.SystemSwitcherForm.IsTrainingEventCaseOn(_bookItemList[i].BookID))
				{
					_bookItemList[i].IsEnable = false;
				}
				else if (!_bookItemList[i].IsEnable)
				{
					_bookItemList[i].IsEnable = true;
				}
			}
			List<R_DesignTrainingEventRow> browsableStageList = GetBrowsableStageList();
			browsableStageList.Sort(StageItemComparer);
			if (IsDesignRowListElementEqual(browsableStageList, _browsableStageList))
			{
				RefreshStageItems();
				return;
			}
			_browsableStageList = browsableStageList;
			if (_browsableStageList.Count == 0)
			{
				_useLastStageScrollBarValue = false;
				_bookIndex = 0;
				_chapterIndex = RTDesignUtil.TrainingEventForm.GetFirstEventInBook(_bookIndex).Chapter;
				_sectionIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex].Keys[0];
				_difficultyIndex = RTDesignUtil.TrainingEventForm.EventTable[_bookIndex][_chapterIndex][_sectionIndex].Keys[0];
				GetInitIndices();
				CheckAndShowBattleCompletedResult();
				RefreshBookTabStatus();
				ShowChapterAndSectionTitle();
				ShowChapterAndSectionItems();
				InitChapterItemToggle();
				ShowDifficultyItems();
				_goStagePage.SetGoActive(bActive: true);
				browsableStageList = GetBrowsableStageList();
				browsableStageList.Sort(StageItemComparer);
				UpdateRatingScore();
				UpdateRatingRewardScore();
				if (_isSwitchToStageItem)
				{
					_isSwitchToStageItem = false;
					ShowStageItem(_lastSelectedTERow);
				}
			}
			for (int j = 0; j < _stageItemList.Length; j++)
			{
				SetStageItem(j, _stageItemList[j]);
			}
			_stageGrid.Reposition();
			_stageScrollView.RealItemNum = _browsableStageList.Count;
			_stageScrollView.ResetPosition();
			if (_useLastStageScrollBarValue)
			{
				_useLastStageScrollBarValue = false;
				_stageScrollView.verticalScrollBar.value = _lastStageScrollBarValue;
			}
			_slider.value += 0.001f;
		}

		private bool IsDesignRowListElementEqual(List<R_DesignTrainingEventRow> listA, List<R_DesignTrainingEventRow> listB)
		{
			if (listA == null && listB == null)
			{
				return true;
			}
			if (listA == null || listB == null)
			{
				return false;
			}
			if (listA.Count != listB.Count)
			{
				return false;
			}
			for (int i = 0; i < listA.Count; i++)
			{
				if (!listA[i].Id.Equals(listB[i].Id))
				{
					return false;
				}
			}
			return true;
		}

		private List<R_DesignTrainingEventRow> GetBrowsableStageList()
		{
			List<R_DesignTrainingEventRow> stageList = RTDesignUtil.TrainingEventForm.GetStageList(_bookIndex, _chapterIndex, _sectionIndex, _difficultyIndex);
			List<R_DesignTrainingEventRow> list = new List<R_DesignTrainingEventRow>();
			for (int i = 0; i < stageList.Count; i++)
			{
				if (TrainingEventUtil.IsStageBrowsable(stageList[i].Id))
				{
					list.Add(stageList[i]);
				}
			}
			return list;
		}

		private void SetStageItem(int index, UIQuickBattleStageItem item)
		{
			if (item == null)
			{
				Log.Warn("Get null 'UIQuickBattleStageItem' to set info");
				return;
			}
			item.gameObject.SetGoActive(index < _browsableStageList.Count);
			if (index < _browsableStageList.Count)
			{
				item.SetRowInfo(_browsableStageList[index]);
			}
		}

		private bool OnStageGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= _browsableStageList.Count)
			{
				return false;
			}
			UIQuickBattleStageItem component = scrollViewItem.GetComponent<UIQuickBattleStageItem>();
			SetStageItem(idx, component);
			return true;
		}

		private void RefreshStageItems()
		{
			for (int i = 0; i < _stageItemList.Length; i++)
			{
				_stageItemList[i].Refresh();
			}
		}

		private void StageItemOnClickAction(UIQuickBattleStageItem stageItem)
		{
			if (stageItem.RowInfo.IsAvailable() && !SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull(overflow: true) && !SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true))
			{
				if (!stageItem.IsRemainCountEnough)
				{
					BR.GSceneMgr.ShowConfirmMsg(2995, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					ShowStageItem(stageItem.RowInfo);
				}
			}
		}

		private void ShowStageItem(R_DesignTrainingEventRow rowInfo)
		{
			int type = rowInfo.Type;
			switch (type)
			{
			case 0:
			case 2:
				SendTrainingEventExecuteRpc(rowInfo.Id);
				break;
			case 1:
				SwitchToBattleInfoPage(rowInfo);
				break;
			default:
				Log.Warn("Unknown stage type {0}", type);
				break;
			}
		}

		private float GetStageScrollBarValue()
		{
			if (_stageScrollView == null)
			{
				return 0f;
			}
			if (_stageScrollView.verticalScrollBar == null)
			{
				return 0f;
			}
			return _stageScrollView.verticalScrollBar.value;
		}

		private void StageItemRewardOnClickAction(UIQuickBattleStageItem stageItem)
		{
			ShowStageRewardPreview(stageItem.RowInfo.Id);
		}

		private void StageItemResetOnClickAction(UIQuickBattleStageItem stageItem)
		{
			CheckStageReset(stageItem.RowInfo);
		}

		private void UpdateRatingScore()
		{
			int starGroup = RTDesignUtil.TrainingEventForm.GetStarGroup(_bookIndex, _chapterIndex, _sectionIndex, _difficultyIndex);
			_uiRatingScore.SetRatingGroup(starGroup);
		}

		private void UpdateRatingRewardScore()
		{
			int starGroup = RTDesignUtil.TrainingEventForm.GetStarGroup(_bookIndex, _chapterIndex, _sectionIndex, _difficultyIndex);
			_uiRatingRewardMenu.SetRatingGroup(starGroup);
		}

		private void UpdateEventShopButton()
		{
			bool bActive = _bookIndex == 3;
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("Event store"))
			{
				bActive = false;
			}
			_btnEventShop.gameObject.SetGoActive(bActive);
		}

		private void OpenEventShop()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_shop", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, 303);
		}

		private void SwitchToBattleInfoPage(R_DesignTrainingEventRow teRow)
		{
			_tempTERow = teRow;
			battleInfo.SetInfo(teRow);
			_ptToInfoPage.Play(forward: true);
		}

		private void BattleButtonOnClickAction(QuickBattleData data)
		{
			int id = data.Id;
			int aP = data.AP;
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action);
			if (energy < aP)
			{
				CommonUtil.ShowApNotEnoughMsg();
			}
			else
			{
				SendTrainingEventExecuteRpc(id);
			}
		}

		private void RushButtonOnClickAction(QuickBattleData data, bool isMultiRush)
		{
			int executeCount = ((!isMultiRush) ? data.NormalRushExecuteCount : data.MultiRushExecuteCount);
			int aP = data.AP;
			int requiredCostAP = aP * executeCount;
			int requiredRushItemAmount = 1 * executeCount;
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				CheckerArgs checkerArgs = new CheckerArgs();
				checkerArgs.AddCheckRoleFull();
				checkerArgs.AddCheckAnyBackpackFull(overflow: true);
				checkerArgs.AddCheckEnergyEnough(EnergyType.Action, requiredCostAP);
				checkerArgs.AddCheckItemEnough(98, requiredRushItemAmount);
				if (CheckerUtil.Check(checkerArgs) && !SingletonBase<PlayerBattle>.Instance.IsInBattle)
				{
					int id = data.Id;
					SendTrainingEventRushRpc(id, executeCount);
				}
			};
			string text = string.Empty;
			if (RTDesignUtil.ItemForm.HasRow(98))
			{
				text = RTDesignUtil.ItemForm.GetRow(98).ItemName;
			}
			else
			{
				Log.Warn("Invalid item ID {0}", 98);
			}
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(data.ConsumItem);
			if (data.ConsumItem != 0)
			{
				ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(data.ConsumItem, bClone: false);
				if (itemCount < executeCount)
				{
					int num = executeCount - itemCount;
					BR.GSceneMgr.ShowConfirmMsg(1082, null, UnitSettingOption.TextFormatParam(itemStruct.ItemName, num.ToString()));
				}
				else
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(2001304, confirmCb, null, UnitSettingOption.TextFormatParam(itemStruct.ItemName, requiredRushItemAmount.ToString(), text, requiredRushItemAmount.ToString(), requiredCostAP.ToString()));
				}
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(2001302, confirmCb, null, UnitSettingOption.TextFormatParam(text, requiredRushItemAmount.ToString(), requiredCostAP.ToString()));
			}
		}

		private void ShowStageClearedReward(int stageID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(stageID))
			{
				Log.Warn("Invalid stage ID {0}", stageID);
				return;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(stageID);
			if (row.Quest != 0)
			{
				RewardUtil.ShowQuestRewardContent(row.Quest, row.Name, ReportType.QuickBattleComplete);
			}
			else
			{
				RewardUtil.ShowGiftBoxRewardContent(row.ClearGift, row.Name, ReportType.QuickBattleComplete);
			}
		}

		private void ShowStageRewardPreview(int stageID)
		{
			if (!RTDesignUtil.TrainingEventForm.HasRow(stageID))
			{
				Log.Warn("Invalid stage ID {0}", stageID);
				return;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(stageID);
			if (row.Quest != 0)
			{
				RewardUtil.ShowQuestRewardContent(row.Quest, row.Name, ReportType.QuickBattlePreview);
			}
			else
			{
				RewardUtil.ShowGiftBoxRewardContent(row.ClearGift, row.Name, ReportType.QuickBattlePreview);
			}
		}

		private void CheckStageReset(R_DesignTrainingEventRow row)
		{
			if (row.ExtraResetType == 1)
			{
				Dictionary<int, int> purchaseData = SingletonBase<PlayerTrainingEvent>.Instance.PurchaseData;
				int extraResetParam = row.ExtraResetParam;
				int num = (purchaseData.ContainsKey(row.Id) ? purchaseData[row.Id] : 0);
				int costBC = RTDesignUtil.ProgressivePriceForm.GetTrainingEventPrice(num + 1, extraResetParam);
				int trainingEventMax = RTDesignUtil.ProgressivePriceForm.GetTrainingEventMax(extraResetParam);
				int num2 = trainingEventMax - num;
				Action<UnitSettingOption[]> confirmCb = delegate
				{
					if (SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, costBC))
					{
						OpenLoadingMinor();
						SingletonBase<PlayerTrainingEvent>.Instance.SendPurchaseReq(row.Id, 0f);
					}
					else
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1017, null);
					}
				};
				if (costBC > 0)
				{
					if (trainingEventMax == -1)
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2993, confirmCb, null, UnitSettingOption.TextFormatParam(costBC.ToString()));
					}
					else
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2994, confirmCb, null, UnitSettingOption.TextFormatParam(costBC.ToString(), num2.ToString(), trainingEventMax.ToString()));
					}
				}
				else
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2995, null);
				}
				return;
			}
			int itemID = row.ExtraResetParam;
			R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(itemID);
			Action<UnitSettingOption[]> confirmCb2 = delegate
			{
				if (SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemID) >= 1)
				{
					OpenLoadingMinor();
					SingletonBase<PlayerTrainingEvent>.Instance.SendPurchaseReq(row.Id, 0f);
				}
				else
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2834, null);
				}
			};
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2833, confirmCb2, null, UnitSettingOption.TextFormatParam(row2.ItemName));
		}

		public static int ChapterItemCompare(R_DesignTrainingEventRow x, R_DesignTrainingEventRow y)
		{
			if (x.Chapter > y.Chapter)
			{
				return -1;
			}
			if (x.Chapter == y.Chapter)
			{
				return 0;
			}
			return 1;
		}

		private static int StageItemComparer(R_DesignTrainingEventRow x, R_DesignTrainingEventRow y)
		{
			if (x.Sort > y.Sort)
			{
				return -1;
			}
			if (x.Sort == y.Sort)
			{
				return 0;
			}
			return 1;
		}

		private static void OnGachaBackBattlePanelDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			if (!panel.GetLockButton)
			{
				panel.StartPanel();
			}
		}

		public static void CheckAndOpenBattleBackPanel()
		{
			if (isEnteredBattle)
			{
				switch (PanelBattle.BackPanelType)
				{
				case BattleBackPanelType.QuickBattle:
					LaunchBattleBackPanel("panel_quickbattle");
					break;
				case BattleBackPanelType.Equipment:
					LaunchBattleBackPanel("panel_eqptupgrade");
					break;
				case BattleBackPanelType.Gacha:
					BR.GCorePanelMgr.LaunchPanel("panel_gacha", PanelAnchor.Center, OnGachaBackBattlePanelDo, PanelControlOption.ActivePanel);
					break;
				case BattleBackPanelType.Orbment:
					PanelOrbmentUtil.OpenOrbmentPanel(OrbmentHomeMenuType.Compact);
					break;
				case BattleBackPanelType.Train:
					CommonUtil.LaunchRole(UIRolePageType.Training);
					break;
				default:
					LaunchBattleBackPanel("panel_quickbattle");
					break;
				}
			}
		}

		private static void LaunchBattleBackPanel(string panelName)
		{
			BR.GCorePanelMgr.LaunchPanel(panelName, PanelAnchor.Center, PanelControlOption.ActivePanel);
		}
	}
}
