using Newtonsoft.Json;

namespace Game.Player.Market
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class MarketItem
	{
		[JsonProperty("buy_limit")]
		public int buy_limit;

		[JsonProperty("cost_id")]
		public int cost_id;

		[JsonProperty("item_id")]
		public int item_id;

		[JsonProperty("item_cnt")]
		public int item_cnt;
	}
}
