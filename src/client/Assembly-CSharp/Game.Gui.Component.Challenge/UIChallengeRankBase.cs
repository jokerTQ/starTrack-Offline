using System.Collections.Generic;
using Game.Common;
using Game.Player.Challenge;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeRankBase
	{
		[SerializeField]
		private UITeamInfo mTeamInfo;

		public UIChallengeRankItem[] mRankItems;

		private List<List<RoleData>> _team;

		private List<ChallengeRanking> rankingList;

		public List<ChallengeRanking> RankingList
		{
			get
			{
				return rankingList;
			}
			set
			{
				rankingList = value;
				rankingList.Sort(sortByRank);
			}
		}

		public virtual void Refresh()
		{
			int num = 0;
			int num2 = 0;
			reset();
			while (num2 < mRankItems.Length && num < rankingList.Count)
			{
				if (UIEventListener.Get(mRankItems[num2].gameObject).onClick == null)
				{
					UIEventListener.Get(mRankItems[num2].gameObject).onClick = OnClick;
				}
				if (settingItem(rankingList[num], mRankItems[num2]))
				{
					num2++;
				}
				num++;
			}
		}

		protected virtual bool settingItem(ChallengeRanking _rank, UIChallengeRankItem _item)
		{
			if (_rank == null)
			{
				return false;
			}
			string psnID = CommonUtil.PName(_rank.ptype, _rank.pid);
			_item.Team = _rank.team;
			_item.Lv = _rank.lv;
			_item.SetInfo(_rank.rank, _rank.hs.ToString(), _rank.playername, psnID);
			_item.gameObject.SetGoActive(bActive: true);
			return true;
		}

		private int sortByRank(ChallengeRanking rank1, ChallengeRanking rank2)
		{
			int num = 0;
			if (rank1 == null && rank2 == null)
			{
				return 0;
			}
			if (rank1 == null)
			{
				return -1;
			}
			if (rank2 == null)
			{
				return 1;
			}
			if ((num = rank1.rank.CompareTo(rank2.rank)) != 0)
			{
				return num;
			}
			return rank2.hs.CompareTo(rank1.hs);
		}

		private void reset()
		{
			for (int i = 0; i < mRankItems.Length; i++)
			{
				mRankItems[i].gameObject.SetGoActive(bActive: false);
			}
			mTeamInfo.gameObject.SetGoActive(bActive: false);
		}

		private void OnClick(GameObject obj)
		{
			UIChallengeRankItem component = obj.GetComponent<UIChallengeRankItem>();
			if (mTeamInfo != null)
			{
				mTeamInfo.Show(component.Team, component.Lv);
			}
		}
	}
}
