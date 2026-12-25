using Newtonsoft.Json;

namespace Game.Player.StarStone
{
	[JsonObject(MemberSerialization.OptIn)]
	public class LevelData
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("lv")]
		public int lv;

		[JsonProperty("lv_max")]
		public int lvMax;

		[JsonProperty("lv_min")]
		public int lvMin;

		[JsonProperty("type")]
		public int type;

		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("xp")]
		public int xp;
	}
}
