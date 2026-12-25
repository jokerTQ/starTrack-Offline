using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildMember2
	{
		[JsonProperty("rank")]
		public int nRank;

		[JsonProperty("contribution")]
		public int nContribution;

		[JsonProperty("challenge_point")]
		public int nChallengePoint;

		[JsonProperty("ol_time")]
		public int nOnlineTime;
	}
}
