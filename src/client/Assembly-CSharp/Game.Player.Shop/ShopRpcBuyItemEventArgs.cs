using System.Collections.Generic;

namespace Game.Player.Shop
{
	public class ShopRpcBuyItemEventArgs
	{
		public List<int> Ids { get; set; }

		public List<int> Amounts { get; set; }
	}
}
