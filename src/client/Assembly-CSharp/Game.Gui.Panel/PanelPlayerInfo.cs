using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.PlayerInfo;
using Game.Player.Arena;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelPlayerInfo : PanelBase
	{
		public enum Friendship
		{
			Stranger,
			BeAsked,
			WaitingReply,
			Friend
		}

		public delegate void EventHandler();

		private const int MAX_BLOCK_NUM = 30;

		private const int APPLY = 200001620;

		private const int ACCEPT = 200001622;

		private const int CANCEL = 200001623;

		private const int REJECTED = 200001624;

		private const int DELETE = 200001625;

		private Friend _player;

		private Friendship _friendship;

		private EventHandler cardItemEvent;

		private ArenaPlayerInfo _arenaPlayerInfo;

		[SerializeField]
		private UISprite _playerIcon;

		[SerializeField]
		private UILabel _palyerName;

		[SerializeField]
		private UILabel _palyerLv;

		[SerializeField]
		private UILabel _addLabel;

		[SerializeField]
		private UILabel _removeLabel;

		[SerializeField]
		private GameObject _whisperButton;

		[SerializeField]
		private GameObject _addFriendButton;

		[SerializeField]
		private GameObject _playerInfoButton;

		[SerializeField]
		private GameObject _inviteGuildButton;

		[SerializeField]
		private GameObject _addBlackListButton;

		[SerializeField]
		private GameObject _removeFriendButton;

		[SerializeField]
		private UIPlayerInfoB _uIPlayerInfoB;

		[SerializeField]
		private GameObject _closeButton;

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_closeButton).onClick = OnCloseClick;
			UIEventListener.Get(_whisperButton).onClick = OnWhisperClick;
			UIEventListener.Get(_addFriendButton).onClick = OnAddFriendClick;
			UIEventListener.Get(_playerInfoButton).onClick = OnPlayerInfoClick;
			UIEventListener.Get(_inviteGuildButton).onClick = OnInviteGuildClick;
			UIEventListener.Get(_addBlackListButton).onClick = OnAddBlackListClick;
			UIEventListener.Get(_removeFriendButton).onClick = OnRemoveFriendClick;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_uIPlayerInfoB.ClosePanel();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowPlayerBaseInfo(Friend friendData)
		{
			_player = friendData;
			_palyerName.text = _player.playername;
			_palyerLv.text = _player.alv.ToString();
			if (SingletonBase<PlayerFriend>.Instance.IsFriend(_player))
			{
				_friendship = Friendship.Friend;
			}
			else if (SingletonBase<PlayerFriend>.Instance.IsWait(_player))
			{
				_friendship = Friendship.WaitingReply;
			}
			else if (SingletonBase<PlayerFriend>.Instance.IsApply(_player))
			{
				_friendship = Friendship.BeAsked;
			}
			else
			{
				_friendship = Friendship.Stranger;
			}
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(friendData.icon, _playerIcon);
			RefreshButton();
		}

		public void SetRemoveCallBack(EventHandler action)
		{
			cardItemEvent = action;
		}

		private void RefreshButton()
		{
			switch (_friendship)
			{
			case Friendship.Friend:
				_addFriendButton.GetComponent<UIButton>().isEnabled = false;
				_addLabel.text = CommonUtil.GetText(200001620);
				_removeFriendButton.GetComponent<UIButton>().isEnabled = true;
				_removeLabel.text = CommonUtil.GetText(200001625);
				break;
			case Friendship.WaitingReply:
				_addFriendButton.GetComponent<UIButton>().isEnabled = false;
				_addLabel.text = CommonUtil.GetText(200001620);
				_removeFriendButton.GetComponent<UIButton>().isEnabled = true;
				_removeLabel.text = CommonUtil.GetText(200001623);
				break;
			case Friendship.BeAsked:
				_addFriendButton.GetComponent<UIButton>().isEnabled = true;
				_addLabel.text = CommonUtil.GetText(200001622);
				_removeFriendButton.GetComponent<UIButton>().isEnabled = true;
				_removeLabel.text = CommonUtil.GetText(200001624);
				break;
			case Friendship.Stranger:
				_addFriendButton.GetComponent<UIButton>().isEnabled = true;
				_addLabel.text = CommonUtil.GetText(200001620);
				_removeFriendButton.GetComponent<UIButton>().isEnabled = false;
				_removeLabel.text = CommonUtil.GetText(200001623);
				break;
			}
			if (SingletonBase<PlayerFriend>.Instance.IsBlackList(_player))
			{
				_addBlackListButton.GetComponent<UIButton>().isEnabled = false;
			}
			else
			{
				_addBlackListButton.GetComponent<UIButton>().isEnabled = true;
			}
			if (SingletonBase<PlayerGuild>.Instance.HaveGuild() && _player.guild_name == string.Empty)
			{
				_inviteGuildButton.GetComponent<UIButton>().isEnabled = true;
			}
			else
			{
				_inviteGuildButton.GetComponent<UIButton>().isEnabled = false;
			}
		}

		public void SetArenaPlayerInfo(ArenaPlayerInfo arenaPlayerInfo)
		{
			_arenaPlayerInfo = arenaPlayerInfo;
		}

		private void OnCloseClick(GameObject go)
		{
			cardItemEvent = null;
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_playerInfo");
		}

		private void OnWhisperClick(GameObject go)
		{
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			panel.ChatRoomType = PanelChat.ShowType.Main;
			panel.uiChatroom.SetWhisper(_player.playername);
			PanelJournal panel2 = BR.GCorePanelMgr.GetPanel<PanelJournal>("panel_bracer_journal");
			if (panel2 != null && panel2.IsActive)
			{
				BR.GPanelMgr.DoReturnFunc();
			}
			BR.GCorePanelMgr.ClosePanel("panel_playerInfo");
		}

		private void OnAddFriendClick(GameObject go)
		{
			if (_friendship == Friendship.BeAsked)
			{
				if (PlayerFriend.friends.Count >= 50)
				{
					BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				if (_player.friendnum >= 50)
				{
					BR.GSceneMgr.ShowConfirmMsg(136, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				SingletonBase<PlayerFriend>.Instance.RequestServerAcceptfriends(_player.uid);
			}
			else if (_friendship == Friendship.Stranger)
			{
				if (PlayerFriend.friends.Count >= 50)
				{
					BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				if (_player.friendnum >= 50)
				{
					BR.GSceneMgr.ShowConfirmMsg(136, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					return;
				}
				SingletonBase<PlayerFriend>.Instance.RequestServerQueryfriendsByName(_player.playername);
			}
			BR.GCorePanelMgr.ClosePanel("panel_playerInfo");
			if (cardItemEvent != null)
			{
				cardItemEvent();
				cardItemEvent = null;
			}
		}

		private void OnRemoveFriendClick(GameObject go)
		{
			if (_friendship == Friendship.Friend)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerRemovefriends(_player.uid);
			}
			else if (_friendship == Friendship.WaitingReply)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerCancelApplyfriends(_player.uid);
			}
			else if (_friendship == Friendship.BeAsked)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerRejectfriends(_player.uid);
			}
			BR.GCorePanelMgr.ClosePanel("panel_playerInfo");
			if (cardItemEvent != null)
			{
				cardItemEvent();
				cardItemEvent = null;
			}
		}

		private void OnPlayerInfoClick(GameObject go)
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerQueryPlayer(_player.uid);
			_uIPlayerInfoB.OpenPanel(_player, _arenaPlayerInfo);
		}

		private void OnInviteGuildClick(GameObject go)
		{
			if (SingletonBase<PlayerGuild>.Instance.HaveGuild() && _player.guild_name == string.Empty)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerInviteGuildAsk(_player.uid);
				BR.GCorePanelMgr.ClosePanel("panel_playerInfo");
			}
		}

		private void OnAddBlackListClick(GameObject go)
		{
			int num = CheckBlock(_player);
			if (num == 0)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerSetBlock(_player.playername);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			BR.GCorePanelMgr.ClosePanel("panel_playerInfo");
		}

		private int CheckBlock(Friend player)
		{
			if (SingletonBase<PlayerGeneral>.Instance.Name == player.playername)
			{
				return 7301;
			}
			if (PlayerFriend.block_list.Count >= 30)
			{
				return 7302;
			}
			if (SingletonBase<PlayerFriend>.Instance.IsBlackList(_player))
			{
				return 7308;
			}
			return 0;
		}
	}
}
