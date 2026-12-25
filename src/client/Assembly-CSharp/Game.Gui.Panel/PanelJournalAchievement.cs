using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.RewardReport;
using Game.Player.Achievement;
using Game.Player.Trigger;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalAchievement : PanelBase
	{
		[SerializeField]
		private UILabel _point;

		[SerializeField]
		private UIAchievementParentItem _achvParentItem;

		[SerializeField]
		private UITable _achvParentTable;

		[SerializeField]
		private UIScrollView _achvParentScrollView;

		[SerializeField]
		private UIAchievementTabItem _achvTabItem;

		[SerializeField]
		private UICustomGrid _achvTabGrid;

		[SerializeField]
		private UICustomScrollView _achvTabScrollView;

		[SerializeField]
		private UIRemoteSortIdSeter _achvTabSetter;

		[SerializeField]
		private UIButton _btnReceiveAll;

		[SerializeField]
		private UIAchievementShare _uiAchievementShare;

		public bool openMultiParent;

		private bool _initDone;

		private bool _sendingRewardRpc;

		private int _reviewingTabID;

		private int _postAchvID = -1;

		private UIAchievementParentItem.FilterType _filterType;

		private static Dictionary<int, UIAchievementParentItem.FilterType> UIAchievementFilterType = new Dictionary<int, UIAchievementParentItem.FilterType>();

		private UIAchievementChildItem _rewardOnClickedAchvChildItem;

		private List<UIAchievementParentItem> _achvParentItemList;

		private List<UIAchievementTabItem> _achvTabItemList;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			AddPlayerEvent();
			ResetUI();
			_initDone = true;
			if (_postAchvID != -1)
			{
				ShowAchievementContent(_postAchvID);
				_postAchvID = -1;
			}
			RefreshAchievementTabItems();
			RefreshAchievementParentItemContents();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_initDone = false;
				_postAchvID = -1;
				RemovePlayerEvent();
			}
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				CleanCache();
			}
		}

		public void SendRewardRquest(UIAchievementChildItem childAchvItem)
		{
			if (!_sendingRewardRpc)
			{
				_rewardOnClickedAchvChildItem = childAchvItem;
				if (_rewardOnClickedAchvChildItem == null)
				{
					Log.Warn("Get null child achievement item");
				}
				else
				{
					SendRewardRpc();
				}
			}
		}

		public void ShowAchievementContent(int achvID)
		{
			if (!_initDone)
			{
				_postAchvID = achvID;
				return;
			}
			Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvID);
			if (achievement == null)
			{
				return;
			}
			int achvParent = achievement.Design.AchvParent;
			if (achvParent != 0)
			{
				achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvParent);
			}
			int achvParent2 = achievement.Design.AchvParent;
			AchievementTabItemOnClick(achvParent2);
			for (int i = 0; i < _achvParentItemList.Count; i++)
			{
				if (achievement.ID == _achvParentItemList[i].AchvID)
				{
					_achvParentItemList[i].OpenParent();
					break;
				}
			}
			Timing.RunCoroutine(TableRepositionAfterAFrame());
		}

		private void SendRewardRpc()
		{
			_sendingRewardRpc = true;
			OpenLoadingMinor();
			SingletonBase<PlayerAchievement>.Instance.ReceiveReward(_rewardOnClickedAchvChildItem.AchvID, 0f);
		}

		private void SendAllRewardRpc(GameObject go)
		{
			_sendingRewardRpc = true;
			OpenLoadingMinor();
			SingletonBase<PlayerAchievement>.Instance.ReceiveAllReward(0f);
		}

		private void OnResultReceived(AchievementEvent evt)
		{
			OpenLoadingMinor();
			SetPoint();
			RefreshAchievementTabItems();
			RefreshAchievementParentItemContents();
			ActivateReceiveAllButton();
			CloseLoadingMinor();
		}

		private void OnRewardSuccessReceived(AchievementEvent evt)
		{
			ShowRewardReceivedMessage(_rewardOnClickedAchvChildItem.AchvID);
			RefreshAchievementTabItems();
			RefreshAchievementParentItemContents();
			ActivateReceiveAllButton();
			_sendingRewardRpc = false;
			CloseLoadingMinor();
		}

		private void OnRewardFailureReceived(AchievementEvent evt)
		{
			Log.Warn("Reward receiving of achievement {0} failed", _rewardOnClickedAchvChildItem.AchvID);
			BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			_sendingRewardRpc = false;
			CloseLoadingMinor();
		}

		private void OnConfirmAllRewardRecived()
		{
			BR.GSceneMgr.ShowConfirmMsg(2000104, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void OnAllRewardReceived(AchievementEvent evt)
		{
			AllRewardReceivedEventArgs allRewardReceivedEventArgs = (AllRewardReceivedEventArgs)evt.EventArgs;
			List<int> receivedList = allRewardReceivedEventArgs.ReceivedList;
			bool allSuccess = allRewardReceivedEventArgs.AllSuccess;
			if (receivedList.Count > 0)
			{
				CReportData cReportData = new CReportData();
				cReportData.Type = ReportType.AchievementAllReceive;
				cReportData.ItemList = RewardUtil.GetAchievementReward(receivedList);
				if (!allSuccess)
				{
					cReportData.ConfirmCallback = OnConfirmAllRewardRecived;
				}
				RewardUtil.ShowRewardReport(cReportData);
			}
			else if (!allSuccess)
			{
				BR.GSceneMgr.ShowConfirmMsg(2000104, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			RefreshAchievementTabItems();
			RefreshAchievementParentItemContents();
			ActivateReceiveAllButton();
			_sendingRewardRpc = false;
			CloseLoadingMinor();
		}

		private void SetPoint()
		{
			_point.text = $"{SingletonBase<PlayerAchievement>.Instance.GetPoint()}";
		}

		private void SetAchievementParentItems()
		{
			_achvParentTable.gameObject.SetGoActive(bActive: true);
			ResetAchievementParentItem();
			List<Achievement> parentAchievmentListByTab = SingletonBase<PlayerAchievement>.Instance.GetParentAchievmentListByTab(_reviewingTabID);
			for (int i = 0; i < parentAchievmentListByTab.Count; i++)
			{
				AddAchievementParentItem(parentAchievmentListByTab[i]);
			}
			_achvParentTable.Reposition();
			_achvParentScrollView.ResetPosition();
		}

		private void ResetAchievementParentItem()
		{
			if (_achvParentItemList != null)
			{
				for (int i = 0; i < _achvParentItemList.Count; i++)
				{
					_achvParentItemList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_achvParentItemList[i].gameObject);
				}
				_achvParentItemList.Clear();
			}
			_achvParentItemList = new List<UIAchievementParentItem>();
		}

		private void AddAchievementParentItem(Achievement achv)
		{
			int achvPreceding = achv.Design.AchvPreceding;
			if ((achvPreceding != 0 && !SingletonBase<PlayerAchievement>.Instance.IsAchieved(achvPreceding)) || !achv.IsTriggerPass)
			{
				return;
			}
			GameObject gameObject = _achvParentTable.gameObject.AddChild(_achvParentItem.gameObject);
			UIAchievementParentItem component = gameObject.GetComponent<UIAchievementParentItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIAchievementParentItem' in gameobject");
				return;
			}
			component.gameObject.SetGoActive(bActive: true);
			component.SetAchievement(achv);
			if (!UIAchievementFilterType.ContainsKey(achv.ID))
			{
				UIAchievementFilterType.Add(achv.ID, _filterType);
			}
			component.SetFilterType(UIAchievementFilterType[achv.ID]);
			component.SetDetailOnClickAction(AchievmentParentItemDetailOnClickAction);
			component.SetFilterOnClickAction(AchievementParentItemFilterOnClickAction);
			_achvParentItemList.Add(component);
		}

		private void AchievmentParentItemDetailOnClickAction(UIAchievementParentItem parentItem)
		{
			if (parentItem.IsOpening)
			{
				parentItem.CloseParent();
			}
			else
			{
				if (!openMultiParent)
				{
					for (int i = 0; i < _achvParentItemList.Count; i++)
					{
						_achvParentItemList[i].CloseParent();
					}
				}
				parentItem.OpenParent();
			}
			_achvParentTable.Reposition();
			_achvParentScrollView.Scroll(0.001f);
		}

		private void AchievementParentItemFilterOnClickAction(UIAchievementParentItem parentItem)
		{
			if (UIAchievementFilterType.ContainsKey(parentItem.AchvID))
			{
				UIAchievementFilterType[parentItem.AchvID] = parentItem.Type;
			}
			else
			{
				UIAchievementFilterType.Add(parentItem.AchvID, parentItem.Type);
			}
			if (parentItem.IsOpening)
			{
				parentItem.OpenParent();
			}
			Timing.RunCoroutine(TableRepositionAfterAFrame());
		}

		private void RefreshAchievementParentItemContents()
		{
			for (int i = 0; i < _achvParentItemList.Count; i++)
			{
				_achvParentItemList[i].Refresh();
			}
			Timing.RunCoroutine(TableRepositionAfterAFrame());
		}

		private IEnumerator<float> TableRepositionAfterAFrame()
		{
			yield return Timing.WaitForOneFrame;
			_achvParentTable.Reposition();
			_achvParentScrollView.Scroll(0.001f);
		}

		private void SetAchievementTabItems()
		{
			_achvTabGrid.gameObject.SetGoActive(bActive: true);
			if (_achvTabItemList != null)
			{
				bool flag = false;
				for (int i = 0; i < _achvTabItemList.Count; i++)
				{
					if (_achvTabItemList[i].TabID == _reviewingTabID)
					{
						_achvTabItemList[i].SetIsReviewing(isReviewing: true);
						flag = true;
					}
					else
					{
						_achvTabItemList[i].SetIsReviewing(isReviewing: false);
					}
				}
				if (flag)
				{
					return;
				}
			}
			ResetAchievementTabItem();
			int num = 0;
			if (RTDesignUtil.AchievementForm.ChildTabData.ContainsKey(_reviewingTabID))
			{
				num = RTDesignUtil.AchievementForm.ChildTabData[_reviewingTabID].Parent;
			}
			IList<int> keys = RTDesignUtil.AchievementForm.ParentTabData.Keys;
			for (int j = 0; j < keys.Count; j++)
			{
				int num2 = keys[j];
				AchievementTabInfo achievementTabInfo = RTDesignUtil.AchievementForm.ParentTabData[num2];
				if (achievementTabInfo.Trigger != 0 && !TriggerUtil.IsTriggerable(achievementTabInfo.Trigger))
				{
					continue;
				}
				AddAchievementTabItem(num2, isReviewing: false);
				if (num2 != num)
				{
					continue;
				}
				for (int k = 0; k < achievementTabInfo.Children.Count; k++)
				{
					int num3 = achievementTabInfo.Children[k];
					AchievementTabInfo achievementTabInfo2 = RTDesignUtil.AchievementForm.ChildTabData[num3];
					if (achievementTabInfo2.Trigger == 0 || TriggerUtil.IsTriggerable(achievementTabInfo2.Trigger))
					{
						AddAchievementTabItem(num3, num3 == _reviewingTabID);
					}
				}
			}
			_achvTabGrid.Reposition();
			_achvTabScrollView.ResetPosition();
		}

		private void ResetAchievementTabItem()
		{
			if (_achvTabItemList != null)
			{
				for (int i = 0; i < _achvTabItemList.Count; i++)
				{
					_achvTabItemList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_achvTabItemList[i].gameObject);
				}
				_achvTabItemList.Clear();
			}
			_achvTabItemList = new List<UIAchievementTabItem>();
		}

		private void AddAchievementTabItem(int tabID, bool isReviewing)
		{
			GameObject gameObject = _achvTabGrid.gameObject.AddChild(_achvTabItem.gameObject);
			UIAchievementTabItem component = gameObject.GetComponent<UIAchievementTabItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIAchievementTabItem' in gameobject");
				return;
			}
			component.gameObject.SetGoActive(bActive: true);
			component.SetInfo(tabID);
			component.SetIsReviewing(isReviewing);
			component.SetTabOnClickAction(AchievementTabItemOnClick);
			_achvTabItemList.Add(component);
		}

		private void RefreshAchievementTabItems()
		{
			for (int i = 0; i < _achvTabItemList.Count; i++)
			{
				_achvTabItemList[i].Refresh();
			}
		}

		private void AchievementTabItemOnClick(int selectedTabID)
		{
			int targetChildTabID = GetTargetChildTabID(selectedTabID);
			if (targetChildTabID == _reviewingTabID)
			{
				for (int i = 0; i < _achvTabItemList.Count; i++)
				{
					_achvTabItemList[i].Refresh();
				}
			}
			else
			{
				_reviewingTabID = targetChildTabID;
				SetAchievementParentItems();
				SetAchievementTabItems();
			}
		}

		private void Init()
		{
			_sendingRewardRpc = false;
			_reviewingTabID = 0;
			_achvTabItem.gameObject.SetGoActive(bActive: false);
			_achvParentItem.gameObject.SetGoActive(bActive: false);
			_achvParentTable.gameObject.SetGoActive(bActive: false);
			_point.text = string.Empty;
			_btnReceiveAll.gameObject.GetOrAddComponent<UIEventListener>().onClick = SendAllRewardRpc;
			_uiAchievementShare.ClosePanel(null);
		}

		private void ResetUI()
		{
			SetPoint();
			_reviewingTabID = GetTargetChildTabID(_reviewingTabID);
			SetAchievementTabItems();
			SetAchievementParentItems();
			ActivateReceiveAllButton();
		}

		private void ActivateReceiveAllButton()
		{
			_btnReceiveAll.gameObject.SetGoActive(SingletonBase<PlayerAchievement>.Instance.HasNormalUnrewarded());
		}

		private void AddPlayerEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, OnResultReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, OnRewardSuccessReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(5, OnRewardFailureReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(6, OnAllRewardReceived);
		}

		private void RemovePlayerEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, OnResultReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, OnRewardSuccessReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(5, OnRewardFailureReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(6, OnAllRewardReceived);
		}

		private int GetTargetChildTabID(int selectedTabID)
		{
			int num = 0;
			if (RTDesignUtil.AchievementForm.ParentTabData.ContainsKey(selectedTabID))
			{
				return (RTDesignUtil.AchievementForm.ParentTabData[selectedTabID].Children.Count > 0) ? RTDesignUtil.AchievementForm.ParentTabData[selectedTabID].Children[0] : 0;
			}
			if (RTDesignUtil.AchievementForm.ChildTabData.ContainsKey(selectedTabID))
			{
				return selectedTabID;
			}
			int key = ((RTDesignUtil.AchievementForm.ParentTabData.Count > 0) ? RTDesignUtil.AchievementForm.ParentTabData.Keys[0] : 0);
			return RTDesignUtil.AchievementForm.ParentTabData.ContainsKey(key) ? ((RTDesignUtil.AchievementForm.ParentTabData[key].Children.Count > 0) ? RTDesignUtil.AchievementForm.ParentTabData[key].Children[0] : 0) : 0;
		}

		private void ShowRewardReceivedMessage(int achvID)
		{
			AchievementUtil.ShowAchievementReward(achvID);
		}

		private void CleanCache()
		{
			_rewardOnClickedAchvChildItem = null;
			ResetAchievementParentItem();
			_achvParentItemList = null;
			ResetAchievementTabItem();
			_achvTabItemList = null;
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("Achievement");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Achievement");
		}
	}
}
