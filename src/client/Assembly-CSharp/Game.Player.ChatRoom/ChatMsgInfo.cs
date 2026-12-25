using Newtonsoft.Json;

namespace Game.Player.ChatRoom
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ChatMsgInfo
	{
		[JsonProperty("uid")]
		public string uid;

		[JsonProperty("ptype")]
		public uint ptype;

		[JsonProperty("pid")]
		public string pid;

		[JsonProperty("msg")]
		public string msg;

		[JsonProperty("name")]
		public string name;

		[JsonProperty("time")]
		public uint time;

		[JsonProperty("bbcode")]
		public string bbcode;

		[JsonProperty("pname")]
		public string pname;

		[JsonProperty("area")]
		public uint area;
	}
}
