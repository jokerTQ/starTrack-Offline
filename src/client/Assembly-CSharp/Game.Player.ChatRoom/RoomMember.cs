using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.ChatRoom
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class RoomMember
	{
		public RoleData Helper;

		[JsonProperty("uid")]
		public string UID;

		[JsonProperty("playername")]
		public string Name;

		[JsonProperty("teamname")]
		public string TeamName;

		[JsonProperty("alv")]
		public uint ALV;

		[JsonProperty("context")]
		public string Context;

		[JsonProperty("updatetime")]
		public uint UpdateTime;

		[JsonProperty("rid")]
		public int RID;

		[JsonProperty("rlv")]
		public int RLV;

		[JsonProperty("ptype")]
		public uint ptype;

		[JsonProperty("pid")]
		public string pid;

		~RoomMember()
		{
			Helper = null;
		}
	}
}
