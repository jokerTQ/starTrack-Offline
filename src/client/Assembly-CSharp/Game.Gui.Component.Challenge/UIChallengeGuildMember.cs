using System;
using Game.Common;
using Game.Core.Common;
using Game.Player.Challenge;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	[Serializable]
	public class UIChallengeGuildMember : UIChallengeRankBase
	{
		[SerializeField]
		public UICustomGrid mGrid;

		[SerializeField]
		public UICustomScrollView mScrollView;

		public void SetDragChange()
		{
			mGrid.onDragChangeItem = onGridDragChange;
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
			int rank = base.RankingList.IndexOf(_rank);
			int textID = 0;
			string score = string.Empty;
			string psnID = CommonUtil.PName(_rank.ptype, _rank.pid);
			SingletonBase<PlayerChallenge>.Instance.GetChallengeTotalDamageText(_rank.hs, out textID, out score);
			score += CommonUtil.GetText(textID);
			_item.Team = _rank.team;
			_item.Lv = _rank.lv;
			_item.SetInfo(rank, score, _rank.playername, psnID);
			_item.gameObject.SetGoActive(bActive: true);
			return true;
		}
	}
}
