using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildBuild
	{
		[JsonProperty("lv")]
		public uint level;

		[JsonProperty("xp")]
		public uint xp;

		public bool active;
	}
}
