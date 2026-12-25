using Newtonsoft.Json;

namespace Game.Player.Notification
{
	[JsonObject(MemberSerialization.OptIn)]
	public class NotificationUpdateData
	{
		[JsonProperty("type")]
		public int type;

		[JsonProperty("id")]
		public int id;

		[JsonProperty("value")]
		public int value;
	}
}
