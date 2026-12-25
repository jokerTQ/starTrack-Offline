using Newtonsoft.Json;

namespace Game.Player.Raid
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RaidRoomData
	{
		[JsonProperty("level")]
		public int level;

		[JsonProperty("room_uid")]
		public string roomUid;

		[JsonProperty("stage")]
		public int stage;

		[JsonProperty("condition")]
		public int condition;

		[JsonProperty("enter_key")]
		public string enterKey;

		[JsonProperty("owner_uid")]
		public string ownerUid;

		[JsonProperty("fighting")]
		public bool fighting;

		[JsonProperty("room_desc")]
		public string roomDesc;

		[JsonProperty("member_count")]
		public int memberCount;
	}
}
