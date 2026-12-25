using Newtonsoft.Json;

namespace Game.Player.Backpack
{
	[JsonObject(MemberSerialization.OptIn)]
	public class IdentifyDatas
	{
		[JsonProperty("identify")]
		public IdentifyItems identifyItems;
	}
}
