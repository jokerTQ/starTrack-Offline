using System;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	[Serializable]
	public class UIArenaRewardRange
	{
		[SerializeField]
		private UILabel lowerLabel;

		[SerializeField]
		private UILabel upperLabel;

		[SerializeField]
		private GameObject gbMiddle;

		[SerializeField]
		private GameObject gbTopRank;

		[SerializeField]
		private GameObject gbSelf;

		private bool isShow = true;

		public void SetValue(string lower, string upper)
		{
			if (lower.Equals(upper))
			{
				isShow = false;
			}
			else
			{
				isShow = true;
				lowerLabel.text = lower;
				upperLabel.text = upper;
			}
			lowerLabel.gameObject.SetGoActive(isShow);
			upperLabel.gameObject.SetGoActive(isShow);
			gbMiddle.SetGoActive(isShow);
			gbTopRank.SetGoActive(!isShow);
			SetActive(active: true);
		}

		public void SetActive(bool active)
		{
			gbSelf.SetGoActive(active);
		}
	}
}
