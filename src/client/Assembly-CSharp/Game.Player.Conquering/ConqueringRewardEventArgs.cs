using Game.Common;

namespace Game.Player.Conquering
{
	public sealed class ConqueringRewardEventArgs
	{
		public bool Success { get; set; }

		public int RewardID { get; set; }

		public int GiftBoxID { get; set; }

		public GiftBoxResultInfo GiftResult { get; set; }
	}
}
