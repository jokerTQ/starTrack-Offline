using Newtonsoft.Json;

namespace Game.Player.StarPlate
{
	[JsonObject(MemberSerialization.OptIn)]
	public class AttrSumData
	{
		[JsonProperty("id")]
		public int id;

		[JsonProperty("value_type")]
		public int valueType;

		[JsonProperty("value")]
		public int value;
	}
}
