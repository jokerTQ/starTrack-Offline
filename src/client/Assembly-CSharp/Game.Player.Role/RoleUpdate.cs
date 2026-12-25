using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleUpdate
	{
		[JsonProperty]
		public int hp = int.MinValue;

		[JsonProperty]
		public int ep = int.MinValue;

		[JsonProperty]
		public int cp = int.MinValue;

		public void SetToRoleData(RoleData setRole)
		{
			if (hp != int.MinValue)
			{
				setRole.Hp = hp;
			}
			if (ep != int.MinValue)
			{
				setRole.Ep = ep;
			}
			if (cp != int.MinValue)
			{
				setRole.Cp = cp;
			}
		}
	}
}
