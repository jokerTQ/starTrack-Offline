using System;
using Game.Common;
using Game.Player.Challenge;
using Game.Player.Friend;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	[Serializable]
	public class UIChallengeFriendRank : UIChallengeRankBase
	{
		[SerializeField]
		public UICustomGrid mGrid;

		[SerializeField]
		public UICustomScrollView mScrollView;

		public void SetDragChange()
		{
			mGrid.onDragChangeItem = onGridDragChange;
		}

		public void DelNilScore()
		{
			for (int i = 0; i < base.RankingList.Count; i++)
			{
				if (base.RankingList[i].hs == 0)
				{
					base.RankingList.RemoveAt(i);
					i--;
				}
			}
		}

		public void Reposition()
		{
			mScrollView.movement = UICustomScrollView.Movement.Vertical;
			mScrollView.RealItemNum = base.RankingList.Count;
			mScrollView.ResetPosition();
			mGrid.Reposition();
			for (int i = 0; i < mRankItems.Length; i++)
			{
				UIButton component = mRankItems[i].GetComponent<UIButton>();
				if ((bool)component)
				{
					component.enabled = true;
				}
			}
		}

		private bool onGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (base.RankingList == null)
			{
				return false;
			}
			if (idx < 0 || idx >= base.RankingList.Count)
			{
				return false;
			}
			UIChallengeRankItem component = scrollViewItem.gameObject.GetComponent<UIChallengeRankItem>();
			return settingItem(base.RankingList[idx], component);
		}

		protected override bool settingItem(ChallengeRanking _rank, UIChallengeRankItem _item)
		{
			if (_rank == null)
			{
				return false;
			}
			if (!PlayerFriend.friends_mapping.ContainsKey(_rank.uid))
			{
				return false;
			}
			Friend friend = PlayerFriend.friends_mapping[_rank.uid];
			string psnID = CommonUtil.PName(friend.otype, friend.oid);
			_item.Team = _rank.team;
			_item.Lv = friend.alv;
			_item.SetInfo(_rank.rank, _rank.hs.ToString(), friend.playername, psnID);
			_item.gameObject.SetGoActive(bActive: true);
			return true;
		}
	}
}
