using Game.Gui.Component.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRewardPageItem : UIPageItemBase
	{
		[SerializeField]
		private UILabel titleLabel;

		[SerializeField]
		private UIArenaRewardItem[] rewards;

		[SerializeField]
		private UIArenaRewardRange[] ranges;

		public void SetContent(ArenaRewardBlock rewardData, int index)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (index == 1)
			{
				empty = $"{rewardData.LowerLimit}%";
				empty2 = $"{rewardData.UpperLimit}%";
				ranges[1].SetValue(empty, empty2);
				ranges[0].SetActive(active: false);
			}
			else
			{
				empty2 = ((rewardData.UpperLimit <= 10000) ? rewardData.UpperLimit.ToString() : "∞");
				empty = rewardData.LowerLimit.ToString();
				ranges[0].SetValue(empty, empty2);
				ranges[1].SetActive(active: false);
			}
			int num = 0;
			for (int i = 0; i < rewardData.Rewards.Count; i++)
			{
				ArenaRewardItem arenaRewardItem = rewardData.Rewards[i];
				if (num < rewards.Length && arenaRewardItem.id > 0)
				{
					rewards[num].SetValue(arenaRewardItem.id, arenaRewardItem.count);
					num++;
				}
			}
			if (num < rewards.Length)
			{
				for (int j = num; j < rewards.Length; j++)
				{
					rewards[j].Hide();
				}
			}
		}
	}
}
