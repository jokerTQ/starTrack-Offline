using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using Game.Player.Challenge;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeRanking : MonoBehaviour
	{
		[SerializeField]
		private UILabel mTitle;

		[SerializeField]
		private UIButton mBtnTop;

		[SerializeField]
		private UIButton mBtnFriend;

		[SerializeField]
		private UIButton mBtnGuild;

		[SerializeField]
		private UIButton mBtnGuildMember;

		[SerializeField]
		private UIChallengeTopRank mRankTop;

		[SerializeField]
		private UIChallengeFriendRank mRankFriend;

		[SerializeField]
		private UIChallengeGuildRank mRankGuild;

		[SerializeField]
		private UIChallengeGuildMember mGuildMember;

		public RankingMode NowMode { get; private set; }

		private void Awake()
		{
			UIEventListener.Get(mBtnTop.gameObject).onClick = onClick_RankTop;
			UIEventListener.Get(mBtnFriend.gameObject).onClick = onClick_RankFriend;
			UIEventListener.Get(mBtnGuild.gameObject).onClick = onClick_RankGuild;
			UIEventListener.Get(mBtnGuildMember.gameObject).onClick = onClick_RankGuildMember;
		}

		public void Init()
		{
			if (SingletonBase<PlayerGuild>.Instance.MyGuild == null)
			{
				mBtnGuild.isEnabled = false;
				mBtnGuildMember.isEnabled = false;
			}
			else
			{
				mBtnGuild.isEnabled = true;
				mBtnGuildMember.isEnabled = true;
			}
			Refresh_RankTop();
			Refresh_RankFriend();
		}

		public void ShowRanking()
		{
			UIToggle component = mBtnTop.gameObject.GetComponent<UIToggle>();
			if (!(component == null))
			{
				component.Set(state: true);
				NowMode = RankingMode.RANKING_TOP;
				Refresh_RankTop();
				mRankTop.Reposition();
			}
		}

		public void Refresh_RankTop()
		{
			mRankTop.RankingList = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rankingTop.Values.ToList();
			mRankTop.Refresh();
		}

		public void Refresh_RankFriend()
		{
			mRankFriend.RankingList = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rankingFriend.Values.ToList();
			mRankFriend.DelNilScore();
			mRankFriend.Refresh();
		}

		public void Refresh_RankGuild()
		{
			mRankGuild.RankingList = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.rankingGuild.Values.ToList();
			mRankGuild.Refresh();
		}

		public void Refresh_RankGuildMember()
		{
			if (SingletonBase<PlayerGuild>.Instance.MyGuild == null || SingletonBase<PlayerGuild>.Instance.MyGuild.Members == null)
			{
				return;
			}
			ChallengeRanking challengeRanking = null;
			List<ChallengeRanking> list = new List<ChallengeRanking>();
			using (Dictionary<string, GuildMember>.Enumerator enumerator = SingletonBase<PlayerGuild>.Instance.MyGuild.Members.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					challengeRanking = new ChallengeRanking();
					challengeRanking.uid = enumerator.Current.Key;
					challengeRanking.playername = enumerator.Current.Value.Name;
					challengeRanking.rank = 0;
					challengeRanking.hs = enumerator.Current.Value.ChallengePoint;
					challengeRanking.pid = enumerator.Current.Value.PID;
					challengeRanking.ptype = (int)enumerator.Current.Value.PType;
					challengeRanking.lv = (int)enumerator.Current.Value.ALV;
					challengeRanking.team = enumerator.Current.Value.team;
					list.Add(challengeRanking);
				}
			}
			mGuildMember.RankingList = list;
			mGuildMember.Refresh();
			mGuildMember.Reposition();
			mGuildMember.SetDragChange();
		}

		private void onClick_RankTop(GameObject go)
		{
			NowMode = RankingMode.RANKING_TOP;
			Refresh_RankTop();
			mRankTop.Reposition();
		}

		private void onClick_RankFriend(GameObject go)
		{
			NowMode = RankingMode.RANKING_FRIEND;
			Refresh_RankFriend();
			mRankFriend.Reposition();
			mRankFriend.SetDragChange();
		}

		private void onClick_RankGuild(GameObject go)
		{
			NowMode = RankingMode.RANKING_GUILD;
			Refresh_RankGuild();
			mRankGuild.Reposition();
			mRankGuild.SetDragChange();
		}

		private void onClick_RankGuildMember(GameObject go)
		{
			NowMode = RankingMode.RANKING_GUILD_MEMBER;
			if (mGuildMember.RankingList == null)
			{
				mGuildMember.RankingList = new List<ChallengeRanking>();
			}
			mGuildMember.RankingList.Clear();
			mGuildMember.Refresh();
			SingletonBase<PlayerGuild>.Instance.RequestMemberList();
			SingletonBase<PlayerChallenge>.Instance.RequestServerChallengeDataSync();
		}
	}
}
