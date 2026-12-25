using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Core.Common.Type;
using Newtonsoft.Json;

namespace Game.Battle.Board.Data
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class BbLayerData
	{
		[JsonProperty]
		public int id;

		[JsonProperty]
		public BbLayerKind kind;

		[JsonConverter(typeof(IntVector2Converter))]
		[JsonProperty]
		public IntVector2 dimension;

		[JsonProperty]
		public List<BbRectData> rects = new List<BbRectData>();
	}
}
