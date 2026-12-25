using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class PandoraIncentiveDic
	{
		[JsonProperty("rows")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, PandoraIncentiveData> pandoraIncentiveData;
	}
}
