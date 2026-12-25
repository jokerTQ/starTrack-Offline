using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class TimesRecord
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("times_record_list")]
		public Dictionary<int, TimesRecordData> timesRecordList = new Dictionary<int, TimesRecordData>();
	}
}
