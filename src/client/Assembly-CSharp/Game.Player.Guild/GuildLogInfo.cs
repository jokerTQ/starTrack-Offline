using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildLogInfo
	{
		[JsonProperty("event")]
		public string eventLog;

		[JsonProperty("time")]
		public uint time;
	}
}
