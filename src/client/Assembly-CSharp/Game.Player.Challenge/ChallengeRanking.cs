using System.Collections.Generic;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Challenge
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ChallengeRanking
	{
		public string playername;

		public int ptype;

		public string pid;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("rank")]
		public int rank;

		[JsonProperty("hs")]
		public int hs;

		[JsonProperty("lv")]
		public int lv;

		[JsonProperty("team")]
		public List<List<RoleData>> team;
	}
}
