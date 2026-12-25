using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Backpack
{
	[JsonObject(MemberSerialization.OptIn)]
	public class BackpackItemData
	{
		[JsonProperty("sid")]
		public int sid;

		[JsonProperty("iid")]
		public int iid;

		[JsonProperty("amount")]
		public int amount;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("attr")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<string, object> attr;
	}
}
