using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GmGachaRolesData
	{
		[JsonProperty("role")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, string> role;
	}
}
