using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UIDungeonCompleteFriend : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _playGoIn;

		[SerializeField]
		private UIPlayTween _playLeave;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mPSNID;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mLevel;

		[SerializeField]
		private UILabel mFPoint;

		[SerializeField]
		private UILabel mStrength;

		[SerializeField]
		private UISprite mFace;

		[SerializeField]
		private UIButton mBtnInvite;

		[SerializeField]
		private UIButton mBtnDismiss;

		[SerializeField]
		private RarityComponent mRarity;

		private bool _uesEnd;

		private string mPlayerID = string.Empty;

		private Friend mPlayerData;

		public bool DungeonCompleteEnd => _uesEnd;

		public void PlayGoIn()
		{
			_playGoIn.gameObject.SetActive(value: true);
			_playGoIn.Play(forward: true);
		}

		public void PlayLeave()
		{
			EventDelegate.Add(_playLeave.onFinished, TriggerUesEnd, oneShot: true);
			_playLeave.Play(forward: true);
		}

		public void TriggerUesEnd()
		{
			_uesEnd = true;
			base.gameObject.SetActive(value: false);
		}

		public void InitFriend()
		{
			mPlayerData = PlayerFriend.currentHelper;
			mPlayerID = mPlayerData.uid;
			_uesEnd = false;
			mName.text = mPlayerData.playername;
			mPSNID.text = CommonUtil.PName(mPlayerData.otype, mPlayerData.oid);
			mLevel.text = mPlayerData.helper.level.ToString();
			mRank.text = mPlayerData.alv.ToString();
			mFPoint.text = SingletonBase<PlayerFriend>.Instance.CalFriendshipPoint(mPlayerData).ToString();
			mStrength.text = mPlayerData.rbp.ToString();
			mRarity.SetRarity(mPlayerData.helper);
			AtlasUtil.LoadAtlas(mPlayerData.helper.Portrait110, mFace);
		}

		private void onClick_Invite()
		{
			if (PlayerFriend.currentHelper.friendnum < 50)
			{
				SingletonBase<PlayerFriend>.Instance.RequestServerApplyfriends(mPlayerID);
				PlayLeave();
			}
			else
			{
				PlayLeave();
			}
		}

		private void onClick_Dismiss()
		{
			PlayLeave();
		}

		private void Awake()
		{
			EventDelegate.Add(mBtnInvite.onClick, onClick_Invite);
			EventDelegate.Add(mBtnDismiss.onClick, onClick_Dismiss);
		}
	}
}
