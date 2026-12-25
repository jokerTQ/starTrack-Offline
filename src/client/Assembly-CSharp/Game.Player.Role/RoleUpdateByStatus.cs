using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleUpdateByStatus
	{
		[JsonProperty("difference")]
		public float difference;

		[JsonProperty("new_value")]
		public float newValue;
	}
}
