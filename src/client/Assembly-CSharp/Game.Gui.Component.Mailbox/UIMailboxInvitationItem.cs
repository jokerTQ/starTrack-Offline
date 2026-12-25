using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailboxInvitationItem : MonoBehaviour
	{
		public delegate void ItemOnClick(UICustomScrollViewItem item);

		[SerializeField]
		private UISprite mIcon;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mTeam;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mLevel;

		[SerializeField]
		private UILabel mStrength;

		[SerializeField]
		private UILabel mTimestamp;

		[SerializeField]
		private UIButton mBtnAccept;

		[SerializeField]
		private UIButton mBtnDecline;

		[NonSerialized]
		private RarityComponent mRarity;

		public ItemOnClick SendResponse;

		private int mFriendNum;

		private string mUID;

		public void SetInfo(string uid, string name, string team, string rank, string timeStamp, int friendnum, RoleData helper)
		{
			mUID = uid;
			mFriendNum = friendnum;
			mName.text = name;
			mTeam.text = " - " + team;
			mRank.text = rank;
			mLevel.text = helper.level.ToString();
			mStrength.text = helper.GetRoleScore().ToString();
			mTimestamp.text = timeStamp;
			AtlasUtil.LoadAtlas(helper.Portrait110, mIcon);
			if (mRarity == null)
			{
				mRarity = base.gameObject.GetComponent<RarityComponent>();
			}
			mRarity.SetRarity(helper);
		}

		public void OnClick_Accept()
		{
			if (PlayerFriend.friends.Count >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(135, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (mFriendNum >= 50)
			{
				BR.GSceneMgr.ShowConfirmMsg(136, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			SingletonBase<PlayerFriend>.Instance.RequestServerAcceptfriends(mUID);
			killSelf();
		}

		public void OnClick_Decline()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerRejectfriends(mUID);
			killSelf();
		}

		private void killSelf()
		{
			if (SendResponse != null)
			{
				SendResponse(base.gameObject.GetComponent<UICustomScrollViewItem>());
			}
		}

		private void Awake()
		{
			mRarity = base.gameObject.GetComponent<RarityComponent>();
			EventDelegate.Add(mBtnAccept.onClick, OnClick_Accept);
			EventDelegate.Add(mBtnDecline.onClick, OnClick_Decline);
		}
	}
}
