using System.Collections.Generic;

namespace Game.Player.Market
{
	public class MarketEventArgs
	{
		public uint Branch { get; set; }

		public uint Lefttime { get; set; }

		public uint RCount { get; set; }

		public Dictionary<uint, MarketItem> MarketItems { get; set; }
	}
}
