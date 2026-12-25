using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Challenge;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeQualifiedPrize : MonoBehaviour
	{
		[SerializeField]
		private UILabel mStage;

		[SerializeField]
		private UILabel mScore;

		[SerializeField]
		private UILabel mQuantifier;

		[SerializeField]
		private UILabel[] mMissionText;

		[SerializeField]
		private GameObject mQualifiedTag;

		[SerializeField]
		private UIChallengeRewardItem[] mRewardItems;

		private int threshold;

		public void SetInfo(int index, ChallengeRewardBlock data)
		{
			threshold = data.LowerLimit;
			int textID = 0;
			string score = string.Empty;
			SingletonBase<PlayerChallenge>.Instance.GetChallengeTotalDamageText(threshold, out textID, out score);
			mStage.text = $"{index + 1}";
			mScore.text = score;
			mQuantifier.text = CommonUtil.GetText(textID);
			ChallengeRewardItem challengeRewardItem = null;
			for (int i = 0; i < mRewardItems.Length; i++)
			{
				if (i < data.Rewards.Count)
				{
					challengeRewardItem = data.Rewards[i];
					mRewardItems[i].SetValue(challengeRewardItem.id, challengeRewardItem.count);
				}
				else
				{
					mRewardItems[i].Hide();
				}
			}
		}

		public void ShowTag(bool isShow)
		{
			mQualifiedTag.SetGoActive(isShow);
		}

		public void CheckCompleteTag(int damage)
		{
			if (threshold != 0)
			{
				update_CompleteInfo(damage >= threshold);
			}
		}

		private void update_CompleteInfo(bool result)
		{
			Color color = ((!result) ? convertColor(255, 128, 128) : convertColor(128, 255, 0));
			mQualifiedTag.SetGoActive(result);
			for (int i = 0; i < mMissionText.Length; i++)
			{
				mMissionText[i].color = color;
			}
		}

		private Color convertColor(int r, int g, int b)
		{
			return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f);
		}
	}
}
