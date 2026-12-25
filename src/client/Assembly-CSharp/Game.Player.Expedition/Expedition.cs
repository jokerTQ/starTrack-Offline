using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Expedition
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class Expedition
	{
		[JsonProperty("eid")]
		public int EID;

		[JsonProperty("left_time")]
		public int LeftTime;

		[JsonProperty("luck_v")]
		public int LuckValue;

		[JsonProperty("level_v")]
		public int LevelValue;

		[JsonProperty("members")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<string, bool> members;

		public int EndTime;
	}
}
