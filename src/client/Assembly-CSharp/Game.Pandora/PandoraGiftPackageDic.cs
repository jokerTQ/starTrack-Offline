using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Mall;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class PandoraGiftPackageDic
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("rows")]
		public Dictionary<int, GoodsData> pandoraGiftPackageData;
	}
}
