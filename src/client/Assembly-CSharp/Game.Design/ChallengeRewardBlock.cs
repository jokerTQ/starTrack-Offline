using System;
using System.Collections.Generic;

namespace Game.Design
{
	public sealed class ChallengeRewardBlock : IDisposable
	{
		public int LowerLimit;

		public int UpperLimit;

		public List<ChallengeRewardItem> Rewards;

		public void Dispose()
		{
			if (Rewards != null && Rewards.Count > 0)
			{
				Rewards.Clear();
			}
			Rewards = null;
		}
	}
}
