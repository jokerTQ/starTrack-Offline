using System;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	[Serializable]
	public class UIChallengeTopRank : UIChallengeRankBase
	{
		[SerializeField]
		public UIGrid mGrid;

		[SerializeField]
		public UIScrollView mScrollView;

		public void Reposition()
		{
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
	}
}
