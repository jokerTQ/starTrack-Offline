using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Backpack
{
	[JsonObject(MemberSerialization.OptIn)]
	public class BackpackItemsData
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("sid")]
		public Dictionary<int, BackpackItemData> backpackItemData;
	}
}
