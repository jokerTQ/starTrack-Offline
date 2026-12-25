using Newtonsoft.Json;

namespace Game.Player.Arena
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ArenaRewardItem
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("count")]
		public int count;
	}
}
