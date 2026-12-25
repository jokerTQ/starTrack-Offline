using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Backpack
{
	[JsonObject(MemberSerialization.OptIn)]
	public class IdentifyItems
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("item")]
		public Dictionary<int, int> identifiedItem;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("currency")]
		public Dictionary<int, int> identifiedCurrency;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role")]
		public Dictionary<int, int> identifiedRole;
	}
}
