using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildInfo
	{
		[JsonProperty("uid")]
		public string UID;

		[JsonProperty("name")]
		public string Name;

		[JsonProperty("owner_name")]
		public string OwnerName;

		[JsonProperty("owner_uid")]
		public string OwnerUID;

		[JsonProperty("owner_pid")]
		public string OwnerPID;

		[JsonProperty("owner_ptype")]
		public int OwnerPType;

		[JsonProperty("ad_text")]
		public string ADText;

		[JsonProperty("comment")]
		public string Comment;

		[JsonProperty("editTime")]
		public int EditTime;

		[JsonProperty("QQ")]
		public string QQ;

		[JsonProperty("Area")]
		public int Area;

		[JsonProperty("member_count")]
		public int MemberCount;

		[JsonProperty("updatetime")]
		public int UpdateTime;

		[JsonProperty("build")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, GuildBuild> builds;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("build_weapon")]
		public Dictionary<int, GuildBuild> buildsWeapon;

		[JsonProperty("build_armor")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, GuildBuild> buildsArmor;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("build_quartz")]
		public Dictionary<int, GuildBuild> buildsQuartz;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("log")]
		public Dictionary<int, GuildLogInfo> boards;

		public List<GuildLogInfo> listLog = new List<GuildLogInfo>();

		[JsonProperty("rank_label")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, string> rankLabel = new Dictionary<int, string>();

		public Dictionary<string, GuildMember> Members = new Dictionary<string, GuildMember>();

		public Dictionary<string, GuildMember> Applys = new Dictionary<string, GuildMember>();

		public uint ApplysUpdateTime;

		public uint Level => builds[1].level;

		public uint Xp => builds[1].xp;
	}
}
