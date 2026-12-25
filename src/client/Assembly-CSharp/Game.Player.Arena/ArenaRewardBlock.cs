using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Player.Arena
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ArenaRewardBlock
	{
		[JsonProperty("lower_limit")]
		public int LowerLimit;

		[JsonProperty("upper_limit")]
		public int UpperLimit;

		[JsonProperty("rewards")]
		public List<ArenaRewardItem> Rewards;
	}
}
