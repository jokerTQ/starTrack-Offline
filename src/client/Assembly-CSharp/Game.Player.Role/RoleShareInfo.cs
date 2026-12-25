using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleShareInfo
	{
		[JsonProperty("id")]
		public int id { get; set; }

		[JsonProperty("lv")]
		public int lv { get; set; }

		[JsonProperty("crafts")]
		public List<int> crafts { get; set; }

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("attr_bonus")]
		public Dictionary<int, int> attrBonus { get; set; }
	}
}
