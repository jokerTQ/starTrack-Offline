using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseEarthAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseEarthAdd(Status status)
			: base(status, RoleAttribute.EarthAdd, addition: false)
		{
		}
	}
}
