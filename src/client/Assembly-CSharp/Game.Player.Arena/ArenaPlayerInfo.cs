using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Arena
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ArenaPlayerInfo
	{
		public int rank;

		public int score;

		public int win_cnt;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("ptype")]
		public int ptype;

		[JsonProperty("pid")]
		public string pid;

		[JsonProperty("tbp")]
		public int tbp;

		[JsonProperty("update")]
		public int updatetime;

		[JsonProperty("name")]
		public string playername;

		[JsonProperty("alv")]
		public int alv;

		[JsonProperty("rids")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<string, int> rids;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("ateams")]
		public Dictionary<string, RoleData> teams;
	}
}
