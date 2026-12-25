using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Player.Market
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class MarketShop
	{
		[JsonProperty("version")]
		public uint timestamp;

		[JsonProperty("refresh_count")]
		public int refresh_count;

		[JsonProperty("costitem")]
		public int costitem;

		[JsonProperty("m_Aitems")]
		public Dictionary<uint, MarketItem> m_Aitems;

		[JsonProperty("m_Bitems")]
		public Dictionary<uint, MarketItem> m_Bitems;

		[JsonProperty("m_Citems")]
		public Dictionary<uint, MarketItem> m_Citems;
	}
}
