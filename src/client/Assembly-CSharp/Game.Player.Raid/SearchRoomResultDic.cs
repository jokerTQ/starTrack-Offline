using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Raid
{
	[JsonObject(MemberSerialization.OptIn)]
	public class SearchRoomResultDic
	{
		[JsonProperty("search_result")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, RaidRoomData> searchResultDic = new Dictionary<int, RaidRoomData>();
	}
}
