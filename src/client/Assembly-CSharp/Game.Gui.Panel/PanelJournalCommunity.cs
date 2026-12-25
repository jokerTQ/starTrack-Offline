#define LOG_DEBUG
using System;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Player.Referee;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalCommunity : PanelBase
	{
		public const int PAGE_SEARCH = 0;

		public const int PAGE_FRIEND = 1;

		public const int PAGE_FAPPLY = 2;

		public const int PAGE_WAITING = 3;

		public const int PAGE_HELPER = 4;

		public const int PAGE_MYCARD = 5;

		public const int PAGE_REFEREE = 6;

		public const int PAGE_TutorSearch = 7;

		public const int PAGE_TutorInfo = 8;

		public const int PAGE_req = 9;

		[SerializeField]
		private UIToggle[] mTogArray;

		[SerializeField]
		private UICardcase mCardCaseFriend;

		[SerializeField]
		private UICardcase mCardCaseApply;

		[SerializeField]
		private UICardcase mCardCaseWaiting;

		[SerializeField]
		private UICardcase mCardCaseHelper;

		[SerializeField]
		private UISprite mNotifier;

		[SerializeField]
		private UISprite[] mArrow;

		[SerializeField]
		private TriggerTogglable _triggerTogglable;

		[SerializeField]
		private GameObject _tutorSearchObj;

		[SerializeField]
		private GameObject _tutorInfo;

		[SerializeField]
		private UIGrid _grid;

		public void ShowCommunityContent(int page)
		{
			CheckShowTutorSearchBtn();
			SetTab(page);
			onClick_Tab(mTogArray[page].gameObject);
		}

		public void UpdatePageNotifier()
		{
			bool bActive = PlayerFriend.applys.Count > 0;
			mNotifier.gameObject.SetGoActive(bActive);
		}

		public void CheckShowTutorSearchBtn()
		{
			if (!_triggerTogglable.CheckTriggers())
			{
				_tutorInfo.SetGoActive(bActive: false);
				_tutorSearchObj.SetGoActive(bActive: false);
				return;
			}
			RefereeInfo referral = SingletonBase<PlayerReferee>.Instance.referral;
			if (referral != null && referral.state != "apply")
			{
				_tutorInfo.SetGoActive(bActive: true);
				_tutorSearchObj.SetGoActive(bActive: false);
			}
			else
			{
				_tutorInfo.SetGoActive(bActive: false);
				_tutorSearchObj.SetGoActive(bActive: true);
			}
			_grid.Reposition();
		}

		protected override void OnPanelAwake()
		{
			TriggerTogglable triggerTogglable = _triggerTogglable;
			triggerTogglable.OnToggleFinished = (Action<bool>)Delegate.Combine(triggerTogglable.OnToggleFinished, new Action<bool>(OnTriggerToggleFinished));
			for (int i = 0; i < mTogArray.Length; i++)
			{
				UIEventListener.Get(mTogArray[i].gameObject).onClick = onClick_Tab;
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			UpdatePageNotifier();
			CheckShowTutorSearchBtn();
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(5, OnReferalRemove);
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(6, OnReferalAccept);
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(5, OnReferalRemove);
				SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(6, OnReferalAccept);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void SetTab(int page)
		{
			for (int i = 0; i < mTogArray.Length; i++)
			{
				mTogArray[i].optionCanBeNone = true;
				mTogArray[i].value = i == page;
				mTogArray[i].optionCanBeNone = false;
			}
		}

		private void onClick_Tab(GameObject go)
		{
			int num = int.Parse(go.name);
			switch (num)
			{
			case 5:
				Log.Debug("=============== MyCard ===============");
				break;
			case 1:
				mCardCaseFriend.Case = CommunityCase.Friend;
				mCardCaseFriend.ResourceList = PlayerFriend.friends;
				mCardCaseFriend.UIRefresh();
				Log.Debug("=============== Friend ===============");
				break;
			case 0:
				Log.Debug("=============== Search ===============");
				break;
			case 2:
				mCardCaseApply.Case = CommunityCase.Apply;
				mCardCaseApply.ResourceList = PlayerFriend.applys;
				mCardCaseApply.UIRefresh();
				Log.Debug("=============== Apply ===============");
				break;
			case 3:
				mCardCaseWaiting.Case = CommunityCase.Waiting;
				mCardCaseWaiting.ResourceList = PlayerFriend.waitings;
				mCardCaseWaiting.UIRefresh();
				Log.Debug("=============== Waiting ===============");
				break;
			case 4:
				mCardCaseHelper.Case = CommunityCase.Helper;
				mCardCaseHelper.ResourceList = PlayerFriend.helpers;
				mCardCaseHelper.UIRefresh();
				Log.Debug("=============== Helper ===============");
				break;
			case 6:
				Log.Debug("=============== Referee ===============");
				break;
			default:
				Log.Debug("=============== NONE ===============");
				break;
			}
			ShowArrow(num);
		}

		private void ShowArrow(int page)
		{
			for (int i = 0; i < mArrow.Length; i++)
			{
				mArrow[i].gameObject.SetGoActive(i == page);
			}
		}

		private void OnTriggerToggleFinished(bool success)
		{
			CheckShowTutorSearchBtn();
		}

		private void OnReferalRemove(RefereeEvent e)
		{
			_tutorInfo.GetComponent<UIToggle>().Set(state: false);
			CheckShowTutorSearchBtn();
			_tutorSearchObj.GetComponent<UIToggle>().Set(state: true);
			ShowArrow(7);
		}

		private void OnReferalAccept(RefereeEvent e)
		{
			_tutorSearchObj.GetComponent<UIToggle>().Set(state: false);
			CheckShowTutorSearchBtn();
			_tutorInfo.GetComponent<UIToggle>().Set(state: true);
			ShowArrow(8);
		}
	}
}
