using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaDatas
	{
		[JsonProperty("unlock")]
		public List<int> unlock;

		[JsonProperty("ever")]
		public List<int> ever;

		[JsonProperty("box_limited")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> boxLimitedDic;

		[JsonProperty("unlock_box")]
		public List<int> unlockBox;

		[JsonProperty("daily_gacha")]
		public List<int> dailyGacha;

		[JsonProperty("progress_times")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> progressTimesDic;
	}
}
