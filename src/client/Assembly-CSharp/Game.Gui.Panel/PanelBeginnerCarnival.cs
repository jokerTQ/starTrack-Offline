using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.BeginnerCarnival;
using Game.Gui.Component.RewardReport;
using Game.Player.BeginnerCarnival;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBeginnerCarnival : PanelBase
	{
		private const int _DEFAULT_DAY = 1;

		private const int _DEFAULT_CATEGORY = 1;

		private const int _DEFAULT_SHORT_CUT_TRIGGER = 0;

		private const int _REMAIN_TIME_UPDATE_PERIOD = 1;

		[SerializeField]
		private List<UIBeginnerCarnivalDayItem> _dayItemList;

		[SerializeField]
		private List<UIBeginnerCarnivalRequestItem> _requestItemList;

		[SerializeField]
		private List<UIBeginnerCarnivalCategoryItem> _categoryItemList;

		[SerializeField]
		private List<UILabel> _categoryLabelList;

		[SerializeField]
		private UIScrollView _dayScrollView;

		[SerializeField]
		private UIScrollView _requestScrollView;

		[SerializeField]
		private UICustomGrid _dayGrid;

		[SerializeField]
		private UICustomGrid _requestGrid;

		[SerializeField]
		private UILabel _lbRemainDay;

		[SerializeField]
		private UILabel _lbRemainHMS;

		private int _day = 1;

		private int _category = 1;

		private int _shortCutTriggerID;

		private int _timePassedFromSynced;

		private bool _initDone;

		private bool _sendingSyncRpc;

		private bool _sendingRewardRpc;

		private bool _sendingStartRpc;

		private bool _mainNoticeEnable;

		private List<int> _days;

		private List<int> _requests;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public bool MainNoticeEnable
		{
			get
			{
				return _mainNoticeEnable;
			}
			set
			{
				_mainNoticeEnable = value;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			_day = 1;
			_category = 1;
			_shortCutTriggerID = 0;
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			AddPlayerEvent();
			Init();
			if (SingletonBase<PlayerBeginnerCarnival>.Instance.StartTime == 0)
			{
				SendStartRPC();
			}
			else
			{
				SendSyncRPC();
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				_sendingRewardRpc = false;
				RemovePlayerEvent();
				if (_shortCutTriggerID != 0)
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(_shortCutTriggerID);
				}
				CancelInvoke();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void SendSyncRPC()
		{
			if (!_sendingSyncRpc)
			{
				OpenLoadingMinor();
				_sendingSyncRpc = true;
				SingletonBase<PlayerBeginnerCarnival>.Instance.SendSyncReq(0f);
			}
		}

		private void SendReceiveRPC(int bcID)
		{
			if (!_sendingRewardRpc)
			{
				OpenLoadingMinor();
				_sendingRewardRpc = true;
				SingletonBase<PlayerBeginnerCarnival>.Instance.SendReceiveReq(bcID, 0f);
			}
		}

		private void SendStartRPC()
		{
			if (!_sendingStartRpc)
			{
				OpenLoadingMinor();
				_sendingStartRpc = true;
				SingletonBase<PlayerBeginnerCarnival>.Instance.SendStartReq(0f);
			}
		}

		private void DayItemOnClickAction(int day)
		{
			if (_day != day)
			{
				_day = day;
				_category = 1;
				RefreshUI();
			}
		}

		private void DayItemRewardViewAction(int day)
		{
			BeginnerCarnivalDayInfo dayInfo = BeginnerCarnivalUtil.GetDayInfo(day);
			if (dayInfo != null)
			{
				int clearReward = dayInfo.ClearReward;
				RewardUtil.ShowGiftBoxRewardContent(clearReward, string.Empty, ReportType.BeginnerCarnivalPreview);
			}
		}

		private void DayItemRewardReceiveAction(int day)
		{
			BeginnerCarnivalDayInfo dayInfo = BeginnerCarnivalUtil.GetDayInfo(day);
			int dayBCID = dayInfo.DayBCID;
			SendReceiveRPC(dayBCID);
		}

		private void RequestItemReceiveOnClickAction(int bcID)
		{
			if (!BeginnerCarnivalUtil.GetBeginnerCarnivalRow(bcID).IsAvailable())
			{
				Log.Warn("Invalid row ID {0}", bcID);
			}
			else
			{
				SendReceiveRPC(bcID);
			}
		}

		private void RequestItemShortCutOnClickAction(int shortCutTriggerID)
		{
			_shortCutTriggerID = shortCutTriggerID;
			ClosePanel();
		}

		private void RequestItemRewardViewOnClickAction(int bcID)
		{
			R_DesignBeginnerCarnivalRow beginnerCarnivalRow = BeginnerCarnivalUtil.GetBeginnerCarnivalRow(bcID);
			if (!beginnerCarnivalRow.IsAvailable())
			{
				Log.Warn("Invalid row ID {0}", bcID);
			}
			else
			{
				int achievement = beginnerCarnivalRow.Achievement;
				RewardUtil.ShowAchievementRewardContent(achievement, string.Empty, ReportType.BeginnerCarnivalPreview);
			}
		}

		private void CategoryItemOnClickAction(int categoryID)
		{
			if (_category != categoryID)
			{
				_category = categoryID;
				RefreshUI();
			}
		}

		private void UpdateRemainTime()
		{
			int num = SingletonBase<PlayerBeginnerCarnival>.Instance.RemainTime - _timePassedFromSynced;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = num / 86400;
			int num3 = num % 86400 / 3600;
			int num4 = num % 3600 / 60;
			int num5 = num % 60;
			_lbRemainDay.text = $"{num2}";
			_lbRemainHMS.text = $"{num3} : {num4} : {num5}";
			_timePassedFromSynced++;
		}

		private void AddPlayerEvent()
		{
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.AddNotExistListener(1, BeginnerCarnivalSync);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.AddNotExistListener(2, BeginnerCarnivalReceive);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.AddNotExistListener(3, BeginnerCarnivalStart);
		}

		private void RemovePlayerEvent()
		{
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.RemoveExistListener(1, BeginnerCarnivalSync);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.RemoveExistListener(2, BeginnerCarnivalReceive);
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.RemoveExistListener(3, BeginnerCarnivalStart);
		}

		private void BeginnerCarnivalSync(BeginnerCarnivalEvent evt)
		{
			_sendingSyncRpc = false;
			CloseLoadingMinor();
			RefreshUI();
			_dayGrid.Reposition();
			_dayScrollView.ResetPosition();
			_timePassedFromSynced = 0;
			CancelInvoke();
			InvokeRepeating("UpdateRemainTime", 0f, 1f);
		}

		private void BeginnerCarnivalReceive(BeginnerCarnivalEvent evt)
		{
			_sendingRewardRpc = false;
			CloseLoadingMinor();
			BeginnerCarnivalReceiveEventArgs beginnerCarnivalReceiveEventArgs = (BeginnerCarnivalReceiveEventArgs)evt.EventArgs;
			if (beginnerCarnivalReceiveEventArgs.Success)
			{
				int iD = beginnerCarnivalReceiveEventArgs.ID;
				R_DesignBeginnerCarnivalRow beginnerCarnivalRow = BeginnerCarnivalUtil.GetBeginnerCarnivalRow(iD);
				if (beginnerCarnivalRow.Type == 1)
				{
					int achievement = beginnerCarnivalRow.Achievement;
					RewardUtil.ShowAchievementRewardContent(achievement, string.Empty, ReportType.BeginnerCarnivalComplete);
				}
				else
				{
					int reward = beginnerCarnivalRow.Reward;
					RewardUtil.ShowGiftBoxRewardContent(reward, string.Empty, ReportType.BeginnerCarnivalComplete);
				}
				RefreshUI();
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void BeginnerCarnivalStart(BeginnerCarnivalEvent evt)
		{
			_sendingStartRpc = false;
			CloseLoadingMinor();
			RefreshUI();
			_timePassedFromSynced = 0;
			CancelInvoke();
			InvokeRepeating("UpdateRemainTime", 0f, 1f);
		}

		private void Init()
		{
			if (_initDone)
			{
				return;
			}
			for (int i = 0; i < _dayItemList.Count; i++)
			{
				if ((bool)_dayItemList[i])
				{
					_dayItemList[i].SetDayOnClickAction(DayItemOnClickAction);
					_dayItemList[i].SetRewardViewAction(DayItemRewardViewAction);
					_dayItemList[i].SetRewardReceiveAction(DayItemRewardReceiveAction);
				}
			}
			_dayGrid.onDragChangeItem = OnDayGridDragChange;
			for (int j = 0; j < _requestItemList.Count; j++)
			{
				if ((bool)_requestItemList[j])
				{
					_requestItemList[j].SetReceiveOnClickAction(RequestItemReceiveOnClickAction);
					_requestItemList[j].SetShortCutOnClickAction(RequestItemShortCutOnClickAction);
					_requestItemList[j].SetRewardViewOnClickAction(RequestItemRewardViewOnClickAction);
				}
			}
			_requestGrid.onDragChangeItem = OnRequestGridDragChange;
			for (int k = 0; k < _categoryItemList.Count; k++)
			{
				if ((bool)_categoryItemList[k])
				{
					_categoryItemList[k].SetOnClickAction(CategoryItemOnClickAction);
				}
			}
			_initDone = true;
		}

		private void RefreshUI()
		{
			_days = new List<int>(RTDesignUtil.BeginnerCarnivalForm.DayInfoLookUp.Keys);
			BeginnerCarnivalDayInfo dayInfo = BeginnerCarnivalUtil.GetDayInfo(_day);
			_requests = dayInfo.RequestList[_category];
			bool flag = false;
			for (int i = 0; i < _dayItemList.Count; i++)
			{
				if ((bool)_dayItemList[i])
				{
					_dayItemList[i].gameObject.SetGoActive(bActive: true);
					_dayItemList[i].SetInfoAndUpdate(_days[i], _day);
					if (_dayItemList[i].IsNotifierEnable && !flag)
					{
						flag = true;
					}
				}
			}
			for (int j = 0; j < _categoryLabelList.Count; j++)
			{
				_categoryLabelList[j].text = CommonUtil.GetText(dayInfo.CategoryTitle[j + 1]);
			}
			MainNoticeEnable = flag;
			SingletonBase<PlayerBeginnerCarnival>.Instance.Event.Dispatch(4, new BeginnerCarnivalEvent());
			for (int k = 0; k < _requestItemList.Count; k++)
			{
				if ((bool)_requestItemList[k])
				{
					if (k >= _requests.Count)
					{
						_requestItemList[k].gameObject.SetGoActive(bActive: false);
						continue;
					}
					_requestItemList[k].gameObject.SetGoActive(bActive: true);
					_requestItemList[k].SetInfoAndUpdate(_requests[k]);
				}
			}
			_requestGrid.Reposition();
			_requestScrollView.ResetPosition();
			for (int l = 0; l < _categoryItemList.Count; l++)
			{
				_categoryItemList[l].SetInfoAndUpdate(_day, _category);
			}
		}

		private bool OnDayGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= _days.Count)
			{
				return false;
			}
			_dayItemList[idx].SetInfoAndUpdate(_days[idx], _day);
			return true;
		}

		private bool OnRequestGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= _requests.Count)
			{
				return false;
			}
			_requestItemList[idx].SetInfoAndUpdate(_requests[idx]);
			return true;
		}

		private void ClosePanel()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_beginner_carnival");
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("BeginnerCarnival");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("BeginnerCarnival");
		}
	}
}
