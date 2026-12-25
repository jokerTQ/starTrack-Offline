using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaBox
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("gacha_id")]
		public Dictionary<int, GachaRoleList> gachaBox;
	}
}
