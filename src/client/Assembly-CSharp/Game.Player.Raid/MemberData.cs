using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Raid
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class MemberData
	{
		[JsonProperty("index")]
		public int index;

		[JsonProperty("name")]
		public string name;

		[JsonProperty("job")]
		public int job;

		[JsonProperty("ready")]
		public bool ready;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("simple_role_data_list")]
		public Dictionary<int, RaidRoleData> raidRoleDataDic = new Dictionary<int, RaidRoleData>();
	}
}
