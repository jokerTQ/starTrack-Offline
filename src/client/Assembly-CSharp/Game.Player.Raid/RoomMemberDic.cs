using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Raid
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class RoomMemberDic
	{
		[JsonProperty("room_member_list")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<string, MemberData> memberDataDic = new Dictionary<string, MemberData>();
	}
}
