using Game.Core.Common.Json;
using Game.Core.Common.Type;
using Newtonsoft.Json;

namespace Game.Battle.Board.Data
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class BbRectData
	{
		[JsonProperty]
		[JsonConverter(typeof(IntRectConverter))]
		public IntRect rect;

		[JsonProperty]
		public BbDirection direction;
	}
}
