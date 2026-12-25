using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseEarthAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseEarthAdd(Status status)
			: base(status, RoleAttribute.EarthAdd, addition: true)
		{
		}
	}
}
