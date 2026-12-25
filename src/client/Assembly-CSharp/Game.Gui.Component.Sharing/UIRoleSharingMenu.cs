using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.ChatRoom;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Sharing
{
	public class UIRoleSharingMenu : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _ptOpenShareToMenu;

		[SerializeField]
		private UIPlayTween _ptOpenFriendList;

		[SerializeField]
		private UIButton _btnShare;

		[SerializeField]
		private UIButton _btnShareToAll;

		[SerializeField]
		private UIButton _btnOpenFriendList;

		[SerializeField]
		private UIButton _btnShareToFriend;

		[SerializeField]
		private UIButton _btnCloseFriendList;

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private List<UIRoleSharingFriendItem> _friendItemList;

		private bool _friendSyncing;

		private Friend _selectingFriend;

		private RoleSharingType _sharingType;

		public RoleData Role { get; set; }

		public RoleSharingType SharingType
		{
			get
			{
				return _sharingType;
			}
			set
			{
				_sharingType = value;
			}
		}

		private void Awake()
		{
			UIEventListener.Get(_btnShare.gameObject).onClick = ButtonShareOnClick;
			UIEventListener.Get(_btnShareToAll.gameObject).onClick = ButtonShareToAllOnClick;
			UIEventListener.Get(_btnOpenFriendList.gameObject).onClick = ButtonOpenFriendListOnClick;
			UIEventListener.Get(_btnShareToFriend.gameObject).onClick = ButtonShareToFriendOnClick;
			UIEventListener.Get(_btnCloseFriendList.gameObject).onClick = ButtonCloseFriendListOnClick;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerFriend>.Instance.Event.AddNotExistListener(1, OnFriendSynced);
			_friendSyncing = false;
			_selectingFriend = null;
			UpdateShareToFriendButton();
			InvokeRepeating("ShareButtonSwitcher", 0f, 1f);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (IsInvoking("ShareButtonSwitcher"))
				{
					CancelInvoke("ShareButtonSwitcher");
				}
				SingletonBase<PlayerFriend>.Instance.Event.RemoveExistListener(1, OnFriendSynced);
			}
		}

		private void OnDestroy()
		{
			_selectingFriend = null;
			Role = null;
		}

		private void CloseShareToMenu()
		{
			_ptOpenShareToMenu.Play(forward: false);
		}

		private void CloseFriendList()
		{
			_ptOpenFriendList.Play(forward: false);
		}

		private void ButtonShareOnClick(GameObject go)
		{
			if (Role.level > 0)
			{
				_ptOpenShareToMenu.Play(forward: true);
				BR.GPanelMgr.PushReturnEvent(CloseShareToMenu);
			}
		}

		private void ButtonShareToAllOnClick(GameObject go)
		{
			string roleShareInfoJson = SingletonBase<PlayerRole>.Instance.GetRoleShareInfoJson(Role);
			string showMsg = GetShowMsg();
			string specialMsg = SpecialMessageDefine.GetSpecialMsg(ChatMsgType.shareRole, roleShareInfoJson, showMsg);
			SingletonBase<PlayerChatRoom>.Instance.RequestServerSendPublicMsg(specialMsg);
			BR.GSceneMgr.ShowConfirmMsg(183, null);
			BR.GPanelMgr.RemoveReturnEvent(null);
			PlayerRole.CanShareTime = PlayerRole.CurrentTime() + PlayerRole.SharableTimeLimit;
			CloseShareToMenu();
		}

		private void ButtonOpenFriendListOnClick(GameObject go)
		{
			SyncFriendList();
		}

		private void ButtonShareToFriendOnClick(GameObject go)
		{
			if (_selectingFriend == null)
			{
				Log.Warn("you have to choose a friend before sending message!");
				return;
			}
			string roleShareInfoJson = SingletonBase<PlayerRole>.Instance.GetRoleShareInfoJson(Role);
			string showMsg = GetShowMsg();
			string specialMsg = SpecialMessageDefine.GetSpecialMsg(ChatMsgType.shareRole, roleShareInfoJson, showMsg);
			SingletonBase<PlayerChatRoom>.Instance.RequestServerPrivateMsg(specialMsg, _selectingFriend.playername);
			BR.GSceneMgr.ShowConfirmMsg(183, null);
			BR.GPanelMgr.RemoveReturnEvent(null);
			PlayerRole.CanShareTime = PlayerRole.CurrentTime() + PlayerRole.SharableTimeLimit;
			CloseFriendList();
		}

		private void ButtonCloseFriendListOnClick(GameObject go)
		{
			BR.GPanelMgr.RemoveReturnEvent(null);
			CloseFriendList();
		}

		private void ShareButtonSwitcher()
		{
			_btnShare.gameObject.SetGoActive(SingletonBase<PlayerRole>.Instance.CheckShareCoolTime());
		}

		private void SyncFriendList()
		{
			if (!_friendSyncing)
			{
				_friendSyncing = true;
				BR.GPanelMgr.RegPureNeedShow("RoleSharing");
				SingletonBase<PlayerFriend>.Instance.RequestServerfriends();
			}
		}

		private void OnFriendSynced(FriendEvent evt)
		{
			if (_friendSyncing)
			{
				BR.GPanelMgr.UnRegPureNeedShow("RoleSharing");
				_friendSyncing = false;
				BR.GPanelMgr.RemoveReturnEvent(null);
				CloseShareToMenu();
				_ptOpenFriendList.Play(forward: true);
				UpdateFriendList();
				BR.GPanelMgr.PushReturnEvent(CloseFriendList);
			}
		}

		private void FriendItemOnClickAction(Friend friendData)
		{
			_selectingFriend = friendData;
			UpdateFriendButtonHighlight();
			UpdateShareToFriendButton();
		}

		private void UpdateFriendList()
		{
			List<Friend> friends = PlayerFriend.friends;
			for (int i = 0; i < _friendItemList.Count; i++)
			{
				if (i >= friends.Count)
				{
					_friendItemList[i].gameObject.SetGoActive(bActive: false);
					continue;
				}
				_friendItemList[i].gameObject.SetGoActive(bActive: true);
				_friendItemList[i].SetFriendInfo(friends[i]);
				_friendItemList[i].ConfirmAction = FriendItemOnClickAction;
			}
			UpdateFriendButtonHighlight();
			_grid.repositionNow = true;
			_grid.onDragChangeItem = OnFriendGridDragChange;
		}

		private bool OnFriendGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= PlayerFriend.friends.Count)
			{
				return false;
			}
			UIRoleSharingFriendItem component = scrollViewItem.GetComponent<UIRoleSharingFriendItem>();
			component.SetFriendInfo(PlayerFriend.friends[idx]);
			component.ConfirmAction = FriendItemOnClickAction;
			return true;
		}

		private void UpdateFriendButtonHighlight()
		{
			for (int i = 0; i < _friendItemList.Count; i++)
			{
				if (_friendItemList[i].Friend != null)
				{
					_friendItemList[i].SetSelected(_selectingFriend != null && _friendItemList[i].Friend == _selectingFriend);
				}
			}
		}

		private void UpdateShareToFriendButton()
		{
			_btnShareToFriend.isEnabled = _selectingFriend != null;
		}

		private string GetShowMsg()
		{
			int textId = 180;
			if (_sharingType == RoleSharingType.Gacha)
			{
				textId = 179;
			}
			return string.Format(CommonUtil.GetText(textId), SingletonBase<PlayerGeneral>.Instance.Name, Role.Name);
		}
	}
}
