using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.Achievement;
using Game.Player.ChatRoom;
using Game.Player.Friend;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIAchievementShare : MonoBehaviour
	{
		private const int SHARE_FRIEND_LIST_COUNT = 4;

		[SerializeField]
		private GameObject _shareAllBtn;

		[SerializeField]
		private GameObject _shareFriendBtn;

		[SerializeField]
		private GameObject _mask;

		[SerializeField]
		private GameObject _closeBtn;

		[SerializeField]
		private UIAchievementShareFriendList _uiAchievementShareFriendList;

		private Achievement _shareAchv;

		private void Awake()
		{
			UIEventListener.Get(_shareAllBtn).onClick = ShareToAll;
			UIEventListener.Get(_shareFriendBtn).onClick = OpenShareFriendPanel;
			UIEventListener.Get(_mask).onClick = ClosePanel;
			UIEventListener.Get(_closeBtn).onClick = ClosePanel;
		}

		public void OpenPanel(Achievement achv)
		{
			base.gameObject.SetActive(value: true);
			_shareAchv = achv;
			_uiAchievementShareFriendList.ClosePanel();
		}

		public void ClosePanel(GameObject go)
		{
			base.gameObject.SetActive(value: false);
		}

		public void ShareToFried(Friend friendData)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerPrivateMsg(GetShareMsg(), friendData.playername);
			BR.GSceneMgr.ShowConfirmMsg(183, null);
			BR.GPanelMgr.DoReturnFunc();
			PlayerAchievement.CanShareTime = PlayerAchievement.CurrentTime() + PlayerAchievement.SharableTimeLimit;
			ClosePanel(null);
		}

		private void ShareToAll(GameObject go)
		{
			SingletonBase<PlayerChatRoom>.Instance.RequestServerSendPublicMsg(GetShareMsg());
			BR.GSceneMgr.ShowConfirmMsg(183, null);
			BR.GPanelMgr.DoReturnFunc();
			PlayerAchievement.CanShareTime = PlayerAchievement.CurrentTime() + PlayerAchievement.SharableTimeLimit;
			ClosePanel(null);
		}

		private void OpenShareFriendPanel(GameObject go)
		{
			List<Friend> friends = PlayerFriend.friends;
			_uiAchievementShareFriendList.ShowListData(friends.Count, 4, this);
		}

		private string GetShareMsg()
		{
			return string.Format(CommonUtil.GetText(182), _shareAchv.Name);
		}
	}
}
