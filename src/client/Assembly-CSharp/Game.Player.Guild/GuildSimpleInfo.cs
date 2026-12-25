using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildSimpleInfo
	{
		[JsonProperty("uid")]
		public string UID;

		[JsonProperty("name")]
		public string Name;

		[JsonProperty("owner_name")]
		public string OwnerName;

		[JsonProperty("owner_pid")]
		public string OwnerPID;

		[JsonProperty("owner_ptype")]
		public int OwnerPType;

		[JsonProperty("ad_text")]
		public string ADText;

		[JsonProperty("Area")]
		public int Area;

		[JsonProperty("member_count")]
		public int MemberCount;

		[JsonProperty("updatetime")]
		public int UpdateTime;

		[JsonProperty("lv")]
		public uint Level;
	}
}
