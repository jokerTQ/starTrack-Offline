using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Backpack
{
	[JsonObject(MemberSerialization.OptIn)]
	public class BackpacksData
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("backpack_type")]
		public Dictionary<int, BackpackItemsData> backpacksData;
	}
}
