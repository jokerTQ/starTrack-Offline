using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class PandoraActionDic
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("rows")]
		public Dictionary<int, PandoraActionData> pandoraActionData;
	}
}
