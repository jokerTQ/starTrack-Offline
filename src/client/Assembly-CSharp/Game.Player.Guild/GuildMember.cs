using System.Collections.Generic;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Guild
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class GuildMember
	{
		public RoleData Helper;

		[JsonProperty("uid")]
		public string UID;

		[JsonProperty("playername")]
		public string Name;

		[JsonProperty("pid")]
		public string PID;

		[JsonProperty("ptype")]
		public uint PType;

		[JsonProperty("alv")]
		public uint ALV;

		[JsonProperty("rbp")]
		public uint rBP;

		[JsonProperty("team")]
		public List<List<RoleData>> team;

		public GuildRank Rank;

		public int Contribution;

		public int ChallengePoint;

		public int OnlineTime;
	}
}
