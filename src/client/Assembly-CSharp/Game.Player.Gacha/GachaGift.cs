using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaGift
	{
		[JsonProperty("currency")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> currency;

		[JsonProperty("item")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> item;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role")]
		public Dictionary<int, int> role;
	}
}
