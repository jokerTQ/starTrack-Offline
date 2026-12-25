using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.ChatRoom;
using Game.Player.Friend;
using Game.Player.General;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramMemberInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mTeamName;

		[SerializeField]
		private UILabel mPSNId;

		[SerializeField]
		private UILabel mComment;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mLV;

		[SerializeField]
		private UILabel mForce;

		[SerializeField]
		private UISprite mIcon;

		[SerializeField]
		private UIButton mBtnFriend;

		[SerializeField]
		private RarityComponent mRarity;

		private string mID;

		public void SetInfo(RoomMember member)
		{
			mID = member.UID;
			mName.text = member.Name;
			mTeamName.text = member.TeamName;
			mPSNId.text = CommonUtil.PName((int)member.ptype, member.pid);
			mComment.text = member.Context;
			mRank.text = member.ALV.ToString();
			RoleData helper = member.Helper;
			if (helper != null)
			{
				mLV.text = helper.level.ToString();
				mForce.text = helper.GetRoleScore().ToString();
				AtlasUtil.LoadAtlas(helper.Portrait110, mIcon);
				mRarity.SetRarity(helper);
			}
			else
			{
				Log.Warn("player {0} has no helper !!!", member.Name);
			}
			chkIsFriend();
		}

		private void chkIsFriend()
		{
			if (PlayerFriend.friends_log.ContainsKey(mID))
			{
				mBtnFriend.gameObject.SetGoActive(bActive: false);
			}
			else if (SingletonBase<PlayerGeneral>.Instance.Uid == mID)
			{
				mBtnFriend.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				mBtnFriend.gameObject.SetGoActive(bActive: true);
			}
		}

		private void onClick_MakeFriend()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerApplyfriends(mID);
		}

		private void Awake()
		{
			EventDelegate.Add(mBtnFriend.onClick, onClick_MakeFriend);
		}
	}
}
