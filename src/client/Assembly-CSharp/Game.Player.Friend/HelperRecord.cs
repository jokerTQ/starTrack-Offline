using Newtonsoft.Json;

namespace Game.Player.Friend
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class HelperRecord
	{
		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("updatetime")]
		public int updatetime;
	}
}
