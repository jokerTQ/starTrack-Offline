using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Arena
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class FightRecord
	{
		public ArenaPlayerInfo l_player;

		public ArenaPlayerInfo r_player;

		[JsonProperty("result")]
		public int result;

		[JsonProperty("suid")]
		public string l_uid;

		[JsonProperty("stbp")]
		public int l_tbp;

		[JsonProperty("sname")]
		public string l_name;

		[JsonProperty("salv")]
		public int l_alv;

		[JsonProperty("sptype")]
		public int l_ptype;

		[JsonProperty("spid")]
		public string l_pid;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("srids")]
		public Dictionary<string, int> l_rids;

		public Dictionary<string, RoleData> l_teams;

		[JsonProperty("tuid")]
		public string r_uid;

		[JsonProperty("ttbp")]
		public int r_tbp;

		[JsonProperty("tname")]
		public string r_name;

		[JsonProperty("talv")]
		public int r_alv;

		[JsonProperty("tptype")]
		public int r_ptype;

		[JsonProperty("tpid")]
		public string r_pid;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("trids")]
		public Dictionary<string, int> r_rids;

		public Dictionary<string, RoleData> r_teams;
	}
}
