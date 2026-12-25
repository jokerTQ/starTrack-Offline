using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RpcTimelineInfo
	{
		[JsonProperty("order")]
		public int order;

		[JsonProperty("id")]
		public int id;

		[JsonProperty("delay")]
		public int delay;
	}
}
