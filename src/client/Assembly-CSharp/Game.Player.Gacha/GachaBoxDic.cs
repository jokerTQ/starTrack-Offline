using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaBoxDic
	{
		[JsonProperty("box_id")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, GachaBox> gachaBoxDic;
	}
}
