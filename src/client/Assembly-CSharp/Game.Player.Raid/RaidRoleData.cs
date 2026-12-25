using Newtonsoft.Json;

namespace Game.Player.Raid
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class RaidRoleData
	{
		[JsonProperty("id")]
		public int roleUid;

		[JsonProperty("level")]
		public int level;

		[JsonProperty("attr_bonus")]
		public int potential;
	}
}
