using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Battle.Board.Data
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class BbLayoutData
	{
		[JsonProperty]
		public int id;

		[JsonProperty]
		public Dictionary<BbLayerKind, List<int>> layers = new Dictionary<BbLayerKind, List<int>>(BbLayerKindComparer.CommInst);
	}
}
