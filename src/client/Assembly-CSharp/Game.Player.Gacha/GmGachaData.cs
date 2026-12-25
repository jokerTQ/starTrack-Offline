using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GmGachaData
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("gm_gacha")]
		public Dictionary<int, GmGachaRolesData> gmGachData;
	}
}
