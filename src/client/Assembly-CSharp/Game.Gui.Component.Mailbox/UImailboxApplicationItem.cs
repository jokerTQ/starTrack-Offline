using System;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UImailboxApplicationItem : MonoBehaviour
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
		private UIButton mBtnRetract;

		[NonSerialized]
		private RarityComponent mRarity;

		public ItemOnClick SendResponse;

		private string mUID;

		public void SetInfo(string uid, string name, string team, string rank, string timeStamp, RoleData helper)
		{
			mUID = uid;
			mName.text = name;
			mTeam.text = " - " + team;
			mRank.text = rank;
			mLevel.text = helper.level.ToString();
			mStrength.text = helper.GetRoleScore().ToString();
			mTimestamp.text = timeStamp;
			if (mRarity == null)
			{
				mRarity = base.gameObject.GetComponent<RarityComponent>();
			}
			mRarity.SetRarity(helper);
			AtlasUtil.LoadAtlas(helper.Portrait110, mIcon);
		}

		public void OnClick_Retract()
		{
			SingletonBase<PlayerFriend>.Instance.RequestServerCancelApplyfriends(mUID);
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
			EventDelegate.Add(mBtnRetract.onClick, OnClick_Retract);
		}
	}
}
