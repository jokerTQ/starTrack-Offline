using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Challenge;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	[Serializable]
	public class ProgressiveAward
	{
		[SerializeField]
		private UILabel mMission;

		[SerializeField]
		private UILabel mTotalDamage;

		[SerializeField]
		private UILabel mDamageQuantifier;

		[SerializeField]
		private UILabel mProgress;

		[SerializeField]
		private UISprite mBar;

		[SerializeField]
		private GameObject mStageChallenge;

		[SerializeField]
		private GameObject mStageComplete;

		public void RefreshProgress(int damage, List<ChallengeRewardBlock> shareList)
		{
			init(damage);
			if (shareList == null)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < shareList.Count; i++)
			{
				num = i;
				if (shareList[i].LowerLimit > damage)
				{
					break;
				}
			}
			float num2 = 0f;
			num2 = setProgress(damage, shareList[num].LowerLimit);
			if (num == shareList.Count - 1 && num2 >= 1f)
			{
				mStageChallenge.SetGoActive(bActive: false);
				mStageComplete.SetGoActive(bActive: true);
			}
			else
			{
				mStageChallenge.SetGoActive(bActive: true);
				mStageComplete.SetGoActive(bActive: false);
				mMission.text = (num + 1).ToString();
			}
		}

		private void init(int damage)
		{
			int textID = 0;
			string score = string.Empty;
			SingletonBase<PlayerChallenge>.Instance.GetChallengeTotalDamageText(damage, out textID, out score);
			mMission.text = "1";
			mTotalDamage.text = score;
			mDamageQuantifier.text = CommonUtil.GetText(textID);
			mProgress.text = string.Format(CommonUtil.GetText(8631), 0);
			mBar.transform.localScale = Vector3.zero;
		}

		private float setProgress(int damage, int limit)
		{
			float num = Mathf.Min((float)damage / (float)limit, 1f);
			string arg = (num * 100f).ToString("F2");
			mProgress.text = string.Format(CommonUtil.GetText(8631), arg);
			mBar.transform.localScale = new Vector2(num, 1f);
			return num;
		}
	}
}
