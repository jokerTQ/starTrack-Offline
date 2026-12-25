using System.Collections.Generic;
using Game.Gui.Component.Sharing;
using Game.Gui.UIBasse;
using Game.Player.Friend;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIAchievementShareFriendList : UICustomListBase
	{
		[SerializeField]
		private UIButton _btnShareToFriend;

		private Friend _selectingFriend;

		private UIAchievementShare _uiAchievementShare;

		private void Awake()
		{
			UIEventListener.Get(_btnShareToFriend.gameObject).onClick = ButtonShareToFriendOnClick;
		}

		protected override void OnDestroy()
		{
			_selectingFriend = null;
			_uiAchievementShare = null;
			base.OnDestroy();
		}

		public void ClosePanel()
		{
			base.gameObject.SetActive(value: false);
		}

		public void ShowListData(int realItemNum, int autoCreateCount, UIAchievementShare uiAchievementShare)
		{
			_uiAchievementShare = uiAchievementShare;
			ShowData(realItemNum, autoCreateCount);
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			base.gameObject.SetActive(value: true);
			List<Friend> friends = PlayerFriend.friends;
			UIRoleSharingFriendItem component = scrollViewItem.GetComponent<UIRoleSharingFriendItem>();
			component.SetFriendInfo(friends[idx]);
			component.ConfirmAction = FriendItemOnClickAction;
		}

		private void FriendItemOnClickAction(Friend friendData)
		{
			_selectingFriend = friendData;
			_btnShareToFriend.isEnabled = _selectingFriend != null;
		}

		private void ButtonShareToFriendOnClick(GameObject go)
		{
			if (_selectingFriend == null)
			{
				Log.Warn("you have to choose a friend before sending message!");
			}
			else
			{
				_uiAchievementShare.ShareToFried(_selectingFriend);
			}
		}
	}
}
