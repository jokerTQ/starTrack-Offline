using System.Collections.Generic;

namespace Game.Player.Achievement
{
	public sealed class AllRewardReceivedEventArgs
	{
		public bool AllSuccess { get; set; }

		public List<int> ReceivedList { get; set; }
	}
}
