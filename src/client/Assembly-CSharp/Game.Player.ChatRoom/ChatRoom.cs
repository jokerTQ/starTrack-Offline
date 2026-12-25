using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Player.ChatRoom
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class ChatRoom
	{
		[JsonProperty("rid")]
		public string RID;

		[JsonProperty("uid")]
		public string UID;

		[JsonProperty("name")]
		public string Name;

		[JsonProperty("owner_name")]
		public string OwnerName;

		[JsonProperty("type")]
		public int RoomType;

		[JsonProperty("tag")]
		public int Tag;

		[JsonProperty("ad_text")]
		public string ADText;

		[JsonProperty("comment")]
		public string Comment;

		[JsonProperty("member_count")]
		public int MemberCount;

		[JsonProperty("updatetime")]
		public int UpdateTime;

		[JsonProperty("ptype")]
		public int OwnerPtype;

		[JsonProperty("pid")]
		public string OwnerPid;

		public uint FollowType;

		public Dictionary<string, RoomMember> Members = new Dictionary<string, RoomMember>();

		public Dictionary<string, RoomMember> Applys = new Dictionary<string, RoomMember>();

		public uint MembersUpdateTime;

		public uint ApplysUpdateTime;

		~ChatRoom()
		{
			Members.Clear();
			Members = null;
			Applys.Clear();
			Applys = null;
		}
	}
}
