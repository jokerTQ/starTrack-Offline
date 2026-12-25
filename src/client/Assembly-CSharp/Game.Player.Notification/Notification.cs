using Newtonsoft.Json;

namespace Game.Player.Notification
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Notification
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("read")]
		public int read;

		[JsonProperty("time")]
		public int time;
	}
}
