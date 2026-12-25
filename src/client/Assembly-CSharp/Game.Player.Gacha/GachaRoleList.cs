using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaRoleList
	{
		[JsonProperty("total")]
		public int total;

		[JsonProperty("role_id")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, GachaRoleData> roleDatas;
	}
}
