using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using Game.Design;
using Game.Player.Challenge;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeReward : MonoBehaviour
	{
		private const int REWARD_SHARE = 0;

		private const int REWARD_GUILD = 1;

		[SerializeField]
		private UIToggle[] m_TogReward;

		[SerializeField]
		private UITable mRewardTable;

		[SerializeField]
		private UIScrollView mScrollView;

		[SerializeField]
		private GameObject mQualifiedPrize;

		[SerializeField]
		private GameObject mConsolationPrize;

		[SerializeField]
		private ProgressiveAward mProgress;

		private int nowRewardDesign;

		private int nowTotalDamage;

		private List<ChallengeRewardBlock> mShareList;

		private List<UIChallengeQualifiedPrize> mQualifiedPrizeList;

		private void Awake()
		{
			for (int i = 0; i < m_TogReward.Length; i++)
			{
				UIEventListener.Get(m_TogReward[i].gameObject).onClick = onClick_RewardBtn;
			}
		}

		public void Init()
		{
			m_TogReward[0].Set(state: true);
			UIButton component = m_TogReward[1].gameObject.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = SingletonBase<PlayerGuild>.Instance.MyGuild != null;
			}
		}

		public void RefreshScore()
		{
			for (int i = 0; i < m_TogReward.Length; i++)
			{
				if (m_TogReward[i].value)
				{
					setShareList(i);
				}
			}
		}

		private void refreshRewardData()
		{
			destroyAllReward();
			setShareReward();
			setFightReward();
			refreshRewardProcess();
			mRewardTable.Reposition();
			mScrollView.Scroll(-0.001f);
			mScrollView.ResetPosition();
		}

		private void setShareReward()
		{
			if (mQualifiedPrizeList == null)
			{
				mQualifiedPrizeList = new List<UIChallengeQualifiedPrize>();
			}
			mQualifiedPrizeList.Clear();
			if (mShareList == null)
			{
				return;
			}
			ChallengeRewardBlock challengeRewardBlock = null;
			UIChallengeQualifiedPrize uIChallengeQualifiedPrize = null;
			int totalDamage = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.totalDamage;
			for (int i = 0; i < mShareList.Count; i++)
			{
				challengeRewardBlock = mShareList[i];
				if (challengeRewardBlock != null)
				{
					uIChallengeQualifiedPrize = addItem(mQualifiedPrize).GetComponent<UIChallengeQualifiedPrize>();
					uIChallengeQualifiedPrize.SetInfo(i, challengeRewardBlock);
					uIChallengeQualifiedPrize.ShowTag(totalDamage >= challengeRewardBlock.LowerLimit);
					mQualifiedPrizeList.Add(uIChallengeQualifiedPrize);
				}
			}
		}

		private void setFightReward()
		{
			if (R_DesignChallengeForm.FightRewards == null || nowRewardDesign == 1)
			{
				return;
			}
			ChallengeRewardItem challengeRewardItem = null;
			UIChallengeRewardItem uIChallengeRewardItem = null;
			List<ChallengeRewardItem> list = R_DesignChallengeForm.FightRewards.ToList();
			for (int i = 0; i < list.Count; i++)
			{
				challengeRewardItem = list[i];
				if (challengeRewardItem != null)
				{
					uIChallengeRewardItem = addItem(mConsolationPrize).GetComponent<UIChallengeRewardItem>();
					uIChallengeRewardItem.SetValue(challengeRewardItem.id, challengeRewardItem.count);
				}
			}
		}

		private GameObject addItem(GameObject go)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(go) as GameObject;
			gameObject.name = $"Reward_{mRewardTable.GetChildList().Count}";
			gameObject.transform.parent = mRewardTable.transform;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetGoActive(bActive: true);
			return gameObject;
		}

		private void destroyAllReward()
		{
			int childCount = mRewardTable.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityEngine.Object.Destroy(mRewardTable.transform.GetChild(i).gameObject);
			}
		}

		private void setShareList(int index)
		{
			nowRewardDesign = index;
			if (index == 0)
			{
				nowTotalDamage = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.totalDamage;
				mShareList = R_DesignChallengeForm.ShareRewardList.ToList();
			}
			else
			{
				nowTotalDamage = SingletonBase<PlayerChallenge>.Instance.IndividualGeneral.guildTotal;
				mShareList = R_DesignChallengeForm.GuildRewards;
			}
			if (mShareList != null)
			{
				mShareList.Sort(ChallengeRewardBlockComparer);
			}
			refreshRewardData();
		}

		private static int ChallengeRewardBlockComparer(ChallengeRewardBlock x, ChallengeRewardBlock y)
		{
			if (x == null && y == null)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			return x.LowerLimit.CompareTo(y.LowerLimit);
		}

		private void refreshRewardProcess()
		{
			mProgress.RefreshProgress(nowTotalDamage, mShareList);
			if (mQualifiedPrizeList != null)
			{
				for (int i = 0; i < mQualifiedPrizeList.Count; i++)
				{
					mQualifiedPrizeList[i].CheckCompleteTag(nowTotalDamage);
				}
			}
		}

		private void onClick_RewardBtn(GameObject go)
		{
			UIToggle component = go.GetComponent<UIToggle>();
			if (!(component == null))
			{
				setShareList(Array.IndexOf(m_TogReward, component));
			}
		}
	}
}
