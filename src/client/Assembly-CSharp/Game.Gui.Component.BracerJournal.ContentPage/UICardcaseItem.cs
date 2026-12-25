using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UICardcaseItem : MonoBehaviour
	{
		public delegate void ItemOnClick(UICustomScrollViewItem item);

		[SerializeField]
		private UILabel mPlayerName;

		[SerializeField]
		private UILabel mTeamName;

		[SerializeField]
		private UILabel mPName;

		[SerializeField]
		private UILabel mPlayerLevel;

		[SerializeField]
		private UILabel mTimestemp;

		[SerializeField]
		private UILabel mAttrBonus;

		[SerializeField]
		private UISprite mPlayerIcon;

		[SerializeField]
		private UIButton _cardBtn;

		[SerializeField]
		private UIButton _acceptBtn;

		[SerializeField]
		private UIButton _rejectBtn;

		[SerializeField]
		private UIButton _cancelBtn;

		private int _friendNum;

		private string _UID;

		private Friend _player;

		public ItemOnClick SendRequest;

		private void Awake()
		{
			EventDelegate.Add(_cardBtn.onClick, OnPlayerInfoClick);
		}

		public void SetCardInfo(Friend player, string uid, string name, string team, RoleData helper, string rank, string teamScore, string timestemp, string customStr, int friendnum, CommunityCase cCase, string pName, string attrBonus)
		{
			_player = player;
			_UID = uid;
			_friendNum = friendnum;
			mPlayerName.text = name;
			mTeamName.text = " - " + team;
			mPlayerLevel.text = rank;
			mTimestemp.text = string.Format(customStr, getLastTime(timestemp));
			mAttrBonus.text = attrBonus;
			if (mPlayerIcon == null)
			{
				Log.Error("null icon , {0}/{1}/{2}", base.transform.parent.parent.name, base.transform.parent.name, base.transform.name);
				return;
			}
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(player.icon, mPlayerIcon);
			mPName.text = pName;
			switch (cCase)
			{
			case CommunityCase.Apply:
				_acceptBtn.gameObject.SetGoActive(bActive: true);
				EventDelegate.Add(_acceptBtn.onClick, OnSendAcceptFriendClick);
				_rejectBtn.gameObject.SetGoActive(bActive: true);
				EventDelegate.Add(_rejectBtn.onClick, OnSendRejectFriendClick);
				break;
			case CommunityCase.Waiting:
				_cancelBtn.gameObject.SetGoActive(bActive: true);
				EventDelegate.Add(_cancelBtn.onClick, OnSendCancelApplyFriendClick);
				break;
			}
		}

		public void OnSendBreakClick()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerRemovefriends(_UID);
			killSelf();
		}

		public void OnSendAcceptFriendClick()
		{
			if (PlayerFriend.friends.Count >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (_friendNum >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(136, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			SingletonBase<PlayerFriend>.Instance.RequestServerAcceptfriends(_UID);
			killSelf();
		}

		public void OnSendRejectFriendClick()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerRejectfriends(_UID);
			killSelf();
		}

		public void OnSendCancelApplyFriendClick()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerCancelApplyfriends(_UID);
			killSelf();
		}

		public void OnSendApplyClick()
		{
			if (PlayerFriend.friends.Count >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (_friendNum >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(136, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			SingletonBase<PlayerFriend>.Instance.RequestServerApplyfriends(_UID);
			killSelf();
		}

		public void OnPlayerInfoClick()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerQueryPlayer(_player.uid);
			BR.GCorePanelMgr.LaunchPanel("panel_playerInfo", PanelAnchor.Center, CbPanelLoaded, PanelControlOption.ActivePanel);
		}

		private void CbPanelLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelPlayerInfo panelPlayerInfo = resObj as PanelPlayerInfo;
			panelPlayerInfo.SetRemoveCallBack(killSelf);
		}

		private void killSelf()
		{
			if (SendRequest != null)
			{
				SendRequest(base.gameObject.GetComponent<UICustomScrollViewItem>());
			}
		}

		private string getLastTime(string lasttime)
		{
			long num = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds - long.Parse(lasttime)) / 3600;
			if (num > 0)
			{
				return num.ToString();
			}
			return "1";
		}
	}
}
