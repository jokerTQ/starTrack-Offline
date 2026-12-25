using Newtonsoft.Json;

namespace Game.Player.Gacha
{
	[JsonObject(MemberSerialization.OptIn)]
	public class GachaRoleData
	{
		[JsonProperty("role_id")]
		public int roleId;

		[JsonProperty("amount")]
		public int amount;
	}
}
